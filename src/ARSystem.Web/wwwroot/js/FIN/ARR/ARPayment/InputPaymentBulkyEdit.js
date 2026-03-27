const EditPaymentBulkyModule = (() => {
    // ========================================
    // STATE
    // ========================================
    const state = {
        currentEditData: null,
        currentRowKey: null,
        currentRecordsKey: null
    };

    // ========================================
    // SELECTORS
    // ========================================
    const SELECTORS = {
        editSection: '#edit-section',
        bulkySection: '#bulky-section',
        loadingSection: '#bulky-loading-section',
        resultSection: '#bulky-result-section',
        message: '#message',
        tbInvoiceIDEdit: '#tbInvoiceIDEdit',
        validationStatus: '#validationStatus',
        rowKey: '#rowKey',
        tbInvoiceNumberEdit: '#tbInvoiceNumberEdit',
        tbDocumentPaymentEdit: '#tbDocumentPaymentEdit',
        tbCompanyCodeEdit: '#tbCompanyCodeEdit',
        tbBankAccountNumbberEdit: '#tbBankAccountNumbberEdit',
        dpPaidDateEdit: '#dpPaidDateEdit',
        tbPaidAmountEdit: '#tbPaidAmountEdit',
        cbPPNExpiredEdit: '#cbPPNExpiredEdit',
        tbPPNExpiredAmountEdit: '#tbPPNExpiredAmountEdit',
        tbPPHAmountEdit: '#tbPPHAmountEdit',
        tbRoundingEdit: '#tbRoundingEdit',
        tbWAPUEdit: '#tbWAPUEdit',
        tbRTGSEdit: '#tbRTGSEdit',
        tbPenaltyEdit: '#tbPenaltyEdit',

        btnBackEdit: '#btnBackEdit',
        btnSaveEdit: '#btnSaveEdit',

        table: '#tblBulkyResult',

        ddlPPHType: '#ddlPPHTypeEdit',
    };

    const API_ENDPOINTS = {
        getPPHType: '/mstPPH',
        validateEdit: '/ARPayment/ARPaymentEdit/ValidateEdit'
    };

    // ========================================
    // API CALLS
    // ========================================
    const API = {
        async getPPHType() {
            const orderBy = encodeURIComponent('id asc');
            const url = `${API_ENDPOINTS.getPPHType}?filter=${encodeURIComponent("ID in (1,2,3)")}&orderByorderBy=${orderBy}`;
            const response = await apiCall('TBIGSYSDB01_TBGARSystem', url);
            return response.data;
        }
    };

    // ========================================
    // PPH Type
    // ========================================
    const mapPPHTypeToMasterId = (recordPPHType) => {
        console.log('recordPPHType', recordPPHType)
        if (!recordPPHType) return 1; // Tanpa PPH

        const pph = Number(recordPPHType);

        if (pph === 2) return 3;   // PPH23 2%
        if (pph === 10) return 2;  // PPH23 10%

        return 1;
    };


    const PPHTypeOperations = {
        fillPPHTypeDropdown(data) {
            console.log(data)
            const $dropdown = $(SELECTORS.ddlPPHType);

            if ($dropdown.hasClass('select2-hidden-accessible')) {
                $dropdown.select2('destroy');
            }

            $dropdown.empty().append('<option></option>');

            (data || []).forEach(item => {
                const displayText = item.pphType ?? item.pphName;
                $dropdown.append(`<option value="${item.id}">${displayText}</option>`);
            });

            $dropdown.select2({
                width: '100%',
                placeholder: 'Select PPH Type',
                allowClear: true
            });
        },

        async loadPPHType() {
            try {
                const data = await API.getPPHType();
                this.fillPPHTypeDropdown(data);
            } catch (error) {
                console.error('Failed to load PPH Type', error);
            }
        }
    };


    // ========================================
    // Expired PPN
    // ========================================
    const PPNExpiredHelper = {
        initialAmount: 0, 

        applyFromRecord(record) {
            const isExpired = record?.isPPNExpired === true;
            const amount = record?.ppnExpiredAmount || 0;

            this.initialAmount = amount; 

            const $checkbox = $(SELECTORS.cbPPNExpiredEdit);
            const $amountInput = $(SELECTORS.tbPPNExpiredAmountEdit);
            const $group = $amountInput.closest('.form-group');

            $checkbox.prop('checked', isExpired);

            if (isExpired) {
                $group.show();
                $amountInput.prop('disabled', false);
                $amountInput.val(Common.Format.CommaSeparationUS(amount));
            } else {
                $group.hide();
                $amountInput.prop('disabled', true);
                $amountInput.val('');
            }
        },

        bindToggle() {
            const $checkbox = $(SELECTORS.cbPPNExpiredEdit);
            const $amountInput = $(SELECTORS.tbPPNExpiredAmountEdit);
            const $group = $amountInput.closest('.form-group');

            $checkbox
                .off('change.ppnExpired')
                .on('change.ppnExpired', () => {
                    if ($checkbox.is(':checked')) {
                        $group.show();
                        $amountInput.prop('disabled', false);
                        $amountInput.val(Common.Format.CommaSeparationUS(this.initialAmount));
                    } else {
                        $group.hide();
                        $amountInput.prop('disabled', true);
                        $amountInput.val('');
                    }
                });
        },

        reset() {
            const $checkbox = $(SELECTORS.cbPPNExpiredEdit);
            const $amountInput = $(SELECTORS.tbPPNExpiredAmountEdit);
            const $group = $amountInput.closest('.form-group');

            this.initialAmount = 0;

            $checkbox.prop('checked', false);
            $amountInput.prop('disabled', true).val('');
            $group.hide();
        }
    };

    // ========================================
    // STORAGE HELPERS
    // ========================================
    const StorageHelpers = {
        safeGetItem(key, def = []) {
            try {
                const v = localStorage.getItem(key);
                return v ? JSON.parse(v) : def;
            } catch {
                return def;
            }
        },
        safeSetItem(key, data) {
            localStorage.setItem(key, JSON.stringify(data));
        }
    };

    // ========================================
    // SECTION
    // ========================================
    const SectionOperations = {
        showEdit() {
            $('#bulky-upload-section').addClass('d-none');
            $('#bulky-loading-section').addClass('d-none');
            $('#bulky-result-section').addClass('d-none');

            $(SELECTORS.editSection).removeClass('d-none');
        },
        hideEdit() {
            $(SELECTORS.editSection).addClass('d-none');
            $(SELECTORS.resultSection).removeClass('d-none');
        }
    };

    // ========================================
    // FORM
    // ========================================
    const FormOperations = {
        populateForm(data) {
            ButtonStateHelper.apply(
                data.validationStatus,
                data.message
            );
            console.log('data',data)
            if (!data) return;
            $(SELECTORS.tbInvoiceIDEdit).val(data.invoiceID || '');

            $(SELECTORS.validationStatus).val(data.validationStatus || '');
            $(SELECTORS.rowKey).val(data.__rowKey || '');
            $(SELECTORS.message).val(data.message || '');

            $(SELECTORS.tbInvoiceNumberEdit).val(data.invoiceNumber || '');
            $(SELECTORS.tbDocumentPaymentEdit).val(data.documentPayment || '');
            $(SELECTORS.tbCompanyCodeEdit).val(data.companyCode || '');
            $(SELECTORS.tbBankAccountNumbberEdit).val(data.bankAccountNumber || '');
            const formattedDate = Common.Format.ConvertJSONDate(data.paidDate);
            $(SELECTORS.dpPaidDateEdit).datepicker('setDate', formattedDate);

            $(SELECTORS.tbPaidAmountEdit).val(Common.Format.CommaSeparationUS(data.paidAmount || 0));
            $(SELECTORS.tbRoundingEdit).val(Common.Format.CommaSeparationUS(data.rounding || 0));
            $(SELECTORS.tbWAPUEdit).val(Common.Format.CommaSeparationUS(data.wapu || 0));
            $(SELECTORS.tbRTGSEdit).val(Common.Format.CommaSeparationUS(data.rtgs || 0));
            $(SELECTORS.tbPenaltyEdit).val(Common.Format.CommaSeparationUS(data.penalty || 0));
            $(SELECTORS.tbPPHAmountEdit).val(Common.Format.CommaSeparationUS(data.pphAmount || 0));

            $(SELECTORS.cbPPNExpiredEdit).prop('checked', data.isPPNExpired);

            $(SELECTORS.tbPPNExpiredAmountEdit)
                .prop('disabled', !data.isPPNExpired)
                .val(data.isPPNExpired
                    ? Common.Format.CommaSeparationUS(data.ppnExpiredAmount || 0)
                    : ''
                );
        },

        getFormData() {
            return {
                invoiceID: Number($(SELECTORS.tbInvoiceIDEdit).val()),
                ValidationStatus: $(SELECTORS.validationStatus).val(),
                RowKey: $(SELECTORS.rowKey).val(),
                Message: $(SELECTORS.message).val(),
                invoiceNumber: $(SELECTORS.tbInvoiceNumberEdit).val(),
                documentPayment: $(SELECTORS.tbDocumentPaymentEdit).val(),
                companyCode: $(SELECTORS.tbCompanyCodeEdit).val(),
                bankAccountNumber: $(SELECTORS.tbBankAccountNumbberEdit).val(),
                paidDate: Common.Format.FormatToApiDate(
                    $(SELECTORS.dpPaidDateEdit).val()
                ),

                paidAmount: Common.Format.ConvertToDecimal($(SELECTORS.tbPaidAmountEdit).val()),
                rounding: Common.Format.ConvertToDecimal($(SELECTORS.tbRoundingEdit).val()),
                wapu: Common.Format.ConvertToDecimal($(SELECTORS.tbWAPUEdit).val()),
                rtgs: Common.Format.ConvertToDecimal($(SELECTORS.tbRTGSEdit).val()),
                penalty: Common.Format.ConvertToDecimal($(SELECTORS.tbPenaltyEdit).val()),

                pphAmount: Common.Format.ConvertToDecimal($(SELECTORS.tbPPHAmountEdit).val()),
                pphType: Number($(SELECTORS.ddlPPHType).val()),


                isPPNExpired: $(SELECTORS.cbPPNExpiredEdit).is(':checked'),
                ppnExpiredAmount: Common.Format.ConvertToDecimal($(SELECTORS.tbPPNExpiredAmountEdit).val())
            };
        },

        clear() {
            $(SELECTORS.editSection)
                .find('input, select')
                .val('');

            $(SELECTORS.cbPPNExpiredEdit).prop('checked', false);
            $(SELECTORS.tbPPNExpiredAmountEdit).prop('disabled', true);
        }
    };

    // ========================================
    // DATA
    // ========================================
    const DataOperations = {
        update(newData) {
            const { currentRecordsKey, currentRowKey } = state;

            const records = StorageHelpers.safeGetItem(currentRecordsKey);
            const idx = records.findIndex(r => r.__rowKey === currentRowKey);
            if (idx === -1) return false;

            records[idx] = { ...records[idx], ...newData };
            StorageHelpers.safeSetItem(currentRecordsKey, records);

            const table = $(SELECTORS.table).DataTable();
            table.rows().every(function () {
                if (this.data().__rowKey === currentRowKey) {
                    this.data(records[idx]).invalidate();
                }
            });

            table.columns.adjust().draw(false);

            return true;
        }
    };


    const ButtonStateHelper = {
        apply(status, message) {
            const $btn = $(SELECTORS.btnSaveEdit);
            const $msg = $(SELECTORS.message);

            $msg.val(message || '');

            // Reset dulu
            $btn
                .removeClass('btn-danger btn-warning btn-success')
                .prop('disabled', false);

            switch (status) {
                case 'Invalid':
                    $btn
                        .addClass('btn-danger')
                        .text('Fix Data');
                    break;

                case 'Warning':
                    $btn
                        .addClass('btn-warning')
                        .text('Fix Data');
                    break;

                case 'Valid':
                default:
                    $btn
                        .addClass('btn-success')
                        .text('Update Data');
                    break;
            }
        }
    };


    // ========================================
    // TRX
    // ========================================
    const submitEdit = async () => {
        const payload = FormOperations.getFormData();

        try {
            const response = await apiCall(
                'ARR',
                API_ENDPOINTS.validateEdit,
                'POST',
                payload
            );

            const result = response?.data;
            if (!result) return;
            DataOperations.update(result);

            $(SELECTORS.validationStatus).val(result.validationStatus);
            $(SELECTORS.message).val(result.message || '');

            ButtonStateHelper.apply(
                result.validationStatus,
                result.message
            );

            Swal.fire({
                icon:
                    result.validationStatus === 'Invalid'
                        ? 'warning'
                        : result.validationStatus === 'Warning'
                            ? 'info'
                            : 'success',
                title: 'Edit Disimpan',
                text: result.message || 'Perubahan berhasil disimpan',
                confirmButtonText: 'OK'
            }).then(() => {

                FormOperations.clear();
                SectionOperations.hideEdit();
            });

        } catch (err) {
            console.error(err);
            Swal.fire({
                icon: 'error',
                title: 'System Error',
                text: 'Gagal memproses validasi'
            });
        }
    };

    // ========================================
    // EVENTS
    // ========================================
    $(document).on('click', SELECTORS.btnBackEdit, e => {
        e.preventDefault();
        FormOperations.clear();
        SectionOperations.hideEdit();
    });

    $(document).on('click', SELECTORS.btnSaveEdit, function (e) {
        e.preventDefault();

        const formData = FormOperations.getFormData();

        if (!formData.invoiceNumber) {
            Swal.fire({
                icon: 'warning',
                title: 'Warning',
                text: 'Invoice Number wajib diisi'
            });
            return;
        }

        Swal.fire({
            title: 'Konfirmasi',
            text: 'Apakah Anda yakin ingin menyimpan perubahan AR Payment ini?',
            icon: 'question',
            showCancelButton: true,
            confirmButtonText: 'Ya, Simpan',
            cancelButtonText: 'Batal'
        }).then((result) => {
            if (result.isConfirmed) {
                submitEdit();
            }
        });
    });

    // ========================================
    // INIT (PUBLIC)
    // ========================================
    const init = async (recordsKey, rowKey) => {
        state.currentRecordsKey = recordsKey;
        state.currentRowKey = rowKey;

        const records = StorageHelpers.safeGetItem(recordsKey);
        const record = records.find(r => r.__rowKey === rowKey);
        console.log('record',record)
        if (!record) return;

        state.currentEditData = record;

        await PPHTypeOperations.loadPPHType();
        $(SELECTORS.dpPaidDateEdit).datepicker({
            format: 'dd-M-yyyy',  
            autoclose: true,
            todayHighlight: true
        });

        FormOperations.populateForm(record);
        //const selectedId = mapPPHTypeToMasterId(record.pphType);
        //const $ddl = $(SELECTORS.ddlPPHType);

        //if ($ddl.find(`option[value="${selectedId}"]`).length) {
        //    $ddl.val(String(selectedId)).trigger('change.select2');
        //}
        const $ddl = $(SELECTORS.ddlPPHType);
        if ($ddl.find(`option[value="${record.pphType}"]`).length) {
            $ddl.val(String(record.pphType)).trigger('change.select2');
        }
        console.log('record', record)
        PPNExpiredHelper.applyFromRecord(record);

        PPNExpiredHelper.bindToggle();

        SectionOperations.showEdit();
    };



    return { init };
})();
