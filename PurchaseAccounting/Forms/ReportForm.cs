using System;
using System.Windows.Forms;
using PurchaseAccounting.Services;

namespace PurchaseAccounting.Forms
{
    public partial class ReportForm : Form
    {
        private readonly IReportService _reportService;
        private byte[] _reportData;

        public ReportForm(IReportService reportService)
        {
            InitializeComponent();
            _reportService = reportService;
        }

        private void btnGenerate_Click(object sender, EventArgs e)
        {
            DateTime? fromDate = dtpFrom.Checked ? dtpFrom.Value : null;
            DateTime? toDate = dtpTo.Checked ? dtpTo.Value : null;

            _reportData = _reportService.ExportToExcel(fromDate, toDate);

            MessageBox.Show(
                "Отчёт сформирован.",
                "Информация",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (_reportData == null)
            {
                MessageBox.Show(
                    "Сначала сформируйте отчёт.",
                    "Предупреждение",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            using var saveDialog = new SaveFileDialog();

            saveDialog.Filter = "Excel files (*.xlsx)|*.xlsx";
            saveDialog.FileName = $"Report_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx";

            if (saveDialog.ShowDialog() == DialogResult.OK)
            {
                System.IO.File.WriteAllBytes(saveDialog.FileName, _reportData);

                MessageBox.Show(
                    "Отчёт сохранён.",
                    "Информация",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
        }
    }
}