using Microsoft.EntityFrameworkCore;
using OfficeOpenXml;
using PurchaseAccounting.Data;
using PurchaseAccounting.Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace PurchaseAccounting.Services
{
    public class ReportService : IReportService
    {
        private readonly AppDbContext _context;

        public ReportService()
        {
            _context = new AppDbContext();
        }

        public byte[] ExportToExcel(DateTime? fromDate, DateTime? toDate)
        {
            var query = _context.Purchases
                .Include(p => p.Supplier)
                .AsQueryable();

            if (fromDate.HasValue)
            {
                DateTime from = fromDate.Value.Date;
                query = query.Where(p => p.Date >= from);
            }

            if (toDate.HasValue)
            {
                DateTime to = toDate.Value.Date.AddDays(1);
                query = query.Where(p => p.Date < to);
            }

            var purchases = query.ToList();

            using var package = new ExcelPackage();
            var worksheet = package.Workbook.Worksheets.Add("Сводный отчёт");

            worksheet.Cells[1, 1].Value = "Поставщик";
            worksheet.Cells[1, 2].Value = "Сумма закупок, руб.";
            worksheet.Cells[1, 3].Value = "Количество закупок";

            var grouped = purchases
                .GroupBy(p => p.Supplier.Name)
                .Select(g => new
                {
                    Supplier = g.Key,
                    TotalSum = g.Sum(p => p.Sum),
                    Count = g.Count()
                })
                .OrderByDescending(g => g.TotalSum)
                .ToList();

            int row = 2;
            foreach (var item in grouped)
            {
                worksheet.Cells[row, 1].Value = item.Supplier;
                worksheet.Cells[row, 2].Value = item.TotalSum;
                worksheet.Cells[row, 3].Value = item.Count;
                row++;
            }

            worksheet.Cells.AutoFitColumns();
            return package.GetAsByteArray();
        }
    }
}