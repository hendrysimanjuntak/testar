const InputPaymentModule = (() => {
    let initialized = false;
    let lastProcessedInvoiceNumber = null;

    const SELECTORS = {
        paymentTypeRadio: 'input[name="rbPaymentType"]',
        processButton: '#btnProcess',
        form: '#frmInputPayment',
        invoiceInput: '#tbInvoiceNumber',
        uploadInput: '#fiUploadData',
        uploadHiddenInput: '#fiUploadDataHidden',
        singleSection: '#single-section',
        bulkySection: '#bulky-section',
        inputPaymentSection: '#input-payment-section'
    };

    const UIManager = {
        showInvoiceInput() {
            $(SELECTORS.invoiceInput).closest('.form-group').show();
            $(SELECTORS.uploadInput).closest('.row').hide();
        },

        showUploadInput() {
            $(SELECTORS.invoiceInput).closest('.form-group').hide();
            $(SELECTORS.uploadInput).closest('.row').show();
        },

        clearInvoiceInput() {
            $(SELECTORS.invoiceInput).val('');
        },

        clearUploadInput() {
            $(SELECTORS.uploadInput).val('');
            $(SELECTORS.uploadHiddenInput).val('');
        },

        setRequiredFields(isInvoiceRequired) {
            $(SELECTORS.invoiceInput).prop('required', isInvoiceRequired);
            $(SELECTORS.uploadInput).prop('required', !isInvoiceRequired);
        },

        displaySingleSection() {
            $(SELECTORS.singleSection).show();
            $(SELECTORS.bulkySection).hide();
        },

        displayBulkySection() {
            $(SELECTORS.singleSection).hide();
            $(SELECTORS.bulkySection).show();
        },

        hideAllSections() {
            $(SELECTORS.singleSection).hide();
            $(SELECTORS.bulkySection).hide();
        }
    };

    const PaymentTypeHandler = {
        getSelectedType() {
            return $(SELECTORS.paymentTypeRadio + ':checked').val();
        },

        isSinglePayment() {
            return this.getSelectedType() === 'Single';
        },

        toggleInputBasedOnType() {
            if (this.isSinglePayment()) {
                UIManager.showInvoiceInput();
                UIManager.clearUploadInput();
                UIManager.setRequiredFields(true);
            } else {
                UIManager.showUploadInput();
                UIManager.clearInvoiceInput();
                UIManager.setRequiredFields(false);
            }
        }
    };

    const PaymentProcessor = {
        validateInvoiceNumber() {
            const invoiceNumber = $(SELECTORS.invoiceInput).val();

            if (!invoiceNumber) {
                Swal.fire('Warning', 'Please select invoice first', 'warning');
                return false;
            }

            return true;
        },

        validateFileUpload() {
            if (!InputPaymentBulkyModule.hasUploadedFile()) {
                Swal.fire('Warning', 'Please upload file first', 'warning');
                return false;
            }

            return true;
        },

        handleInvoiceChange(currentInvoice) {
            if (lastProcessedInvoiceNumber !== currentInvoice) {
                InputPaymentSingleModule.destroyResult?.();
                lastProcessedInvoiceNumber = currentInvoice;
            }
        },

        async processSinglePayment() {
            if (!this.validateInvoiceNumber()) {
                return;
            }

            const currentInvoice = $(SELECTORS.invoiceInput).val();
            this.handleInvoiceChange(currentInvoice);

            await InputPaymentSingleModule.initResult();
            UIManager.displaySingleSection();
        },

        async processBulkyPayment() {
            if (!this.validateFileUpload()) {
                return;
            }
            console.log('process : bulky')

            UIManager.displayBulkySection();
            InputPaymentBulkyModule.startProcessing();
        },

        async process() {
            UIManager.hideAllSections();

            if (PaymentTypeHandler.isSinglePayment()) {
                await this.processSinglePayment();
            } else {
                await this.processBulkyPayment();
            }
        }
    };

    const FormValidator = {
        validate() {
            const form = $(SELECTORS.form);
            const paymentType = PaymentTypeHandler.getSelectedType();
            const validationGroup = paymentType === 'Single' ? 'single' : 'bulky';

            const isValid = form.parsley().validate({ group: validationGroup });

            if (!isValid) {
                console.log(`Form validation failed (${validationGroup})`);
            }

            return isValid;
        }
    };

    const EventHandlers = {
        onPaymentTypeChange() {
            PaymentTypeHandler.toggleInputBasedOnType();
            lastProcessedInvoiceNumber = null;
            UIManager.hideAllSections();
        },

        async onProcessClick(event) {
            event.preventDefault();

            if (!FormValidator.validate()) {
                return;
            }

            const spinner = Spinner.Create(event.currentTarget);
            spinner.start();

            try {
                await PaymentProcessor.process();
            } catch (error) {
                console.error(error);
                Swal.fire('Error', error?.message || 'Process failed', 'error');
            } finally {
                spinner.stop();
            }
        },

        attachAll() {
            $(SELECTORS.paymentTypeRadio).on('change', this.onPaymentTypeChange);
            $(SELECTORS.processButton).on('click', (e) => this.onProcessClick(e));
        }
    };

    const initialize = () => {
        if (initialized) {
            console.warn('InputPaymentModule already initialized');
            return;
        }

        $(SELECTORS.form).parsley();

        InputPaymentSingleModule.initHelper();
        InputPaymentBulkyModule.initHelper();

        // PERBAIKAN: Cek apakah bulky module sedang processing
        const isBulkyProcessing = InputPaymentBulkyModule.isProcessing();
        console.log('isBulkyProcessing', isBulkyProcessing)

        if (isBulkyProcessing) {
            console.log('[InputPaymentModule] Detected active bulky process');

            // 1️⃣ Set payment type
            $('input[name="rbPaymentType"][value="Bulky"]').prop('checked', true);
            PaymentTypeHandler.toggleInputBasedOnType();

            // 2️⃣ Tampilkan section
            UIManager.displayBulkySection();

            // 3️⃣ 🔥 PAKSA LOADER MUNCUL DARI STORAGE
            InputPaymentBulkyModule.forceShowLoadingFromStorage();

            // 4️⃣ Baru init async (resume, SignalR, API)
            InputPaymentBulkyModule.init();
        }

        else {
            // Normal init tanpa resume
            console.log('no process')
            PaymentTypeHandler.toggleInputBasedOnType();
            InputPaymentBulkyModule.init();
        }

        EventHandlers.attachAll();

        initialized = true;
    };

    return {
        init: initialize
    };
})();

$(document).ready(() => {
    InputPaymentModule.init();
});