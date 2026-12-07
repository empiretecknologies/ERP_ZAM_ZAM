using Empire_ERP.Core.Entities;

namespace Empire_ERP.Core.Interfaces
{
    public interface IDashboardRepository
    {
        MyHttpResponseMessage GetDashboard(Common common, string duration);
        MyHttpResponseMessage GetCashBalance(Common common, string fromDate, string toDate);
        MyHttpResponseMessage GetBankBalance(Common common, string fromDate, string toDate);
        MyHttpResponseMessage GetReceivables(Common common, string fromDate, string toDate);
        MyHttpResponseMessage GetCreditSales(Common common, string fromDate, string toDate);
        MyHttpResponseMessage GetCashSales(Common common, string fromDate, string toDate);
        MyHttpResponseMessage GetExpenses(Common common, string fromDate, string toDate);
        MyHttpResponseMessage GetNetProfit(Common common, string fromDate, string toDate);
        MyHttpResponseMessage GetInventoryValue(Common common, string fromDate, string toDate);
        MyHttpResponseMessage GetSalesSummary(Common common, string fromDate, string toDate);
        MyHttpResponseMessage GetCashVsCreditSales(Common common, string fromDate, string toDate);
        MyHttpResponseMessage GetSalesByCategory(Common common, string fromDate, string toDate);
        MyHttpResponseMessage GetTopSellingCategories(Common common, string fromDate, string toDate);
        MyHttpResponseMessage GetTopProfitableItems(Common common, string fromDate, string toDate);
        MyHttpResponseMessage GetInventoryOverview(Common common, string fromDate, string toDate);
    }
}
