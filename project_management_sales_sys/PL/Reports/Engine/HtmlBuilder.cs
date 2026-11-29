using System;
using System.Data;
using System.Text;

namespace project_management_sales_sys.PL.Reports.Engine
{
    public class HtmlBuilder
    {


        // =====================================
        // Generate HTML Table
        // =====================================

        public string GenerateTable(DataTable dataTable)
        {

            if (dataTable == null || dataTable.Rows.Count == 0)
                return "<p>لا توجد بيانات</p>";


            StringBuilder html = new StringBuilder();


            html.Append("<table class='report-table'>");


            // Header

            html.Append("<thead>");
            html.Append("<tr>");


            foreach (DataColumn column in dataTable.Columns)
            {
                html.Append("<th>");

                html.Append(GetArabicColumn(column.ColumnName));

                html.Append("</th>");
            }


            html.Append("</tr>");
            html.Append("</thead>");



            // Body

            html.Append("<tbody>");


            foreach (DataRow row in dataTable.Rows)
            {

                html.Append("<tr>");


                foreach (DataColumn column in dataTable.Columns)
                {

                    html.Append("<td>");

                    html.Append(
                        row[column] == DBNull.Value
                        ? ""
                        : row[column].ToString()
                    );


                    html.Append("</td>");

                }


                html.Append("</tr>");

            }

            html.Append("<tfoot>");

            html.Append("<tr>");

            html.Append("<td colspan='"
                + dataTable.Columns.Count
                + "'>");

            html.Append(
                "عدد السجلات : "
                + dataTable.Rows.Count
            );

            html.Append("</td>");

            html.Append("</tr>");

            html.Append("</tfoot>");

            html.Append("</tbody>");

            html.Append("</table>");


            return html.ToString();

        }

        public string GenerateCard(string title, string value)
        {

            return $@"

<div class='card'>

<h3>{title}</h3>

<div class='card-value'>
{value}
</div>

</div>

";

        }



        // =====================================
        // KPI Card
        // =====================================



        // =====================================
        // Chart Container
        // =====================================

        public string GenerateChart(
            string chartId,
            string title)
        {

            return $@"

<div class='chart-container'>

<h3>{title}</h3>

<canvas id='{chartId}'></canvas>

</div>

";

        }



        // =====================================
        // Section Separator
        // =====================================

        public string GenerateSeparator()
        {

            return
            "<hr class='section-line'/>";

        }

        private string GetArabicColumn(string columnName)
        {
            switch (columnName)
            {
                //=========================
                // Sales
                //=========================

                case "InvoiceCount": return "عدد الفواتير";
                case "TotalSales": return "إجمالي المبيعات";
                case "TotalPaid": return "إجمالي المدفوع";
                case "TotalRemaining": return "إجمالي المتبقي";

                case "InvoiceNo": return "رقم الفاتورة";
                case "InvoiceDate": return "تاريخ الفاتورة";
                case "CustomerName": return "العميل";
                case "PaymentType": return "طريقة الدفع";

                case "TOTAL_AMOUNT": return "الإجمالي";
                case "TAX_INVOIC": return "الضريبة";
                case "DISCOUNT": return "الخصم";
                case "NET_AMOUNT": return "الصافي";
                case "PAID_AMOUNT": return "المدفوع";
                case "REMAIN_AMOUNT": return "المتبقي";

                case "ItemName": return "الصنف";
                case "UnitName": return "الوحدة";
                case "QUANTITY": return "الكمية";
                case "PRICE": return "السعر";
                case "TOTAL": return "الإجمالي";

                case "ReturnNo": return "رقم المرتجع";
                case "ReturnDate": return "تاريخ المرتجع";
                case "Amount": return "القيمة";

                //=========================
                // Purchases
                //=========================

                case "PurchaseCount": return "عدد فواتير الشراء";
                case "TotalPurchases": return "إجمالي المشتريات";
                case "AverageInvoice": return "متوسط الفاتورة";

                case "INVOICE_NO": return "رقم الفاتورة";
                case "INVOICE_DATE": return "التاريخ";
                case "SUPPLIER_NAME": return "المورد";
                case "WAREHOUSE_NAME": return "المخزن";
                case "PAYMENT_NAME": return "طريقة الدفع";
                case "InvoiceTotal": return "إجمالي الفاتورة";

                case "RETURN_NO": return "رقم المرتجع";
                case "RETURN_DATE": return "تاريخ المرتجع";

                case "REQUEST_NO": return "رقم الطلب";
                case "REQUEST_DATE": return "تاريخ الطلب";

                case "FullName": return "المستخدم";
                case "STATUS": return "الحالة";

                case "CURRENT_BALANCE": return "الرصيد الحالي";

                //=========================
                // Stock
                //=========================

                case "ItemCount": return "عدد الأصناف";
                case "TotalQty": return "إجمالي الكمية";
                case "WarehouseCount": return "عدد المخازن";
                case "SupplyCount": return "عدد التوريدات";
                case "IssueCount": return "عدد عمليات الصرف";

                case "Warehouse": return "المخزن";
                case "Quantity": return "الرصيد";

                case "SUPPLY_ID": return "رقم التوريد";
                case "SUPPLY_DATE": return "تاريخ التوريد";

                case "ISSUE_ID": return "رقم الصرف";
                case "ISSUE_DATE": return "تاريخ الصرف";

                case "LINE_TOTAL": return "الإجمالي";


                //=========================
                // Stock Transaction
                //=========================

                case "TRANS_ID":
                    return "رقم الحركة";

                case "TRANS_DATE":
                    return "تاريخ الحركة";

                case "CODE_ITEM":
                    return "رقم الصنف";

                case "NAME_ITEM":
                    return "اسم الصنف";

                case "UNIT_NAME":
                    return "الوحدة";

             
                case "TRANS_TYPE":
                    return "نوع الحركة";

                case "DOC_TYPE":
                    return "نوع المستند";

                case "DOC_ID":
                    return "رقم المستند";

                case "QUANTITY_IN":
                    return "الكمية الواردة";

                case "QUANTITY_OUT":
                    return "الكمية الصادرة";

                case "BALANCE_AFTER":
                    return "الرصيد بعد الحركة";

                case "NOTES":
                    return "ملاحظات";

                case "TOTAL_IN":
                    return "إجمالي الوارد";

                case "TOTAL_OUT":
                    return "إجمالي الصادر";

                //=========================
                // Journal Report
                //=========================


                case "JournalCount":
                    return "عدد القيود";


                case "TotalDebit":
                    return "إجمالي المدين";


                case "TotalCredit":
                    return "إجمالي الدائن";


                case "Difference":
                    return "الفرق";



                case "EntryID":
                    return "رقم القيد";


                case "EntryDate":
                    return "تاريخ القيد";


                case "MainNote":
                    return "البيان";


                case "SourceDocType":
                    return "نوع المستند";


                case "SourceDocNo":
                    return "رقم المستند";


                case "AccountID":
                    return "رقم الحساب";


                case "RowNote":
                    return "ملاحظة";


                case "Debit":
                    return "مدين";


                case "Credit":
                    return "دائن";


                case "CostCenter_Name":
                    return "مركز التكلفة";


                case "TransactionCount":
                    return "عدد الحركات";


                case "CompanyName":
                    return "اسم المؤسسة";


                case "Phone":
                    return "الهاتف";


                case "Address":
                    return "العنوان";


                case "DefaultCurrency":
                    return "العملة";

                //=========================
                // Sales Profit Report
                //=========================



                case "CustomerCount":
                    return "عدد العملاء";


                case "TotalReturns":
                    return "إجمالي المرتجعات";


                case "NetSales":
                    return "صافي المبيعات";


                case "SalesAmount":
                    return "قيمة المبيعات";


                case "PaidAmount":
                    return "المدفوع";


                case "RemainingAmount":
                    return "المتبقي";


                case "QuantitySold":
                    return "الكمية المباعة";


                case "PurchaseCost":
                    return "تكلفة الشراء";

                //=========================
                // Stock Valuation
                //=========================




                case "TotalStockValue":
                    return "قيمة المخزون الإجمالية";



                case "AverageCost":
                    return "متوسط التكلفة";


                case "StockValue":
                    return "قيمة المخزون";


                case "LastSupplyDate":
                    return "تاريخ آخر توريد";


                case "LastPrice":
                    return "آخر سعر شراء";

                case "Profit":
                    return "الربح";
  
                default:
                    return columnName;
            }
        
    }

    }
}