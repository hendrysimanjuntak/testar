$(function () {
    Control.Init();

    Binding.Monitoring();
    TableRequest.Init();
    TableRequest.Load();

    $('#SignDate').datepicker({
        language: 'id',
        format: 'dd-MM-yyyy',
        autoclose: true,
        todayBtn: 'linked',
        todayHighlight: true
    });

    $("#btnSearch").off("click").on("click", function () {
        var s = Spinner.Create("#btnSearch");
        s.start();
        Promise.all([
            Binding.Monitoring(),
            TableRequest.Load()
        ]).then(() => {
            s.stop();
        });
    });
    $("#formRequest").off("click").on("click", function () {
        window.location.href = "/Accounting/RAS/StopAccrue/Request";
    });

    $("#btResetRequest").on("click", function () {
        Form.ClearFilter();
    });

    if ($("#hUserDeptCode").val() == "DE000419") {
        $("#formRequest").hide();
        $("#pnlDashboard").hide();
    };

});

var Control = {
    Init: function () {
        $("#IsActive").bootstrapToggle();
        Binding.Status();
        Binding.SubmisionType();
        Control.BindingDatePicker();
    },
    BindingDatePicker: function () {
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

    },
}

var Form = {
    GetFilter: function () {
        var param = {
            "StatusID": $("StatusID").val(),
            "SubmissionTypeID": $("SubmissionTypeID").val(),
            "StartPeriod": $("StartPeriod").val(),
            "EndPeriod": $("EndPeriod").val(),
        }
        return param;
    },
    ClearFilter: function () {
        $("#StatusID").val("").trigger("change");
        $("#SubmissionTypeID").val("").trigger("change");
        Control.BindingDatePicker();
    }
}

var Binding = {
    Status: async function () {
        try {
            const apiResponse = await API.GetStatusList();
            $("#StatusID").append("<option></option>");
            apiResponse.data.forEach(({ id, status }) => {
                $("#StatusID").append(`<option value="${id}">${status}</option>`);
            });
            $("#StatusID").select2({ placeholder: "Select Status" });
        } catch (e) {
            console.error(e)
        }
    },
    SubmisionType: async function () {
        try {
            const apiResponse = await API.GetSubmissionTypeList();
            $("#SubmissionTypeID").append("<option></option>");
            apiResponse.data.forEach(({ id, submissionType }) => {
                $("#SubmissionTypeID").append(`<option value="${id}">${submissionType}</option>`);
            });
            $("#SubmissionTypeID").select2({ placeholder: "Select Submission Type" });
        } catch (e) {

        }
    },
    Monitoring: async function () {
        try {
            const response = await apiCall("RAS", `/StopAccrue/DashboardAmount`);
            const data = response.data[0];

            if (data) {
                $("#txtThreshold").text(Common.Format.FormatCurrencyToBillion(data.threshold));
                $("#txtRemaining").text(Common.Format.FormatCurrencyToBillion(data.remaining));
                $("#txtProcess").text(Common.Format.FormatCurrencyToBillion(data.fpOnProcess));
                $("#txtFinished").text(Common.Format.FormatCurrencyToBillion(data.fpOnFinished));
            } else {
                $("#txtThreshold").text("0");
                $("#txtRemaining").text("0");
                $("#txtProcess").text("0");
                $("#txtFinished").text("0");
            }
        } catch (error) {
            Common.Alert.Error(error.message);
        }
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
        try {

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
                            TableRequest.ExportExcel();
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

                            var strReturn = '<div class="d-flex justify-content-center gap-2">';

                            if ([1, 4, 9, 13].includes(full.statusID)) {
                                strReturn += `<button class="btn btn-sm btn-primary btnUpdateRequest" data-id="${full.id}" title="Update">
                                            <i class="fa-solid fa-pen-to-square"></i>
                                         </button>`;
                            }
                            if (![1, 4, 9, 13].includes(full.statusID)) {
                                strReturn += `<button class="btn btn-sm btn-primary btnDetail" data-id="${full.id}" title="Detail">
                                                <i class="fa-solid fa-table-list"></i>
                                              </button>`;
                            }
                            if (full.statusID == "15") {
                                strReturn += `<button class="btn btn-sm btn-primary btnDownloadDocument" data-id="${full.id}" title="Download">
                                                <i class="fa-solid fa-download"></i>
                                              </button>`;
                                strReturn += `<button class="btn btn-sm btn-primary btnUploadDocument" data-id="${full.id}" title="Upload">
                                                <i class="fa-solid fa-upload"></i>
                                              </button>`;
                            }
                            if (full.statusID == "16") {
                                if (!full.filePath.trim()) {
                                    strReturn += `<button class="btn btn-sm btn-primary" data-id="${full.id}" title="File is not valid" disabled>
                                                <i class="fa-solid fa-download"></i>
                                              </button>`;
                                } else {
                                    strReturn += `<button class="btn btn-sm btn-primary btnDownloadFinalDocument" data-id="${full.id}" title="Download">
                                                <i class="fa-solid fa-download"></i>
                                              </button>`;
                                }
                            }
                            strReturn += `</div>`
                            return strReturn;

                        }
                    },
                    { /*1*/
                        data: "requestNumber"
                    },
                    { /*2*/
                        data: 'initiatorName'
                    },
                    { /*3*/
                        data: 'activityOwner'
                    },
                    { /*4*/
                        data: 'createdDate', render: function (data) {
                            return Common.Format.ConvertJSONDateTime(data);
                        }
                    },
                    { /*5*/
                        data: 'startEffectiveDate', render: function (data) {
                            return Common.Format.ConvertJSONDate(data);
                        }
                    },
                    { /*6*/
                        data: 'endEffectiveDate', render: function (data) {
                            return Common.Format.ConvertJSONDate(data);
                        }
                    },
                    { /*7*/
                        data: 'status'
                    },
                    { /*8*/
                        data: 'submissionType'
                    }
                ],
                "columnDefs": [
                    { "targets": "_all", "className": "text-center" }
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
        } finally {

        }
    },
    ExportExcel: function () {
        const StatusID = $("#StatusID").val();
        const SubmissionTypeID = $("#SubmissionTypeID").val();
        const StartPeriod = $("#StartPeriod").val();
        const EndPeriod = $("#EndPeriod").val();

        const params = new URLSearchParams();
        if (StatusID) {
            params.append("StatusID", btoa(StatusID));
        }
        if (SubmissionTypeID) {
            params.append("SubmissionTypeID", btoa(SubmissionTypeID));
        }
        if (StartPeriod) {
            params.append("StartPeriod", btoa(StartPeriod));
        }
        if (EndPeriod) {
            params.append("EndPeriod", btoa(EndPeriod));
        }
        const queryString = params.toString();
        window.open(`/Accounting/RAS/StopAccrue/ExportRequestData?${queryString}`, '_blank');

    },
    GetData: async function (data) {
        try {
            var dataResponse = await apiCall("RAS", `/vwStopAccrue?${new URLSearchParams(data).toString()}`)
            this.Load(dataResponse);
        } catch (e) {
            alert(`Error Get Data Header : ${e}`)
        }
    },
    Event: function () {
        $('#tblRequest tbody').off("click", ".btnUpdateRequest").on("click", ".btnUpdateRequest", function () {
            var trxStopAccrueID = $(this).attr("data-id");
            window.location.href = `/Accounting/RAS/StopAccrue/Update?trxStopAccrueID=${trxStopAccrueID}`;
        });
        $('#tblRequest tbody').off("click", ".btnDetail").on("click", ".btnDetail", function () {
            var trxStopAccrueID = $(this).attr("data-id");
            window.location.href = `/Accounting/RAS/StopAccrue/Detail?trxStopAccrueID=${trxStopAccrueID}`;
        });
        $('#tblRequest tbody').off("click", ".btnApproval").on("click", ".btnApproval", function () {
            var trxStopAccrueID = $(this).attr("data-id");
            window.location.href = `/Accounting/RAS/StopAccrue/SubmitApproval?trxStopAccrueID=${trxStopAccrueID}`;
        });
        $("#tblRequest tbody").off("click", ".btnDownloadDocument").on("click", ".btnDownloadDocument", function () {
            var s = Spinner.Create(this);
            s.start();
            var trxStopAccrueID = $(this).attr("data-id");
            window.open(`/Accounting/RAS/StopAccrue/DownloadDocument?trxStopAccrueID=${btoa(trxStopAccrueID)}`, '_blank');
            s.stop();
        });
        $('#tblRequest tbody').off("click", ".btnDownloadFinalDocument").on("click", ".btnDownloadFinalDocument", function () {
            let table = $('#tblRequest').DataTable();
            let rowData = table.row($(this).closest('tr')).data();
            var filePath = rowData.filePath;
            openUrl(window.location.origin, filePath, true);
        });
        $("#tblRequest tbody").off("click", ".btnUploadDocument").on("click", ".btnUploadDocument", function () {
            debugger
            let table = $('#tblRequest').DataTable();
            let rowData = table.row($(this).closest('tr')).data();
            $("#docRequestNumber").text(`Submit Document (${rowData.requestNumber})`);
            $("#btnUpload").attr("data-id", rowData.id);
            $("#mdlUploadDoc").modal("show");
        });
        $("#selectDoc").on('click', function () {
            $("#Attachment").trigger('click');
        });
        $("#Attachment").on("change", function () {

            if (this.files && this.files.length > 0) {
                const fileName = this.files[0].name;
                $("#rUploadDoc").val(fileName);
            } else {
                $("#rUploadDoc").val('No file selected');
            }
        });

        $("#btnCloseUpload").off("click").on("click", async function () {
            $('#rUploadDoc').val('');
            $('#SignDate').val('');
        });

        $("#btnUpload").off("click").on("click", async function () {
            var s = Spinner.Create(this);
            s.start();
            var formData = new FormData();

            var id = $(this).attr("data-id");
            formData.append("TrxStopAccrueID", id);

            var fileDoc = $('#Attachment')[0].files[0] || null;
            var SignDate = $('#SignDate').val();

            if (!fileDoc) {
                s.stop();
                Common.Alert.Warning("Please upload a document first.");
                return;
            }

            if (!SignDate) {
                s.stop();
                Common.Alert.Warning("Please select a sign date.");
                return;
            }

            formData.append("Document", fileDoc);
            formData.append("SignDate", SignDate);

            try {
                const response = await apiCall("RAS", "/StopAccrue/Document/SubmitSignedDocument", "POST", formData);
                Common.Alert.Success(response.message, function () {
                    $("#mdlUploadDoc").modal("hide");
                    window.location.reload();
                });
            } catch (error) {
                Common.Alert.Error(error?.cause?.errors[0] || error);
            } finally {
                s.stop();
            }
        });
    }
}

var API = {
    GetStatusList: async function () {
        try {
            const response = await apiCall("TBIGSYSDB01_TBGARSystem", "/mstStopAccrueStatus");
            return response;
        } catch (error) {
            Common.Alert.Error(error.cause.errors[0] || error);
        }
    },
    GetSubmissionTypeList: async function () {
        try {
            const response = await apiCall("TBIGSYSDB01_TBGARSystem", "/mstStopAccrueSubmissionType");
            return response;
        } catch (error) {
            Common.Alert.Error(error.cause.errors[0] || error);
        }
    },
    GetGrid: async function () {
        try {
            const StatusID = $("#StatusID").val();
            const SubmissionTypeID = $("#SubmissionTypeID").val();
            const StartPeriod = $("#StartPeriod").val();
            const EndPeriod = $("#EndPeriod").val();

            const params = new URLSearchParams();
            if (StatusID) {
                params.append("StatusID", btoa(StatusID));
            }
            if (SubmissionTypeID) {
                params.append("SubmissionTypeID", btoa(SubmissionTypeID));
            }
            if (StartPeriod) {
                params.append("StartPeriod", API.safeBtoa(StartPeriod));
            }
            if (EndPeriod) {
                params.append("EndPeriod", API.safeBtoa(EndPeriod));
            }

            const queryString = params.toString();
            const response = await apiCall("RAS", `/StopAccrue/GridRequest/parameter${queryString ? "?" + queryString : ""}`);
            return response;
        } catch (error) {
            Common.Alert.Error(error.cause.errors[0] || error);
        }
    },
    safeBtoa: function (str) {
        return btoa(unescape(encodeURIComponent(str)));
    }
}
