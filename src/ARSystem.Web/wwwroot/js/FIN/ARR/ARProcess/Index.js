window.InvoiceContext = {
    invoiceIds: []
};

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
        $el.attr("data-parsley-errors-container", `#${$el.attr("id")}_error`);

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
                "/ARProcess/Grid",
                "POST",
                params
            );
            return res.data;
        } catch (e) {
            Helpers.apiError(e);
        }
    },

    async getDocumentReceipt(invoiceID) {
        const res = await apiCall(
            "ARR",
            `/ARProcess/Document/GetDocumentReceipt?InvoiceID=${invoiceID}`

        );
        return res.data;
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

const Form = {
    init() {
        $("#formGrid").parsley({
            trigger: "change",
            errorsWrapper: "<div></div>",
            errorTemplate: '<div class="text-danger"></div>',
            errorsContainer(field) {
                return field.$element.hasClass("select2-hidden-accessible")
                    ? field.$element.next(".select2").parent()
                    : field.$element.parent();
            }
        });
        $("#pnlGrid").removeClass("d-none");
        $("#pnlReceipt").addClass("d-none");
        $("#pnlPICA").addClass("d-none");

        $(document).on('click', '.btn-download', async function () {
            try {
                const { filePath } = await API.getDocumentReceipt($(this).data('id'));
                window.open(apiStorage("ARR", filePath), '_blank');
            } catch (err) {
                /*   console.error(err);*/
                alert('Fail to download document');
            }
        });
    },

    isValid() {
        return $("#formGrid").parsley().validate();
    },

    reset() {
        $("#formGrid")[0].reset();
        $(".select2").val("").trigger("change");
    }
};
function toggleActionButtons() {
    const table = Table.instance;
    const status = $("#ddlReceiptStatusGrid").val();

    $("#actionButtons").addClass("d-none");

    if (!Table.allowLoad || !table) return;

    if (!status) return;

    if (table.rows().count() === 0) return;

    if (status === "12" || status === "33") {
        $("#actionButtons").removeClass("d-none");
    }
}
function toggleCheckboxColumn() {
    const status = $("#ddlReceiptStatusGrid").val();
    const table = Table.instance;
    if (!table) return;

    const columnIndex = 0;
    const headerCell = $(table.column(columnIndex).header());

    if (status === "16") {
        table.column(columnIndex).visible(false);
        InvoiceContext.invoiceIds = [];
        headerCell.empty();
    } else {
        table.column(columnIndex).visible(true);
        headerCell.empty();
        headerCell.html('<input type="checkbox" id="checkAllDataTable">');
    }

    table.columns.adjust();
}

function safeText(val) {
    return (val === null || val === undefined || val === "") ? "-" : val;
}

function safeDate(val) {
    return val ? Common.Format.ConvertJSONDate(val) : "-";
}

function safeNumber(val) {
    return (val || val === 0)
        ? Common.Format.CommaSeparationUS(val)
        : "-";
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
            statusReceiptID: $("#ddlReceiptStatusGrid").val() || null,
            startDate: $("#startDateInvoiceDate").val() || null,
            endDate: $("#endDateInvoiceDate").val() || null,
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
                    className: 'btn btn-outline-secondary btn-sm',
                    exportOptions: { columns: ':visible' },
                    text: '<i class="bx bx-copy"></i>',
                    titleAttr: 'Copy'
                },
                {
                    text: '<i class="bx bx-spreadsheet"></i>',
                    titleAttr: 'Export to Excel',
                    className: 'btn btn-outline-success btn-sm',
                    action: function () {
                        API.ExportExcel();
                    }
                },
                {
                    extend: 'colvis',
                    className: 'btn btn-outline-info btn-sm',
                    text: '<i class="bx bx-columns"></i>',
                    titleAttr: 'Show / Hide Columns'
                }
            ],
            dom:
                "<'row'<'col-md-6 col-sm-12'l><'col-md-6 col-sm-12 text-end'<'d-flex flex-column align-items-end'<'dt-buttons-wrap mb-2'B><f>>>>" +
                "r<'table-scrollable't>" +
                "<'row'<'col-md-5 col-sm-12'i><'col-md-7 col-sm-12 text-end'p>>",

            //headerCallback: function (thead) {
            //    $(thead).find("th").eq(0).html(
            //        '<input type="checkbox" id="checkAllDataTable">'
            //    );
            //},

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
                    title: "",
                    render: (_, __, row) =>
                        `<input type="checkbox" class="item-checkbox" value="${row.id}">`
                },
                {
                    data: null,
                    orderable: false,
                    className: "dt-body-center",
                    render: (_, __, row) => {
                        const isReceiptUploaded = row.statusReceiptID === 16;

                        return `
                            <div class="d-flex gap-1 justify-content-center">
                                ${showDownload ? `
                                    <button type="button"
                                            class="btn btn-primary btn-xs btn-download"
                                            title="Download"
                                            style="padding: 0.1rem 0.3rem; font-size: 0.75rem;"
                                            data-id="${row.id}">
                                        <i class="bx bx-download"></i>
                                    </button>
                                ` : ``}

                            ${!isReceiptUploaded ? `
                                <button type="button"
                                        class="btn btn-danger btn-xs btn-pica"
                                        title="PICA"
                                        style="padding: 0.1rem 0.3rem; font-size: 0.75rem;"
                                        data-invoice-id="${row.id}"
                                        data-invoice-number="${row.invoiceNumber}">
                                    PICA
                                </button>
                            ` : ``}
                        </div>
                    `;
                    }
                },

                { data: "statusReceipt", render: d => safeText(d) },
                { data: "invoiceNumber", render: d => safeText(d) },
                { data: "invoiceTemp", render: d => safeText(d) },

                {
                    data: "invoiceDate",
                    render: d => safeDate(d)
                },

                { data: "invoiceTermType", render: d => safeText(d) },
                { data: "invoiceNonRevenue", render: d => safeText(d) },
                { data: "taxInvoiceNumber", render: d => safeText(d) },
                { data: "companyInvoice", render: d => safeText(d) },
                { data: "customerInvoice", render: d => safeText(d) },

                {
                    data: "totalInvoice",
                    className: "text-end",
                    render: d => safeNumber(d)
                },

                {
                    data: "receiptDate",
                    render: d => safeDate(d)
                },

                { data: "receiptBy", render: d => safeText(d) },
                { data: "checklistDateByARCollection", render: d => safeText(d) }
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
                    $(this).prop("checked", checked);
                    if (checked) {
                        InvoiceContext.invoiceIds.push(Number(this.value));
                    }
                });
        });

        this.instance.on("draw.dt", function () {
            toggleActionButtons();
/*            toggleCheckboxColumn();*/
            Table.instance.columns.adjust();
        });
        toggleCheckboxColumn();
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

        const MAX_RANGE = 30;

        const $start = $("#startDateInvoiceDate");
        const $end = $("#endDateInvoiceDate");

        $("#dpInvoiceDateGrid").datepicker({
            format: "dd-M-yyyy",
            autoclose: true,
            todayHighlight: true
        });

        function addDays(date, days) {
            const d = new Date(date);
            d.setHours(0, 0, 0, 0);
            d.setDate(d.getDate() + days);
            return d;
        }

        function diffDays(start, end) {
            const s = new Date(start);
            const e = new Date(end);
            s.setHours(0, 0, 0, 0);
            e.setHours(0, 0, 0, 0);
            return Math.floor((e - s) / (1000 * 60 * 60 * 24));
        }

        const today = new Date();
        today.setHours(0, 0, 0, 0);

        const defaultStart = addDays(today, -MAX_RANGE);

        $end.datepicker("setDate", today);
        $start.datepicker("setDate", defaultStart);

        $start.on("changeDate", function (e) {
            const startDate = e.date;
            if (!startDate) return;

            const endDate = $end.datepicker("getDate");

            if (!endDate) {
                $end.datepicker("setDate", addDays(startDate, MAX_RANGE));
                return;
            }

            const range = diffDays(startDate, endDate);

            if (range > MAX_RANGE) {
                $end.datepicker("setDate", addDays(startDate, MAX_RANGE));
            }
        });

        $end.on("changeDate", function (e) {
            const endDate = e.date;
            if (!endDate) return;

            const startDate = $start.datepicker("getDate");

            if (!startDate) {
                $start.datepicker("setDate", addDays(endDate, -MAX_RANGE));
                return;
            }

            const range = diffDays(startDate, endDate);

            if (range > MAX_RANGE) {
                $start.datepicker("setDate", addDays(endDate, -MAX_RANGE));
            }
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

        $("#btReset").on("click", async () => {
            Form.reset();
            $("#actionButtons").addClass("d-none");
            await this.loadDropdowns();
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

        $("#ddlReceiptStatusGrid").on("change", function () {
            toggleCheckboxColumn();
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
            { id: 12, text: "Received by AR Collection" },
            { id: 16, text: "Receipt Uploaded by AR Collection" },
            { id: 33, text: "Re-Open from Tower SAP to AR Process" }
        ];

        Helpers.fillDropdown("#ddlReceiptStatusGrid", data, "text", "id");
        Helpers.initSelect2("#ddlReceiptStatusGrid", "Select Status");
    },

    showGrid() {
        $("#pnlDetail").hide();
        $("#pnlGrid").fadeIn(150);
    },

    //showDetail() {
    //    $("#pnlGrid").hide();
    //    $("#pnlDetail").fadeIn(150);
    //}
};

$(document).ready(() => Control.init());