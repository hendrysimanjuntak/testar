window.TotalDocument = null;
window.Detail = (function () {

    /* ===============================
       BINDER
    =============================== */
    const Binder = {
        text: [
            { selector: "#detailCompanyInvoice", field: "companyInvoice" },
            { selector: "#detailTaxNumber", field: "taxNumber" },
            { selector: "#detailCustomerInvoice", field: "customerInvoice" },
            { selector: "#detailInvoiceNumber", field: "invoiceNumber" },
            {
                selector: "#detailInvoiceDate",
                field: "createdDate",
                format: value => Common.Format.ConvertJSONDate(value)
            },
            { selector: "#detailInvoiceTermType", field: "invoiceTermType" },
            {
                selector: "#detailPPNAmount",
                field: "ppnAmount",
                format: value => Common.Format.CommaSeparationUS(value)
            },
            {
                selector: "#detailTotalAmount",
                field: "totalAmount",
                format: value => Common.Format.CommaSeparationUS(value)
            }
        ],
        computed: [
            {
                selector: "#detailDPPAmount",
                field: "dppAmount",
                format: value => Common.Format.CommaSeparationUS(value)
            }
        ],
        input: []
    };

    /* ===============================
       RENDERER
    =============================== */
    const Renderer = {

        bindText(binders, data) {
            binders.forEach(b => {
                let value = data?.[b.field];
                if (b.format) value = b.format(value);
                $(b.selector).text(value ?? "-");
            });
        },

        bindInput(binders, data) {
            binders.forEach(b => {
                $(b.selector).val(data?.[b.field] ?? "");
            });
        },

        renderDocumentTable(data) {
            console.log('data', data)

            if ($.fn.DataTable.isDataTable("#tblDocumentInvoiceDetail")) {
                $("#tblDocumentInvoiceDetail").DataTable().destroy();
            }

            $("#chkAllARData").prop("checked", false);

            $("#tblDocumentInvoiceDetail").DataTable({
                data: data,
                paging: true,
                searching: true,
                ordering: false,
                pageLength: 10,
                autoWidth: false,
                responsive: true,
                columns: [
                    { data: "documentType", className: "text-center" },
                    { data: "documentName", className: "text-center" },
                    {
                        data: "isCheckedARData",
                        className: "text-center",
                        render: function (data) {
                            const checked = data ? "checked" : "";
                            const disabled = window.DetailMode === "VIEW" ? "disabled" : "";

                            return `
                                <input type="checkbox"
                                       class="chk-ar-data"
                                       ${checked}
                                       ${disabled}>
                            `;
                        }

                    }
                ],
                language: {
                    emptyTable: "No document data available."
                }
            });
        },

        //renderStatusDDL(statusList) {

        //    const $ddl = $("#ddlStatusDetail");

        //    if ($ddl.hasClass("select2-hidden-accessible")) {
        //        $ddl.select2("destroy");
        //    }

        //    $ddl.empty().append(`<option value="">Select status</option>`);

        //    statusList?.forEach(item => {
        //        $ddl.append(new Option(item.name, item.id));
        //    });

        //    $ddl.select2({
        //        width: "100%",
        //        placeholder: "Select status",
        //        allowClear: true
        //    });
        //},

        render(data) {
            this.bindText(Binder.text, data);
            this.bindText(Binder.computed, data);
            this.bindInput(Binder.input, data);
        }
    };

    /* ===============================
       LOAD DETAIL
    =============================== */
    async function loadDetail() {
        console.log('window.DetailMode', window.DetailMode)
        const headerData = window.SelectedInvoice;
        if (!headerData) return;

        Renderer.render(headerData);

        try {
            const isEdit = window.DetailMode === "EDIT";

            const documents = isEdit
                ? await APIDetail.getDocumentChecklist(headerData.customerInvoiceID)
                : await APIDetail.getDocumentCheckListHistory(headerData.id);

            window.TotalDocument = documents.length;

            Renderer.renderDocumentTable(documents);

            $("#chkAllARData").prop("disabled", !isEdit);

            if (isEdit) {
                $("#btCNInvoice").show();
                $("#btSubmit").show();
            } else {
                $("#btCNInvoice").hide();
                $("#btSubmit").hide();
            }

        } catch (err) {
            console.error("loadDetail error", err);
        }
    }

    /* ===============================
       COLLECT CHECKLIST
    =============================== */
    function getCheckedDocuments() {

        const table = $("#tblDocumentInvoiceDetail").DataTable();
        const result = [];

        table.rows().every(function () {
            const row = this.data();
            const checked = $(this.node())
                .find(".chk-ar-data")
                .is(":checked");

            if (checked) {
                result.push({
                    mstDocumentInvoiceID: row.id,
               /*     isCheckedARData: true*/
                });
            }
        });

        return result;
    }

    /* ===============================
       SUBMIT
    =============================== */
    async function submit() {
        const checkedDocuments = getCheckedDocuments();
        const totalCheckedDocuments = checkedDocuments.length;

        if (
            !window.TotalDocument ||
            totalCheckedDocuments !== window.TotalDocument
        ) {
            await Swal.fire({
                icon: "warning",
                title: "Incomplete Document",
                text: "Please check all document before submit",
                confirmButtonText: "OK"
            });
            return;
        }

        if (!$("#formChecklist").parsley().validate()) return;

        const payload = {
            InvoiceId: window.SelectedInvoice.id,
            documentIDs: checkedDocuments.map(d => Number(d.mstDocumentInvoiceID))
        };

        const confirm = await Swal.fire({
            title: "Are you sure want to submit?",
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


        if (!confirm.isConfirmed) return;

        try {
            await APIDetail.submitChecklistInvoice(payload);
            const invoiceNumber = $("#detailInvoiceNumber").val()
            await Swal.fire({
                icon: "success",
                title: "Submitted Successfully",
                text: `Checklist Invoice with invoice number ${invoiceNumber} has been approved and submitted to AR Collection for the next process.`,
                confirmButtonText: "Ok"
            });

            $("#pnlDetail").hide();
            $("#pnlGrid").show();
            $("#tblData").DataTable().ajax.reload();    

        } catch (err) {
            Swal.fire({
                icon: "error",
                title: "Failed",
                text: "Submit invoice failed"
            });
        }
    }

    return {
        loadDetail,
        submit
    };

})();

/* ===============================
   CHECK ALL HANDLER
=============================== */
$(document).on("change", "#chkAllARData", function () {
    const checked = this.checked;
    $("#tblDocumentInvoiceDetail")
        .DataTable()
        .rows()
        .nodes()
        .to$()
        .find(".chk-ar-data")
        .prop("checked", checked);
});

$(document).on("change", ".chk-ar-data", function () {
    const table = $("#tblDocumentInvoiceDetail").DataTable();
    const total = table.rows().count();
    const checked = table
        .rows()
        .nodes()
        .to$()
        .find(".chk-ar-data:checked").length;

    $("#chkAllARData").prop("checked", total === checked);
});

function getSelectedInvoiceIdsFromGrid() {
    return $("#tblData input[type=checkbox]:checked")
        .map(function () {
            return $(this).val();
        }).get();
}

function getCurrentInvoiceId() {
    return window.SelectedInvoice.id 
}


/* ===============================
   BUTTON BINDING
=============================== */
$(document).on("click", "#btSubmit", async function (e) {
    e.preventDefault();

    const spinner = Spinner.Create(e.currentTarget);
    spinner.start();

    try {
        await Detail.submit();
    } finally {
        spinner.stop();
    }
});

/* ===============================
   API
=============================== */
const APIDetail = {

    getDocumentChecklist: async (customerID) => {
        const res = await apiCall(
            "ARD",
            `/ChecklistInvoice/DocumentChecklistInvoice?CustomerID=${encodeURIComponent(customerID)}`
        );
        return res.data;
    },

    getDocumentCheckListHistory: async (trxInvoiceHeaderID) => {
        const res = await apiCall(
            "ARD",
            `/ChecklistInvoice/DocumentChecklistInvoice/GetDocumentChecklistHistory?trxInvoiceHeaderID=${encodeURIComponent(trxInvoiceHeaderID)}`
        );
        return res.data;
    },

    getDetailStatus: async (currentStatusID, customerID) => {
        const res = await apiCall(
            "ARD",
            `/ChecklistInvoice/DetailStatus?CurrentStatusID=${encodeURIComponent(currentStatusID)}&CustomerID=${encodeURIComponent(customerID)}`
        );
        return res.data;
    },

    submitChecklistInvoice: async (payload) => {
        return await apiCall(
            "ARD",
            "/ChecklistInvoice/ChecklistInvoiceRequest/Submit",
            "POST",
            payload
        );
    }
};
