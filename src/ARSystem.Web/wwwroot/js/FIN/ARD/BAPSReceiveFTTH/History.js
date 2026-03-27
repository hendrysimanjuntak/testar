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
            window.location.href = "/Finance/ARD/BAPSReceiveFTTH";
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

        $("#fStartReceivedDate").val(formatDayMonthYear(startDate));
        $("#fEndReceivedDate").val(formatDayMonthYear(endDate));

        $("#fStartReceivedDate, #fEndReceivedDate").datepicker({
            format: "dd-M-yyyy",
            autoclose: true,
            todayHighlight: true
        });

        // Re-attach logic separately to ensure init works first
        $("#fStartReceivedDate").on("changeDate", function (e) {
            let start = e.date;
            let maxEnd = new Date(start);
            maxEnd.setDate(start.getDate() + 6);

            let today = new Date();
            let finalMaxEnd = maxEnd < today ? maxEnd : today;

            $("#fEndReceivedDate").datepicker("setStartDate", start);
            $("#fEndReceivedDate").datepicker("setEndDate", finalMaxEnd);
            $("#fEndReceivedDate").datepicker("setDate", null);
            tryLoadTable();
        });

        $("#fEndReceivedDate").on("changeDate", function () {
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
                    className: 'btn btn-secondary',
                    exportOptions: { columns: ':visible' },
                    text: '<i class="bx bx-copy"></i> Copy',
                    titleAttr: 'Copy'
                },
                {
                    text: '<i class="bx bx-spreadsheet"></i> Excel',
                    titleAttr: 'Export to Excel',
                    className: 'btn btn-success',
                    action: function (e, dt, node, config) {
                        TableBAPSReceiveFTTH.ExportExcel();
                    }
                },
                {
                    extend: 'colvis',
                    className: 'btn btn-info',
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
        const dataList = apiResponse.data.filter(x => x.isReceive !== null)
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
            "data": dataList,
            "buttons": [
                {
                    extend: 'copy',
                    className: 'btn btn-secondary',
                    exportOptions: { columns: ':visible' },
                    text: '<i class="bx bx-copy"></i> Copy',
                    titleAttr: 'Copy'
                },
                {
                    text: '<i class="bx bx-spreadsheet"></i> Excel',
                    titleAttr: 'Export to Excel',
                    className: 'btn btn-success',
                    action: function (e, dt, node, config) {
                        TableBAPSReceiveFTTH.ExportExcel();
                    }
                },
                {
                    extend: 'colvis',
                    className: 'btn btn-info',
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
                {
                    data: "documentNumber",
                    render: function (data) {
                        return data ? data : "-";
                    }
                },
                {
                    data: 'companyID',
                    render: function (data) {
                        return data ? data : "-";
                    }
                },
                {
                    data: 'customerID',
                    render: function (data) {
                        return data ? data : "-";
                    }
                },
                {
                    data: 'bapsType',
                    render: function (data) {
                        return data ? data : "-";
                    }
                },
                {
                    data: 'sourceData',
                    render: function (data) {
                        return data ? data : "-";
                    }
                },
                {
                    data: "startInvoiceDate",
                    render: data => data ? moment(data).format("DD-MMM-YYYY") : "-"
                },
                {
                    data: "endInvoiceDate",
                    render: data => data ? moment(data).format("DD-MMM-YYYY") : "-"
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
                    data: 'totalSONumb',
                    render: function (data) {
                        return data ? data : "-";
                    }
                }
            ],
            "columnDefs": [
                { 'targets': '_all', 'className': 'dt-center' },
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
        window.open(`/Finance/ARD/BAPSReceiveFTTH/ExportExcelSONumberReceived`, '_blank');
    }
}

var API = {
    GetGrid: async function () {
        try {
            var params = {
                StartReceivedDate: $("#fStartReceivedDate").val(),
                EndReceivedDate: $("#fEndReceivedDate").val()
            };
            const response = await apiCall("ARD", "/BAPSReceiveFTTH/Grid", "POST", params);
            return response;
        } catch (error) {
            Common.Alert.Error(error.cause.errors[0] || error);
        }
    }
}

function tryLoadTable() {
    const start = $("#fStartReceivedDate").val();
    const end = $("#fEndReceivedDate").val();

    if (start && end) {
        $("#loadingOverlay").show();
        TableSONumberReceive.Load().finally(() => {
            $("#loadingOverlay").hide();
        });
    }
}