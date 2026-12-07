using Empire_ERP.Core.Entities;
using Empire_ERP.Core.Interfaces;
using Empire_ERP.Core.Services;
using Microsoft.Data.SqlClient;

namespace Empire_ERP.Infrastructure.Repositories
{
    public class DashboardRepository : IDashboardRepository
    {
        private static readonly string[] CategoryColors = new[]
        {
            "#055a87", "#7f76ff", "#f0ad4e", "#28a745", "#dc3545", "#17a2b8", "#6c757d", "#fd7e14"
        };

        private static readonly string[] CashCreditColors = new[] { "#055a87", "#7f76ff" };

        public MyHttpResponseMessage GetDashboard(Common common, string duration)
        {
            MyHttpResponseMessage response = new MyHttpResponseMessage();
            try
            {
                var selectedDuration = NormalizeDuration(duration);
                var now = Convert.ToDateTime(CommonService.GetDateTime("Pakistan Standard Time"));
                var model = new DashboardViewModel
                {
                    SelectedDuration = selectedDuration,
                    Durations = GetDurationOptions(),
                    DateRange = BuildDateRange(selectedDuration, now),
                    LastUpdated = now.ToString("dd MMM yyyy hh:mm tt"),
                    Kpis = new List<DashboardKpi>
                    {
                        new DashboardKpi { Key = "cashBalance", Title = "Cash Balance", Value = "Rs. 0", RawValue = 0, Format = "rs", Caption = "Cash in Hand", Icon = "fa-solid fa-money-bill-wave", Css = "kpi-green" },
                        new DashboardKpi { Key = "bankBalance", Title = "Bank Balance", Value = "Rs. 0", RawValue = 0, Format = "rs", Caption = "All Bank Accounts", Icon = "fa-solid fa-building-columns", Css = "kpi-blue" },
                        new DashboardKpi { Key = "receivables", Title = "Receivables", Value = "Rs. 0", RawValue = 0, Format = "rs", Caption = "Outstanding", Icon = "fa-solid fa-users", Css = "kpi-violet" },
                        new DashboardKpi { Key = "creditSales", Title = "Credit Sales", Value = "Rs. 0", RawValue = 0, Format = "rs", Caption = "On Credit", Icon = "fa-solid fa-credit-card", Css = "kpi-gold" },
                        new DashboardKpi { Key = "cashSales", Title = "Cash Sales", Value = "Rs. 0", RawValue = 0, Format = "rs", Caption = "Cash Received", Icon = "fa-solid fa-cart-shopping", Css = "kpi-blue" },
                        new DashboardKpi { Key = "expenses", Title = "Expenses", Value = "Rs. 0", RawValue = 0, Format = "rs", Caption = "Total Expenses", Icon = "fa-solid fa-file-invoice-dollar", Css = "kpi-red" },
                        new DashboardKpi { Key = "netProfit", Title = "Net Profit", Value = "Rs. 0", RawValue = 0, Format = "rs", Caption = "Net Profit", Icon = "fa-solid fa-arrow-trend-up", Css = "kpi-green" },
                        new DashboardKpi { Key = "inventoryValue", Title = "Inventory Value", Value = "Rs. 0", RawValue = 0, Format = "rs", Caption = "Total Stock Value", Icon = "fa-solid fa-cubes", Css = "kpi-blue" }
                    }
                };

                response.data = model;
                response.msg = "";
                response.msgType = 1;
            }
            catch (Exception ex)
            {
                response.msg = BuildErrorMessage(ex);
                response.msgType = 2;
            }
            return response;
        }

        // Cash Balance — DASHBOARD 153, column BALANCE
        public MyHttpResponseMessage GetCashBalance(Common common, string fromDate, string toDate)
        {
            return GetAmountByColumn(153, "BALANCE", common, fromDate, toDate);
        }

        // Bank Balance — DASHBOARD 154, column BALANCE
        public MyHttpResponseMessage GetBankBalance(Common common, string fromDate, string toDate)
        {
            return GetAmountByColumn(154, "BALANCE", common, fromDate, toDate);
        }

        // Receivables — DASHBOARD 155, column BALANCE
        public MyHttpResponseMessage GetReceivables(Common common, string fromDate, string toDate)
        {
            return GetAmountByColumn(155, "BALANCE", common, fromDate, toDate);
        }

        // Credit Sales — DASHBOARD 156, column BALANCE
        public MyHttpResponseMessage GetCreditSales(Common common, string fromDate, string toDate)
        {
            return GetAmountByColumn(156, "BALANCE", common, fromDate, toDate);
        }

        // Cash Sales — DASHBOARD 157, column BALANCE
        public MyHttpResponseMessage GetCashSales(Common common, string fromDate, string toDate)
        {
            return GetAmountByColumn(157, "BALANCE", common, fromDate, toDate);
        }

        // Expenses — DASHBOARD 158, column BALANCE
        public MyHttpResponseMessage GetExpenses(Common common, string fromDate, string toDate)
        {
            return GetAmountByColumn(158, "BALANCE", common, fromDate, toDate);
        }

        // Net Profit — DASHBOARD 159, column AMOUNT
        public MyHttpResponseMessage GetNetProfit(Common common, string fromDate, string toDate)
        {
            return GetAmountByColumn(159, "AMOUNT", common, fromDate, toDate);
        }

        // Inventory Value — DASHBOARD 160, column AMOUNT
        public MyHttpResponseMessage GetInventoryValue(Common common, string fromDate, string toDate)
        {
            return GetAmountByColumn(160, "AMOUNT", common, fromDate, toDate);
        }

        // Sales Summary — DASHBOARD 161
        public MyHttpResponseMessage GetSalesSummary(Common common, string fromDate, string toDate)
        {
            MyHttpResponseMessage response = new MyHttpResponseMessage();
            try
            {
                var summary = new DashboardSalesSummary();
                using (SqlConnection connection = new SqlConnection(new SQLService().getconnstring()))
                {
                    string query = $"EXEC DASHBOARD 161,'{fromDate}','{toDate}','{common.Branch}','{common.Period}'";
                    SqlCommand command = new SqlCommand(query, connection);
                    command.CommandTimeout = 120;
                    connection.Open();
                    SqlDataReader reader = command.ExecuteReader();
                    if (reader.Read())
                    {
                        summary.TotalSales = ReadDecimal(reader, "TOTAL_SALES");
                        summary.CashSales = ReadDecimal(reader, "CASH_SALES");
                        summary.CashPercentage = ReadDecimal(reader, "CASH_PERCENTAGE");
                        summary.CreditSales = ReadDecimal(reader, "CREDIT_SALES");
                        summary.CreditPercentage = ReadDecimal(reader, "CREDIT_PERCENTAGE");
                        summary.SalesReturn = ReadDecimal(reader, "SALES_RETURN");
                        summary.NetSales = ReadDecimal(reader, "NET_SALES");
                        summary.TotalInvoices = ReadDecimal(reader, "TOTAL_INVOICES");
                    }
                    reader.Close();
                }

                response.data = summary;
                response.msg = "";
                response.msgType = 1;
            }
            catch (Exception ex)
            {
                response.msg = BuildErrorMessage(ex);
                response.msgType = 2;
            }
            return response;
        }

        // Cash vs Credit Sales — DASHBOARD 162
        public MyHttpResponseMessage GetCashVsCreditSales(Common common, string fromDate, string toDate)
        {
            MyHttpResponseMessage response = new MyHttpResponseMessage();
            try
            {
                var points = new List<DashboardChartPoint>();
                decimal totalSales = 0;
                using (SqlConnection connection = new SqlConnection(new SQLService().getconnstring()))
                {
                    string query = $"EXEC DASHBOARD 162,'{fromDate}','{toDate}','{common.Branch}','{common.Period}'";
                    SqlCommand command = new SqlCommand(query, connection);
                    command.CommandTimeout = 120;
                    connection.Open();
                    SqlDataReader reader = command.ExecuteReader();
                    int colorIndex = 0;
                    while (reader.Read())
                    {
                        if (totalSales == 0)
                        {
                            totalSales = ReadDecimal(reader, "TOTAL_SALES");
                        }
                        points.Add(new DashboardChartPoint
                        {
                            Label = Convert.ToString(reader["SALE_TYPE"]),
                            Value = ReadDecimal(reader, "AMOUNT"),
                            Percentage = ReadDecimal(reader, "PERCENTAGE"),
                            Color = CashCreditColors[colorIndex % CashCreditColors.Length]
                        });
                        colorIndex++;
                    }
                    reader.Close();
                }

                response.data = new { totalSales = totalSales, items = points };
                response.msg = "";
                response.msgType = 1;
            }
            catch (Exception ex)
            {
                response.msg = BuildErrorMessage(ex);
                response.msgType = 2;
            }
            return response;
        }

        // Sales by Category — DASHBOARD 163
        public MyHttpResponseMessage GetSalesByCategory(Common common, string fromDate, string toDate)
        {
            MyHttpResponseMessage response = new MyHttpResponseMessage();
            try
            {
                var points = new List<DashboardChartPoint>();
                decimal totalSales = 0;
                using (SqlConnection connection = new SqlConnection(new SQLService().getconnstring()))
                {
                    string query = $"EXEC DASHBOARD 163,'{fromDate}','{toDate}','{common.Branch}','{common.Period}'";
                    SqlCommand command = new SqlCommand(query, connection);
                    command.CommandTimeout = 120;
                    connection.Open();
                    SqlDataReader reader = command.ExecuteReader();
                    int colorIndex = 0;
                    while (reader.Read())
                    {
                        if (totalSales == 0)
                        {
                            totalSales = ReadDecimal(reader, "TOTAL_SALES");
                        }
                        points.Add(new DashboardChartPoint
                        {
                            Label = Convert.ToString(reader["CATEGORY"]),
                            Value = ReadDecimal(reader, "AMOUNT"),
                            Percentage = ReadDecimal(reader, "PERCENTAGE"),
                            Color = CategoryColors[colorIndex % CategoryColors.Length]
                        });
                        colorIndex++;
                    }
                    reader.Close();
                }

                response.data = new { totalSales = totalSales, items = points };
                response.msg = "";
                response.msgType = 1;
            }
            catch (Exception ex)
            {
                response.msg = BuildErrorMessage(ex);
                response.msgType = 2;
            }
            return response;
        }

        // Top Selling Categories — DASHBOARD 164
        public MyHttpResponseMessage GetTopSellingCategories(Common common, string fromDate, string toDate)
        {
            MyHttpResponseMessage response = new MyHttpResponseMessage();
            try
            {
                var rows = new List<DashboardCategoryRow>();
                using (SqlConnection connection = new SqlConnection(new SQLService().getconnstring()))
                {
                    string query = $"EXEC DASHBOARD 164,'{fromDate}','{toDate}','{common.Branch}','{common.Period}'";
                    SqlCommand command = new SqlCommand(query, connection);
                    command.CommandTimeout = 120;
                    connection.Open();
                    SqlDataReader reader = command.ExecuteReader();
                    while (reader.Read())
                    {
                        rows.Add(new DashboardCategoryRow
                        {
                            Rank = reader["RANK"] == DBNull.Value ? 0 : Convert.ToInt32(reader["RANK"]),
                            Category = Convert.ToString(reader["CATEGORY"]),
                            SalesAmount = ReadDecimal(reader, "SALES_AMOUNT"),
                            Share = ReadDecimal(reader, "SHARE")
                        });
                    }
                    reader.Close();
                }

                response.data = rows;
                response.msg = "";
                response.msgType = 1;
            }
            catch (Exception ex)
            {
                response.msg = BuildErrorMessage(ex);
                response.msgType = 2;
            }
            return response;
        }

        // Top Profitable Items — DASHBOARD 165
        public MyHttpResponseMessage GetTopProfitableItems(Common common, string fromDate, string toDate)
        {
            MyHttpResponseMessage response = new MyHttpResponseMessage();
            try
            {
                var rows = new List<DashboardProfitableItemRow>();
                using (SqlConnection connection = new SqlConnection(new SQLService().getconnstring()))
                {
                    string query = $"EXEC DASHBOARD 165,'{fromDate}','{toDate}','{common.Branch}','{common.Period}'";
                    SqlCommand command = new SqlCommand(query, connection);
                    command.CommandTimeout = 120;
                    connection.Open();
                    SqlDataReader reader = command.ExecuteReader();
                    while (reader.Read())
                    {
                        rows.Add(new DashboardProfitableItemRow
                        {
                            Rank = reader["RANK"] == DBNull.Value ? 0 : Convert.ToInt32(reader["RANK"]),
                            Item = Convert.ToString(reader["ITEM"]),
                            Sales = ReadDecimal(reader, "SALES"),
                            Profit = ReadDecimal(reader, "PROFIT"),
                            Margin = ReadDecimal(reader, "MARGIN")
                        });
                    }
                    reader.Close();
                }

                response.data = rows;
                response.msg = "";
                response.msgType = 1;
            }
            catch (Exception ex)
            {
                response.msg = BuildErrorMessage(ex);
                response.msgType = 2;
            }
            return response;
        }

        // Inventory Overview — DASHBOARD 166
        public MyHttpResponseMessage GetInventoryOverview(Common common, string fromDate, string toDate)
        {
            MyHttpResponseMessage response = new MyHttpResponseMessage();
            try
            {
                var overview = new DashboardInventoryOverview();
                using (SqlConnection connection = new SqlConnection(new SQLService().getconnstring()))
                {
                    string query = $"EXEC DASHBOARD 166,'{fromDate}','{toDate}','{common.Branch}','{common.Period}'";
                    SqlCommand command = new SqlCommand(query, connection);
                    command.CommandTimeout = 120;
                    connection.Open();
                    SqlDataReader reader = command.ExecuteReader();
                    if (reader.Read())
                    {
                        overview.TotalStockQty = ReadDecimal(reader, "TOTAL_STOCK_QTY");
                        overview.StockValue = ReadDecimal(reader, "STOCK_VALUE");
                        overview.LowStockItems = reader["LOW_STOCK_ITEMS"] == DBNull.Value ? 0 : Convert.ToInt32(reader["LOW_STOCK_ITEMS"]);
                        overview.OutOfStockItems = reader["OUT_OF_STOCK_ITEMS"] == DBNull.Value ? 0 : Convert.ToInt32(reader["OUT_OF_STOCK_ITEMS"]);
                    }
                    reader.Close();
                }

                response.data = overview;
                response.msg = "";
                response.msgType = 1;
            }
            catch (Exception ex)
            {
                response.msg = BuildErrorMessage(ex);
                response.msgType = 2;
            }
            return response;
        }

        private MyHttpResponseMessage GetAmountByColumn(int reportNo, string columnName, Common common, string fromDate, string toDate)
        {
            MyHttpResponseMessage response = new MyHttpResponseMessage();
            try
            {
                decimal amount = 0;
                using (SqlConnection connection = new SqlConnection(new SQLService().getconnstring()))
                {
                    string query = $"EXEC DASHBOARD {reportNo},'{fromDate}','{toDate}','{common.Branch}','{common.Period}'";
                    SqlCommand command = new SqlCommand(query, connection);
                    command.CommandTimeout = 120;
                    connection.Open();
                    SqlDataReader reader = command.ExecuteReader();
                    if (reader.Read())
                    {
                        amount = reader[columnName] == DBNull.Value ? 0 : Convert.ToDecimal(reader[columnName]);
                    }
                    reader.Close();
                }

                response.data = new
                {
                    value = amount,
                    display = FormatRs(amount)
                };
                response.msg = "";
                response.msgType = 1;
            }
            catch (Exception ex)
            {
                response.msg = BuildErrorMessage(ex);
                response.msgType = 2;
            }
            return response;
        }

        private static string FormatRs(decimal amount)
        {
            decimal abs = Math.Abs(Math.Round(amount, MidpointRounding.AwayFromZero));
            string text = "Rs. " + abs.ToString("N0");
            return amount < 0 ? "(" + text + ")" : text;
        }

        private static decimal ReadDecimal(SqlDataReader reader, string column)
        {
            return reader[column] == DBNull.Value ? 0 : Convert.ToDecimal(reader[column]);
        }

        private static string BuildErrorMessage(Exception ex)
        {
            string message = ex.Message;
            if (ex.InnerException != null)
            {
                message += "<br/>" + ex.InnerException.Message;
            }
            return message;
        }

        private static string NormalizeDuration(string? duration)
        {
            return duration switch
            {
                "Today" or "Week" or "Month" or "ThisMonth" or "Last3Months" or "Last6Months" => duration,
                _ => "Month"
            };
        }

        private static List<DashboardDurationOption> GetDurationOptions()
        {
            return new List<DashboardDurationOption>
            {
                new DashboardDurationOption { Key = "Today", Text = "Today" },
                new DashboardDurationOption { Key = "Week", Text = "Week" },
                new DashboardDurationOption { Key = "Month", Text = "Month" },
                new DashboardDurationOption { Key = "ThisMonth", Text = "This Month" },
                new DashboardDurationOption { Key = "Last3Months", Text = "Last 3 Months" },
                new DashboardDurationOption { Key = "Last6Months", Text = "Last 6 Months" }
            };
        }

        private static string BuildDateRange(string duration, DateTime now)
        {
            DateTime start = duration switch
            {
                "Today" => now.Date,
                "Week" => now.Date.AddDays(-6),
                "Month" => now.Date.AddMonths(-1).AddDays(1),
                "ThisMonth" => new DateTime(now.Year, now.Month, 1),
                "Last3Months" => now.Date.AddMonths(-3).AddDays(1),
                "Last6Months" => now.Date.AddMonths(-6).AddDays(1),
                _ => now.Date.AddMonths(-1).AddDays(1)
            };
            return $"{start:dd MMM yyyy} - {now:dd MMM yyyy}";
        }
    }
}
