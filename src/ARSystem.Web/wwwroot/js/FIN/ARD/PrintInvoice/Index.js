var selectedRowIds = [];
var s = Spinner.Create("#btnSearch");

$(function () {
    OnChange.Init();
    TableGrid.Init();
    ButtonOnClick.Init();
    DDL.Init();
    InputTags.Init();
});

var InputTags = {
    Init: function () {
        InputTags.InvoiceNumberTags();
    },
    invoiceNumberTags: [],
    InvoiceNumberTags: function () {
        const self = this;
        $(document).on('keydown', '#fInvoiceNumber', function (e) {
            const inputVal = $(this).val().trim();

            if ((e.ctrlKey || e.metaKey) && e.key === 'a' && !inputVal) {
                e.preventDefault();

                $('#invoiceTagsContainer .tag-item').css({
                    'background-color': '#1976d2',
                    'opacity': '0.7'
                });

                $(this).data('allSelected', true);
                return;
            }

            if ((e.key === 'Delete' || e.key === 'Backspace') && $(this).data('allSelected')) {
                e.preventDefault();
                self.invoiceNumberTags = [];
                self.RenderInvoiceTags();
                $(this).data('allSelected', false);
                return;
            }

            if ($(this).data('allSelected')) {
                $(this).data('allSelected', false);
                $('#invoiceTagsContainer .tag-item').css({
                    'background-color': '#0d47a1',
                    'opacity': '1'
                });
            }

            $(document).on('click', '#fInvoiceNumber', function () {
                if ($(this).data('allSelected')) {
                    $(this).data('allSelected', false);
                    $('#invoiceTagsContainer .tag-item').css({
                        'background-color': '#0d47a1',
                        'opacity': '1'
                    });
                }
            });

            if ((e.key === 'Enter' || e.key === ',' || e.key === ';') && inputVal) {
                e.preventDefault();

                const values = inputVal
                    .split(/[,;]/)
                    .map(v => v.trim())
                    .filter(v => v.length > 0);

                let addedCount = 0;
                let skippedDuplicate = 0;
                let exceededLimit = false;

                values.forEach(function (cleanVal) {
                    if (self.invoiceNumberTags.length < 10) {
                        if (!self.invoiceNumberTags.includes(cleanVal)) {
                            self.invoiceNumberTags.push(cleanVal);
                            addedCount++;
                        } else {
                            skippedDuplicate++;
                        }
                    } else {
                        exceededLimit = true;
                    }
                });

                if (addedCount > 0) {
                    self.RenderInvoiceTags();
                }
                if (exceededLimit) {
                    alert('Maximum 10 invoice numbers allowed');
                }
                $(this).val('');
            }
            else if (e.key === 'Backspace' && !inputVal && self.invoiceNumberTags.length > 0) {
                self.invoiceNumberTags.pop();
                self.RenderInvoiceTags();
            }
        });

        $(document).on('paste', '#fInvoiceNumber', function (e) {
            e.preventDefault();

            const pastedText = (e.originalEvent.clipboardData || window.clipboardData).getData('text');

            const values = pastedText
                .split(/[,;\n\r\t]/)
                .map(v => v.trim())
                .filter(v => v.length > 0);

            let addedCount = 0;
            let skippedDuplicate = 0;
            let exceededLimit = false;

            values.forEach(function (cleanVal) {
                if (self.invoiceNumberTags.length < 10) {
                    if (!self.invoiceNumberTags.includes(cleanVal)) {
                        self.invoiceNumberTags.push(cleanVal);
                        addedCount++;
                    } else {
                        skippedDuplicate++;
                    }
                } else {
                    exceededLimit = true;
                }
            });

            if (addedCount > 0) {
                self.RenderInvoiceTags();
            }

            if (exceededLimit) {
                alert(`Maximum 100 invoice numbers allowed. Added ${addedCount} items.`);
            }
        });
    },
    RenderInvoiceTags: function () {
        const self = this;
        const $tagsContainer = $('#invoiceTagsContainer');
        $tagsContainer.empty();

        this.invoiceNumberTags.forEach(function (tag, index) {
            const $tag = $(`
            <span class="badge tag-item" style="font-size: 13px; padding: 6px 10px; display: inline-flex; align-items: center; gap: 6px; border-radius: 8px; max-width: 100%; word-break: break-word; flex-shrink: 0;">
                <span style="max-width: 150px; overflow: hidden; text-overflow: ellipsis; white-space: nowrap;" title="${self.escapeHtml(tag)}">${self.escapeHtml(tag)}</span>
                <button type="button" class="btn-close btn-close-white btn-invoice-tag-remove" 
                        style="font-size: 9px; padding: 0; width: 12px; height: 12px; opacity: 0.8; flex-shrink: 0;" 
                        data-index="${index}"></button>
            </span>
        `);

            $tag.find('.btn-invoice-tag-remove').on('click', function () {
                const idx = $(this).data('index');
                self.invoiceNumberTags.splice(idx, 1);
                self.RenderInvoiceTags();
            });

            $tagsContainer.append($tag);
        });

        if (this.invoiceNumberTags.length >= 100) {
            $('#fInvoiceNumber').prop('disabled', true).css({
                'background-color': '#f8f9fa',
                'cursor': 'not-allowed'
            });
        } else {
            $('#fInvoiceNumber').prop('disabled', false).css({
                'background-color': '#fff',
                'cursor': 'text'
            });
        }
    },
    escapeHtml: function (text) {
        const map = {
            '&': '&amp;',
            '<': '&lt;',
            '>': '&gt;',
            '"': '&quot;',
            "'": '&#039;'
        };
        return text.replace(/[&<>"']/g, function (m) { return map[m]; });
    },
    GetInvoiceNumbers: function () {
        return this.invoiceNumberTags;
    },
    ResetInvoiceTags: function () {
        this.invoiceNumberTags = [];
        this.RenderInvoiceTags();
    }
}

var OnChange = {
    Init: function () {
        OnChange.IsTelco();
        OnChange.CreateInvoiceDate();
        OnChange.Checklist();
        OnChange.CNInvoice();
        OnChange.Parsley();
    },
    IsTelco: function () {
        $('#cbxIsTelco').on('change', function () {
            DDL.Customer();
        });
    },
    CreateInvoiceDate: function () {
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
        startDate.setDate(today.getDate() - 29);

        $("#fStartCreateInvoiceDate").val(formatDayMonthYear(startDate));
        $("#fEndCreateInvoiceDate").val(formatDayMonthYear(today));

        $("#fStartCreateInvoiceDate, #fEndCreateInvoiceDate").datepicker({
            format: "dd-M-yyyy",
            autoclose: true
        });

        $('#fStartCreateInvoiceDate, #fEndCreateInvoiceDate').on('change', function () {
            validateDateRange($('#fStartCreateInvoiceDate'), $('#fEndCreateInvoiceDate'));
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

        $("#tblPrintInvoice").off('change', '.checkboxes').on('change', '.checkboxes', function () {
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
    CNInvoice: function () {
        $('#ddlPICAType').on('change', function () {
            const selectedId = $(this).val();

            if ($(this).val()) {
                $(this).removeClass('is-invalid');
                $('#picaTypeError').addClass('d-none');
            }

            if (!selectedId) {
                $("#ddlPICADetail").empty();
                $("#ddlPICADetail").append("<option value=''>Select Category</option>");
                if ($("#ddlPICADetail").hasClass("select2-hidden-accessible")) {
                    $("#ddlPICADetail").select2('destroy');
                }
                $("#ddlPICADetail").select2({
                    placeholder: "Select PICA Detail",
                    dropdownParent: $('#modalCNInvoice')
                });
                return;
            }

            const selectedPICAType = CNInvoice.picaTypeData.find(item => item.id == selectedId && item.isActive == true);

            if (selectedPICAType) {
                const filteredCategories = CNInvoice.picaDetailData.filter(
                    x => x.mstPICATypeID == selectedId && x.isActive == true
                );

                $("#ddlPICADetail").empty();
                $("#ddlPICADetail").append("<option value=''>Select PICA Detail</option>");
                filteredCategories.forEach(({ id, description }) => {
                    $("#ddlPICADetail").append(`<option value="${id}">${description}</option>`);
                });

                if ($("#ddlPICADetail").hasClass("select2-hidden-accessible")) {
                    $("#ddlPICADetail").select2('destroy');
                }
                $("#ddlPICADetail").select2({
                    placeholder: "Select PICA Detail",
                    dropdownParent: $('#modalCNInvoice')
                });
            }
        });

        $('#ddlPICADetail').on('change', function () {
            if ($(this).val()) {
                $(this).removeClass('is-invalid');
                $('#picaDetailError').addClass('d-none');
            }
        });
    },
    Parsley: function () {
        $("#fCustomerInvoice").on("change", function () {
            if ($(this).val()) {
                $("#customerInvoiceError").remove();
            }
        })
        $("#fInvoiceStatus").on("change", function () {
            if ($(this).val()) {
                $("#invoiceStatusError").remove();
            }
        })
    }
}

var ButtonOnClick = {
    Init: function () {
        ButtonOnClick.Reset();
        ButtonOnClick.Search();
        ButtonOnClick.PrintInvoice();
        ButtonOnClick.CNInvoice();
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
            $("#customerInvoiceError").remove();
            $("#invoiceStatusError").remove();
            $("#createInvoiceDateError").remove();
            $("#fStartCreateInvoiceDate").removeClass("is-invalid");
            $("#fEndCreateInvoiceDate").removeClass("is-invalid");
            OnChange.CreateInvoiceDate();
            selectedRowIds = [];
            TableGrid.Init();
        })
    },
    Search: function () {
        $("#btnSearch").off("click").on("click", function () {
            var customerInvoice = $("#fCustomerInvoice").val();
            var invoiceStatus = $("#fInvoiceStatus").val();

            var invoiceStartDate = $("#fStartCreateInvoiceDate").val();
            var invoiceEndDate = $("#fEndCreateInvoiceDate").val();

            if ((invoiceStartDate && !invoiceEndDate) || (!invoiceStartDate && invoiceEndDate)) {
                Swal.fire({
                    icon: "warning",
                    title: "Invalid Invoice Date Range",
                    text: "Start date and end date must both be filled or both left empty."
                });
                return;
            }

            if (!invoiceStatus && !customerInvoice && !invoiceStartDate && !invoiceEndDate) {
                ValidationSearch.Customer();
                ValidationSearch.InvoiceStatus();
                ValidationSearch.CreateInvoiceDate();
                return;
            }

            if (!invoiceStatus) {
                ValidationSearch.InvoiceStatus();
            }

            if (!customerInvoice) {
                ValidationSearch.Customer();
            }

            if (!invoiceStatus || !customerInvoice) {
                return;
            }

            selectedRowIds = [];
            $('#checkParent').prop('checked', false);
            s.start();
            TableGrid.Load();
        })
    },
    PrintInvoice: function () {
        $("#btnPrint").off("click").on("click", async function () {
            const btn = Spinner.Create("#btnPrint");
            if (selectedRowIds.length === 0) {
                Swal.fire({
                    icon: 'warning',
                    title: 'No Data Selected',
                    text: 'Please select at least one row!'
                });
                return;
            }

            const checkedBoxes = $('.checkboxes:checked');
            const printStatuses = [];

            checkedBoxes.each(function () {
                const printStatus = $(this).data('printstatus');
                if (printStatus) {
                    printStatuses.push(printStatus);
                }
            });

            const uniqueStatuses = [...new Set(printStatuses)];

            if (uniqueStatuses.length > 1) {
                Swal.fire({
                    icon: 'warning',
                    title: 'Invalid Print Selected',
                    text: 'You can only print invoices with he same print status.\nPlease select invoices that are Not Yet Printed or Reprint'
                });
                return;
            }

            const confirmResult = await Swal.fire({
                title: "Are you sure want to Print?",
                text: `Total Invoice = ${selectedRowIds.length}`,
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

            var data = {
                ID: selectedRowIds
            };

            try {
                await Print.Save(data);
            } finally {
                btn.stop();
            }

            var params = {
                ListID: selectedRowIds
            };

            window.open(`/Finance/ARD/PrintInvoice/Print?params=${btoa(JSON.stringify(params))}`, "_blank");
        });
    },
    CNInvoice: function () {
        $("#btnCNInvoice").off("click").on("click", function () {
            if (selectedRowIds.length === 0) {
                Swal.fire({
                    icon: 'warning',
                    title: 'No Data Selected',
                    text: 'Please select at least one row!'
                });
                return;
            }

            $('#formReject')[0].reset();
            $('#ddlPICAType').removeClass('is-invalid');
            $('#ddlPICADetail').removeClass('is-invalid');

            $('#modalCNInvoice').modal('show');
        });

        $("#btnSubmitCNInvoice").off("click").on("click", async function () {
            const btnSubmitCNInvoice = Spinner.Create("#btnSubmitCNInvoice");
            var isValid = true;

            if (!$('#ddlPICAType').val()) {
                $('#ddlPICAType').addClass('is-invalid');
                $('#picaTypeError').removeClass('d-none');
                isValid = false;
            } else {
                $('#ddlPICAType').removeClass('is-invalid');
                $('#picaTypeError').addClass('d-none');
            }

            if (!$('#ddlPICADetail').val()) {
                $('#ddlPICADetail').addClass('is-invalid');
                $('#picaDetailError').removeClass('d-none');
                isValid = false;
            } else {
                $('#ddlPICADetail').removeClass('is-invalid');
                $('#picaDetailError').addClass('d-none');
            }

            if (!isValid) {
                return;
            }

            const confirmResult = await Swal.fire({
                title: "Are you sure want to Cancel Invoice?",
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
            btnSubmitCNInvoice.start();

            const data = {
                ID: selectedRowIds,
                PICATypeID: $('#ddlPICAType').val(),
                PICADetailID: $('#ddlPICADetail').val()
            };
            try {
                await CNInvoice.Save(data);
            } finally {
                btnSubmitCNInvoice.stop();
            }
        });
    }
}

var TableGrid = {
    Init: function () {
        $("#tblPrintInvoice").DataTable({
            "scrollX": true,
            "destroy": true,
            "filter": true,
            "order": false,
            "data": [],
            "language": {
                "emptyTable": "No data available. Please fill in the criteria and click the search button to begin."
            },
            "buttons": [
                {
                    extend: 'copy',
                    className: 'btn btn-label-secondary',
                    exportOptions: { columns: ':visible' },
                    text: '<i class="bx bx-copy me-1"></i> Copy',
                    titleAttr: 'Copy'
                },
                {
                    text: '<i class="bx bx-spreadsheet me-1"></i> Excel',
                    titleAttr: 'Export to Excel',
                    className: 'btn btn-label-secondary',
                    action: function (e, dt, node, config) {
                        TableGrid.ExportExcel();
                    }
                },
                {
                    extend: 'colvis',
                    className: 'btn btn-label-secondary',
                    text: '<i class="bx bx-columns me-1"></i> Column',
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

        var tblPrintInvoice = $("#tblPrintInvoice").DataTable({
            "scrollX": true,
            "orderCellsTop": true,
            "deferRender": true,
            "processing": true,
            "serverSide": false,
            "paging": true,
            "filter": true,
            "language": {
                "emptyTable": "No data available. Please fill in the criteria and click the search button to begin."
            },
            "lengthMenu": [[10, 50, 100], ['10', '50', '100']],
            "destroy": true,
            "data": dataList,
            "buttons": [
                {
                    extend: 'copy',
                    className: 'btn btn-label-secondary',
                    exportOptions: { columns: ':visible' },
                    text: '<i class="bx bx-copy me-1"></i> Copy',
                    titleAttr: 'Copy'
                },
                {
                    text: '<i class="bx bx-spreadsheet me-1"></i> Excel',
                    titleAttr: 'Export to Excel',
                    className: 'btn btn-label-secondary',
                    action: function (e, dt, node, config) {
                        TableGrid.ExportExcel();
                    }
                },
                {
                    extend: 'colvis',
                    className: 'btn btn-label-secondary',
                    text: '<i class="bx bx-columns me-1"></i> Column',
                    titleAttr: 'Show / Hide Columns'
                }
            ],
            "columns": [
                {
                    orderable: false,
                    render: function (data, type, full, meta) {
                        if (full.errorMessage && full.errorMessage.trim() !== "") {
                            return "";
                        }

                        const includedStatuses = [9, 14, 28];
                        const isIncluded = includedStatuses.includes(full.invoiceStatusID);

                        if (isIncluded) {
                            return `<input type="checkbox" class="form-check-input checkboxes" value="${full.id}" data-printstatus="${full.printStatus}">`;
                        }
                        return "";
                    }
                },
                {
                    data: "invoiceNumber",
                    render: data => data == null ? "-" : data
                },
                { data: 'invoiceStatus' },
                { data: 'printStatus' },
                {
                    data: 'printUser',
                    render: function (data) {
                        if (data == null) return "-";
                        return data;
                    }
                },
                { data: 'companyInvoice' },
                { data: 'customerInvoice' },
                { data: 'invoiceTermType' },
                { data: "invoiceDate", render: data => data ? moment(data).format("DD-MMM-YYYY") : "-" },
                { data: 'currency' },
                {
                    data: 'ppnAmount',
                    render: function (data) {
                        if (data == null) return "Rp 0.00";

                        return "Rp " + parseFloat(data)
                            .toLocaleString('en-US', { minimumFractionDigits: 2, maximumFractionDigits: 2 });
                    }
                },
                {
                    data: 'discountAmount',
                    render: function (data) {
                        if (data == null) return "Rp 0.00";

                        return "Rp " + parseFloat(data)
                            .toLocaleString('en-US', { minimumFractionDigits: 2, maximumFractionDigits: 2 });
                    }
                },
                {
                    data: 'penaltyAmount',
                    render: function (data) {
                        if (data == null) return "Rp 0.00";

                        return "Rp " + parseFloat(data)
                            .toLocaleString('en-US', { minimumFractionDigits: 2, maximumFractionDigits: 2 });
                    }
                },
                {
                    data: 'totalInvoice',
                    render: function (data) {
                        if (data == null) return "Rp 0.00";

                        return "Rp " + parseFloat(data)
                            .toLocaleString('en-US', { minimumFractionDigits: 2, maximumFractionDigits: 2 });
                    }
                },
                {
                    data: 'pphType',
                    render: data => data == null ? "-" : data
                }
            ],
            "columnDefs": [
                { 'targets': '_all', 'className': 'dt-center', 'visible': true },
            ],
            "dom": "<'row'<'col-md-6 col-sm-12'l><'col-md-6 col-sm-12 text-end'<'d-flex flex-column align-items-end'<'dt-buttons-wrap mb-2'B><f>>>>" +
                "r<'table-scrollable't>" +
                "<'row'<'col-md-5 col-sm-12'i><'col-md-7 col-sm-12 text-end'p>>",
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
                    $("#tblPrintInvoice")[0].scrollIntoView({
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
        const params = {
            InvoiceStatus: $("#fInvoiceStatus option:selected").text(),
            CompanyInvoice: $("#fCompanyInvoice").val(),
            CustomerInvoice: $("#fCustomerInvoice").val(),
            StartDateInvoice: $("#fStartCreateInvoiceDate").val(),
            EndDateInvoice: $("#fEndCreateInvoiceDate").val(),
            InvoiceTermType: $("#fInvoiceTermType option:selected").text(),
            InvoiceNumberList: InputTags.GetInvoiceNumbers()
        };
        window.open(`/Finance/ARD/PrintInvoice/ExportExcel?params=${btoa(JSON.stringify(params))}`, "_blank");
    }
}

var Print = {
    Save: async function (data) {
        try {
            const response = await API.Print(data);
            const message = response.message;
            const actionUrl = "/Finance/ARD/ChecklistInvoice";

            let htmlMessage = `${message}`;

            if (actionUrl) {
                htmlMessage += `
                    <br/>
                    you can continue to the<a href="${actionUrl}" class="fw-bold text-primary"> Checklist Invoice </a> menu`;
            }

            Swal.fire({
                icon: "success",
                title: "Success",
                html: htmlMessage,
                confirmButtonText: "OK"
            }).then(() => {
                TableGrid.Load();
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

var CNInvoice = {
    Save: async function (data) {
        API.CNInvoice(data).then(ResponseApi => {
            Swal.fire({
                icon: 'success',
                title: 'Invoice Successfully Cancelled',
                html: ResponseApi.message
            }).then(() => {
                $('#modalCNInvoice').modal('hide');
                TableGrid.Load();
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
        await DDL.InvoiceStatus();
        await DDL.Company();
        await DDL.Customer();
        await DDL.InvoiceTermType();
        await DDL.PICAType();
        await DDL.PICADetail();
    },
    InvoiceStatus: async function () {
        try {
            const apiResponse = await API.GetInvoiceStatusList();
            $("#fInvoiceStatus").empty().append("<option></option>");
            apiResponse.data.forEach(({ id, activityStatusName }) => {
                $("#fInvoiceStatus").append(`<option value="${id}">${activityStatusName}</option>`);
            });
            $("#fInvoiceStatus").select2({ placeholder: "Select Invoice Status" });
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
    InvoiceTermType: async function () {
        try {
            const apiResponse = await API.GetInvoiceTermTypeList();
            $("#fInvoiceTermType").empty().append("<option></option>");
            apiResponse.data.forEach(({ id, description }) => {
                $("#fInvoiceTermType").append(`<option value="${id}">${description}</option>`);
            });
            $("#fInvoiceTermType").select2({ placeholder: "Select Invoice Term Type" });
        } catch (e) { }
    },
    PICAType: async function () {
        try {
            const apiResponse = await API.GetPICATypeList();
            CNInvoice.picaTypeData = apiResponse.data;
            $("#ddlPICAType").empty().append("<option></option>");
            apiResponse.data.filter(x => x.id >= 10 && x.id <= 11 && x.isActive == true).forEach(({ id, description }) => {
                $("#ddlPICAType").append(`<option value="${id}">${description}</option>`);
            });
            $("#ddlPICAType").select2({
                dropdownParent: $("#modalCNInvoice"),
                placeholder: "Select PICA Type"
            });
        } catch (e) { }
    },
    PICADetail: async function () {
        try {
            const apiResponse = await API.GetPICADetailList();
            CNInvoice.picaDetailData = apiResponse.data;
            $("#ddlPICADetail").empty().append("<option></option>");
            apiResponse.data.filter(x => x.isActive == true).forEach(({ id, description }) => {
                $("#ddlPICADetail").append(`<option value="${id}">${description}</option>`);
            });
            $("#ddlPICADetail").select2({
                dropdownParent: $("#modalCNInvoice"),
                placeholder: "Select PICA Detail"
            });
        } catch (e) { }
    }
}

var API = {
    GetInvoiceStatusList: async function () {
        try {
            const response = await apiCall("TBIGSYSDB01_TBGARSystem", "/mstARActivityStatus/GetPrintInvoiceStatus");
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
    GetInvoiceTermTypeList: async function () {
        try {
            const response = await apiCall("TBIGSYSDB01_TBGARSystem", "/mstInvoiceTermType");
            return response;
        } catch (error) {
            throw error.cause.errors[0];
        }
    },
    GetPICATypeList: async function () {
        try {
            const response = await apiCall("TBIGSYSDB01_TBGARSystem", "/mstPICAType");
            return response;
        } catch (error) {
            throw error.cause.errors[0];
        }
    },
    GetPICADetailList: async function () {
        try {
            const response = await apiCall("TBIGSYSDB01_TBGARSystem", "/mstPICADetail");
            return response;
        } catch (error) {
            throw error.cause.errors[0];
        }
    },
    GetGrid: async function () {
        try {
            const params = {
                InvoiceStatus: $("#fInvoiceStatus option:selected").text(),
                CompanyInvoice: $("#fCompanyInvoice").val(),
                CustomerInvoice: $("#fCustomerInvoice").val(),
                StartDateInvoice: $("#fStartCreateInvoiceDate").val(),
                EndDateInvoice: $("#fEndCreateInvoiceDate").val(),
                InvoiceTermType: $("#fInvoiceTermType option:selected").text(),
                InvoiceNumberList: InputTags.GetInvoiceNumbers()
            };
            const response = await apiCall("ARD", "/PrintInvoice/Grid", "POST", params);
            return response;
        } catch (error) {
            Common.Alert.Error(error.cause.errors[0] || error);
        }
    },
    Print: async function (data) {
        try {
            const response = await apiCall("ARD", "/PrintInvoice/Print", "POST", data);
            return response;
        } catch (error) {
            throw error.cause.errors[0];
        }
    },
    CNInvoice: async function (data) {
        try {
            const response = await apiCall("ARD", "/PrintInvoice/CNInvoice", "POST", data);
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
    Customer: function () {
        $("#fCustomerInvoice")
            .addClass("is-invalid");

        $("#customerInvoiceError").remove();
        $("#fCustomerInvoice")
            .closest('.col-md-8')
            .append('<span id="customerInvoiceError" class="text-danger">Please select Customer Invoice!</span>');
    },
    InvoiceStatus: function () {
        $("#fInvoiceStatus")
            .addClass("is-invalid");

        $("#invoiceStatusError").remove();
        $("#fInvoiceStatus")
            .closest('.col-md-8')
            .append('<span id="invoiceStatusError" class="text-danger">Please select Invoice Status!</span>');
    },
    CreateInvoiceDate: function () {
        const $start = $("#fStartCreateInvoiceDate");
        const $end = $("#fEndCreateInvoiceDate");

        $start.removeClass("is-invalid");
        $end.removeClass("is-invalid");
        $("#createInvoiceDateError").remove();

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
                .append('<span id="createInvoiceDateError" class="text-danger">Please input Create Invoice Date range!</span>');
            return;
        }

        const startDate = new Date($start.val());
        const endDate = new Date($end.val());

        if (startDate > endDate) {
            $start
                .closest('.col-md-8')
                .append('<span id="createInvoiceDateError" class="text-danger">Start date must be earlier than end date!</span>');
        }
    }
}

function validateDateRange(fromInput, toInput) {
    const fromVal = $(fromInput).val();
    const toVal = $(toInput).val();

    if (!fromVal || !toVal) return true;

    const fromDate = new Date(fromVal);
    const toDate = new Date(toVal);

    const start = new Date(fromDate.getFullYear(), fromDate.getMonth(), fromDate.getDate());
    const end = new Date(toDate.getFullYear(), toDate.getMonth(), toDate.getDate());

    if (start > end) {
        Swal.fire({
            icon: 'warning',
            title: 'Invalid range date',
            text: 'End Date must not be less than the Start Date.'
        });
        $(toInput).val("");
        return false;
    }

    const diffDays = Math.floor((end - start) / (1000 * 60 * 60 * 24)) + 1;

    if (diffDays > 30) {
        Swal.fire({
            icon: 'warning',
            title: 'Out of range',
            text: 'Create Invoice Date range cannot exceed 30 days'
        });
        $(toInput).val("");
        return false;
    }

    return true;
}