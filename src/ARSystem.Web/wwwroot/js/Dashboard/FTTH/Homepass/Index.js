let sampleData = [];
let showAmount = false;
let chart;

$(function () {
    Control.Init();
    Graph.Init();
    TableSummary.Init();
    TableSummaryDetail.Init();

    Statistic.Search();
    TableSummary.Search();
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

        $("#chart").hide();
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
            console.log('kehit')
            var deploymentGroup = $("#DeploymentGroupId").val();
            if (deploymentGroup == "ALL") {
                Statistic.Search();
                TableSummary.Search();

                $("#chart").hide();
                $("#summaryDetail").hide();
                $("#summary").show();

            } else {
                Statistic.Search();
                Graph.LoadChartData();
                TableSummaryDetail.Search(false);

                $("#chart").show();
                $("#summaryDetail").show();
                $("#summary").hide();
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
            const response = await apiCall("Dashboard", "/FTTH/Homepass/Statistic", "POST", params);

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

            if ($.fn.DataTable.isDataTable("#tblSummary")) {
                $("#tblSummary").DataTable().clear().destroy();
            }

            var tbl = CreateTable({
                apiType: "Dashboard",
                endpoint: "/FTTH/Homepass/Summary",
                tableId: tableId,
                columns: ColumnBuilder([
                    'groupDeploymentNumber',
                    'rfsHomepass',
                    'rfsHomepassRevoke',
                    'hcInstallation',
                    'percentage'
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

                    const percentageColIdx = 4;
                    const totalHomepass = api.column(1).data().toArray().reduce((sum, val) => sum + intVal(val), 0);
                    const totalConnect = api.column(3).data().toArray().reduce((sum, val) => sum + intVal(val), 0);

                    const overallPercentage = totalHomepass > 0
                        ? ((totalConnect * 100) / totalHomepass).toFixed(2)
                        : "0.00";

                    $(api.column(percentageColIdx).footer()).html(`${overallPercentage}%`);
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
            const response = await fetch("/Dashboard/FTTH/Homepass/ExportExcelHomepass", {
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
            a.download = "Homepass_Daily_Monitoring.xlsx";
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
            "destroy": true,
            "filter": true,
            "order": false,
            "data": []
        })
    },
    Search: async function (showAmount) {
        try {
            const params = Control.BindingParams();
            params.showAmount = showAmount;

            const tableId = "#tblSummaryDetail";

            if ($.fn.DataTable.isDataTable("#tblSummaryDetail")) {
                $("#tblSummaryDetail").DataTable().clear().destroy();
            }

            if (showAmount == true) {
                CreateTable({
                    apiType: "Dashboard",
                    endpoint: "/FTTH/Homepass/SummaryDetail",
                    tableId: tableId,
                    columns: ColumnBuilder([
                        { data: "total" },
                        { data: "jan", type: "currency" },
                        { data: "feb", type: "currency" },
                        { data: "mar", type: "currency" },
                        { data: "apr", type: "currency" },
                        { data: "may", type: "currency" },
                        { data: "jun", type: "currency" },
                        { data: "jul", type: "currency" },
                        { data: "aug", type: "currency" },
                        { data: "sep", type: "currency" },
                        { data: "oct", type: "currency" },
                        { data: "nov", type: "currency" },
                        { data: "dec", type: "currency" }
                    ]),
                    filter: () => ({ ...params }),
                    order: [],
                    footerCallback: function (row, data, start, end, display) {
                        const api = this.api();
                        const monthKeys = ["jan", "feb", "mar", "apr", "may", "jun", "jul", "aug", "sep", "oct", "nov", "dec"];

                        let runningSum = 0;

                        monthKeys.forEach((month, index) => {
                            const colIndex = index + 1;

                            const total = api
                                .column(colIndex, { page: 'current' })
                                .data()
                                .reduce((a, b) => {
                                    const x = parseFloat(a) || 0;
                                    const y = parseFloat(b) || 0;
                                    return x + y;
                                }, 0);

                            runningSum += total;

                            $(api.column(colIndex).footer()).html(Common.Format.FormatCurrency(runningSum));
                        });

                        $(api.column(0).footer()).html("Accumulation");
                    },
                    excelCall: () => TableSummaryDetail.ExportExcel(params)
                });
            }
            else if (showAmount == false) {
                CreateTable({
                    apiType: "Dashboard",
                    endpoint: "/FTTH/Homepass/SummaryDetail",
                    tableId: tableId,
                    columns: ColumnBuilder([
                        { data: "total" },
                        { data: "jan"},
                        { data: "feb"},
                        { data: "mar"},
                        { data: "apr"},
                        { data: "may"},
                        { data: "jun"},
                        { data: "jul"},
                        { data: "aug"},
                        { data: "sep"},
                        { data: "oct"},
                        { data: "nov"},
                        { data: "dec"}
                    ]),
                    filter: () => ({ ...params }),
                    order: [],
                    footerCallback: function (row, data, start, end, display) {
                        const api = this.api();
                        const monthKeys = ["jan", "feb", "mar", "apr", "may", "jun", "jul", "aug", "sep", "oct", "nov", "dec"];

                        let runningSum = 0;

                        monthKeys.forEach((month, index) => {
                            const colIndex = index + 1;

                            const total = api
                                .column(colIndex, { page: 'current' })
                                .data()
                                .reduce((a, b) => {
                                    const x = parseFloat(a) || 0;
                                    const y = parseFloat(b) || 0;
                                    return x + y;
                                }, 0);

                            runningSum += total;

                            $(api.column(colIndex).footer()).html(runningSum);
                        });

                        $(api.column(0).footer()).html("Accumulation");
                    },
                    excelCall: () => TableSummaryDetail.ExportExcel(params)
                });
            }
            
        } catch (err) {
            console.error("Error loading summary table:", err);
            alert("Error loading summary table: " + (err.message || err));
        }
    },
    ExportExcel: async function (params) {
        try {
            const response = await fetch("/Dashboard/FTTH/Homepass/ExportExcelDetailHomepass", {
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
            a.download = "Homepass_Daily_Monitoring_Detail.xlsx";
            document.body.appendChild(a);
            a.click();
            a.remove();
            window.URL.revokeObjectURL(url);
        } catch (error) {
            alert("Export failed: " + error.message);
        }
    }
}

var Graph = {
    Init: async function () {
        const ctx = document.getElementById('monthlyChart').getContext('2d');

        chart = new Chart(ctx, {
            type: 'line',
            data: Graph.BuildChartData(),
            options: {
                responsive: true,
                scales: {
                    y: {
                        beginAtZero: true,
                        ticks: {
                            callback: function (value) {
                                return showAmount ? value + 'M' : value;
                            }
                        }
                    }
                },
                plugins: {
                    legend: {
                        display: false
                    }
                }
            }
        });

        Graph.BindingToggleSwitch();
    },
    LoadChartData: async function () {
        try {
            const params = Control.BindingParams();
            const response = await apiCall("Dashboard", "/FTTH/Homepass/Chart", "POST", params);

            if (!response || response.length === 0) {
                sampleData = [];
                chart.data = await Graph.BuildChartData();
                chart.update();
                return;
            }

            const year = new Date().getFullYear();

            const rawData = Array.isArray(response) ? response : response.data ?? [];

            sampleData = rawData.map(item => ({
                month: new Date(year, item.month - 1).toLocaleString('default', { month: 'short' }).toUpperCase() + ' ' + year,
                amount: parseFloat((item.totalAmount / 1_000_000).toFixed(2)),
                totalItem: item.totalItem
            }));

            chart.data = await Graph.BuildChartData();
            chart.update();

        } catch (err) {
            alert(err.message || "Something went wrong");
        }
    },
    BuildChartData: async function () {
        return {
            labels: sampleData.map(d => d.month),
            datasets: [{
                label: showAmount ? 'Amount (Million)' : 'Total Item',
                data: showAmount
                    ? sampleData.map(d => d.amount)
                    : sampleData.map(d => d.totalItem),
                borderColor: '#4285f4',
                backgroundColor: 'rgba(66, 133, 244, 0.2)',
                tension: 0.3,
                borderWidth: 2,
                pointRadius: 4,
                pointHoverRadius: 6
            }]
        };
    },
    BindingToggleSwitch: function () {
        document.getElementById('toggleAmount').addEventListener('change', async function () {
            showAmount = this.checked;
            chart.data = await Graph.BuildChartData();
            chart.update();

            await TableSummaryDetail.Search(showAmount);
        });
    }
}

var Helper = {
    formatDateToLocalISO: function (input) {
        const parsedDate = new Date(Date.parse(input));
        return parsedDate.toISOString();
    }
}