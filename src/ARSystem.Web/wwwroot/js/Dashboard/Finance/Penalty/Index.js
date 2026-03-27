let sampleData = [];
let showAmount = false;
let chart;

$(function () {
    Control.Init();
    TableSummary.Init();
    TableSummaryMonth.Init();
    TableSummaryDetail.Init();

    Statistic.Search();
    TableSummary.Search();
    TableSummaryMonth.Search();

    PieChart.Search();
    BarChart.Search();

    LatestUpdate.Load();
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
        Control.BindingStatus();

        $("#chart").hide();
        $("#summaryDetail").hide();

        $("#btnReset").off("click").on("click", function () {
            Control.BindingDatePicker();
            Control.BindingCompany();
            Control.BindingDeploymentGroup();
            Control.BindingRegion();

            $("#OperatorId").val("ALL").trigger('change');
            $("#QuarterId").val("").trigger('change');
            $("#Cluster").val("").trigger('change');
            $("#fsPenaltyYear").val("2025").trigger('change');
            $("#fsStatus").val(0).trigger('change');
        });

        $("#btnSearch").off("click").on("click", function () {
            Statistic.Search();
            TableSummary.Search();
            TableSummaryMonth.Search();
            PieChart.Search();
            BarChart.Search();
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

            $("#OperatorId").empty();

            $("#OperatorId").append('<option value="ALL">All</option>');

            response.data.forEach(({ operatorId, operator }) => {
                $("#OperatorId").append(`<option value="${operatorId}">${operator}</option>`);
            });

            $("#OperatorId").select2({ width: "80%" });

            $("#OperatorId").val("ALL").trigger("change");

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
        const operator = String($("#OperatorId").val() || "").trim();
        const year = $("#fsPenaltyYear").val();
        const status = $("#fsStatus").val();

        return {
            OperatorId: (!operator || operator === "ALL") ? null : operator,
            Year: year ? parseInt(year) : new Date().getFullYear(),
            StatusID: status === "0" ? null : status
        };
    },
    BindingParamsMonth: function () {
        return this.BindingParams();
    },
    BindingStatus: function () {
        $("#fsStatus").select2({
            placeholder: "All",
            width: "80%"
        });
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

var LatestUpdate = {
    Load: async function () {
        try {
            const params = Control.BindingParams();
            const response = await apiCall("Dashboard", "/FTTH/DashboardPenalty/Summary", "POST", params);

            const data = Array.isArray(response) ? response : response?.data || [];
            if (!data || data.length === 0) {
                $("#LastUpdated").html("No data available");
                return;
            }

            const dates = data
                .map(item => item.createdDate ? new Date(item.createdDate) : null)
                .filter(d => d);

            if (dates.length > 0) {
                const latestDate = new Date(Math.max(...dates));
                const formatted = formatDateCustom(latestDate);
                $("#LastUpdated").html("<b><i> Last Updated: " + formatted + "</i></b>");
            } else {
            }

        } catch (err) {
            console.error("Error LatestUpdate:", err);
            $("#LastUpdated").html("Error loading latest update");
        }
    }
};

var TableSummary = {
    Init: function () {
        $("#tblSummary").DataTable({
            destroy: true,
            searching: false,
            ordering: false,
            data: []
        });
    },
    Search: async function () {
        try {
            const params = Control.BindingParams();
            const apiResponse = await apiCall("Dashboard", "/FTTH/DashboardPenalty/Summary", "POST", params);

            if ($.fn.DataTable.isDataTable("#tblSummary")) {
                $("#tblSummary").DataTable().clear().destroy();
            }

            var dataSource = Array.isArray(apiResponse) ? apiResponse : apiResponse.data;

            var tblSummary = $("#tblSummary").DataTable({
                orderCellsTop: true,
                deferRender: true,
                processing: true,
                serverSide: false,
                paging: true,
                filter: true,
                lengthMenu: [[10, 50, 100], ['10', '50', '100']],
                destroy: true,
                language: {
                    emptyTable: "No data available in table",
                },
                data: dataSource,
                buttons: [
                    {
                        extend: 'copy',
                        className: 'ar-dt-button-copy',
                        exportOptions: { columns: ':visible' },
                        text: '<i class="fa-regular fa-clone"></i> Copy',
                        titleAttr: 'Copy'
                    },
                    {
                        text: '<i class="fa-regular fa-file-excel"></i> Excel',
                        titleAttr: 'Export to Excel',
                        className: 'ar-dt-button-excel',
                        action: function () {
                            TableSummary.ExportExcel(params);
                        }
                    },
                    {
                        extend: 'colvis',
                        className: 'ar-dt-button-columns',
                        text: '<i class="fa fa-columns"></i> Column',
                        titleAttr: 'Show / Hide Columns'
                    }
                ],
                columns: [
                    { data: "operatorID", title: "Operator" },
                    {
                        data: "dpp",
                        title: "DPP",
                        render: function (data) {
                            return Common.Format.FormatCurrency(data);
                        }
                    },
                    {
                        data: "penaltyKeterlambatan",
                        title: "Penalty",
                        render: function (data, type, row) {
                            if (type === "display") {
                                return `<a href="javascript:void(0)" style="color:#4887F6;text-decoration:none;" 
                                    onclick="event.preventDefault(); TableSummary.ShowDetail('${row.customerID}', $('#fsPenaltyYear').val())">
                                    ${Common.Format.FormatCurrency(data)}
                                </a>`;
                            }
                            return data;
                        }
                    },
                    {
                        data: "percentage",
                        title: "% Penalty",
                        render: function (data, type, row) {
                            if (type === "display" && data != null) {
                                return data.toFixed(2) + "%";
                            }
                            return data;
                        }
                    },
                    {
                        data: "percentageAll",
                        title: "% All",
                        render: function (data, type, row) {
                            if (type === "display" && data != null) {
                                return data.toFixed(2) + "%";
                            }
                            return data;
                        }
                    }
                ],
                columnDefs: [
                    { targets: "_all", orderable: false, className: "text-center align-middle" }
                ],
                dom:
                    "<'row'<'col-md-6 col-sm-12'l><'col-md-6 col-sm-12 text-end'<'d-flex flex-column align-items-end'<'dt-buttons-wrap mb-2'B><f>>>>" +
                    "r<'table-scrollable't>" +
                    "<'row'<'col-md-5 col-sm-12'i><'col-md-7 col-sm-12 text-end'p>>",
                footerCallback: function (row, data, start, end, display) {
                    const api = this.api();
                    const intVal = i => typeof i === 'string'
                        ? parseFloat(i.replace(/[\$,]/g, '')) || 0
                        : typeof i === 'number' ? i : 0;

                    const totalDpp = api.column(1).data().reduce((a, b) => intVal(a) + intVal(b), 0);
                    $(api.column(1).footer()).html(totalDpp.toLocaleString());

                    const totalPenalty = api.column(2).data().reduce((a, b) => intVal(a) + intVal(b), 0);
                    $(api.column(2).footer()).html(
                        `<a href="javascript:void(0)" style="color:#4887F6;text-decoration:none;" onclick="TableSummary.ShowAllDetail('penalty')">
                            ${totalPenalty.toLocaleString(undefined, { minimumFractionDigits: 2, maximumFractionDigits: 2 })}
                        </a>`
                    );

                    const floatVal = v => {
                        if (v == null || v === "") return 0;

                        return parseFloat(
                            v.toString()
                                .replace("%", "")  // hilangkan tanda persen
                                .replace(/,/g, "") // hilangkan koma ribuan kalau ada
                        ) || 0;
                    };



                    //const totalPercentage = api.column(3).data().toArray().reduce((sum, val) => sum + intVal(val), 0);
                    //$(api.column(3).footer()).html(totalPercentage.toFixed(2) + "%");


                    //const totalAll = api.column(4).data().toArray().reduce((sum, val) => sum + intVal(val), 0);
                    //$(api.column(4).footer()).html(totalAll.toFixed(2) + "%");
                    // % Penalty (kolom index 3)
                    const dataArr = api.column(3).data().toArray();
                    const total = dataArr.reduce((sum, val) => sum + floatVal(val), 0);
                    const avg = total / dataArr.length;
                    $(api.column(3).footer()).html(avg.toFixed(2) + "%");
                    // % All (kolom index 4)
                    const dataArrAll = api.column(4).data().toArray();
                    const totalAll = dataArrAll.reduce((sum, val) => sum + floatVal(val), 0);
                    const avgAll = totalAll / dataArrAll.length;
                    $(api.column(4).footer()).html(avgAll.toFixed(2) + "%");

                },
                initComplete: function () {
                    const api = this.api();
                    const data = api.rows().data().toArray();

                    if (data.length > 0) {
                        const dates = data
                            .map(item => item.createdDate ? new Date(item.createdDate) : null)
                            .filter(d => d);

                        if (dates.length > 0) {
                            const latestDate = new Date(Math.max(...dates));
                            $("#LastUpdated").html("Latest update: " + latestDate.toLocaleString());
                        } else {
                            $("#LastUpdated").html("Latest update: (no createdDate found)");
                        }
                    } else {
                        $("#LastUpdated").html("No data available");
                    }
                }
            });

        } catch (err) {
            console.error("Error loading table:", err);
            alert("Error loading summary table: " + (err.message || err));
        }
    },
    ExportExcel: async function (params) {
        try {
            const blob = await apiCallBlob("Dashboard", "/FTTH/DashboardPenalty/ExportExcel", "POST", params);
            const url = window.URL.createObjectURL(blob);
            const a = document.createElement("a");
            a.href = url;
            a.download = "Summary Detail Per-Operator.xlsx";
            document.body.appendChild(a);
            a.click();
            a.remove();
            window.URL.revokeObjectURL(url);
        } catch (error) {
            alert("Export failed: " + error.message);
        }
    },
    ExportExcelDetail: async function (params) {
        try {
            const blob = await apiCallBlob(
                "Dashboard",
                "/FTTH/DashboardPenaltyDetail/ExportExcel",
                "POST",
                params
            );

            const url = window.URL.createObjectURL(blob);
            const a = document.createElement("a");
            a.href = url;
            a.download = "Summary Detail Per-Operator Detail.xlsx";
            document.body.appendChild(a);
            a.click();
            a.remove();
            window.URL.revokeObjectURL(url);

        } catch (error) {
            alert("Export failed: " + error.message);
        }
    },
    ShowDetail: async function (customerID, Year) {
        const tableId = "#tblDetail1";

        if ($.fn.DataTable.isDataTable(tableId)) {
            $(tableId).DataTable().clear().destroy();
        }

        const params = { CustomerID: customerID, Year: Year };
        const apiResponse = await apiCall(
            "Dashboard",
            "/FTTH/DashboardPenaltyDetail/Detail",
            "POST",
            params
        );

        const dataSource = Array.isArray(apiResponse) ? apiResponse : (apiResponse.data || []);

        var tbl = $("#tblDetail1").DataTable({
            apiType: "Dashboard",
            endpoint: "/FTTH/DashboardPenaltyDetail/Detail",
            tableId: tableId,
            searching: true,
            orderCellsTop: true,
            deferRender: true,
            processing: true,
            scrollX: true,
            lengthMenu: [[10, 50, 100], ['10', '50', '100']],
            data: dataSource,
            columns: ColumnBuilder([
                { data: "invoiceNumber", title: "Invoice Header" },
                { data: "company", title: "Company" },
                { data: "customerID", title: "Customer" },
                { data: "receiptDate", title: "Receipt Date", type: "date" },
                { data: "dueDate", title: "Due Date", type: "date" },
                { data: "paidDate", title: "Paid Date", type: "date" },
                { data: "aging", title: "Aging" },
                { data: "dpp", title: "DPP Amount", type: "currency" },
                { data: "maxPercentagePenaltyToDPP", title: "% Max Penalty" },
                { data: "penaltyAmount", title: "Penalty Amount", type: "currency" },
                {
                    data: "percentage",
                    title: "% Penalty to DPP",
                    render: d => d != null ? parseFloat(d).toFixed(2) + "%" : "0.00%"
                },
                {
                    data: "percentageAll",
                    title: "% Penalty to All Invoice",
                    render: d => d != null ? parseFloat(d).toFixed(2) + "%" : "0.00%"
                },
                { data: "status", title: "Status" }
            ]),
            columnDefs: [
                { targets: [7, 9], render: $.fn.dataTable.render.number(',', '.', 2, 'Rp ') },
                { targets: [8, 10, 11], render: d => d != null ? d + "%" : "-" },
                {
                    targets: 3,
                    render: d => d
                        ? new Date(d).toLocaleDateString("en-GB", { day: "2-digit", month: "short", year: "numeric" }).replace(/ /g, "-")
                        : "-"
                },
                {
                    targets: 4,
                    render: d => d
                        ? new Date(d).toLocaleDateString("en-GB", { day: "2-digit", month: "short", year: "numeric" }).replace(/ /g, "-")
                        : "-"
                },
                {
                    targets: 5,
                    render: d => d
                        ? new Date(d).toLocaleDateString("en-GB", { day: "2-digit", month: "short", year: "numeric" }).replace(/ /g, "-")
                        : "-"
                },
                { targets: "_all", orderable: false, className: "text-center" }
            ],
            dom:
                "<'row'<'col-md-6 col-sm-12'l><'col-md-6 col-sm-12 text-end'<'d-flex flex-column align-items-end'<'dt-buttons-wrap mb-2'B><f>>>>" +
                "r<'table-scrollable't>" +
                "<'row'<'col-md-5 col-sm-12'i><'col-md-7 col-sm-12 text-end'p>>",
            buttons: [
                {
                    text: '<i class="fa-regular fa-file-excel"></i> Excel',
                    titleAttr: 'Export to Excel',
                    className: 'ar-dt-button-excel',
                    action: function () {
                        TableSummary.ExportExcelDetail(params);
                    }
                },
                {
                    extend: 'colvis',
                    className: 'ar-dt-button-columns',
                    text: '<i class="fa fa-columns"></i> Column',
                    titleAttr: 'Show / Hide Columns'
                }
            ]
        });

        $("#mdlDetail1").modal("show");

        $("#mdlDetail1").on("shown.bs.modal", function () {
            tbl.columns.adjust().draw();
        });
    },

    ShowAllDetail: async function () {
        const tableId = "#tblDetail1";

        if ($.fn.DataTable.isDataTable(tableId)) {
            $(tableId).DataTable().clear().destroy();
        }

        const params = {
            CustomerID: ($("#OperatorId").val() === "ALL" ? null : $("#OperatorId").val()),
            Year: $("#fsPenaltyYear").val()
        };

        const apiResponse = await apiCall(
            "Dashboard",
            "/FTTH/DashboardPenaltyDetail/DetailAll",
            "POST",
            params
        );

        const dataSource = Array.isArray(apiResponse) ? apiResponse : (apiResponse.data || []);

        var tbl = $("#tblDetail1").DataTable({
            apiType: "Dashboard",
            endpoint: "/FTTH/DashboardPenaltyDetail/DetailAll",
            tableId: tableId,
            searching: true,
            orderCellsTop: true,
            deferRender: true,
            processing: true,
            scrollX: true,
            lengthMenu: [[10, 50, 100], ["10", "50", "100"]],
            data: dataSource,
            columns: ColumnBuilder([
                { data: "invoiceNumber", title: "Invoice Header" },
                { data: "company", title: "Company" },
                { data: "customerID", title: "Customer" },
                { data: "receiptDate", title: "Receipt Date", type: "date" },
                { data: "dueDate", title: "Due Date", type: "date" },
                { data: "paidDate", title: "Paid Date", type: "date" },
                { data: "aging", title: "Aging" },
                { data: "dpp", title: "DPP Amount", type: "currency" },
                { data: "maxPercentagePenaltyToDPP", title: "% Max Penalty" },
                { data: "penaltyAmount", title: "Penalty Amount", type: "currency" },
                {
                    data: "percentage",
                    title: "% Penalty to DPP",
                    render: d => d != null ? parseFloat(d).toFixed(2) + "%" : "0.00%"
                },
                {
                    data: "percentageAll",
                    title: "% Penalty to All Invoice",
                    render: d => d != null ? parseFloat(d).toFixed(2) + "%" : "0.00%"
                },
                { data: "status", title: "Status" }
            ]),
            columnDefs: [
                { targets: [6, 8], render: $.fn.dataTable.render.number(",", ".", 2, "Rp ") },
                { targets: [7, 9, 10], render: d => d != null ? d + "%" : "-" },
                {
                    targets: 3,
                    render: d => d
                        ? new Date(d).toLocaleDateString("en-GB", { day: "2-digit", month: "short", year: "numeric" }).replace(/ /g, "-")
                        : "-"
                },
                {
                    targets: 4,
                    render: d => d
                        ? new Date(d).toLocaleDateString("en-GB", { day: "2-digit", month: "short", year: "numeric" }).replace(/ /g, "-")
                        : "-"
                },
                { targets: "_all", orderable: false, className: "text-center" }
            ],
            dom:
                "<'row'<'col-md-6 col-sm-12'l><'col-md-6 col-sm-12 text-end'<'d-flex flex-column align-items-end'<'dt-buttons-wrap mb-2'B><f>>>>" +
                "r<'table-scrollable't>" +
                "<'row'<'col-md-5 col-sm-12'i><'col-md-7 col-sm-12 text-end'p>>",
            buttons: [
                {
                    text: '<i class="fa-regular fa-file-excel"></i> Excel',
                    titleAttr: 'Export to Excel',
                    className: 'ar-dt-button-excel',
                    action: function (e, dt, button, config) {
                        const searchVal = dt.search();

                        const newParams = {
                            CustomerID: ($("#OperatorId").val() === "ALL" ? null : $("#OperatorId").val()),
                            Year: $("#fsPenaltyYear").val(),
                            Search: searchVal
                        };

                        TableSummary.ExportExcelDetail(newParams);
                    }
                },
                {
                    extend: 'colvis',
                    className: 'ar-dt-button-columns',
                    text: '<i class="fa fa-columns"></i> Column',
                    titleAttr: 'Show / Hide Columns'
                }
            ],
            excelCall: () => TableSummary.ExportExcelDetail(params),
        });

        $("#mdlDetail1").modal("show");

        $("#mdlDetail1").on("shown.bs.modal", function () {
            tbl.columns.adjust().draw();
        });
    }



};

var TableSummaryMonth = {
    Init: function () {
        $("#tblSummaryMonth").DataTable({
            destroy: true,
            searching: false,
            ordering: false,
            data: []
        });
    },

    Search: async function () {
        try {
            const params = Control.BindingParamsMonth();
            const apiResponse = await apiCall("Dashboard", "/FTTH/DashboardPenaltyMonth/SummaryMonth", "POST", params);

            if ($.fn.DataTable.isDataTable("#tblSummaryMonth")) {
                $("#tblSummaryMonth").DataTable().clear().destroy();
            }

            const monthNames = [
                '', 'Januari', 'Februari', 'Maret', 'April', 'Mei', 'Juni',
                'Juli', 'Agustus', 'September', 'Oktober', 'November', 'Desember'
            ];

            var dataSource = Array.isArray(apiResponse) ? apiResponse : apiResponse.data;

            var tblSummaryMonth = $("#tblSummaryMonth").DataTable({
                orderCellsTop: true,
                deferRender: true,
                processing: true,
                serverSide: false,
                paging: true,
                filter: true,
                lengthMenu: [[10, 50, 100], ['10', '50', '100']],
                destroy: true,
                language: {
                    emptyTable: "No data available in table",
                },
                data: dataSource,
                buttons: [
                    {
                        extend: 'copy',
                        className: 'ar-dt-button-copy',
                        exportOptions: { columns: ':visible' },
                        text: '<i class="fa-regular fa-clone"></i> Copy',
                        titleAttr: 'Copy'
                    },
                    {
                        text: '<i class="fa-regular fa-file-excel"></i> Excel',
                        titleAttr: 'Export to Excel',
                        className: 'ar-dt-button-excel',
                        action: function () {
                            TableSummaryMonth.ExportExcelMonth(params);
                        }
                    },
                    {
                        extend: 'colvis',
                        className: 'ar-dt-button-columns',
                        text: '<i class="fa fa-columns"></i> Column',
                        titleAttr: 'Show / Hide Columns'
                    }
                ],
                columns: [
                    {
                        data: "month",
                        title: "Month",
                        render: function (data) {
                            return monthNames[data] || "-";
                        }
                    },
                    {
                        data: "totalDPP",
                        title: "DPP (Before Tax)",
                        render: function (data) {
                            return Common.Format.FormatCurrency(data);
                        }
                    },
                    {
                        data: "penaltyKeterlambatan",
                        title: "Amount Penalty Keterlambatan",
                        render: function (data, type, row) {
                            if (type === "display") {
                                return `<a href="javascript:void(0)" 
                                    style="color:#4887F6;text-decoration:none;" 
                                    onclick="event.preventDefault(); TableSummaryMonth.ShowDetail('${row.customerID}', $('#fsPenaltyYear').val())">
                                    ${Common.Format.FormatCurrency(data)}
                                </a>`;
                            }
                            return data;
                        }
                    },
                    {
                        data: "percentage",
                        title: "% Penalty",
                        render: function (data, type) {
                            if (type === "display" && data != null) {
                                return data.toFixed(2) + "%";
                            }
                            return data;
                        }
                    },
                    {
                        data: "percentageAll",
                        title: "% All",
                        render: function (data, type) {
                            if (type === "display" && data != null) {
                                return data.toFixed(2) + "%";
                            }
                            return data;
                        }
                    }
                ],
                columnDefs: [
                    { targets: "_all", orderable: false, className: "text-center align-middle" }
                ],
                dom:
                    "<'row'<'col-md-6 col-sm-12'l><'col-md-6 col-sm-12 text-end'<'d-flex flex-column align-items-end'<'dt-buttons-wrap mb-2'B><f>>>>" +
                    "r<'table-scrollable't>" +
                    "<'row'<'col-md-5 col-sm-12'i><'col-md-7 col-sm-12 text-end'p>>",
                footerCallback: function (row, data, start, end, display) {
                    const api = this.api();

                    const intVal = i => typeof i === 'string'
                        ? parseFloat(i.replace(/[\$,]/g, '')) || 0
                        : typeof i === 'number' ? i : 0;

                    /*const floatVal = i => (i == null || i === "" || isNaN(i)) ? 0 : parseFloat(i);*/
                    function floatVal(v) {
                        if (v === null || v === undefined) return 0;

                        // convert ke string dulu
                        let s = v.toString().trim();

                        // hilangkan %
                        s = s.replace("%", "");

                        // kalau format angka cukup normal, parse langsung
                        const num = parseFloat(s);

                        return isNaN(num) ? 0 : num;
                    }




                    const totalDpp = api.column(1).data().reduce((a, b) => intVal(a) + intVal(b), 0);
                    $(api.column(1).footer()).html(totalDpp.toLocaleString());

                    const totalPenalty = api.column(2).data().reduce((a, b) => intVal(a) + intVal(b), 0);
                    $(api.column(2).footer()).html(
                        `<a href="javascript:void(0)" style="color:#4887F6;text-decoration:none;" onclick="TableSummaryMonth.ShowAllDetail()">
                            ${Number(totalPenalty).toLocaleString(undefined, { minimumFractionDigits: 2, maximumFractionDigits: 2 })}
                        </a>`
                    );


                    //const totalPercentage = api.column(3).data().toArray().reduce((sum, val) => sum + floatVal(val), 0);
                    //$(api.column(3).footer()).html(totalPercentage.toFixed(2) + "%");

                    //const totalAll = api.column(4).data().toArray().reduce((sum, val) => sum + floatVal(val), 0);
                    //$(api.column(4).footer()).html(totalAll.toFixed(2) + "%");

                    // % Penalty (kolom index 3)
                    const dataArr = api.column(3).data().toArray();
                    const total = dataArr.reduce((sum, val) => sum + floatVal(val), 0);
                    const avg = total / dataArr.length;
                    $(api.column(3).footer()).html(avg.toFixed(2) + "%");
                    // % All (kolom index 4)
                    const dataArrAll = api.column(4).data().toArray();
                    const totalAll = dataArrAll.reduce((sum, val) => sum + floatVal(val), 0);
                    const avgAll = totalAll / dataArrAll.length;
                    $(api.column(4).footer()).html(avgAll.toFixed(2) + "%");
                }
            });

        } catch (err) {
            console.error("Error loading table:", err);
            alert("Error loading summary table: " + (err.message || err));
        }
    },

    ExportExcelMonth: async function (params) {
        try {
            const blob = await apiCallBlob("Dashboard", "/FTTH/DashboardPenalty/ExportExcelMonth", "POST", params);
            const url = window.URL.createObjectURL(blob);
            const a = document.createElement("a");
            a.href = url;
            a.download = "Summary Detail Per-Month.xlsx";
            document.body.appendChild(a);
            a.click();
            a.remove();
            window.URL.revokeObjectURL(url);
        } catch (error) {
            alert("Export failed: " + error.message);
        }
    },
    ExportExcelMonthDetail: async function (params) {
        try {
            const blob = await apiCallBlob(
                "Dashboard",
                "/FTTH/DashboardPenaltyDetail/ExportExcelMonth",
                "POST",
                params
            );

            const url = window.URL.createObjectURL(blob);
            const a = document.createElement("a");
            a.href = url;
            a.download = "Summary Detail Per-Month Detail.xlsx";
            document.body.appendChild(a);
            a.click();
            a.remove();
            window.URL.revokeObjectURL(url);

        } catch (error) {
            alert("Export failed: " + error.message);
        }
    },
    ShowDetail: async function (customerID, Year) {
        debugger;
        const tableId = "#tblDetail1";

        if ($.fn.DataTable.isDataTable(tableId)) {
            $(tableId).DataTable().clear().destroy();
        }

        const params = { CustomerID: customerID, Year: Year };
        const apiResponse = await apiCall(
            "Dashboard",
            "/FTTH/DashboardPenaltyDetail/Detail",
            "POST",
            params
        );

        const dataSource = Array.isArray(apiResponse) ? apiResponse : (apiResponse.data || []);

        var tbl = $("#tblDetail1").DataTable({
            apiType: "Dashboard",
            endpoint: "/FTTH/DashboardPenaltyDetail/Detail",
            tableId: tableId,
            searching: true,
            orderCellsTop: true,
            deferRender: true,
            processing: true,
            scrollX: true,
            lengthMenu: [[10, 50, 100], ['10', '50', '100']],
            data: dataSource,
            columns: ColumnBuilder([
                { data: "invoiceNumber", title: "Invoice Header" },
                { data: "company", title: "Company" },
                { data: "customerID", title: "Customer" },
                { data: "receiptDate", title: "Receipt Date", type: "date" },
                { data: "dueDate", title: "Due Date", type: "date" },
                { data: "paidDate", title: "Paid Date", type: "date" },
                { data: "aging", title: "Aging" },
                { data: "dpp", title: "DPP Amount", type: "currency" },
                { data: "maxPercentagePenaltyToDPP", title: "% Max Penalty" },
                { data: "penaltyAmount", title: "Penalty Amount", type: "currency" },
                {
                    data: "percentage",
                    title: "% Penalty to DPP",
                    render: d => d != null ? parseFloat(d).toFixed(2) + "%" : "0.00%"
                },
                {
                    data: "percentageAll",
                    title: "% Penalty to All Invoice",
                    render: d => d != null ? parseFloat(d).toFixed(2) + "%" : "0.00%"
                },
                { data: "status", title: "Status" }
            ]),
            columnDefs: [
                { targets: [6, 8], render: $.fn.dataTable.render.number(',', '.', 2, 'Rp ') },
                { targets: [7, 9, 10], render: d => d != null ? d + "%" : "-" },
                {
                    targets: 3,
                    render: d => d
                        ? new Date(d).toLocaleDateString("en-GB", { day: "2-digit", month: "short", year: "numeric" }).replace(/ /g, "-")
                        : "-"
                },
                {
                    targets: 4,
                    render: d => d
                        ? new Date(d).toLocaleDateString("en-GB", { day: "2-digit", month: "short", year: "numeric" }).replace(/ /g, "-")
                        : "-"
                },
                { targets: "_all", orderable: false, className: "text-center" }
            ],
            dom:
                "<'row'<'col-md-6 col-sm-12'l><'col-md-6 col-sm-12 text-end'<'d-flex flex-column align-items-end'<'dt-buttons-wrap mb-2'B><f>>>>" +
                "r<'table-scrollable't>" +
                "<'row'<'col-md-5 col-sm-12'i><'col-md-7 col-sm-12 text-end'p>>",
            buttons: [
                {
                    text: '<i class="fa-regular fa-file-excel"></i> Excel',
                    titleAttr: 'Export to Excel',
                    className: 'ar-dt-button-excel',
                    action: function () {
                        TableSummaryMonth.ExportExcelMonthDetail(params);
                    }
                },
                {
                    extend: 'colvis',
                    className: 'ar-dt-button-columns',
                    text: '<i class="fa fa-columns"></i> Column',
                    titleAttr: 'Show / Hide Columns'
                }
            ]
        });

        $("#mdlDetail1").modal("show");

        $("#mdlDetail1").on("shown.bs.modal", function () {
            tbl.columns.adjust().draw();
        });
    },
    ShowAllDetail: async function () {
        const tableId = "#tblDetail1";

        if ($.fn.DataTable.isDataTable(tableId)) {
            $(tableId).DataTable().clear().destroy();
        }

        const params = {
            CustomerID: ($("#OperatorId").val() === "ALL" ? null : $("#OperatorId").val()),
            Year: $("#fsPenaltyYear").val()
        };

        const apiResponse = await apiCall(
            "Dashboard",
            "/FTTH/DashboardPenaltyDetail/DetailAll",
            "POST",
            params
        );

        const dataSource = Array.isArray(apiResponse) ? apiResponse : (apiResponse.data || []);

        var tbl = $("#tblDetail1").DataTable({
            apiType: "Dashboard",
            endpoint: "/FTTH/DashboardPenaltyDetail/DetailAll",
            tableId: tableId,
            searching: true,
            orderCellsTop: true,
            deferRender: true,
            processing: true,
            scrollX: true,
            lengthMenu: [[10, 50, 100], ["10", "50", "100"]],
            data: dataSource,
            columns: ColumnBuilder([
                { data: "invoiceNumber", title: "Invoice Header" },
                { data: "company", title: "Company" },
                { data: "customerID", title: "Customer" },
                { data: "receiptDate", title: "Receipt Date", type: "date" },
                { data: "dueDate", title: "Due Date", type: "date" },
                { data: "paidDate", title: "Paid Date", type: "date" },
                { data: "aging", title: "Aging" },
                { data: "dpp", title: "DPP Amount", type: "currency" },
                { data: "maxPercentagePenaltyToDPP", title: "% Max Penalty" },
                { data: "penaltyAmount", title: "Penalty Amount", type: "currency" },
                {
                    data: "percentage",
                    title: "% Penalty to DPP",
                    render: d => d != null ? parseFloat(d).toFixed(2) + "%" : "0.00%"
                },
                {
                    data: "percentageAll",
                    title: "% Penalty to All Invoice",
                    render: d => d != null ? parseFloat(d).toFixed(2) + "%" : "0.00%"
                },
                { data: "status", title: "Status" }
            ]),
            columnDefs: [
                { targets: [6, 8], render: $.fn.dataTable.render.number(",", ".", 2, "Rp ") },
                { targets: [7, 9, 10], render: d => d != null ? d + "%" : "-" },
                {
                    targets: 3,
                    render: d => d
                        ? new Date(d).toLocaleDateString("en-GB", { day: "2-digit", month: "short", year: "numeric" }).replace(/ /g, "-")
                        : "-"
                },
                {
                    targets: 4,
                    render: d => d
                        ? new Date(d).toLocaleDateString("en-GB", { day: "2-digit", month: "short", year: "numeric" }).replace(/ /g, "-")
                        : "-"
                },
                { targets: "_all", orderable: false, className: "text-center" }
            ],
            dom:
                "<'row'<'col-md-6 col-sm-12'l><'col-md-6 col-sm-12 text-end'<'d-flex flex-column align-items-end'<'dt-buttons-wrap mb-2'B><f>>>>" +
                "r<'table-scrollable't>" +
                "<'row'<'col-md-5 col-sm-12'i><'col-md-7 col-sm-12 text-end'p>>",
            buttons: [
                {
                    text: '<i class="fa-regular fa-file-excel"></i> Excel',
                    titleAttr: 'Export to Excel',
                    className: 'ar-dt-button-excel',
                    action: function (e, dt, button, config) {
                        const searchVal = dt.search();

                        const newParams = {
                            CustomerID: ($("#OperatorId").val() === "ALL" ? null : $("#OperatorId").val()),
                            Year: $("#fsPenaltyYear").val(),
                            Search: searchVal
                        };

                        TableSummaryMonth.ExportExcelMonthDetail(newParams);
                    }
                },
                {
                    extend: 'colvis',
                    className: 'ar-dt-button-columns',
                    text: '<i class="fa fa-columns"></i> Column',
                    titleAttr: 'Show / Hide Columns'
                }
            ],
            excelCall: () => TableSummaryMonth.ExportExcelMonthDetail(params),
        });

        $("#mdlDetail1").modal("show");

        $("#mdlDetail1").on("shown.bs.modal", function () {
            tbl.columns.adjust().draw();
        });
    }

};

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
                    endpoint: "/FTTH/DashboardPenalty/SummaryDetail",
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
                    endpoint: "/FTTH/DashboardPenalty/SummaryDetail",
                    tableId: tableId,
                    columns: ColumnBuilder([
                        { data: "total" },
                        { data: "jan" },
                        { data: "feb" },
                        { data: "mar" },
                        { data: "apr" },
                        { data: "may" },
                        { data: "jun" },
                        { data: "jul" },
                        { data: "aug" },
                        { data: "sep" },
                        { data: "oct" },
                        { data: "nov" },
                        { data: "dec" }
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
            const response = await fetch("/Dashboard/FTTH/Homepass/ExportExcel", {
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
            a.download = "Summary Penalty.xlsx";
            document.body.appendChild(a);
            a.click();
            a.remove();
            window.URL.revokeObjectURL(url);
        } catch (error) {
            alert("Export failed: " + error.message);
        }
    },

}

var Graphh = {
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

        /*Graph.BindingToggleSwitch();*/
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
        var sc = window.SneatColors || {};
        return {
            labels: sampleData.map(d => d.month),
            datasets: [{
                label: showAmount ? 'Amount (Million)' : 'Total Item',
                data: showAmount
                    ? sampleData.map(d => d.amount)
                    : sampleData.map(d => d.totalItem),
                borderColor: sc.primary || '#696CFF',
                backgroundColor: 'rgba(105, 108, 255, 0.15)',
                fill: true,
                pointStyle: 'circle',
                pointBackgroundColor: sc.primary || '#696CFF',
                pointBorderColor: 'transparent',
                pointRadius: 3,
                pointHoverRadius: 6,
                pointHoverBorderWidth: 3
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
        const cardBody = canvas.closest('.card-body');

        await PieChart.LoadChartData();

        const isReady = toggleChartState(PieChart, canvas, cardBody, PieChart.sampleData);
        if (!isReady) return;

        const chartData = await PieChart.BuildChartData();

        if (PieChart.chart) {
            PieChart.chart.destroy();
            PieChart.chart = null;
            ctx.clearRect(0, 0, canvas.width, canvas.height);
        }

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
                            return percentage !== undefined && percentage >= 3
                                ? percentage.toFixed(2) + '%' : '';
                        }
                    },
                    tooltip: {
                        callbacks: {
                            label: function (context) {
                                return ' ' + (context.label || '') + ': ' + context.parsed.toFixed(2) + '%';
                            }
                        }
                    }
                }
            },
            plugins: [CustomDataLabels]
        });

    },
    LoadChartData: async function () {
        try {
            const params = Control.BindingParams();
            const response = await apiCall("Dashboard", "/FTTH/DashboardPenalty/Chart", "POST", params);
            let rawData = [];
            if (Array.isArray(response)) {
                rawData = response;
            } else if (response && Array.isArray(response.data)) {
                rawData = response.data;
            } else {
                console.warn("Unexpected API response:", response);
            }
            PieChart.sampleData = rawData.map(item => ({
                label: item.customerID?.toUpperCase() || 'UNKNOWN',
                percentage: item.percentage ?? 0,
                customerID: item.customerID ?? 0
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
                data: PieChart.sampleData.map(function (d) { return d.percentage; }),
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
        const cardBody = canvas.closest('.card-body');

        await BarChart.LoadChartData();

        const isReady = toggleChartState(BarChart, canvas, cardBody, BarChart.sampleData);
        if (!isReady) return;

        const chartData = await BarChart.BuildChartData();

        if (BarChart.chart) {
            BarChart.chart.destroy();
        }

        BarChart.chart = new Chart(ctx, {
            type: 'bar',
            data: chartData,
            options: {
                responsive: true,
                maintainAspectRatio: false,
                scales: {
                    y: {
                        beginAtZero: true,
                        ticks: {
                            stepSize: 5,
                            callback: function (value) {
                                return value + "%";
                            }
                        },
                        grid: { borderDash: [5, 5] }
                    },
                    x: {
                        grid: { display: false }
                    }
                },
                plugins: {
                    legend: { display: false },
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
                            return percentage !== undefined ? percentage.toFixed(2) + '%' : '';
                        }
                    }
                }
            },
            plugins: [CustomBarLabels]
        });
    },
    LoadChartData: async function () {
        try {
            const params = Control.BindingParams();
            const response = await apiCall("Dashboard", "/FTTH/DashboardPenaltyMonth/BarChart", "POST", params);
            let rawData = [];

            if (Array.isArray(response)) {
                rawData = response;
            } else if (response && Array.isArray(response.data)) {
                rawData = response.data;
            } else {
                console.warn("Unexpected API response:", response);
            }
            BarChart.sampleData = rawData.map(item => {
                const label = Helper.getMonthLabel(item.month);
                return {
                    label: label,
                    percentage: item.percentage ?? 0,
                    month: item.month ?? 0
                };
            });
            BarChart.sampleData.sort((a, b) => a.month - b.month);
        } catch (error) {
            console.error("Error loading chart data:", error);
            BarChart.sampleData = [];
        }
    },
    BuildChartData: async function () {
        var sc = window.SneatColors || {};
        return {
            labels: BarChart.sampleData.map(function (d) { return d.label; }),
            datasets: [{
                data: BarChart.sampleData.map(function (d) { return d.percentage; }),
                backgroundColor: sc.primary || '#696CFF',
                borderColor: 'transparent',
                maxBarThickness: 30
            }]
        };
    }
}

const thisYear = new Date().getFullYear();
const startYear = thisYear - 5;
const endYear = thisYear;

for (let y = startYear; y <= endYear; y++) {
    $('#fsPenaltyYear').append(
        $('<option>', { value: y, text: y })
    );
}
$('#fsPenaltyYear').val(thisYear).trigger('change');
$('#fsPenaltyYear').select2({
    placeholder: "Pilih Tahun",
    width: '100%'
});

$(document).ready(function () {
    $("#btBackLog").on('click', function () {
        $("#mdlDetail1").modal('hide');
    });
});
function formatDateCustom(date) {
    const day = String(date.getDate()).padStart(2, "0");
    const month = date.toLocaleString("en-GB", { month: "short" });
    const year = date.getFullYear();
    const hour = String(date.getHours()).padStart(2, "0");
    const min = String(date.getMinutes()).padStart(2, "0");
    const sec = String(date.getSeconds()).padStart(2, "0");
    return `${day}-${month}-${year} ${hour}:${min}:${sec}`;
}

$("#tblDetail1").DataTable({
    autoWidth: true,
    scrollX: true,
    columnDefs: [
        { targets: "_all", orderable: false, className: "text-center align-middle" }
    ]
});

var dzThemeBtn = document.querySelector(".dz-theme-mode");
if (dzThemeBtn) {
    dzThemeBtn.addEventListener("click", function () {
        if (PieChart.chart) PieChart.chart.update();
        if (BarChart.chart) BarChart.chart.update();
    });
}
function toggleChartState(chartObj, canvas, cardBody, sampleData) {
    const chartContainer = document.getElementById("pieChartContainer");
    const existingMsg = cardBody.querySelector(".chart-empty-msg");
    const wrapper = cardBody.querySelector(".table-responsive");
    if (!sampleData || (Array.isArray(sampleData) && sampleData.length === 0)) {
        if (chartObj.chart) {
            chartObj.chart.destroy();
            chartObj.chart = null;
            const ctx = canvas.getContext('2d');
            ctx.clearRect(0, 0, canvas.width, canvas.height);
        }

        canvas.style.display = "none";

        cardBody.style.minHeight = "80px";
        cardBody.style.height = "80px";
        cardBody.style.padding = "10px";

        if (chartContainer) {
            chartContainer.style.display = "none";
        }

        if (wrapper) {
            wrapper.style.display = "none";
        }

        if (!existingMsg) {
            const msg = document.createElement("div");
            msg.className = "chart-empty-msg text-center text-muted d-flex align-items-center justify-content-center";
            msg.style.height = "100%";
            msg.innerText = "No data available in chart";
            cardBody.appendChild(msg);
        }
        return false;
    } else {
        if (chartObj.chart) {
            chartObj.chart.destroy();
            chartObj.chart = null;
            const ctx = canvas.getContext('2d');
            ctx.clearRect(0, 0, canvas.width, canvas.height);
        }

        if (chartContainer) {
            chartContainer.style.display = "block";
        }

        if (wrapper) {
            wrapper.style.display = "block";
        }

        canvas.style.height = "300px";
        canvas.style.display = "block";

        cardBody.style.minHeight = "300px";
        cardBody.style.height = "auto";

        if (existingMsg) existingMsg.remove();

        return true;
    }
}

async function apiCallBlob(apiType, endpoint, method = 'GET', data = null) {
    if (typeof API_URLS === 'undefined') {
        throw new Error('undefined');
    }

    apiType = apiType.toLowerCase();
    const baseUrl = normalizedApiUrls[apiType];
    if (!baseUrl) {
        throw new Error("Tipe API tidak valid:" + apiType);
    }

    const fullUrl = baseUrl + endpoint;
    const upperCaseMethod = method.toUpperCase();

    const headers = {};
    const config = {
        method: upperCaseMethod,
        headers: headers,
        credentials: 'include'
    };

    if (upperCaseMethod !== 'GET') {
        if (data && data instanceof FormData) {
            config.body = data;
        } else if (data) {
            headers['Content-Type'] = 'application/json';
            config.body = JSON.stringify(data);
        }
    }

    try {
        const response = await fetch(fullUrl, config);
        if (!response.ok) {
            throw new Error(`HTTP error! Status: ${response.status}`);
        }
        return await response.blob();
    } catch (error) {
        console.error("API call (blob) ke " + fullUrl + " gagal: " + error.message);
        throw error;
    }
}

var CustomDataLabels = {
    id: 'customDataLabels',
    afterDatasetsDraw(chart, args, options) {
        const { ctx } = chart;

        chart.data.datasets.forEach((dataset, i) => {
            const meta = chart.getDatasetMeta(i);
            if (!meta.hidden) {
                meta.data.forEach((element, index) => {
                    const value = dataset.data[index];
                    const percentage = PieChart.sampleData[index]?.percentage ?? 0;

                    const { x, y } = element.tooltipPosition();

                    ctx.fillStyle = '#fff';
                    ctx.font = 'bold 14px sans-serif';
                    ctx.textAlign = 'center';
                    ctx.textBaseline = 'middle';

                    ctx.fillText(`${percentage.toFixed(2)}%`, x, y);
                });
            }
        });
    }
};

var CustomBarLabels = {
    id: 'customBarLabels',
    afterDatasetsDraw(chart) {
        const { ctx } = chart;
        const theme = document.documentElement.getAttribute('data-bs-theme');
        const labelColor = theme === "dark" ? "#B6BEE3" : "#343A40";

        chart.data.datasets.forEach((dataset, i) => {
            const meta = chart.getDatasetMeta(i);
            if (!meta.hidden) {
                meta.data.forEach((element, index) => {
                    const rawValue = dataset.data[index];
                    const value = Number(rawValue) || 0;

                    const { x, y } = element.tooltipPosition();

                    ctx.save();
                    ctx.fillStyle = labelColor;
                    ctx.font = 'bold 12px Roboto';
                    ctx.textAlign = 'center';
                    ctx.textBaseline = 'bottom';

                    ctx.fillText(`${value.toFixed(2)}%`, x, y - 5);
                    ctx.restore();
                });
            }
        });
    }
};

var Helper = {
    formatDateToLocalISO: function (input) {
        const parsedDate = new Date(Date.parse(input));
        return parsedDate.toISOString();
    },

    monthNames: ["JAN", "FEB", "MAR", "APR", "MAY", "JUN",
        "JUL", "AUG", "SEP", "OCT", "NOV", "DEC"],

    getMonthLabel: function (monthNumber) {
        const index = Number(monthNumber) - 1;
        return this.monthNames[index] ?? 'UNKNOWN';
    }
};
