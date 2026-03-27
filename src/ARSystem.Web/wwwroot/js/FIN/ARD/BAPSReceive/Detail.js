var startDate = new Date();
var endDate = new Date();
startDate.setDate(startDate.getDate() - 6);

$(function () {
    OnChange.Init();
    TableSONumberReceive.Init();
    TableSONumberReceive.Load();
    ButtonOnClick.Init();
});

var ButtonOnClick = {
    Init: function () {
        $("#btnBack").off("click").on("click", function () {
            window.location.href = "/Finance/ARD/BAPSReceive";
        });
    }
}

var OnChange = {
    Init: function () {
        OnChange.Received();
    },
    Received: function () {
        const formatDayMonthYear = (date) => {
            const day = String(date.getDate()).padStart(2, '0');
            const monthNames = ["Jan", "Feb", "Mar", "Apr", "May", "Jun",
                "Jul", "Aug", "Sep", "Oct", "Nov", "Dec"];
            const month = monthNames[date.getMonth()];
            const year = date.getFullYear();
            return `${day}-${month}-${year}`;
        };

        $("#fReceivedStartDate").val(formatDayMonthYear(startDate));
        $("#fReceivedEndDate").val(formatDayMonthYear(endDate));

        $("#fReceivedStartDate").datepicker({
            format: "dd-M-yyyy",
            autoclose: true
        }).on("changeDate", async function (e) {
            let start = e.date;

            let maxEnd = new Date(start);
            maxEnd.setDate(start.getDate() + 6);

            let today = new Date();

            let finalMaxEnd = maxEnd < today ? maxEnd : today;

            $("#fReceivedEndDate").datepicker("setStartDate", start);
            $("#fReceivedEndDate").datepicker("setEndDate", finalMaxEnd);

            $("#fReceivedEndDate").val("");
            tryLoadTable();
        });

        $("#fReceivedEndDate").datepicker({
            format: "dd-M-yyyy",
            autoclose: true
        }).on("changeDate", function () {
            tryLoadTable();
        });
    }
}

var TableSONumberReceive = {
    Init: function () {
        $("#tblSONumberReceived").DataTable({
            "scrollX": true,
            "destroy": true,
            "filter": true,
            "order": false,
            "data": [],
            "fixedColumns": {
                leftColumns: 2
            },
            "language": {
                "emptyTable": "No data available. Please fill in another range date."
            },
            "buttons": [
                {
                    extend: 'copy',
                    className: 'ar-dt-button-copy',
                    exportOptions: { columns: ':visible' },
                    text: '<i class="bx bx-copy"></i> Copy',
                    titleAttr: 'Copy'
                },
                {
                    text: '<i class="bx bx-file"></i> Excel',
                    titleAttr: 'Export to Excel',
                    className: 'ar-dt-button-excel',
                    action: function (e, dt, node, config) {
                        TableBAPSReceive.ExportExcel();
                    }
                },
                {
                    extend: 'colvis',
                    className: 'ar-dt-button-columns',
                    text: '<i class="bx bx-columns"></i> Column',
                    titleAttr: 'Show / Hide Columns'
                }
            ],
            "dom": "<'row'<'col-md-6 col-sm-12'l><'col-md-6 col-sm-12 text-end'<'d-flex flex-column align-items-end'<'dt-buttons-wrap mb-2'B><f>>>>" +
                "r<'table-scrollable't>" +
                "<'row'<'col-md-5 col-sm-12'i><'col-md-7 col-sm-12 text-end'p>>"
        })
    },
    Load: async function () {
        $("#loadingOverlay").show();
        const apiResponse = await API.GetGrid();
        var tblSONumberReceived = $("#tblSONumberReceived").DataTable({
            "scrollX": true,
            "orderCellsTop": true,
            "deferRender": true,
            "processing": true,
            "serverSide": false,
            "paging": true,
            "filter": true,
            "fixedColumns": {
                leftColumns: 2
            },
            "language": {
                "emptyTable": "No data available. Please fill in another range date."
            },
            "lengthMenu": [[10, 50, 100], ['10', '50', '100']],
            "destroy": true,
            "data": apiResponse.data,
            "buttons": [
                {
                    extend: 'copy',
                    className: 'ar-dt-button-copy',
                    exportOptions: { columns: ':visible' },
                    text: '<i class="bx bx-copy"></i> Copy',
                    titleAttr: 'Copy'
                },
                {
                    text: '<i class="bx bx-file"></i> Excel',
                    titleAttr: 'Export to Excel',
                    className: 'ar-dt-button-excel',
                    action: function (e, dt, node, config) {
                        TableBAPSReceive.ExportExcel();
                    }
                },
                {
                    extend: 'colvis',
                    className: 'ar-dt-button-columns',
                    text: '<i class="bx bx-columns"></i> Column',
                    titleAttr: 'Show / Hide Columns'
                }
            ],
            "columns": [
                {
                    data: null,
                    orderable: false,
                    render: function (data, type, row) {
                        return "Succeeded";
                    }
                },
                { data: "soNumber" },
                { data: 'siteIDCustomer' },
                { data: 'siteID' },
                { data: 'siteName' },
                { data: 'companyID' },
                { data: 'customerID' },
                { data: 'product' },
                { data: 'bapsType' },
                {
                    data: 'powerType',
                    render: function (data) {
                        return data ? data : "-";
                    }
                },
                {
                    data: 'lengthFO',
                    render: function (data) {
                        return data ? data : "-";
                    }
                },
                {
                    data: 'bapsNumber',
                    render: function (data) {
                        return data ? data : "-";
                    }
                },
                {
                    data: 'poNumber',
                    render: function (data) {
                        return data ? data : "-";
                    }
                },
                { data: 'mstCompanyInvoiceID' },
                { data: 'mstCustomerInvoiceID' },
                { data: 'invoiceType' },
                { data: 'invoiceTermType' },
                {
                    data: "startDateInvoice",
                    render: data => data ? moment(data).format("DD-MMM-YYYY") : "-"
                },
                {
                    data: "endDateInvoice",
                    render: data => data ? moment(data).format("DD-MMM-YYYY") : "-"
                },
                {
                    data: "startLeaseDate",
                    render: data => data ? moment(data).format("DD-MMM-YYYY") : "-"
                },
                {
                    data: "endLeaseDate",
                    render: data => data ? moment(data).format("DD-MMM-YYYY") : "-"
                },
                {
                    data: 'dismantleDate',
                    render: data => data ? moment(data).format("DD-MMM-YYYY") : "-"
                },
                {
                    data: 'submitRTIDate',
                    render: data => data ? moment(data).format("DD-MMM-YYYY") : "-"
                },
                { data: 'pphType' },
                {
                    data: 'isLossPPN',
                    render: function (data) {
                        if (data === true) return "Yes";
                        if (data === false) return "No";
                        return "-";
                    }
                },
                { data: 'currency' },
                {
                    data: 'basicPrice',
                    render: function (data) {
                        if (data == null) return "Rp 0.00";
                        return "Rp " + parseFloat(data)
                            .toLocaleString('en-US', { minimumFractionDigits: 2, maximumFractionDigits: 2 });
                    }
                },
                {
                    data: 'maintenancePrice',
                    render: function (data) {
                        if (data == null) return "Rp 0.00";
                        return "Rp " + parseFloat(data)
                            .toLocaleString('en-US', { minimumFractionDigits: 2, maximumFractionDigits: 2 });
                    }
                },
                {
                    data: 'amount',
                    render: function (data) {
                        if (data == null) return "Rp 0.00";
                        return "Rp " + parseFloat(data)
                            .toLocaleString('en-US', { minimumFractionDigits: 2, maximumFractionDigits: 2 });
                    }
                },
                {
                    data: 'ppnAmount',
                    render: function (data) {
                        if (data == null) return "Rp 0.00";
                        return "Rp " + parseFloat(data)
                            .toLocaleString('en-US', { minimumFractionDigits: 2, maximumFractionDigits: 2 });
                    }
                },
                {
                    data: 'lossPPNAmount',
                    render: function (data) {
                        if (data == null) return "Rp 0.00";
                        return "Rp " + parseFloat(data)
                            .toLocaleString('en-US', { minimumFractionDigits: 2, maximumFractionDigits: 2 });
                    }
                },
                {
                    data: 'statusEquipment',
                    render: function (data) {
                        return data ? data : "-";
                    }
                }
            ],
            "columnDefs": [
                { 'targets': [0, 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12, 13, 14, 15, 16, 17, 18, 19, 20, 21, 22, 23, 24, 25, 26, 27, 28, 29, 30, 31], 'className': 'dt-center', 'visible': true },
                { targets: [0, 1], orderable: false }
            ],
            "dom": "<'row'<'col-md-6 col-sm-12'l><'col-md-6 col-sm-12 text-end'<'d-flex flex-column align-items-end'<'dt-buttons-wrap mb-2'B><f>>>>" +
                "r<'table-scrollable't>" +
                "<'row'<'col-md-5 col-sm-12'i><'col-md-7 col-sm-12 text-end'p>>",
            "fnPreDrawCallback": function () {
            },
            "fnDrawCallback": function () {
            },
            "order": []
        });
        $("#loadingOverlay").hide();
    },
    ExportExcel: function () {
        window.open(`/Finance/ARD/BAPSReceive/ExportExcelSONumberReceived`, '_blank');
    }
}

var API = {
    GetGrid: async function () {
        try {
            var params = {
                ReceivedStartDate: $("#fReceivedStartDate").val(),
                ReceivedEndDate: $("#fReceivedEndDate").val(),
                SONumberList: [],
            };
            const response = await apiCall("ARD", "/BAPSReceive/Grid/Detail", "POST", params);
            return response;
        } catch (error) {
            Common.Alert.Error(error.cause.errors[0] || error);
        }
    }
}

function tryLoadTable() {
    const start = $("#fReceivedStartDate").val();
    const end = $("#fReceivedEndDate").val();

    if (start && end) {
        $("#loadingOverlay").show();
        TableSONumberReceive.Load().finally(() => {
            $("#loadingOverlay").hide();
        });
    }
}