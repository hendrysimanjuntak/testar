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

        $el.removeAttr("data-parsley-errors-container");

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
    },
};

const API = {
    async getDetailStatus(currentStatusID, customerID) {
        const res = await apiCall(
            "ARR",
            `/SubmitOperator/DetailStatus?CurrentStatusID=${currentStatusID}&CustomerID=${customerID}`
        );
        return res.data;
    },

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
                "ARR",
                "/SubmitOperator/Grid",
                "POST",
                params
            );
            return res.data;
        } catch (e) {
            Helpers.apiError(e);
        }
    },

    async submitInvoiceBulky(payload) {
        try {
            const response = await apiCall(
                "ARR",
                "/SubmitOperator/SubmitOperatorRequest/SubmitInvoiceBulky",
                "POST",
                payload
            );
            return response;
        } catch (error) {
            throw error.cause?.errors?.[0] ?? error.message;
        }
    },
    async GetLogActivity(invoiceID) {
        //sementara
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
                StartDate: $("#StartDateChecklistARData").val() || null,
                EndDate: $("#EndDateChecklistARData").val() || null,
                InvoiceNumber: $("#tbInvoiceNumberGrid").val() || ""
            });
            const url = `/Finance/ARR/SubmitOperator/ExportExcelSubmitOperator?${params.toString()}`;

            window.open(url, "_blank");

        } catch (error) {
            console.error("Export Excel Error:", error);
            alert(error?.message || "Gagal export Excel");
        }
    }
};

async function bindBulkyStatus() {
    try {
        const currentStatusID = $("#ddlStatusVerificationGrid").val();
        const customerID = window.CustomerInvoiceID;

        if (!currentStatusID || !customerID) {
            throw "Current status or customer not found";
        }

        const data = await API.getDetailStatus(
            currentStatusID,
            customerID
        );

        console.log('data', data)

        const $ddl = $("#ddlStatus");
        $ddl.empty().append(`<option value=""></option>`);

        if (Array.isArray(data)) {
            data.forEach(x => {
                $ddl.append(
                    `<option value="${x.id}">
                        ${x.name}
                     </option>`
                );
            });
        }

        Helpers.destroySelect2("#ddlStatus");
        Helpers.initSelect2(
            "#ddlStatus",
            "Select Status",
            "#modalSubmitBulky"
        );

    } catch (e) {
        console.error(e);
        Swal.fire({
            icon: "error",
            title: "Error",
            text: "Failed to load status"
        });
    }
}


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

$(document)
    .off("click", "#btnSubmitBulky")
    .on("click", "#btnSubmitBulky", async function (e) {
        e.preventDefault();
        e.stopPropagation();

        if (!InvoiceContext.invoiceIds || InvoiceContext.invoiceIds.length <= 1) {
            Swal.fire({
                icon: "warning",
                title: "Validation",
                text: "Please select more than one data to proceed"
            });
            return;
        }

        await bindBulkyStatus();
        const $form = $("#formCNInvoice");
        $form[0].reset();
        $form.parsley().reset();
        const modal = new bootstrap.Modal(
            document.getElementById("modalSubmitBulky"),
            { backdrop: "static", keyboard: false }
        );
        modal.show();
    });



$(document)
    .off("click", "#btnTrxSubmitBulky")
    .on("click", "#btnTrxSubmitBulky", async function () {
        const form = $("#formCNInvoice");
        if (!form.parsley().validate()) {
            return;
        }

        const totalInvoices = InvoiceContext.invoiceIds.length;
        const status = $("#ddlStatus").val();

        const confirmResult = await Swal.fire({
            title: "Are you sure you want to approve bulky?",
            html: `
                <p>You will not be able to undo this process</p>
                <p class="mt-2">
                    <strong>Total selected invoices : ${totalInvoices}</strong>
                </p>
            `,
            icon: "warning",
            showCancelButton: true,
            reverseButtons: true,
            buttonsStyling: false,
            customClass: {
                confirmButton: "btn btn-primary",
                cancelButton: "btn btn-light me-2"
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
            await API.submitInvoiceBulky({
                customerInvoiceID: window.CustomerInvoiceID,
                status: status,
                remarks: $("#txtRemarks").val().trim(),
                invoices: invoicesPayload
            });

            // close modal
            bootstrap.Modal.getInstance(
                document.getElementById("modalSubmitBulky")
            ).hide();

            let successHtml = "";

            if (status == "2") {
                successHtml = `
                    <p>
                        <strong>${totalInvoices}</strong> invoice status has been updated to
                        <strong>Waiting GR</strong>.
                    </p>
                `;
            }
            else if (status == "1") {
                successHtml = `
                    <p>
                        Checklist <strong>${totalInvoices}</strong> invoice has been approved.
                    </p>
                    <p class="mt-2">
                        You can continue to
                        <a href="/Finance/ARR/ARProcess" class="fw-bold link-primary" target="_blank">
                            AR Process menu
                        </a>
                        .
                    </p>
                `;
            }
            else if (status == "0") {
                successHtml = `
                    <p>
                        Checklist <strong>${totalInvoices}</strong> invoice has been rejected
                        and returned to the <strong>Posting &amp; Print</strong> menu for
                        reprocessing.
                    </p>
                `;
            }

            await Swal.fire({
                icon: "success",
                title: "Success",
                html: successHtml,
                confirmButtonText: "Ok"
            });

            location.reload();

        } catch (error) {
            console.error(error);

            await Swal.fire({
                icon: "error",
                title: "Failed",
                text: "Approve invoice failed.",
                confirmButtonText: "Ok"
            });

            location.reload();
        }
    });

const Form = {
    init() {
        $("#formGrid").parsley({
            trigger: "change",
            errorsWrapper: "<div class='parsley-errors-list'></div>",
            errorTemplate: '<div class="text-danger small mt-1"></div>',
            errorsContainer(field) {
                const $element = field.$element;

                if ($element.hasClass("select2-hidden-accessible")) {
                    let $container = $element.next(".select2").parent().find(".parsley-error-container");

                    if ($container.length === 0) {
                        $container = $('<div class="parsley-error-container"></div>');
                        $element.next(".select2").after($container);
                    }

                    return $container;
                }

                return $element.parent();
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
    }
};

function toggleActionButtons() {
    const table = Table.instance;
    const status = $("#ddlStatusVerificationGrid").val();

    $("#actionButtons").addClass("d-none");

    if (!Table.allowLoad || !table) return;

    if (!status) return;

    if (table.rows().count() === 0) return;

    if (status == "10" || status == "11" || status == "20") {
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
            companyId: $("#ddlCompanyInvoiceGrid").val() || null,
            customerId: $("#ddlCustomerInvoiceGrid").val() || null,
            statusVerificationId: $("#ddlStatusVerificationGrid").val() || null,
            /*            invoiceTermTypeID: $("#ddlInvoiceTermTypeGrid").val() || null,*/
            startDate: $("#StartDateChecklistARData").val() || null,
            endDate: $("#EndDateChecklistARData").val() || null,
            invoiceNumber: $("#tbInvoiceNumberGrid").val() || null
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
            autoWidth: false,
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

            headerCallback: function (thead) {
                $(thead).find("th").eq(0).html(
                    '<input type="checkbox" id="checkAllDataTable" class="form-check-input">'
                );
            },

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
                    orderable: false,
                    className: "dt-body-center",
                    render: (_, __, row) =>
                        `<input type="checkbox" class="item-checkbox form-check-input" value="${row.id}">`
                },

                {
                    data: null,
                    orderable: false,
                    className: "dt-body-center",
                    render: (_, __, row) => {
                        const showEdit = row.verificationStatusID == 10 || row.verificationStatusID == 11 || row.verificationStatusID == 20;
                        const showView = row.verificationStatusID == 12;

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
                { data: "verificationStatus" },
                { data: "invoiceNumber" },
                {
                    data: "invoiceDate",
                    render: d => Common.Format.ConvertJSONDate(d)
                },
                { data: "invoiceNonRevenue" },
                { data: "taxInvoiceNumber" },
                { data: "companyInvoice" },
                { data: "customerInvoice" },
                {
                    data: "totalInvoice",
                    className: "text-end",
                    render: d => Common.Format.CommaSeparationUS(d)
                },
                {
                    data: "checklistDateByARData",
                    render: d => Common.Format.ConvertJSONDate(d)
                },
                {
                    data: "checklistDateByARCollection",
                    render: d => Common.Format.ConvertJSONDate(d)
                },
                {
                    data: "remarks",
                    defaultContent: ""
                }
            ],

            columnDefs: [
                { targets: "_all", className: "dt-head-center" }
            ]
        });

        $(document).on("change", "#checkAllDataTable", function () {
            const checked = this.checked;
            InvoiceContext.invoiceIds = [];

            Table.instance
                .rows({ page: "current" })
                .nodes()
                .to$()
                .find(".item-checkbox")
                .each(function () {
                    if ($(this).is(":disabled")) return;

                    $(this).prop("checked", checked);

                    if (checked) {
                        InvoiceContext.invoiceIds.push(Number(this.value));
                    }
                });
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
        const today = new Date();
        const startDate = new Date(today);
        startDate.setDate(today.getDate() - 30);

        $("#EndDateChecklistARData").val(moment(today).format('DD-MMM-YYYY'));
        $("#StartDateChecklistARData").val(moment(startDate).format('DD-MMM-YYYY'));

        $("#StartDateChecklistARData").datepicker({
            format: "dd-M-yyyy",
            autoclose: true,
            todayHighlight: true,
            orientation: "auto bottom",
            templates: {
                leftArrow: '<i class="bx bx-chevron-left"></i>',
                rightArrow: '<i class="bx bx-chevron-right"></i>'
            }
        }).on("changeDate", function (e) {
            if (!e.date) return;

            const start = moment(e.date);
            const newEnd = moment(start).add(30, 'days');

            $("#EndDateChecklistARData")
                .datepicker('setDate', newEnd.toDate())
                .val(newEnd.format('DD-MMM-YYYY'));
        });

        $("#EndDateChecklistARData").datepicker({
            format: "dd-M-yyyy",
            autoclose: true,
            todayHighlight: true,
            orientation: "auto bottom",
            templates: {
                leftArrow: '<i class="bx bx-chevron-left"></i>',
                rightArrow: '<i class="bx bx-chevron-right"></i>'
            }
        }).on("changeDate", function (e) {
            if (!e.date) return;

            const end = moment(e.date);
            const newStart = moment(end).subtract(30, 'days');

            $("#StartDateChecklistARData")
                .datepicker('setDate', newStart.toDate())
                .val(newStart.format('DD-MMM-YYYY'));
        });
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


        $("#tblData").on("click", ".btn-view", function () {
            window.SelectedInvoice = Table.instance
                .row($(this).closest("tr"))
                .data();

            window.DetailMode = "VIEW";

            Control.showDetail();
            window.Detail.loadDetail();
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

            if ($(this).is(":disabled")) return;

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

            $("#ddlCNReason")
                .empty()
                .append(`<option value="">-- Select PICA Detail --</option>`)
                .prop("disabled", true);

            await loadPICAType();
        });

        $('#modalSubmitBulky').on('hidden.bs.modal', function () {
            const $form = $("#formCNInvoice");
            $form[0].reset();
            $form.parsley().reset();
            $("#ddlStatus").empty();
            $(".parsley-error-container").empty();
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
            { id: 10, text: "Waiting for AR Collection Verification" },
            { id: 12, text: "Received by AR Collection" },
            { id: 13, text: "Rejected by AR Collection" },
            { id: 20, text: "CN Internal from AR Process" },
            { id: 11, text: "Waiting GR / SAP" },
            /*     { id: 14, text: "Waiting for Payment" }*/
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
