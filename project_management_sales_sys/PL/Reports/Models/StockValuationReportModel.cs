using System.Data;


public class StockValuationReportModel
{


    public DataTable Summary { get; set; }



    public DataTable ItemsValuation { get; set; }



    public DataTable WarehouseValuation { get; set; }



    public DataTable LastPurchasePrice { get; set; }



}