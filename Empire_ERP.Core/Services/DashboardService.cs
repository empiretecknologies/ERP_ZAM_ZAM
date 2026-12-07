using Empire_ERP.Core.Entities;
using Empire_ERP.Core.Interfaces;

namespace Empire_ERP.Core.Services
{
    public class DashboardService : IDashboardService
    {
        public IDashboardRepository _dashboardRepository { get; set; }
        public DashboardService(IDashboardRepository dashboardRepository)
        {
            _dashboardRepository = dashboardRepository;
        }

        public MyHttpResponseMessage GetDashboard(Common common, string duration)
        {
            return _dashboardRepository.GetDashboard(common, duration);
        }

        public MyHttpResponseMessage GetCashBalance(Common common, string fromDate, string toDate)
        {
            return _dashboardRepository.GetCashBalance(common, fromDate, toDate);
        }

        public MyHttpResponseMessage GetBankBalance(Common common, string fromDate, string toDate)
        {
            return _dashboardRepository.GetBankBalance(common, fromDate, toDate);
        }

        public MyHttpResponseMessage GetReceivables(Common common, string fromDate, string toDate)
        {
            return _dashboardRepository.GetReceivables(common, fromDate, toDate);
        }

        public MyHttpResponseMessage GetCreditSales(Common common, string fromDate, string toDate)
        {
            return _dashboardRepository.GetCreditSales(common, fromDate, toDate);
        }

        public MyHttpResponseMessage GetCashSales(Common common, string fromDate, string toDate)
        {
            return _dashboardRepository.GetCashSales(common, fromDate, toDate);
        }

        public MyHttpResponseMessage GetExpenses(Common common, string fromDate, string toDate)
        {
            return _dashboardRepository.GetExpenses(common, fromDate, toDate);
        }

        public MyHttpResponseMessage GetNetProfit(Common common, string fromDate, string toDate)
        {
            return _dashboardRepository.GetNetProfit(common, fromDate, toDate);
        }

        public MyHttpResponseMessage GetInventoryValue(Common common, string fromDate, string toDate)
        {
            return _dashboardRepository.GetInventoryValue(common, fromDate, toDate);
        }

        public MyHttpResponseMessage GetSalesSummary(Common common, string fromDate, string toDate)
        {
            return _dashboardRepository.GetSalesSummary(common, fromDate, toDate);
        }

        public MyHttpResponseMessage GetCashVsCreditSales(Common common, string fromDate, string toDate)
        {
            return _dashboardRepository.GetCashVsCreditSales(common, fromDate, toDate);
        }

        public MyHttpResponseMessage GetSalesByCategory(Common common, string fromDate, string toDate)
        {
            return _dashboardRepository.GetSalesByCategory(common, fromDate, toDate);
        }

        public MyHttpResponseMessage GetTopSellingCategories(Common common, string fromDate, string toDate)
        {
            return _dashboardRepository.GetTopSellingCategories(common, fromDate, toDate);
        }

        public MyHttpResponseMessage GetTopProfitableItems(Common common, string fromDate, string toDate)
        {
            return _dashboardRepository.GetTopProfitableItems(common, fromDate, toDate);
        }

        public MyHttpResponseMessage GetInventoryOverview(Common common, string fromDate, string toDate)
        {
            return _dashboardRepository.GetInventoryOverview(common, fromDate, toDate);
        }
    }
}
