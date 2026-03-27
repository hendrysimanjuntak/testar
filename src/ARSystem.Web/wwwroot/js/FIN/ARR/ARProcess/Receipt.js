const ReceiptAPI = {
    async getPICInternal() {
        const res = await apiCall(
            "ARR",
            "/ARProcess/PICInternal"
        );
        return res.data;
    },

    async submitReceipt(formData) {
        return await apiCall(
            "ARR",
            "/ARProcess/ARProcessRequest/UploadReceiptBulky",
            "POST",
            formData
        );
    }
};

const Receipt = {
    selectedInvoices: [],
    selectedInvoiceIds: [],

    init() {
        this.initPlugins();
        this.bindEvents();
    },
    initPlugins() {
        $("#dpReceiptDateReceipt").datepicker({
            format: "dd-M-yyyy",
            autoclose: true
        });

        $("#dpSubmitToCustomerReceipt").datepicker({
            format: "dd-M-yyyy",
            autoclose: true,
            todayHighlight: true
        });

        $("#dpSubmitToCustomerReceipt").attr('required', true);
        $("#dpSubmitToCustomerReceipt").parsley({
            errorsContainer: function (ParsleyField) {
                return ParsleyField.$element.closest('.col-md-8');
            }
        });

    },

    bindEvents() {

        const $penalty = $('#tbPenaltyAmountReceipt');

        $penalty.on('keypress', function (e) {
            const char = String.fromCharCode(e.which);
            if (!/[0-9.]/.test(char)) e.preventDefault();
            if (char === '.' && this.value.includes('.')) e.preventDefault();
        });

        $penalty.on('blur', function () {
            let raw = this.value.replace(/,/g, '');
            if (raw === '' || isNaN(raw)) {
                this.value = '0.00';
                return;
            }
            this.value = Common.Format.CommaSeparationUS(raw);
        });

        $("#btnUploadReceipt").on("click", async () => {
            this.prepareReceiptForm();
        });

        $("#btnSubmitReceipt").on("click", async e => {
            e.preventDefault();
            await this.submit();
        });

        $(document).on("click", "#btnBackReceipt", function () {
            $("#pnlReceipt").addClass("d-none");
            $("#pnlGrid").removeClass("d-none");
        });
    },


    async prepareReceiptForm() {
        const table = Table.instance;
        const rows = [];

        table
            .rows({ page: "current" })
            .nodes()
            .to$()
            .find(".item-checkbox:checked")
            .each(function () {
                const data = table.row($(this).closest("tr")).data();
                rows.push(data);
            });

        if (!rows.length) {
            Swal.fire({
                icon: 'warning',
                title: 'No Invoice Selected',
                text: 'Please select at least one invoice.',
                confirmButtonText: 'OK'
            });
            return;
        }

        this.selectedInvoices = rows;
        this.selectedInvoiceIds = rows.map(x => x.id);

        $("#tbCompanyInvoiceReceipt").val(rows[0].companyInvoice);
        $("#tbCustomerInvoiceReceipt").val(rows[0].customerInvoice);

        $("#txtInvoicesNumber").val(
            rows.map(x => x.invoiceNumber).join(", ")
        );
        const today = moment().format("DD-MMM-YYYY");
        $("#dpReceiptDateReceipt").val(today);
        await this.loadPICInternal();
        $("#pnlGrid").addClass("d-none");
        $("#pnlReceipt").removeClass("d-none");
    },

    async loadPICInternal() {
        Helpers.destroySelect2("#ddlPICInternalReceipt");

        $("#ddlPICInternalReceipt")
            .empty()
            .append(`<option value=""></option>`);

        const data = await ReceiptAPI.getPICInternal();

        data.forEach(x => {
            $("#ddlPICInternalReceipt").append(
                `<option value="${x.employeeId}">${x.employeeName}</option>`
            );
        });

        Helpers.initSelect2("#ddlPICInternalReceipt", "Select PIC Receipt");

        $('#ddlPICInternalReceipt').attr('required', true); 
        $('#ddlPICInternalReceipt').parsley({
            errorsContainer: function (ParsleyField) {
                return ParsleyField.$element.siblings('.select2-container');
            }
        });
    },


    async submit() {
        if (!$("#formReceipt").parsley().validate()) return;

        const file = $("#fiReceiptDoc")[0].files[0];
        if (!file) {
            Swal.fire({
                icon: "warning",
                title: "Validation Error",
                text: "Receipt document is required."
            });
            return;
        }
        const invoiceCount = this.selectedInvoices.length;

        const confirm = await Swal.fire({
            title: "Are you sure want to submit?",
            text: `You will not be able to undo this process. Total Invoice: ${invoiceCount}`,
            icon: "warning",
            showCancelButton: true,
            cancelButtonText: "Cancel",
            confirmButtonText: "Yes",
            buttonsStyling: false,
            customClass: {
                cancelButton: "btn btn-light",
                confirmButton: "btn btn-primary"
            }
        });

        if (!confirm.isConfirmed) return; 

        const formData = new FormData();
        this.selectedInvoices.forEach((inv, index) => {
            formData.append(`Invoices[${index}].InvoiceID`, inv.id);
            formData.append(`Invoices[${index}].InvoiceNumber`, inv.invoiceNumber);
        });

        let penalty = $("#tbPenaltyAmountReceipt").val() || "0";
        penalty = parseFloat(penalty.replace(/,/g, "").trim());

        formData.append("SubmitToCustomerDate", $("#dpSubmitToCustomerReceipt").val());
        formData.append("PICInternalID", $("#ddlPICInternalReceipt").val());
        formData.append("Remarks", $("#txtRemarkReceipt").val());
        formData.append("PenaltyAmount", penalty);
        formData.append("DocumentReceipt", file);

        const spinner = Spinner.Create("#btnSubmitReceipt");
        spinner.start();

        try {
            await ReceiptAPI.submitReceipt(formData);

            await Swal.fire({
                icon: "success",
                title: "Submitted Successfully",
                text: `AR Receipt for ${invoiceCount} invoice${invoiceCount > 1 ? "s" : ""} has been submitted, you can continue to Receipt Date from Customer menu`,
                confirmButtonText: "OK",
                buttonsStyling: false,
                customClass: {
                    confirmButton: "btn btn-success"
                }
            });

            $("#pnlReceipt").addClass("d-none");
            $("#pnlGrid").removeClass("d-none");
            Table.reload();

        } catch (e) {
            Swal.fire({
                icon: "error",
                title: "Error",
                text: e.message || "Failed to submit receipt."
            });
        } finally {
            spinner.stop();
        }
    }


};

$(document).ready(() => {
    Receipt.init();
});

