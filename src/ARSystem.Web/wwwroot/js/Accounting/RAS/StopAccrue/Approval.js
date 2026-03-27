var TableApproval;
$(function () {
    Control.Init();
    $("#btnSearch").off("click").on("click", function () {
        Table.Load();
    });
    $("#btResetRequest").on("click", function () {
        Form.ClearFilter();
    })
});

var Control = {
    Init: function () {
        $("#IsActive").bootstrapToggle();
        Binding.Status();
        Binding.SubmisionType();
        Table.Init();
        Table.Load();
    }
}

var Form = {
    GetFilter: function () {
        var param = {
            "StatusID": $("StatusID").val(),
            "SubmissionTypeID": $("SubmissionTypeID").val(),
        }
        return param;
    },
    ClearFilter: function () {
        $("#StatusID").val("").trigger("change");
        $("#SubmissionTypeID").val("").trigger("change");
    }
}

var Binding = {
    Status: async function () {
        try {
            const response = await apiCall("TBIGSYSDB01_TBGARSystem", "/mstStopAccrueStatus");
            $("#StatusID").append("<option></option>");
            response.data.forEach(({ id, status }) => {
                $("#StatusID").append(`<option value="${id}">${status}</option>`);
            });
            $("#StatusID").select2({ placeholder: "Select Activity Status", width: "80%" });
        } catch (error) {
            Common.Alert.Error(error?.cause?.errors[0] || error);
        }
    },
    SubmisionType: async function () {
        try {
            const response = await apiCall("TBIGSYSDB01_TBGARSystem", "/mstStopAccrueSubmissionType");
            $("#SubmissionTypeID").append("<option></option>");
            response.data.forEach(({ id, submissionType }) => {
                $("#SubmissionTypeID").append(`<option value="${id}">${submissionType}</option>`);
            });
            $("#SubmissionTypeID").select2({ placeholder: "Select Submission Type", width: "80%" });
        } catch (error) {
            Common.Alert.Error(error?.cause?.errors[0] || error);
        }
    }
}

var Table = {
    Init: function () {
        TableApproval = $("#tblRequest").DataTable({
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
            "buttons": [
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
                    action: function (e, dt, node, config) {
                        Table.ExportExcel();
                    }
                },
                {
                    extend: 'colvis',
                    className: 'ar-dt-button-columns',
                    text: '<i class="fa fa-columns"></i> Column',
                    titleAttr: 'Show / Hide Columns'
                }
            ],
            "columns": [
                { /*0*/
                    "orderable": false,
                    "data": null,
                    "render": function (data, type, row, meta) {
                        return meta.row + 1;
                    }
                },
                { /*1*/
                    orderable: false,
                    render: function (data, type, full) {
                        var strReturn = "";
                        strReturn = `<button class="btn btn-sm btn-primary btnSubmitApproval" data-id="${full.id}" title="Approval">
                                            <i class="fa-solid fa-pen-to-square"></i>
                                         </button>`;
                        return strReturn;

                    }
                },
                { /*2*/
                    data: "requestNumber"
                },
                { /*3*/
                    data: 'initiatorName'
                },
                { /*4*/
                    data: 'activityOwner'
                },
                { /*5*/
                    data: 'createdDate', render: function (data) {
                        return Common.Format.ConvertJSONDateTime(data);
                    }
                },
                { /*6*/
                    data: 'startEffectiveDate', render: function (data) {
                        return Common.Format.ConvertJSONDate(data);
                    }
                },
                { /*7*/
                    data: 'endEffectiveDate', render: function (data) {
                        return Common.Format.ConvertJSONDate(data);
                    }
                },
                { /*8*/
                    data: 'status'
                },
                { /*9*/
                    data: 'submissionType'
                }
            ],
            "columnDefs": [
                {
                    "targets": [2, 3, 4, 5, 8], "className": "text-left"
                },
                {
                    "targets": [6, 7,], "className": "text-center"
                }
            ],
            "dom": "<'row'<'col-md-6 col-sm-12'l><'col-md-6 col-sm-12 text-end'<'d-flex flex-column align-items-end'<'dt-buttons-wrap mb-2'B><f>>>>" +
                "r<'table-scrollable't>" +
                "<'row'<'col-md-5 col-sm-12'i><'col-md-7 col-sm-12 text-end'p>>",
            "order": []
        });

    },
    ExportExcel: function () {
        const StatusID = $("#StatusID").val();
        const SubmissionTypeID = $("#SubmissionTypeID").val();
        const params = new URLSearchParams();
        if (StatusID) {
            params.append("StatusID", btoa(StatusID));
        }
        if (SubmissionTypeID) {
            params.append("SubmissionTypeID", btoa(SubmissionTypeID));
        }
        const queryString = params.toString();
        window.open(`/Accounting/RAS/StopAccrue/ExportRequestData?${queryString}`, '_blank');

    },
    Load: async function () {
        try {
            const queryString = this.GetTableParam();
            const response = await apiCall("RAS", `/StopAccrue/GridRequest/Approval${queryString ? "?" + queryString : ""}`);
            TableApproval.clear().rows.add(response.data).draw();
        } catch (error) {
            Common.Alert.Error(error?.cause?.errors[0] || error);
        } finally {
            this.Event();
        }
    },
    GetTableParam: function () {
        const StatusID = $("#StatusID").val();
        const SubmissionTypeID = $("#SubmissionTypeID").val();

        const params = new URLSearchParams();
        if (StatusID) {
            params.append("StatusID", btoa(StatusID));
        }
        if (SubmissionTypeID) {
            params.append("SubmissionTypeID", btoa(SubmissionTypeID));
        }
        const queryString = params.toString();
        return queryString;
    },
    Event: function () {
        $('#tblRequest tbody').off("click", ".btnSubmitApproval").on("click", ".btnSubmitApproval", function () {
            var trxStopAccrueID = $(this).attr("data-id");
            window.location.href = `/Accounting/RAS/StopAccrue/SubmitApproval?trxStopAccrueID=${trxStopAccrueID}`;
        });
    }
}
