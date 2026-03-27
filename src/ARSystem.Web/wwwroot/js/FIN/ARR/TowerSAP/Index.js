var now = new Date();
var startDate = new Date(now.getFullYear(), now.getMonth(), 1);
var endDate = new Date(now.getFullYear(), now.getMonth() + 1, 0);
var selectedRowIds = [];
var s = Spinner.Create("#btnSearch");
var reopenID = null;

$(function () {
    OnChange.Init();
    TableGrid.Init();
    ButtonOnClick.Init();
    DDL.Init();
});

var OnChange = {
    Init: function () {
        OnChange.IsTelco();
        OnChange.PaidDate();
    },
    IsTelco: function () {
        $('#cbxIsTelco').on('change', function () {
            DDL.Customer();
        });
    },
    PaidDate: function () {
        const formatDayMonthYear = (date) => {
            const day = String(date.getDate()).padStart(2, '0');
            const monthNames = ["Jan", "Feb", "Mar", "Apr", "May", "Jun",
                "Jul", "Aug", "Sep", "Oct", "Nov", "Dec"];
            const month = monthNames[date.getMonth()];
            const year = date.getFullYear();
            return `${day}-${month}-${year}`;
        };

        $("#fStartPaidDate").val(formatDayMonthYear(startDate));
        $("#fEndPaidDate").val(formatDayMonthYear(endDate));

        $("#fStartPaidDate, #fEndPaidDate").datepicker({
            format: "dd-M-yyyy",
            autoclose: true
        });
        $('#fStartPaidDate, #fEndPaidDate').on('change', function () {
            var startPaidDate = new Date($("#fStartPaidDate").val());
            var endPaidDate = new Date($("#fEndPaidDate").val());
            if (startPaidDate > endPaidDate) {
                Swal.fire({
                    icon: 'warning',
                    title: 'Invalid range date',
                    text: 'End Date must not be less than the Start Date.'
                });
                $("#fStartPaidDate").val("");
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
                $('.checkboxes').each(function () {
                    var rowId = $(this).val();
                    if (rowId && !selectedRowIds.includes(rowId)) {
                        selectedRowIds.push(rowId);
                    }
                });
            } else {
                selectedRowIds = [];
            }
        });

        $("#tblTowerSAP").off('change', '.checkboxes').on('change', '.checkboxes', function () {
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
    }
}

var ButtonOnClick = {
    Init: function () {
        ButtonOnClick.Reset();
        ButtonOnClick.Search();
        ButtonOnClick.Detail();
        ButtonOnClick.Reopen();
    },
    Reset: function () {
        $("#btnReset").off("click").on("click", function () {
            $("[id^='f']").each(function () {
                if ($(this).is('select')) {
                    $(this).val('').trigger('change');
                } else if ($(this).is(':checkbox') || $(this).is(':radio')) {
                    $(this).prop("checked", false);
                } else {
                    $(this).val("");
                }
            });

            $("[id$='Error']").addClass('d-none');
            OnChange.PaidDate();
            selectedRowIds = [];
            TableGrid.Init();
        })
    },
    Search: function () {
        $("#btnSearch").off("click").on("click", function () {
            const fields = [
                { input: '#fStartPaidDate, #fEndPaidDate', error: '#paidDateError' },
                { input: '#fInvoiceStatus', error: '#invoiceStatusError' },
            ];

            fields.forEach(({ input, error }) => {
                $(input).on('change', function () {
                    const value = input.includes('txt') ? $(this).val().trim() : $(this).val();
                    $(error).toggleClass('d-none', !!value);
                });
            });

            fields.forEach(({ input, error }) => {
                const value = input.includes('txt') ? $(input).val().trim() : $(input).val();
                $(error).toggleClass('d-none', !!value);
            });

            const isValid = fields.every(({ input, error }) => {
                const value = input.includes('txt') ? $(input).val().trim() : $(input).val();
                $(error).toggleClass('d-none', !!value);
                return !!value;
            });

            if (!isValid) {
                return;
            }

            selectedRowIds = [];
            $('#checkParent').prop('checked', false);
            s.start();
            TableGrid.Load();
        })
    },
    Detail: function () {
        $("#tblTowerSAP").off("click", ".btnDetail").on("click", ".btnDetail", function () {
            var ID = $(this).attr("data-id");
            const params = {
                ID: ID
            }
            window.open(`/Finance/ARR/TowerSAP/Detail?params=${btoa(JSON.stringify(params))}`, "_blank");
        })
    },
    Reopen: function () {
        $("#tblTowerSAP").off("click", ".btnReopen").on("click", ".btnReopen", function () {
            reopenID = $(this).attr("data-id");

            $('#formReopen')[0].reset();
            $("#ddlReturn").val("").trigger("change");
            $("#returnError").addClass("d-none");
            $("#txtRemarks").val("");
            $("#remarksError").addClass("d-none");
            $("#modalReopen").modal("show");
        })
        $("#btnSubmitReopen").off("click").on("click", async function () {
            const btn = Spinner.Create("#btnSubmitReopen");
            const fields = [
                { input: '#ddlReturn', error: '#returnError' },
                { input: '#txtRemarks', error: '#remarksError' },
            ];

            fields.forEach(({ input, error }) => {
                $(input).on('change', function () {
                    const value = input.includes('txt') ? $(this).val().trim() : $(this).val();
                    $(error).toggleClass('d-none', !!value);
                });
            });

            fields.forEach(({ input, error }) => {
                const value = input.includes('txt') ? $(input).val().trim() : $(input).val();
                $(error).toggleClass('d-none', !!value);
            });

            const isValid = fields.every(({ input, error }) => {
                const value = input.includes('txt') ? $(input).val().trim() : $(input).val();
                $(error).toggleClass('d-none', !!value);
                return !!value;
            });

            if (!isValid) {
                return;
            }

            const confirmResult = await Swal.fire({
                title: "Are you sure want to re-open?",
                html: `If you re-open this invoice,<br>the previously entered data will be reset`,
                icon: "warning",
                showCancelButton: true,
                cancelButtonText: "Cancel",
                confirmButtonText: "Yes",
                customClass: {
                    confirmButton: 'swal-btn-primary',
                    cancelButton: 'swal-btn-light'
                },
                reverseButtons: true
            });

            if (!confirmResult.isConfirmed) {
                reopenID = null;
                return;
            }
            btn.start();

            var reopenData = {
                trxInvoiceID: reopenID,
                ReturnTo: $("#ddlReturn").val(),
                Remarks: $("#txtRemarks").val()
            };

            await ReOpen.Submit(reopenData);
            btn.stop();
        });
    }
}

var TableGrid = {
    Init: function () {
        if ($.fn.DataTable.isDataTable('#tblTowerSAP')) {
            $('#tblTowerSAP').DataTable().clear().destroy();
        }

        if ($('#tableWrapper').length) {
            $('#tableWrapper').before($('#tblTowerSAP'));
            $('#tableWrapper').remove();
        }
        $('#tblTowerSAP').wrap('<div id="tableWrapper"></div>');
        var table = $("#tblTowerSAP").DataTable({
            "scrollX": true,
            "destroy": true,
            "filter": true,
            "order": false,
            "data": [],
            "fixedColumns": {
                leftColumns: 4
            },
            "language": {
                "emptyTable": "No data available. Please fill in the criteria and click the search button to begin."
            },
            "buttons": [
                {
                    extend: 'copy',
                    className: 'btn btn-outline-secondary btn-sm',
                    exportOptions: { columns: ':visible' },
                    text: '<i class="bx bx-copy"></i>',
                    titleAttr: 'Copy'
                },
                {
                    text: '<i class="bx bx-spreadsheet"></i>',
                    titleAttr: 'Export to Excel',
                    className: 'btn btn-outline-success btn-sm',
                    action: function (e, dt, node, config) {
                        TableGrid.ExportExcel();
                    }
                },
                {
                    extend: 'colvis',
                    className: 'btn btn-outline-info btn-sm',
                    text: '<i class="bx bx-columns"></i>',
                    titleAttr: 'Show / Hide Columns'
                }
            ],
        })
        $('#tableWrapper').prepend(`
            <div class="d-flex justify-content-between align-items-center mb-3">
                <div>
                    <span class="px-3 py-2 border"
                          style="background:#f5f6f8; font-size:14px; padding:2px 6px; border-radius:4px;">
                        <i class="fa fa-info-circle me-2"></i>
                        Posted invoices will be automatically mark as closed after 30 days
                    </span>
                </div>
                <div id="tableButtons"></div>
            </div>
            <div class="d-flex justify-content-between mb-2">
                <div id="tableLength"></div>
                <div id="tableFilter"></div>
            </div>
        `);

        table.buttons().container().appendTo('#tableButtons');
    },
    lastScrollPos: 0,
    Load: async function () {
        const apiResponse = await API.GetGrid();
        const dataList = apiResponse.data || [];
        $('#tblTowerSAP').wrap('<div id="tableWrapper"></div>');
        var tblTowerSAP = $("#tblTowerSAP").DataTable({
            "scrollX": true,
            "orderCellsTop": true,
            "deferRender": true,
            "processing": true,
            "serverSide": false,
            "paging": true,
            "filter": true,
            "fixedColumns": {
                leftColumns: 4
            },
            "language": {
                "emptyTable": "No data available. Please fill in the criteria and click the search button to begin."
            },
            "lengthMenu": [[10, 50, 100], ['10', '50', '100']],
            "destroy": true,
            "data": dataList,
            "buttons": [
                {
                    extend: 'copy',
                    className: 'btn btn-outline-secondary btn-sm',
                    exportOptions: { columns: ':visible' },
                    text: '<i class="bx bx-copy"></i>',
                    titleAttr: 'Copy'
                },
                {
                    text: '<i class="bx bx-spreadsheet"></i>',
                    titleAttr: 'Export to Excel',
                    className: 'btn btn-outline-success btn-sm',
                    action: function (e, dt, node, config) {
                        TableGrid.ExportExcel();
                    }
                },
                {
                    extend: 'colvis',
                    className: 'btn btn-outline-info btn-sm',
                    text: '<i class="bx bx-columns"></i>',
                    titleAttr: 'Show / Hide Columns'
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

                        const includedStatuses = [null, 26, 27];
                        const isIncluded = includedStatuses.includes(full.mstARActivityStatusID);

                        if (isIncluded) {
                            return `<input type="checkbox" class="form-check-input checkboxes" value="${full.id}">`;
                        }
                        return "";
                    }
                },
                {
                    data: null,
                    orderable: false,
                    render: function (data, type, full) {
                        var strReturn = '<div class="d-flex justify-content-center gap-2">';

                        strReturn += `<button class="btn btn-sm btn-primary btnDetail" data-id="${full.id}" title="Detail" style="padding:2px 6px; font-size:12px; border-radius:4px;">Detail</button>`;

                        const includedStatuses = [27];
                        const isIncluded = includedStatuses.includes(full.mstARActivityStatusID);
                        if (isIncluded) {
                            strReturn += `<button class="btn btn-sm btn-danger btnReopen" data-id="${full.id}" title="Re-Open" style="padding:2px 6px; font-size:12px; border-radius:4px;">Re-Open</button>`;
                            strReturn += `</div>`
                        } else {
                            strReturn += `</div>`
                        }

                        return strReturn;

                    }
                },
                { data: 'activityStatusName', render: data => data == null ? "-" : data },
                { data: "invoiceNumber", render: data => data == null ? "-" : data },
                { data: 'companyInvoiceID' },
                { data: 'customerInvoiceID' },
                { data: 'insertDate', render: data => data ? moment(data).format("DD-MMM-YYYY HH:mm") : "-" },
                { data: 'bankStatementID', render: data => data == null ? "-" : data },
                { data: 'documentPayment', render: data => data == null ? "-" : data },
                { data: 'receivePaymentDate', render: data => data ? moment(data).format("DD-MMM-YYYY") : "-" },
                { data: 'totalPayment', render: data => formatAmount(data) },
                { data: 'totalInvoice', render: data => formatAmount(data) },
                { data: 'paidAmount', render: data => formatAmount(data) },
                { data: 'paymentType', render: data => data == null ? "-" : data },
                { data: 'sapStatus', render: data => data == null ? "-" : data },
                { data: 'responseMessage', render: data => data == null ? "-" : data },
                { data: 'flagOthers', render: data => data == null ? "-" : data }
            ],
            "columnDefs": [
                { 'targets': '_all', 'className': 'dt-center', 'visible': true },
            ],
            "fnPreDrawCallback": function () {
                TableGrid.lastScrollPos = $(window).scrollTop();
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
                        $(window).scrollTop(TableGrid.lastScrollPos);
                    }, 0);
                }
            },
            "initComplete": function (settings, json) {
                setTimeout(function () {
                    $("#tblTowerSAP")[0].scrollIntoView({
                        behavior: "smooth",
                        block: "start"
                    });
                }, 100);
            },
            "order": []
        });
        tblTowerSAP.buttons().container().appendTo('#tableButtons');
        s.stop();
    },
    ExportExcel: function () {
        const params = {
            mstARActivityStatusID: $("#fInvoiceStatus").val(),
            CompanyInvoiceID: $("#fCompanyInvoice").val(),
            CustomerInvoiceID: $("#fCustomerInvoice").val(),
            StartPaidDate: $("#fStartPaidDate").val(),
            EndPaidDate: $("#fEndPaidDate").val(),
            DocumentPayment: $("#fDocumentPayment").val(),
            InvoiceNumber: $("#fInvoiceNumber").val(),
        };
        window.open(`/Finance/ARR/TowerSAP/ExportExcel?params=${btoa(JSON.stringify(params))}`, "_blank");
    }
}

var DDL = {
    Init: async function () {
        await DDL.InvoiceStatus();
        await DDL.Company();
        await DDL.Customer();
        await DDL.DocumentPayment();
        await DDL.Return();
    },
    InvoiceStatus: async function () {
        try {
            const apiResponse = await API.GetInvoiceStatusList();
            $("#fInvoiceStatus").empty().append("<option></option>");
            apiResponse.data.forEach(({ id, activityStatusName }) => {
                $("#fInvoiceStatus").append(`<option value="${id}">${activityStatusName}</option>`);
            });
            $("#fInvoiceStatus").select2({ placeholder: "Select Status" });
        } catch (e) { }
    },
    Company: async function () {
        try {
            const apiResponse = await API.GetCompanyList();
            $("#fCompanyInvoice").empty().append("<option></option>");
            apiResponse.data.forEach(({ companyAlias, companyName }) => {
                $("#fCompanyInvoice").append(`<option value="${companyAlias}">${companyName}</option>`);
            });
            $("#fCompanyInvoice").select2({ placeholder: "Select Company" });
        } catch (e) { }
    },
    Customer: async function () {
        try {
            const apiResponse = await API.GetCustomerList();
            $("#fCustomerInvoice").empty().append("<option></option>");
            apiResponse.data.forEach(({ customerID, customerName }) => {
                $("#fCustomerInvoice").append(`<option value="${customerID}">${customerID} - ${customerName}</option>`);
            });
            $("#fCustomerInvoice").select2({ placeholder: "Select Customer" });
        } catch (e) { }
    },
    DocumentPayment: async function () {
        try {
            const apiResponse = await API.GetDocumentPaymentList();
            $("#fDocumentPayment").empty().append("<option></option>");
            apiResponse.data.forEach(({ documentPayment }) => {
                $("#fDocumentPayment").append(`<option value="${documentPayment}">${documentPayment}</option>`);
            });
            $("#fDocumentPayment").select2({ placeholder: "Select Document" });
        } catch (e) { }
    },
    Return: async function () {
        try {
            $("#ddlReturn").empty().append("<option></option>");
            $("#ddlReturn").append(`<option value="process">AR Process</option>`);
            $("#ddlReturn").append(`<option value="payment">AR Payment</option>`);
            $("#ddlReturn").select2({
                dropdownParent: $("#modalReopen"),
                placeholder: "Select Menu"
            });
        } catch (e) { }
    },
}

var API = {
    GetInvoiceStatusList: async function () {
        try {
            const response = await apiCall("TBIGSYSDB01_TBGARSystem", "/mstARActivityStatus/GetTowerSAPStatus");
            return response;
        } catch (error) {
            throw error.cause.errors[0];
        }
    },
    GetCompanyList: async function () {
        try {
            const response = await apiCall("TBIGSYSDB01_TBGARSystem", "/mstCompany/GetCompanyList");
            return response;
        } catch (error) {
            throw error.cause.errors[0];
        }
    },
    GetCustomerList: async function () {
        try {
            const isTelco = $('#cbxIsTelco').is(':checked');
            const response = await apiCall("TBIGSYSDB01_TBiGSys", "/mstCustomer/GetSimple?isTelco=" + isTelco + "");
            return response;
        } catch (error) {
            throw error.cause.errors[0];
        }
    },
    GetDocumentPaymentList: async function () {
        try {
            const response = await apiCall("ARR", "/TowerSAP/DocumentPayment");
            return response;
        } catch (error) {
            throw error.cause.errors[0];
        }
    },
    GetGrid: async function () {
        try {
            const params = {
                mstARActivityStatusID: $("#fInvoiceStatus").val() || null,
                CompanyInvoiceID: $("#fCompanyInvoice").val(),
                CustomerInvoiceID: $("#fCustomerInvoice").val(),
                StartPaidDate: $("#fStartPaidDate").val(),
                EndPaidDate: $("#fEndPaidDate").val(),
                DocumentPayment: $("#fDocumentPayment").val(),
                InvoiceNumber: $("#fInvoiceNumber").val(),
            };
            const response = await apiCall("ARR", "/TowerSAP/Grid", "POST", params);
            return response;
        } catch (error) {
            Common.Alert.Error(error.cause.errors[0] || error);
        }
    },
    Submit: async function (data) {
        try {
            const response = await apiCall("ARR", "/TowerSAP/ReOpen", "POST", data);
            return response;
        } catch (error) {
            throw error.cause.errors[0];
        }
    }
}

function updateCheckParent() {
    var totalCheckboxes = $('.checkboxes').length;
    var checkedCheckboxes = $('.checkboxes:checked').length;

    $('#checkParent').prop('checked', totalCheckboxes === checkedCheckboxes && totalCheckboxes > 0);
}
function formatAmount(data) {
    if (data == null) return "Rp 0.00";

    return "Rp " + parseFloat(data)
        .toLocaleString('en-US', { minimumFractionDigits: 2, maximumFractionDigits: 2 });
}

var ReOpen = {
    Submit: async function (data) {
        API.Submit(data).then(ResponseApi => {
            Swal.fire({
                icon: 'success',
                title: 'Submitted Successfully',
                text: ResponseApi.message
            }).then(() => {
                $('#modalReopen').modal('hide');
                TableGrid.Load();
                selectedRowIds = [];
                $('#checkParent').prop('checked', false);
            });
        }).catch(error => {
            Common.Alert.Error(error.message);
        });
    }
}