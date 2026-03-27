const ARPaymentModule = (() => {
    let dataTable = null;

    /* =======================
     * CONFIG
     * ======================= */
    const CONFIG = {
        tableId: '#tblData',
        datepickerFormat: "dd-M-yyyy", 
        momentFormat: "DD-MMM-YYYY"    
    };

    const MAX_RANGE_DAYS = 30;

    const formatDate = (date) => {
        return moment(date).format(CONFIG.momentFormat);
    };

    const diffDays = (start, end) => {
        return moment(end).diff(moment(start), 'days');
    };

    /* =======================
     * API
     * ======================= */
    const API = {
        async getCompany() {
            const res = await apiCall(
                "TBIGSYSDB01_TBGARSystem",
                `/mstCompany?orderBy=${encodeURIComponent("companyName asc")}`
            );
            return res.data || [];
        },

        async getCustomer(isTelco) {
            const res = await apiCall(
                "TBIGSYSDB01_TBiGSys",
                `/mstCustomer/GetSimple?isTelco=${isTelco}`
            );
            return res.data || [];
        },

        async getGrid(params) {
            const res = await apiCall(
                "ARR",
                "/ARPayment/Grid",
                "POST",
                params
            );
            return res.data;
        }
    };

    /* =======================
     * UI HELPERS
     * ======================= */
    const fillDropdown = (selector, data, text, value) => {
        Helpers.destroySelect2(selector);

        const ddl = $(selector);
        ddl.empty().append('<option></option>');

        data.forEach(x => {
            ddl.append(
                `<option value="${x[value]}">${x[text]}</option>`
            );
        });
    };

    const adjustDateRange = (changedBy) => {
        let start = moment($('#startDate').val(), CONFIG.momentFormat);
        let end = moment($('#endDate').val(), CONFIG.momentFormat);

        if (!start.isValid() || !end.isValid()) return;

        const days = diffDays(start, end);

        if (start.isAfter(end)) {
            start = end.clone().subtract(MAX_RANGE_DAYS, 'days');
            $('#startDate').val(formatDate(start));
            return;
        }

        if (days > MAX_RANGE_DAYS) {
            if (changedBy === 'start') {
                end = start.clone().add(MAX_RANGE_DAYS, 'days');
                $('#endDate').val(formatDate(end));
            } else {
                start = end.clone().subtract(MAX_RANGE_DAYS, 'days');
                $('#startDate').val(formatDate(start));
            }
        }
    };

    /* =======================
     * INIT HELPERS
     * ======================= */
    const initDateRangePicker = () => {
        const today = moment();

        $('#startDate').val(formatDate(today.clone().subtract(30, 'days')));
        $('#endDate').val(formatDate(today));

        $('#dpUploadedDate').datepicker({
            format: CONFIG.datepickerFormat,
            autoclose: true,
            todayHighlight: true,
            clearBtn: false,
            orientation: 'bottom auto'
        });

        $('#startDate').on('changeDate', () => adjustDateRange('start'));
        $('#endDate').on('changeDate', () => adjustDateRange('end'));
    };

    /* =======================
     * HELPERS
     * ======================= */
    const Helpers = {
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

    let formSearchParsley = null;

    const initValidation = () => {
        formSearchParsley = $('#formSearch').parsley({
            trigger: "change",
            errorsWrapper: "<div class='invalid-feedback d-block'></div>",
            errorTemplate: "<span></span>"
        });
    };

    const loadCompany = async () => {
        const data = await API.getCompany();

        fillDropdown('#ddlCompanyInvoice', data, 'companyName', 'companyId');

        Helpers.initSelect2(
            '#ddlCompanyInvoice',
            'Select Company'
        );
    };

    const loadCustomer = async () => {
        const isTelco = $('#cbIsTelco').is(':checked');
        const data = await API.getCustomer(isTelco);

        fillDropdown('#ddlCustomerInvoice', data, 'customerName', 'customerId');

        Helpers.initSelect2(
            '#ddlCustomerInvoice',
            'Select Customer'
        );
    };


    /* =======================
     * DATATABLE
     * ======================= */
    const initDataTable = () => {
        dataTable = $(CONFIG.tableId).DataTable({
            data: [],
            processing: true,
            scrollX: true,
            scrollCollapse: true,
            language: {
                emptyTable: "Please fill filter and click Search.",
                processing: '<i class="fa fa-spinner fa-spin fa-3x"></i>'
            },
            columns: [
                { data: null, defaultContent: '' },
                { data: null, orderable: false },
                { data: 'paidStatus' },
                { data: 'invoiceNumber' },
                { data: 'invoiceTemp' },
                {
                    data: 'invoiceDate',
                    render: d => Common.Format.ConvertJSONDate(d)
                },
                { data: 'invoiceTermType' },
                { data: 'companyInvoice' },
                { data: 'customerInvoice' },
                {
                    data: 'receiptDateFromOperator',
                    render: d => Common.Format.ConvertJSONDate(d)
                },
                { data: 'agingDays' },
                { data: 'picInternal' },
                { data: 'pphType' },
                { data: 'lossPpnAmount' },
                { data: 'penaltyAmount' },
                { data: 'totalInvoice' }
            ],
            scrollX: true,
            scrollCollapse: true,
            processing: true,
            language: {
                emptyTable: "No data available. Please fill in the criteria and click the search button to begin.",
                processing: '<i class="fa fa-spinner fa-spin fa-3x fa-fw"></i><span class="sr-only">Loading...</span>'
            },
            buttons: [
                {
                    extend: 'copy',
                    className: 'ar-dt-button-copy',
                    exportOptions: { columns: ':visible' },
                    text: '<i class="fa-regular fa-clone"></i> Copy',
                    titleAttr: 'Copy'
                },
                {
                    text: '<i class="fa-regular fa-file-excel"></i> Excel',
                    titleAttr: 'Export to Excel',
                    className: 'ar-dt-button-excel',
                    action: function () {
                        API.ExportExcel();
                    }
                },
                {
                    extend: 'colvis',
                    className: 'ar-dt-button-columns',
                    text: '<i class="fa fa-columns"></i> Column',
                    titleAttr: 'Show / Hide Columns'
                }
            ],
            dom:
                "<'row'<'col-md-6 col-sm-12'l><'col-md-6 col-sm-12 text-end'<'d-flex flex-column align-items-end'<'dt-buttons-wrap mb-2'B><f>>>>" +
                "r<'table-scrollable't>" +
                "<'row'<'col-md-5 col-sm-12'i><'col-md-7 col-sm-12 text-end'p>>",
        });
    };

    /* =======================
     * FORM DATA
     * ======================= */
    const getFormData = () => ({
        invoiceCategory: $('input[name="rbInvoiceCategory"]:checked').val(),
        companyInvoice: $('#ddlCompanyInvoice').val(),
        customerInvoice: $('#ddlCustomerInvoice').val(),
        invoiceNumber: $('#tbInvoiceNumber').val()?.trim(),
        startDate: $('#startDate').val(),
        endDate: $('#endDate').val(),
        isTelco: $('#cbIsTelco').is(':checked')
    });

    /* =======================
     * ACTIONS
     * ======================= */
    const searchData = async (e) => {
        if (!formSearchParsley.validate()) return;

        const spinner = Spinner.Create(e.currentTarget);
        spinner.start();

        try {
            const params = getFormData();
            const res = await API.getGrid(params);
            const data = res.data || [];

            dataTable.clear();
            if (data.length) {
                dataTable.rows.add(data);
            }
            dataTable.draw();
        } catch (err) {
            console.error(err);
            dataTable.clear().draw();
        } finally {
            spinner.stop();
        }
    };

    const resetForm = () => {
        $('#formSearch')[0].reset();

        Helpers.destroySelect2('#ddlCompanyInvoice');
        Helpers.destroySelect2('#ddlCustomerInvoice');

        $('#ddlCompanyInvoice').val(null);
        $('#ddlCustomerInvoice').val(null);

        Helpers.initSelect2('#ddlCompanyInvoice', 'Select Company');
        Helpers.initSelect2('#ddlCustomerInvoice', 'Select Customer');

        const today = moment();
        $('#startDate').val(formatDate(today.clone().subtract(30, 'days')));
        $('#endDate').val(formatDate(today));

        dataTable.clear().draw();
        loadCustomer();
    };

    /* =======================
     * EVENTS
     * ======================= */
    const attachEventListeners = () => {
        $('#btnAddNewPayment').on('click', e => {
            console.log('test')
            e.preventDefault();
            window.location.href = "/Finance/ARR/ARPayment/AddNewPayment";
        });

        $('#btnSearch').on('click', e => {
            e.preventDefault();
            searchData(e);
        });

        $('#btnReset').on('click', e => {
            e.preventDefault();
            resetForm();
        });

        $('#cbIsTelco').on('change', loadCustomer);
    };

    /* =======================
     * INIT
     * ======================= */
    const init = async () => {
        initValidation();
        initDateRangePicker();
        initDataTable();

        await loadCompany();
        await loadCustomer();

        attachEventListeners();
    };


    return {
        init,
        search: searchData,
        reset: resetForm
    };

})();

$(document).ready(() => {
    ARPaymentModule.init();
});
