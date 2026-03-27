var selectedRowIds = [];

var SONumberList = [];
var AllPreviewList = [];
var ValidPreviewList = [];
var InvalidPreviewList = [];
var s = Spinner.Create("#btnSearch");

var tblBAPSReceive;

const state = {
    processId: localStorage.getItem('processId') || null,
    timerInterval: null,
    redisPollInterval: null,
    allRecords: [],
    elapsedSeconds: 0,
    hubs: [],

    signalRActive: false,
    isPolling: false,
    hasResumed: false
};


$(function () {
    OnChange.Init();
    TableBAPSReceive.Init();
    TableHistoryPrice.Init();
    ButtonOnClick.Init();
    DDL.Init();
    UploadSO.Init();
    SignalR.Init();
});

var OnChange = {
    Init: function () {
        OnChange.InvoicePeriod();
        OnChange.SubmitRTIDate();
        OnChange.Checklist();
        OnChange.Reject();
        OnChange.Parsley();
    },
    InvoicePeriod: function () {
        const formatDayMonthYear = (date) => {
            const day = String(date.getDate()).padStart(2, '0');
            const monthNames = ["Jan", "Feb", "Mar", "Apr", "May", "Jun",
                "Jul", "Aug", "Sep", "Oct", "Nov", "Dec"];
            const month = monthNames[date.getMonth()];
            const year = date.getFullYear();
            return `${day}-${month}-${year}`;
        };

        $("#fInvoicePeriodStartDate, #fInvoicePeriodEndDate").datepicker({
            format: "dd-M-yyyy",
            autoclose: true
        });
        $('#fInvoicePeriodStartDate, #fInvoicePeriodEndDate').on('change', function () {
            var invoiceStartDate = new Date($("#fInvoicePeriodStartDate").val());
            var invoiceEndDate = new Date($("#fInvoicePeriodEndDate").val());
            if (invoiceStartDate > invoiceEndDate) {
                Swal.fire({
                    icon: 'warning',
                    title: 'Invalid range date',
                    text: 'End Date must not be less than the Start Date.'
                });
                $("#fInvoicePeriodStartDate").val("");
                return false;
            }
        });
    },
    SubmitRTIDate: function () {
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

        $("#fSubmitRTIStartDate").val(formatDayMonthYear(startDate));
        $("#fSubmitRTIEndDate").val(formatDayMonthYear(today));

        $("#fSubmitRTIStartDate, #fSubmitRTIEndDate").datepicker({
            format: "dd-M-yyyy",
            autoclose: true
        });

        $('#fSubmitRTIStartDate, #fSubmitRTIEndDate').on('change', function () {
            validateDateRange($('#fSubmitRTIStartDate'), $('#fSubmitRTIEndDate'));
        });
    },
    Checklist: function () {
        $("#checkParent").off("change").on("change", function () {
            var isChecked = $(this).is(':checked');

            $('.checkboxes').prop('checked', isChecked);

            if (isChecked) {
                selectedRowIds = [];

                tblBAPSReceive.rows().every(function () {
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

        $("#tblBAPSReceive").off('change', '.checkboxes').on('change', '.checkboxes', function () {
            var rowId = $(this).val();
            console.log("rowId:", rowId, typeof rowId);
            console.log("selectedRowIds:", selectedRowIds, typeof selectedRowIds[0]);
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
                    dropdownParent: $('#modalReject')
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
        $("#fCompanyInvoice").on("change", function () {
            if ($(this).val()) {
                $("#companyInvoiceError").remove();
            }
        })
        $("#fCustomerInvoice").on("change", function () {
            if ($(this).val()) {
                $("#customerInvoiceError").remove();
            }
        })
    }
}

var ButtonOnClick = {
    Init: function () {
        ButtonOnClick.UploadSO();
        ButtonOnClick.Receive();
        ButtonOnClick.Reject();
        ButtonOnClick.Warning();
        ButtonOnClick.SONumberReceived();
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
            $("#rdPreview").hide();
            $('#btnDeleteSO').hide();
            $('#btnUploadSO').show();
            SONumberList = [];
            selectedFile = null;
            selectedRowIds = [];
            TableBAPSReceive.Init();
        })
        $("#btnSearch").off("click").on("click", function () {
            var companyInvoice = $("#fCompanyInvoice").val();
            var customerInvoice = $("#fCustomerInvoice").val();

            var invoiceStartDate = $("#fInvoicePeriodStartDate").val();
            var invoiceEndDate = $("#fInvoicePeriodEndDate").val();
            var rtiStartDate = $("#fSubmitRTIStartDate").val();
            var rtiEndDate = $("#fSubmitRTIEndDate").val();

            if ((invoiceStartDate && !invoiceEndDate) || (!invoiceStartDate && invoiceEndDate)) {
                Swal.fire({
                    icon: "warning",
                    title: "Invalid Invoice Date Range",
                    text: "Start date and end date must both be filled or both left empty."
                });
                return;
            }
            if ((rtiStartDate && !rtiEndDate) || (!rtiStartDate && rtiEndDate)) {
                Swal.fire({
                    icon: "warning",
                    title: "Invalid Submit RTI Date Range",
                    text: "Start date and end date must both be filled or both left empty."
                });
                return;
            }

            if (!companyInvoice && !customerInvoice) {
                ValidationSearch.Company();
                ValidationSearch.Customer();
                return;
            }

            if (!companyInvoice) {
                ValidationSearch.Company();
            }

            if (!customerInvoice) {
                ValidationSearch.Customer();
            }

            if (!companyInvoice || !customerInvoice) {
                return;
            }
            selectedRowIds = [];
            $('#checkParent').prop('checked', false);
            s.start();
            TableBAPSReceive.Load();
        })
    },
    UploadSO: function () {
        $("#btnUploadSO").off("click").on('click', function () {
            $('#modalUploadSO').modal('show');
            resetUploadForm();
        });

        $("#btnDeleteSO").off("click").on('click', function () {
            $('#fSONumber').val('');
            SONumberList = [];
            selectedFile = null;
            $('#btnDeleteSO').hide();
            $('#btnUploadSO').show();
        });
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
                    confirmButton: 'swal-btn-primary',
                    cancelButton: 'swal-btn-light'
                },
                reverseButtons: true
            });

            if (!confirmResult.isConfirmed) return;

            btn.start();
            await new Promise(resolve => setTimeout(resolve, 100));

            var logARActivityID = $(".checkboxes:checked").map(function () {
                return $(this).data("logaractivity-id");
            }).get();

            var listValID = $(".checkboxes:checked").map(function () {
                return $(this).data("validation-id");
            }).get();

            var listValidationID = listValID.map(x => ({
                trxRABAPSValidationID: x
            }));

            var receiveData = {
                logARActivityID: logARActivityID,
                listValidationID: listValidationID,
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
                    confirmButton: 'swal-btn-primary',
                    cancelButton: 'swal-btn-light'
                },
                reverseButtons: true
            });

            if (!confirmResult.isConfirmed) return;
            btn.start();

            var logARActivityID = $(".checkboxes:checked").map(function () {
                return $(this).data("logaractivity-id");
            }).get();

            var listValID = $(".checkboxes:checked").map(function () {
                return $(this).data("validation-id");
            }).get();

            var listValidationID = listValID.map(x => ({
                trxRABAPSValidationID: x
            }));

            var rejectData = {
                logARActivityID: logARActivityID,
                ListValidationID: listValidationID,
                IsReceive: false,
                mstPICATypeID: $('#fRejectType').val(),
                mstPICADetailID: $('#fCategory').val(),
                Remarks: $('#fRemarks').val()
            };

            await RejectSO.Save(rejectData);
            btn.stop();
        });
    },
    Warning: function () {
        $("#tblBAPSReceive").off("click", ".btnWarning").on("click", ".btnWarning", function () {
            $('#modalWarning').modal('show');
        })
        $('#linkPriceLogHistory').off('click').on('click', function (e) {
            $("#modalHistoryPrice").modal("show");
            $('#modalWarning').modal('hide');
        });
    },
    SONumberReceived: function () {
        $("#btnSONumberReceived").off("click").on("click", function () {
            window.location.href = "/Finance/ARD/BAPSReceive/Detail";
        });
    },
    Document: function () {
        $('#tblBAPSReceive tbody').off("click", ".btnDocument").on("click", ".btnDocument", function () {
            let table = $('#tblBAPSReceive').DataTable();
            let rowData = table.row($(this).closest('tr')).data();
            var filePath = rowData.filePath;
            openUrl(window.location.origin, filePath, true);
        });
    }
}

var TableBAPSReceive = {
    Init: function () {
        $("#tblBAPSReceive").DataTable({
            "scrollX": true,
            "destroy": true,
            "filter": true,
            "order": false,
            "fixedColumns": {
                leftColumns: 3
            },
            "data": [],
            "language": {
                "emptyTable": "No data available. Please fill in the criteria and click the search button to begin."
            },
            "buttons": [
                {
                    extend: 'copy',
                    className: 'ar-dt-button-copy',
                    exportOptions: { columns: ':visible' },
                    text: '<i class="bx bx-copy"></i> Copy',
                    titleAttr: 'Copy'
                },
                {
                    text: '<i class="bx bx-file"></i> Excel',
                    titleAttr: 'Export to Excel',
                    className: 'ar-dt-button-excel',
                    action: function (e, dt, node, config) {
                        TableBAPSReceive.ExportExcel();
                    }
                },
                {
                    extend: 'colvis',
                    className: 'ar-dt-button-columns',
                    text: '<i class="bx bx-columns"></i> Column',
                    titleAttr: 'Show / Hide Columns'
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
        const dataList = apiResponse.data || [];

        AllPreviewList = [];
        ValidPreviewList = [];
        InvalidPreviewList = [];

        dataList.forEach(item => {
            AllPreviewList.push(item);
            if (item.errorMessage && item.errorMessage.trim() !== "") {
                InvalidPreviewList.push(item);
            } else {
                ValidPreviewList.push(item);
            }
        });

        tblBAPSReceive = $("#tblBAPSReceive").DataTable({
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
            "fixedColumns": {
                leftColumns: 3
            },
            "lengthMenu": [[10, 50, 100], ['10', '50', '100']],
            "destroy": true,
            "data": ValidPreviewList,
            "buttons": [
                {
                    extend: 'copy',
                    className: 'ar-dt-button-copy',
                    exportOptions: { columns: ':visible' },
                    text: '<i class="bx bx-copy"></i> Copy',
                    titleAttr: 'Copy'
                },
                {
                    text: '<i class="bx bx-file"></i> Excel',
                    titleAttr: 'Export to Excel',
                    className: 'ar-dt-button-excel',
                    action: function (e, dt, node, config) {
                        TableBAPSReceive.ExportExcel();
                    }
                },
                {
                    extend: 'colvis',
                    className: 'ar-dt-button-columns',
                    text: '<i class="bx bx-columns"></i> Column',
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
                        return `<input type="checkbox" class="form-check-input checkboxes" value="${full.id}" data-logaractivity-id="${full.logARActivityID}" data-validation-id="${full.trxRABAPSValidationID}">`;
                    }
                },
                {
                    data: null,
                    orderable: false,
                    render: function (data, type, full) {
                        var strReturn = '<div class="d-flex justify-content-center gap-2">';
                        //strReturn += `<button class="btn btn-sm btn-warning btnWarning" data-id="${full.id}" title="Warning" style="padding:2px 6px; font-size:12px; border-radius:4px;">

                        //                        <i class="fa-solid fa-triangle-exclamation"></i>

                        //                      </button>`;
                        strReturn += `<button class="btn btn-sm btn-primary btnDocument" data-id="${full.id}" title="Document" style="padding:2px 6px; font-size:12px; border-radius:4px;">
                                            <i class="bx bx-file"></i>
                                          </button>`;
                        strReturn += `</div>`
                        return strReturn;
                    }
                },
                { data: "soNumber" },
                { data: 'siteIDCustomer' },
                { data: 'siteID' },
                { data: 'siteName' },
                { data: 'companyID' },
                { data: 'customerID' },
                { data: 'product' },
                { data: 'bapsType' },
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
                { data: 'bapsNumber' },
                {
                    data: 'poNumber',
                    render: function (data) {
                        return data ? data : "-";
                    }
                },
                { data: 'mstCompanyInvoiceID' },
                { data: 'mstCustomerInvoiceID' },
                { data: 'invoiceType' },
                { data: 'invoiceTermType' },
                {
                    data: "startDateInvoice",
                    render: data => data ? moment(data).format("DD-MMM-YYYY") : "-"
                },
                {
                    data: "endDateInvoice",
                    render: data => data ? moment(data).format("DD-MMM-YYYY") : "-"
                },
                {
                    data: "startLeaseDate",
                    render: data => data ? moment(data).format("DD-MMM-YYYY") : "-"
                },
                {
                    data: "endLeaseDate",
                    render: data => data ? moment(data).format("DD-MMM-YYYY") : "-"
                },
                {
                    data: 'dismantleDate',
                    render: data => data ? moment(data).format("DD-MMM-YYYY") : "-"
                },
                {
                    data: 'submitRTIDate',
                    render: data => data ? moment(data).format("DD-MMM-YYYY") : "-"
                },
                { data: 'pphType' },
                {
                    data: 'isLossPPN',
                    render: function (data) {
                        if (data === true) return "NO";
                        if (data === false) return "CLAIM";
                        return "-";
                    }
                },
                { data: 'currency' },
                {
                    data: 'basicPrice',
                    render: function (data) {
                        if (data == null) return "Rp 0.00";
                        return "Rp " + parseFloat(data)
                            .toLocaleString('en-US', { minimumFractionDigits: 2, maximumFractionDigits: 2 });
                    }
                },
                {
                    data: 'maintenancePrice',
                    render: function (data) {
                        if (data == null) return "Rp 0.00";
                        return "Rp " + parseFloat(data)
                            .toLocaleString('en-US', { minimumFractionDigits: 2, maximumFractionDigits: 2 });
                    }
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
                    data: 'statusEquipment',
                    render: function (data) {
                        return data ? data : "-";
                    }
                }
            ],
            "columnDefs": [
                { 'targets': [0, 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12, 13, 14, 15, 16, 17, 18, 19, 20, 21, 22, 23, 24, 25, 26, 27, 28, 29, 30, 31, 32], 'className': 'dt-center', 'visible': true },
                { targets: [0, 1, 2], orderable: false }
            ],
            "dom":
                "<'dt-top position-relative'<'dt-center'<'#previewFilter'>><'dt-right'B>>" +
                "<'dt-bottom'<'dt-left'l><'dt-right'f>>" +
                "t" +
                "<'dt-footer'ip>",
            "fnPreDrawCallback": function () {
                TableBAPSReceive.lastScrollPos = $(window).scrollTop();
            },
            "fnDrawCallback": function (settings) {
                $('.checkboxes').each(function () {
                    var rowId = $(this).val();
                    $(this).prop('checked', selectedRowIds.includes(rowId));
                });

                var allChecked = $('.checkboxes').length > 0 &&
                    $('.checkboxes').toArray().every(cb => selectedRowIds.includes($(cb).val()));
                $("#checkParent").prop('checked', allChecked);

                if (settings.iDraw > 1) {
                    setTimeout(function () {
                        $(window).scrollTop(TableBAPSReceive.lastScrollPos);
                    }, 0);
                }
                if (settings.fnRecordsDisplay() === 0) {
                    $('#tblBAPSReceive tbody').html(`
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
                $("#previewFilter").html(`
                <div style="display: flex; justify-content: center; align-items: center; flex: 1; gap: 15px;">
                    <input id="previewValid" type="radio" name="previewFilter" value="Valid" checked> 
                    <label for="previewValid" class="text-dark" style="margin: 0;">Show Valid</label>
                    <input id="previewInvalid" type="radio" name="previewFilter" value="Invalid"> 
                    <label for="previewInvalid" class="text-dark" style="margin: 0;">Show Invalid</label>
                    <input id="previewAll" type="radio" name="previewFilter" value="All"> 
                    <label for="previewAll" class="text-dark" style="margin: 0;">Show All</label>
                </div>
            `);

                setTimeout(function () {
                    $("#tblBAPSReceive")[0].scrollIntoView({
                        behavior: "smooth",
                        block: "start"
                    });
                }, 100);
            },
            "order": []
        });

        $(document).on("change", "input[name='previewFilter']", function () {
            let selected = $(this).val();
            let dataToShow = [];

            if (selected === "All") {
                dataToShow = AllPreviewList;
            } else if (selected === "Valid") {
                dataToShow = ValidPreviewList;
            } else if (selected === "Invalid") {
                dataToShow = InvalidPreviewList;
            }

            tblBAPSReceive.clear();
            tblBAPSReceive.rows.add(dataToShow);
            tblBAPSReceive.draw();
        });

        s.stop();
    },
    ExportExcel: function () {
        const params = {
            mstCompanyInvoiceID: $("#fCompanyInvoice").val(),
            mstCustomerInvoiceID: $("#fCustomerInvoice").val(),
            StatusEquipment: $("#fStatusEquipment").val(),
            InvoiceType: $("#fInvoiceType").val(),
            BapsType: $("#fBAPSType option:selected").text(),
            InvoiceTermType: $("#fInvoiceTermType option:selected").text(),
            Product: $("#fProductType option:selected").text(),
            StartDateInvoice: $("#fInvoicePeriodStartDate").val(),
            EndDateInvoice: $("#fInvoicePeriodEndDate").val(),
            BAPSNumber: $("#fBAPSNumber").val(),
            SubmitRTIStartDate: $("#fSubmitRTIStartDate").val(),
            SubmitRTIEndDate: $("#fSubmitRTIEndDate").val(),
            PONumber: $("#fPONumber").val(),
            SiteID: $("#fSiteID").val(),
            //IsFOC: $('input[name="groupBy"]:checked').val(),
            SONumberList: SONumberList.map(x => x.SONumber)
        };
        window.open(`/Finance/ARD/BAPSReceive/ExportExcel?params=${btoa(JSON.stringify(params))}`, "_blank");
    }
}

var TableHistoryPrice = {
    Init: function () {
        $("#tblHistoryPrice").DataTable({
            "destroy": true,
            "order": false,
            "data": [],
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
                        //TableBAPSReceive.ExportExcel();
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
                "<'row'<'col-md-5 col-sm-12'i><'col-md-7 col-sm-12 text-end'p>>"
        })
    }
}

var ReceiveSO = {
    Save: async function (data) {
        try {
            const response = await API.Submit(data);
            const message = response.message;
            const actionUrl = "/Finance/ARD/CreateInvoice";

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
                TableBAPSReceive.Load();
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
                $('#modalReject').modal('hide');
                TableBAPSReceive.Load();
                selectedRowIds = [];
                $('#checkParent').prop('checked', false);
            });
        }).catch(error => {
            Common.Alert.Error(error.message);
        });
    }
}

var DDL = {
    Init: async function () {
        await DDL.Company();
        await DDL.Customer();
        await DDL.BAPSType();
        await DDL.ProductType();
        await DDL.StatusEquipment();
        await DDL.InvoiceType();
        await DDL.InvoiceTermType();
        await DDL.RejectType();
        await DDL.Category();
    },
    Company: async function () {
        try {
            const apiResponse = await API.GetCompanyList();
            $("#fCompanyInvoice").append("<option></option>");
            apiResponse.data.forEach(({ companyAlias, companyName }) => {
                $("#fCompanyInvoice").append(`<option value="${companyAlias}">${companyName}</option>`);
            });
            $("#fCompanyInvoice").select2({ width: "100%", allowClear: true, placeholder: "Select Company" });
        } catch (e) { }
    },
    Customer: async function () {
        try {
            const apiResponse = await API.GetCustomerList();
            $("#fCustomerInvoice").append("<option></option>");
            apiResponse.data.forEach(({ customerID, customerName }) => {
                $("#fCustomerInvoice").append(`<option value="${customerID}">${customerID} - ${customerName}</option>`);
            });
            $("#fCustomerInvoice").select2({ width: "100%", allowClear: true, placeholder: "Select Customer" });
        } catch (e) { }
    },
    BAPSType: async function () {
        try {
            const apiResponse = await API.GetBAPSTypeList();
            $("#fBAPSType").append("<option></option>");
            apiResponse.data.forEach(({ id, bapsType }) => {
                $("#fBAPSType").append(`<option value="${id}">${bapsType}</option>`);
            });
            $("#fBAPSType").select2({ width: "100%", allowClear: true, placeholder: "Select BAPS Type" });
        } catch (e) { }
    },
    ProductType: async function () {
        try {
            const apiResponse = await API.GetProductTypeList();
            $("#fProductType").append("<option></option>");
            apiResponse.data.forEach(({ productID, product }) => {
                $("#fProductType").append(`<option value="${productID}">${product}</option>`);
            });
            $("#fProductType").select2({ width: "100%", allowClear: true, placeholder: "Select Product Type" });
        } catch (e) { }
    },
    StatusEquipment: async function () {
        try {
            const apiResponse = await API.GetStatusEquipmentList();
            $("#fStatusEquipment").append("<option></option>");
            apiResponse.data.filter(x => x.id == 4 || x.id == 6).forEach(({ id, status }) => {
                $("#fStatusEquipment").append(`<option value="${id}">${status}</option>`);
            });
            $("#fStatusEquipment").select2({ width: "100%", allowClear: true, placeholder: "Select Status Equipment" });
        } catch (e) { }
    },
    InvoiceType: async function () {
        try {
            const apiResponse = await API.GetInvoiceTypeList();
            $("#fInvoiceType").append("<option></option>");
            apiResponse.data.forEach(({ id, invoiceType }) => {
                $("#fInvoiceType").append(`<option value="${id}">${invoiceType}</option>`);
            });
            $("#fInvoiceType").select2({ width: "100%", allowClear: true, placeholder: "Select Invoice Type" });
        } catch (e) { }
    },
    InvoiceTermType: async function () {
        try {
            const apiResponse = await API.GetInvoiceTermTypeList();
            $("#fInvoiceTermType").append("<option></option>");
            apiResponse.data.forEach(({ id, description }) => {
                $("#fInvoiceTermType").append(`<option value="${id}">${description}</option>`);
            });
            $("#fInvoiceTermType").select2({ width: "100%", allowClear: true, placeholder: "Select Invoice Term Type" });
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
            $("#fRejectType").select2({ width: "100%", allowClear: true, dropdownParent: $("#modalReject"), placeholder: "Select Reject Type" });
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
            $("#fCategory").select2({ width: "100%", allowClear: true, dropdownParent: $("#modalReject"), placeholder: "Select Category" });
        } catch (e) { }
    }
}

var API = {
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
            const response = await apiCall("TBIGSYSDB01_TBiGSys", "/mstCustomer/GetSimple?isTelco=true");
            return response;
        } catch (error) {
            throw error.cause.errors[0];
        }
    },
    GetBAPSTypeList: async function () {
        try {
            const response = await apiCall("TBIGSYSDB01_TBGARSystem", "/mstBAPSType");
            return response;
        } catch (error) {
            throw error.cause.errors[0];
        }
    },
    GetProductTypeList: async function () {
        try {
            const response = await apiCall("TBIGSYSDB01_TBiGSys", "/mstProduct");
            return response;
        } catch (error) {
            throw error.cause.errors[0];
        }
    },
    GetStatusEquipmentList: async function () {
        try {
            const response = await apiCall("TBIGSYSDB01_TBGARSystem", "/mstStatusEquipment");
            return response;
        } catch (error) {
            throw error.cause.errors[0];
        }
    },
    GetInvoiceTypeList: async function () {
        try {
            const response = await apiCall("TBIGSYSDB01_TBGARSystem", "/mstInvoiceType");
            return response;
        } catch (error) {
            throw error.cause.errors[0];
        }
    },
    GetInvoiceTermTypeList: async function () {
        try {
            const response = await apiCall("TBIGSYSDB01_TBGARSystem", "/mstInvoiceTermType");
            return response;
        } catch (error) {
            throw error.cause.errors[0];
        }
    },
    GetGrid: async function () {
        try {
            var params = {
                mstCompanyInvoiceID: $("#fCompanyInvoice").val(),
                mstCustomerInvoiceID: $("#fCustomerInvoice").val(),
                StatusEquipment: $("#fStatusEquipment").val(),
                InvoiceType: $("#fInvoiceType").val(),
                BapsType: $("#fBAPSType option:selected").text(),
                InvoiceTermType: $("#fInvoiceTermType option:selected").text(),
                Product: $("#fProductType option:selected").text(),
                StartDateInvoice: $("#fInvoicePeriodStartDate").val(),
                EndDateInvoice: $("#fInvoicePeriodEndDate").val(),
                BAPSNumber: $("#fBAPSNumber").val(),
                SubmitRTIStartDate: $("#fSubmitRTIStartDate").val(),
                SubmitRTIEndDate: $("#fSubmitRTIEndDate").val(),
                PONumber: $("#fPONumber").val(),
                SiteID: $("#fSiteID").val(),
                //IsFOC: $('input[name="groupBy"]:checked').val(),
                SONumberList: SONumberList.map(x => x.SONumber)
            };
            const response = await apiCall("ARD", "/BAPSReceive/Grid", "POST", params);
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
            const response = await apiCall("ARD", "/BAPSReceive/Submit", "POST", data);
            return response;
        } catch (error) {
            throw error.cause.errors[0];
        }
    },
    GetSONumber: async function (formData) {
        try {
            const response = await apiCall("ARD", "/BAPSReceive/GetSONumber", "POST", formData);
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

var ValidationSearch = {
    Company: function () {
        $("#fCompanyInvoice")
            .addClass("is-invalid");

        $("#companyInvoiceError").remove();
        $("#fCompanyInvoice")
            .closest('.col-md-8')
            .append('<span id="companyInvoiceError" class="text-danger">Please select Company Invoice!</span>');
    },
    Customer: function () {
        $("#fCustomerInvoice")
            .addClass("is-invalid");

        $("#customerInvoiceError").remove();
        $("#fCustomerInvoice")
            .closest('.col-md-8')
            .append('<span id="customerInvoiceError" class="text-danger">Please select Customer Invoice!</span>');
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

let selectedFile = null;
var UploadSO = {
    Init: function () {
        $('#chooseFileLink').off('click').on('click', function (e) {
            e.preventDefault();
            $('#fileUploadSO').trigger('click');
        });

        $('#fileUploadSO').off('change').on('change', function (e) {
            const file = e.target.files[0];
            if (file) {
                handleFileSelect(file);
            }
        });

        const uploadArea = document.getElementById('uploadArea');

        uploadArea.addEventListener('dragover', function (e) {
            e.preventDefault();
            e.stopPropagation();
            $(this).addClass('dragover');
        });

        uploadArea.addEventListener('dragleave', function (e) {
            e.preventDefault();
            e.stopPropagation();
            $(this).removeClass('dragover');
        });

        uploadArea.addEventListener('drop', function (e) {
            e.preventDefault();
            e.stopPropagation();
            $(this).removeClass('dragover');

            const file = e.dataTransfer.files[0];
            if (file) {
                handleFileSelect(file);
            }
        });

        $('#btnSubmitUpload').on('click', async function () {
            if (!selectedFile) {
                Swal.fire({
                    icon: 'warning',
                    title: 'No File Selected',
                    text: 'Please select a file to upload!'
                });
                return;
            }
            $('#fSONumber').val(selectedFile.name);
            $('#btnDeleteSO').show();
            $('#btnUploadSO').hide();
            $('#modalUploadSO').modal('hide');
            await UploadSONumber();
        });

        $('#btnDownloadTemplate').on('click', function () {
            window.open(`/Finance/ARD/BAPSReceive/DownloadTemplate`, '_blank');
        });

        $('#modalUploadSO').on('hidden.bs.modal', function () {
            resetUploadForm();
        });

        $('#removeFile').on('click', function () {
            resetUploadForm();
        });

    }
}

async function UploadSONumber() {
    var formData = new FormData();
    formData.append('File', selectedFile);
    API.GetSONumber(formData).then(ResponseApi => {
        $.each(ResponseApi.data, function (i, item) {
            var _dataSO = {
                SONumber: item.soNumber
            };
            SONumberList.push(_dataSO);
        });
    }).catch(error => {
        Common.Alert.Error(error.message);
    })
}
function handleFileSelect(file) {
    const allowedTypes = [
        'application/vnd.ms-excel',
        'application/vnd.openxmlformats-officedocument.spreadsheetml.sheet'
    ];
    const allowedExtensions = ['.xls', '.xlsx'];
    const fileExtension = '.' + file.name.split('.').pop().toLowerCase();

    if (!allowedTypes.includes(file.type) && !allowedExtensions.includes(fileExtension)) {
        Swal.fire({
            icon: 'warning',
            title: 'Invalid File Format',
            text: 'Supported formats: XLS, XLSX.'
        });
        return;
    }

    const maxSize = 2 * 1024 * 1024;
    if (file.size > maxSize) {
        Swal.fire({
            icon: 'warning',
            title: 'Invalid File Size',
            text: 'Maximum file size is 2 MB'
        });
        return;
    }

    selectedFile = file;
    displayFileInfo(file);
    $('#uploadProgress').css('width', '0%');
    $('#progressText').text('0%');
    simulateProgress();
    $('#btnSubmitUpload').prop('disabled', false);
}

function displayFileInfo(file) {
    const fileName = file.name;
    const fileSize = formatFileSize(file.size);

    $('#fileName').text(fileName);
    $('#fileSize').text('(' + fileSize + ')');
    $('#fileInfo').slideDown();
    $('#uploadArea').slideUp();
}

function formatFileSize(bytes) {
    if (bytes === 0) return '0 Bytes';
    const k = 1024;
    const sizes = ['Bytes', 'KB', 'MB'];
    const i = Math.floor(Math.log(bytes) / Math.log(k));
    return Math.round(bytes / Math.pow(k, i) * 100) / 100 + ' ' + sizes[i];
}

function simulateProgress() {
    let progress = 0;
    const progressBar = document.getElementById('uploadProgress');
    const progressText = document.getElementById('progressText');

    const interval = setInterval(() => {
        progress += Math.random() * 15;
        if (progress >= 100) {
            progress = 100;
            clearInterval(interval);
        }

        progressBar.style.width = progress + '%';
        progressBar.setAttribute('aria-valuenow', progress);
        progressText.textContent = Math.round(progress) + '%';
    }, 200);
}

function resetUploadForm() {
    selectedFile = null;
    $('#fileUploadSO').val('');
    $('#fileInfo').slideUp();
    $('#uploadArea').slideDown();
    $('#btnSubmitUpload').prop('disabled', true);
    $('#uploadProgress').css('width', '0%');
    $('#progressText').text('0%');
}

var SignalR = {
    Init: function () {
        const toastChannel = new BroadcastChannel("progress-toast-channel");

        function updateProgressUI(payload) {
            if (!payload || payload.userId !== CURRENT_USER_ID || payload.processId !== state.processId) return;

            if (payload.percent != null) el.progressBar.css('width', payload.percent + '%');
            if (payload.message) el.progressMessage.text(payload.message);

            if (["Completed", "Failed", "Canceled"].includes(payload.status)) {
                if (state.timerInterval) { clearInterval(state.timerInterval); state.timerInterval = null; }
                if (state.redisPollInterval) { clearInterval(state.redisPollInterval); state.redisPollInterval = null; }

                el.loadingSection.addClass('d-none');
                localStorage.removeItem('processId');
                state.processId = null;

                if (payload.status === "Completed") {
                    $('#validation-result-section').removeClass('d-none');
                    state.allRecords = payload.records || [];
                    $('#rbAll').prop('checked', true);
                    populateValidationTable(state.allRecords);

                    Swal.fire('Success', payload.message || 'Validation complete', 'success');
                } else if (payload.status === "Failed") {
                    Swal.fire('Error', payload.message || 'Validation failed', 'error');
                } else if (payload.status === "Canceled") {
                    Swal.fire('Cancelled', payload.message || 'Validation cancelled', 'info');
                }
            }
        }

        function joinBatchRoom(processId) {
            const groupName = `batch-${processId}-${CURRENT_USER_ID}`;

            state.hubs.forEach(hub => {
                if (hub.state === signalR.HubConnectionState.Connected) {
                    hub.invoke("JoinGroup", groupName)
                        .catch(err => console.error("JoinGroup failed:", err));
                } else {
                    console.warn("Hub not connected yet, skipping JoinGroup for now");
                }
            });
        }

        function stopPolling() {
            state.isPolling = false;
            clearInterval(state.redisPollInterval);
        }
        function pollProgressFromServer(processId) {
            if (!processId) return;
            API.getProgress(processId)
                .then(res => { if (res && res.data) updateProgressUI(res.data); })
                .catch(err => {
                    if (err && err.response && err.response.status === 404) {
                        console.warn('Process not found, stopping polling:', processId);
                        if (state.redisPollInterval) { clearInterval(state.redisPollInterval); state.redisPollInterval = null; }
                        el.loadingSection.addClass('d-none');
                        localStorage.removeItem('processId');
                        state.processId = null;
                        Swal.fire('Info', 'Previous process no longer exists.', 'info');
                    } else { console.error("Polling failed:", err); }
                });
        }

        function startLoader() {
            // Ambil dari localStorage kalau ada
            state.elapsedSeconds = parseInt(localStorage.getItem('elapsedSeconds') || '0');

            el.progressBar.css('width', '0%');
            el.progressMessage.text('Initializing...');
            el.timer.text(formatTime(state.elapsedSeconds));
            el.loadingSection.removeClass('d-none');

            state.timerInterval = setInterval(() => {
                state.elapsedSeconds++;
                localStorage.setItem('elapsedSeconds', state.elapsedSeconds);
                el.timer.text(formatTime(state.elapsedSeconds));
            }, 1000);
        }

        // Helper untuk format mm:ss
        function formatTime(seconds) {
            const minutes = String(Math.floor(seconds / 60)).padStart(2, '0');
            const secs = String(seconds % 60).padStart(2, '0');
            return `${minutes}:${secs}`;
        }

        function stopLoader() {
            clearInterval(state.timerInterval);
            clearInterval(state.redisPollInterval);
            el.loadingSection.addClass('d-none');
            localStorage.removeItem('elapsedSeconds');
        }


        function startPolling(processId) {
            state.redisPollInterval = setInterval(() => { pollProgressFromServer(processId); }, 5000);
        }

        /* =======================
         * SIGNALR CONNECTION
         * ======================= */
        hubUrls.forEach(url => {
            const hub = new signalR.HubConnectionBuilder()
                .withUrl(`${url}?userId=${CURRENT_USER_ID}`)
                .withAutomaticReconnect()
                .build();

            hub.on("Notify", payload => {
                state.signalRActive = true;
                stopPolling();
                updateProgressUI(payload);
            });

            hub.start().then(() => {
                state.signalRActive = true;
                stopPolling();

                if (state.processId) joinBatchRoom(state.processId);
            });

            hub.onclose(() => {
                state.signalRActive = false;
                if (state.processId) startPolling(state.processId);
            });

            state.hubs.push(hub);
        });

        // Sinkronisasi antar tab menggunakan localStorage
        window.addEventListener('storage', (e) => {
            if (e.key === 'processId') {
                state.processId = e.newValue;
                if (state.processId) {
                    el.loadingSection.removeClass('d-none');
                    startLoader();
                    startPolling(state.processId);
                } else {
                    stopLoader();
                }
            }
        });

        toastChannel.onmessage = event => updateProgressUI(event.data);

    }
}