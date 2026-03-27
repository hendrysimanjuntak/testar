window.SelectedInvoice = null;
window.InvoiceContext = {
    mode: null,       // BULKY | SINGLE
    invoiceIds: []    // untuk payload
};
window.DetailMode = null;
window.CustomerInvoiceID = null;

const Helpers = {
    apiError(e) {
        throw e?.cause?.errors?.[0] ?? e.message;
    },

    fillDropdown(selector, data, text, value) {
        const $ddl = $(selector);
        $ddl.empty().append(`<option value=""></option>`);

        (data || []).forEach(x => {
            $ddl.append(`<option value="${x[value]}">${x[text]}</option>`);
        });
    },

    initSelect2(selector, placeholder, parent = null) {
        const $el = $(selector);

        $el.attr(
            "data-parsley-errors-container",
            `#${$el.attr("id")}_error`
        );

        $el.select2({
            width: "100%",
            allowClear: true,
            placeholder,
            dropdownParent: parent ? $(parent) : $(document.body)
        })
            .off("change.parsley")
            .on("change.parsley", function () {
                $(this).parsley()?.reset();
            });

        return $el;
    },
    destroySelect2(selector) {
        const $el = $(selector);
        if ($el.hasClass("select2-hidden-accessible")) {
            $el.select2("destroy");
        }
    }
};

const API = {
    async getPICAType() {
        try {
            const res = await apiCall(
                "TBIGSYSDB01_TBGARSystem",
                `/mstPICAType?filter=${encodeURIComponent("ID in (10,11)")}&orderBy=${encodeURIComponent("description asc")}`
            );

            return res.data;
        } catch (e) {
            Helpers.apiError(e);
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
            Helpers.apiError(e);
        }
    },

    async getCompany() {
        try {
            const res = await apiCall(
                "TBIGSYSDB01_TBGARSystem",
                `/mstCompany?orderBy=${encodeURIComponent("companyName asc")}`
            );
            return res.data;
        } catch (e) {
            Helpers.apiError(e);
        }
    },

    async getCustomer(isTelco) {
        try {
            const res = await apiCall(
                "TBIGSYSDB01_TBiGSys",
                `/mstCustomer/GetSimple?isTelco=${isTelco}`
            );
            return res.data;
        } catch (e) {
            Helpers.apiError(e);
        }
    },

    async getInvoiceTerm() {
        try {
            const res = await apiCall(
                "TBIGSYSDB01_TBGARSystem",
                "/mstInvoiceTermType"
            );
            return res.data;
        } catch (e) {
            Helpers.apiError(e);
        }
    },

    async getGrid(params) {
        try {
            const res = await apiCall(
                "ARD",
                "/ChecklistInvoice/Grid",
                "POST",
                params
            );
            return res.data;
        } catch (e) {
            Helpers.apiError(e);
        }
    },

    async saveCNInvoiceBulky(payload) {
        try {
            const response = await apiCall(
                "ARD",
                "/ChecklistInvoice/ChecklistInvoiceRequest/SaveCNInvoiceBulky",
                "POST",
                payload
            );
            return response;
        } catch (error) {
            throw error.cause?.errors?.[0] ?? error.message;
        }
    },

    async saveCNInvoiceSingle(payload) {
        try {
            const response = await apiCall(
                "ARD",
                "/ChecklistInvoice/ChecklistInvoiceRequest/SaveCNInvoiceSingle",
                "POST",
                payload
            );
            return response;
        } catch (error) {
            throw error.cause?.errors?.[0] ?? error.message;
        }
    },

    async approveInvoiceBulky(payload) {
        try {
            const response = await apiCall(
                "ARD",
                "/ChecklistInvoice/ChecklistInvoiceRequest/ApproveInvoiceBulky",
                "POST",
                payload
            );
            return response;
        } catch (error) {
            throw error.cause?.errors?.[0] ?? error.message;
        }
    },
    async GetLogActivity(invoiceID) {
        try {
            const response = await apiCall(
                "ARD",
                `/ChecklistInvoice/LogActivity?trxInvoiceHeaderID=${invoiceID}`,
                "GET"
            );
            return response
        } catch (error) {
            throw error.cause?.errors?.[0] ?? error.message;
        }
    },

    ExportExcel: async function () {
        try {
            const params = new URLSearchParams({
                CompanyID: $("#ddlCompanyInvoiceGrid").val() || null,
                CustomerID: $("#ddlCustomerInvoiceGrid").val() || null,
                StatusVerificationID: $("#ddlStatusVerificationGrid").val()
                    ? Number($("#ddlStatusVerificationGrid").val())
                    : null,
                StartDate: $("#startDatePostingPeriod").val() || null,
                EndDate: $("#endDatePostingPeriod").val() || null,
                InvoiceNumber: $("#tbInvoiceNumberGrid").val() || ""
            });
            const url = `/Finance/ARD/ChecklistInvoice/ExportExcelCheclistInvoice?${params.toString()}`;

            window.open(url, "_blank");

        } catch (error) {
            console.error("Export Excel Error:", error);
            alert(error?.message || "Gagal export Excel");
        }
    }
};

const UI = {
    fillSelect($ddl, data, placeholder) {
        $ddl.empty().append(`<option value="">${placeholder}</option>`);
        if (!Array.isArray(data)) return;

        data.forEach(x => {
            $ddl.append(`<option value="${x.id}">${x.description}</option>`);
        });
        $ddl.trigger("change");
    }
};

async function loadPICAType() {
    try {
        const data = await API.getPICAType();
        UI.fillSelect($("#ddlCNType"), data, "Select PICA Type");

        UI.fillSelect($("#ddlCNReason"), [], "Select PICA Detail");
        $("#ddlCNReason").prop("disabled", true);

    } catch (e) {
        Helpers.apiError(e);
    }
}


$("#ddlCNType").on("change", async function () {
    const typeId = $(this).val();

    Helpers.destroySelect2("#ddlCNReason");

    const $detail = $("#ddlCNReason");

    if (!typeId) return;

    try {
        const data = await API.getPICADetail(typeId);

        data.forEach(x => {
            $detail.append(
                `<option value="${x.id}">${x.description}</option>`
            );
        });

        $detail.prop("disabled", false);

        Helpers.initSelect2(
            "#ddlCNReason",
            "Select PICA Detail",
            "#modalCNInvoice"
        );

    } catch (e) {
        Helpers.apiError(e);
    }
});

// ===============================
// MODE SELECTOR (BULKY / SINGLE)
// ===============================
$(document).on("click", "[data-cn-mode]", function () {
    const mode = $(this).data("cn-mode");

    InvoiceContext.mode = mode;
    InvoiceContext.invoiceIds = [];

    if (mode === "BULKY") {
        InvoiceContext.invoiceIds = getSelectedInvoiceIdsFromGrid();
    } else {
        InvoiceContext.invoiceIds = [getCurrentInvoiceId()];
    }
});

$(document)
    .off("click", "#btnSaveCNInvoice")
    .on("click", "#btnSaveCNInvoice", async function () {

        if (!InvoiceContext.mode) {
            Swal.fire({
                icon: "warning",
                title: "CN Mode not selected",
                text: "Please select CN mode first."
            });
            return;
        }

        const $form = $("#formCNInvoice");
        if (!$form.parsley().validate()) return;

        // =========================
        // BULKY
        // =========================
        if (InvoiceContext.mode === "BULKY") {
            const totalInvoices = InvoiceContext.invoiceIds.length;

            if (totalInvoices < 2) {
                Swal.fire({
                    icon: "warning",
                    title: "Cannot Submit",
                    text: "You must select at least 2 invoices to CN bulky."
                });
                return;
            }

            const confirm = await Swal.fire({
                title: "Are you sure you want to CN?",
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

            const invoices = InvoiceContext.invoiceIds.map(id => {
                const row = Table.instance
                    .rows()
                    .data()
                    .toArray()
                    .find(r => r.id == id || r.invoiceId == id);

                return {
                    invoiceId: Number(id),
                    invoiceNumber: row?.invoiceNumber || ""
                };
            });

            const payload = {
                invoices,
                customerInvoiceID: window.CustomerInvoiceID,
                cnTypeID: Number($("#ddlCNType").val()),
                cnDetailID: Number($("#ddlCNReason").val())
            };

            try {
                disableSaveButton(true);
                await API.saveCNInvoiceBulky(payload);

                let successHtml = "";
                const cnTypeID = Number($("#ddlCNType").val());

                if (cnTypeID == 10) {
                    successHtml = `Total Invoices = ${totalInvoices} has been CN and returned to the 
                       <a href="/Finance/ARD/PostingPrintInvoice" class="fw-bold link-primary" target="_blank">
                           Posting & Print
                       </a> menu for reprint.`;
                } else {
                    successHtml = `Total Invoices = ${totalInvoices} has been CN and returned to the 
                       <a href="/Finance/ARD/BAPSReceive" class="fw-bold link-primary" target="_blank">
                           BAPS Receive
                       </a> menu for reprocessing`;
                }

                await Swal.fire({
                    icon: "success",
                    title: "Invoice Successfully canceled",
                    html: successHtml,
                    confirmButtonText: "Ok"
                });

                location.reload();
            } catch (err) {
                console.error(err);
                Swal.fire({
                    icon: "error",
                    title: "Failed",
                    text: "Failed to save CN Invoice."
                });
            } finally {
                disableSaveButton(false);
            }

            return;
        }

        // =========================
        // SINGLE
        // =========================

        if (InvoiceContext.mode === "SINGLE") {

            const invoiceId = InvoiceContext.invoiceIds[0];

            if (!invoiceId) {
                Swal.fire({
                    icon: "warning",
                    title: "Invoice not found",
                    text: "Invalid invoice ID."
                });
                return;
            }

            const confirm = await Swal.fire({
                title: "Are you sure you want to CN?",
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

            const rowData =
                window.SelectedInvoice ??
                Table.instance
                    .rows()
                    .data()
                    .toArray()
                    .find(r => r.id == invoiceId || r.invoiceId == invoiceId);

            const payload = {
                invoices: [
                    {
                        invoiceId: Number(invoiceId),
                        invoiceNumber: rowData?.invoiceNumber || ""
                    }
                ],
                cnTypeID: Number($("#ddlCNType").val()),
                cnDetailID: Number($("#ddlCNReason").val()),
                customerInvoiceID: window.CustomerInvoiceID
            };

            try {
                disableSaveButton(true);

                if (!confirm.isConfirmed) return;

                await API.saveCNInvoiceSingle(payload);

                let successHtml = "";
                const cnTypeID = Number($("#ddlCNType").val());

                if (cnTypeID == "10") {
                    successHtml = `Invoice number ${rowData?.invoiceNumber} has been CN and returned to the 
                       <a href="/Finance/ARD/PostingPrintInvoice" class="fw-bold link-primary" target="_blank">
                           Posting & Print
                       </a> menu for reprint.`;
                } else {
                    successHtml = `Invoice number ${rowData?.invoiceNumber} has been CN and returned to the 
                       <a href="/Finance/ARD/BAPSReceive" class="fw-bold link-primary" target="_blank">
                           BAPS Receive
                       </a> menu for reprocessing`;
                }

                await Swal.fire({
                    icon: "success",
                    title: "Invoice Successfully canceled",
                    html: successHtml,
                    confirmButtonText: "Ok"
                });


                location.reload();
            } catch (err) {
                console.error(err);
                Swal.fire({
                    icon: "error",
                    title: "Failed",
                    text: "Failed to save CN Invoice."
                });
            } finally {
                disableSaveButton(false);
            }
        }

    });
function disableSaveButton(isDisabled) {
    const $btn = $("#btnSaveCNInvoice");

    $btn.prop("disabled", isDisabled);

    if (isDisabled) {
        $btn.data("text", $btn.text());
        $btn.text("Processing...");
    } else {
        $btn.text($btn.data("text") || "Save");
    }
}

$(document)
    .off("click", "#btnApprove")
    .on("click", "#btnApprove", async function (e) {
        e.preventDefault();
        e.stopPropagation();

        const totalInvoices = InvoiceContext.invoiceIds.length;

        if (totalInvoices < 2) {
            Swal.fire({
                icon: "warning",
                title: "Cannot Submit",
                text: "You must select at least 2 invoices to approve bulky."
            });
            return;
        }

        const confirmResult = await Swal.fire({
            title: "Are you sure you want to approve bulky?",
            text: `You will not be able to undo this process, Total Invoices = ${totalInvoices}`,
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

        if (!confirmResult.isConfirmed) return;

        const invoicesPayload = InvoiceContext.invoiceIds.map(id => {
            const rowData = Table.instance
                .rows()
                .data()
                .toArray()
                .find(r => r.id == id || r.invoiceId == id);

            return {
                invoiceId: Number(id),
                invoiceNumber: rowData?.invoiceNumber || ""
            };
        });

        try {
            await API.approveInvoiceBulky({
                customerInvoiceID: window.CustomerInvoiceID,
                invoices: invoicesPayload
            });

            await Swal.fire({
                icon: "success",
                title: "Submitted Successfully",
                text: `${totalInvoices} invoices have been submitted to AR Collection for the next process.`,
                confirmButtonText: "OK"
            });

            location.reload();

        } catch (error) {
            console.error(error);
            Swal.fire({
                icon: "error",
                title: "Failed",
                text: error || "Approve invoice failed."
            });
        }
    });

const Form = {
    init() {
        $("#formGrid").parsley({
            trigger: "change",
            errorsWrapper: "<div class='parsley-errors-list'></div>",
            errorTemplate: "<div class='text-danger mt-1'></div>",
            errorsContainer: function (ParsleyField) {
                var $element = ParsleyField.$element;
                var $container = $element.closest(".form-group").find(".parsley-error-container");

                if ($container.length === 0) {
                    $container = $('<div class="parsley-error-container"></div>');
                    $element.next(".select2").after($container);
                }

                return $container;
            }
        });

        // Initialize datepicker for Posting Period with Sneat Pro style
        $(".input-daterange").datepicker({
            format: "dd-M-yyyy",
            todayHighlight: true,
            autoclose: true,
            orientation: "auto bottom",
            templates: {
                leftArrow: '<i class="bx bx-chevron-left"></i>',
                rightArrow: '<i class="bx bx-chevron-right"></i>'
            }
        });
    },

    isValid() {
        return $("#formGrid").parsley().validate();
    },

    reset() {
        $("#formGrid")[0].reset();
        $(".select2").val("").trigger("change");
        $("#formGrid").parsley().reset();
        $(".parsley-error-container").empty();
        // Reset datepicker
        $(".input-daterange input").datepicker("clear");
    }
};

function toggleActionButtons() {
    const table = Table.instance;
    const status = $("#ddlStatusVerificationGrid").val();

    $("#actionButtons").addClass("d-none");

    if (!Table.allowLoad || !table) return;

    if (!status) return;

    if (table.rows().count() === 0) return;

    if (status == "9") {
        $("#actionButtons").removeClass("d-none");
    }
}

const Table = {
    instance: null,
    allowLoad: false,

    getParams(dt) {
        return {
            draw: dt.draw,
            start: dt.start,
            length: dt.length,
            search: dt.search,
            order: dt.order,

            CompanyID: $("#ddlCompanyInvoiceGrid").val() || null,
            CustomerID: $("#ddlCustomerInvoiceGrid").val() || null,
            StatusVerificationID: $("#ddlStatusVerificationGrid").val()
                ? Number($("#ddlStatusVerificationGrid").val())
                : null,

            StartDate: $("#startDatePostingPeriod").val() || null,
            EndDate: $("#endDatePostingPeriod").val() || null,
            InvoiceNumber: $("#tbInvoiceNumberGrid").val() || null
        };
    },

    init() {
        if (this.instance) {
            this.instance.clear().draw();
            return;
        }

        this.instance = $("#tblData").DataTable({
            processing: true,
            serverSide: true,
            paging: true,
            scrollX: true,
            autoWidth: true,
            destroy: true,
            deferLoading: 0,
            language: {
                emptyTable: "No data available. Please fill in the criteria and click the search button to begin.",
                processing: "Loading data..."
            },
            buttons: [
                {
                    extend: 'copy',
                    className: 'btn btn-sm btn-label-secondary',
                    text: '<i class="bx bx-copy me-1"></i> Copy',
                    titleAttr: 'Copy'
                },
                {
                    extend: 'excel',
                    className: 'btn btn-sm btn-label-secondary',
                    text: '<i class="bx bx-spreadsheet me-1"></i> Excel',
                    titleAttr: 'Export to Excel',
                    action: function () {
                        API.ExportExcel();
                    }
                },
                {
                    extend: 'colvis',
                    className: 'btn btn-sm btn-label-secondary',
                    text: '<i class="bx bx-columns me-1"></i> Column',
                    titleAttr: 'Show / Hide Columns'
                }
            ],
            dom:
                "<'row'<'col-md-6 col-sm-12'l><'col-md-6 col-sm-12 text-end'<'d-flex flex-column align-items-end'<'dt-buttons-wrap mb-2'B><f>>>>" +
                "r<'table-scrollable't>" +
                "<'row'<'col-md-5 col-sm-12'i><'col-md-7 col-sm-12 text-end'p>>",

            ajax: async (dt, cb) => {
                if (!Table.allowLoad) {
                    return cb({
                        draw: dt.draw,
                        recordsTotal: 0,
                        recordsFiltered: 0,
                        data: []
                    });
                }

                try {
                    const res = await API.getGrid(Table.getParams(dt));
                    cb({
                        draw: res.draw ?? dt.draw,
                        recordsTotal: Number(res.recordsTotal ?? 0),
                        recordsFiltered: Number(res.recordsFiltered ?? 0),
                        data: Array.isArray(res.data) ? res.data : []
                    });
                } catch (e) {
                    console.error(e);
                    cb({
                        draw: dt.draw,
                        recordsTotal: 0,
                        recordsFiltered: 0,
                        data: []
                    });
                }
            },

            columns: [
                {
                    data: null,
                    defaultContent: "",
                    searchable: false,
                    orderable: false,
                    className: "dt-body-center",
                    render: (_, __, row) =>
                        `<input type="checkbox" class="item-checkbox" value="${row.id ?? ""}">`
                },

                {
                    data: null,
                    defaultContent: "",
                    searchable: false,
                    orderable: false,
                    className: "dt-body-center",
                    render: (_, __, row) => {
                        const showEdit = row.mstARActivityStatusID === 9;
                        const showView = row.mstARActivityStatusID === 10;

                        return `
                            <div class="d-flex gap-1 justify-content-center">
                                ${showEdit ? `
                                    <button type="button"
                                            class="btn btn-primary btn-xs btn-edit"
                                            title="Edit">
                                        <i class="bx bx-edit"></i>
                                    </button>
                                ` : ``}

                                ${showView ? `
                                    <button type="button"
                                            class="btn btn-primary btn-xs btn-view"
                                            title="View">
                                        <i class="bx bx-show"></i>
                                    </button>
                                ` : ``}

                                <button type="button"
                                        class="btn btn-primary btn-xs btn-history"
                                        title="History">
                                    <i class="bx bx-history"></i>
                                </button>
                            </div>
                        `;
                    }
                },
                { data: "verificationStatus", defaultContent: "", searchable: true },
                { data: "invoiceNumber", defaultContent: "", searchable: true },
                { data: "invoiceTemp", defaultContent: "", searchable: true },
                {
                    data: "createdDate",
                    defaultContent: "",
                    render: d => Common.Format.ConvertJSONDate(d), searchable: true
                },
                { data: "invoiceTermType", defaultContent: "", searchable: true },
                { data: "taxNumber", defaultContent: "", searchable: true },
                { data: "companyInvoice", defaultContent: "", searchable: true },
                { data: "customerInvoice", defaultContent: "", searchable: true },

                {
                    data: "totalAmount",
                    defaultContent: "0",
                    className: "text-end",
                    render: d => Common.Format.CommaSeparationUS(d), searchable: true
                },
                {
                    data: "discountAmount",
                    defaultContent: "0",
                    className: "text-end",
                    render: d => Common.Format.CommaSeparationUS(d), searchable: true
                },
                {
                    data: "penaltyAmount",
                    defaultContent: "0",
                    className: "text-end",
                    render: d => Common.Format.CommaSeparationUS(d), searchable: true
                },
                {
                    data: "ppnAmount",
                    defaultContent: "0",
                    className: "text-end",
                    render: d => Common.Format.CommaSeparationUS(d), searchable: true
                },

                { data: "postedBy", defaultContent: "" },
                {
                    data: "postedDate",
                    defaultContent: "",
                    render: d => Common.Format.ConvertJSONDate(d), searchable: true
                },
                {
                    data: "checklistByARData", defaultContent: "",
                    render: d => Common.Format.ConvertJSONDate(d), searchable: true
                },
                {
                    data: "checklistByARCollection", defaultContent: "",
                    render: d => Common.Format.ConvertJSONDate(d), searchable: true
                },
                /*                { data: "remarks", defaultContent: "", searchable: true },*/
                { data: "invoiceNonRevenue", defaultContent: "", searchable: true }
            ],

            columnDefs: [
                { targets: "_all", className: "dt-head-center" }
            ],

            initComplete() {
                const api = this.api();

                $(api.column(0).header()).html(
                    `<input type="checkbox" id="checkAllDataTable">`
                );

                $("#checkAllDataTable").on("change", function () {
                    const checked = this.checked;

                    InvoiceContext.invoiceIds = [];

                    Table.instance
                        .rows({ page: "current" })
                        .nodes()
                        .to$()
                        .find(".item-checkbox")
                        .each(function () {
                            $(this).prop("checked", checked);

                            if (checked) {
                                InvoiceContext.invoiceIds.push(Number(this.value));
                            }
                        });
                });

            }
        });

        this.instance.on("draw.dt", function () {
            toggleActionButtons();
            Table.instance.columns.adjust();
        });

    },

    reload() {
        this.allowLoad = true;
        return new Promise(r =>
            this.instance.ajax.reload(() => {
                toggleActionButtons();
                r();
            }, true)
        );
    }
};

const Control = {
    async init() {
        Form.init();
        this.initPlugins();
        this.bindEvents();
        this.loadDropdowns();
        Table.init();
        this.showGrid();
    },

    initPlugins() {
        Helpers.initSelect2(".select2");

        const MAX_POSTING_DAYS = 30;

        $("#startDatePostingPeriod, #endDatePostingPeriod").datepicker({
            format: "dd-M-yyyy",
            autoclose: true,
            todayHighlight: true
        });

        const today = new Date();
        const startDate = new Date();
        startDate.setDate(today.getDate() - MAX_POSTING_DAYS);

        $("#endDatePostingPeriod").datepicker("setDate", today);
        $("#startDatePostingPeriod").datepicker("setDate", startDate);
    },

    bindEvents() {
        $("#cbIsTelcoGrid").on("change", async function () {
            const isTelco = $(this).is(":checked");

            Helpers.destroySelect2("#ddlCustomerInvoiceGrid");

            $("#ddlCustomerInvoiceGrid")
                .empty()
                .append(`<option value=""></option>`);

            await Control.loadCustomer(isTelco);

            Helpers.initSelect2("#ddlCustomerInvoiceGrid", "Select Customer");
        });

        $("#btSearch").on("click", async e => {
            e.preventDefault();
            if (!Form.isValid()) return;
            window.CustomerInvoiceID = $('#ddlCustomerInvoiceGrid').val();
            const spinner = Spinner.Create(e.currentTarget);
            spinner.start();
            await Table.reload();
            spinner.stop();
        });

        $("#ddlStatusVerificationGrid").on("change", function () {
            toggleActionButtons();
        });


        $("#btReset").on("click", async () => {
            Form.reset();
            $("#actionButtons").addClass("d-none");
            await this.loadDropdowns();
        });

        const MAX_POSTING_DAYS = 30;

        const $startPosting = $("#startDatePostingPeriod");
        const $endPosting = $("#endDatePostingPeriod");

        function addDays(date, days) {
            const d = new Date(date);
            d.setDate(d.getDate() + days);
            return d;
        }

        function diffDays(start, end) {
            return Math.floor((end - start) / (1000 * 60 * 60 * 24));
        }

        // =====================
        // START DATE CHANGED
        // =====================
        $startPosting.on("changeDate", function (e) {
            const startDate = e.date;
            if (!startDate) return;

            let endDate = $endPosting.datepicker("getDate");

            if (!endDate) {
                $endPosting.datepicker("setDate", addDays(startDate, MAX_POSTING_DAYS));
                return;
            }

            const range = diffDays(startDate, endDate);

            if (range > MAX_POSTING_DAYS) {
                $endPosting.datepicker("setDate", addDays(startDate, MAX_POSTING_DAYS));
            }
        });

        // =====================
        // END DATE CHANGED
        // =====================
        $endPosting.on("changeDate", function (e) {
            const endDate = e.date;
            if (!endDate) return;

            let startDate = $startPosting.datepicker("getDate");

            if (!startDate) {
                $startPosting.datepicker("setDate", addDays(endDate, -MAX_POSTING_DAYS));
                return;
            }

            const range = diffDays(startDate, endDate);

            if (range > MAX_POSTING_DAYS) {
                $startPosting.datepicker("setDate", addDays(endDate, -MAX_POSTING_DAYS));
            }
        });


        $("#tblData").on("click", ".btn-view", async function () {
            window.SelectedInvoice = Table.instance
                .row($(this).closest("tr"))
                .data();

            window.DetailMode = "VIEW";

            Control.showDetail();

            if (window.Detail && typeof window.Detail.loadDetail === "function") {
                await window.Detail.loadDetail();
            } else {
                console.error("Detail module not loaded");
                Swal.fire({
                    icon: "error",
                    title: "Error",
                    text: "Detail module is not available."
                });
            }
        });


        $("#tblData").on("click", ".btn-edit", function () {
            window.SelectedInvoice = Table.instance
                .row($(this).closest("tr"))
                .data();

            window.DetailMode = "EDIT";
            Control.showDetail();
            window.Detail.loadDetail();
        });

        $(document).on("click", "#btBack", () => this.showGrid());

        $("#tblData").on("change", ".item-checkbox", function () {
            const id = Number($(this).val());

            if (this.checked) {
                if (!InvoiceContext.invoiceIds.includes(id)) {
                    InvoiceContext.invoiceIds.push(id);
                }
            } else {
                InvoiceContext.invoiceIds =
                    InvoiceContext.invoiceIds.filter(x => x !== id);
            }

        });

        $(document).off("click", ".btn-history").on("click", ".btn-history", async function () {
            const table = $("#tblData").DataTable();
            const rowData = table.row($(this).closest("tr")).data();
            var response = await API.GetLogActivity(rowData.id);

            let html = `
                <div class="card m-0">
                    <header class="card-header bg-primary text-white">
                        <div class="caption">
                            <i class="fa fa-filter"></i>
                            <span class="caption-subject">Log History</span>
                        </div>
                    </header>

                    <div class="card-body pt-2">
                        <div class="d-flex align-items-center mb-3">
                            <select class="form-select form-select-sm w-auto me-2">
                                <option selected>10</option>
                                <option>25</option>
                                <option>50</option>
                            </select>
                            <span class="text-muted small">Rows per page</span>
                        </div>

                        <!-- Tambahkan wrapper scroll di sini -->
                        <div class="table-responsive" style="overflow-x:auto; max-height:60vh;">
                            <table class="table table-bordered align-middle mb-0 text-nowrap">
                                <thead class="table-light">
                                    <tr class="text-center">
                                        <th>Activity</th>
                                        <th>Date</th>
                                        <th>Updated By</th>
                                        <th>Remark</th>
                                    </tr>
                                </thead>
                                <tbody>
            `;

            response.data.forEach(item => {
                html += `
                    <tr>
                        <td>${item.activity}</td>
                        <td>${Common.Format.ConvertJSONDate(item.createdDate)}</td >
                        <td>${item.createdBy}</td>
                        <td>${item.remark}</td>
                    </tr>
                `;
            });

            html += `
                                </tbody>
                            </table>
                        </div>

                        <div class="modal-footer d-flex justify-content-center mt-3 p-0 mb-3">
                            <button type="button" class="btn btn-light text-dark btn-sm" id="btnBackHistory">Back</button>
                        </div>
                    </div>
                </div>
            `;

            Swal.fire({
                html: html,
                width: '70%',
                showConfirmButton: false,
                background: 'transparent',
                showCloseButton: false,
                customClass: {
                    popup: 'p-0 border-0 shadow-none swal2-no-padding',
                    container: 'swal2-no-background'
                },
                didOpen: () => {
                    $(".swal2-html-container").css({
                        "padding": "0",
                        "margin": "0",
                        "text-align": "left"
                    });

                    $(".swal2-popup").css({
                        "overflow": "visible"
                    });

                    $("#btnBackHistory").on("click", function () {
                        Swal.close();
                    });
                }
            });
        });


        $('#modalCNInvoice').on('shown.bs.modal', async function () {
            const $form = $("#formCNInvoice");
            $form.parsley().reset();

            Helpers.destroySelect2("#ddlCNType");
            Helpers.destroySelect2("#ddlCNReason");

            Helpers.initSelect2("#ddlCNType", "Select PICA Type", "#modalCNInvoice");

            Helpers.initSelect2("#ddlCNReason", "Select PICA Detail", "#modalCNInvoice");

            await loadPICAType();
        });

    },

    async loadDropdowns() {
        await Promise.all([
            this.loadCompany(),
            this.loadCustomer(true),
            this.loadInvoiceTerm(),
            this.loadStatus()
        ]);
    },

    async loadCompany() {
        const data = await API.getCompany();
        Helpers.fillDropdown("#ddlCompanyInvoiceGrid", data, "companyName", "companyAlias");
        Helpers.initSelect2("#ddlCompanyInvoiceGrid", "Select Company");
    },

    async loadCustomer(isTelco) {
        const data = (await API.getCustomer(isTelco)).map(x => ({
            ...x,
            displayText: `${x.customerID} - ${x.customerName}`
        }));

        Helpers.fillDropdown("#ddlCustomerInvoiceGrid", data, "displayText", "customerID");
        Helpers.initSelect2("#ddlCustomerInvoiceGrid", "Select Customer");
    },

    async loadInvoiceTerm() {
        const data = await API.getInvoiceTerm();
        Helpers.fillDropdown("#ddlInvoiceTermTypeGrid", data, "description", "id");
        Helpers.initSelect2("#ddlInvoiceTermTypeGrid", "Select Invoice Term");
    },

    async loadStatus() {
        const data = [
            { id: "", text: "All" },
            { id: 9, text: "Printed Invoice" },
            { id: 10, text: "Waiting for AR Collection Verification" }
        ];

        Helpers.fillDropdown("#ddlStatusVerificationGrid", data, "text", "id");
        Helpers.initSelect2("#ddlStatusVerificationGrid", "Select Status");
    },

    showGrid() {
        $("#pnlDetail").hide();
        $("#pnlGrid").fadeIn(150);
    },

    showDetail() {
        $("#pnlGrid").hide();
        $("#pnlDetail").fadeIn(150);
    }
};

$(document).ready(() => Control.init());
