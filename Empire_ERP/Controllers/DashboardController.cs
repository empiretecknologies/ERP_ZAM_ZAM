using Empire_ERP.Core.Entities;
using Empire_ERP.Core.Interfaces;
using Empire_ERP.Helpers;
using Microsoft.AspNetCore.Mvc;

namespace Empire_ERP.Controllers
{
    [CheckSession]
    public class DashboardController : BaseController
    {
        public IDashboardService _dashboardService { get; set; }
        public DashboardController(IDashboardService dashboardService, IMenuService menuService, IBaseService baseService) : base(menuService, baseService)
        {
            _dashboardService = dashboardService;
        }

        [HttpGet]
        public IActionResult Index(string duration = "Month")
        {
            if (!CommonHelper.HasDashboardAccess(HttpContext))
            {
                return StatusCode(StatusCodes.Status403Forbidden);
            }
            var data = _dashboardService.GetDashboard(CommonHelper.GetValues(HttpContext), duration);
            return PartialView((DashboardViewModel)data.data);
        }

        [HttpGet]
        public JsonResult GetCashBalance(string fromDate, string toDate)
        {
            return JsonWidget(_dashboardService.GetCashBalance, fromDate, toDate);
        }

        [HttpGet]
        public JsonResult GetBankBalance(string fromDate, string toDate)
        {
            return JsonWidget(_dashboardService.GetBankBalance, fromDate, toDate);
        }

        [HttpGet]
        public JsonResult GetReceivables(string fromDate, string toDate)
        {
            return JsonWidget(_dashboardService.GetReceivables, fromDate, toDate);
        }

        [HttpGet]
        public JsonResult GetCreditSales(string fromDate, string toDate)
        {
            return JsonWidget(_dashboardService.GetCreditSales, fromDate, toDate);
        }

        [HttpGet]
        public JsonResult GetCashSales(string fromDate, string toDate)
        {
            return JsonWidget(_dashboardService.GetCashSales, fromDate, toDate);
        }

        [HttpGet]
        public JsonResult GetExpenses(string fromDate, string toDate)
        {
            return JsonWidget(_dashboardService.GetExpenses, fromDate, toDate);
        }

        [HttpGet]
        public JsonResult GetNetProfit(string fromDate, string toDate)
        {
            return JsonWidget(_dashboardService.GetNetProfit, fromDate, toDate);
        }

        [HttpGet]
        public JsonResult GetInventoryValue(string fromDate, string toDate)
        {
            return JsonWidget(_dashboardService.GetInventoryValue, fromDate, toDate);
        }

        [HttpGet]
        public JsonResult GetSalesSummary(string fromDate, string toDate)
        {
            return JsonWidget(_dashboardService.GetSalesSummary, fromDate, toDate);
        }

        [HttpGet]
        public JsonResult GetCashVsCreditSales(string fromDate, string toDate)
        {
            return JsonWidget(_dashboardService.GetCashVsCreditSales, fromDate, toDate);
        }

        [HttpGet]
        public JsonResult GetSalesByCategory(string fromDate, string toDate)
        {
            return JsonWidget(_dashboardService.GetSalesByCategory, fromDate, toDate);
        }

        [HttpGet]
        public JsonResult GetTopSellingCategories(string fromDate, string toDate)
        {
            return JsonWidget(_dashboardService.GetTopSellingCategories, fromDate, toDate);
        }

        [HttpGet]
        public JsonResult GetTopProfitableItems(string fromDate, string toDate)
        {
            return JsonWidget(_dashboardService.GetTopProfitableItems, fromDate, toDate);
        }

        [HttpGet]
        public JsonResult GetInventoryOverview(string fromDate, string toDate)
        {
            return JsonWidget(_dashboardService.GetInventoryOverview, fromDate, toDate);
        }

        private JsonResult JsonWidget(Func<Common, string, string, MyHttpResponseMessage> action, string fromDate, string toDate)
        {
            if (!CommonHelper.HasDashboardAccess(HttpContext))
            {
                return Json(new MyHttpResponseMessage { msgType = 2, msg = "Access denied" });
            }
            var data = action(CommonHelper.GetValues(HttpContext), fromDate, toDate);
            return Json(data);
        }
    }
}
