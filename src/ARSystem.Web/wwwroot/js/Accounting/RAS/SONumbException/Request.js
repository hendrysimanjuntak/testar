let RequestData = {};
let CriteriaList = [];
let SONumbList = [];
let AllPreviewList = [];
let ValidPreviewList = [];
let InvalidPreviewList = [];
let SelectedSONumb = [];
let AllPreviewCount = 0;
let InvalidCount = 0;
let ValidCount = 0;
let MappedSONumberData = [];
let DetailCaseList = [];
let AllDetailCaseList = [];
let UploadInformation = {};
let TempMappingValidData = [];
var tblMappedSONumberView;


$(function () {
    $("#formCreateEdit").validate();
    Control.Init();

});

var Control = {
    Init: function () {
        SmartWizard.Init();
        Table.Init();

    },
    UploadSONumber: async function () {
        var fileInput = document.getElementById("UploadSONumberFile");
        var formData = new FormData();
        formData.append('File', fileInput.files[0]);
        var s = Spinner.Create("#btnUpload");
        s.start();
        Api.ValidateSONumber(formData).then(ResponseApi => {
            AllPreviewList = [];
            ValidPreviewList = [];
            InvalidPreviewList = [];
            AllPreviewCount = 0;
            InvalidCount = 0;
            ValidCount = 0;
            $.each(ResponseApi.data, function (i, item) {

                AllPreviewCount++;
                if (item.errorMessage.trim() == "") {
                    ValidCount++;
                } else {
                    InvalidCount++;
                }
                var _DataPreview = {
                    ID: item.id,
                    SONumber: item.soNumber,
                    DismantleDate: item.dismantleDateException,
                    Remarks: item.remarks,
                    ErrorMessage: item.errorMessage,
                    WarningMessage: item.warningMessage
                };
                if (item.errorMessage.trim() == "") {
                    ValidPreviewList.push(_DataPreview);
                } else {
                    InvalidPreviewList.push(_DataPreview);
                }
            });
            Table.Preview.LoadData();
            SmartWizard.Step1.ValidationMessage();
            UploadInformation.TotalValid = ValidPreviewList.length;
            UploadInformation.TotalInvalid = InvalidPreviewList.length;
        }).catch(error => {
            Common.Alert.Error(error.message);
        }).finally(() => {
            s.stop();
            $("#pnlUploadPreview").fadeIn();
            $(window).trigger('resize');
        });

    }
}

var SmartWizard = {
    Init: function () {
        $('#smartwizard').smartWizard({
            selected: 0,
            theme: 'dots',
            justified: true,
            autoAdjustHeight: true,
            toolbar: {
                position: 'none'
            },
            transition: {
                animation: 'slideHorizontal',
            },
            keyboard: {
                keyNavigation: false
            }
        }).on('leaveStep', function (e, anchorObject, stepIndex, stepDirection) {
            let isValid = true;
            const currentStep = '#step-' + (stepIndex + 1); // ID step yang aktif

            if (stepDirection === "forward") {
                if (stepIndex === 0) {
                    isValid = $(currentStep + ' :input').valid();
                } else if (stepIndex === 1) {
                    isValid = $(currentStep + ' :input').valid();
                } else if (stepIndex === 2) {
                    isValid = $(currentStep + ' :input').valid();
                } else {

                }
            }

            if (!isValid) {
                e.preventDefault();
                return false;
            }

            return true;
        });
        $('#smartwizard').smartWizard('reset');
        this.Step1.Init();
        this.Step2.Init();
        this.Step3.Init();
        $(".btnNext").off('click').on('click', function () {
            $('#smartwizard').smartWizard('next');
        });
        $(".btnPrev").off('click').on('click', function () {
            $('#smartwizard').smartWizard('prev');
        });
    },
    Step1: {
        Init: function () {
            $("#pnlUploadPreview").hide();
            $('input[type=radio][name=previewFilter]').change(function () {
                Table.Preview.LoadData();
            });
            $("#selectFileButton").on('click', function () {
                $("#UploadSONumberFile").trigger('click');
            });
            $("#UploadSONumberFile").on("change", function () {

                if (this.files && this.files.length > 0) {
                    const fileName = this.files[0].name;
                    $("#rfileName").val(fileName);
                } else {
                    $("#rfileName").val('No file selected');
                }
            });
            $("#btnUpload").off("click").on("click", async function () {
                const isValid = $("#UploadSONumberFile").valid();
                if (isValid) await Control.UploadSONumber();

            });
            $("#btnReset").off("click").on("click", function () {
                $("#pnlUploadPreview").hide();
                AllPreviewList = [];
                ValidPreviewList = [];
                InvalidPreviewList = [];
                AllPreviewCount = 0;
                InvalidCount = 0;
                ValidCount = 0;
                $(window).trigger('resize');
            });
            $("#btnNext2").off('click').on('click', function () {
                RequestData.SONumberList = ValidPreviewList.map(item => ({
                    SONumber: item.SONumber,
                    DismantleDate: item.DismantleDate,
                    Remarks: item.Remarks,
                }));
                if (InvalidCount > 0) {
                    Common.Alert.Warning("There is still invalid data in uploaded file");
                    return;
                }
                else if (InvalidCount == 0 && ValidPreviewList.length == 0) {
                    Common.Alert.Warning("No record found where Dismantle Date is null and SONumber is not in the SONumb Exception list.");
                    return;
                }
                else {
                    $('#smartwizard').smartWizard('next');
                }
            });
            $("#btnCancel").off("click").on("click", function () {
                window.location.href = "/Accounting/RAS/SONumbException/Index";
            });
            $("#btnDownloadTemplate").off("click").on("click", function () {
                window.open(`/Accounting/RAS/SONumbException/DownloadTemplate`, '_blank');
            })
        },
        ValidationMessage: function () {
            $("#tblUploadPreview tbody").on("click", ".linkRemark", function (e) {
                var message = $(this).attr('rmrk');
                $("#rmrk").text(message);
                $("#mdlRemarkMessage").modal('show');
            });
            $("#tblUploadPreview tbody").on("click", ".linkWarning", function (e) {
                var message = $(this).attr('rmrk');
                $("#rmrk").text(message);
                $("#mdlRemarkMessage").modal('show');
            });
        },
    },
    Step2: {
        Init: function () {
            $("#selectAttachment").on('click', function () {
                $("#Attachment").trigger('click');
            });
            $("#Attachment").on("change", function () {
                let file = $('#Attachment')[0].files[0];
                if (file && file.size > 2 * 1024 * 1024) {
                    Common.Alert.Warning("Attachment must not be larger than 2 MB.");
                    return;
                }

                if (this.files && this.files.length > 0) {
                    const fileName = this.files[0].name;
                    $("#rAttachment").val(fileName);
                    RequestData.AttachmentName = fileName;
                } else {
                    $("#rAttachment").val('No file selected');
                }
            });
            $("#btnNext3").off("click").on("click", function () {
                if ($("#Attachment").val() == null || $("#Attachment").val() == "") {
                    Common.Alert.Warning("Attachment must be uploaded.");
                } else {
                    RequestData.Attachment = $('#Attachment')[0].files[0];
                    RequestData.Remarks = $("#Remarks").val();
                    SmartWizard.Step3.LoadSummary();
                    $('#smartwizard').smartWizard('next');
                }

            });
        }
    },
    Step3: {
        Init: function () {
            $("#btnSubmit").off("click").on("click", function () {
                var s = Spinner.Create(this);
                s.start();
                RequestData.Action = "submit";

                Api.SubmitRequest(RequestData).then(ResponseApi => {
                    let message = ResponseApi.message;
                    Common.Alert.Success(`${message}`, function () {
                        window.location.href = `/Accounting/RAS/SONumbException/index`;
                    });
                }).catch(error => {
                    Common.Alert.Error(error.message);
                }).finally(() => {
                    s.stop();
                });
            });
            $(".btnSaveDraft").off("click").on("click", function () {
                var s = Spinner.Create(this);
                s.start();
                RequestData.Action = "draft";
                if (!RequestData.CriteriaList) RequestData.CriteriaList = CriteriaList;

                Api.SubmitRequest(RequestData).then(ResponseApi => {
                    let message = ResponseApi.message;
                    Common.Alert.Success(`${message}`, function () {
                        window.location.href = `/Accounting/RAS/SONumbException/index`;
                    });
                }).catch(error => {
                    Common.Alert.Error(error);
                }).finally(() => {
                    s.stop();
                });
            });
        },
        LoadSummary: async function () {
            $("#txtTotalSONumb").text(UploadInformation.TotalValid);
            $("#txtAttachment").text(RequestData.AttachmentName);
            $("#txtRemarks").text(RequestData.Remarks);
        }
    }
}

var Table = {
    Init: function () {
        $("#tblUploadPreview").DataTable({
            "destroy": true,
            "filter": true,
            "order": false,
            "data": []
        });
    },
    Preview: {
        LoadData: function () {

            var previewFilter = $('input[name="previewFilter"]:checked').val();
            switch (previewFilter) {
                case "All":
                    this.LoadTable(ValidPreviewList.concat(InvalidPreviewList));
                    break;
                case "Valid":
                    this.LoadTable(ValidPreviewList);
                    break;
                case "Invalid":
                    this.LoadTable(InvalidPreviewList);
                    break;
                default:
                    alert("Preview Type not valid.");
                    break;
            }
        },
        LoadTable: function (dataToLoad) {
            var tblUploadPreview = $("#tblUploadPreview").DataTable({
                "orderCellsTop": true,
                "deferRender": true,
                "processing": true,
                "serverSide": false,
                "paging": true,
                "filter": true,
                "lengthMenu": [[10, 50, 100], ['10', '50', '100']],
                "destroy": true,
                "data": dataToLoad,
                "lengthMenu": [[5, 10, 25, 50], ['5', '10', '25', '50']],
                "buttons": [
                    {
                        text: '<i class="bx bx-file"></i> Excel',
                        titleAttr: 'Export to Excel',
                        className: 'btn btn-outline-primary',
                        action: function (e, dt, node, config) {
                        }
                    },
                    {
                        extend: 'colvis',
                        className: 'btn btn-outline-secondary',
                        text: '<i class="bx bx-columns"></i> Column',
                        titleAttr: 'Show / Hide Columns'
                    }
                ],
                "dom": "<'row'<'col-md-6 col-sm-12'l><'col-md-6 col-sm-12 text-end'<'d-flex flex-column align-items-end'<'dt-buttons-wrap mb-2'B><f>>>>" +
                    "r<'table-scrollable't>" +
                    "<'row'<'col-md-5 col-sm-12'i><'col-md-7 col-sm-12 text-end'p>>",
                "columns": [
                    {
                        "data": null,
                        "render": function (data, type, row, meta) {
                            return meta.row + 1;
                        }
                    },
                    {
                        data: null, render: function (val, type, full) {
                            if (full.ErrorMessage != null && full.ErrorMessage != "" && full.ErrorMessage != undefined) {
                                return Helper.RenderLink(val, full, 'remark');
                            } else if (full.WarningMessage != null && full.WarningMessage != "" && full.WarningMessage != undefined) {
                                return Helper.RenderLink(val, full, 'warning');
                            } else {
                                return `<span style="color: #4CAF50;"><i class="bx bxs-check-circle"></i> Success</span>`;
                            }
                        }
                    },
                    { data: "SONumber" },
                    {
                        data: "DismantleDate",
                        render: function (data) {
                            if (!data) return "";

                            const date = new Date(data);
                            const day = String(date.getDate()).padStart(2, '0');
                            const month = date.toLocaleString('en-US', { month: 'short' });
                            const year = date.getFullYear();

                            return `${day}-${month}-${year}`;
                        }
                    },
                    { data: "Remarks" }
                ],
                "columnDefs": [
                    { "targets": [0, 1, 2, 3, 4], "orderable": false, "className": "dt-center" },
                ],
                "createdRow": function (row, data, dataIndex) {
                    if (data.ErrorMessage != "" && data.ErrorMessage != null) {
                        $(row).addClass("highlight-error");
                    }
                    if (data.WarningMessage != "" && data.WarningMessage != null) {
                        $(row).addClass("highlight-warning");
                    }
                }
            });
        }
    }
}

var Api = {
    ValidateSONumber: async function (formData) {
        try {
            const response = await apiCall("RAS", `/StopAccrue/ValidateAmount/ValidateSONumb`, "POST", formData);
            return response;
        } catch (error) {
            throw error;
        }
    },
    SubmitRequest: async function (data) {
        try {
            const formdata = Helper.JSONToFormData(data);
            const response = await apiCall("RAS", "/SONumbException/Request/SubmitRequest", "POST", formdata);
            return response;
        } catch (error) {
            throw error;
        }
    }
}

var Helper = {
    RenderLink: function (val, full, type) {

        var link;
        if (type == 'remark') {
            link = `<a class='linkRemark' style="color: red; cursor: pointer;" rmrk='${full.ErrorMessage}' title='Click for detail validation'><i class="bx bxs-error-circle" style="color: red;"></i> Failed</a>`;
        } else if (type == 'warning') {
            link = `<a class='linkWarning' style="color: #DAA520; cursor: pointer;" rmrk='${full.WarningMessage}' title='Click for detail validation'><i class='bx bxs-error' style="color: #DAA520;"></i>  Warning</a>`;
        }
        else if (type == 'detail') {
            link = "<a class='editRow' >" + full.SONumber + "</a>";
        }
        return link;
    },
    JSONToFormData: function (data) {
        let formData = new FormData();
        formData.append('Remarks', data.Remarks);
        formData.append('Action', data.Action);
        formData.append('Attachment', data.Attachment);

        if (Array.isArray(data.SONumberList)) {
            data.SONumberList.forEach((so, i) => {
                formData.append(`UploadedSONumber[${i}][SONumber]`, so.SONumber);
                formData.append(`UploadedSONumber[${i}][DismantleDate]`, so.DismantleDate);
                formData.append(`UploadedSONumber[${i}][Remarks]`, so.Remarks);
            });
        }

        return formData;
    }
}