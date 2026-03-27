window.Detail = (function () {

    /* =========================
       BINDER
    ========================= */
    const Binder = {
        text: [
            { selector: "#detailCompanyInvoice", field: "companyInvoice" },
            { selector: "#detailTaxNumber", field: "taxInvoiceNumber" },
            { selector: "#detailCustomerInvoice", field: "customerInvoice" },
            { selector: "#detailInvoiceNumber", field: "invoiceNumber" },
            {
                selector: "#detailInvoiceDate",
                field: "invoiceDate",
                format: v => Common.Format.ConvertJSONDate(v)
            },
            {
                selector: "#detailPPNAmount",
                field: "ppnAmount",
                format: v => Common.Format.CommaSeparationUS(v)
            },
            {
                selector: "#detailTotalAmount",
                field: "totalInvoice",
                format: v => Common.Format.CommaSeparationUS(v)
            }
        ],
        computed: [
            {
                selector: "#detailDPPAmount",
                compute: d => (d.totalInvoice || 0) - (d.ppnAmount || 0),
                format: v => Common.Format.CommaSeparationUS(v)
            }
        ]
    };

    /* =========================
       RENDERER
    ========================= */
    const Renderer = {

        bindText(binders, data) {
            binders.forEach(b => {
                let value = b.compute ? b.compute(data) : data[b.field];
                if (b.format) value = b.format(value);
                $(b.selector).text(value ?? "-");
            });
        },

        render(data) {
            this.bindText(Binder.text, data);
            this.bindText(Binder.computed, data);
        },

        /* ===== DOCUMENT TABLE ===== */
        renderDocumentTable(data) {

            if ($.fn.DataTable.isDataTable("#tblDocumentInvoiceDetail")) {
                $("#tblDocumentInvoiceDetail").DataTable().clear().destroy();
            }

            const isView = window.DetailMode === "VIEW";

            const table = $("#tblDocumentInvoiceDetail").DataTable({
                data,
                paging: true,
                searching: true,
                ordering: false,
                pageLength: 10,
                columns: [
                    {
                        data: "id",
                        visible: false,
                        searchable: false
                    },
                    { data: "documentType", className: "text-center", title: "Document" },
                    { data: "documentName", className: "text-center", title: "Item" },
                    {
                        data: "isCheckedARData",
                        className: "text-center",
                        render: v => `<input type="checkbox" class="form-check-input" disabled ${v ? "checked" : ""}>`
                    },
                    {
                        data: "isReceivedARCollection",
                        className: "text-center",
                        title: `
                            <input type="checkbox" class="form-check-input" id="chkReceivedAll" ${isView ? "disabled" : ""}>
                            <span class="ms-1">Received</span>
                        `,
                        render: v => `
                            <input type="checkbox"
                                class="chk-received form-check-input"
                                ${v ? "checked" : ""}
                                ${isView ? "disabled" : ""}>
                        `
                    },
                    {
                        data: "remarkARCollection",
                        render: v => `
                            <input type="text"
                                class="form-control form-control-sm remark-input"
                                value="${v ?? ""}"
                                ${isView ? "disabled" : ""}>
                        `
                    }
                ],
                drawCallback: function () {
                    const api = this.api();
                    const allChecked = api.rows().data().toArray()
                        .every(d => d.isReceivedARCollection === true);

                    $("#chkReceivedAll").prop("checked", allChecked);
                },
                language: {
                    emptyTable: "No document data available."
                }
            });

            if (isView) return;

            /* ===== EVENT (NON VIEW) ===== */
            $(document).off("change", "#chkReceivedAll")
                .on("change", "#chkReceivedAll", function () {
                    const checked = this.checked;
                    table.rows().every(function () {
                        const d = this.data();
                        d.isReceivedARCollection = checked;
                        this.data(d);
                    });
                    table.draw(false);
                });

            $(document).off("change", ".chk-received")
                .on("change", ".chk-received", function () {
                    const row = table.row($(this).closest("tr"));
                    const data = row.data();
                    data.isReceivedARCollection = this.checked;
                    row.data(data);

                    const allChecked = table.rows().data().toArray()
                        .every(d => d.isReceivedARCollection === true);

                    $("#chkReceivedAll").prop("checked", allChecked);
                });

            $(document).off("input", ".remark-input")
                .on("input", ".remark-input", function () {
                    const row = table.row($(this).closest("tr"));
                    const data = row.data();

                    data.remarkARCollection = this.value;
                });

        },

        /* ===== STATUS DDL (EDIT MODE) ===== */
        renderStatusDDL(statusList) {
            const $ddl = $("#ddlStatusDetail");

            if ($ddl.hasClass("select2-hidden-accessible")) {
                $ddl.select2("destroy");
            }

            $ddl.empty().append(`<option value="">Select status</option>`);

            statusList?.forEach(i =>
                $ddl.append(new Option(i.name, i.id))
            );

            $ddl.select2({ width: "100%", allowClear: true });
        },

        /* ===== STATUS + REMARK (VIEW MODE) ===== */
        renderSubmitOperatorDetail(detail) {
            if (!detail) return;

            $("#ddlStatusDetail")
                .empty()
                .append(`<option value="${detail.statusID}" selected>${detail.statusName}</option>`)
                .prop("disabled", true);

            $("#txtRemarkDetail")
                .val(detail.remark ?? "")
                .prop("readonly", true);
        }
    };

    /* =========================
       LOAD DETAIL
    ========================= */
    async function loadDetail() {
        const headerData = window.SelectedInvoice;
        if (!headerData) return;

        Renderer.render(headerData);

        if (window.DetailMode === "VIEW") {
            const detail = await APIDetail.getSubmitOperatorDetail(headerData.id);
            Renderer.renderSubmitOperatorDetail(detail);
            $("#btnSubmit").hide();
        } else {
            const statusList = await APIDetail.getDetailStatus(
                headerData.verificationStatusID,
                headerData.customerInvoiceID
            );
            Renderer.renderStatusDDL(statusList);
        }

        const documents = await APIDetail.getDocumentChecklist(headerData.id);
        Renderer.renderDocumentTable(documents);
    }

    return { loadDetail };

})();

/* =========================
   COLLECTOR
========================= */
const DetailCollector = {

    getStatus() {
        return $("#ddlStatusDetail").val();
    },

    getDocuments() {
        const table = $("#tblDocumentInvoiceDetail").DataTable();
        return table.rows().data().toArray();
    },

    isAllReceivedChecked() {
        const table = $("#tblDocumentInvoiceDetail").DataTable();
        return table.rows().data().toArray()
            .every(d => d.isReceivedARCollection === true);
    }
};

/* =========================
   ACTION
========================= */
const DetailAction = (function () {

    async function submit() {
        const header = window.SelectedInvoice;
        console.log('header', header)
        if (!header) return;

        const status = parseInt(DetailCollector.getStatus(), 10);
        console.log(status);
        if (isNaN(status)) {
            Swal.fire("Warning", "Please select status", "warning");
            return;
        }

        if (status === 1 && !DetailCollector.isAllReceivedChecked()) {
            Swal.fire("Warning", "All documents must be received", "warning");
            return;
        }

        const documents = DetailCollector.getDocuments().map(d => ({
            mstDocumentInvoiceID: d.id,
            documentType: d.documentType,
            documentName: d.documentName,
            isReceivedARCollection: !!d.isReceivedARCollection,
            remarkARCollection: d.remarkARCollection ?? ""
        }));

        const payload = {
            trxInvoiceID: header.id,
            status: status,
            documents: documents
        };

        let titleConfirmHtml = "";

        if (status == "1") {
            titleConfirmHtml = "Are you sure you want to approve?"
        } else if (status == "0") {
            titleConfirmHtml = "Are you sure you want to reject?"
        } else if (status == "2") {
            titleConfirmHtml = "Are you sure you want to submit?"
        }

        const confirm = await Swal.fire({
            title: titleConfirmHtml,
            text: "You will not be able to undo this process",
            icon: "warning",
            showCancelButton: true,
            cancelButtonText: "Cancel",
            confirmButtonText: "Yes",
            buttonsStyling: false,
            customClass: {
                cancelButton: "btn btn-label-secondary swal-cancel-gap",
                confirmButton: "btn btn-primary"
            }
        });

        if (!confirm.isConfirmed) return;

        await APIDetail.submitDetail(payload);

        const invoiceNumber = $("#detailInvoiceNumber").val();

        let successHtml = "";
        let titleHtml = "";

        if (status == "1") {
            titleHtml = "Approved Successfully",
                successHtml = `Checklist Invoice with invoice number ${invoiceNumber} has been approved. You can continue to
                       <a href="/Finance/ARR/ARProcess" class="fw-bold link-primary" target="_blank">
                           AR Process
                       </a> menu.`;
        } else if (status == "0") {
            titleHtml = "Rejected Successfully",
                successHtml = `Checklist Invoice with invoice number ${invoiceNumber} has been Rejected and returned to the Posting & Print menu for reprocessing`;
        } else if (status == "2") {
            titleHtml = "Approved Successfully",
                successHtml = `Checklist Invoice with invoice number ${invoiceNumber} has been updated to Waiting GR / SAP.`;
        }

        await Swal.fire({
            icon: "success",
            title: titleHtml,
            html: successHtml,
            confirmButtonText: "Ok"
        });

        location.reload();
    }

    function bind() {
        $(document).on("click", "#btnSubmit", async function (e) {
            e.preventDefault();

            const spinner = Spinner.Create(e.currentTarget);
            spinner.start();

            try {
                await submit();
            } finally {
                spinner.stop();
            }
        });

        $(document).on("click", "#btnBack", () => location.reload());
    }


    return { bind };

})();

/* =========================
   API
========================= */
const APIDetail = {

    getDocumentChecklist: async invoiceID =>
        (await apiCall("ARR",
            `/SubmitOperator/DocumentInvoiceChecklist?trxInvoiceID=${invoiceID}`
        )).data,

    getDetailStatus: async (currentStatusID, customerID) =>
        (await apiCall("ARR",
            `/SubmitOperator/DetailStatus?CurrentStatusID=${currentStatusID}&CustomerID=${customerID}`
        )).data,

    submitDetail: async payload =>
        apiCall("ARR",
            "/SubmitOperator/SubmitOperatorRequest/SubmitSingle",
            "POST",
            payload
        ),

    getSubmitOperatorDetail: async invoiceID =>
        (await apiCall("ARR",
            `/SubmitOperator/SubmitOperatorDetail?trxInvoiceID=${invoiceID}`
        )).data
};

$(document).ready(() => {
    DetailAction.bind();
});
