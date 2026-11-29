using System.Data;

public class JournalReportModel
{

    public DataTable Summary { get; set; }


    public DataTable JournalDetails { get; set; }


    public DataTable CostCenterSummary { get; set; }


    public DataTable SystemSettings { get; set; }

}