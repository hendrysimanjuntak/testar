const PICAAPI = {
    async getPICAType() {
        try {
            const res = await apiCall(
                "TBIGSYSDB01_TBGARSystem",
                `/mstPICAType?filter=${encodeURIComponent("ID in (10,11)")}&orderBy=${encodeURIComponent("description asc")}`
            );
            return res.data;
        } catch (e) {
            throw e?.cause?.errors?.[0] ?? e.message;
        }
    },
    async getPICAMajor() {
        try {
            const res = await apiCall(
                "TBIGSYSDB01_TBGARSystem",
                "/mstPICAMajor"
            );
            return res.data;
        } catch (e) {
            throw e?.cause?.errors?.[0] ?? e.message;
        }
    },
    async getPICADetail(picaTypeID) {
        if (!picaTypeID) return [];
        try {
            const res = await apiCall(
                "TBIGSYSDB01_TBGARSystem",
                `/mstPICADetail?filter=mstPICATypeID eq ${picaTypeID}&orderBy=description asc`
            );
            return res.data;
        } catch (e) {
            throw e?.cause?.errors?.[0] ?? e.message;
        }
    },
    async submitPICA(data) {
        try {
            const res = await apiCall(
                "ARR",
                "/ARProcess/ARProcessRequest/SubmitPICA",
                "POST",
                data
            );
            return res;
        } catch (e) {
            throw e?.cause?.errors?.[0] ?? e.message;
        }
    }
};

const PICA = {
    init() {
        this.bindEvents();
    },
    bindEvents() {
        $('#tblData').on('click', '.btn-pica', async (e) => {
            const $btn = $(e.currentTarget);
            const invoiceId = $btn.data('invoice-id');
            const invoiceNumber = $btn.data('invoice-number');
            await this.preparePICAForm(invoiceId, invoiceNumber);
        });

        $(document).on('change', '#ddlPICAType', async (e) => {
            const picaTypeId = $(e.currentTarget).val();
            if (picaTypeId) {
                await this.loadPICADetail(picaTypeId);
            } else {
                this.resetDropdown('#ddlPICADetail');
                this.disableDropdown('#ddlPICADetail');
            }
        });

        $(document).on('click', '#btnSubmitPICA', async () => {
            await this.submitPICA();
        });

        $(document).on('click', '#btnBackPICA', () => {
            $('#pnlPICA').addClass('d-none');
            $('#pnlGrid').removeClass('d-none');
        });
    },

    async preparePICAForm(invoiceId, invoiceNumber) {
        $('#pnlGrid').addClass('d-none');
        $('#pnlPICA').removeClass('d-none');
        $('#tbInvoiceNumberPICA').val(invoiceNumber);
        $('#hdnInvoiceIDPICA').val(invoiceId);

        await this.loadPICAType();
        await this.loadPICAMajor();

        this.resetDropdown('#ddlPICADetail');
        this.disableDropdown('#ddlPICADetail');
    },

    closePICAForm() {
        $('#pnlPICA').addClass('d-none');
        $('#pnlGrid').removeClass('d-none');

        $('#formPICA')[0].reset();
        $('#formPICA').parsley().reset();
    },

    async submitPICA() {
        const isValid = $('#formPICA').parsley().validate();

        if (!isValid) {
            return;
        }

        const invoiceNumber = $('#tbInvoiceNumberPICA').val();

        const result = await Swal.fire({
            title: "Are you sure you want to submit?",
            text: "You will not be able to undo this process",
            icon: "warning",
            showCancelButton: true,
            cancelButtonText: "Cancel",
            confirmButtonText: "Yes",
            buttonsStyling: false,
            customClass: {
                cancelButton: "btn btn-light swal-cancel-gap",
                confirmButton: "btn btn-primary"
            }
        });

        if (!result.isConfirmed) return;

        try {
            Swal.fire({
                title: 'Processing...',
                text: 'Please wait while submitting PICA',
                allowOutsideClick: false,
                allowEscapeKey: false,
                didOpen: () => {
                    Swal.showLoading();
                }
            });

           

            const data = {
                invoiceID: $('#hdnInvoiceIDPICA').val(),
                picaTypeID: $('#ddlPICAType').val(),
                picaMajorID: $('#ddlPICAMajor').val(),
                picaDetailID: $('#ddlPICADetail').val(),
                remarks: $('#txtRemarkPICA').val().trim()
            };

            await PICAAPI.submitPICA(data);

            let successMessage = "";

            if (data.picaTypeID == "10") { //Return Process Internal
                successMessage = `Invoice ${invoiceNumber} has been submitted to PICA and returned to the Submit Operator menu for reprocessing`;
            } else if (data.picaTypeID == "11") {  //Return Process External
                successMessage = `Invoice ${invoiceNumber} that have been submitted to PICA is waiting for approval before being deleted`;
            }

            await Swal.fire({
                icon: 'success',
                title: 'Submited Successfully',
                text: successMessage,
                confirmButtonText: "OK"
            });
            this.closePICAForm();

            if ($.fn.DataTable.isDataTable('#tblData')) {
                $('#tblData').DataTable().ajax.reload(null, false);
            }

        } catch (error) {
            console.error('Error submitting PICA:', error);

            Swal.fire({
                icon: 'error',
                title: 'Submission Failed',
                text: error.message || 'An error occurred while submitting PICA. Please try again.',
                confirmButtonColor: '#3085d6'
            });
        }
    },

    async loadPICAType() {
        const data = await PICAAPI.getPICAType();
        this.fillDropdown('#ddlPICAType', data);
    },

    async loadPICAMajor() {
        const data = await PICAAPI.getPICAMajor();
        this.fillDropdown('#ddlPICAMajor', data);
    },

    async loadPICADetail(picaTypeID) {
        const $ddl = $('#ddlPICADetail');

        if ($ddl.hasClass("select2-hidden-accessible")) {
            $ddl.select2('destroy');
        }

        $ddl.empty().append('<option value=""></option>');

        if (!picaTypeID) {
            this.disableDropdown('#ddlPICADetail');
            return;
        }

        const data = await PICAAPI.getPICADetail(picaTypeID);

        data.forEach(item => {
            $ddl.append(
                `<option value="${item.id}">${item.description}</option>`
            );
        });

        $ddl.select2({
            width: '100%',
            placeholder: '-- Select --',
            allowClear: true
        });

        this.enableDropdown('#ddlPICADetail');
    },

    fillDropdown(selector, data) {
        const $ddl = $(selector);

        if ($ddl.hasClass("select2-hidden-accessible")) {
            $ddl.select2('destroy');
        }

        $ddl.empty().append('<option value=""></option>');

        data.forEach(item => {
            $ddl.append(
                `<option value="${item.id}">${item.description}</option>`
            );
        });

        $ddl.select2({
            width: '100%',
            placeholder: '-- Select --',
            allowClear: true
        });
    },

    resetDropdown(selector) {
        const $ddl = $(selector);

        if ($ddl.hasClass("select2-hidden-accessible")) {
            $ddl.select2('destroy');
        }

        $ddl.empty()
            .append('<option value=""></option>')
            .val(null);
    },

    disableDropdown(selector) {
        const $ddl = $(selector);
        $ddl.prop('disabled', true);

        if ($ddl.hasClass("select2-hidden-accessible")) {
            $ddl.select2('destroy');
            $ddl.select2({
                width: '100%',
                placeholder: '-- Select --',
                allowClear: true
            });
        }
    },

    enableDropdown(selector) {
        $(selector).prop('disabled', false);
    }
};

$(document).ready(() => {
    PICA.init();

    $('#formPICA').parsley({
        errorsContainer: function (ParsleyField) {
            if (ParsleyField.$element.hasClass('select2-hidden-accessible')) {
                return ParsleyField.$element.siblings('.select2-container');
            }
        }
    });
});
