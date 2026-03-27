let sampleData = [];
let chart = null;

$(function () {
    Control.Init();
    TableSummary.Init();
    TableSummaryDetail.Init();

    Statistic.Search();
    TableSummary.Search();
    PieChart.Search();
    BarChart.Search();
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

        $('#cardSubmitted').on('click', function () {
            TableDetail.Search(2);
            $('#mdlDetail').modal('show');
        });

        $('#cardRejected').on('click', function () {
            TableDetail.Search(4);
            $('#mdlDetail').modal('show');
        });

        $('#cardReceived').on('click', function () {
            TableDetail.Search(3);
            $('#mdlDetail').modal('show');
        });

        $('#cardReceived').on('click', function () {
            TableDetail.Search();
            $('#mdlDetail').modal('show');
        });



        $("#btBackLog").on('click', function () {
            $("#mdlDetail").modal('hide');
        });


        $("#summaryDetail").hide();

        $("#btnReset").off("click").on("click", function () {
            Control.BindingDatePicker();
            Control.BindingCompany();

            $("#OperatorId").val("").trigger('change');
            $("#QuarterId").val("").trigger('change');
            $("#DeploymentGroupId").val("All").trigger('change');
            $("#Cluster").val("").trigger('change');
            $("#RegionId").val("All").trigger('change');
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

            $("#RegionId").empty().append("<option></option>");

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
            //const response = await apiCall("Dashboard", "/FTTH/Homeconnect/Statistic", "POST", params);
            const response = await apiCall("Dashboard", "/ARD/PaymentDeduction/Statistic", "POST", params);

            if (!response) {
                return;
            }

            const summary = response ?? {};
            $('#RFSSubmitted').text(summary.data[0].rfsSubmitted ?? 0);
            $('#RFSReceived').text(summary.data[0].rfsReceived ?? 0);
            $('#RFSRejected').text(summary.data[0].rfsRejected ?? 0);
            $('#RFSTotalRequest').text(summary.data[0].rfsTotalRequest ?? 0);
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

        const ctx = canvas.getContext('2d');

        await PieChart.LoadChartData(); //disini

        if (!PieChart.sampleData || PieChart.sampleData.length === 0) {
            console.warn("No chart data available.");
            return;
        }

        const chartData = await PieChart.BuildChartData();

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
                        anchor: 'center',
                        align: 'center',
                        color: '#fff',
                        font: { weight: 'bold', size: 13 },
                        formatter: function (value, context) {
                            var index = context.dataIndex;
                            var percentage = PieChart.sampleData[index]?.percentage;
                            return percentage !== undefined && percentage >= 5 ? percentage + '%' : '';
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
            const response = await apiCall("Dashboard", "/ARD/PaymentDeduction/Chart", "POST", params);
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
                percentage: item.percentage ?? 0,  // Tambahkan ini
                totalItem: item.totalItem ?? 0
            }));

        } catch (error) {
            console.error("Error loading chart data:", error);
            PieChart.sampleData = [];
        }
    },
    BuildChartData: async function () {
        var sc = window.SneatColors || {};
        var fallbackColors = (sc.set1 || ['#696CFF', '#03C3EC', '#71DD37', '#FFAB00', '#FF3E1D', '#836AF9', '#28DAC6']);
        var assignedColors = {};
        var colorIndex = 0;

        PieChart.sampleData.forEach(function (d) {
            if (!assignedColors[d.label]) {
                assignedColors[d.label] = fallbackColors[colorIndex % fallbackColors.length];
                colorIndex++;
            }
        });

        return {
            labels: PieChart.sampleData.map(function (d) { return d.label; }),
            datasets: [{
                data: PieChart.sampleData.map(function (d) { return d.totalItem; }),
                backgroundColor: PieChart.sampleData.map(function (d) { return assignedColors[d.label]; }),
                pointStyle: 'rectRounded'
            }]
        };
    }
}


var BarChart = {
    chart: null,
    sampleData: [],
    Search: async function () {
        const canvas = $('#barChart')[0];

        if (!canvas) {
            console.warn("Canvas not found.");
            return;
        }

        const ctx = canvas.getContext('2d');

        await BarChart.LoadChartData(); //disini

        if (!BarChart.sampleData || BarChart.sampleData.length === 0) {
            console.warn("No chart data available.");
            return;
        }

        const chartData = await BarChart.BuildChartData();

        BarChart.chart = new Chart(ctx, {
            type: 'bar',
            data: chartData,
            options: {
                responsive: true,
                maintainAspectRatio: false,
                plugins: {
                    legend: {
                        position: 'top',
                        labels: {
                            usePointStyle: true,
                            pointStyle: 'rectRounded'
                        }
                    },
                    datalabels: {
                        display: true,
                        anchor: 'end',
                        align: 'top',
                        color: function () {
                            return document.documentElement.getAttribute('data-bs-theme') === 'dark' ? '#B6BEE3' : '#566A7F';
                        },
                        font: { weight: 'bold', size: 11 },
                        formatter: function (value, context) {
                            var index = context.dataIndex;
                            var percentage = BarChart.sampleData[index]?.percentage;
                            return percentage !== undefined ? percentage + '%' : '';
                        }
                    },
                    tooltip: {
                        callbacks: {
                            label: function (context) {
                                return ' ' + (context.label || '') + ': ' + context.parsed.y + ' items';
                            }
                        }
                    }
                },
                scales: {
                    x: { grid: { display: false } },
                    y: {
                        beginAtZero: true,
                        grid: { borderDash: [5, 5] }
                    }
                }
            }
        });
    },
    LoadChartData: async function () {
        try {
            const params = Control.BindingParams();
            const response = await apiCall("Dashboard", "/ARD/PaymentDeduction/Chart", "POST", params);
            let rawData = [];

            if (Array.isArray(response)) {
                rawData = response;
            } else if (response && Array.isArray(response.data)) {
                rawData = response.data;
            } else {
                console.warn("Unexpected API response:", response);
            }
            BarChart.sampleData = rawData.map(item => ({
                label: item.label?.toUpperCase() || 'UNKNOWN',
                percentage: item.percentage ?? 0,  // Tambahkan ini
                totalItem: item.totalItem ?? 0
            }));

        } catch (error) {
            console.error("Error loading chart data:", error);
            BarChart.sampleData = [];
        }
    },
    BuildChartData: async function () {
        var sc = window.SneatColors || {};
        var fallbackColors = (sc.set1 || ['#696CFF', '#03C3EC', '#71DD37', '#FFAB00', '#FF3E1D', '#836AF9', '#28DAC6']);
        var assignedColors = {};
        var colorIndex = 0;

        BarChart.sampleData.forEach(function (d) {
            if (!assignedColors[d.label]) {
                assignedColors[d.label] = fallbackColors[colorIndex % fallbackColors.length];
                colorIndex++;
            }
        });

        return {
            labels: BarChart.sampleData.map(function (d) { return d.label; }),
            datasets: [{
                data: BarChart.sampleData.map(function (d) { return d.totalItem; }),
                backgroundColor: BarChart.sampleData.map(function (d) { return assignedColors[d.label]; }),
                borderColor: 'transparent',
                maxBarThickness: 30
            }]
        };
    }
}

var Helper = {
    formatDateToLocalISO: function (input) {
        const parsedDate = new Date(Date.parse(input));
        return parsedDate.toISOString();
    }
}



var TableDetail = {
    Init: function () {
        var tblSummaryDetail = $('#tblSummaryDetail').dataTable({
            "filter": false,
            "destroy": true,
            "data": []
        });

        TableDetail.Search()
    },
    Search: function (id) {
        var params = {
            StatusID: id
        };
        API.GetGridDetail(params).then(ResponseApi => {

            var dataGrid = ResponseApi.data;
            debugger;
            var tblSummaryDetail = $("#tblSummaryDetailModal").DataTable({
                "orderCellsTop": true,
                "deferRender": true,
                "processing": true,
                "serverSide": false,
                "paging": true,
                "filter": false,
                "lengthMenu": [[10, 25, 50], ['10', '25', '50']],
                "destroy": true,
                "language": {
                    "emptyTable": "No data available in table"
                },
                "data": dataGrid,
                "buttons": [
                ],
                "order": [0, 'desc'],
                "columns": [
                    { data: 'requestNumber' },
                    { data: "invNos" },
                    { data: "customer" },
                    { data: "companyName" },
                    { data: "penaltyAmount" }
                ],
                "columnDefs": [
                    { "targets": [0, 1, 2, 3, 4], "className": "text-center" }
                ],
                "dom": "<'row' <'col-md-12'B>><'row'<'col-md-6 col-sm-12'l><'col-md-6 col-sm-12'f>r><'table-scrollable't><'row'<'col-md-5 col-sm-12'i><'col-md-7 col-sm-12'p>>",
                "fnDrawCallback": function () {
                    ////l.stop();
                    //App.blockUI({ target: "#tblSummary", animate: !0 });
                    //Common.CheckError.List(tblSummary.data());
                    //App.unblockUI("#tblSummary");
                },
                "autoWidth": false
            });
            $('#mdlDetail').modal('show');

        }).catch(e => {
            Common.Alert.Error(parseApiError(e));
        }).finally(() => {
        });
    }
}

var API = {
    GetGridDetail: async function (data) {
        debugger;
        try {
            StatusID = data.StatusID;
            const response = await apiCall("Dashboard", `/ARD/Detail/${StatusID}`);
            debugger;
            return response;
        } catch (error) {
            throw error.cause.errors[0] || error;
        }
    }
}