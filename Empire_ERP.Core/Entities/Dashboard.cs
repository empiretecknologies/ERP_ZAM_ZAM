namespace Empire_ERP.Core.Entities
{
    public class DashboardViewModel
    {
        public string? DateRange { get; set; }
        public string? LastUpdated { get; set; }
        public string? SelectedDuration { get; set; }
        public List<DashboardDurationOption> Durations { get; set; } = new List<DashboardDurationOption>();
        public List<DashboardKpi> Kpis { get; set; } = new List<DashboardKpi>();
    }

    public class DashboardDurationOption
    {
        public string? Key { get; set; }
        public string? Text { get; set; }
    }

    public class DashboardKpi
    {
        public string? Key { get; set; }
        public string? Title { get; set; }
        public string? Value { get; set; }
        public decimal RawValue { get; set; }
        public string? Caption { get; set; }
        public string? Icon { get; set; }
        public string? Css { get; set; }
        public string? Format { get; set; }
    }

    public class DashboardChartPoint
    {
        public string? Label { get; set; }
        public decimal Value { get; set; }
        public decimal Percentage { get; set; }
        public string? Color { get; set; }
    }

    public class DashboardCategoryRow
    {
        public int Rank { get; set; }
        public string? Category { get; set; }
        public decimal SalesAmount { get; set; }
        public decimal Share { get; set; }
    }

    public class DashboardProfitableItemRow
    {
        public int Rank { get; set; }
        public string? Item { get; set; }
        public decimal Sales { get; set; }
        public decimal Profit { get; set; }
        public decimal Margin { get; set; }
    }

    public class DashboardSalesSummary
    {
        public decimal TotalSales { get; set; }
        public decimal CashSales { get; set; }
        public decimal CashPercentage { get; set; }
        public decimal CreditSales { get; set; }
        public decimal CreditPercentage { get; set; }
        public decimal SalesReturn { get; set; }
        public decimal NetSales { get; set; }
        public decimal TotalInvoices { get; set; }
    }

    public class DashboardInventoryOverview
    {
        public decimal TotalStockQty { get; set; }
        public decimal StockValue { get; set; }
        public int LowStockItems { get; set; }
        public int OutOfStockItems { get; set; }
    }
}
