public interface IReportService
{
    byte[] ExportToExcel(DateTime? fromDate, DateTime? toDate);
}