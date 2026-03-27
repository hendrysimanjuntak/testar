var tblLog;

$(function () {
    TableRequest.Init();
    TableRequest.Load();
    TableLog.Init();
    ButtonOnClick.Init();
});

var ButtonOnClick = {
    Init: function () {
        $("#btnAddNewRequest").off("click").on("click", function () {
            window.location.href = "/Accounting/RAS/SONumbException/Request";
        });
    }
}

var TableRequest = {
    Init: function () {
        $("#tblRequest").DataTable({
            "destroy": true,
            "filter": true,
            "order": false,
            "data": []
        })
    },
    Load: async function () {
        const apiResponse = await API.GetGrid();
        var tblRequest = $("#tblRequest").DataTable({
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
                        TableRequest.ExportExcel();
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
                        var strReturn = '<div class="d-flex justify-content-center gap-2">';

                        strReturn += `<button class="btn btn-sm btn-primary btnDetail" data-id="${full.id}" data-request-number="${full.requestNumber}" title="Detail" style="padding:2px 6px; font-size:12px; border-radius:4px;">
                                                <i class="bx bx-detail"></i>
                                              </button>`;
                        strReturn += `<button class="btn btn-sm btn-primary btnLog" data-id="${full.id}" data-request-number="${full.requestNumber}" title="History Log" style="padding:2px 6px; font-size:12px; border-radius:4px;">
                                                <i class="bx bx-history"></i>
                                              </button>`;
                        strReturn += `</div>`
                        return strReturn;

                    }
                },
                { data: "requestNumber" },
                { data: 'totalSONumb' },
                { data: 'status' },
                {
                    data: 'createdDate', render: function (data) {
                        return Common.Format.ConvertJSONDateTime(data);
                    }
                },
                { data: 'pic' },
            ],
            "columnDefs": [
                { 'targets': [0, 1, 2, 3, 4], 'className': 'dt-center', 'visible': true },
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
        TableRequest.Event();
    },
    ExportExcel: function () {
        window.open(`/Accounting/RAS/SONumbException/ExportRequestData`, '_blank');

    },
    Event: function () {
        $('#tblRequest tbody').off("click", ".btnDetail").on("click", ".btnDetail", function () {
            var ID = $(this).attr("data-id");
            var encodedId = btoa(ID.toString())
            window.location.href = `/Accounting/RAS/SONumbException/Detail?ID=${encodedId}`;
        });
        $('#tblRequest tbody').off("click", ".btnLog").on("click", ".btnLog", async function () {
            try {
                var ID = $(this).attr("data-id");
                var RequestNumber = $(this).attr("data-request-number");
                $("#requestID").text(`History Log - ${RequestNumber}`);

                const apiResponse = await API.GetLog(ID);
                if (tblLog) {
                    tblLog.clear().rows.add(apiResponse.data).draw();
                }
                $('#modalLog').modal('show');

            } catch (error) {
                Common.Alert.Error(error.message || "Failed to load log data");
            }
        });
    }
}

var TableLog = {
    Init: function () {
        tblLog = $("#tblLog").DataTable({
            "orderCellsTop": true,
            "deferRender": true,
            "processing": true,
            "serverSide": false,
            "paging": true,
            "lengthMenu": [[10, 50, 100], ['10', '50', '100']],
            "destroy": true,
            "language": {
                "emptyTable": "No data available in table",
            },
            "dom": "",
            "columns": [
                { data: 'activity' },
                {
                    data: 'actionDate',
                    render: function (data) {
                        if (!data) return "";
                        var date = new Date(data);
                        var dd = String(date.getDate()).padStart(2, '0');
                        var mm = String(date.getMonth() + 1).padStart(2, '0');
                        var yyyy = date.getFullYear();
                        return `${dd}-${mm}-${yyyy} ${hh}:${min}:${ss}`;
                    }
                },
                { data: 'actionBy' },
                { data: 'remarks' }
            ],
            "columnDefs": [
                { 'targets': [0, 1, 2, 3], 'className': 'dt-center', 'visible': true },
            ],
            "order": []
        });
    }
}

var API = {
    GetGrid: async function () {
        try {
            const response = await apiCall("RAS", `/SONumbException/GridRequest`);
            return response;
        } catch (error) {
            Common.Alert.Error(error.cause.errors[0] || error);
            throw error;
        }
    },
    GetLog: async function (ID) {
        try {
            const response = await apiCall("RAS", `/SONumbException/GridRequest/Log?ID=${ID}`);
            return response;
        } catch (error) {
            Common.Alert.Error(error.cause.errors[0] || error);
            throw error;
        }
    }
}
