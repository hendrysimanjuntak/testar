var selectedRowIds = [];

var SONumberList = [];
var AllPreviewList = [];
var ValidPreviewList = [];
var InvalidPreviewList = [];
var s = Spinner.Create("#btnSearch");
var tblBAPSReceiveFTTH;

$(function () {
    OnChange.Init();
    TableBAPSReceiveFTTH.Init();
    ButtonOnClick.Init();
    DDL.Init();
});

var OnChange = {
    Init: function () {
        OnChange.RASubmitDate();
        OnChange.InvoicePeriod();
        OnChange.Checklist();
        OnChange.Reject();
        OnChange.Parsley();
    },
    RASubmitDate: function () {
        const formatDayMonthYear = (date) => {
            const day = String(date.getDate()).padStart(2, '0');
            const monthNames = ["Jan", "Feb", "Mar", "Apr", "May", "Jun",
                "Jul", "Aug", "Sep", "Oct", "Nov", "Dec"];
            const month = monthNames[date.getMonth()];
            const year = date.getFullYear();
            return `${day}-${month}-${year}`;
        };

        const today = new Date();
        const startDate = new Date();
        startDate.setDate(today.getDate() - 30);

        $("#fStartRASubmitDate").val(formatDayMonthYear(startDate));
        $("#fEndRASubmitDate").val(formatDayMonthYear(today));

        $("#fStartRASubmitDate, #fEndRASubmitDate").datepicker({
            format: "dd-M-yyyy",
            autoclose: true
        });

        $('#fStartRASubmitDate, #fEndRASubmitDate').on('change', function () {
            validateDateRange($('#fStartRASubmitDate'), $('#fEndRASubmitDate'));
        });
    },
    InvoicePeriod: function () {
        $("#fStartInvoicePeriod, #fEndInvoicePeriod").datepicker({
            format: "dd-M-yyyy",
            autoclose: true
        });
        $('#fStartInvoicePeriod, #fEndInvoicePeriod').on('change', function () {
            var invoiceStartDate = new Date($("#fStartInvoicePeriod").val());
            var invoiceEndDate = new Date($("#fEndInvoicePeriod").val());
            if (invoiceStartDate > invoiceEndDate) {
                Swal.fire({
                    icon: 'warning',
                    title: 'Invalid range date',
                    text: 'End Date must not be less than the Start Date.'
                });
                $("#fStartInvoicePeriod").val("");
                return false;
            }
        });
    },
    Checklist: function () {
        $("#checkParent").off("change").on("change", function () {
            var isChecked = $(this).is(':checked');

            $('.checkboxes').prop('checked', isChecked);

            if (isChecked) {
                selectedRowIds = [];

                tblBAPSReceiveFTTH.rows().every(function () {
                    var rowData = this.data();
                    var rowId = String(rowData.id);
                    if (rowId && !selectedRowIds.includes(rowId)) {
                        selectedRowIds.push(rowId);
                    }
                });
            } else {
                selectedRowIds = [];
            }
        });

        $("#tblBAPSReceiveFTTH").off('change', '.checkboxes').on('change', '.checkboxes', function () {
            var rowId = $(this).val();

            if ($(this).is(':checked')) {
                if (!selectedRowIds.includes(rowId)) {
                    selectedRowIds.push(rowId);
                }
            } else {
                var index = selectedRowIds.indexOf(rowId);
                if (index > -1) {
                    selectedRowIds.splice(index, 1);
                }
            }

            updateCheckParent();
        });
    },
    Reject: function () {
        $('#fRejectType').on('change', function () {
            const selectedId = $(this).val();

            if ($(this).val()) {
                $(this).removeClass('is-invalid');
                $('#rejectTypeError').addClass('d-none');
            }

            if (!selectedId) {
                $('#fEmailRecipient').val('');
                $('#fEmailCC').val('');

                $("#fCategory").empty();
                $("#fCategory").append("<option value=''>Select Category</option>");
                if ($("#fCategory").hasClass("select2-hidden-accessible")) {
                    $("#fCategory").select2('destroy');
                }
                $("#fCategory").select2({
                    placeholder: "Select Category",
                    dropdownParent: $('#modalReject')
                });
                return;
            }

            const selectedRejectType = RejectSO.rejectTypeData.find(item => item.id == selectedId);

            if (selectedRejectType) {
                $('#fEmailRecipient').val(selectedRejectType.recipient || '');
                $('#fEmailCC').val(selectedRejectType.cc || '');

                const filteredCategories = RejectSO.categoryData.filter(
                    cat => cat.mstPICATypeID == selectedId
                );

                $("#fCategory").empty();
                $("#fCategory").append("<option value=''>Select Category</option>");
                filteredCategories.forEach(({ id, description }) => {
                    $("#fCategory").append(`<option value="${id}">${description}</option>`);
                });

                if ($("#fCategory").hasClass("select2-hidden-accessible")) {
                    $("#fCategory").select2('destroy');
                }
                $("#fCategory").select2({
                    placeholder: "Select Category",
                    dropdownParent: $('#modalReject'),
                    width: '100%'
                });
            }
        });

        $('#fCategory').on('change', function () {
            if ($(this).val()) {
                $(this).removeClass('is-invalid');
                $('#categoryError').addClass('d-none');
            }
        });

        $('#fRemarks').on('input', function () {
            if ($(this).val().trim()) {
                $(this).removeClass('is-invalid');
                $('#remarksError').addClass('d-none');
            }
        });
    },
    Parsley: function () {
        $("#fCompanyID").on("change", function () {
            if ($(this).val()) {
                $("#companyIDError").remove();
            }
        })
        $("#fCustomerID").on("change", function () {
            if ($(this).val()) {
                $("#customerIDError").remove();
            }
        })
        $("#fSourceData").on("change", function () {
            if ($(this).val()) {
                $("#sourceDataError").remove();
            }
        })
    }
}

var ButtonOnClick = {
    Init: function () {
        ButtonOnClick.Reset();
        ButtonOnClick.Search();
        ButtonOnClick.Receive();
        ButtonOnClick.Reject();
        ButtonOnClick.History();
        ButtonOnClick.Detail();
        ButtonOnClick.Document();
        ButtonOnClick.ExportExcel();
    },
    Reset: function () {
        $("#btnReset").off("click").on("click", function () {
            $("[id^='f']").not("#fStartRASubmitDate, #fEndRASubmitDate").each(function () {
                if ($(this).is('select')) {
                    $(this).val('').trigger('change');
                } else if ($(this).is(':checkbox') || $(this).is(':radio')) {
                    $(this).prop("checked", false);
                } else {
                    $(this).val("");
                }
            });
            selectedRowIds = [];
            TableBAPSReceiveFTTH.Init();
        })
    },
    Search: function () {
        $("#btnSearch").off("click").on("click", function () {
            //const companyID = $("#fCompanyID").val();
            //const customerID = $("#fCustomerID").val();
            //const sourceData = $("#fSourceData").val();
            //const startDate = $("#fStartRASubmitDate").val();
            //const endDate = $("#fEndRASubmitDate").val();

            //if ((startDate && !endDate) || (!startDate && endDate)) {
            //    Swal.fire({
            //        icon: "warning",
            //        title: "Invalid Invoice Date Range",
            //        text: "Start date and end date must both be filled or both left empty."
            //    });
            //    return;
            //}

            //const validations = [
            //    { value: companyID, validator: ValidationSearch.Company },
            //    { value: customerID, validator: ValidationSearch.Customer },
            //    { value: sourceData, validator: ValidationSearch.SourceData }
            //];

            //const invalidFields = validations.filter(v => !v.value);

            //if (invalidFields.length > 0) {
            //    invalidFields.forEach(field => field.validator());
            //    return;
            //}

            selectedRowIds = [];
            $('#checkParent').prop('checked', false);
            s.start();
            TableBAPSReceiveFTTH.Load();
        })
    },
    Receive: function () {
        $("#btnReceive").off("click").on("click", async function () {
            const btn = Spinner.Create("#btnReceive");
            if (selectedRowIds.length === 0) {
                Swal.fire({
                    icon: 'warning',
                    title: 'No Data Selected',
                    text: 'Please select at least one row!'
                });
                return;
            }

            const confirmResult = await Swal.fire({
                title: "Are you sure want to receive?",
                text: "You will not be able to undo this process",
                icon: "warning",
                showCancelButton: true,
                cancelButtonText: "Cancel",
                confirmButtonText: "Yes",
                customClass: {
                    confirmButton: 'btn btn-primary',
                    cancelButton: 'btn btn-outline-secondary'
                },
                reverseButtons: true
            });

            if (!confirmResult.isConfirmed) return;

            btn.start();
            await new Promise(resolve => setTimeout(resolve, 100));

            var receiveData = {
                trxFTTHReconHeaderID: selectedRowIds,
                IsReceive: true,
                mstPICATypeID: null,
                mstPICADetailID: null,
                Remarks: null
            };

            try {
                await ReceiveSO.Save(receiveData);
            } finally {
                btn.stop();
            }
        });
    },
    Reject: function () {
        $("#btnReject").off("click").on("click", function () {
            if (selectedRowIds.length === 0) {
                Swal.fire({
                    icon: 'warning',
                    title: 'No Data Selected',
                    text: 'Please select at least one row!'
                });
                return;
            }

            $('#formReject')[0].reset();
            $("#fRejectType").val("").trigger("change");
            $('#fRejectType').removeClass('is-invalid');
            $("#fCategory").val("").trigger("change");
            $('#fCategory').removeClass('is-invalid');
            $("#fRemarks").val("");
            $('#fRemarks').removeClass('is-invalid');

            $('#modalReject').modal('show');
        });

        $("#btnSaveReject").off("click").on("click", async function () {
            const btn = Spinner.Create("#btnSaveReject");
            var isValid = true;

            if (!$('#fRejectType').val()) {
                $('#fRejectType').addClass('is-invalid');
                $('#rejectTypeError').removeClass('d-none');
                isValid = false;
            } else {
                $('#fRejectType').removeClass('is-invalid');
                $('#rejectTypeError').addClass('d-none');
            }

            if (!$('#fCategory').val()) {
                $('#fCategory').addClass('is-invalid');
                $('#categoryError').removeClass('d-none');
                isValid = false;
            } else {
                $('#fCategory').removeClass('is-invalid');
                $('#categoryError').addClass('d-none');
            }

            if (!$('#fRemarks').val().trim()) {
                $('#fRemarks').addClass('is-invalid');
                $('#remarksError').removeClass('d-none');
                isValid = false;
            } else {
                $('#fRemarks').removeClass('is-invalid');
                $('#remarksError').addClass('d-none');
            }

            if (!isValid) {
                return;
            }

            const confirmResult = await Swal.fire({
                title: "Are you sure want to reject?",
                text: "You will not be able to undo this process",
                icon: "warning",
                showCancelButton: true,
                cancelButtonText: "Cancel",
                confirmButtonText: "Yes",
                customClass: {
                    confirmButton: 'btn btn-primary',
                    cancelButton: 'btn btn-outline-secondary'
                },
                reverseButtons: true
            });

            if (!confirmResult.isConfirmed) return;
            btn.start();

            var headerID = $(".checkboxes:checked").map(function () {
                return $(this).data("id");
            }).get();

            var rejectData = {
                trxFTTHReconHeaderID: selectedRowIds,
                IsReceive: false,
                mstPICATypeID: $('#fRejectType').val(),
                mstPICADetailID: $('#fCategory').val(),
                Remarks: $('#fRemarks').val()
            };

            await RejectSO.Save(rejectData);
            btn.stop();
        });
    },
    History: function () {
        $("#btnHistory").off("click").on("click", function () {
            window.location.href = "/Finance/ARD/BAPSReceiveFTTH/History";
        });
    },
    Detail: function () {
        $('#tblBAPSReceiveFTTH tbody').off("click", ".btnDetail").on("click", ".btnDetail", async function () {
            const table = $("#tblBAPSReceiveFTTH").DataTable();
            const data = table.row($(this).closest("tr")).data();
            TableDetail.Load(data.id);

            $("#modalDetail").modal("show");
        });
    },
    Document: function () {
        $('#tblBAPSReceiveFTTH tbody').off("click", ".btnDocument").on("click", ".btnDocument", function () {
            let table = $('#tblBAPSReceiveFTTH').DataTable();
            let rowData = table.row($(this).closest('tr')).data();
            var filePath = rowData.filePath;
            openUrl(window.location.origin, filePath, true);
        });
    },
    ExportExcel: function () {
        $("#btnExportDocNumber").off("click").on("click", function () {
            const params = {
                CompanyID: $("#fCompanyID").val(),
                CustomerID: $("#fCustomerID").val(),
                SourceDataID: $("#fSourceData").val() || null,
                StartRASubmitDate: $("#fStartRASubmitDate").val(),
                EndRASubmitDate: $("#fEndRASubmitDate").val(),
                DocumentNumber: $("#fDocumentNumber").val(),
                StartInvoicePeriod: $("#fStartInvoicePeriod").val(),
                EndInvoicePeriod: $("#fEndInvoicePeriod").val(),
                IsSONumb: false
            };
            window.open(`/Finance/ARD/BAPSReceiveFTTH/ExportExcel?params=${btoa(JSON.stringify(params))}`, "_blank");
        });
        $("#btnExportSONumb").off("click").on("click", function () {
            const params = {
                CompanyID: $("#fCompanyID").val(),
                CustomerID: $("#fCustomerID").val(),
                SourceDataID: $("#fSourceData").val() || null,
                StartRASubmitDate: $("#fStartRASubmitDate").val(),
                EndRASubmitDate: $("#fEndRASubmitDate").val(),
                DocumentNumber: $("#fDocumentNumber").val(),
                StartInvoicePeriod: $("#fStartInvoicePeriod").val(),
                EndInvoicePeriod: $("#fEndInvoicePeriod").val(),
                IsSONumb: true
            };
            window.open(`/Finance/ARD/BAPSReceiveFTTH/ExportExcel?params=${btoa(JSON.stringify(params))}`, "_blank");
        });
    }
}

var TableBAPSReceiveFTTH = {
    Init: function () {
        $("#tblBAPSReceiveFTTH").DataTable({
            "scrollX": true,
            "destroy": true,
            "filter": true,
            "order": false,
            "data": [],
            "fixedColumns": {
                leftColumns: 3
            },
            "language": {
                "emptyTable": "No data available. Please fill in the criteria and click the search button to begin."
            },
            "buttons": [
                {
                    text: '<i class="bx bx-spreadsheet"></i> Excel',
                    titleAttr: 'Export to Excel',
                    className: 'btn btn-success',
                    action: function (e, dt, node, config) {
                        TableBAPSReceiveFTTH.ExportExcel();
                    }
                }
            ],
            "dom": "<'row'<'col-md-6 col-sm-12'l><'col-md-6 col-sm-12 text-end'<'d-flex flex-column align-items-end'<'dt-buttons-wrap mb-2'B><f>>>>" +
                "r<'table-scrollable't>" +
                "<'row'<'col-md-5 col-sm-12'i><'col-md-7 col-sm-12 text-end'p>>"
        })
    },
    lastScrollPos: 0,
    Load: async function () {
        const apiResponse = await API.GetGrid();
        const dataList = apiResponse.data.filter(x => x.isReceive === null) || [];

        tblBAPSReceiveFTTH = $("#tblBAPSReceiveFTTH").DataTable({
            "scrollX": true,
            "orderCellsTop": true,
            "deferRender": true,
            "processing": true,
            "serverSide": false,
            "paging": true,
            "filter": true,
            "fixedColumns": {
                leftColumns: 3
            },
            "language": {
                "emptyTable": ""
            },
            "lengthMenu": [[10, 50, 100], ['10', '50', '100']],
            "destroy": true,
            "data": dataList,
            "buttons": [
                {
                    text: '<i class="bx bx-spreadsheet"></i> Excel',
                    titleAttr: 'Export to Excel',
                    className: 'btn btn-success',
                    action: function (e, dt, node, config) {
                        TableBAPSReceiveFTTH.ExportExcel();
                    }
                }
            ],
            "columns": [
                {
                    data: null,
                    orderable: false,
                    render: function (data, type, full, meta) {
                        if (full.errorMessage && full.errorMessage.trim() !== "") {
                            return "";
                        }
                        return `<input type="checkbox" class="form-check-input checkboxes" value="${full.id}">`;
                    }
                },
                {
                    data: null,
                    orderable: false,
                    render: function (data, type, full) {
                        var strReturn = '<div class="d-flex justify-content-center gap-2">';
                        strReturn += `<button class="btn btn-sm btn-primary btnDetail" data-id="${full.id}" title="Detail" style="padding:2px 6px; font-size:12px; border-radius:4px;">
                                            <i class="bx bx-show"></i>
                                          </button>`;
                        strReturn += `<button class="btn btn-sm btn-primary btnDocument" data-id="${full.id}" title="Document" style="padding:2px 6px; font-size:12px; border-radius:4px;">
                                            <i class="bx bx-file"></i>
                                          </button>`;
                        strReturn += `</div>`
                        return strReturn;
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
                { 'targets': [0, 1, 2, 3, 4, 5, 6, 7, 8, 9, 10], 'className': 'dt-center', 'visible': true },
                { targets: [0, 1, 2], orderable: false }
            ],
            "dom": "<'row'<'col-md-6 col-sm-12'l><'col-md-6 col-sm-12 text-end'<'d-flex flex-column align-items-end'<'dt-buttons-wrap mb-2'B><f>>>>" +
                "r<'table-scrollable't>" +
                "<'row'<'col-md-5 col-sm-12'i><'col-md-7 col-sm-12 text-end'p>>",
            "fnPreDrawCallback": function () {
                TableBAPSReceiveFTTH.lastScrollPos = $(window).scrollTop();
            },
            "fnDrawCallback": function (settings) {
                $('.checkboxes').each(function () {
                    var rowId = $(this).val();
                    if (selectedRowIds.includes(rowId)) {
                        $(this).prop('checked', true);
                    }
                });
                updateCheckParent();
                if (settings.iDraw > 1) {
                    setTimeout(function () {
                        $(window).scrollTop(TableBAPSReceiveFTTH.lastScrollPos);
                    }, 0);
                }
                if (settings.fnRecordsDisplay() === 0) {
                    $('#tblBAPSReceiveFTTH tbody').html(`
                    <tr>
                        <td colspan="${settings.aoColumns.length}" 
                            class="custom-empty">
                            Data not exist.
                        </td>
                    </tr>
                `);
                }
            },
            "initComplete": function (settings, json) {
                setTimeout(function () {
                    $("#tblBAPSReceiveFTTH")[0].scrollIntoView({
                        behavior: "smooth",
                        block: "start"
                    });
                }, 100);
            },
            "order": []
        });
        s.stop();
    },
    ExportExcel: function () {
        $("#modalExport").modal("show");
    }
}

var DDL = {
    Init: async function () {
        await DDL.SourceData();
        await DDL.RejectType();
        await DDL.Category();
    },
    SourceData: async function () {
        try {
            const apiResponse = await API.GetSourceDataList();
            $("#fSourceData").append("<option></option>");
            apiResponse.data.forEach(({ id, sourceData }) => {
                $("#fSourceData").append(`<option value="${id}">${sourceData}</option>`);
            });
            $("#fSourceData").select2({ placeholder: "Select Source Data", width: '100%' });
        } catch (e) { }
    },
    RejectType: async function () {
        try {
            const apiResponse = await API.GetRejectTypeList();
            RejectSO.rejectTypeData = apiResponse.data;
            $("#fRejectType").append("<option></option>");
            apiResponse.data.filter(x => x.id >= 3 && x.id <= 7).forEach(({ id, description }) => {
                $("#fRejectType").append(`<option value="${id}">${description}</option>`);
            });
            $("#fRejectType").select2({
                dropdownParent: $("#modalReject"),
                placeholder: "Select Reject Type",
                width: '100%'
            });
        } catch (e) { }
    },
    Category: async function () {
        try {
            const apiResponse = await API.GetCategoryList();
            RejectSO.categoryData = apiResponse.data;
            $("#fCategory").append("<option></option>");
            apiResponse.data.forEach(({ id, description }) => {
                $("#fCategory").append(`<option value="${id}">${description}</option>`);
            });
            $("#fCategory").select2({
                dropdownParent: $("#modalReject"),
                placeholder: "Select Category",
                width: '100%'
            });
        } catch (e) { }
    }
}

var API = {
    GetSourceDataList: async function () {
        try {
            const response = await apiCall("TBIGSYSDB01_TBGARSystem", "/mstSourceData");
            return response;
        } catch (error) {
            throw error.cause.errors[0];
        }
    },
    GetGrid: async function () {
        try {
            var params = {
                CompanyID: $("#fCompanyID").val(),
                CustomerID: $("#fCustomerID").val(),
                SourceDataID: $("#fSourceData").val() || null,
                StartRASubmitDate: $("#fStartRASubmitDate").val(),
                EndRASubmitDate: $("#fEndRASubmitDate").val(),
                DocumentNumber: $("#fDocumentNumber").val(),
                StartInvoicePeriod: $("#fStartInvoicePeriod").val(),
                EndInvoicePeriod: $("#fEndInvoicePeriod").val()
            };
            const response = await apiCall("ARD", "/BAPSReceiveFTTH/Grid", "POST", params);
            return response;
        } catch (error) {
            Common.Alert.Error(error.cause.errors[0] || error);
        }
    },
    GetDetail: async function (id) {
        try {
            debugger;
            var params = {
                ID: id
            };
            const response = await apiCall("ARD", "/BAPSReceiveFTTH/Detail", "POST", params);
            return response;
        } catch (error) {
            Common.Alert.Error(error.cause.errors[0] || error);
        }
    },
    GetRejectTypeList: async function () {
        try {
            const response = await apiCall("TBIGSYSDB01_TBGARSystem", "/mstPICAType");
            return response;
        } catch (error) {
            throw error.cause.errors[0];
        }
    },
    GetCategoryList: async function () {
        try {
            const response = await apiCall("TBIGSYSDB01_TBGARSystem", "/mstPICADetail");
            return response;
        } catch (error) {
            throw error.cause.errors[0];
        }
    },
    Submit: async function (data) {
        try {
            const response = await apiCall("ARD", "/BAPSReceiveFTTH/Submit", "POST", data);
            return response;
        } catch (error) {
            throw error.cause.errors[0];
        }
    }
}

var ReceiveSO = {
    Save: async function (data) {
        try {
            const response = await API.Submit(data);
            const message = response.message;
            const actionUrl = "/Finance/ARD/CreateInvoiceFTTH";

            let htmlMessage = `${message}`;

            if (actionUrl) {
                htmlMessage += `
                    <br/>
                    You can continue to<a href="${actionUrl}" class="fw-bold text-primary"> Create Invoice.</a>`;
            }

            Swal.fire({
                icon: "success",
                title: "Receive Successfully",
                html: htmlMessage,
                confirmButtonText: "OK"
            }).then(() => {
                TableBAPSReceiveFTTH.Load();
                selectedRowIds = [];
                $('#checkParent').prop('checked', false);
            });

        } catch (error) {
            Common.Alert.Error(error.message);
        } finally {
            s.stop();
        }
    }
}

var RejectSO = {
    Save: async function (data) {
        API.Submit(data).then(ResponseApi => {
            Swal.fire({
                icon: 'success',
                title: 'Reject Successfully',
                text: ResponseApi.message
            }).then(() => {
                btnSaveReject.stop();
                $('#modalReject').modal('hide');
                TableBAPSReceiveFTTH.Load();
                selectedRowIds = [];
                $('#checkParent').prop('checked', false);
            });
        }).catch(error => {
            Common.Alert.Error(error.message);
        });
    }
}

var TableDetail = {
    Load: async function (id) {
        const apiResponse = await API.GetDetail(id);
        const dataList = apiResponse.data || [];

        var tblDetail = $("#tblDetail").DataTable({
            "scrollX": true,
            "orderCellsTop": true,
            "deferRender": true,
            "processing": true,
            "serverSide": false,
            "paging": true,
            "filter": true,
            "language": {
                "emptyTable": ""
            },
            "lengthMenu": [[10, 50, 100], ['10', '50', '100']],
            "destroy": true,
            "data": dataList,
            "buttons": [],
            "columns": [
                {
                    data: "soNumber",
                    render: function (data) {
                        return data ? data : "-";
                    }
                },
                {
                    data: 'siteID',
                    render: function (data) {
                        return data ? data : "-";
                    }
                },
                {
                    data: 'siteName',
                    render: function (data) {
                        return data ? data : "-";
                    }
                },
                {
                    data: 'siteIDCustomer',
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
                    data: 'productType',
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
                {
                    data: 'companyInvoice',
                    render: function (data) {
                        return data ? data : "-";
                    }
                },
                {
                    data: 'customerInvoice',
                    render: function (data) {
                        return data ? data : "-";
                    }
                },
                {
                    data: 'invoiceType',
                    render: function (data) {
                        return data ? data : "-";
                    }
                },
                {
                    data: 'invoiceTermType',
                    render: function (data) {
                        return data ? data : "-";
                    }
                },
                { data: 'startInvoiceDate', render: data => data ? moment(data).format("DD-MMM-YYYY") : "-" },
                { data: 'endInvoiceDate', render: data => data ? moment(data).format("DD-MMM-YYYY") : "-" },
                { data: 'startLeaseDate', render: data => data ? moment(data).format("DD-MMM-YYYY") : "-" },
                { data: 'endLeaseDate', render: data => data ? moment(data).format("DD-MMM-YYYY") : "-" },
                { data: 'dismantleDate', render: data => data ? moment(data).format("DD-MMM-YYYY") : "-" },
                { data: 'submitRTIDate', render: data => data ? moment(data).format("DD-MMM-YYYY") : "-" },
                {
                    data: 'pphType',
                    render: function (data) {
                        return data ? data : "-";
                    }
                },
                {
                    data: 'isLossPPN',
                    render: function (data) {
                        if (data === true) return "CLAIM";
                        if (data === false) return "NO";
                        return "-";
                    }
                },
                {
                    data: 'baseLeaseCurrency',
                    render: function (data) {
                        return data ? data : "-";
                    }
                },
                {
                    data: 'baseLeasePrice',
                    render: function (data) {
                        if (data == null) return "Rp 0.00";
                        return "Rp " + parseFloat(data)
                            .toLocaleString('en-US', { minimumFractionDigits: 2, maximumFractionDigits: 2 });
                    }
                },
                {
                    data: 'serviceCurrency',
                    render: function (data) {
                        return data ? data : "-";
                    }
                },
                {
                    data: 'servicePrice',
                    render: function (data) {
                        if (data == null) return "Rp 0.00";
                        return "Rp " + parseFloat(data)
                            .toLocaleString('en-US', { minimumFractionDigits: 2, maximumFractionDigits: 2 });
                    }
                },
                {
                    data: 'totalAmount',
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
                    data: 'equipmentStatus',
                    render: function (data) {
                        return data ? data : "-";
                    }
                }
            ],
            "columnDefs": [
                { 'targets': '_all', 'className': 'dt-center' }
            ],
            "dom": "<'row'<'col-md-6 col-sm-12'l><'col-md-6 col-sm-12 text-end'<'d-flex flex-column align-items-end'<'dt-buttons-wrap mb-2'B><f>>>>" +
                "r<'table-scrollable't>" +
                "<'row'<'col-md-5 col-sm-12'i><'col-md-7 col-sm-12 text-end'p>>"
        });
    }
}
function updateCheckParent() {
    var totalCheckboxes = $('.checkboxes').length;
    var checkedCheckboxes = $('.checkboxes:checked').length;

    $('#checkParent').prop('checked', totalCheckboxes === checkedCheckboxes && totalCheckboxes > 0);
}

var ValidationSearch = {
    Company: function () {
        $("#fCompanyID")
            .removeClass("is-invalid");

        $("#companyIDError").remove();
        $("#fCompanyID")
            .closest('.col-md-8')
            .append('<span id="companyIDError" class="text-danger" style="font-style: italic;">Please fill Company ID!</span>');
    },
    Customer: function () {
        $("#fCustomerID")
            .removeClass("is-invalid");

        $("#customerIDError").remove();
        $("#fCustomerID")
            .closest('.col-md-8')
            .append('<span id="customerIDError" class="text-danger" style="font-style: italic;">Please fill Customer ID!</span>');
    },
    SourceData: function () {
        $("#fSourceData")
            .addClass("is-invalid");

        $("#sourceDataError").remove();
        $("#fSourceData")
            .closest('.col-md-8')
            .append('<span id="sourceDataError" class="text-danger" style="font-style: italic;">Please fill Source Data!</span>');
    },
    CreateInvoiceDate: function () {
        const $start = $("#fStartRASubmitDate");
        const $end = $("#fEndRASubmitDate");

        $start.removeClass("is-invalid");
        $end.removeClass("is-invalid");
        $("#raSubmitDateError").remove();

        let hasError = false;

        if (!$start.val()) {
            hasError = true;
        }
        if (!$end.val()) {
            hasError = true;
        }

        if (hasError) {
            $start
                .closest('.col-md-8')
                .append('<span id="raSubmitDateError" class="text-danger" style="font-style: italic;">Please fill RA Submit Date!</span>');
            return;
        }

        const startDate = new Date($start.val());
        const endDate = new Date($end.val());

        if (startDate > endDate) {
            $start
                .closest('.col-md-8')
                .append('<span id="raSubmitDateError" class="text-danger" style="font-style: italic;">Start date must be earlier than end date!</span>');
        }
    }
}
function validateDateRange(fromInput, toInput) {
    const fromDate = new Date($(fromInput).val());
    const toDate = new Date($(toInput).val());
    const diffTime = Math.abs(toDate - fromDate);
    const diffDays = Math.ceil(diffTime / (1000 * 60 * 60 * 24));

    if (fromDate > toDate) {
        Swal.fire({
            icon: 'warning',
            title: 'Invalid range date',
            text: 'End Date must not be less than the Start Date.'
        });
        $(toInput).val("");
        return false;
    }
    if (diffDays > 30) {
        Swal.fire({
            icon: 'warning',
            title: 'Out of range',
            text: 'Submit RTI Date range cannot exceed 30 days'
        });
        $(toInput).val("");

        return false;
    }
    return true;
}

