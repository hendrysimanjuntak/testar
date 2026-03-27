const InputPaymentSingleModule = (() => {
    // ========================================
    // STATE MANAGEMENT
    // ========================================
    const state = {
        helperInitialized: false,
        resultInitialized: false,
        invoiceTable: null,
        documentTable: null,
        modalInstance: null,
        lastProcessedInvoiceId: null
    };

    // ========================================
    // CONSTANTS
    // ========================================
    const SELECTORS = {
        // Buttons
        btnInvoiceNumber: '#btnInvoiceNumber',
        btnDownloadReceipt: '#btnDownloadReceipt',
        btnSubmit: '#btnSubmit',

        // Modals & Tables
        modalInvoice: '#modalInvoiceNumber',
        tblInvoice: '#tblInvoiceNumber',
        tblDocumentPayment: '#tblDocumentPayment',

        // Inputs
        tbInvoiceNumber: '#tbInvoiceNumber',
        receiptDateGroup: '.receipt-date-group',
        startDate: '#startDate',
        endDate: '#endDate',
        paidDate: '#dpPaidDate',

        // Radio buttons
        rbPaymentType: 'input[name="rbPaymentType"]',

        // Dropdowns
        ddlPPHType: '#ddlPPHType',

        // Checkboxes
        selectDocCheckbox: '.select-doc-checkbox',

        //input amount
        cbPPNExpired: '#cbPPNExpired',
        tbPPNExpiredAmount: '#tbPPNExpiredAmount',
        tbDealAmount: '#tbDealAmount',
        tbPaidAmount: '#tbPaidAmount',
        tbRTGSAmount: '#tbRTGS',
        tbWAPUAmount: '#tbWAPU',
        tbRoundingAmount: '#tbRounding',
        tbPenaltyAmount: '#tbPenalty',
        tbBalanceAmount: '#tbBalance',   
        tbPaymentType: '#tbPaymentType',
        tbTotalInvoiceIncludeTax: '#tbTotalInvoiceIncludeTax'
    };

    const CONFIG = {
        maxDateRange: 30,
        dateFormat: 'dd-M-yyyy'
    };

    const API_ENDPOINTS = {
        getInvoiceList: '/ARPayment/Grid/GetListInvoiceNumberSingle',
        getDocumentReceipt: '/ARPayment/Document/GetDocumentReceipt',
        getAmountDetail: '/ARPayment/AmountDetailInvoice/GetAmountDetailInvoice',
        getDocumentPaymentList: '/ARPayment/Document/GetDucumentPaymentList',
        getPPHType: '/mstPPH',
        submitPaymentSingle: '/ARPayment/ARPaymentRequest/SubmitSingle',
    };

    // ========================================
    // API CALLS
    // ========================================
    const API = {
        async getInvoiceList(params) {
            const response = await apiCall('ARR', API_ENDPOINTS.getInvoiceList, 'POST', params);
            return response?.data || [];
        },

        async getDocumentReceiptUrl(invoiceID) {
            const url = `${API_ENDPOINTS.getDocumentReceipt}?InvoiceID=${invoiceID}`;
            const response = await apiCall('ARR', url);
            return response.data;
        },

        async getAmountDetailInvoice(invoiceID) {
            const url = `${API_ENDPOINTS.getAmountDetail}?InvoiceID=${invoiceID}`;
            const response = await apiCall('ARR', url);
            return response.data;
        },

        async getPPHType() {
            const orderBy = encodeURIComponent('id asc');
            const url = `${API_ENDPOINTS.getPPHType}?orderBy=${orderBy}`;
            const response = await apiCall('TBIGSYSDB01_TBGARSystem', url);
            return response.data;
        },

        async getDocumentPaymentList(payload) {
            const response = await apiCall('ARR', API_ENDPOINTS.getDocumentPaymentList, 'POST', payload);
            return response?.data || {};
        },
        async submitPaymentSingle(payload) {
            return await apiCall('ARR', API_ENDPOINTS.submitPaymentSingle, 'POST', payload);
        }
    };

    // ========================================
    // HELPERS
    // ========================================
    const UIHelpers = {
        setButtonLoading(selector, isLoading) {
            const $button = $(selector);

            if (isLoading) {
                $button
                    .data('text', $button.html())
                    .prop('disabled', true)
                    .html('<span class="spinner-border spinner-border-sm me-2"></span>Loading...');
            } else {
                $button
                    .prop('disabled', false)
                    .html($button.data('text'));
            }
        },

        fixDataTableAlignment(dataTable) {
            if (!dataTable) return;

            setTimeout(() => {
                dataTable.columns.adjust().draw(false);
            }, 100);
        },

        moveModalToBody(modalSelector) {
            const $modal = $(modalSelector);

            if ($modal.length && !$modal.parent().is('body')) {
                $('body').append($modal);
            }
        }
    };

    const getSelectedPPHValue = () => {
        const $opt = $(SELECTORS.ddlPPHType).find(':selected');
        return toNumber($opt.data('pph-value'));
    };

    const PPNExpiredHelper = {
        initToggle() {
            const $checkbox = $(SELECTORS.cbPPNExpired);
            const $amountGroup = $(SELECTORS.tbPPNExpiredAmount).closest('.form-group');

            if (!$checkbox.length || !$amountGroup.length) return;

            const toggle = () => {
                if ($checkbox.is(':checked')) {
                    $amountGroup.show();
                } else {
                    $amountGroup.hide();
                }
            };

            toggle();

            $checkbox
                .off('change.ppnExpired')
                .on('change.ppnExpired', toggle);
        },

        reset() {
            $(SELECTORS.cbPPNExpired).prop('checked', false);
            $(SELECTORS.tbPPNExpiredAmount)
                .val('')
                .closest('.form-group')
                .hide();
        }
    };

    const AmountInputHelper = {
        init() {
            $(document)
                .off('input.amount', '.amount-input')
                .on('input.amount', '.amount-input', function () {
                    let raw = this.value.replace(/[^0-9.]/g, '');
                    const parts = raw.split('.');
                    if (parts.length > 2) {
                        raw = parts[0] + '.' + parts.slice(1).join('');
                    }

                    this.value = raw;
                })

                .off('blur.amount', '.amount-input')
                .on('blur.amount', '.amount-input', function () {
                    if (!this.value) {
                        this.value = '0.00';
                        return;
                    }

                    this.value = Common.Format.CommaSeparationUS(this.value);
                });
        }
    };

    const toNumber = val => {
        if (!val) return 0;

        const cleaned = val
            .toString()
            .replace(/,/g, '')
            .trim();

        const n = parseFloat(cleaned);
        return isNaN(n) ? 0 : n;
    };

    const initAmountDefaults = () => {
        [
            SELECTORS.tbPaidAmount,
            SELECTORS.tbRTGSAmount,
            SELECTORS.tbWAPUAmount,
            SELECTORS.tbRoundingAmount,
            SELECTORS.tbPenaltyAmount,
            SELECTORS.tbPPNExpiredAmount
        ].forEach(selector => {
            const $el = $(selector);
            if (!$el.val() || isNaN(toNumber($el.val()))) {
                $el.val('0.00');
            }
        });
    };

    const calculatePPHAmount = () => {
        const pphValue = getSelectedPPHValue(); // dari data-pph-value
        const subTotal = toNumber($('#tbSubTotal').val());

        const pphAmount = pphValue * subTotal;

        $('#tbPPHAmount').val(
            Common.Format.CommaSeparationUS(pphAmount.toFixed(2))
        );
    };


    const calculateBalanceAndPaymentType = () => {
/*        const dealAmount = toNumber($(SELECTORS.tbDealAmount).val());*/
        const TotalInvoiceIncludeTax = toNumber($(SELECTORS.tbTotalInvoiceIncludeTax).val());
        const paid = toNumber($(SELECTORS.tbPaidAmount).val());
        const rtgs = toNumber($(SELECTORS.tbRTGSAmount).val());
        const wapu = toNumber($(SELECTORS.tbWAPUAmount).val());
        const rounding = toNumber($(SELECTORS.tbRoundingAmount).val());
        const penalty = toNumber($(SELECTORS.tbPenaltyAmount).val());

        //const isPpnExpired = $(SELECTORS.cbPPNExpired).is(':checked');
        //const ppnExpiredAmount = isPpnExpired
        //    ? toNumber($(SELECTORS.tbPPNExpiredAmount).val())
        //    : 0;
        //rumus
        const balance = TotalInvoiceIncludeTax - (
            paid +
            rtgs +
            wapu +
            rounding +
            penalty 
        );

        $(SELECTORS.tbBalanceAmount).val(
            Common.Format.CommaSeparationUS(balance.toFixed(2))
        );

        const paymentType =
            balance > 50
                ? 'PARTIAL'
                : balance < -50
                    ? 'OVERPAID'
                    : 'FULL';

        $(SELECTORS.tbPaymentType).val(paymentType);
    };

    const bindCalculationEvents = () => {
        $(document)
            .off('input.paymentCalc change.paymentCalc')
            .on('input.paymentCalc change.paymentCalc', `
            ${SELECTORS.tbPaidAmount},
            ${SELECTORS.tbRTGSAmount},
            ${SELECTORS.tbWAPUAmount},
            ${SELECTORS.tbRoundingAmount},
            ${SELECTORS.tbPenaltyAmount},
            ${SELECTORS.tbPPNExpiredAmount},
            ${SELECTORS.cbPPNExpired}
        `, calculateBalanceAndPaymentType);
    };

    const buildSubmitPayload = () => {
        if (!state.selectedInvoice?.id) {
            throw new Error('Invoice not selected');
        }
        console.log('state.selectedDocument', state.selectedDocument)
        if (!state.selectedDocument) {
            Swal.fire({
                icon: 'warning',
                title: 'Document Payment is required',
                text: 'Please select at least one document payment before submitting',
                confirmButtonText: 'Ok'
            });
            return null;
        }

        return {
            InvoiceID: state.selectedInvoice.id,
            DocumentPayment: state.selectedDocument.DocumentPayment,
            CompanyCode: state.selectedDocument.CompanyCode,
            Currency: $('#tbCurrency').val(),

            PaidDate: moment($(SELECTORS.paidDate).val(), 'DD-MMM-YYYY')
                .format('YYYY-MM-DD'),

            PaidAmount: toNumber($(SELECTORS.tbPaidAmount).val()),
            RoundingAmount: toNumber($(SELECTORS.tbRoundingAmount).val()),
            WAPUAmount: toNumber($(SELECTORS.tbWAPUAmount).val()),
            RTGSAmount: toNumber($(SELECTORS.tbRTGSAmount).val()),
            PenaltyAmount: toNumber($(SELECTORS.tbPenaltyAmount).val()),

            IsPPNExpired: $(SELECTORS.cbPPNExpired).is(':checked'),
            PPNExpiredAmount: $(SELECTORS.cbPPNExpired).is(':checked')
                ? toNumber($(SELECTORS.tbPPNExpiredAmount).val())
                : 0,

            PaymentType: $(SELECTORS.tbPaymentType).val(),

            PPHTypeID: $(SELECTORS.ddlPPHType).val()
                ? parseInt($(SELECTORS.ddlPPHType).val())
                : 0
        };
    };


    // ========================================
    // DATE PICKER INITIALIZATION
    // ========================================
    const DatePicker = {
        destroyIfExists($element) {
            if ($element.data('datepicker')) {
                $element.datepicker('destroy');
            }
        },

        initReceiptDatePicker() {
            const $startDate = $(SELECTORS.startDate);
            const $endDate = $(SELECTORS.endDate);

            this.destroyIfExists($startDate);
            this.destroyIfExists($endDate);

            const today = new Date();
            today.setHours(0, 0, 0, 0);

            let suppressEvent = false;
            $startDate.add($endDate)
                .prop('readonly', true)
                .css('background-color', '#fff');

            $startDate.datepicker({
                format: CONFIG.dateFormat,
                autoclose: true,
                todayHighlight: true,
                endDate: today
            }).on('changeDate', (e) => {
                if (suppressEvent) return;

                const startDate = e.date || $startDate.datepicker('getDate');
                if (!startDate) return;

                suppressEvent = true;

                const calculatedEndDate = new Date(startDate);
                calculatedEndDate.setDate(startDate.getDate() + CONFIG.maxDateRange);

                const endDate = calculatedEndDate > today ? today : calculatedEndDate;
                $endDate.datepicker('update', endDate);

                suppressEvent = false;
            });

            // Initialize end date picker
            $endDate.datepicker({
                format: CONFIG.dateFormat,
                autoclose: true,
                todayHighlight: true,
                endDate: today
            }).on('changeDate', (e) => {
                if (suppressEvent) return;

                const endDate = e.date || $endDate.datepicker('getDate');
                if (!endDate) return;

                suppressEvent = true;

                const calculatedStartDate = new Date(endDate);
                calculatedStartDate.setDate(endDate.getDate() - CONFIG.maxDateRange);
                $startDate.datepicker('update', calculatedStartDate);

                suppressEvent = false;
            });

            // Set initial values
            suppressEvent = true;

            const initialEnd = new Date(today);
            const initialStart = new Date(today);
            initialStart.setDate(today.getDate() - CONFIG.maxDateRange);

            $endDate.datepicker('update', initialEnd);
            $startDate.datepicker('update', initialStart);

            suppressEvent = false;
        },

        initPaidDatePicker() {
            const $paidDate = $(SELECTORS.paidDate);

            if (!$paidDate.length || $paidDate.data('datepicker')) return;

            $paidDate.datepicker({
                format: CONFIG.dateFormat,
                autoclose: true,
                todayHighlight: true
            });

            $paidDate.datepicker('setDate', new Date());
        }
    };

    // ========================================
    // INVOICE OPERATIONS
    // ========================================
    const InvoiceOperations = {
        fillInvoiceInformation(invoice) {
            if (!invoice) return;

            const fields = {
                '#CompanyInvoiceHistory': invoice.companyInvoice,
                '#CustomerInvoiceHistory': invoice.customerInvoice,
                '#InvoiceNumberHistory': invoice.invoiceNumber,
                '#PICInternalHistory': invoice.picInternal,
                '#PaymentBankHistory': invoice.paymentBank
            };

            Object.entries(fields).forEach(([selector, value]) => {
                $(selector).text(value ?? '-');
            });

            const receiptDate = invoice.receiptDate
                ? Common.Format.ConvertJSONDate(invoice.receiptDate)
                : '-';
            $('#ReceiptDateHistory').text(receiptDate);
        },

        getInvoiceTableColumns() {
            return [
                {
                    data: null,
                    orderable: false,
                    className: 'text-center',
                    render: () => `
                        <button class="btn btn-primary btnSelectInvoice px-2 py-1">
                            <i class="fa fa-plus"></i>
                        </button>`
                },
                { data: 'invoiceStatus' },
                { data: 'invoiceNumber' },
                { data: 'invoiceTemp' },
                {
                    data: 'invoiceDate',
                    render: (date) => Common.Format.ConvertJSONDate(date)
                },
                { data: 'invoiceTermType' },
                { data: 'companyInvoice' },
                { data: 'customerInvoice' },
                { data: 'agingDays' },
                { data: 'picInternal' },
                { data: 'pphType' },
                { data: 'isPPNExpired', visible: false },
                { data: 'ppnExpiredAmount', visible: false },
                { data: 'ppnExpiredAmount' },
                { data: 'penaltyAmount' },
                { data: 'totalInvoice' },
                { data: 'receiptDate', visible: false },
                { data: 'paymentBank', visible: false }
            ];
        },

        initInvoiceTable() {
            if (state.invoiceTable) return;

            state.invoiceTable = $(SELECTORS.tblInvoice).DataTable({
                processing: true,
                autoWidth: false,
                scrollX: true,
                responsive: false,
                columns: this.getInvoiceTableColumns()
            });

            this.attachInvoiceSelectionHandler();
        },

        attachInvoiceSelectionHandler() {
            $(document).on('click', '.btnSelectInvoice', function () {
                const $row = $(this).closest('tr');
                const actualRow = $row.hasClass('child') ? $row.prev() : $row;
                const rowData = state.invoiceTable.row(actualRow).data();

                if (!rowData) return;

                InvoiceOperations.selectInvoice(rowData);
            });
        },

        selectInvoice(invoiceData) {
            reset();

            state.selectedInvoice = invoiceData;

            this.fillInvoiceInformation(invoiceData);
            $(SELECTORS.tbInvoiceNumber).val(invoiceData.invoiceNumber);

            state.modalInstance?.hide();
        },

        async loadInvoiceGrid() {
            const params = {
                invoiceNumber: $(SELECTORS.tbInvoiceNumber).val(),
                startDate: $(SELECTORS.startDate).val(),
                endDate: $(SELECTORS.endDate).val()
            };

            const response = await API.getInvoiceList(params);
            const invoices = response.data || [];

            state.invoiceTable.clear().rows.add(invoices).draw();
        },

        async openInvoicePopup() {
            this.initInvoiceTable();
            await this.loadInvoiceGrid();

            const modalElement = document.querySelector(SELECTORS.modalInvoice);

            if (!state.modalInstance) {
                state.modalInstance = new bootstrap.Modal(modalElement, {
                    backdrop: 'static',
                    keyboard: true
                });

                modalElement.addEventListener('shown.bs.modal', () => {
                    UIHelpers.fixDataTableAlignment(state.invoiceTable);
                });
            }

            state.modalInstance.show();
        }
    };

    // ========================================
    // DOCUMENT PAYMENT OPERATIONS
    // ========================================
    const DocumentPaymentOperations = {
        getDocumentTableColumns() {
            return [
                {
                    data: null,
                    orderable: false,
                    width: '40px',
                    className: 'text-center',
                    render: (_, __, row) => `
                        <input type="checkbox" 
                               class="select-doc-checkbox"
                               data-id="${row.documentPayment}"
                               style="transform:scale(1.3)">
                    `
                },
                { data: 'documentPayment', width: '150px' },
                { data: 'companyCode', width: '100px' },
                {
                    data: 'paymentReceivedDate',
                    width: '120px',
                    render: (date) => Common.Format.ConvertJSONDate(date)
                },
                { data: 'currency', width: '60px' },
                {
                    data: 'actualTotalPayment',
                    width: '120px',
                    render: (amount) => amount?.toLocaleString()
                },
                { data: 'bankName', width: '150px' },
                { data: 'accountNumber', width: '120px' },
                { data: 'description', width: '250px' }
            ];
        },

        async fetchDocumentData(datatableParams, callback) {
            try {
                const invoiceID = state.selectedInvoice?.id;
                const companyID = state.selectedInvoice?.companyInvoiceID;

                if (!companyID || !invoiceID) {
                    callback({ data: [], recordsTotal: 0, recordsFiltered: 0 });
                    return;
                }

                const payload = this.buildPayload(datatableParams, invoiceID, companyID);
                const response = await API.getDocumentPaymentList(payload);
                const documents = response.data || [];

                callback({
                    data: documents,
                    recordsTotal: response.recordsTotal || documents.length,
                    recordsFiltered: response.recordsFiltered || documents.length
                });

            } catch (error) {
                console.error('Failed to load document payments', error);
                callback({ data: [], recordsTotal: 0, recordsFiltered: 0 });
            }
        },

        buildPayload(datatableParams, invoiceID, companyID) {
            return {
                Draw: datatableParams.draw,
                Start: datatableParams.start,
                Length: datatableParams.length,
                Search: { Value: datatableParams.search?.value || '' },
                Order: datatableParams.order.map(order => ({
                    Column: order.column,
                    Dir: order.dir
                })),
                Columns: datatableParams.columns.map(col => ({
                    Data: col.data,
                    Name: col.name,
                    Searchable: col.searchable,
                    Orderable: col.orderable,
                    Search: { Value: col.search.value || '' }
                })),
                InvoiceID: invoiceID,
                CompanyID: companyID
            };
        },

        handleRowCallback(row, data) {
            const $row = $(row);
            const $checkbox = $row.find(SELECTORS.selectDocCheckbox);
            const selectedDoc = state.selectedDocument?.DocumentPayment;
            const currentDoc = data.documentPayment;
            const isSelected = selectedDoc === currentDoc;

            $checkbox.prop('checked', isSelected);
            $checkbox.prop('disabled', selectedDoc && !isSelected);
            $row.toggleClass('row-selected', isSelected);
        },

        initDocumentPaymentTable() {
            if (state.documentTable) return;

            state.selectedDocument = null;

            state.documentTable = $(SELECTORS.tblDocumentPayment).DataTable({
                processing: true,
                serverSide: true,
                scrollX: true,
                autoWidth: false,
                fixedHeader: true,
                ajax: (data, callback) => this.fetchDocumentData(data, callback),
                columns: this.getDocumentTableColumns(),
                rowCallback: (row, data) => this.handleRowCallback(row, data),
                drawCallback: function () {
                    this.api().columns.adjust();
                },
                initComplete: function () {
                    setTimeout(() => this.api().columns.adjust(), 150);
                }
            });

            this.attachDocumentSelectionHandler();
        },

        attachDocumentSelectionHandler() {
            $(document)
                .off('change', SELECTORS.selectDocCheckbox)
                .on('change', SELECTORS.selectDocCheckbox, function () {
                    const rowData = state.documentTable.row($(this).closest('tr')).data();
                    console.log("rowData", rowData)
                    state.selectedDocument = this.checked
                        ? {
                            DocumentPayment: rowData.documentPayment,
                            CompanyCode: rowData.companyCode,
                            PaymentDate: rowData.paymentReceivedDate,
                            BankAccountNumber: rowData.accountNumber,
                            TotalPayment: rowData.actualTotalPayment
                        }
                        : null;

                    state.documentTable.draw(false); 
                });
        }
    };

    // ========================================
    // PPH TYPE OPERATIONS
    // ========================================
    const PPHTypeOperations = {
        fillPPHTypeDropdown(data, selectedPphTypeId) {
            const $dropdown = $(SELECTORS.ddlPPHType);

            if ($dropdown.hasClass('select2-hidden-accessible')) {
                $dropdown.select2('destroy');
            }

            $dropdown.empty().append('<option></option>');

            (data || []).forEach(item => {
                const displayText = item.pphType ?? item.pphName;
                $dropdown.append(`
                    <option 
                        value="${item.id}" 
                        data-pph-value="${item.pphValue ?? 0}">
                        ${displayText}
                    </option>
                `);
            });

            $dropdown.select2({
                width: '100%',
                placeholder: 'Select PPH Type',
                allowClear: true
            });

            if (selectedPphTypeId) {
                $dropdown
                    .val(selectedPphTypeId)
                    .trigger('change.select2');
            }
            $(document)
                .off('change.pphType', SELECTORS.ddlPPHType)
                .on('change.pphType', SELECTORS.ddlPPHType, function () {
                    calculatePPHAmount();
                    calculateBalanceAndPaymentType();
                });

        },

        async loadPPHType(selectedPphTypeId = null) {
            try {
                const data = await API.getPPHType();
                this.fillPPHTypeDropdown(data, selectedPphTypeId);
            } catch (error) {
                console.error('Failed to load PPH Type', error);
            }
        }
    };

    // ========================================
    // AMOUNT DETAIL OPERATIONS
    // ========================================
    const AmountDetailOperations = {
        fillAmountDetailInvoice(data) {
            console.log('data', data)
            if (!data) return;

            $('#tbCurrency').val(data.currency ?? '');

            const numericFields = {
                '#tbSubTotal': data.subTotal,
                '#tbDPPAmount': data.dppAmount,
                '#tbVAT': data.vat,
                '#tbPPHAmount': data.pphAmount,
                '#tbPenaltyAfterTaxAmount': data.penaltyAfterTaxAmount,
                '#tbDealAmount': data.dealAmount,
                '#tbPartialPaid': data.partialPaid,
                '#tbBalanceInvoice': data.balanceInvoice,
                '#tbTotalInvoiceIncludeTax': data.totalInvoiceIncludeTax
            };

            Object.entries(numericFields).forEach(([selector, value]) => {
                $(selector).val(Common.Format.CommaSeparationUS(value ?? 0));
            });

            const isPPNExpired = data.isPPNExpired ?? false;
            const ppnExpiredAmount = data.ppnExpiredAmount ?? 0;

            $(SELECTORS.cbPPNExpired).prop('checked', isPPNExpired);

            $(SELECTORS.tbPPNExpiredAmount).val(
                Common.Format.CommaSeparationUS(ppnExpiredAmount)
            );

            $(SELECTORS.cbPPNExpired).trigger('change');

            return data.pphTypeID ?? null;
        }
    };

    // ========================================
    // DOWNLOAD OPERATIONS
    // ========================================
    const DownloadOperations = {
        initDownloadButton() {
            const $button = $(SELECTORS.btnDownloadReceipt);

            $button.off('click').on('click', function (e) {
                e.preventDefault();

                const url = $(this).attr('href');
                if (url && url !== '#') {
                    window.open(apiStorage('ARR', url), '_blank');
                }
            });
        },

        async setupDownloadButton() {
            const $button = $(SELECTORS.btnDownloadReceipt);
            $button.prop('disabled', true).attr('href', '#');

            if (!state.selectedInvoice?.id) return;

            try {
                const receiptData = await API.getDocumentReceiptUrl(state.selectedInvoice.id);
                const receiptUrl = receiptData?.filePath;

                if (receiptUrl) {
                    $button.attr('href', receiptUrl).prop('disabled', false);
                }
            } catch (error) {
                console.error('Failed to load receipt document', error);
            }
        }
    };

    // ========================================
    // SUBMIT OPERATIONS
    // ========================================
    const SubmitOperations = {
        async submit(e) {
            e.preventDefault();

            try {
                const payload = buildSubmitPayload();
                if (!payload) return;

                //console.log(payload)

                const actualTotalPayment = toNumber(state.selectedDocument?.TotalPayment);

                const paid = toNumber($(SELECTORS.tbPaidAmount).val());
                const rounding = toNumber($(SELECTORS.tbRoundingAmount).val());
                const wapu = toNumber($(SELECTORS.tbWAPUAmount).val());
                const rtgs = toNumber($(SELECTORS.tbRTGSAmount).val());
                const penalty = toNumber($(SELECTORS.tbPenaltyAmount).val());
                const penaltyAfterTax = toNumber($('#tbPenaltyAfterTaxAmount').val());
                const pphAmount = toNumber($('#tbPPHAmount').val());

                const isPPNExpired = $(SELECTORS.cbPPNExpired).is(':checked');
                const ppnExpired = isPPNExpired
                    ? toNumber($(SELECTORS.tbPPNExpiredAmount).val())
                    : 0;

                const totalInput =
                    paid +
                    rounding +
                    wapu +
                    rtgs +
                    penalty +
                    ppnExpired +
                    penaltyAfterTax +
                    pphAmount;

                if (totalInput > actualTotalPayment) {
                    await Swal.fire({
                        icon: 'warning',
                        title: 'Total Payment Exceeded',
                        html: `
                            <div style="text-align:left">
                                <b>Total Payment from Selected Document Payment :</b><br>
                                ${Common.Format.CommaSeparationUS(actualTotalPayment)}<br><br>
                                <b>Total Input :</b><br>
                                ${Common.Format.CommaSeparationUS(totalInput)}
                            </div>
                        `,
                        confirmButtonText: 'OK'
                    });

                    return; // STOP SUBMIT
                }

                const paymentType = $(SELECTORS.tbPaymentType).val();
                let confirmHeader = '';

                switch (paymentType.toUpperCase()) {
                    case 'FULL':
                        confirmHeader = 'Are you sure want to submit this full payment?';
                        break;
                    case 'PARTIAL':
                        confirmHeader = 'Are you sure want to submit this partial payment?';
                        break;
                    case 'OVERPAID':
                        confirmHeader = 'Are you sure want to submit this OVERPAID payment?';
                        break;
                }

                // ============================
                // CONFIRMATION
                // ============================
                const confirm = await Swal.fire({
                    title: confirmHeader,
                    text: 'You will not be able to undo this process',
                    icon: 'question',
                    showCancelButton: true,
                    confirmButtonText: 'Yes',
                    cancelButtonText: 'Cancel',
                    reverseButtons: true
                });

                if (!confirm.isConfirmed) return;

                // ============================
                // LOADING
                // ============================
                const spinner = Spinner.Create(e.currentTarget);
                spinner.start();

                try {
                    await API.submitPaymentSingle(payload);

                    // ============================
                    // SUCCESS
                    // ============================
                    await Swal.fire({
                        icon: 'success',
                        title: 'Success',
                        text: 'Payment successfully submitted',
                        confirmButtonText: 'OK'
                    });

                    $(SELECTORS.btnSubmit).prop('disabled', true);

                } finally {
                    spinner.stop();
                }

            } catch (err) {
                Swal.fire(
                    'Error',
                    err?.message || 'Failed to submit payment',
                    'error'
                );
            }
        }
    };


    // ========================================
    // EVENT HANDLERS
    // ========================================
    const EventHandlers = {
        toggleReceiptDate(isSinglePayment) {
            if (isSinglePayment) {
                $(SELECTORS.receiptDateGroup).show();
                DatePicker.initReceiptDatePicker();
            } else {
                $(SELECTORS.receiptDateGroup).hide();
            }
        },

        async handleInvoiceButtonClick(e) {
            e.preventDefault();

            const paymentType = $(SELECTORS.rbPaymentType + ':checked').val();
            if (paymentType !== 'Single') return;

            const startDate = $(SELECTORS.startDate).val();
            const endDate = $(SELECTORS.endDate).val();

            if (!startDate || !endDate) {
                alert('Please select receipt date range first');
                return;
            }

            UIHelpers.setButtonLoading(SELECTORS.btnInvoiceNumber, true);

            try {
                await InvoiceOperations.openInvoicePopup();
            } finally {
                UIHelpers.setButtonLoading(SELECTORS.btnInvoiceNumber, false);
            }
        },

        handlePaymentTypeChange() {
            const isSingle = $(SELECTORS.rbPaymentType + ':checked').val() === 'Single';
            EventHandlers.toggleReceiptDate(isSingle);
        }
    };

    const destroyResult = () => {
        state.resultInitialized = false;
        if (state.documentTable) {
            state.documentTable.destroy();
            state.documentTable = null;
        }

        state.selectedDocument = null;

        $('#tbCurrency, #tbSubTotal, #tbDPPAmount, #tbVAT, #tbPPHAmount, \
           #tbPenaltyAfterTaxAmount, #tbDealAmount, #tbPartialPaid, \
           #tbBalanceInvoice, #tbTotalInvoiceIncludeTax')
        .val('');

        if ($(SELECTORS.ddlPPHType).hasClass('select2-hidden-accessible')) {
            $(SELECTORS.ddlPPHType).select2('destroy');
        }
        $(SELECTORS.ddlPPHType).empty().append('<option></option>');

        $(SELECTORS.btnDownloadReceipt)
            .prop('disabled', true)
            .attr('href', '#');

        $(SELECTORS.tbBalanceAmount).val('0.00');
        $(SELECTORS.tbPaymentType).val('');

        PPNExpiredHelper.reset();
    };


    // ========================================
    // INITIALIZATION
    // ========================================
    const initHelper = () => {
        if (state.helperInitialized) return;
        state.helperInitialized = true;

        UIHelpers.moveModalToBody(SELECTORS.modalInvoice);
        DatePicker.initPaidDatePicker();
        DownloadOperations.initDownloadButton();
        AmountInputHelper.init();

        $(document).on('click', SELECTORS.btnInvoiceNumber, EventHandlers.handleInvoiceButtonClick);
        $(document).on('change', SELECTORS.rbPaymentType, EventHandlers.handlePaymentTypeChange);

        $(document)
            .off('click.submit', SELECTORS.btnSubmit)
            .on('click.submit', SELECTORS.btnSubmit, SubmitOperations.submit);

        EventHandlers.handlePaymentTypeChange();
    };


    const initResult = async () => {
        const currentInvoiceId = state.selectedInvoice?.id;

        if (!currentInvoiceId) return;

        if (state.lastProcessedInvoiceId !== currentInvoiceId) {
            destroyResult();  
            state.lastProcessedInvoiceId = currentInvoiceId;
        }

        if (state.resultInitialized) return;
        state.resultInitialized = true;

        InvoiceOperations.initInvoiceTable();
        await DownloadOperations.setupDownloadButton();

        try {
            DocumentPaymentOperations.initDocumentPaymentTable();

            const amountDetail = await API.getAmountDetailInvoice(currentInvoiceId);
            console.log('amountDetail', amountDetail)
            const pphTypeId = AmountDetailOperations.fillAmountDetailInvoice(amountDetail);
            await PPHTypeOperations.loadPPHType(pphTypeId);

            initAmountDefaults();
            bindCalculationEvents();
            calculateBalanceAndPaymentType();

            PPNExpiredHelper.initToggle();

        } catch (error) {
            console.error('Failed to initialize result section', error);
        }

    };


    const reset = () => {
        state.selectedInvoice = null;
        $(SELECTORS.tbInvoiceNumber).val('');

        if (state.invoiceTable) {
            state.invoiceTable.clear().draw();
        }
    };

    // ========================================
    // PUBLIC API
    // ========================================
    return {
        initHelper,
        initResult,
        reset,
        destroyResult   
    };

})();