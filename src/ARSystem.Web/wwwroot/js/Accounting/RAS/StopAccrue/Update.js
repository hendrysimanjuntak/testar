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
var tblHistoryActivity;
let AllCategoryCase = [];
let userDirectorate = $("#hUserDir").val()?.toLowerCase();
let maxSize = $("#hMaxSize").val();
let fileExt = $("#hFileExt").val();

$(function () {
    $("#formUpdate").validate();
    DatePicker.Init();
    DatePicker.AdjustEffectiveDate();
    DatePicker.EffectiveDate();
    Control.Init();
});

var Control = {
    Init: function () {
        Select2.Init();
        Binding.SubmissionType();
        Binding.CategoryCase();
        Binding.TenantTypeCategory();
        Binding.DetailCase();
        Binding.History();
        SmartWizard.Init();
        Table.Init();
        this.InitData();
    },
    UploadSONumber: async function () {
        var fileInput = document.getElementById("UploadSONumberFile");
        var formData = new FormData();
        formData.append('File', fileInput.files[0]);
        formData.append('SubmissionTypeID', RequestData.SubmissionTypeID);
        formData.append('TenantTypeCategory', RequestData.TenantTypeCategory);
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
                    TrxStopAccrueID: item.trxStopAccrueID,
                    SONumber: item.soNumber,
                    RevenueAmount: item.revenueAmount,
                    CapexAmount: item.capexAmount,
                    AdjustmentRevenue: item.adjustmentRevenue,
                    CompensationAmount: item.compensationAmount,
                    DismantleDate: item.dismantleDate,
                    ErrorMessage: item.errorMessage,
                    WarningMessage: item.warningMessage,
                };
                if (item.errorMessage.trim() == "") {
                    ValidPreviewList.push(_DataPreview);
                } else {
                    InvalidPreviewList.push(_DataPreview);
                }
            });
            Table.Preview.LoadData();
            SmartWizard.Step2.ValidationMessage();
            UploadInformation.TotalValid = ValidPreviewList.length;
            UploadInformation.TotalInvalid = InvalidPreviewList.length;
        }).catch(message => {
            Common.Alert.Error(message);
        }).finally(() => {
            s.stop();
            $("#pnlUploadPreview").fadeIn();
            $(window).trigger('resize');
        });

    },
    InitData: async function () {
        Api.GetUpdateData().then(ResponseApi => {
            let dataResponse = ResponseApi.data;
            const requestItem = dataResponse[0];

            const groupedCriteria = {};

            dataResponse.forEach(item => {
                if (item.categoryCaseID == null || item.detailCaseID == null) {
                    return;
                }
                const criteriaKey = `${item.trxStopAccrueCriteriaID}`;
                if (!groupedCriteria[criteriaKey]) {
                    groupedCriteria[criteriaKey] = {
                        TrxStopAccrueCriteriaID: item.trxStopAccrueCriteriaID,
                        MstStopAccrueCategoryCaseID: item.categoryCaseID,
                        CategoryCase: item.categoryCase,
                        MstStopAccrueDetailCaseID: item.detailCaseID,
                        DetailCase: item.detailCase,
                        EffectiveDate: item.sacEffectiveDate,
                        HACStartEffectiveDate: item.hacStartEffectiveDate,
                        HACEndEffectiveDate: item.hacEndEffectiveDate,
                        ADJStartEffectiveDate: item.adjStartEffectiveDate,
                        ADJEndEffectiveDate: item.adjEndEffectiveDate,
                        Remarks: item.criteriaRemarks,
                        PIC: item.picDivision,
                        DismantleDate: item.dismantleDate,
                        Attachment: item.attachment,
                        SONumberList: [],
                        IsChange: item.isChange
                    };
                }
                if (item.submissionTypeID == 4) {
                    groupedCriteria[criteriaKey].SONumberList.push({
                        SONumber: item.soNumber,
                        RevenueAmount: item.revenueAmount,
                        AdjustmentRevenue: item.adjustmentRevenue,
                        CompensationAmount: item.compensationAmount,
                        CapexAmount: item.capexAmount,
                        DismantleDate: item.dismantleDate,
                        StartEffectiveDate: item.adjStartEffectiveDate,
                        EndEffectiveDate: item.adjEndEffectiveDate
                    });
                }
                else {
                    groupedCriteria[criteriaKey].SONumberList.push({
                        SONumber: item.soNumber,
                        RevenueAmount: item.revenueAmount,
                        AdjustmentRevenue: item.adjustmentRevenue,
                        CompensationAmount: item.compensationAmount,
                        CapexAmount: item.capexAmount,
                        DismantleDate: item.dismantleDate,
                        EffectiveDate: item.sacEffectiveDate
                    });
                }
            });

            const submissionTypeID = requestItem.submissionTypeID;
            initializeMappedSONumberTable(submissionTypeID);

            RequestData = {
                ID: requestItem.trxStopAccrueID,
                RequestNumber: requestItem.requestNumber,
                StatusID: requestItem.statusID,
                SubmissionTypeID: requestItem.submissionTypeID,
                SubmissionType: requestItem.submissionType,
                TenantTypeCategory: requestItem.tenantTypeCategory,
                EffectiveDate: requestItem.effectiveDate,
                HACStartEffectiveDate: requestItem.hacStartEffectiveDate,
                HACEndEffectiveDate: requestItem.hacEndEffectiveDate,
                ADJStartEffectiveDate: requestItem.adjStartEffectiveDate,
                ADJEndEffectiveDate: requestItem.adjEndEffectiveDate,
                RequestRemarks: requestItem.requestRemarks,
                CriteriaList: Object.values(groupedCriteria)
            };

            RequestData.CriteriaList.forEach(item => {
                TempMappingValidData.push(...item.SONumberList);
            });
            $("#SubmissionTypeID").val(RequestData.SubmissionTypeID).trigger("change");
            $("#TenantTypeCategory").val(RequestData.TenantTypeCategory).trigger("change");
            if (RequestData.SubmissionTypeID === 1) {
                $("#EffectiveDate").datepicker('update', Helper.FormatDatePicker(RequestData.EffectiveDate));
            }
            else if (RequestData.SubmissionTypeID == 2) {
                $("#StartEffectiveDate").datepicker('update', Helper.FormatDatePicker(RequestData.HACStartEffectiveDate));
                $("#EndEffectiveDate").datepicker('update', Helper.FormatDatePicker(RequestData.HACEndEffectiveDate));
            }
            $("#RequestRemarks").val(RequestData.RequestRemarks);

            CriteriaList = RequestData.CriteriaList;
            TableMappedCategory.Load();

        }).catch(error => {
            Common.Alert.Error(error);
        }).finally(() => {
        });

        Api.GetUploadedSONumber().then(ResponseApi => {
            $.each(ResponseApi.data, function (i, item) {
                AllPreviewCount++;
                ValidCount++;

                var _DataPreview = {
                    ID: item.id,
                    TrxStopAccrueID: item.trxStopAccrueID,
                    SONumber: item.soNumber,
                    RevenueAmount: item.revenueAmount,
                    CapexAmount: item.capexAmount,
                    AdjustmentRevenue: item.adjustmentRevenue,
                    CompensationAmount: item.compensationAmount,
                    DismantleDate: item.dismantleDate,
                    WarningMessage: item.warningMessage
                };
                ValidPreviewList.push(_DataPreview);
            });
            Table.Preview.LoadData();
            SmartWizard.Step2.ValidationMessage();
            UploadInformation.TotalValid = ValidPreviewList.length;
            UploadInformation.TotalInvalid = InvalidPreviewList.length;
        }).catch(error => {
            Common.Alert.Error(error);
        }).finally(() => {
        });
    }
}
var Binding = {
    SubmissionType: function () {
        Api.GetSubmissionTypeList().then(ResponseAPI => {
            $("#SubmissionTypeID").append("<option></option>");
            ResponseAPI.data.forEach(({ id, submissionType }) => {
                $("#SubmissionTypeID").append(`<option value="${id}">${submissionType}</option>`);
            });
        }).catch(error => {
            Common.Alert.Error(error);
        }).finally(() => {
        });
    },
    History: async function () {
        try {
            const trxStopAccrueID = $("#trxStopAccrueID").val();
            const response = await apiCall("RAS", `/StopAccrue/GridActivity/${trxStopAccrueID}`);
            tblHistoryActivity.clear().rows.add(response.data).draw();
        } catch (error) {
            Common.Alert.Error(error?.cause?.errors[0] || error);
        }
    },
    TenantTypeCategory: async function () {
        try {
            const response = await apiCall("TBIGSYSDB01_TBGARSystem", "/mstSOWTenant");

            $("#TenantTypeCategory").empty().append("<option></option>");

            const distinctCategories = [...new Set(response.data.map(x => x.tenantTypeCategory))];

            distinctCategories.forEach(category => {
                $("#TenantTypeCategory").append(`<option value="${category}">${category}</option>`);
            });

            $("#TenantTypeCategory").select2({ placeholder: "Select Tenant Type Category", width: "80%" });
            $("#TenantTypeCategory").val(null).trigger("change");

        } catch (error) {
            alert(error?.cause?.errors?.[0] || "Failed To Load Tenant Type Category");
        }
    },
    CategoryCase: function () {
        Api.GetCategoryCase().then(ResponseAPI => {
            $("#CategoryCase").empty().append("<option></option>");
            ResponseAPI.data.forEach(({ id, category }) => {
                $("#CategoryCase").append(`<option value="${id}">${category}</option>`);
            });
            $("#CategoryCase").select2({ placeholder: "Select Category Case" });

            $("#CategoryCase").on("change", function () {
                const selectedCategoryID = $(this).val();
                if (!selectedCategoryID) {
                    ResetDetailCase();
                    return;
                }

                let filterCategory = AllDetailCaseList.filter(item => item.mstStopAccrueCategoryCaseID == selectedCategoryID);
                if ($('#cMove').is(':checked')) {
                    DetailCaseList = filterCategory.filter(d =>
                        !d.directorateCode?.toLowerCase().includes(userDirectorate) ||
                        !d.directorateCode
                    );
                } else {
                    DetailCaseList = filterCategory.filter(d =>
                        d.directorateCode?.toLowerCase().includes(userDirectorate) ||
                        !d.directorateCode
                    );
                }

                $("#DetailCase").empty().append("<option></option>");
                DetailCaseList.forEach(({ id, detailName }) => {
                    $("#DetailCase").append(`<option value="${id}">${detailName}</option>`);
                });
            });
        }).catch(message => {
            Common.Alert.Error(message)
        }).finally(() => {
        });
    },
    DetailCase: function () {
        Api.GetDetailCase().then(ResponseAPI => {
            AllDetailCaseList = ResponseAPI.data;
            $("#DetailCase").on("change", function () {
                const selectedDetailCaseID = $(this).val();
                let pic;
                pic = selectedDetailCaseID ? AllDetailCaseList.find(x => x.id == selectedDetailCaseID)?.pic : "";
                $("#PICInfo").val(pic);
            });
        }).catch(error => {
            Common.Alert.Error(error);
        }).finally(() => {
        });
    }
}

var SmartWizard = {
    Init: function () {
        $('#smartwizard').smartWizard({
            selected: 0,
            theme: 'dots',
            justified: true,
            autoAdjustHeight: false,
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
            const currentStep = '#step-' + (stepIndex + 1);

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
        this.Step4.Init();
        $(".btnNext").off('click').on('click', function () {
            $('#smartwizard').smartWizard('next');
        });
        $(".btnPrev").off('click').on('click', function () {
            $('#smartwizard').smartWizard('prev');
        });
    },
    Step1: {
        Init: function () {
            Helper.ToggleEffectiveDate();
            $("#btnNext1").off('click').on('click', function () {
                const isValid = $("#step-1 :input").valid();
                if (!isValid) return;
                RequestData.SubmissionTypeID = $("#SubmissionTypeID").val();
                RequestData.TenantTypeCategory = $("#TenantTypeCategory").val();
                RequestData.SubmissionType = $('#SubmissionTypeID').find('option:selected').text();
                RequestData.StartEffectiveDate = Helper.parseDateOrNull($("#StartEffectiveDate").val());
                RequestData.EndEffectiveDate = Helper.parseDateOrNull($("#EndEffectiveDate").val());
                RequestData.RequestRemarks = $("#RequestRemarks").val();
                $('#smartwizard').smartWizard('next');
            });
            $("#btnCancel").off("click").on("click", function () {
                window.location.href = "/Accounting/RAS/StopAccrue/Index";
            });

            $("#SubmissionTypeID").on("change", Helper.ToggleEffectiveDate)

        }
    },
    Step2: {
        Init: function () {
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
                let isValid = $("#UploadSONumberFile").valid();
                if (!isValid) {
                    e.preventDefault();
                    $(window).trigger('resize');
                    return false;
                }
                await Control.UploadSONumber();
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

                RequestData.UploadedSONumber = ValidPreviewList.map(item => ({
                    SONumber: item.SONumber,
                    RevenueAmount: item.RevenueAmount,
                    AdjustmentRevenue: item.AdjustmentRevenue,
                    CapexAmount: item.CapexAmount,
                    CompensationAmount: item.CompensationAmount,
                    DismantleDate: item.DismantleDate
                }));
                Helper.ToggleAdjustDate();
                if (InvalidCount > 0) {
                    Common.Alert.Confirm("There is still invalid data in uploaded file", "Would you like to proceed to the next step ?", function (isConfirmed) {
                        if (isConfirmed) {
                            SmartWizard.Step3.UpdateInformation();
                            $('#smartwizard').smartWizard('next');
                        }
                    });
                } else {
                    SmartWizard.Step3.UpdateInformation();
                    $('#smartwizard').smartWizard('next');
                }
            });
            $("#btnDownloadTemplate").off("click").on("click", function () {
                const submissionType = RequestData.SubmissionType;
                const params = new URLSearchParams();
                if (submissionType) {
                    params.append("SubmissionType", btoa(submissionType));
                }
                const queryString = params.toString();
                window.open(`/Accounting/RAS/StopAccrue/DownloadTemplate?${queryString}`, '_blank');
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
    Step3: {
        Init: function () {
            $("#pnlAddCategory").hide();
            $("#selectAttachment").on('click', function () {
                $("#Attachment").trigger('click');
            });
            $("#Attachment").on("change", function () {
                if (!this.files || this.files.length === 0) {
                    $("#rAttachCategory").val('No file selected');
                    return;
                }

                const file = this.files[0];
                const fileName = file.name;
                const fileSizeMB = file.size / (1024 * 1000);

                if (fileSizeMB > maxSize) {
                    Common.Alert.Warning(
                        "Attachment must not be larger than " + maxSize + " MB."
                    );
                    this.value = "";
                    $("#rAttachCategory").val('');
                    return;
                }

                const ext = fileName.split('.').pop().toLowerCase();

                if (!fileExt || !fileExt.length || !fileExt.includes(ext)) {
                    Common.Alert.Warning(
                        "Invalid file type. Allowed file types: " + fileExt
                    );
                    this.value = "";
                    $("#rAttachCategory").val('');
                    return;
                }

                $("#rAttachCategory").val(fileName);
            });
            $("#btnAddCategory").off("click").on("click", function () {
                let availableSONumber = ValidPreviewList.filter(item =>
                    !TempMappingValidData.some(mapped => mapped.SONumber === item.SONumber)
                );
                if (availableSONumber.length === 0) {
                    Common.Alert.Warning("No SO number is available, all SO Numbers have already been mapped.");
                    return false;
                }
                $("#cMove").on("change", function () {
                    $("#CategoryCase").val('').trigger("change");
                    $("#DetailCase").val('').trigger("change");
                });
                SmartWizard.Step3.ResetCategory();
                $("#divInformation").hide();
                $("#divTblMappedSONumber").hide();
                $("#pnlAddCategory").fadeIn();
                $(window).trigger('resize');
            });
            $("#btnCancelCategory").off("click").on("click", function () {
                $("#pnlAddCategory").hide();
                $("#divInformation").fadeIn();
                $("#divTblMappedSONumber").fadeIn();
                $(window).trigger('resize');
            });
            $("#btnSaveCategory").off("click").on("click", function () {
                $("#pnlAddCategory").hide();
                $("#pnlRequestSONumb").fadeIn();
                $(window).trigger('resize');
            });
            $("#btnAddSONumber").off("click").on("click", function (e) {
                Helper.ResetCheckBoxParent();
                SelectedSONumb = [];
                let isValid = $("#pnlAddCategory :input").valid();
                if (!isValid) {
                    e.preventDefault();
                    $(window).trigger('resize');
                    return false;
                }
                let availableSONumber = ValidPreviewList.filter(item =>
                    !TempMappingValidData.some(mapped => mapped.SONumber === item.SONumber)
                );

                if (availableSONumber.length === 0) {
                    Common.Alert.Warning("No SO number is available, all SO Numbers have already been mapped.");
                    return false;
                }
                TableValidSONumber.Load(availableSONumber);
                if (!$('#mdlValidSONumber').hasClass('show')) {
                    $('#mdlValidSONumber').modal('show');
                }
            });
            $("#btnCancelMapping").off("click").on("click", function () {
                $("#mdlValidSONumber").modal("hide");
            });
            $("#btnNext3").off("click").on("click", function () {
                if (CriteriaList.length == 0) {
                    Common.Alert.Warning("Please Add Category");
                } else {
                    RequestData.CriteriaList = CriteriaList;
                    SmartWizard.Step4.LoadSummary();
                    $('#smartwizard').smartWizard('next');
                }
            });
            $("#btnMappingSONumb").off("click").on("click", function () {
                if (SelectedSONumb.length == 0) {
                    Common.Alert.Warning("Please Select SONumber");
                    return false;
                }
                var MappingSONumb = ValidPreviewList.filter(item => SelectedSONumb.includes(item.SONumber));
                SmartWizard.Step3.MappingCriteriaSONumber(MappingSONumb);
                SmartWizard.Step3.UpdateAvailableSONumber(MappingSONumb);
                SmartWizard.Step3.UpdateInformation();
                TableMappedCategory.Load();
                $("#mdlValidSONumber").modal('hide');
                $("#pnlAddCategory").hide();
                $("#divTblMappedSONumber").fadeIn();
                $("#divInformation").fadeIn();
                $(window).trigger('resize');
            });

            $('#tblValidSONumber').on('change', 'tbody tr .checkboxes', function () {

                var id = $(this).attr("data-id");
                if (this.checked) {

                    $(this).parents('tr').addClass("active");
                    $(".Row" + id).addClass("active");
                    SelectedSONumb.push(id);
                } else {
                    $(this).parents('tr').removeClass("active");
                    $(".Row" + id).removeClass("active");
                    Helper.RemoveElementFromArray(SelectedSONumb, id);
                    Helper.ResetCheckBoxParent();
                }
            });
            $(document).on('change', '#checkParent', function () {

                var set = jQuery(this).attr("data-set");
                var checked = jQuery(this).is(":checked");
                jQuery(set).each(function () {
                    if (checked) {
                        $(this).prop("checked", true);
                        $(this).parents('tr').addClass('active');
                        $(this).trigger("change");
                    } else {
                        $(this).prop("checked", false);
                        $(this).parents('tr').removeClass("active");
                        $(this).trigger("change");
                    }
                });

                var listChecked = [];
                $('#tblValidSONumber .checkboxes:checked').each(function () {
                    var dataID = $(this).attr("data-id");
                    listChecked.push(dataID);
                });
                SelectedSONumb = listChecked;
            });
        },
        UpdateInformation: function () {

            let totalValid = UploadInformation.TotalValid;
            let totalInvalid = UploadInformation.TotalInvalid;
            let totalUploaded = totalValid + totalInvalid;
            let SONumbMapped = CriteriaList.reduce((total, item) => {
                return total + (item.SONumberList ? item.SONumberList.length : 0)
            }, 0);

            $("#uploadCount").text(totalUploaded);
            $("#mappingCount").text(SONumbMapped);
            $("#unmappingCount").text(totalValid - SONumbMapped);
        },
        MappingCriteriaSONumber: function (MappingSONumb) {
            SONumbList = [];
            SONumbList = MappingSONumb.map(item => ({
                SONumber: item.SONumber,
                RevenueAmount: item.RevenueAmount,
                AdjustmentRevenue: item.AdjustmentRevenue,
                CapexAmount: item.CapexAmount,
                CompensationAmount: item.CompensationAmount,
                DismantleDate: item.DismantleDate
            }));
            let CriteriaObj = {};
            CriteriaObj.MstStopAccrueCategoryCaseID = $('#CategoryCase').val();
            CriteriaObj.CategoryCase = $('#CategoryCase').find('option:selected').text();
            CriteriaObj.MstStopAccrueDetailCaseID = $('#DetailCase').val();
            CriteriaObj.DetailCase = $('#DetailCase').find('option:selected').text();
            CriteriaObj.EffectiveDate = Helper.parseDateOrNull($("#EffectiveDate").val());
            CriteriaObj.StartEffectiveDate = Helper.parseDateOrNull($("#AdjustStartDate").val());
            CriteriaObj.EndEffectiveDate = Helper.parseDateOrNull($("#AdjustEndDate").val());
            CriteriaObj.Attachment = $('#Attachment')[0].files[0] || null;
            CriteriaObj.PIC = $("#PICInfo").val();
            CriteriaObj.Remarks = $("#CriteriaRemarks").val();
            CriteriaObj.RiskMitigation = $("#RiskMitigation").val();
            CriteriaObj.ActivityPlan = $("#ActivityPlan").val();
            CriteriaObj.IsChange = $('#cMove').is(':checked');
            CriteriaObj.SONumberList = SONumbList;
            CriteriaList.push(CriteriaObj);
        },
        UpdateAvailableSONumber: function (MappingSONumb) {
            const itemsToMove = [];
            for (let i = 0; i < ValidPreviewList.length; i++) {
                if (MappingSONumb.some(b => b.SONumber === ValidPreviewList[i].SONumber)) {
                    itemsToMove.push(ValidPreviewList[i]);
                }
            }
            TempMappingValidData.push(...itemsToMove);

            ValidPreviewList = ValidPreviewList.filter(v =>
                !itemsToMove.includes(v)
            );
        },
        ResetCategory: function () {
            $('#EffectiveDate').val('');
            $('#AdjustStartDate').val('');
            $('#AdjustEndDate').val('');
            $('#CategoryCase').val('').trigger('change');
            $('#DetailCase').val('').trigger('change');
            $('#cMove').prop('checked', false);
            $('#PICInfo').val('');
            $('#rAttachCategory').val('');
            $('#CriteriaRemarks').val('');
            $('#RiskMitigation').val('');
            $('#ActivityPlan').val('');
            Helper.ResetFileInput('#Attachment', '#rAttachCategory');
            $('.text-danger').text('');
        }
    },
    Step4: {
        Init: function () {
            $("#btnSubmit").off("click").on("click", function () {
                var s = Spinner.Create(this);
                s.start();
                RequestData.Action = "submit";
                Api.SubmitRequest(RequestData).then(ResponseApi => {
                    Common.Alert.Success(`${ResponseApi.message}`, function () {
                        window.location.href = `/Accounting/RAS/StopAccrue`;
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
                        window.location.href = `/Accounting/RAS/StopAccrue/index`;
                    });
                }).catch(error => {
                    Common.Alert.Error(error.message);
                }).finally(() => {
                    s.stop();
                });
            });
        },
        LoadSummary: function () {
            let summary = this.GenerateSummary();
            $("#sumSubmissionType").text(RequestData.SubmissionType);
            $("#sumSONumber").text(summary.SONumbCount);
            $("#sumRevenueAmount").attr("data-value", summary.sumRevenueAmount).text(Common.Format.FormatCurrency(summary.sumRevenueAmount));
            $("#sumAdjustmentRevenue").text(Common.Format.FormatCurrency(summary.sumAdjustmentRevenue));
            $("#sumCapexAmount").text(Common.Format.FormatCurrency(summary.sumCapexAmount));
            $("#sumCompensationAmount").text(Common.Format.FormatCurrency(summary.sumCompensationAmount));
        },
        GenerateSummary: function () {
            Api.GetThresholdByUserDirectorate().then(ResponseApi => {
                let FPFinished = $("#FPFinishedAmount").val();
                let totalRevenueAmount = $("#sumRevenueAmount").attr("data-value");
                FPFinished = FPFinished ? FPFinished : 0;
                let remainingThreshold = ResponseApi.data.amount - (FPFinished + totalRevenueAmount);
                $("#sumThreshold").text(Common.Format.FormatCurrency(ResponseApi.data.amount));
                $("#sumRemainingThreshold").text(Common.Format.FormatCurrency(remainingThreshold));
            }).catch(message => {
                Common.Alert.Error(message);
                $("#sumThreshold").text("Not Found");
                $("#sumRemainingThreshold").text("Not Found");
            }).finally(() => {
            });

            return CriteriaList.reduce((total, criteria) => {
                const { sumRevenueAmount, sumAdjustmentRevenue, sumCapexAmount, sumCompensationAmount } = criteria.SONumberList.reduce(
                    (subTotal, so) => {
                        subTotal.sumRevenueAmount += Number(so.RevenueAmount) || 0;
                        subTotal.sumAdjustmentRevenue += Number(so.AdjustmentRevenue) || 0;
                        subTotal.sumCapexAmount += Number(so.CapexAmount) || 0;
                        subTotal.sumCompensationAmount += Number(so.CompensationAmount) || 0;
                        return subTotal;
                    },
                    { sumRevenueAmount: 0, sumAdjustmentRevenue: 0, sumCapexAmount: 0, sumCompensationAmount: 0 }
                );

                total.SONumbCount += criteria.SONumberList.length;
                total.sumRevenueAmount += sumRevenueAmount;
                total.sumAdjustmentRevenue += sumAdjustmentRevenue;
                total.sumCapexAmount += sumCapexAmount;
                total.sumCompensationAmount += sumCompensationAmount;

                return total;
            }, { SONumbCount: 0, sumRevenueAmount: 0, sumAdjustmentRevenue: 0, sumCapexAmount: 0, sumCompensationAmount: 0 });
        }
    }
}

var Table = {
    Init: function () {
        var tblUploadPreview = $("#tblUploadPreview").DataTable({
            "destroy": true,
            "filter": true,
            "order": false,
            "data": []
        });

        var tblSonumbList = $("#tblSonumbList").DataTable({
            "destroy": true,
            "filter": true,
            "order": false,
            "data": []
        });

        var tblRequestSONumb = $("#tblRequestSONumb").DataTable({
            "destroy": true,
            "filter": true,
            "order": false,
            "data": []
        });

        var tblMappedCategory = $("#tblMappedCategory").DataTable({
            "destroy": true,
            "filter": true,
            "order": false,
            "data": []
        });

        var tblValidSONumber = $("#tblValidSONumber").DataTable({
            "destroy": true,
            "filter": true,
            "order": false,
            "data": []
        });

        tblHistoryActivity = $("#tblHistoryActivity").DataTable({
            "serverSide": false,
            "filter": true,
            "destroy": true,
            "async": false,
            "paging": true,
            "order": [[4, "desc"]],
            "ordering": false,
            "lengthMenu": [[5, 10, 25, 50], ['5', '10', '25', '50']],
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
                    }
                },
                {
                    extend: 'colvis',
                    className: 'ar-dt-button-columns',
                    text: '<i class="fa fa-columns"></i> Column',
                    titleAttr: 'Show / Hide Columns'
                }
            ],
            "dom": "<'row'<'col-md-6 col-sm-12'l><'col-md-6 col-sm-12 text-end'<'d-flex flex-column align-items-end'<'dt-buttons-wrap mb-2'B><f>>>>" +
                "r<'table-scrollable't>" +
                "<'row'<'col-md-5 col-sm-12'i><'col-md-7 col-sm-12 text-end'p>>",
            "columns": [
                { data: "activity" },
                { data: "status" },
                { data: "approvalRemarks" },
                {
                    data: null,
                    render: function (data, type, row) {
                        return `${row.createdName} (${row.createdBy})`;
                    }
                },
                {
                    data: "createdDate", render: function (data) {
                        return Common.Format.ConvertJSONDateTime(data);
                    }
                }
            ],
            "columnDefs": [
                { "targets": [0, 1, 3, 4], "className": "text-center" },
                { "targets": [2], "className": "text-start" }
            ]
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
                        text: '<i class="fa-regular fa-file-excel"></i> Excel',
                        titleAttr: 'Export to Excel',
                        className: 'ar-dt-button-excel',
                        action: function (e, dt, node, config) {
                        }
                    },
                    {
                        extend: 'colvis',
                        className: 'ar-dt-button-columns',
                        text: '<i class="fa fa-columns"></i> Column',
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
                                return `<span style="color: #4CAF50;"><i class="fa-solid fa-circle-check"></i> Success</span>`;
                            }
                        }
                    },
                    {
                        data: "SONumber"
                    },
                    {
                        data: "DismantleDate", render: function (data) {
                            return Common.Format.ConvertJSONDate(data);
                        }
                    },
                    {
                        data: "RevenueAmount", render: function (data) {
                            return Common.Format.FormatCurrency(data);
                        }
                    },
                    {
                        data: "CapexAmount", render: function (data) {
                            return Common.Format.FormatCurrency(data);
                        }
                    },
                    {
                        data: "AdjustmentRevenue", render: function (data) {
                            return Common.Format.FormatCurrency(data);
                        }
                    },
                    {
                        data: "CompensationAmount", render: function (data) {
                            return Common.Format.FormatCurrency(data);
                        }
                    }
                ],
                "columnDefs": [
                    { "targets": [0, 1, 2, 3], "orderable": false, "className": "text-center" },
                    { "targets": [4, 5, 6, 7], "orderable": false, "className": "text-end" }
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
var TableMappedCategory = {
    Load: function () {
        var tblMappedCategory = $("#tblMappedCategory").DataTable({
            "serverSide": false,
            "filter": true,
            "destroy": true,
            "async": false,
            "data": CriteriaList,
            "lengthMenu": [[5, 10, 25, 50], ['5', '10', '25', '50']],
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
                    }
                },
                {
                    extend: 'colvis',
                    className: 'ar-dt-button-columns',
                    text: '<i class="fa fa-columns"></i> Column',
                    titleAttr: 'Show / Hide Columns'
                }
            ],
            "dom": "<'row'<'col-md-6 col-sm-12'l><'col-md-6 col-sm-12 text-end'<'d-flex flex-column align-items-end'<'dt-buttons-wrap mb-2'B><f>>>>" +
                "r<'table-scrollable't>" +
                "<'row'<'col-md-5 col-sm-12'i><'col-md-7 col-sm-12 text-end'p>>",
            "columns": [
                {
                    render: function (data, type, full) {
                        var strReturn = "";
                        strReturn += "<button type='button' title='Detail' class='btn btn-primary btn-sm  mx-2 btnDetailMappedCategory'><i class='fa fa-eye'></i></button>";
                        strReturn += "<button type='button' title='Delete' class='btn btn-danger btn-sm mx-2 btnDeleteMappedCategory'><i class='fa fa-trash'></i></button>";
                        return strReturn;
                    }
                },
                { data: "CategoryCase" },
                { data: "DetailCase" },
                {
                    data: null, render: function (data, type, full) {
                        return full.SONumberList.length;
                    }
                },
                {
                    data: "PIC", defaultContent: "-", render: function (data) {
                        return data && data.trim() !== "" ? data : "-";
                    }
                },
                {
                    data: "Remarks", defaultContent: "-", render: function (data) {
                        return data && data.trim() !== "" ? data : "-";
                    }
                }
            ],
            "columnDefs": [
                { "targets": [0, 1, 2, 3, 4], "orderable": false, "className": "text-center" },
                { "targets": [5], "orderable": false, "className": "text-start" },
            ],
            "drawCallback": function () {
                $(window).trigger('resize');
                $('#smartwizard').smartWizard('fixHeight');
            }
        });
        this.Events();
    },
    Events: function () {
        $('#tblMappedCategory tbody').off("click", ".btnDetailMappedCategory").on("click", ".btnDetailMappedCategory", function () {
            let table = $('#tblMappedCategory').DataTable();
            let rowData = table.row($(this).closest('tr')).data();
            let sonumbList = rowData.SONumberList || [];
            tblMappedSONumberView.clear().rows.add(sonumbList).draw();
            $("#mdlMappedSONumber").modal("show");
        });
        $('#tblMappedCategory tbody').off("click", ".btnDeleteMappedCategory").on("click", ".btnDeleteMappedCategory", function () {
            let table = $('#tblMappedCategory').DataTable();
            let clickedRow = $(this).closest('tr');
            let rowIndex = table.row(clickedRow).index();
            let rowData = table.row(clickedRow).data();

            if (!rowData) return;
            let sonumbList = rowData.SONumberList || [];

            Common.Alert.Confirm("You are able to map this category again.", "Delete this Category ?", function (isConfirmed) {
                if (isConfirmed) {
                    for (let i = TempMappingValidData.length - 1; i >= 0; i--) {
                        const isInDeletedList = sonumbList.some(item => item.SONumber === TempMappingValidData[i].SONumber);
                        const isAlreadyInPreview = ValidPreviewList.some(item => item.SONumber === TempMappingValidData[i].SONumber);

                        if (isInDeletedList && !isAlreadyInPreview) {
                            ValidPreviewList.push(TempMappingValidData[i]);
                        }
                        if (isInDeletedList) {
                            TempMappingValidData.splice(i, 1);
                        }
                    }

                    CriteriaList.splice(rowIndex, 1);

                    SmartWizard.Step3.UpdateInformation();
                    TableMappedCategory.Load();
                }
            });
        });
    }
}

var TableValidSONumber = {
    Load: function (validSONumb) {
        var tblValidSONumber = $("#tblValidSONumber").DataTable({
            "serverSide": false,
            "filter": true,
            "destroy": true,
            "async": false,
            "data": validSONumb,
            "lengthMenu": [[5, 10, 25, 50], ['5', '10', '25', '50']],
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
                    }
                },
                {
                    extend: 'colvis',
                    className: 'ar-dt-button-columns',
                    text: '<i class="fa fa-columns"></i> Column',
                    titleAttr: 'Show / Hide Columns'
                }
            ],
            "dom": "<'row'<'col-md-6 col-sm-12'l><'col-md-6 col-sm-12 text-end'<'d-flex flex-column align-items-end'<'dt-buttons-wrap mb-2'B><f>>>>" +
                "r<'table-scrollable't>" +
                "<'row'<'col-md-5 col-sm-12'i><'col-md-7 col-sm-12 text-end'p>>",
            "columns": [
                { /*0*/
                    orderable: false,
                    mRender: function (data, type, full) {
                        var strReturn = "";
                        if (Helper.IsElementExistsInArray(full.ID, SelectedSONumb)) {
                            $("#Row" + full.SONumber).addClass("active");
                            strReturn += `<input type='checkbox' checked class='checkboxes' data-id='${full.SONumber}'/>`;
                        }
                        else {
                            strReturn += `<input type='checkbox' class='checkboxes' data-id='${full.SONumber}'/>`;
                        }
                        return strReturn;
                    }
                },
                { data: "SONumber" },
                {
                    data: "DismantleDate", render: function (data) {
                        return Common.Format.ConvertJSONDate(data);
                    }
                },
                {
                    data: "RevenueAmount", render: function (data) {
                        return Common.Format.FormatCurrency(data);
                    }
                },
                {
                    data: "CapexAmount", render: function (data) {
                        return Common.Format.FormatCurrency(data);
                    }
                },
                {
                    data: "AdjustmentRevenue", render: function (data) {
                        return Common.Format.FormatCurrency(data);
                    }
                },
                {
                    data: "CompensationAmount", render: function (data) {
                        return Common.Format.FormatCurrency(data);
                    }
                }
            ],
            "columnDefs": [
                { "targets": [0, 1, 2, 3, 4, 5, 6], "orderable": false, "className": "dt-center" },
            ]
        });

    }
}
var Select2 = {
    Init: function () {
        $("#SubmissionTypeID").select2({ placeholder: "Select Submision Type", width: "style" });
    }
}
var Api = {
    ValidateSONumber: async function (formData) {
        try {

            const response = await apiCall("RAS", `/StopAccrue/ValidateAmount/ValidateAmount`, "POST", formData);
            return response;
        } catch (error) {
            throw error.cause.errors[0] || error;
        }
    },
    GetSubmissionTypeList: async function () {
        try {
            const response = await apiCall("TBIGSYSDB01_TBGARSystem", "/mstStopAccrueSubmissionType");
            return response;
        } catch (error) {
            throw error.cause.errors[0] || error;
        }
    },
    GetCategoryCase: async function () {
        try {
            const response = await apiCall("TBIGSYSDB01_TBGARSystem", "/mstStopAccrueCategoryCase");
            return response;
        } catch (error) {
            throw error;
        }
    },
    GetDetailCase: async function () {
        try {
            const response = await apiCall("RAS", "/StopAccrue/DetailPIC");
            return response;
        } catch (error) {
            throw error.cause.errors[0] || error;
        }
    },
    GetThresholdByUserDirectorate: async function () {
        try {
            const response = await apiCall("RAS", "/StopAccrue/Threshold/UserDirectorate");
            return response;
        } catch (error) {
            throw error.cause.errors[0] || error;
        }
    },
    SubmitRequest: async function (data) {
        try {
            const formdata = Helper.JSONToFormData(data);
            const response = await apiCall("RAS", "/StopAccrue/Request/UpdateRequest", "POST", formdata);
            return response;
        } catch (error) {
            throw error;
        }
    },
    GetUpdateData: async function () {
        try {
            const trxStopAccrueID = $("#trxStopAccrueID").val();
            const response = await apiCall("RAS", `/StopAccrue/Detail/${trxStopAccrueID}`);

            return response;
        } catch (error) {
            throw error.cause.errors[0] || error;
        }
    },
    GetUploadedSONumber: async function () {
        try {
            const trxStopAccrueID = $("#trxStopAccrueID").val();
            const response = await apiCall("RAS", `/StopAccrue/SONumberUploaded/${trxStopAccrueID}`);
            return response;
        } catch (error) {
            throw error.cause.errors[0] || error;
        }
    }
}
var DatePicker = {
    Init: function () {
        $('#EffectiveDate').datepicker({
            language: 'id',
            format: 'dd-M-yyyy',
            autoclose: true,
            todayBtn: 'linked',
            todayHighlight: true
        });
    },
    EffectiveDate: function () {
        $("#StartEffectiveDate").datepicker({
            language: 'id',
            format: 'dd-M-yyyy',
            autoclose: true,
            todayBtn: 'linked',
            todayHighlight: true
        });
        $('#EndEffectiveDate').datepicker({
            language: 'id',
            format: 'dd-M-yyyy',
            autoclose: true,
            todayBtn: 'linked',
            todayHighlight: true
        });
    },
    AdjustEffectiveDate: function () {
        $("#AdjustStartDate").datepicker({
            language: 'id',
            format: 'dd-M-yyyy',
            autoclose: true,
            todayBtn: 'linked',
            todayHighlight: true
        });
        $('#AdjustEndDate').datepicker({
            language: 'id',
            format: 'dd-M-yyyy',
            autoclose: true,
            todayBtn: 'linked',
            todayHighlight: true
        });
    }
}
var Helper = {
    ResetFileInput: function (selector, textSelector) {
        const $input = $(selector);

        $input.val(null);

        if (textSelector) {
            $(textSelector).val('');
        }
    },
    RenderLink: function (val, full, type) {

        var link;
        if (type == 'remark') {
            link = `<a class='linkRemark' style="color: red; cursor: pointer;" rmrk='${full.ErrorMessage}' title='Click for detail validation'><i class="fa-solid fa-circle-exclamation" style="color: red;"></i> Failed</a>`;
        } else if (type == 'warning') {
            link = `<a class='linkWarning' style="color: #DAA520; cursor: pointer;" rmrk='${full.WarningMessage}' title='Click for detail validation'><i class='fa-solid fa-triangle-exclamation' style="color: #DAA520;"></i>  Warning</a>`;
        }
        else if (type == 'detail') {
            link = "<a class='editRow' >" + full.SONumber + "</a>";
        }
        return link;
    },
    IsElementExistsInArray: function (value, arr) {

        var isExist = false;
        for (var i = 0; i < arr.length; i++) {
            if (arr[i] == value) {
                isExist = true;
                break;
            }
        }
        return isExist;
    },
    RemoveElementFromArray: function (arr) {
        var what, a = arguments, L = a.length, ax;
        while (L > 1 && arr.length) {
            what = a[--L];
            while ((ax = arr.indexOf(what)) !== -1) {
                arr.splice(ax, 1);
            }
        }
        return arr;
    },
    ResetCheckBoxParent: function () {
        if ($("#checkParent").is(":checked")) {
            $("#checkParent").prop("checked", false);
        }
    },
    ToggleEffectiveDate: function () {
        const isHold = $("#SubmissionTypeID").val() === "2";
        const $startDate = $("#StartEffectiveDate");
        const $endDate = $("#EndEffectiveDate");
        const $row = $(".EffectiveDateRow");
        $startDate.rules("remove");
        $endDate.rules("remove");
        if (isHold) {
            $startDate.rules("add", {
                required: true,
                messages: { required: "Start Effective Date is required." }
            });
            $endDate.rules("add", {
                required: true,
                messages: { required: "End Effective Date is required." }
            });
        } else {
            $startDate.val("");
            $endDate.val("");
        }
        $row.toggle(isHold);
        $(window).trigger('resize');
    },
    ToggleAdjustDate: function () {
        const submissionType = $("#SubmissionTypeID").val();
        const isAdjust = submissionType === "3" || submissionType === "4";
        const $adjustStart = $("#AdjustStartDate");
        const $adjustEnd = $("#AdjustEndDate");
        const $adjustRow = $(".AdjustEffectiveDateRow");
        const $effectiveDate = $("#EffectiveDate");
        const $effectiveRow = $(".CategoryEffectiveDateRow");
        $adjustStart.rules("remove");
        $adjustEnd.rules("remove");
        $effectiveDate.rules("remove");
        if (isAdjust) {
            $adjustStart.rules("add", {
                required: true,
                messages: { required: "Adjust Start Date is required." }
            });
            $adjustEnd.rules("add", {
                required: true,
                messages: { required: "Adjust End Date is required." }
            });
        } else {
            $adjustStart.val("");
            $adjustEnd.val("");
            $effectiveDate.rules("add", {
                required: true,
                messages: { required: "Effective Date is required." }
            });
        }
        $adjustRow.toggle(isAdjust);
        $effectiveRow.toggle(!isAdjust);
        $(window).trigger('resize');
    },
    FormatDatePicker: function (dateStr) {
        if (!dateStr) return '';
        const date = new Date(dateStr);
        const day = String(date.getDate()).padStart(2, '0');
        const month = String(date.getMonth() + 1).padStart(2, '0');
        const year = date.getFullYear();
        return `${day}-${month}-${year}`;
    },
    JSONToFormData: function (data) {
        let formData = new FormData();
        formData.append('TrxStopAccrueID', data.ID);
        formData.append('StatusID', data.StatusID);
        formData.append('SubmissionTypeID', data.SubmissionTypeID);
        formData.append('TenantTypeCategory', data.TenantTypeCategory);
        formData.append('SubmissionType', data.SubmissionType);
        formData.append('RequestRemarks', data.RequestRemarks);
        formData.append('StartEffectiveDate', data.StartEffectiveDate ? new Date(data.StartEffectiveDate).toISOString() : '');
        formData.append('EndEffectiveDate', data.EndEffectiveDate ? new Date(data.EndEffectiveDate).toISOString() : '');
        formData.append('Action', data.Action);

        if (Array.isArray(data.UploadedSONumber)) {
            data.UploadedSONumber.forEach((so, i) => {
                formData.append(`UploadedSONumber[${i}][SONumber]`, so.SONumber);
                formData.append(`UploadedSONumber[${i}][RevenueAmount]`, so.RevenueAmount);
                formData.append(`UploadedSONumber[${i}][AdjustmentRevenue]`, so.AdjustmentRevenue);
                formData.append(`UploadedSONumber[${i}][CapexAmount]`, so.CapexAmount);
                formData.append(`UploadedSONumber[${i}][CompensationAmount]`, so.CompensationAmount);
                formData.append(`UploadedSONumber[${i}][DismantleDate]`, so.DismantleDate ? new Date(so.DismantleDate).toISOString() : '');
            });
        }

        if (Array.isArray(data.CriteriaList)) {
            data.CriteriaList.forEach((c, i) => {
                formData.append(`CriteriaList[${i}][ID]`, c.TrxStopAccrueCriteriaID);
                formData.append(`CriteriaList[${i}][MstStopAccrueCategoryCaseID]`, c.MstStopAccrueCategoryCaseID);
                formData.append(`CriteriaList[${i}][CategoryCase]`, c.CategoryCase);
                formData.append(`CriteriaList[${i}][MstStopAccrueDetailCaseID]`, c.MstStopAccrueDetailCaseID);
                formData.append(`CriteriaList[${i}][DetailCase]`, c.DetailCase);
                formData.append(`CriteriaList[${i}][EffectiveDate]`, c.EffectiveDate ? new Date(c.EffectiveDate).toISOString() : '');
                formData.append(`CriteriaList[${i}][Remarks]`, c.Remarks);
                formData.append(`CriteriaList[${i}][RiskMitigation]`, c.RiskMitigation);
                formData.append(`CriteriaList[${i}][ActivityPlan]`, c.ActivityPlan);
                formData.append(`CriteriaList[${i}][StartEffectiveDate]`, c.StartEffectiveDate ? new Date(c.StartEffectiveDate).toISOString() : '');
                formData.append(`CriteriaList[${i}][EndEffectiveDate]`, c.EndEffectiveDate ? new Date(c.EndEffectiveDate).toISOString() : '');
                formData.append(`CriteriaList[${i}][IsChange]`, c.IsChange);

                if (c.Attachment instanceof File) {
                    formData.append(`CriteriaList[${i}][Attachment]`, c.Attachment);
                } else if (typeof c.Attachment === 'string' && c.Attachment !== '') {
                }

                formData.append(`CriteriaList[${i}][PIC]`, c.PIC);
                if (Array.isArray(c.SONumberList)) {
                    c.SONumberList.forEach((son, j) => {
                        formData.append(`CriteriaList[${i}][SONumberList][${j}][SONumber]`, son.SONumber);
                        formData.append(`CriteriaList[${i}][SONumberList][${j}][RevenueAmount]`, son.RevenueAmount);
                        formData.append(`CriteriaList[${i}][SONumberList][${j}][AdjustmentRevenue]`, son.AdjustmentRevenue);
                        formData.append(`CriteriaList[${i}][SONumberList][${j}][CapexAmount]`, son.CapexAmount);
                        formData.append(`CriteriaList[${i}][SONumberList][${j}][CompensationAmount]`, son.CompensationAmount);
                        formData.append(`CriteriaList[${i}][SONumberList][${j}][DismantleDate]`, son.DismantleDate ? new Date(son.DismantleDate).toISOString() : '');
                    });
                }
            });
        }

        return formData;
    },
    parseDateOrNull: function (dateString) {
        const d = new Date(dateString);
        return isNaN(d.getTime()) ? null : d;
    }
}
function ResetDetailCase() {
    $("#DetailCase").empty()
        .append("<option value=''>Select Category First</option>")
        .val(null)
        .trigger("change.select2");
    $("#DetailCase").select2({ placeholder: "Select Category First", width: "100%" });
}

function initializeMappedSONumberTable(submissionTypeID) {
    if ($.fn.DataTable.isDataTable('#tblMappedSONumberView')) {
        $('#tblMappedSONumberView').DataTable().destroy();
        $('#tblMappedSONumberView thead').empty();
        $('#tblMappedSONumberView tbody').empty();
    }

    let columns, columnDefs, headerHtml;

    if (submissionTypeID === 4) {
        headerHtml = `
            <tr>
                <th class="datatable-col-100 text-center">SO Number</th>
                <th class="datatable-col-100 text-center">Dismantle Date</th>
                <th class="datatable-col-100 text-center">Start Effective Date</th>
                <th class="datatable-col-100 text-center">End Effective Date</th>
                <th class="datatable-col-200 text-center">Saldo Revenue Amount</th>
                <th class="datatable-col-200 text-center">Capex Amount</th>
                <th class="datatable-col-200 text-center">Adjustment Amount</th>
                <th class="datatable-col-100 text-center">Compensation Amount</th>
            </tr>
        `;

        columns = [
            { data: "SONumber" },
            {
                data: "DismantleDate",
                render: function (data) {
                    return Common.Format.ConvertJSONDate(data);
                }
            },
            {
                data: "StartEffectiveDate",
                render: function (data) {
                    return Common.Format.ConvertJSONDate(data);
                }
            },
            {
                data: "EndEffectiveDate",
                render: function (data) {
                    return Common.Format.ConvertJSONDate(data);
                }
            },
            {
                data: "RevenueAmount",
                render: function (data) {
                    return Common.Format.FormatCurrency(data);
                }
            },
            {
                data: "CapexAmount",
                render: function (data) {
                    return Common.Format.FormatCurrency(data);
                }
            },
            {
                data: "AdjustmentRevenue",
                render: function (data) {
                    return Common.Format.FormatCurrency(data);
                }
            },
            {
                data: "CompensationAmount",
                render: function (data) {
                    return Common.Format.FormatCurrency(data);
                }
            }
        ];

        columnDefs = [
            {
                targets: [0, 1, 2, 3, 4, 5, 6, 7],
                orderable: false,
                className: "dt-center"
            }
        ];

    } else {
        headerHtml = `
            <tr>
                <th class="datatable-col-100 text-center">SO Number</th>
                <th class="datatable-col-100 text-center">Dismantle Date</th>
                <th class="datatable-col-100 text-center">Effective Date</th>
                <th class="datatable-col-200 text-center">Saldo Revenue Amount</th>
                <th class="datatable-col-200 text-center">Capex Amount</th>
                <th class="datatable-col-200 text-center">Adjustment Amount</th>
                <th class="datatable-col-100 text-center">Compensation Amount</th>
            </tr>
        `;

        columns = [
            { data: "SONumber" },
            {
                data: "DismantleDate",
                render: function (data) {
                    return Common.Format.ConvertJSONDate(data);
                }
            },
            {
                data: "EffectiveDate",
                render: function (data) {
                    return Common.Format.ConvertJSONDate(data);
                }
            },
            {
                data: "RevenueAmount",
                render: function (data) {
                    return Common.Format.FormatCurrency(data);
                }
            },
            {
                data: "CapexAmount",
                render: function (data) {
                    return Common.Format.FormatCurrency(data);
                }
            },
            {
                data: "AdjustmentRevenue",
                render: function (data) {
                    return Common.Format.FormatCurrency(data);
                }
            },
            {
                data: "CompensationAmount",
                render: function (data) {
                    return Common.Format.FormatCurrency(data);
                }
            }
        ];

        columnDefs = [
            {
                targets: [0, 1, 2, 3, 4, 5, 6],
                orderable: false,
                className: "dt-center"
            }
        ];
    }

    $('#tblMappedSONumberView thead').html(headerHtml);

    tblMappedSONumberView = $("#tblMappedSONumberView").DataTable({
        serverSide: false,
        filter: true,
        destroy: true,
        async: false,
        lengthMenu: [[5, 10, 25, 50], ['5', '10', '25', '50']],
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
                action: function (e, dt, node, config) {
                }
            },
            {
                extend: 'colvis',
                className: 'ar-dt-button-columns',
                text: '<i class="fa fa-columns"></i> Column',
                titleAttr: 'Show / Hide Columns'
            }
        ],
        dom: "<'row'<'col-md-6 col-sm-12'l><'col-md-6 col-sm-12 text-end'<'d-flex flex-column align-items-end'<'dt-buttons-wrap mb-2'B><f>>>>" +
            "r<'table-scrollable't>" +
            "<'row'<'col-md-5 col-sm-12'i><'col-md-7 col-sm-12 text-end'p>>",
        columns: columns,
        columnDefs: columnDefs
    });

    return tblMappedSONumberView;
}