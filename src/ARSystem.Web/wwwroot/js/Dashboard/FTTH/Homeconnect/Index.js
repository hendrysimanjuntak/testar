let sampleData = [];
let chart = null;

$(function () {
    Control.Init();
    TableSummary.Init();
    TableSummaryDetail.Init();

    Statistic.Search();
    TableSummary.Search();
    PieChart.Search();

    var themeToggle = document.querySelector('.dz-theme-mode');
    if (themeToggle) {
        themeToggle.addEventListener('click', function () {
            document.body.classList.toggle('dark-mode');
        });
    }

    let previousIsDark = document.body.classList.contains('dark-mode');

    const observer = new MutationObserver(function () {
        const isDark = document.body.classList.contains('dark-mode');
        if (isDark !== previousIsDark) {
            previousIsDark = isDark;
            PieChart.Search();
        }
    });

    observer.observe(document.body, { attributes: true });
});


var Control = {
    Init: function () {
        Control.BindingCompany();
        Control.BindingOperator();
        Control.BindingRegion();
        Control.BindingQuarter();
        Control.BindingDeploymentGroup();
        Control.BindingCluster();
        Control.BindingDatePicker();

        $("#summaryDetail").hide();

        $("#btnReset").off("click").on("click", function () {
            Control.BindingDatePicker();
            Control.BindingCompany();
            Control.BindingDeploymentGroup();
            Control.BindingRegion();

            $("#OperatorId").val("").trigger('change');
            $("#QuarterId").val("").trigger('change');
            $("#Cluster").val("").trigger('change');
        });

        $("#btnSearch").off("click").on("click", function () {
            var deploymentGroup = $("#DeploymentGroupId").val();
            if (deploymentGroup == "ALL") {

                Statistic.Search();
                TableSummary.Search();
                PieChart.Search();

                $("#summary").show();
                $("#chart").show();
                $("#summaryDetail").hide();

            } else {
                Statistic.Search();
                TableSummaryDetail.Search();

                $("#summary").hide();
                $("#chart").hide();
                $("#summaryDetail").show();
            }
        });
    },
    BindingCompany: async function () {
        try {
            const response = await apiCall("TBIGSYSDB01_TBGARSystem", "/mstCompany");

            $("#CompanyId").empty().append("<option></option>");

            response.data.forEach(({ id, companyName }) => {
                $("#CompanyId").append(`<option value="${id}">${companyName}</option>`);
            });

            $("#CompanyId").select2({ placeholder: "Select Company", width: "80%" });
            $("#CompanyId").val(1).trigger("change");

        } catch (error) {
            alert(error?.cause?.errors?.[0] || "Failed To Load Company");
        } finally {
            $("#CompanyId").prop("disabled", true);
        }
    },
    BindingOperator: async function () {
        try {
            const response = await apiCall("TBIGSYSDB01_TBGARSystem", "/mstOperator");

            $("#OperatorId").empty().append("<option></option>");

            response.data.forEach(({ operatorId, operator }) => {
                $("#OperatorId").append(`<option value="${operatorId}">${operator}</option>`);
            });

            $("#OperatorId").select2({ placeholder: "Select Operator", width: "80%" });

        } catch (error) {
            alert(error?.cause?.errors?.[0] || "Failed To Load Operator");
        } finally {
            $("#OperatorId").prop("disabled", false);
        }
    },
    BindingRegion: async function () {
        try {
            const response = await apiCall("TBIGSYSDB01_TBGARSystem", "/mstRegion");

            $("#RegionId").empty().append("<option>ALL</option>");

            response.data.forEach(({ regionId, regionName }) => {
                $("#RegionId").append(`<option value="${regionId}">${regionName}</option>`);
            });

            $("#RegionId").select2({ placeholder: "Select Region", width: "80%" });

        } catch (error) {
            alert(error?.cause?.errors?.[0] || "Failed To Load Region");
        } finally {
            $("#RegionId").prop("disabled", false);
        }
    },
    BindingQuarter: async function () {
        try {
            const response = await apiCall("TBIGSYSDB01_TBGARSystem", "/mstQuarter");

            $("#QuarterId").empty().append("<option></option>");

            response.data.forEach(({ quarterId, quarterName }) => {
                $("#QuarterId").append(`<option value="${quarterId}">${quarterName}</option>`);
            });

            $("#QuarterId").select2({ placeholder: "Select Quarter", width: "80%" });

        } catch (error) {
            alert(error?.cause?.errors?.[0] || "Failed To Load Quarter");
        } finally {
            $("#QuarterId").prop("disabled", false);
        }
    },
    BindingDeploymentGroup: async function () {
        try {
            const response = await apiCall("TBIGSYSDB01_TBGARSystem", "/mstDeploymentGroup");

            $("#DeploymentGroupId").empty().append("<option>ALL</option>");

            response.data.forEach(({ deploymentGroupId, deploymentGroupName }) => {
                $("#DeploymentGroupId").append(`<option value="${deploymentGroupId}">${deploymentGroupName}</option>`);
            });

            $("#DeploymentGroupId").select2({ placeholder: "Select Deployment Group", width: "80%" });

        } catch (error) {
            alert(error?.cause?.errors?.[0] || "Failed To Load Deployment Group");
        } finally {
            $("#DeploymentGroupId").prop("disabled", false);
        }
    },
    BindingCluster: async function () {
        try {
            const response = await apiCall("Dashboard", "/FTTH/Cluster");

            $("#Cluster").empty().append("<option></option>");

            response.data.forEach(({ clusterCode, cluster }) => {
                $("#Cluster").append(`<option value="${clusterCode}">${cluster}</option>`);
            });

            $("#Cluster").select2({ placeholder: "Select Cluster", width: "80%" });

        } catch (error) {
            alert(error?.cause?.errors?.[0] || "Failed To Load Cluster");
        } finally {
            $("#Cluster").prop("disabled", false);
        }
    },
    BindingDatePicker: function () {
        const startYear = 2023;
        const currentYear = new Date().getFullYear();

        $("#ConnectedYear").empty().append("<option></option>");

        for (let year = currentYear; year >= startYear; year--) {
            $("#ConnectedYear").append(`<option value="${year}">${year}</option>`);
        }

        $("#ConnectedYear").select2({ placeholder: "Select Year", width: "80%" });
        $("#ConnectedYear").val(currentYear).trigger("change");
    },
    BindingParams: function () {
        const operator = $("#OperatorId").val();
        const cluster = $("#Cluster").val();
        const connectedYear = $("#ConnectedYear").val();

        return {
            vConnectedYear: connectedYear ? parseInt(connectedYear) : null,
            // vCompany: parseInt($("#CompanyId").val()) || 0,
            vOperator: operator && operator !== "string" ? operator : "",
            vQuarter: $("#QuarterId").val() ? parseInt($("#QuarterId").val()) : null,
            vDeploymentGroup: $("#DeploymentGroupId").val() ? parseInt($("#DeploymentGroupId").val()) : null,
            vCluster: cluster && cluster !== "string" ? cluster : "",
            vRegion: $("#RegionId").val() ? parseInt($("#RegionId").val()) : 0
        };
    }
}

var Statistic = {
    Search: async function () {
        try {
            const params = Control.BindingParams();
            const response = await apiCall("Dashboard", "/FTTH/Homeconnect/Statistic", "POST", params);

            if (!response) {
                return;
            }

            const summary = response ?? {};
            const data = summary.data[0] ?? {};

            const formatID = (value) => {
                return (value ?? 0).toLocaleString('id-ID');
            };

            $('#RFSHomepass').text(formatID(data.rfsHomepass));
            $('#RFSHomepassRevoke').text(formatID(data.rfsHomepassRevoke));
            $('#HCInstallation').text(formatID(data.hcInstallation));
            $('#HCUninstallation').text(formatID(data.hcUninstallation));
            $('#Percentage').text(data.percentage ?? 0);

        } catch (err) {
            alert(err.message || "Something went wrong");
        }
    },
}

var TableSummary = {
    Init: function () {
        $("#tblSummary").DataTable({
            "destroy": true,
            "filter": true,
            "order": false,
            "data": []
        })
    },
    Search: async function () {
        try {
            const params = Control.BindingParams();
            const tableId = "#tblSummary";

            if ($.fn.DataTable.isDataTable(tableId)) {
                $(tableId).DataTable().clear().destroy();
            }

            CreateTable({
                apiType: "Dashboard",
                endpoint: "/FTTH/Homeconnect/Summary",
                tableId: tableId,
                columns: ColumnBuilder([
                    'groupDeploymentNumber',
                    'hcInstallation',
                    'hcUninstallation',
                    'connected'
                ]),
                columnDefs: [
                    { targets: '_all', className: "text-center" }
                ],
                filter: () => ({ ...params }),
                order: [[0, 'asc']],
                footerCallback: function (row, data, start, end, display) {
                    const api = this.api();

                    const intVal = function (i) {
                        return typeof i === 'string'
                            ? parseInt(i.replace(/[\$,]/g, '')) || 0
                            : typeof i === 'number'
                                ? i
                                : 0;
                    };

                    const columnsToSum = [1, 2, 3];

                    columnsToSum.forEach(function (colIdx) {
                        const total = api
                            .column(colIdx)
                            .data()
                            .reduce(function (a, b) {
                                return intVal(a) + intVal(b);
                            }, 0);

                        $(api.column(colIdx).footer()).html(total.toLocaleString());
                    });
                },
                excelCall: () => TableSummary.ExportExcel(params)
            });

        } catch (err) {
            console.error("Error loading table:", err);
            alert("Error loading summary table: " + (err.message || err));
        }
    },
    ExportExcel: async function (params) {
        try {
            const response = await fetch("/Dashboard/FTTH/Homeconnect/ExportExcelHomeconnect", {
                method: "POST",
                headers: {
                    "Content-Type": "application/json"
                },
                body: JSON.stringify(params)
            });

            if (!response.ok) {
                const text = await response.text();
                try {
                    const json = JSON.parse(text);
                    alert(`Export failed: ${json?.details || json?.error || response.statusText}`);
                } catch {
                    alert("Export failed: " + text);
                }
                return;
            }

            const blob = await response.blob();
            const url = window.URL.createObjectURL(blob);

            const a = document.createElement("a");
            a.href = url;
            a.download = "Homeconnect_Daily_Monitoring.xlsx";
            document.body.appendChild(a);
            a.click();
            a.remove();
            window.URL.revokeObjectURL(url);
        } catch (error) {
            alert("Export failed: " + error.message);
        }
    }
}

var TableSummaryDetail = {
    Init: function () {
        $("#tblSummaryDetail").DataTable({
            destroy: true,
            filter: true,
            order: false,
            data: []
        });
    },
    Search: async function () {
        try {
            const params = Control.BindingParams();
            const tableId = "#tblSummaryDetail";

            if ($.fn.DataTable.isDataTable(tableId)) {
                $(tableId).DataTable().clear().destroy();
            }

            CreateTable({
                apiType: "Dashboard",
                endpoint: "/FTTH/Homeconnect/SummaryDetail",
                method: "POST",
                tableId: tableId,
                filter: () => ({ ...params }),
                processData: function (rawData) {
                    return rawData.map(row => {
                        const totalHomepass = row.homepass + row.installed - row.reduce;
                        const totalHomeConnected = row.totalConnected;
                        const percentageConnected = totalHomepass > 0
                            ? (totalHomeConnected / totalHomepass) * 100
                            : 0;

                        return {
                            term: row.term,
                            period: row.period,
                            currentHomepass: row.homepass,
                            reduce: row.reduce,
                            add: row.installed,
                            totalHomepass: totalHomepass,
                            newHomeConnected: row.newHomeConnected,
                            dismantle: row.dismantle,
                            totalHomeConnected: row.totalConnected,
                            percentageConnected: percentageConnected
                        };
                    });
                },
                columns: ColumnBuilder([
                    { data: "term", title: "Term" },
                    { data: "period", title: "Period" },
                    { data: "homepass", title: "Current", render: $.fn.dataTable.render.number('.', ',', 0, '') },
                    { data: "reduce", title: "Reduce", render: $.fn.dataTable.render.number('.', ',', 0, '') },
                    { data: "installed", title: "Add", render: $.fn.dataTable.render.number('.', ',', 0, '') },
                    { data: "totalHomepass", title: "Total", render: $.fn.dataTable.render.number('.', ',', 0, '') },
                    { data: "newHomeConnected", title: "New Connected", render: $.fn.dataTable.render.number('.', ',', 0, '') },
                    { data: "dismantle", title: "Dismantle", render: $.fn.dataTable.render.number('.', ',', 0, '') },
                    { data: "totalConnected", title: "Total Connected", render: $.fn.dataTable.render.number('.', ',', 0, '') },
                    { data: "percentageConnected", title: "% Connected", render: data => `${data.toFixed(2)}%` }
                ]),
                columnDefs: [
                    { targets: '_all', className: "text-center" }
                ],
                order: [],
                footerCallback: function (row, data, start, end, display) {
                    const api = this.api();

                    const intVal = i =>
                        typeof i === 'string'
                            ? parseFloat(i.replace(/[\%,]/g, '').replace('.', '').replace(',', '.')) || 0
                            : typeof i === 'number' ? i : 0;

                    const columnsToSum = [2, 3, 4, 5, 6, 7, 8];

                    columnsToSum.forEach(function (colIdx) {
                        const total = api
                            .column(colIdx)
                            .data()
                            .reduce((a, b) => intVal(a) + intVal(b), 0);

                        $(api.column(colIdx).footer()).html(total.toLocaleString('id-ID'));
                    });

                    const percents = api.column(9).data().map(p => intVal(p));
                    const avg = percents.length > 0 ? (percents.reduce((a, b) => a + b, 0) / percents.length) : 0;
                    $(api.column(9).footer()).html(`${avg.toFixed(2)}%`);
                },
                excelCall: () => TableSummaryDetail.ExportExcel(params)
            });

        } catch (err) {
            console.error("Error loading summary detail table:", err);
            alert("Error loading summary detail table: " + (err.message || err));
        }
    },
    ExportExcel: async function (params) {
        try {
            const response = await fetch("/Dashboard/FTTH/Homeconnect/ExportExcelDetailHomeconnect", {
                method: "POST",
                headers: {
                    "Content-Type": "application/json"
                },
                body: JSON.stringify(params)
            });

            if (!response.ok) {
                const text = await response.text();
                try {
                    const json = JSON.parse(text);
                    alert(`Export failed: ${json?.details || json?.error || response.statusText}`);
                } catch {
                    alert("Export failed: " + text);
                }
                return;
            }

            const blob = await response.blob();
            const url = window.URL.createObjectURL(blob);

            const a = document.createElement("a");
            a.href = url;
            a.download = "Homeconnect_Daily_Monitoring_Detail.xlsx";
            document.body.appendChild(a);
            a.click();
            a.remove();
            window.URL.revokeObjectURL(url);
        } catch (error) {
            alert("Export failed: " + error.message);
        }
    }
};


var PieChart = {
    chart: null,
    sampleData: [],
    Search: async function () {
        const canvas = $('#pieChart')[0];

        if (!canvas) {
            console.warn("Canvas not found.");
            return;
        }

        if (PieChart.chart) {
            PieChart.chart.destroy();
            PieChart.chart = null;
        }

        await PieChart.LoadChartData();

        if (!PieChart.sampleData || PieChart.sampleData.length === 0) {
            console.warn("No chart data available.");
            return;
        }
        const chartData = await PieChart.BuildChartData();

        const ctx = canvas.getContext('2d')

        const isDark = PieChart.DarkMode();

        PieChart.chart = new Chart(ctx, {
            type: 'doughnut',
            data: chartData,
            options: {
                responsive: true,
                maintainAspectRatio: false,
                plugins: {
                    legend: {
                        position: 'right',
                        labels: {
                            usePointStyle: true,
                            pointStyle: 'rectRounded'
                        }
                    },
                    datalabels: {
                        display: true,
                        color: '#fff',
                        font: { weight: 'bold', size: 13 },
                        formatter: function (value, context) {
                            var data = context.chart.data.datasets[0].data;
                            var total = data.reduce(function (a, b) { return a + b; }, 0);
                            var percent = (value / total) * 100;
                            return percent >= 5 ? percent.toFixed(0) + '%' : '';
                        }
                    },
                    tooltip: {
                        callbacks: {
                            label: function (context) {
                                return ' ' + (context.label || '') + ': ' + context.parsed + ' items';
                            }
                        }
                    }
                }
            }
        });
    },
    LoadChartData: async function () {
        try {
            const params = Control.BindingParams();
            const response = await apiCall("Dashboard", "/FTTH/Homeconnect/Chart", "POST", params);

            let rawData = [];

            if (Array.isArray(response)) {
                rawData = response;
            } else if (response && Array.isArray(response.data)) {
                rawData = response.data;
            } else {
                console.warn("Unexpected API response:", response);
            }

            PieChart.sampleData = rawData.map(item => ({
                label: item.label?.toUpperCase() || 'UNKNOWN',
                totalItem: item.totalItem ?? 0
            }));

        } catch (error) {
            console.error("Error loading chart data:", error);
            PieChart.sampleData = [];
        }
    },
    BuildChartData: async function () {
        var sc = window.SneatColors || {};
        var colorMap = {
            INSTALLATION: sc.info || '#03C3EC',
            UNINSTALLATION: sc.danger || '#FF3E1D'
        };
        var fallbackColors = (sc.set1 || ['#696CFF', '#03C3EC', '#71DD37', '#FFAB00', '#FF3E1D']);
        var idx = 0;

        return {
            labels: PieChart.sampleData.map(function (d) { return d.label; }),
            datasets: [{
                data: PieChart.sampleData.map(function (d) { return d.totalItem; }),
                backgroundColor: PieChart.sampleData.map(function (d) {
                    return colorMap[d.label] || fallbackColors[idx++ % fallbackColors.length];
                }),
                pointStyle: 'rectRounded'
            }]
        };
    },
    DarkMode: function () {
        return document.body.classList.contains('dark-mode');
    }
}

var Helper = {
    formatDateToLocalISO: function (input) {
        const parsedDate = new Date(Date.parse(input));
        return parsedDate.toISOString();
    }
}