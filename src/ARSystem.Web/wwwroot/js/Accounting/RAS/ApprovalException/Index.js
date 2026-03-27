$(function () {
    OnChange.Init();
    DDL.Init();
    ButtonOnClick.Init();
    Table.Init();
    Table.Load();
});

var OnChange = {
    Init: function () {
        const now = new Date();
        const startDate = new Date(now.getFullYear(), now.getMonth(), 1);
        const endDate = new Date(now.getFullYear(), now.getMonth() + 1, 0);

        const formatDayMonthYear = (date) => {
            const day = String(date.getDate()).padStart(2, '0');
            const monthNames = ["Jan", "Feb", "Mar", "Apr", "May", "Jun",
                "Jul", "Aug", "Sep", "Oct", "Nov", "Dec"];
            const month = monthNames[date.getMonth()];
            const year = date.getFullYear();
            return `${day}-${month}-${year}`;
        };

        $("#StartPeriod").val(formatDayMonthYear(startDate));
        $("#EndPeriod").val(formatDayMonthYear(endDate));

        $("#StartPeriod, #EndPeriod").datepicker({
            format: "dd-M-yyyy",
            autoclose: true
        });
    }
}

var DDL = {
    Init: function () {
        $("#ddlStatus").html("");
        $("#ddlStatus").append("<option></option>");
        $("#ddlStatus").append("<option value='All'>All</option>");
        $("#ddlStatus").append("<option value='Request'>Request</option>");
        $("#ddlStatus").append("<option value='Approve'>Approve</option>");
        $("#ddlStatus").append("<option value='Reject'>Reject</option>");
        $("#ddlStatus").select2({ placeholder: "--Select Status--", width: '100%' });
    }
}

var ButtonOnClick = {
    Init: function () {
        $("#btnReset").on("click", function () {
            OnChange.Init();
            $("#ddlStatus").val("").trigger("change");
            var s = Spinner.Create("#btnReset");
            s.start();
            Promise.all([
                Table.Load()
            ]).then(() => {
                s.stop();
            });
        });
        $("#btnSearch").on("click", function () {
            var s = Spinner.Create("#btnSearch");
            s.start();
            Promise.all([
                Table.Load()
            ]).then(() => {
                s.stop();
            });
        });
    }
}

var Table = {
    Init: function () {
        $("#tblApprovalException").DataTable({
            "destroy": true,
            "filter": true,
            "order": false,
            "data": []
        })
    },
    Load: async function () {
        const apiResponse = await API.GetGrid();
        var tblApprovalException = $("#tblApprovalException").DataTable({
            "orderCellsTop": true,
            "deferRender": true,
            "processing": true,
            "serverSide": false,
            "paging": true,
            "filter": true,
            "lengthMenu": [[10, 50, 100], ['10', '50', '100']],
            "destroy": true,
            "language": {
                "emptyTable": "No data available in table",
            },
            "data": apiResponse.data,
            "buttons": [
                {
                    extend: 'copy',
                    extend: 'copy',
                    className: 'btn btn-outline-secondary',
                    exportOptions: { columns: ':visible' },
                    text: '<i class="bx bx-copy"></i> Copy',
                    titleAttr: 'Copy'
                },
                {
                    text: '<i class="bx bx-file"></i> Excel',
                    titleAttr: 'Export to Excel',
                    className: 'btn btn-outline-primary',
                    action: function (e, dt, node, config) {
                        Table.ExportExcel();
                    }
                },
                {
                    extend: 'colvis',
                    className: 'btn btn-outline-secondary',
                    text: '<i class="bx bx-columns"></i> Column',
                    titleAttr: 'Show / Hide Columns'
                }
            ],
            "columns": [
                {
                    orderable: false,
                    render: function (data, type, full) {
                        var button = "";
                        if (full.status === "Request") {
                            button += " <a class='btn btn-sm btn-primary btnDetail' type='button' title='Detail' style='padding:2px 6px; font-size:12px; border-radius:4px;'> <i class='bx bx-detail'></i></a>";
                        }

                        return button;
                    }
                },
                { data: "requestNumber" },
                { data: "totalSONumb" },
                { data: "status" },
                { data: "pic" },
                {
                    data: "requestDate", render: function (data) {
                        return Common.Format.ConvertJSONDateTime(data);
                    }
                },
                { data: "requestUser" }
            ],
            "columnDefs": [
                { 'targets': [0, 1, 2, 3, 4, 5], 'className': 'dt-center', 'visible': true },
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
        Table.Event();
    },
    ExportExcel: function () {
        window.open(`/Accounting/RAS/ApprovalException/Export`, '_blank');

    },
    Event: function () {
        $("#tblApprovalException").on("click", ".btnDetail", function (e) {
            var tblApprovalException = $("#tblApprovalException").DataTable();
            var tr = $(this).closest('tr');
            var row = tblApprovalException.row(tr);
            var dt = row.data();
            var ID = dt.id;
            window.location.href = `/Accounting/RAS/ApprovalException/SubmitApproval?ID=${ID}`;
        });
    }
}

var API = {
    GetGrid: async function () {
        try {
            const Status = $("#ddlStatus").val() == "All" ? null : $("#ddlStatus").val();
            const StartPeriod = $("#StartPeriod").val();
            const EndPeriod = $("#EndPeriod").val();
            const params = new URLSearchParams();
            if (Status) {
                params.append("Status", btoa(Status));
            }
            if (StartPeriod) {
                params.append("StartPeriod", API.safeBtoa(StartPeriod));
            }
            if (EndPeriod) {
                params.append("EndPeriod", API.safeBtoa(EndPeriod));
            }

            const queryString = params.toString();
            const response = await apiCall("RAS", `/ApprovalException/Grid/parameter${queryString ? "?" + queryString : ""}`);
            return response;
        } catch (error) {
            Common.Alert.Error(error.cause.errors[0] || error);
        }
    },
    safeBtoa: function (str) {
        return btoa(unescape(encodeURIComponent(str)));
    }
}
