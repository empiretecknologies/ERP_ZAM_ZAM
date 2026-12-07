var empr_Dashboard = {
    data: null,

    init: function () {
        var raw = $('#emprDashboard').data('chart');
        if (!raw) {
            return;
        }
        empr_Dashboard.data = raw;
        empr_Dashboard.InitDurationDDL();
        empr_Dashboard.bindRefresh();
        empr_Dashboard.loadAllWidgets();
    },

    loadAllWidgets: function () {
        empr_Dashboard.loadKpis();
        empr_Dashboard.loadSalesSummary();
        empr_Dashboard.loadCashVsCredit();
        empr_Dashboard.loadSalesByCategory();
        empr_Dashboard.loadTopCategories();
        empr_Dashboard.loadTopItems();
        empr_Dashboard.loadInventoryOverview();
    },

    getSelectedDuration: function () {
        var duration = 'Month';
        var instance = $('#dashDuration').dxSelectBox('instance');
        if (instance) {
            duration = instance.option('value') || 'Month';
        } else if (empr_Dashboard.data && empr_Dashboard.data.SelectedDuration) {
            duration = empr_Dashboard.data.SelectedDuration;
        }
        return duration;
    },

    getDateRangeParams: function () {
        var text = ($('.dash-date span').text() || '').trim();
        var parts = text.split(' - ');
        if (parts.length !== 2) {
            return null;
        }
        var fromDate = empr_Dashboard.parseDashDateToIso(parts[0].trim());
        var toDate = empr_Dashboard.parseDashDateToIso(parts[1].trim());
        if (!fromDate || !toDate) {
            return null;
        }
        return { fromDate: fromDate, toDate: toDate };
    },

    getQueryString: function () {
        var dates = empr_Dashboard.getDateRangeParams();
        if (!dates) {
            return '';
        }
        return 'fromDate=' + encodeURIComponent(dates.fromDate) + '&toDate=' + encodeURIComponent(dates.toDate);
    },

    parseDashDateToIso: function (text) {
        var months = { Jan: 0, Feb: 1, Mar: 2, Apr: 3, May: 4, Jun: 5, Jul: 6, Aug: 7, Sep: 8, Oct: 9, Nov: 10, Dec: 11 };
        var bits = text.split(/\s+/);
        if (bits.length !== 3) {
            return null;
        }
        var day = parseInt(bits[0], 10);
        var month = months[bits[1]];
        var year = parseInt(bits[2], 10);
        if (isNaN(day) || month === undefined || isNaN(year)) {
            return null;
        }
        var d = new Date(year, month, day);
        var mm = ('0' + (d.getMonth() + 1)).slice(-2);
        var dd = ('0' + d.getDate()).slice(-2);
        return d.getFullYear() + '-' + mm + '-' + dd;
    },

    InitDurationDDL: function () {
        var durations = empr_Dashboard.data.Durations || [];
        var selected = empr_Dashboard.data.SelectedDuration || 'Month';
        $('#dashDuration').dxSelectBox({
            dataSource: durations,
            valueExpr: 'Key',
            displayExpr: 'Text',
            value: selected,
            width: '100%',
            height: 40,
            dropDownOptions: { height: 'auto' },
            onValueChanged: function (e) {
                if (e.value) {
                    empr_Dashboard.updateDateRangeLabel(e.value);
                }
            }
        });
    },

    updateDateRangeLabel: function (duration) {
        var now = new Date();
        now.setHours(0, 0, 0, 0);
        var start = new Date(now);

        if (duration === 'Today') {
            start = new Date(now);
        } else if (duration === 'Week') {
            start.setDate(start.getDate() - 6);
        } else if (duration === 'Month') {
            start.setMonth(start.getMonth() - 1);
            start.setDate(start.getDate() + 1);
        } else if (duration === 'ThisMonth') {
            start = new Date(now.getFullYear(), now.getMonth(), 1);
        } else if (duration === 'Last3Months') {
            start.setMonth(start.getMonth() - 3);
            start.setDate(start.getDate() + 1);
        } else if (duration === 'Last6Months') {
            start.setMonth(start.getMonth() - 6);
            start.setDate(start.getDate() + 1);
        } else {
            start.setMonth(start.getMonth() - 1);
            start.setDate(start.getDate() + 1);
        }

        $('.dash-date span').text(empr_Dashboard.formatDashDate(start) + ' - ' + empr_Dashboard.formatDashDate(now));
    },

    formatDashDate: function (date) {
        var months = ['Jan', 'Feb', 'Mar', 'Apr', 'May', 'Jun', 'Jul', 'Aug', 'Sep', 'Oct', 'Nov', 'Dec'];
        var day = ('0' + date.getDate()).slice(-2);
        return day + ' ' + months[date.getMonth()] + ' ' + date.getFullYear();
    },

    bindRefresh: function () {
        $('.dash-refresh').off('click.emprDashboard').on('click.emprDashboard', function (e) {
            e.preventDefault();
            empr_Dashboard.refresh();
        });
    },

    refresh: function () {
        var duration = empr_Dashboard.getSelectedDuration();
        $('#Loader').css('display', 'flex').show();
        $('#dashboardContent').load('/Dashboard/Index?duration=' + encodeURIComponent(duration), function (response, status) {
            if (status === 'success') {
                empr_Dashboard.init();
            }
            $('#Loader').hide();
        });
    },

    loadKpis: function () {
        var qs = empr_Dashboard.getQueryString();
        empr_Dashboard.loadDynamicKpi('cashBalance', '/Dashboard/GetCashBalance?' + qs);
        empr_Dashboard.loadDynamicKpi('bankBalance', '/Dashboard/GetBankBalance?' + qs);
        empr_Dashboard.loadDynamicKpi('receivables', '/Dashboard/GetReceivables?' + qs);
        empr_Dashboard.loadDynamicKpi('creditSales', '/Dashboard/GetCreditSales?' + qs);
        empr_Dashboard.loadDynamicKpi('cashSales', '/Dashboard/GetCashSales?' + qs);
        empr_Dashboard.loadDynamicKpi('expenses', '/Dashboard/GetExpenses?' + qs);
        empr_Dashboard.loadDynamicKpi('netProfit', '/Dashboard/GetNetProfit?' + qs);
        empr_Dashboard.loadDynamicKpi('inventoryValue', '/Dashboard/GetInventoryValue?' + qs);
    },

    loadDynamicKpi: function (key, url) {
        var $card = $('.dash-kpi[data-kpi="' + key + '"]');
        if (!$card.length) {
            return;
        }
        var $value = $card.find('.dash-kpi-value');
        var $loader = $card.find('.dash-kpi-loader');
        var format = $card.data('format') || 'rs';
        $loader.show();
        $value.text(empr_Dashboard.formatRs(0)).attr('data-raw', '0').removeClass('is-negative');

        var xhr = ajaxHelper.ajaxGetJson(url, function (data) {
            $loader.hide();
            var amount = 0;
            if (data && data.msgType == 1 && data.data) {
                var raw = data.data.value != null ? data.data.value : data.data.Value;
                amount = parseFloat(raw);
                if (isNaN(amount)) {
                    amount = 0;
                }
            }
            $value.attr('data-raw', amount);
            empr_Dashboard.animateCounter($value, amount, format);
        }, false, true);

        if (xhr && xhr.fail) {
            xhr.fail(function () {
                $loader.hide();
                $value.attr('data-raw', '0');
                empr_Dashboard.animateCounter($value, 0, format);
            });
        }
    },

    animateCounter: function ($el, target, format) {
        if (!$el || !$el.length) {
            return;
        }
        target = Number(target);
        if (isNaN(target)) {
            target = 0;
        }
        var duration = 900;
        var start = 0;
        var startTime = null;

        function applyValue(val) {
            $el.text(empr_Dashboard.formatRs(val));
            if (val < 0) {
                $el.addClass('is-negative');
            } else {
                $el.removeClass('is-negative');
            }
        }

        function step(timestamp) {
            if (!startTime) {
                startTime = timestamp;
            }
            var progress = Math.min((timestamp - startTime) / duration, 1);
            var eased = 1 - Math.pow(1 - progress, 3);
            var current = start + (target - start) * eased;
            applyValue(current);
            if (progress < 1) {
                window.requestAnimationFrame(step);
            } else {
                applyValue(target);
            }
        }

        window.requestAnimationFrame(step);
    },

    formatRs: function (value) {
        var n = Math.round(Number(value) || 0);
        var abs = Math.abs(n).toLocaleString('en-US');
        if (n < 0) {
            return '(Rs. ' + abs + ')';
        }
        return 'Rs. ' + abs;
    },

    formatPct: function (value) {
        var n = Number(value);
        if (isNaN(n)) {
            n = 0;
        }
        return n.toFixed(1) + '%';
    },

    formatNumber: function (value) {
        var n = Math.round(Number(value) || 0);
        return Math.abs(n).toLocaleString('en-US');
    },

    loadSalesSummary: function () {
        var qs = empr_Dashboard.getQueryString();
        var $loader = $('.dash-card-sales-summary .dash-chart-loader');
        $loader.show();

        var xhr = ajaxHelper.ajaxGetJson('/Dashboard/GetSalesSummary?' + qs, function (data) {
            $loader.hide();
            var s = (data && data.msgType == 1 && data.data) ? data.data : {};
            var totalSales = parseFloat(s.totalSales != null ? s.totalSales : s.TotalSales) || 0;
            var cashSales = parseFloat(s.cashSales != null ? s.cashSales : s.CashSales) || 0;
            var cashPct = parseFloat(s.cashPercentage != null ? s.cashPercentage : s.CashPercentage) || 0;
            var creditSales = parseFloat(s.creditSales != null ? s.creditSales : s.CreditSales) || 0;
            var creditPct = parseFloat(s.creditPercentage != null ? s.creditPercentage : s.CreditPercentage) || 0;
            var salesReturn = parseFloat(s.salesReturn != null ? s.salesReturn : s.SalesReturn) || 0;
            var netSales = parseFloat(s.netSales != null ? s.netSales : s.NetSales) || 0;
            var totalInvoices = parseFloat(s.totalInvoices != null ? s.totalInvoices : s.TotalInvoices) || 0;

            $('#ssTotalSales').text(empr_Dashboard.formatRs(totalSales));
            $('#ssCashSales').text(empr_Dashboard.formatRs(cashSales));
            $('#ssCashPct').text(empr_Dashboard.formatPct(cashPct));
            $('#ssCreditSales').text(empr_Dashboard.formatRs(creditSales));
            $('#ssCreditPct').text(empr_Dashboard.formatPct(creditPct));
            $('#ssSalesReturn').text(empr_Dashboard.formatRs(salesReturn)).addClass('dash-neg');
            $('#ssNetSales').text(empr_Dashboard.formatRs(netSales));
            $('#ssTotalInvoices').text(empr_Dashboard.formatNumber(totalInvoices));
        }, false, true);

        if (xhr && xhr.fail) {
            xhr.fail(function () {
                $loader.hide();
            });
        }
    },

    loadCashVsCredit: function () {
        var qs = empr_Dashboard.getQueryString();
        var $loader = $('.dash-card-cash-credit .dash-chart-loader');
        $loader.show();

        var xhr = ajaxHelper.ajaxGetJson('/Dashboard/GetCashVsCreditSales?' + qs, function (data) {
            $loader.hide();
            var items = [];
            var total = 0;
            if (data && data.msgType == 1 && data.data) {
                var rawItems = data.data.items || data.data.Items || [];
                items = rawItems.map(function (p) {
                    return {
                        Label: p.label != null ? p.label : p.Label,
                        Value: p.value != null ? p.value : p.Value,
                        Percentage: p.percentage != null ? p.percentage : p.Percentage,
                        Color: p.color != null ? p.color : p.Color
                    };
                });
                total = parseFloat(data.data.totalSales != null ? data.data.totalSales : data.data.TotalSales) || 0;
            }
            $('#dashCashCreditTotal').text(empr_Dashboard.formatRs(total));
            empr_Dashboard.renderLegend('#dashCashCreditLegend', items);
            empr_Dashboard.initDonut('#dashCashCreditChart', items);
        }, false, true);

        if (xhr && xhr.fail) {
            xhr.fail(function () {
                $loader.hide();
                $('#dashCashCreditTotal').text('Rs. 0');
                empr_Dashboard.renderLegend('#dashCashCreditLegend', []);
                empr_Dashboard.initDonut('#dashCashCreditChart', []);
            });
        }
    },

    loadSalesByCategory: function () {
        var qs = empr_Dashboard.getQueryString();
        var $loader = $('.dash-card-sales-category .dash-chart-loader');
        $loader.show();

        var xhr = ajaxHelper.ajaxGetJson('/Dashboard/GetSalesByCategory?' + qs, function (data) {
            $loader.hide();
            var items = [];
            var total = 0;
            if (data && data.msgType == 1 && data.data) {
                var rawItems = data.data.items || data.data.Items || [];
                items = rawItems.map(function (p) {
                    return {
                        Label: p.label != null ? p.label : p.Label,
                        Value: p.value != null ? p.value : p.Value,
                        Percentage: p.percentage != null ? p.percentage : p.Percentage,
                        Color: p.color != null ? p.color : p.Color
                    };
                });
                total = parseFloat(data.data.totalSales != null ? data.data.totalSales : data.data.TotalSales) || 0;
            }
            $('#dashCategoryTotal').text(empr_Dashboard.formatRs(total));
            empr_Dashboard.renderLegend('#dashSalesCategoryLegend', items);
            empr_Dashboard.initDonut('#dashSalesCategoryChart', items);
        }, false, true);

        if (xhr && xhr.fail) {
            xhr.fail(function () {
                $loader.hide();
                $('#dashCategoryTotal').text('Rs. 0');
                empr_Dashboard.renderLegend('#dashSalesCategoryLegend', []);
                empr_Dashboard.initDonut('#dashSalesCategoryChart', []);
            });
        }
    },

    renderLegend: function (selector, items) {
        var $legend = $(selector);
        if (!$legend.length) {
            return;
        }
        $legend.empty();
        (items || []).forEach(function (item) {
            var label = $('<div/>').text(item.Label || '').html();
            var color = item.Color || '#055a87';
            var amount = empr_Dashboard.formatRs(item.Value);
            var pct = empr_Dashboard.formatPct(item.Percentage);
            $legend.append(
                '<li>' +
                '<i class="dot" style="background:' + color + '"></i>' +
                '<div class="dash-legend-text">' +
                '<span class="dash-legend-label">' + label + '</span>' +
                '<strong class="dash-legend-value">' + amount + '</strong>' +
                '<span class="dash-legend-pct">' + pct + '</span>' +
                '</div>' +
                '</li>'
            );
        });
    },

    initDonut: function (selector, items) {
        var $chart = $(selector);
        if (!$chart.length) {
            return;
        }
        if ($chart.data('dxPieChart')) {
            $chart.dxPieChart('dispose');
        }
        $chart.dxPieChart({
            type: 'doughnut',
            dataSource: items || [],
            series: [{
                argumentField: 'Label',
                valueField: 'Value',
                label: { visible: false }
            }],
            legend: { visible: false },
            tooltip: {
                enabled: true,
                customizeTooltip: function (arg) {
                    var pct = 0;
                    var point = (items || []).find(function (x) { return x.Label === arg.argument; });
                    if (point) {
                        pct = point.Percentage;
                    }
                    return {
                        text: arg.argument + '<br/>' + empr_Dashboard.formatRs(arg.value) + ' (' + empr_Dashboard.formatPct(pct) + ')'
                    };
                }
            },
            customizePoint: function () {
                var point = (items || [])[this.index];
                if (point && point.Color) {
                    return { color: point.Color };
                }
                return {};
            },
            export: { enabled: false }
        });
    },

    loadTopCategories: function () {
        var qs = empr_Dashboard.getQueryString();
        var $loader = $('.dash-card-top-categories .dash-chart-loader');
        $loader.show();

        var xhr = ajaxHelper.ajaxGetJson('/Dashboard/GetTopSellingCategories?' + qs, function (data) {
            $loader.hide();
            var rows = [];
            if (data && data.msgType == 1 && data.data) {
                rows = (data.data || []).map(function (r) {
                    return {
                        Rank: r.rank != null ? r.rank : r.Rank,
                        Category: r.category != null ? r.category : r.Category,
                        SalesAmount: r.salesAmount != null ? r.salesAmount : r.SalesAmount,
                        Share: r.share != null ? r.share : r.Share
                    };
                });
            }
            empr_Dashboard.data.TopCategories = rows;
            empr_Dashboard.renderTopCategoriesTable('#dashTopCategories', rows.slice(0, 5));
            empr_Dashboard.renderTopCategoriesTable('#dashTopCategoriesAll', rows);
            $('#dashTopCategoriesSearch').val('');
        }, false, true);

        if (xhr && xhr.fail) {
            xhr.fail(function () {
                $loader.hide();
                empr_Dashboard.data.TopCategories = [];
                empr_Dashboard.renderTopCategoriesTable('#dashTopCategories', []);
                empr_Dashboard.renderTopCategoriesTable('#dashTopCategoriesAll', []);
            });
        }

        $('.dash-top-categories-viewall').off('click.emprDashboard').on('click.emprDashboard', function (e) {
            e.preventDefault();
            empr_Dashboard.showModal('dashTopCategoriesModal');
        });

        $('#dashTopCategoriesSearch').off('input.emprDashboard').on('input.emprDashboard', function () {
            var q = ($(this).val() || '').toString().toLowerCase();
            var rows = empr_Dashboard.data.TopCategories || [];
            if (q) {
                rows = rows.filter(function (r) {
                    return String(r.Category || '').toLowerCase().indexOf(q) >= 0
                        || String(r.Rank || '').indexOf(q) >= 0
                        || String(r.SalesAmount || '').indexOf(q) >= 0
                        || String(r.Share || '').indexOf(q) >= 0;
                });
            }
            empr_Dashboard.renderTopCategoriesTable('#dashTopCategoriesAll', rows);
        });
    },

    renderTopCategoriesTable: function (selector, rows) {
        var $tbody = $(selector + ' tbody');
        if (!$tbody.length) {
            return;
        }
        $tbody.empty();
        (rows || []).forEach(function (r) {
            $tbody.append(
                '<tr>' +
                '<td>' + (r.Rank || '') + '</td>' +
                '<td>' + $('<div/>').text(r.Category || '').html() + '</td>' +
                '<td class="text-end">' + empr_Dashboard.formatNumber(r.SalesAmount) + '</td>' +
                '<td class="text-end">' + empr_Dashboard.formatPct(r.Share) + '</td>' +
                '</tr>'
            );
        });
    },

    loadTopItems: function () {
        var qs = empr_Dashboard.getQueryString();
        var $loader = $('.dash-card-top-items .dash-chart-loader');
        $loader.show();

        var xhr = ajaxHelper.ajaxGetJson('/Dashboard/GetTopProfitableItems?' + qs, function (data) {
            $loader.hide();
            var rows = [];
            if (data && data.msgType == 1 && data.data) {
                rows = (data.data || []).map(function (r) {
                    return {
                        Rank: r.rank != null ? r.rank : r.Rank,
                        Item: r.item != null ? r.item : r.Item,
                        Sales: r.sales != null ? r.sales : r.Sales,
                        Profit: r.profit != null ? r.profit : r.Profit,
                        Margin: r.margin != null ? r.margin : r.Margin
                    };
                });
            }
            empr_Dashboard.data.TopItems = rows;
            empr_Dashboard.renderTopItemsTable('#dashTopItems', rows.slice(0, 5));
            empr_Dashboard.renderTopItemsTable('#dashTopItemsAll', rows);
            $('#dashTopItemsSearch').val('');
        }, false, true);

        if (xhr && xhr.fail) {
            xhr.fail(function () {
                $loader.hide();
                empr_Dashboard.data.TopItems = [];
                empr_Dashboard.renderTopItemsTable('#dashTopItems', []);
                empr_Dashboard.renderTopItemsTable('#dashTopItemsAll', []);
            });
        }

        $('.dash-top-items-viewall').off('click.emprDashboard').on('click.emprDashboard', function (e) {
            e.preventDefault();
            empr_Dashboard.showModal('dashTopItemsModal');
        });

        $('#dashTopItemsSearch').off('input.emprDashboard').on('input.emprDashboard', function () {
            var q = ($(this).val() || '').toString().toLowerCase();
            var rows = empr_Dashboard.data.TopItems || [];
            if (q) {
                rows = rows.filter(function (r) {
                    return String(r.Item || '').toLowerCase().indexOf(q) >= 0
                        || String(r.Rank || '').indexOf(q) >= 0
                        || String(r.Sales || '').indexOf(q) >= 0
                        || String(r.Profit || '').indexOf(q) >= 0
                        || String(r.Margin || '').indexOf(q) >= 0;
                });
            }
            empr_Dashboard.renderTopItemsTable('#dashTopItemsAll', rows);
        });
    },

    renderTopItemsTable: function (selector, rows) {
        var $tbody = $(selector + ' tbody');
        if (!$tbody.length) {
            return;
        }
        $tbody.empty();
        (rows || []).forEach(function (r) {
            var margin = Number(r.Margin) || 0;
            var marginClass = margin < 0 ? 'dash-margin-badge is-neg' : 'dash-margin-badge';
            $tbody.append(
                '<tr>' +
                '<td>' + (r.Rank || '') + '</td>' +
                '<td>' + $('<div/>').text(r.Item || '').html() + '</td>' +
                '<td class="text-end">' + empr_Dashboard.formatNumber(r.Sales) + '</td>' +
                '<td class="text-end">' + empr_Dashboard.formatNumber(r.Profit) + '</td>' +
                '<td class="text-end"><span class="' + marginClass + '">' + empr_Dashboard.formatPct(margin) + '</span></td>' +
                '</tr>'
            );
        });
    },

    loadInventoryOverview: function () {
        var qs = empr_Dashboard.getQueryString();
        var $loader = $('.dash-card-inventory-overview .dash-chart-loader');
        $loader.show();

        var xhr = ajaxHelper.ajaxGetJson('/Dashboard/GetInventoryOverview?' + qs, function (data) {
            $loader.hide();
            var o = (data && data.msgType == 1 && data.data) ? data.data : {};
            var qty = parseFloat(o.totalStockQty != null ? o.totalStockQty : o.TotalStockQty) || 0;
            var value = parseFloat(o.stockValue != null ? o.stockValue : o.StockValue) || 0;
            var low = parseInt(o.lowStockItems != null ? o.lowStockItems : o.LowStockItems, 10) || 0;
            var out = parseInt(o.outOfStockItems != null ? o.outOfStockItems : o.OutOfStockItems, 10) || 0;

            $('#invStockQty').text(empr_Dashboard.formatNumber(qty) + ' pieces');
            $('#invStockValue').text(empr_Dashboard.formatRs(value));
            $('#invLowStock').text(empr_Dashboard.formatNumber(low));
            $('#invOutStock').text(empr_Dashboard.formatNumber(out));
        }, false, true);

        if (xhr && xhr.fail) {
            xhr.fail(function () {
                $loader.hide();
                $('#invStockQty').text('0 pieces');
                $('#invStockValue').text('Rs. 0');
                $('#invLowStock').text('0');
                $('#invOutStock').text('0');
            });
        }
    },

    showModal: function (id) {
        var el = document.getElementById(id);
        if (el && typeof bootstrap !== 'undefined' && bootstrap.Modal) {
            bootstrap.Modal.getOrCreateInstance(el).show();
        } else if (typeof $ !== 'undefined' && $(el).modal) {
            $(el).modal('show');
        }
    }
};
