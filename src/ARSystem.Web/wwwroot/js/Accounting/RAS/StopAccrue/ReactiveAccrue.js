var HeaderID;
var AppHeaderID;
var RowSelected = {};
var TempSonumbList = [];
var TempRequestHeaderList = [];
var TempRequestDetail = [];
var TempRequestReHold = [];
var dataType = ""; //trx flag, first New OR approval/feedback processing
var CreateType = "create"; //detail row: insert OR edit
var ActLabel = "";
var requestDetail = [];
var userLoginRole = "";
var userLoginID = "";
var isPIC = 0;
var PrevAppHeaderID;
var RequestTypeID;
var RequestType;
var ActivityID;
var RequestNumber;
var paramHeader = {};
var paramSoNumbList = {};
var prevStartEffectiveDate;
var paramDraftList = {};
var SubmissionType = [];
var SoNumber = "";
var Session = "";
var ReactiveType = "";
var editDetailIdx;
var ProcessOID;
var isEditMode = 0;
var isChangedReqType = 0;
var tempFlag = 0;

var totalMonthly = 0.00;
var totalAccrue = 0.00;

var newRequestSeq;

var HeaderStatusRequest = '';
var HeaderID = '';
var feedbackLog = [];

$(function () {

    $("#pnlDetail").hide();
    firstControl.Init();

});

var firstControl = { //Disini
    Init: function () {
        Helper.DateTime.initDatePicker('dpStartInvoice', 'tbSearchMonthStart', 'tbSearchYearStart', 'tbMonthPickerStart');

        $("#pnlDetail").hide();
        $('#btnAddRequest').on('click', function () {
            $('#pnlHeader').hide();     // Sembunyikan Header
            $('#pnlDetail').show();     // Tampilkan Detail
        });

        $('#btCancelRequestDetail').on('click', function () {
            $('#pnlDetail').hide();     // Tampilkan Detail
            $('#pnlHeader').show();     // Sembunyikan Header
        });


    }
}

//jQuery(document).ready(function () {

//    //alert(userLoginID);
//    isPIC = $("#isPIC").val();
//    $("#pnlHeader").hide();
//    $("#pnlDetail").hide();
//    $(".AccrueAmount").hide();
//    $(".MonthlyAmount").hide();
//    $(".totalMonthly").hide();
//    $(".totalAccrue").hide();

//    $("#btnFeedbackLog").hide();
    

//    $("#pnlHeader").css('visibility', 'visible');
//    $("#pnlHeader").fadeIn(2000);
//    $("#reacsa").prop("checked", true);
//    Buttons.Init();
//    Control.SetParamHeader();
//    BindData.BindingDatePicker();
//    BindData.BindCompany();
//    BindData.BindCustomer();
//    BindData.BindProduct();
//    BindData.BindRegion();
//    BindData.BindAccrueActivity();

//    $(".toHide").hide();

//    if (userLoginRole == 'DEPT_HEAD')
//        $(".StatusSearch").show();
//    else
//        $(".StatusSearch").hide();
//});

var Buttons = { //disini
    Init: function () {
        if (userLoginRole == "DEPT_HEAD" || userLoginRole == "APPR_DIV_HEAD") {
            $("#btnAddRequest").show();
        } else {
            $("#btnAddRequest").hide();
        }

        


        $("#btSearchRequest").unbind().click(function () {
            Control.SetParamHeader();
            Table.LoadHeader();
        });

        $("#btResetRequest").unbind().click(function () {
            $("#slsActivityID").val('').trigger('change');
            $("#StartDate").val('');
            $("#EndDate").val('');
            $("#slsRequestTypeID").val('').trigger('change');
            $("#sRequestNumber").val('');
            $("#sInitiator").val('');
            $("#sActivityOwner").val('');
            $("#sCreatedDate").val('');
            $("#status").val('');
        });

        $("#btSearchRequestDetail").unbind().click(function () {
            Control.SetParamSonumbList();
            Table.DetailTable();
            Table.LoadSonumbList();
        });

        $("#btResetSearchRequestDetail").unbind().click(function () {
            Control.ClearSearchDetail();
        });

        

        $("#btnTrxSaveDetail").unbind().click(function () {
            //var bb = $("#iEffectiveDate").val();
            //alert(bb);
            //alert(CreateType);
            if (Form.ValidationTrxDetail()) {
                Form.UpdateTrxDetail();
                $(".tblRequestDetails").show();
            }
        });

        $("#btnTrxResetDetail").unbind().click(function () {
            Control.ClearFormDetail();
        });
        $("#btnTrxCancelDetail").unbind().click(function () {
            Control.ClearFormDetail();
        });

        $("#btnAddSonumb").unbind().click(function () {
            Control.ClearFormDetail();
            $(".fileUpload").hide();
            $(".AccrueAmount").hide();
            $(".MonthlyAmount").hide();
            if (TempSonumbList.length >= 1) {
                CreateType = "create";
                newRequestSeq = "new";

                RequestType = $('input[name="statusDetail"]:checked').val();
                //alert(RequestType);
                $.ajax({
                    url: "/api/reactive-accrue/trx/generate-request-number",
                    type: "GET",
                    async: false,
                    data: { AccrueType: RequestType }
                })
                .done(function (data, textStatus, jqXHR) {
                    $("#spanFormNumber").text("(" + data + ")");
                })
                .fail(function (jqXHR, textStatus, errorThrown) {
                    Common.Alert.Error(errorThrown);
                });
                $("#mdlRequestDetail").modal('show');
            } else {
                Common.Alert.Warning("Please select sonumb!");
            }
        });

        $("#btnAddRequest").unbind().click(function () {
            dataType = "new";
            HeaderID = "";
            requestDetail = [];

            var link = document.getElementById('iRequestTypeID');
            link.style.visibility = 'hidden';

            $(".timeline").html('');
            $("#iRemarksHeader").val('');
            $("#iHeaderID").val('');
            $("#iStatusActID").val('').trigger('change');
            $("#fileUploaded").html("");
            $("#pnlHeader").hide();
            $("#spanFormNumber").text("");
            $(".historyActivity").hide();
            $(".approvalFrom").hide();
            //$(".reHoldAccruePnl").hide();
            $(".tblRequestDetails").hide();
            $("#btSaveRequestDetail").show();
            //$("#btResetRequestDetail").show();
            $("#btSaveEdit").hide();
            $("#btnTrxResetDetail").show();
            $("#btnTrxSaveDetail").show();
            $(".approvalRemarks").show();
            $(".approvalFeedBack").show();
            $(".tblSonumbList").show();
            $(".filterDetail").show();
            $(".uploadFile").show();

            $("#EndEffective").show();
            $("#iRemarksHeader").prop('disabled', false);
            $("#iRemarks").prop('disabled', false);
            $("#pnlDetail").fadeIn(2000);
            $("#pnlDetail").css('visibility', 'visible');
            $("#reacsad").prop("checked", true);

            RequestType = $('input[name="statusDetail"]:checked').val();

            totalMonthly = 0.00;
            totalAccrue = 0.00;

            Control.SetParamSonumbList();
            Table.LoadSonumbList();
            Table.Init("#tblRequestDetail");
        });
        $("#btResetRequestDetail").unbind().click(function () {
            $("#iRemarksHeader").val('');
        });
        $("#btCancelRequestDetail").unbind().click(function () {
            isEditMode = 0;
            $(".totalMonthly").hide();
            $(".totalAccrue").hide();
            newRequestSeq = "";
            $('#iEffectiveDate').datepicker("enable");
            $('#iAccrueAmount').prop('readonly', false);
            $('#iMonthlyAmount').prop('readonly', false);
            //Control.ClearFormRequest();
            $("#pnlDetail").hide();
            $("#pnlHeader").fadeIn(2000);
            $("#EndEffective").val('');
            $("#iRemarks").val('');
            $("#StartEffective").val('');
            $("#iRemarksHeader").val('');
            $("#iRequestTypeID").val('').trigger('change');
            RowSelected = {};
            TempSonumbList = [];
            TempRequestDetail = [];
            TempRequestReHold = [];
            dataType = "";
            ActLabel = "";
        });
        $("#btSaveRequestDetail").unbind().click(function () {
            //alert(dataType + "--" + RequestType + "--" + TempRequestDetail.length);
            if (dataType == "new") {
                if (TempRequestDetail.length > 0) {
                    //RequestType;
                    if (RequestType == "" || RequestType == null) {
                        Common.Alert.Warning("Please select type submission!");
                    }
                    else if ($("#iRemarksHeader").val() == "") {
                        Common.Alert.Warning("Please insert remarks!");
                    }
                    else {
                        Form.Submit();
                    }
                } else {
                    Common.Alert.Warning("Please select Sonumb!");
                }
            } else {
                
                var apType = $("#iStatusActID").val();
                if (apType == "" || apType == null) {
                    Common.Alert.Warning("Please select Status!");
                }
                else if ($("#iRemarksHeader").val() == "") {
                    Common.Alert.Warning("Please insert remarks!");
                }
                else {
                    //alert("updated?");
                    Form.Update();
                }
            }
        });

        $("#btSaveEdit").unbind().click(function () {
            //if (TempRequestDetail.length > 0) {
            //    Form.SubmitEdit();
            //} else {
            //    Common.Alert.Warning("Please select Sonumb!");
            //}
            //console.log('TempRequestDetail', TempRequestDetail)
            if (TempRequestDetail.length <= 0) {
                Common.Alert.Warning("Please select Sonumb!");
            } else if ($("#iRemarksHeader").val() == "") {
                Common.Alert.Warning("Please insert remarks!");
            } else {
                Form.SubmitEdit();
            }
        });

        $(".btnSearchHeader").unbind().click(function () {
            Control.SetParamHeader();
            Table.LoadHeader();
        });
        $(".btnSearchHeaderReset").unbind().click(function () {
            $("#sRequestNumber").val('');
            $("#slsActivityID").val('').trigger('change');
            $("#slsRequestTypeID").val('').trigger('change');
            $("#sInitiator").val('');
            $("#sActivityOwner").val('');
            $("#sCreatedDate").val('');
        });
        $(".btnSearchSoNumbReset").unbind().click(function () {
            $("#sSONumber").val('');
            $("#slsCompanyID").val('').trigger('change');
            $("#slsCustomerID").val('').trigger('change');
            $("#slsRegionID").val('').trigger('change');
            $("#slsProductID").val('').trigger('change');
            $("#sSiteName").val('');
            $("#sSiteID").val('');
            $("#sRFIDate").val('');

        });
        $(".tblSonumbList").on('click', '.btnSearchSoNumb', function () {
            Control.SetParamSonumbList();
            Table.LoadSonumbList();
        });

        $("#tblSonumbList").on('change', 'tbody tr .checkboxes', function () {
            var id = $(this).parent().attr('id');
            var table = $("#tblSonumbList").DataTable();

            var DataRows = {};
            var Row = table.row($(this).parents('tr')).data();

            if (this.checked) {
                DataRows.ViewIdx = Row.ViewIdx;
                DataRows.SONumber = Row.SONumber;
                DataRows.RFIDone = Row.RFIDone;
                DataRows.SiteID = Row.SiteID;
                DataRows.SiteName = Row.SiteName;
                DataRows.RegionName = Row.RegionName;
                DataRows.Customer = Row.CustomerID;
                DataRows.Company = Row.CompanyID;
                DataRows.Product = Row.Product;
                DataRows.IsHold = 1;
                RowSelected = DataRows;
                TempSonumbList.push(RowSelected);
            } else {
                var index2 = TempSonumbList.findIndex(function (data) {
                    return data.ViewIdx == Row.ViewIdx;
                });
                TempSonumbList.splice(index2, 1);
            }
            //console.log('mdl', TempSonumbList);
        });

        $('input[type=radio][name=status]').change(function () {
            Control.SetParamHeader();
            Table.LoadHeader();
        });
        $('input[type=radio][name=statusDetail]').change(function () {
            //alert("changed");
            isChangedReqType = 1;

            Control.SetParamSonumbList();
            requestDetail = [];
            TempRequestDetail = [];
            TempSonumbList = [];
            Table.DetailTable();
            Table.LoadSonumbList();
            totalMonthly = 0;
            totalAccrue = 0;
            $("#totalMonthly").val(totalMonthly);
            $("#totalAccrue").val(totalAccrue);
        });


        Control.SetParamHeader();
        Table.LoadHeader();

        $('#iFileUpload').on('change', function () {
            var input = document.getElementById('iFileUpload');
            var infoArea = document.getElementById('file-upload-filename');
            //var fileName = input.files[0].name;
            var displayName = "";
            var fileName = [];
            var file = [];
            for (var i = 0; i < input.files.length; i++) {
                file[i] = $('#iFileUpload')[0].files[i];
                fileName[i] = file[i].name;
                fileName[i] = fileName[i].replace('&', 'dan');
            }
            //infoArea.innerText = fileName.join(",");

            $("#file-upload-filename").text("");
            //input.textContent = "";
            //input.innerHTML = "";
            //input.innerText = "";
            $("#spanFile").text("");
        });
        $('#iFileUploadDoc').on('change', function () {
            var input = document.getElementById('iFileUploadDoc');
            var infoArea = document.getElementById('file-upload-filenameDoc');
            var fileName = input.files[0].name;
            infoArea.textContent = fileName;
            $("#spanFileDoc").text("");
        });

        $("#iRemarks").on('focus', function () {
            $("#spanRemarks").text('');
        });

        $("#btnUploadDoc").unbind().click(function () {

            Form.UploadDocRequest();
        });

        $("#btnCancelUploadDoc").unbind().click(function () {
            document.getElementById("iFileUploadDoc").value = "";
            document.getElementById("file-upload-filenameDoc").innerText = "";
        });

        $("#tblRequestHeader").on('change', 'tbody tr .checkboxes', function () {
            var id = $(this).parent().attr('id');
            var table = $("#tblRequestHeader").DataTable();

            var DataRows = {};
            var Row = table.row($(this).parents('tr')).data();
            RowSelected = {};
            if (this.checked) {
                DataRows.HeaderID = Row.ID;
                DataRows.AppHeaderID = Row.AppHeaderID;
                DataRows.NextFlag = Row.AccrueType;
                RowSelected = DataRows;
                TempRequestHeaderList.push(RowSelected);
                RowSelected = {};
            } else {
                var index = TempRequestHeaderList.findIndex(function (data) {
                    return data.ID == Row.ID;
                });
                TempRequestHeaderList.splice(index, 1);
            }
        });

        //$("#tblRequestDetail").on('change', 'tbody tr .checkboxes', function () {
        //    var id = $(this).parent().attr('id');
        //    var table = $("#tblRequestDetail").DataTable();
        //    var DataRows = {};
        //    var Row = table.row($(this).parents('tr')).data();
        //    if (this.checked) {
        //        DataRows.ID = Row.ID;
        //        DataRows.SONumber = Row.SONumber;
        //        DataRows.Remarks = "";
        //        TempRequestReHold.push(DataRows);
        //        DataRows = {};
        //    } else {
        //        var index = TempRequestReHold.findIndex(function (data) {
        //            return data.ID == Row.ID;
        //        });
        //        TempRequestReHold.splice(index, 1);
        //    }

        //    if (TempRequestReHold.length > 0) {
        //        $(".reHoldAccruePnl").show();
        //        Table.ReHoldAcrrueTable();
        //    } else {
        //        $(".reHoldAccruePnl").hide();
        //    }
        //});

    }
}

var Control = {
    ClearFormDetail: function () {
        $("#iEffectiveDate").val('');
        $("#iAccrueAmount").val('');
        $("#iMonthlyAmount").val('');
        document.getElementById('iFileUpload').value = "";
        document.getElementById("file-upload-filename").innerText = "";
        $("#spanCategory").text("");
        $("#spanCaseDetail").text("");
        $("#spanRemarks").text("");
        $("#spanFile").text("");
        $("#spanEffectiveDate").text("");
        $("#spanAccrueAmount").text("");
        $("#spanMonthlyAmount").text("");
    },
    ClearFormRequest: function () {
        $("#pnlDetail").hide();
        $("#pnlHeader").fadeIn(2000);
        $("#EndEffective").val('');
        $("#iRemarks").val('');
        $("#StartEffective").val('');
        $("#iRemarksHeader").val('');
        $("#iRequestTypeID").val('').trigger('change');
        RowSelected = {};
        TempSonumbList = [];
        TempRequestDetail = [];
        TempRequestReHold = [];
        dataType = "";
        ActLabel = "";
        location.reload(true);
        Control.ClearSearchDetail();
        Table.LoadHeader();
    },
    ClearSearchDetail: function () {
        $("#slsCustomerID").val('').trigger('change');
        $("#slsCompanyID").val('').trigger('change');
        $("#slsProductID").val('').trigger('change');
        $("#slsRegionID").val('').trigger('change');
        $("#sSONumber").val('');
        $("#sSiteID").val('');
        $("#sSiteName").val('');
    },
    SelectData: function () {
        //keep the already pushed sonumb disabled when changing page
        if (TempRequestDetail.length > 0) {
            $.each(TempRequestDetail, function (i, item) {
                $(".cb_" + item.ViewIdx).prop('disabled', true);
            })
        }
        //keep sonumb checked when changing page
        if (TempSonumbList.length > 0) {
            $.each(TempSonumbList, function (i, item) {
                $(".cb_" + item.ViewIdx).prop('checked', true);
            })
        }
    },
    DeleteRequestDetail: function (ViewIdx) {
        var id = ".cb_" + ViewIdx;
        $(id).prop('checked', false);
        Control.DeleteDateDetailTemp(ViewIdx);
    },
    DeleteDateDetailTemp: function (ViewIdx) {
        var index = TempRequestDetail.findIndex(function (data) {
            return data.ViewIdx == ViewIdx
        });
        TempRequestDetail.splice(index, 1);
        if (TempRequestDetail.length == 0) {
        }
        Table.LoadDetail();
    },
    SetParamHeader: function () {

        var RequestNumber = $("#sRequestNumber").val();
        var ActivityID = $("#slsActivityID").val();
        var RequestTypeID = $("#slsRequestTypeID").val();
        var Initiator = userLoginID;//
        var InitiatorName = $("#sInitiator").val();
        var UserLogin = userLoginID;
        var UserRole = userLoginRole;
        var ActivityOwner = userLoginID;
        var ActivityOwnerName = $("#sActivityOwner").val();
        var CreatedDate = $("#sCreatedDate").val() == "" ? null : $("#sCreatedDate").val();
        var AccrueType = $(':radio[name=status]:checked').val();
        var StartDate = $("#StartDate").val() == "" ? null : $("#StartDate").val();
        var EndDate = $("#EndDate").val() == "" ? null : $("#EndDate").val();

        paramHeader = {
            RequestNumber: RequestNumber,
            ActivityID: ActivityID,
            RequestTypeID: RequestTypeID,
            InitiatorName: InitiatorName,
            ActivityOwnerName: ActivityOwnerName,
            CreatedDate: CreatedDate,
            UserLogin: UserLogin,
            UserRole: UserRole,
            Initiator: Initiator,
            ActivityOwner: ActivityOwner,
            AccrueType: AccrueType,
            StartDate: StartDate,
            EndDate: EndDate,
        };
        //console.log('paramHeader', paramHeader);
    },
    SetParamSonumbList: function () {

        var SONumber = $("#sSONumber").val();
        var SiteName = $("#sSiteName").val();
        var CompanyID = $("#slsCompanyID").val();
        var SiteID = $("#sSiteID").val();
        var CustomerID = $("#slsCustomerID").val()
        var RFIDone = $("#sRFIDate").val();
        var RegionID = $("#slsRegionID").val();
        var ProductID = $("#slsProductID").val();
        var SOnumberStatus = $('input[name="statusDetail"]:checked').val();

        paramSoNumbList = {
            SONumber: SONumber,
            SiteID: SiteID,
            SiteName: SiteName,
            CustomerID: CustomerID,
            CompanyID: CompanyID,
            ProductID: ProductID,
            RegionID: RegionID,
            RFIDone: RFIDone,
            SOnumberStatus: SOnumberStatus
        };
    },
    ClearFormUploadDoc: function () {
        $("#spanFileDoc").text("");
        $("#uploadHeaderID").val('');
        $("#uploadAppHeaderID").val('');
        document.getElementById('iFileUploadDoc').value = "";
        document.getElementById("file-upload-filenameDoc").innerText = "";
    }
}

var BindData = {
    BindCompany: function () {
        var selectId = "#slsCompanyID";
        $.ajax({
            url: "/api/MstDataSource/Company",
            type: "GET",
            async: false
        })
        .done(function (data, textStatus, jqXHR) {
            $(selectId).html("<option></option>")
            if (Common.CheckError.List(data)) {
                $.each(data, function (i, item) {
                    $(selectId).append("<option value='" + $.trim(item.CompanyId) + "'>" + item.Company + "</option>");
                })
            }
            $(selectId).select2({ placeholder: "Select Company", width: null });
        })
        .fail(function (jqXHR, textStatus, errorThrown) {
            Common.Alert.Error(errorThrown);
        });
    },
    BindCustomer: function () {
        var selectId = "#slsCustomerID";
        $.ajax({
            url: "/api/MstDataSource/Operator",
            type: "GET",
            async: false
        })
            .done(function (data, textStatus, jqXHR) {
                $(selectId).html("<option></option>")
                if (Common.CheckError.List(data)) {
                    $.each(data, function (i, item) {
                        $(selectId).append("<option value='" + $.trim(item.OperatorId) + "'>" + item.Operator + "</option>");
                    })
                }
                $(selectId).select2({ placeholder: "Select Customer", width: null });
            })
            .fail(function (jqXHR, textStatus, errorThrown) {
                Common.Alert.Error(errorThrown);
            });
    },
    BindProduct: function () {
        var selectId = "#slsProductID";
        $.ajax({
            url: "/api/MstDataSource/TenantType",
            type: "GET",
            async: false
        })
            .done(function (data, textStatus, jqXHR) {
                $(selectId).html("<option></option>")
                if (Common.CheckError.List(data)) {
                    $.each(data, function (i, item) {
                        $(selectId).append("<option value='" + $.trim(item.Value) + "'>" + item.Text + "</option>");
                    })
                }
                $(selectId).select2({ placeholder: "Select Tenant", width: null });
            })
            .fail(function (jqXHR, textStatus, errorThrown) {
                Common.Alert.Error(errorThrown);
            });
    },
    BindRegion: function () {
        var selectId = "#slsRegionID";
        $.ajax({
            url: "/api/MstDataSource/Region",
            type: "GET",
            async: false
        })
            .done(function (data, textStatus, jqXHR) {
                $(selectId).html("<option></option>")
                if (Common.CheckError.List(data)) {
                    $.each(data, function (i, item) {
                        $(selectId).append("<option value='" + $.trim(item.RegionID) + "'>" + item.RegionName + "</option>");
                    })
                }
                $(selectId).select2({ placeholder: "Select Region", width: null });
            })
            .fail(function (jqXHR, textStatus, errorThrown) {
                Common.Alert.Error(errorThrown);
            });
    },
    BindingDatePicker: function () {
        var d = new Date();
        var dateNow = new Date(d.getDate(), d.getMonth(), d.getFullYear());
        $(".datepicker").datepicker({
            format: "dd M yyyy",
            autoclose: true
        });
    },
    BindCategoryCase: function () {
        var selectId = "#iCategoryCaseID";
        $.ajax({
            url: "/api/StopAccrue/categoryCase",
            type: "GET",
            async: false
        })
            .done(function (data, textStatus, jqXHR) {
                $(selectId).html("<option></option>")
                if (Common.CheckError.List(data)) {
                    $.each(data, function (i, item) {
                        $(selectId).append("<option value='" + $.trim(item.ID) + "'>" + item.CategoryCase + "</option>");
                    })
                }
                $(selectId).select2({ placeholder: "Select Category", width: null });
            })
            .fail(function (jqXHR, textStatus, errorThrown) {
                Common.Alert.Error(errorThrown);
            });
    },
    BindDetailCase: function (categID) {
        var selectId = "#iDetailCaseID";
        if (categID == null) {
            $(selectId).select2({ placeholder: "Select Detail Case", width: null });
        } else {

            $.ajax({
                url: "/api/StopAccrue/detailCase",
                type: "GET",
                async: false,
                data: { ID: categID }
            })
                .done(function (data, textStatus, jqXHR) {
                    $(selectId).html("<option></option>")
                    if (Common.CheckError.List(data)) {
                        $.each(data, function (i, item) {
                            $(selectId).append("<option value='" + $.trim(item.ID) + "'>" + item.DetailCase + "</option>");
                        })
                    }
                    $(selectId).select2({ placeholder: "Select Detail Case", width: null });
                })
                .fail(function (jqXHR, textStatus, errorThrown) {
                    Common.Alert.Error(errorThrown);
                });
        }

    },
    BindAccrueType: function () {
        var selectId = "#iRequestTypeID";
        var selectId2 = "#slsRequestTypeID";
        $.ajax({
            url: "/api/StopAccrue/accrueType",
            type: "GET",
            async: false
        })
            .done(function (data, textStatus, jqXHR) {
                $(selectId).html("<option></option>");
                $(selectId2).html("<option></option>");
                if (Common.CheckError.List(data)) {
                    $.each(data, function (i, item) {
                        $(selectId).append("<option value='" + $.trim(item.ID) + "'>" + item.AccrueType + "</option>");
                        $(selectId2).append("<option value='" + $.trim(item.ID) + "'>" + item.AccrueType + "</option>");
                    })
                }
                $(selectId).select2({ placeholder: "Select Type Submission", width: null });
                $(selectId2).select2({ placeholder: "Select Type Submission", width: null });
            })
            .fail(function (jqXHR, textStatus, errorThrown) {
                Common.Alert.Error(errorThrown);
            });
    },
    BindAccrueActivity: function () {
        var selectId = "#slsActivityID";
        $.ajax({
            url: "/api/reactive-accrue/helper/accrue-activity",
            type: "GET",
            async: false
        })
        .done(function (data, textStatus, jqXHR) {
            $(selectId).html("<option></option>");
            if (Common.CheckError.List(data)) {
                $.each(data, function (i, item) {
                    $(selectId).append("<option value='" + $.trim(item.ID) + "'>" + item.ActivityName + "</option>");
                })
            }
            $(selectId).select2({ placeholder: "Select Activity", width: null });
        })
        .fail(function (jqXHR, textStatus, errorThrown) {
            Common.Alert.Error(errorThrown);
        });
    },
    BindNextFlag: function (activityLabel) {
        var selectId = "#iStatusActID";
        //alert(activityLabel + "--" + userLoginRole);
        $("#iStatusActID").html('');
        $("#iStatusActID").append($("<option />").val('Approve').text('Approve'));
        if (userLoginRole == 'APPR_DIV_HEAD' || userLoginRole == 'APPR_CHIEF_HEAD') {
            $("#iStatusActID").append($("<option />").val('Reject').text('Reject'));
        }

        if (userLoginRole == 'APPR_DEPT_ACC' || userLoginRole == 'APPR_DIV_ACC') {
            $("#iStatusActID").append($("<option />").val('Feedback').text('Feedback'));
        }
        $('#iStatusActID').select2({ placeholder: "Select Status", width: null });
        $('#iStatusActID').val(null).trigger('change');

        //$.ajax({
        //    url: "/api/reactive-accrue/helper/next-flag",
        //    type: "GET",
        //    async: false,
        //    data: { RoleLabel: userLoginRole, ActivityLabel: activityLabel },
        //})
        //.done(function (data, textStatus, jqXHR) {
        //    $(selectId).html("<option></option>");
        //    if (Common.CheckError.List(data)) {
        //        $.each(data, function (i, item) {
        //            $(selectId).append("<option value='" + $.trim(item.StatusApproval) + "'>" + item.StatusApproval + "</option>");
        //        })
        //    }
        //    $(selectId).select2({ placeholder: "Select Status", width: null });
        //})
        //.fail(function (jqXHR, textStatus, errorThrown) {
        //    Common.Alert.Error(errorThrown);
        //});


    },

}

/* Form  */
var Form = {
    Submit: function () {
        var postData = [];
        var arrayData = {};
        $.each(TempRequestDetail, function (i, item) {
            arrayData = {};
            //if (RequestType == "STOP") {
            //    arrayData.EffectiveDate = item.EffectiveDate;
            //} else {
            //    arrayData.EffectiveDate = $("#StartEffective").val();
            //}
            arrayData.ID = item.ID;
            arrayData.CaseCategoryID = item.CaseCategoryID;
            arrayData.CaseDetailID = item.CaseDetailID;
            arrayData.SONumber = item.SONumber;
            arrayData.Remarks = item.Remarks;
            arrayData.FileName = item.FileName;
            arrayData.EffectiveDate = item.EffectiveDate;
            arrayData.AmountPerPeriode = item.AmountPerPeriode;
            arrayData.AccrueAmount = item.AccrueAmount;
            //alert(item.EffectiveDate)
            postData.push(arrayData);
        });
        var params = {
            AccrueRequest: postData,
            HeaderID: HeaderID,
            Remarks: $("#iRemarksHeader").val(),
            AccrueType: RequestType,
            UserRole: userLoginRole
        };
        //console.log('param', params)
        var l = Ladda.create(document.querySelector("#btSaveRequestDetail"));
        $.ajax({
            url: "/api/reactive-accrue/trx/submit-request",
            type: "POST",
            dataType: "json",
            contentType: "application/json",
            data: JSON.stringify(params),
            cache: false,
            beforeSend: function (xhr) {
                l.start();
            },
        }).done(function (data, textStatus, jqXHR) {
            if (Common.CheckError.Object(data)) {
                Common.Alert.Success("Data Success Saved!");
                Table.LoadHeader();
                Control.ClearFormRequest();
            } else {
                Common.Alert.Warning(data.ErrorMessage);
            }
            l.stop();

        }).fail(function (jqXHR, textStatus, errorThrown) {
            Common.Alert.Error(errorThrown);
            l.stop();
        });

    },
    SubmitEdit: function () {
        var postData = [];
        var arrayData = {};
        $.each(TempRequestDetail, function (i, item) {
            arrayData = {};
            //arrayData.RequestNumber = RequestNumber
            arrayData.ID = item.ID;
            arrayData.CaseCategoryID = item.CaseCategoryID;
            arrayData.CaseDetailID = item.CaseDetailID;
            arrayData.SONumber = item.SONumber;
            arrayData.Remarks = item.Remarks;
            arrayData.FileName = item.FileName;
            arrayData.EffectiveDate = item.EffectiveDate;
            arrayData.AmountPerPeriode = item.AmountPerPeriode;
            arrayData.AccrueAmount = item.AccrueAmount;
            postData.push(arrayData);
            //console.log('arrayData - ' + i, arrayData);
        });
        //console.log('postData ', postData)


        //RequestType = $('input[name="statusDetail"]:checked').val();
        var params = {
            AccrueRequest: postData,
            HeaderID: HeaderID,
            Remarks: $("#iRemarksHeader").val(),
            RequestNumber: RequestNumber,
            AccrueType: RequestType
        };
        //alert(RequestType);
        var l = Ladda.create(document.querySelector("#btSaveEdit"));
        $.ajax({
            url: "/api/reactive-accrue/trx/submit-edit",
            type: "POST",
            dataType: "json",
            contentType: "application/json",
            data: JSON.stringify(params),
            cache: false,
            beforeSend: function (xhr) {
                l.start();
            },
        }).done(function (data, textStatus, jqXHR) {
            if (Common.CheckError.Object(data)) {
                Common.Alert.Success("Data Success Saved!");
                Table.LoadHeader();
                Control.ClearFormRequest();
                isEditMode = 0;
            } else {
                Common.Alert.Warning(data.ErrorMessage);
            }
            l.stop();
        }).fail(function (jqXHR, textStatus, errorThrown) {
            Common.Alert.Error(errorThrown);
            l.stop();
        });
    },
    Update: function () {

        var l = Ladda.create(document.querySelector("#btSaveRequestDetail"));
        l.start();

        var params = {
            HeaderID: HeaderID,
            Remarks: $("#iRemarksHeader").val(),
            NextFlag: $("#iStatusActID").val(),
            AppHeaderID: AppHeaderID,
            AccrueType: RequestType,
            Initiator: userLoginID,
            UserRole: userLoginRole,
            ActivityLabel: ActLabel
        };

        $.ajax({
            url: "/api/reactive-accrue/trx/update-request",
            type: "POST",
            dataType: "json",
            contentType: "application/json",
            data: JSON.stringify(params),
            cache: false,
        }).done(function (data, textStatus, jqXHR) {
            if (Common.CheckError.Object(data)) {
                Common.Alert.Success("Data Success Saved!");
                Table.LoadHeader();
                Control.ClearFormRequest();
            } else {
                Common.Alert.Warning(data.ErrorMessage);
            }
            l.stop();
        }).fail(function (jqXHR, textStatus, errorThrown) {
            Common.Alert.Error(errorThrown);
            l.stop();
        });

    },
    UpdateTrxDetail: function () {
        var l = Ladda.create(document.querySelector("#btnTrxSaveDetail"));
        l.start();
        var fileInput = document.getElementById("iFileUpload");

        var file = [];
        var fileName = [];
        var fileExt = [];
        for (var x = 0; x < document.getElementById("iFileUpload").files.length; x++) {
            file[x] = $('#iFileUpload')[0].files[x];
            fileName[x] = file[x].name;
            fileName[x] = fileName[x].replace('&', 'dan');
            fileExt[x] = fileName[x].split('.').pop().toUpperCase();
        }

        var formData = new FormData();
        //formData.append('File', fileInput.files[0]);
        for (var x = 0; x < file.length; x++) {
            formData.append("File", file[x]);
        }

        $.ajax({
            url: "/ReactiveAccrue/UploadFile",
            type: "POST",
            dataType: "json",
            contentType: "application/json",
            data: formData,
            contentType: false,
            processData: false,
            success: function (response) {
                if (response == "") {
                    fileInput = document.getElementById("iFileUpload");
                    //alert('CreateType = ' + CreateType);
                    //console.log('TempRequestDetail Before', TempRequestDetail);
                    if (CreateType == "create") {
                        //initiate detail request when adding sonumb
                        $("#iRequestTypeID").prop("disabled", true);
                        console.log(TempSonumbList);
                        $.each(TempSonumbList, function (i, item) {
                            //ajax get accrue amount by sonumb
                            var amountPeriode = 0.00;
                            var accrueAmount = 0.00;
                            $.ajax({
                                url: "/api/reactive-accrue/helper/get-accrue-amount",
                                type: "GET",
                                async: false,
                                data: { soNumb: item.SONumber, effectiveDate: $("#iEffectiveDate").val() }
                            })
                            .done(function (data, textStatus, jqXHR) {
                                if (data.AmountPerPeriode != null && data.AmountPerPeriode != '') {
                                    amountPeriode = data.AmountPerPeriode.toFixed(2);
                                }
                                if (data.AccrueAmount != null && data.AccrueAmount != '') {
                                    accrueAmount = data.AccrueAmount.toFixed(2);
                                }
                                $(".totalMonthly").show();
                                $(".totalAccrue").show();
                            })
                            .fail(function (jqXHR, textStatus, errorThrown) {
                                Common.Alert.Error(errorThrown);
                            });
                            ///////////////////////////////////////////////
                            RowSelected = {};
                            RowSelected.ID = 0;
                            RowSelected.SONumber = item.SONumber;
                            RowSelected.SiteID = item.SiteID;
                            RowSelected.SiteName = item.SiteName;
                            RowSelected.RegionName = item.RegionName;
                            RowSelected.CaseCategoryID = $("#iCategoryCaseID").val();
                            RowSelected.CaseDetailID = $("#iDetailCaseID").val();
                            RowSelected.CategoryCase = $("#iCategoryCaseID option:selected").html()
                            RowSelected.DetailCase = $("#iDetailCaseID option:selected").html()
                            RowSelected.Remarks = $("#iRemarks").val();
                            RowSelected.EffectiveDate = $("#iEffectiveDate").val();
                            RowSelected.FileName = fileName.join(",");
                            RowSelected.ViewIdx = item.ViewIdx;
                            RowSelected.IsHold = item.IsHold;
                            RowSelected.AmountPerPeriode = Common.Format.CommaSeparationCustomDecimalPoint(amountPeriode, 2);
                            RowSelected.AccrueAmount = Common.Format.CommaSeparationCustomDecimalPoint(accrueAmount, 2);

                            //populate temp detail table on checked, with validation
                            var queued = 0;
                            if (TempRequestDetail.length > 0) {
                                for (var i = 0; i < TempRequestDetail.length; i++) {
                                    if (TempRequestDetail[i].ViewIdx == RowSelected.ViewIdx) {
                                        queued = 1;
                                        break;
                                    }
                                }
                            }
                            if (queued == 0) {
                                TempRequestDetail.push(RowSelected);
                                $(".cb_" + RowSelected.ViewIdx).prop('disabled', true);
                                //bima
                                //sum amount at TempRequestDetail

                                totalMonthly += parseFloat(amountPeriode);
                                $("#totalMonthly").val(Common.Format.CommaSeparationCustomDecimalPoint(totalMonthly, 2));

                                totalAccrue += parseFloat(accrueAmount);
                                $("#totalAccrue").val(Common.Format.CommaSeparationCustomDecimalPoint(totalAccrue, 2));
                            }
                        });
                        TempSonumbList = [];
                        //alert(TempSonumbList[0])
                    }
                    else if (CreateType == "edit") {
                        //edit request detail both NEW and FEEDBACK
                        //var tempFlag = 1;
                        for (var i = 0; i < TempRequestDetail.length; i++) {
                            if (editDetailIdx == TempRequestDetail[i].ViewIdx) {
                                TempRequestDetail[i].EffectiveDate = $("#iEffectiveDate").val();

                                //normalize value
                                TempRequestDetail[i].AmountPerPeriode = parseFloat(TempRequestDetail[i].AmountPerPeriode.replace(/,/g, ""))
                                TempRequestDetail[i].AccrueAmount = parseFloat(TempRequestDetail[i].AccrueAmount.replace(/,/g, ""))

                                totalMonthly -= TempRequestDetail[i].AmountPerPeriode;
                                totalAccrue -= TempRequestDetail[i].AccrueAmount;

                                parsedMonthlyInput = parseFloat($("#iMonthlyAmount").val()).toFixed(2);
                                TempRequestDetail[i].AmountPerPeriode = Common.Format.CommaSeparationCustomDecimalPoint(parsedMonthlyInput, 2);

                                parsedAccrueInput = parseFloat($("#iAccrueAmount").val()).toFixed(2);
                                TempRequestDetail[i].AccrueAmount = Common.Format.CommaSeparationCustomDecimalPoint(parsedAccrueInput, 2);

                                totalMonthly += parseFloat($("#iMonthlyAmount").val());
                                $("#totalMonthly").val(Common.Format.CommaSeparationCustomDecimalPoint(totalMonthly, 2));

                                totalAccrue += parseFloat($("#iAccrueAmount").val());
                                $("#totalAccrue").val(Common.Format.CommaSeparationCustomDecimalPoint(totalAccrue, 2));
                                
                                //alert(fileName);
                                if (fileName != null && fileName != "") {
                                    //alert('isEditMode = ' + isEditMode);
                                    //alert('before = ' + TempRequestDetail[i].FileName);
                                    if (isEditMode == 0) {
                                        //alert('xx');
                                        TempRequestDetail[i].FileName = fileName.join(",");
                                        break;
                                    } else {
                                        //alert('tempFlag = ' + tempFlag);
                                        //var existFile = '';
                                        if (tempFlag == 1) {
                                            existFile = TempRequestDetail[i].FileName;
                                            tempFlag = 0;
                                        }
                                        TempRequestDetail[i].FileName = existFile + "," + fileName.join(",");
                                    }
                                    //alert('after = ' + TempRequestDetail[i].FileName);
                                }
                            }
                        }

                    }
                    //console.log('TempRequestDetail After', TempRequestDetail);

                    $("#mdlRequestDetail").modal('hide');
                    $('input:checkbox').each(function () {
                        if (this.checked) {
                            $(this).attr('checked', false);
                        }
                    });

                    Table.LoadDetail();

                    if (isEditMode == 1) {
                        $(".deleteRow").hide();
                    }
                    Control.ClearFormDetail();
                } else {
                    $("#spanFile").text(response);
                }
                l.stop();
            },
            error: function (error) { l.stop(); }
        });
        //}

    },
    ValidationTrxDetail: function () {
        var result = true;
        if (($("#iEffectiveDate").val() == "" || $("#iEffectiveDate").val() == null)) {
            $("#spanEffectiveDate").text("Please input effective date");
            result = false;
        }
        //iAccrueAmount
        //alert(newRequestSeq);
        if (newRequestSeq == "edit") {
            if (($("#iAccrueAmount").val() == "" || $("#iAccrueAmount").val() == null)) {
                $("#spanAccrueAmount").text("Please input Accrue Amount");
                result = false;
            }
            if (($("#iMonthlyAmount").val() == "" || $("#iMonthlyAmount").val() == null)) {
                $("#spanMonthlyAmount").text("Please input Amount per Month");
                result = false;
            }
        }

        if (newRequestSeq == "new") {
            var infoArea = document.getElementById('file-upload-filename');
            if (infoArea.textContent == "" || infoArea.textContent == null) {
                $("#spanFile").text("Please select file");
                result = false;
            }
        }

        return result;
    },
}

/* table manipulation */
var Table = {
    /* initialisation tables*/
    Init: function (id) {
        $(id).dataTable({
            "filter": false,
            "destroy": true,
            "data": [],
        });

        $(window).resize(function () {
            $(id).DataTable().columns.adjust().draw();
        });
    },

    LoadHeader: function () {
        var id = "#tblRequestHeader";
        Table.Init(id);
        var l = Ladda.create(document.querySelector("#loadHeader"));
        var l2 = Ladda.create(document.querySelector("#btSearchRequest"));
        l.start();
        l2.start();
        $(".loadHeader").fadeIn(100);
        $(id + " tbody").hide();
        $(id).DataTable({
            "deferRender": false,
            "proccessing": false,
            "serverSide": true,
            "language": {
                "emptyTable": "No data available in table"
            },
            "ajax": {
                "url": "/api/reactive-accrue/header/request-header",
                "type": "POST",
                "datatype": "json",
                "data": paramHeader,
            },
            buttons: [
                { extend: 'copy', className: 'btn red btn-outline', exportOptions: { columns: ':visible' }, text: '<i class="fa fa-copy" title="Copy"></i>', titleAttr: 'Copy' },
                {
                    text: '<i class="fa fa-file-excel-o"></i>', titleAttr: 'Export to Excel', className: 'btn yellow btn-outline', action: function (e, dt, node, config) {
                        var l = Ladda.create(document.querySelector(".yellow"));
                        l.start();
                        Table.ExportHeader()
                        l.stop();
                    }
                },

            ],
            "dom": "<'row' <'col-md-12'B>><'row'<'col-md-6 col-sm-12'l><'col-md-6 col-sm-12'f>r><'table-scrollable't><'row'<'col-md-5 col-sm-12'i><'col-md-7 col-sm-12'p>>",
            "filter": false,
            "order": false,
            "lengthMenu": [[5, 10, 25, 50], ['5', '10', '25', '50']],
            "destroy": true,
            "columns": [
                {
                    data: "ID",
                },
                {
                    render: function (a, b, c) {

                        var strReturn = "";
                        if (c.Status != null && ~c.Status.indexOf("FEEDBACK") && c.ActivityOwner == userLoginID) {
                            strReturn += "<i class='fa fa-pencil btn btn-xs yellow editRow'></i>";
                        } else {
                            strReturn += "<i class='fa fa-pencil btn btn-xs yellow' disabled></i>";
                        }
                        return strReturn;
                    }
                },
                {
                    data: "RequestNumber", render: function (a, b, c) {
                        return "<a class='linkDetail' title='Detail Request'>" + c.RequestNumber + "</a>";
                    }
                },

                { data: "InitiatorName" },
                { data: "ActivityOwnerName" },
                {
                    data: "CreatedDate", render: function (data) {
                        return Common.Format.ConvertJSONDateTimeCompleteCustom(data);
                    }
                },
                { data: "Status" }
            ],
            "columnDefs": [
                { "targets": [1], "visible": (userLoginRole == "DEPT_HEAD" || userLoginRole == "APPR_DIV_HEAD") ? true : false },
                { "targets": [0], "visible": false },
                { "targets": "_all", "class": "text-center" }
            ],
            "fnDrawCallback": function () {
                l.stop();
                l2.stop();
                $(".loadHeader").fadeOut(100);
                $(id + " tbody").fadeIn(1500);
            },
        });

        $(id + " tbody").unbind();

        /*button for show up detail request*/
        $("#tblRequestHeader" + " tbody").on("click", ".linkDetail", function (e) {
            var table = $("#tblRequestHeader").DataTable();
            var row = table.row($(this).parents('tr')).data();

            HeaderID = row.ID;
            HeaderStatusRequest = row.Status;
            ActLabel = row.Label;
            AppHeaderID = row.AppHeaderID;
            ActivityID = row.ActivityID;
            isReHold = row.IsReHold;
            RequestType = row.AccrueType;
            ProcessOID = row.ProcessOID;
            ResourceRequesterId = row.ResourceRequesterId;
            Status = row.Status;
            ProcessOID = row.ProcessOID;
            Initiator = row.Initiator;
            InitiatorPosition = row.InitiatorPosition;

            //alert(ActLabel + "--" + userLoginID + "--" + row.ActivityOwner + "--" + userLoginRole);
            console.log('this row', row);

            //Status changed 1st, directly write to tbl
            //ActivityOwner changed with delay, waiting for joget wf

            $(".approvalFrom").hide();
            $(".approvalRemarks").hide();
            $("#btSaveRequestDetail").hide();

            if ((row.ActivityOwner != '' && row.ActivityOwner != null)) {
                if (userLoginID === row.ActivityOwner && !~Status.indexOf("FEEDBACK") && row.JogetAPIStatusID == 1) {
                    $(".approvalFrom").show();
                    $(".approvalRemarks").show();
                    $("#btSaveRequestDetail").show();
                }
            }
            

            //if (row.ActivityOwner == null) {
            //    //alert('1');
            //    $(".approvalFrom").hide();
            //    $(".approvalRemarks").hide();
            //    $("#btSaveRequestDetail").hide();
            //}

            //if (~Status.indexOf("FEEDBACK")) {
            //    //alert('2');
            //    $(".approvalFrom").hide();
            //    $(".approvalRemarks").hide();
            //    $("#btSaveRequestDetail").hide();
            //}

            //if (userLoginRole == 'DEPT_HEAD') {
            //    //alert('3');
            //    $(".approvalFrom").hide();
            //    $(".approvalRemarks").hide();
            //    $("#btSaveRequestDetail").hide();
            //}

            //if (userLoginRole == 'APPR_DIV_HEAD') {
            //    //alert('4');
            //    if (~Status.indexOf("DIV") ) {
            //        $(".approvalFrom").hide();
            //        $(".approvalRemarks").hide();
            //        $("#btSaveRequestDetail").hide();
            //    }

            //    if (RequestType == 'STOP') {
            //        if (~InitiatorPosition.indexOf("Division Head") && Status != 'SUBMITTED') {
            //            $(".approvalFrom").hide();
            //            $(".approvalRemarks").hide();
            //            $("#btSaveRequestDetail").hide();
            //        }
            //    }

            //    if (RequestType == 'HOLD' && ~Status.indexOf("SUBMITTED")) {
            //        if (~InitiatorPosition.indexOf("Department Head")) {
            //            $(".approvalFrom").show();
            //            $(".approvalRemarks").show();
            //            $("#btSaveRequestDetail").show();
            //        } else {
            //            $(".approvalFrom").hide();
            //            $(".approvalRemarks").hide();
            //            $("#btSaveRequestDetail").hide();
            //        }
            //    }
                
            //}

            //if (ActLabel != null) {
            //    if (~ActLabel.indexOf("CHIEF") && ~Status.indexOf("CHIEF")) {
            //        $(".approvalFrom").hide();
            //        $(".approvalRemarks").hide();
            //        $("#btSaveRequestDetail").hide();
            //    }

            //    if (~ActLabel.indexOf("DEPT_ACC") && ~Status.indexOf("RAS")) {
            //        $(".approvalFrom").hide();
            //        $(".approvalRemarks").hide();
            //        $("#btSaveRequestDetail").hide();
            //    }
            //    if (~ActLabel.indexOf("DIV_ACC") && (~Status.indexOf("ACC") || ~Status.indexOf("FINISHED"))) {
            //        $(".approvalFrom").hide();
            //        $(".approvalRemarks").hide();
            //        $("#btSaveRequestDetail").hide();
            //    }
            //}
            

            $("#btSaveReqDetailDraft").hide();
            $("#btClearReqDetailDraft").hide();
            $("#pnlHeader").hide();
            $("#pnlDetail").fadeIn(2000);
            $("#pnlDetail").css('visibility', 'visible');
            $(".tblSonumbList").hide();
            $(".filterDetail").hide();
            HeaderID = row.ID;
            $("#iHeaderID").val(HeaderID);
            $("#spanFormNumber").text("(" + row.RequestNumber + ")");
            RequestNumber = row.RequestNumber;
            //bima
            BindData.BindNextFlag(ActLabel);

            var isAssignee = userLoginID == row.ActivityOwner ? true : false;

            //Table.LoadDetail();
            var params = { AppHeaderID: AppHeaderID, HeaderID: HeaderID, ProcessOID: ProcessOID, isAssignee: isAssignee, userLoginRoleID: userLoginRoleID };
                $.ajax({
                    url: "/api/reactive-accrue/detail/request-detail",
                    type: "POST",
                    dataType: "json",
                    contentType: "application/json",
                    data: JSON.stringify(params),
                    cache: false,
                }).done(function (data, textStatus, jqXHR) {
                    requestDetail = data.vwDetailData;
                    console.log('requestDetail', requestDetail);
                    TempRequestDetail = requestDetail;
                    $(".timeline").html('');
                    $(".timeline").append(data.HtmlElements);

                    Table.DetailTable();
                    totalMonthly = 0.00;
                    totalAccrue = 0.00;
                    $.each(requestDetail, function (i, item) {
                        totalMonthly += item.AmountPerPeriode;
                        totalAccrue += item.AccrueAmount;
                    });
                    //alert(totalMonthly + "AND" + totalAccrue);
                    $("#totalMonthly").val(Common.Format.CommaSeparationCustomDecimalPoint(totalMonthly, 2));
                    $("#totalAccrue").val(Common.Format.CommaSeparationCustomDecimalPoint(totalAccrue, 2));

                    $(".totalMonthly").show();
                    $(".totalAccrue").show();
                }).fail(function (jqXHR, textStatus, errorThrown) {
                    Common.Alert.Error(errorThrown);
                });
            $("#btSaveEdit").hide();

        });

        /*button for edit accrue request Header*/
        $("#tblRequestHeader tbody").on("click", ".editRow", function (e) {

            $(".filterDetail").hide();
            isEditMode = 1;

            var table = $("#tblRequestHeader").DataTable();
            var row = table.row($(this).parents('tr')).data();

            HeaderID = row.ID;
            HeaderStatusRequest = row.Status;

            $("#iHeaderID").val(HeaderID);
            //alert(HeaderID);
            RequestNumber = row.RequestNumber
            ProcessOID = row.ProcessOID;
            RequestType = row.AccrueType;
            //alert(RequestType);
            var params = { RequestNumber: RequestNumber, ProcessOID: ProcessOID };

            var l = Ladda.create(document.querySelector("#btnAddRequest"));
            l.start();
            $.ajax({
                url: "/api/reactive-accrue/detail/edit-header",
                type: "POST",
                dataType: "json",
                contentType: "application/json",
                //async: false,
                data: JSON.stringify(params),
                cache: false,
            }).done(function (data) {
               if (data.vwEditData.length > 0) {
                    dataType = "edit";
                    requestDetail = [];
                    $(".timeline").html('');
                    $(".timeline").append(data.HtmlElements);
                    $("#iStatusActID").val('').trigger('change');
                    $("#fileUploaded").html("");
                    $("#pnlHeader").hide();
                    $("#spanFormNumber").text("");
                    $(".approvalFrom").hide();
                    //$(".reHoldAccruePnl").hide();

                    $(".tblRequestDetails").show();
                    $("#btSaveRequestDetail").hide();
                    $("#btSaveEdit").show();
                    $("#btSaveReqDetailDraft").hide();
                    $("#btClearReqDetailDraft").hide();
                    //$("#btResetRequestDetail").hide();
                    $("#btnTrxResetDetail").show();
                    $("#btnTrxSaveDetail").show();
                    $(".approvalRemarks").show();
                    $(".approvalFeedBack").show();
                    $(".tblSonumbList").show();
                    //$(".filterDetail").show();
                    $(".uploadFile").show();
                    $("#EndEffective").show();
                    $("#iRequestTypeID").prop('disabled', false);
                    $("#StartEffective").prop('disabled', false);
                    $("#EndEffective").prop('disabled', false);

                    $("#iRemarksHeader").prop('disabled', false);
                    $("#iRemarks").prop('disabled', false);
                    $("#pnlDetail").fadeIn(2000);
                    $("#pnlDetail").css('visibility', 'visible');
                    //$("#reacsad").prop("checked", true);
                    //Control.SetParamSonumbList();
                    //Table.LoadSonumbList();

                    totalMonthly = 0.00;
                    totalAccrue = 0.00;
                    $.each(data.vwEditData, function (i, item) {
                        totalMonthly += item.AmountPerPeriode;
                        $("#totalMonthly").val(totalMonthly.toFixed(2));

                        totalAccrue += item.AccrueAmount;
                        $("#totalAccrue").val(totalAccrue.toFixed(2));
                    });

                    $("#totalMonthly").val(Common.Format.CommaSeparationCustomDecimalPoint(totalMonthly, 2));
                    $(".totalMonthly").show();

                    $("#totalAccrue").val(Common.Format.CommaSeparationCustomDecimalPoint(totalAccrue, 2));
                    $(".totalAccrue").show();

                   //BRS
                    

                    TempRequestDetail = [];
                    for (var i = 0; i < data.vwEditData.length; i++) {
                        RowSelected = {};
                        //RowSelected.RowIndex = i + 1;
                        RowSelected.RowIndex = data.vwEditData[i].RowIndex;
                        RowSelected.ID = data.vwEditData[i].ID;
                        RowSelected.SONumber = data.vwEditData[i].SONumber;
                        RowSelected.SiteID = data.vwEditData[i].SiteID;
                        RowSelected.SiteName = data.vwEditData[i].SiteName;
                        RowSelected.RegionName = data.vwEditData[i].RegionName;
                        RowSelected.CaseCategoryID = data.vwEditData[i].CaseCategoryID;
                        RowSelected.CaseDetailID = data.vwEditData[i].CaseDetailID;
                        RowSelected.CategoryCase = data.vwEditData[i].CategoryCase;
                        RowSelected.DetailCase = data.vwEditData[i].DetailCase;
                        RowSelected.Remarks = data.vwEditData[i].Remarks;
                        RowSelected.EffectiveDate = data.vwEditData[i].EffectiveDate;
                        RowSelected.FileName = data.vwEditData[i].FileName;
                        RowSelected.ViewIdx = data.vwEditData[i].RowIndex;
                        RowSelected.IsHold = data.vwEditData[i].IsHold;
                        RowSelected.AmountPerPeriode = Common.Format.CommaSeparationCustomDecimalPoint(data.vwEditData[i].AmountPerPeriode, 2);
                        RowSelected.AccrueAmount = Common.Format.CommaSeparationCustomDecimalPoint(data.vwEditData[i].AccrueAmount, 2);
                        //requestDetail.push(RowSelected);
                        TempRequestDetail.push(RowSelected) //for trx comparison
                    }

                    //requestDetail = data.vwEditData
                    requestDetail = TempRequestDetail
                   //requestDetail as dt model
                    Table.DetailTable();
                    //TempRequestDetail = requestDetail; 

                    $(".deleteRow").hide();
                   //end

                    //on feedback, edit detail
                    //$("#tblRequestDetail tbody").on("click", ".editRow", function (e) {
                    //    $("#btnFeedbackLog").hide();
                    //    if (~HeaderStatusRequest.indexOf('FEEDBACK') || ~HeaderStatusRequest.indexOf('RESUBMITTED')) {
                    //        $("#btnFeedbackLog").show();
                    //    }

                    //    var table = $("#tblRequestDetail").DataTable();
                    //    var row = table.row($(this).parents('tr')).data();

                    //    editDetailIdx = row.RowIndex;
                    //    //preserve existing file post feedback
                    //    var existFile;
                    //    alert(isEditMode);
                    //    if (isEditMode == 1) {
                    //        tempFlag = 1;
                    //    }
                    //    //end

                    //    //ajax feedback
                    //    $("#btnFeedbackLog").unbind().click(function () {
                    //        feedbackLog = [];
                    //        $("#tblFeedbackLog").dataTable({
                    //            "filter": false,
                    //            "destroy": true,
                    //            "data": [],
                    //        });
                    //        //ajax call dt
                    //        var params = { HeaderID: row.HeaderID, SONumber: row.SONumber };
                    //        Table.LogTable(params);
                    //        $("#mdlFeedbackLog").modal('show');
                    //    });
                    //    $("#btnFeedbackReturn").unbind().click(function () {
                    //        $("#mdlRequestDetail").modal('show');
                    //    });
                    //    //end

                    //    $("#iTrxDetail").val(row.ID);
                    //    $("#iEffectiveDate").val(Common.Format.ConvertJSONDateTime(row.EffectiveDate));
                    //    $("#iSONumber").val(row.SONumber);
                    //    $(".fileUpload").show();
                    //    $("#iAccrueAmount").val(row.AccrueAmount);
                    //    $("#iMonthlyAmount").val(row.AmountPerPeriode);
                    //    $(".AccrueAmount").show();
                    //    $(".MonthlyAmount").show();
                    //    $('#iEffectiveDate').datepicker("disable");
                    //    $('#iAccrueAmount').prop('readonly', true);
                    //    $('#iMonthlyAmount').prop('readonly', true);
                    //    if ((ActLabel == "SA_FEED_DIV_ACC" || ActLabel == "SA_FEED_DEPT_ACC" || ActLabel == "")) {
                    //        $("#btnTrxSaveDetail").show();
                    //        $(".uploadFile").show();
                    //        $('#iEffectiveDate').datepicker("enable");
                    //        $('#iAccrueAmount').prop('readonly', false);
                    //        $('#iMonthlyAmount').prop('readonly', false);
                    //    } else if (ActLabel != "SA_FEED_DIV_ACC") {
                    //        $("#iRemarks").prop("disabled", true);
                    //        $(".uploadFile").hide();
                    //        $("#btnTrxSaveDetail").hide();
                    //        $("#btnTrxResetDetail").hide();
                    //        $('#iEffectiveDate').datepicker("disable");
                    //        $('#iAccrueAmount').prop('readonly', true);
                    //        $('#iMonthlyAmount').prop('readonly', true);
                    //    }
                    //    CreateType = "edit";
                    //    newRequestSeq = "new";

                    //    var fileName = row.FileName.split(',');
                    //    $("#fileUploaded").html("");
                    //    $("#fileUploaded").append("<ul>");
                    //    var no = 0;
                    //    for (var i = 0; i < fileName.length; i++) {
                    //        no = no + 1;
                    //        $("#fileUploaded").append("<li>" + (no) + " <a href='/ReactiveAccrue/downloadFile?fileName=" + fileName[i] + "'>" + fileName[i] + "</a></li>");
                    //    }
                    //    $("#fileUploaded").append("</ul>");
                    //    $("#mdlRequestDetail").modal('show');
                    //});

                    //var Colums = $(id).DataTable();
                    //var id = $(this).parent().attr('id');
                    //requestDetail = [];
                    //var table = $("#tblSonumbList").DataTable();
                    //var DataRows = {};
                    //var Row = table.row($(this).parents('tr')).data();

                    //if (StartDate != null) {
                    //    var formattedDate = new Date(StartDate);
                    //    var d = formattedDate.getDate();
                    //    var m = formattedDate.getMonth() + 1;
                    //    var y = formattedDate.getFullYear();
                    //    var dateString = y + "-" + m + "-" + d;
                    //    $("#StartEffective").val(dateString);
                    //}
                    //if (EndDate != null) {
                    //    var formattedDateEnd = new Date(EndDate);
                    //    var dEnd = formattedDateEnd.getDate();
                    //    var mEnd = formattedDateEnd.getMonth() + 1;
                    //    var yEnd = formattedDateEnd.getFullYear();
                    //    var dateStringEnd = yEnd + "-" + mEnd + "-" + dEnd;
                    //    $("#EndEffective").val(dateStringEnd);
                    //}

               }
               //else {
               //    alert('when');
               //     dataType = "new";
               //     HeaderID = "";
               //     requestDetail = [];
               //     $(".timeline").html('');
               //     $("#iHeaderID").val('');
               //     $("#iStatusActID").val('').trigger('change');
               //     $("#fileUploaded").html("");
               //     $("#pnlHeader").hide();
               //     $("#spanFormNumber").text("");
               //     $(".approvalFrom").hide();
               //     //$(".reHoldAccruePnl").hide();
               //     $(".tblRequestDetails").hide();
               //     $("#btSaveRequestDetail").show();
               //     $("#btResetRequestDetail").show();
               //     $("#btSaveReqDetailDraft").show();
               //     $("#btClearReqDetailDraft").show();
               //     $("#btnTrxResetDetail").show();
               //     $("#btnTrxSaveDetail").show();
               //     $(".approvalRemarks").show();
               //     $(".approvalFeedBack").show();
               //     $(".tblSonumbList").show();
               //     $(".filterDetail").show();
               //     $(".uploadFile").show();
               //     $("#EndEffective").show();
               //     $('#iRequestTypeID').prop('disabled', true);
               //     $("#StartEffective").prop('disabled', false);
               //     $("#EndEffective").prop('disabled', false);
               //     $("#iRemarksHeader").prop('disabled', false);
               //     $("#iRemarks").prop('disabled', false);
               //     $("#pnlDetail").fadeIn(2000);
               //     $("#pnlDetail").css('visibility', 'visible');
               //     Table.LoadSonumbList();
               //     Table.Init("#tblRequestDetail");
               // }
                $("#divtblSonumbList").hide();
                l.stop();
            }).fail(function (jqXHR, textStatus, errorThrown) {
                Common.Alert.Error(errorThrown);
                l.stop();
            });
        });
    },
    /* load detail request */
    LoadDetail: function () {
        //alert('dataType = ' + dataType);
        //alert('HeaderID = '+HeaderID);
        //$(".timeline").html('');
        requestDetail = [];
        //detail table data on add request
        //if (dataType == "new") {
            //alert('1');
            //console.log('TempRequestDetail', TempRequestDetail);
            for (var i = 0; i < TempRequestDetail.length; i++) {
                RowSelected = {};
                RowSelected.RowIndex = i + 1;
                RowSelected.ID = TempRequestDetail[i].ID;
                RowSelected.SONumber = TempRequestDetail[i].SONumber;
                RowSelected.RFIDone = TempRequestDetail[i].RFIDone;
                RowSelected.SiteID = TempRequestDetail[i].SiteID;
                RowSelected.SiteName = TempRequestDetail[i].SiteName;
                RowSelected.RegionName = TempRequestDetail[i].RegionName;
                RowSelected.Customer = TempRequestDetail[i].Customer;
                RowSelected.Company = TempRequestDetail[i].Company;
                RowSelected.Product = TempRequestDetail[i].Product;
                RowSelected.CaseCategoryID = TempRequestDetail[i].CaseCategoryID;
                RowSelected.CaseDetailID = TempRequestDetail[i].CaseDetailID;
                RowSelected.CategoryCase = TempRequestDetail[i].CategoryCase;
                RowSelected.DetailCase = TempRequestDetail[i].DetailCase;
                RowSelected.Remarks = TempRequestDetail[i].Remarks;
                RowSelected.EffectiveDate = TempRequestDetail[i].EffectiveDate;
                RowSelected.FileName = TempRequestDetail[i].FileName;
                RowSelected.ViewIdx = TempRequestDetail[i].ViewIdx;
                RowSelected.IsHold = TempRequestDetail[i].IsHold;
                RowSelected.ProcessOID = TempRequestDetail[i].ProcessOID;
                RowSelected.ResourceRequesterId = TempRequestDetail[i].ResourceRequesterId;
                RowSelected.AmountPerPeriode = TempRequestDetail[i].AmountPerPeriode;
                RowSelected.AccrueAmount = TempRequestDetail[i].AccrueAmount;
                requestDetail.push(RowSelected);
            }
            TempRequestDetail = requestDetail;

            Table.DetailTable();
        //}

        //else if (HeaderID != null && HeaderID != "") {
        //    var params = { AppHeaderID: AppHeaderID, HeaderID: HeaderID, ProcessOID: ProcessOID };
        //    $.ajax({
        //        url: "/api/reactive-accrue/request-detail",
        //        type: "POST",
        //        dataType: "json",
        //        contentType: "application/json",
        //        data: JSON.stringify(params),
        //        cache: false,
        //    }).done(function (data, textStatus, jqXHR) {
        //        requestDetail = data.vwDetailData;
        //        TempRequestDetail = requestDetail;
        //        $(".timeline").append(data.HtmlElements);

        //        Table.DetailTable();

        //        $.each(requestDetail, function (i, item) {
        //            totalAccrue += item.AccrueAmount;
        //            $("#totalAccrue").val(totalAccrue.toFixed(2));
        //        });
        //        $(".totalAccrue").show();
        //    }).fail(function (jqXHR, textStatus, errorThrown) {
        //        Common.Alert.Error(errorThrown);
        //    });
        //}

        $(".timeline").fadeIn();
    },
    /* table detail request */
    DetailTable: function () {
        //$(".reHoldAccruePnl").hide();
        var id = "#tblRequestDetail";

        //console.log('requestDetail', requestDetail);
        //$('<div class="loading">Loading</div>').appendTo('body');
        $("#tblRequestDetail").DataTable({
            //dom: '<"toolbar">frtip',
            "serverSide": false,
            "filter": false,
            "destroy": true,
            "async": false,
            "data": requestDetail,
            "lengthMenu": [[5, 10, 25, 50], ['5', '10', '25', '50']],
            buttons: [
                { extend: 'copy', className: 'btn red btn-outline', exportOptions: { columns: ':visible' }, text: '<i class="fa fa-copy" title="Copy"></i>', titleAttr: 'Copy' },
                {
                    text: '<i class="fa fa-file-excel-o"></i><br/>', titleAttr: 'Export to Excel', className: 'btn yellow btn-outline btnExportDetail', action: function (e, dt, node, config) {
                        var l = Ladda.create(document.querySelector(".yellow"));
                        l.start();
                        Table.ExportDetail();
                        l.stop();
                    }
                }
            ],
            "dom": "<'row' <'col-md-12'B>><'row'<'col-md-6 col-sm-12'l><'col-md-6 col-sm-12'f>r><'table-scrollable't><'row'<'col-md-5 col-sm-12'i><'col-md-7 col-sm-12'p>>",
            "columns": [
                //{ data: "RowIndex" },
                {
                    orderable: false,
                    mRender: function (a, b, c) {
                        var strReturn = ""
                        if (ActLabel != "") {
                            strReturn += "<i class='fa fa-eye btn btn-xs yellow viewRow' ></i>";
                        }

                        else if (ActLabel == "") {
                            strReturn += "<i class='fa fa-trash btn btn-xs red deleteRow'></i>"
                                + "&nbsp;&nbsp;&nbsp;<i class='fa fa-pencil btn btn-xs yellow editRow'></i>"
                            ;
                            //strReturn += "<i class='fa fa-pencil btn btn-xs yellow editRow'></i>";
                        }

                        return strReturn;
                    }
                },
                { data: "SONumber" },
                { data: "SiteID" },
                { data: "SiteName" },
                { data: "RegionName" },
                {
                    data: "AmountPerPeriode", render: function (data) {
                        return Common.Format.CommaSeparationCustomDecimalPoint(data, 2);
                    }
                },
                {
                    data: "AccrueAmount", render: function (data) {
                        return Common.Format.CommaSeparationCustomDecimalPoint(data, 2);
                    }
                }
            ],
            "columnDefs": [
                 //{ "targets": "_all", "visible": true }
                 //{ "targets": [0], "visible": false, "class": "text-center" }
                { "targets": [0,1,2,3,4], "class": "text-center" },
                { "targets": [5, 6], "class": "text-right" },
                //{ "targets": [0], visible: ActLabel != "" ? false : true }
            ],
            "fnDrawCallback": function () {
                if (dataType == "new") {
                    $(".btnExportDetail").hide();
                } else {
                    $(".btnExportDetail").show();
                }
            },
            //"initComplete": function (settings, json) {

            //}
        });

        $("#tblRequestDetail tbody").unbind();
        $("#tblRequestDetail tbody").on("click", ".deleteRow", function (e) {
            var table = $(id).DataTable();
            var row = table.row($(this).parents('tr')).data();
            table.row($(this).parents('tr')).remove().draw(false);

            //normalize value
            row.AmountPerPeriode = parseFloat(row.AmountPerPeriode.replace(/,/g, "")).toFixed(2);
            totalMonthly -= parseFloat(row.AmountPerPeriode);
            $("#totalMonthly").val(Common.Format.CommaSeparationCustomDecimalPoint(totalMonthly, 2));

            row.AccrueAmount = parseFloat(row.AccrueAmount.replace(/,/g, "")).toFixed(2);
            totalAccrue -= parseFloat(row.AccrueAmount);
            $("#totalAccrue").val(Common.Format.CommaSeparationCustomDecimalPoint(totalAccrue, 2));

            Control.DeleteRequestDetail(row.ViewIdx);
            $(".cb_" + row.ViewIdx).prop('disabled', false);
        });


        $("#tblRequestDetail tbody").on("click", ".viewRow", function (e) {
            //ajax to get accrue amount from dwh by sonumb
            //alert(StatusRequest);
            $("#btnFeedbackLog").hide();
            if (~HeaderStatusRequest.indexOf('FEEDBACK') || ~HeaderStatusRequest.indexOf('RESUBMITTED') || ~HeaderStatusRequest.indexOf('FINISHED')) {
                $("#btnFeedbackLog").show();
            }

            var table = $("#tblRequestDetail").DataTable();
            var row = table.row($(this).parents('tr')).data();

            editDetailIdx = row.ViewIdx;

            //ajax feedback
            $("#btnFeedbackLog").unbind().click(function () {
                feedbackLog = [];
                $("#tblFeedbackLog").dataTable({
                    "filter": false,
                    "destroy": true,
                    "data": [],
                });
                //ajax call dt

                var params = { HeaderID: row.HeaderID, SONumber: row.SONumber };
                Table.LogTable(params);
                $("#mdlFeedbackLog").modal('show');
            });

            $("#btnFeedbackReturn").unbind().click(function () {
                $("#mdlRequestDetail").modal('show');
            });
            //end

            $("#iTrxDetail").val(row.ID);
            $("#iEffectiveDate").val(Common.Format.ConvertJSONDateTime(row.EffectiveDate));
            $("#iSONumber").val(row.SONumber);
            $(".fileUpload").show();
            
            $("#iAccrueAmount").val(row.AccrueAmount.toFixed(2));
            $("#iMonthlyAmount").val(row.AmountPerPeriode.toFixed(2));

            $(".AccrueAmount").show();
            $(".MonthlyAmount").show();

            $('#iEffectiveDate').datepicker("disable");
            //$('#iEffectiveDate').prop('disable', true);
            $('#iAccrueAmount').prop('readonly', true);
            $('#iMonthlyAmount').prop('readonly', true);
            $(".uploadFile").hide();
            $("#btnTrxSaveDetail").hide();
            $("#btnTrxResetDetail").hide();

            CreateType = "edit";
            newRequestSeq = "edit";

            var fileName = row.FileName.split(',');
            $("#fileUploaded").html("");
            $("#fileUploaded").append("<ul>");
            var no = 0;
            for (var i = 0; i < fileName.length; i++) {
                no = no + 1;
                $("#fileUploaded").append("<li>" + (no) + " <a href='/ReactiveAccrue/downloadFile?fileName=" + fileName[i] + "'>" + fileName[i] + "</a></li>");
            }
            $("#fileUploaded").append("</ul>");
            $("#mdlRequestDetail").modal('show');
        });

        ////new request detail edit
        $("#tblRequestDetail tbody").on("click", ".editRow", function (e) {
            //alert('iseng');
            $("#btnFeedbackLog").hide();
            if (~HeaderStatusRequest.indexOf('FEEDBACK') || ~HeaderStatusRequest.indexOf('RESUBMITTED') || ~HeaderStatusRequest.indexOf('FINISHED')) {
                $("#btnFeedbackLog").show();
            }


            //$('#iAccrueAmount').on('input', function () {
            //    alert('aa');
            //    var c = this.selectionStart,
            //        r = /[^a-z0-9]/gi,
            //        v = $(this).val();
            //    if (r.test(v)) {
            //        $(this).val(v.replace(r, ''));
            //        c--;
            //    }
            //    this.setSelectionRange(c, c);
            //});


            var table = $(id).DataTable();
            var row = table.row($(this).parents('tr')).data();


            var existFile;
            if (isEditMode == 1) {
                tempFlag = 1;
                //editDetailIdx = row.ViewIdx;
                } 
            //else {
            //    editDetailIdx = row.RowIndex;
            //}

            editDetailIdx = row.ViewIdx;

            CreateType = "edit";
            newRequestSeq = "edit";

            console.log('select detail row', row)

            //alert('CreateType = ' + CreateType);
            //alert('isEditMode = ' + isEditMode);
            //alert('editDetailIdx = '+ editDetailIdx);

            //ajax feedback
            $("#btnFeedbackLog").unbind().click(function () {
                feedbackLog = [];
                $("#tblFeedbackLog").dataTable({
                    "filter": false,
                    "destroy": true,
                    "data": [],
                });
                //ajax call dt

                var params = { HeaderID: row.HeaderID, SONumber: row.SONumber };
                Table.LogTable(params);
                $("#mdlFeedbackLog").modal('show');
            });

            $("#btnFeedbackReturn").unbind().click(function () {
                $("#mdlRequestDetail").modal('show');
            });
            //end

            $("#iTrxDetail").val(row.ID);
            $("#iEffectiveDate").val(Common.Format.ConvertJSONDateTime(row.EffectiveDate));
            $("#iSONumber").val(row.SONumber);
            $(".fileUpload").show();

            $("#iAccrueAmount").val(parseFloat(row.AccrueAmount.replace(/,/g, "")).toFixed(2));
            $("#iMonthlyAmount").val(parseFloat(row.AmountPerPeriode.replace(/,/g, "")).toFixed(2));

            if (isEditMode == 1) {
                //$("#iAccrueAmount").val(row.AccrueAmount);
                //$("#iMonthlyAmount").val(row.AmountPerPeriode);

                $('#iEffectiveDate').datepicker("disable");
                $('#iAccrueAmount').prop('readonly', true);
                $('#iMonthlyAmount').prop('readonly', true);
            } else {
                //$("#iAccrueAmount").val(parseFloat(row.AccrueAmount.replace(/,/g, "")).toFixed(2));
                //$("#iMonthlyAmount").val(parseFloat(row.AmountPerPeriode.replace(/,/g, "")).toFixed(2));
            }
            
            $(".AccrueAmount").show();
            $(".MonthlyAmount").show();

            $("#sRFIDate").css('visibility', 'hidden');
            if ((ActLabel == "SA_FEED_DIV_ACC" || ActLabel == "SA_FEED_DEPT_ACC" || ActLabel == "")) {
                $("#btnTrxSaveDetail").show();
                $(".uploadFile").show();
                $('#iEffectiveDate').datepicker("enable");
                $('#iAccrueAmount').prop('readonly', false);
                $('#iMonthlyAmount').prop('readonly', false);
            } else if (ActLabel != "SA_FEED_DIV_ACC") {
                $("#iRemarks").prop("disabled", true);
                $(".uploadFile").hide();
                $("#btnTrxSaveDetail").hide();
                $("#btnTrxResetDetail").hide();
                $('#iEffectiveDate').datepicker("disable");
                $('#iAccrueAmount').prop('readonly', true);
                $('#iMonthlyAmount').prop('readonly', true);
            }


            var fileName = row.FileName.split(',');
            $("#fileUploaded").html("");
            $("#fileUploaded").append("<ul>");
            var no = 0;
            for (var i = 0; i < fileName.length; i++) {
                no = no + 1;
                $("#fileUploaded").append("<li>" + (no) + " <a href='/ReactiveAccrue/downloadFile?fileName=" + fileName[i] + "'>" + fileName[i] + "</a></li>");
            }
            $("#fileUploaded").append("</ul>");
            $("#mdlRequestDetail").modal('show');
        });

        var Colums = $(id).DataTable();
    },

    /* load data so number list available for request*/
    LoadSonumbList: function () {

        var id = "#tblSonumbList";

        RequestType = $('input[name="statusDetail"]:checked').val();
        //alert(RequestType);
        $(".loadSonumb").fadeIn(100);
        $(id + " tbody").hide();
        var l = Ladda.create(document.querySelector("#loadSonumb"));
        var l2 = Ladda.create(document.querySelector("#btSearchRequestDetail"));

        l.start();
        l2.start();
        var tblHeader = $(id).DataTable({
            "destroy": true,
            "deferRender": false,
            "proccessing": false,
            "serverSide": true,
            "language": {
                "emptyTable": "No data available in table"
            },
            "ajax": {
                "url": "/api/reactive-accrue/trx/sonumb-list", //Sonumb List

                "type": "POST",
                "datatype": "json",
                "data": paramSoNumbList,
            },
            buttons: [
                { extend: 'copy', className: 'btn red btn-outline', exportOptions: { columns: ':visible' }, text: '<i class="fa fa-copy" title="Copy"></i>', titleAttr: 'Copy' },
                {
                    text: '<i class="fa fa-file-excel-o"></i>', titleAttr: 'Export to Excel', className: 'btn yellow btn-outline', action: function (e, dt, node, config) {
                        var l = Ladda.create(document.querySelector(".yellow"));
                        l.start();
                        Table.ExportSonumbList();
                        l.stop();
                    }
                },
            ],
            "dom": "<'row' <'col-md-12'B>><'row'<'col-md-6 col-sm-12'l><'col-md-6 col-sm-12'f>r><'table-scrollable't><'row'<'col-md-5 col-sm-12'i><'col-md-7 col-sm-12'p>>",
            "filter": false,
            "lengthMenu": [[5, 10, 25, 50], ['5', '10', '25', '50']],
            "destroy": true,
            "order": [[0, 'asc']],
            "columns": [
                { data: "ViewIdx" },
                {
                    data: "ViewIdx", render: function (i, e, data) {
                        return "<label class='mt-checkbox mt-checkbox-single mt-checkbox-outline lb_" + data.ViewIdx + "' disabled><input type='checkbox' class='checkboxes cb_" + data.ViewIdx + "'/><span></span></label>";
                    }
                },
                { data: "SONumber" },
                { data: "OriginRequestNumber" },
                { data: "SiteID" },
                { data: "SiteName" },
                { data: "RegionName" },
                {
                    data: "RFIDone", render: function (data) {
                        return Common.Format.ConvertJSONDateTime(data);
                    }
                },//7
                { data: "CustomerID" },
                { data: "CompanyID" },
                { data: "Product" },
                { data: "RegionID" },
                //{ data: "ViewIdx" },
            ],
            "columnDefs": [
                { "targets": [0, 7, 8, 9, 10, 11], "visible": false },
                { "targets": "_all", "class": "text-center" }
            ],
            "fnDrawCallback": function () {
                //alert(isChangedReqType);
                if (isChangedReqType == 0) {
                    Control.SelectData();
                } else {
                    $('input:checkbox').each(function () {
                        if (this.checked) {
                            $(this).attr('checked', false);
                        }
                    });
                    isChangedReqType = 0;
                }
                //Control.SelectData();
                l.stop();
                l2.stop();
                $(".loadSonumb").fadeOut(100);
                $(id + " tbody").fadeIn(1000);
            },
            "order": [],
            //"scrollY": 300,
            //"scrollX": true, /* Enable horizontal scroll to allow fixed columns */
            //"scrollCollapse": true,
            //"fixedColumns": {
            //    leftColumns: 3  /* Set the 2 most left columns as fixed columns */
            //},
            "createdRow": function (row, data, index) {
                /* Add Unique CSS Class to row as identifier in the cloned table */
                var id = $(row).attr("id");
                $(row).addClass(id);
            },
        });
    },
    /* export header request to excel */
    ExportHeader: function () {
        window.location.href = "/ReactiveAccrue/exportRequestHeader?" + $.param(paramHeader);
    },
    /* export detail request to excel */
    ExportDetail: function () {
        if (HeaderID != null && HeaderID != "") {
            window.location.href = "/ReactiveAccrue/exportRequestDetail?&HeaderID=" + HeaderID + "&RequestNumber=" + RequestNumber;
        }
    },
    /* Eport so number ready to submit request to excel */
    ExportSonumbList: function () {
        window.location.href = "/ReactiveAccrue/exportSonumbList?" + $.param(paramSoNumbList);
    },
    LogTable: function (params) {
        $("#tblFeedbackLog").DataTable({
            "deferRender": false,
            "proccessing": false,
            "serverSide": true,
            "language": {
                "emptyTable": "No data available in table"
            },
            "ajax": {
                url: "/api/reactive-accrue/helper/get-feedback-log",
                "type": "POST",
                "datatype": "json",
                "data": params,
            },
            buttons: [
                //{ extend: 'copy', className: 'btn red btn-outline', exportOptions: { columns: ':visible' }, text: '<i class="fa fa-copy" title="Copy"></i>', titleAttr: 'Copy' },
                //{
                //    text: '<i class="fa fa-file-excel-o"></i>', titleAttr: 'Export to Excel', className: 'btn yellow btn-outline', action: function (e, dt, node, config) {
                //        var l = Ladda.create(document.querySelector(".yellow"));
                //        l.start();
                //        Table.ExportHeader()
                //        l.stop();
                //    }
                //},
            ],
            "dom": "<'row' <'col-md-12'B>><'row'<'col-md-6 col-sm-12'l><'col-md-6 col-sm-12'f>r><'table-scrollable't><'row'<'col-md-5 col-sm-12'i><'col-md-7 col-sm-12'p>>",
            "filter": false,
            "order": false,
            "lengthMenu": [[5, 10, 25, 50], ['5', '10', '25', '50']],
            "destroy": true,
            "columns": [
                {
                    data: "CreatedDate", render: function (data) {
                        return Common.Format.ConvertJSONDateTimeCompleteCustom(data);
                    }
                },
                {
                    data: "EffectiveDate", render: function (data) {
                        return Common.Format.ConvertJSONDateTime(data);
                    }
                },
                {
                    data: "AmountPerPeriode", render: function (data) {
                        return Common.Format.CommaSeparationCustomDecimalPoint(data, 2);
                    }
                },
                {
                    data: "AccrueAmount", render: function (data) {
                        return Common.Format.CommaSeparationCustomDecimalPoint(data, 2);
                    }
                },
                {
                    data: null, render: function (val, type, full) {
                        return Helper.RenderLink(val, full);
                    }
                }
            ],
            "columnDefs": [
                { "targets": "_all", "class": "text-center" }
            ],
            "fnDrawCallback": function () {
                //l.stop();
                //l2.stop();
                //$(".loadHeader").fadeOut(100);
                //$(id + " tbody").fadeIn(1500);
            },
        });
    },

}

var Helper = {
    RenderLink: function (val, full) {
        var fileName = full.FileName.split(',');
        //alert(fileName);
        var link = "<ul>";
        for (var i = 0; i < fileName.length; i++) {
            link += "<li>" + " <a href='/ReactiveAccrue/downloadFile?fileName=" + fileName[i] + "'>" + fileName[i] + "</a></li>";
        }
        link += "</ul>";
        return link;
    },
}

var dateFormat = function () {
    var token = /d{1,4}|m{1,4}|yy(?:yy)?|([HhMsTt])\1?|[LloSZ]|"[^"]*"|'[^']*'/g,
        timezone = /\b(?:[PMCEA][SDP]T|(?:Pacific|Mountain|Central|Eastern|Atlantic) (?:Standard|Daylight|Prevailing) Time|(?:GMT|UTC)(?:[-+]\d{4})?)\b/g,
        timezoneClip = /[^-+\dA-Z]/g,
        pad = function (val, len) {
            val = String(val);
            len = len || 2;
            while (val.length < len) val = "0" + val;
            return val;
        };

    // Regexes and supporting functions are cached through closure
    return function (date, mask, utc) {
        var dF = dateFormat;

        // You can't provide utc if you skip other args (use the "UTC:" mask prefix)
        if (arguments.length == 1 && Object.prototype.toString.call(date) == "[object String]" && !/\d/.test(date)) {
            mask = date;
            date = undefined;
        }

        // Passing date through Date applies Date.parse, if necessary
        date = date ? new Date(date) : new Date;
        if (isNaN(date)) throw SyntaxError("invalid date");

        mask = String(dF.masks[mask] || mask || dF.masks["default"]);

        // Allow setting the utc argument via the mask
        if (mask.slice(0, 4) == "UTC:") {
            mask = mask.slice(4);
            utc = true;
        }

        var _ = utc ? "getUTC" : "get",
            d = date[_ + "Date"](),
            D = date[_ + "Day"](),
            m = date[_ + "Month"](),
            y = date[_ + "FullYear"](),
            H = date[_ + "Hours"](),
            M = date[_ + "Minutes"](),
            s = date[_ + "Seconds"](),
            L = date[_ + "Milliseconds"](),
            o = utc ? 0 : date.getTimezoneOffset(),
            flags = {
                d: d,
                dd: pad(d),
                ddd: dF.i18n.dayNames[D],
                dddd: dF.i18n.dayNames[D + 7],
                m: m + 1,
                mm: pad(m + 1),
                mmm: dF.i18n.monthNames[m],
                mmmm: dF.i18n.monthNames[m + 12],
                yy: String(y).slice(2),
                yyyy: y,
                h: H % 12 || 12,
                hh: pad(H % 12 || 12),
                H: H,
                HH: pad(H),
                M: M,
                MM: pad(M),
                s: s,
                ss: pad(s),
                l: pad(L, 3),
                L: pad(L > 99 ? Math.round(L / 10) : L),
                t: H < 12 ? "a" : "p",
                tt: H < 12 ? "am" : "pm",
                T: H < 12 ? "A" : "P",
                TT: H < 12 ? "AM" : "PM",
                Z: utc ? "UTC" : (String(date).match(timezone) || [""]).pop().replace(timezoneClip, ""),
                o: (o > 0 ? "-" : "+") + pad(Math.floor(Math.abs(o) / 60) * 100 + Math.abs(o) % 60, 4),
                S: ["th", "st", "nd", "rd"][d % 10 > 3 ? 0 : (d % 100 - d % 10 != 10) * d % 10]
            };

        return mask.replace(token, function ($0) {
            return $0 in flags ? flags[$0] : $0.slice(1, $0.length - 1);
        });
    };
}();

// Some common format strings
dateFormat.masks = {
    "default": "ddd mmm dd yyyy HH:MM:ss",
    shortDate: "m/d/yy",
    mediumDate: "mmm d, yyyy",
    longDate: "mmmm d, yyyy",
    fullDate: "dddd, mmmm d, yyyy",
    shortTime: "h:MM TT",
    mediumTime: "h:MM:ss TT",
    longTime: "h:MM:ss TT Z",
    isoDate: "yyyy-mm-dd",
    isoTime: "HH:MM:ss",
    isoDateTime: "yyyy-mm-dd'T'HH:MM:ss",
    isoUtcDateTime: "UTC:yyyy-mm-dd'T'HH:MM:ss'Z'"
};

// Internationalization strings
dateFormat.i18n = {
    dayNames: [
        "Sun", "Mon", "Tue", "Wed", "Thu", "Fri", "Sat",
        "Sunday", "Monday", "Tuesday", "Wednesday", "Thursday", "Friday", "Saturday"
    ],
    monthNames: [
        "Jan", "Feb", "Mar", "Apr", "May", "Jun", "Jul", "Aug", "Sep", "Oct", "Nov", "Dec",
        "January", "February", "March", "April", "May", "June", "July", "August", "September", "October", "November", "December"
    ]
};

// For convenience...
Date.prototype.format = function (mask, utc) {
    return dateFormat(this, mask, utc);
};



var Helper = {
    DateTime: {
        initDatePicker: function (inputId, monthFieldId, yearFieldId, displayFieldId) {
            $('#' + inputId).datepicker({
                language: 'id',
                format: 'dd-mm-yyyy',
                autoclose: true,
                todayHighlight: true
            }).on('changeDate', function (e) {
                const selectedDate = e.date;
                const day = selectedDate.getDate();
                const month = selectedDate.getMonth(); // 0–11
                const year = selectedDate.getFullYear();

                const monthFormatted = selectedDate.toLocaleString('id-ID', { month: 'short' }).toUpperCase();
                const formattedDate = `${day.toString().padStart(2, '0')}-${monthFormatted}-${year}`;

                $('#' + monthFieldId).val(month + 1);
                $('#' + yearFieldId).val(year);
                $('#' + displayFieldId).val(formattedDate);
            });
        }
    }
};