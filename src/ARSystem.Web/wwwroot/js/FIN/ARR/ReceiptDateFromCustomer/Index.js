const ReceiptDateModule = (() => {
    let dataTable = null;

    const CONFIG = {
        dateFormat: "dd-M-yyyy",
        tableId: '#tblData'
    };

    const API = {
        async getGrid(params) {
            try {
                const res = await apiCall(
                    "ARR",
                    "/ReceiptDateFromCustomer/Grid",
                    "POST",
                    params
                );
                return res.data;
            } catch (e) {
                console.error('API Error:', e);
                throw e;
            }
        },

        async getUploadPopup() {
            try {
                const res = await apiCall(
                    "ARR",
                    "/ReceiptDateFromCustomer/UploadPopup",
                    "GET"
                );
                return res.data;
            } catch (e) {
                console.error('API Error:', e);
                throw e;
            }
        }
    };

    const initDateRangePicker = () => {
        dateRangePicker = $('#dpUploadedDate').datepicker({
            format: "dd-M-yyyy",
            autoclose: true,
            todayHighlight: true,
            clearBtn: true,
            orientation: 'bottom auto'
        }).on('changeDate', function (e) {
            $('#uploadedDateValidator').parsley().validate();
        });
    };

    const validateDateRange = () => {
        const startDate = $('#startDate').val();
        const endDate = $('#endDate').val();
        const errorContainer = $('#dateRangeErrorContainer');

        errorContainer.empty();

        if (!startDate || !endDate) {
            errorContainer.html(
                '<div class="invalid-feedback d-block">Upload Receipt Date is required.</div>'
            );
            return false;
        }

        return true;
    };

    const initValidation = () => {
        $('#formSearch').parsley({
            errorClass: 'is-invalid',
            successClass: 'is-valid',
            errorsWrapper: '<div class="invalid-feedback"></div>',
            errorTemplate: '<span></span>'
        });
    };

    const initDataTable = () => {
        dataTable = $(CONFIG.tableId).DataTable({
            data: [],
            columns: [
                {
                    data: 'invoiceNumber',
                    className: 'text-center',
                    defaultContent: '-'
                },
                {
                    data: 'companyInvoice',
                    className: 'text-center',
                    defaultContent: '-'
                },
                {
                    data: 'customerInvoice',
                    className: 'text-center',
                    defaultContent: '-'
                },
                {
                    data: 'checklistByARCollectionDate',
                    className: 'text-center',
                    defaultContent: '-',
                    render: d => Common.Format.ConvertJSONDate(d)
                },
                {
                    data: 'receiptDate',
                    className: 'text-center',
                    defaultContent: '-',
                    render: d => Common.Format.ConvertJSONDate(d)
                },
                {
                    data: 'submitToCustomerDate',
                    className: 'text-center',
                    defaultContent: '-',
                    render: d => Common.Format.ConvertJSONDate(d)
                },
                {
                    data: 'receiptDateFromCustomer',
                    className: 'text-center',
                    defaultContent: '-',
                    render: d => Common.Format.ConvertJSONDate(d)
                },
                {
                    data: 'days',
                    className: 'text-center',
                    defaultContent: '-'
                },
                {
                    data: 'uploadedDate',
                    className: 'text-center',
                    defaultContent: '-',
                    render: d => Common.Format.ConvertJSONDate(d)
                },
                {
                    data: 'uploadedBy',
                    className: 'text-center',
                    defaultContent: '-'
                }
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
            drawCallback: function () {
            }
        });
    };

    const getFormData = () => {
        const dtSettings = dataTable.settings()[0];
        const dtParams = {
            draw: dtSettings.iDraw || 0,
            start: dtSettings._iDisplayStart || 0,
            length: dtSettings._iDisplayLength || 10,
            search: {
                value: dtSettings.oPreviousSearch?.sSearch || "",
                regex: false
            },
            order: dtSettings.aaSorting.map(sort => ({
                column: sort[0],
                dir: sort[1]
            })),
            columns: dtSettings.aoColumns.map((col, index) => ({
                data: col.data || "",
                name: col.name || "",
                searchable: col.bSearchable !== false,
                orderable: col.bSortable !== false,
                search: {
                    value: "",
                    regex: false
                }
            }))
        };

        return {
            ...dtParams,
            invoiceNumber: $('#tbInvoiceNumber').val()?.trim(),
            startDate: $('#startDate').val() || "",
            endDate: $('#endDate').val() || ""
        };
    };

    const searchData = async (e) => {
        const isDateValid = validateDateRange();

        if (!isDateValid) {
            return;
        }

        const formInstance = $('#formSearch').parsley();
        const isFormValid = formInstance.validate();

        if (!isFormValid) {
            return;
        }

        const spinner = Spinner.Create(e.currentTarget);

        try {
            const formData = getFormData();
            spinner.start();
            const res = await API.getGrid(formData);
            const data = res.data || [];

            dataTable.clear();

            if (data && data.length > 0) {
                dataTable.rows.add(data);
            }

            dataTable.draw();
            spinner.stop();

        } catch (error) {
            console.error('Search error:', error);
            dataTable.clear().draw();

            spinner.stop();
        }
    };

    const resetForm = () => {
        $('#formSearch').trigger('reset');
        $('#startDate').val('');
        $('#endDate').val('');
        $('#tbInvoiceNumber').val('');

        $('#dpUploadedDate').datepicker('clearDates');

        $('#formSearch').parsley().reset();

        $('#dateRangeErrorContainer').empty();

        dataTable.clear().draw();
    };

    const openUploadPopup = async () => {
        try {
            const html = await API.getUploadPopup();

            $('#divPopUpContainer').html(html);

            const modal = $('#divPopUpContainer').find('.modal');
            if (modal.length) {
                modal.modal('show');
            }

        } catch (error) {
            console.error('Upload popup error:', error);
        }
    };

    const attachEventListeners = () => {
        $('#btnSearch').on('click', (e) => {
            e.preventDefault();
            searchData(e);
        });

        $('#btnReset').on('click', (e) => {
            e.preventDefault();
            resetForm();
        });

        $('#btnUploadReceiptDate').on('click', (e) => {
            e.preventDefault();
            window.location.href = "/Finance/ARR/ReceiptDateFromCustomer/UploadReceiptDate";
        });

        $('#formSearch').on('submit', (e) => {
            e.preventDefault();
            const btnSearch = $('#btnSearch')[0];
            const fakeEvent = { currentTarget: btnSearch };
            searchData(fakeEvent);
        });

        $('#startDate, #endDate').on('change', () => {
            const startDate = $('#startDate').val();
            const endDate = $('#endDate').val();

            if (startDate && endDate) {
                $('#dateRangeErrorContainer').empty();
            }
        });
    };

    const init = () => {
        $(document).ready(() => {
            initDateRangePicker();
            initValidation();
            initDataTable();
            attachEventListeners();
        });
    };

    return {
        init,
        search: searchData,
        reset: resetForm,
        refreshTable: () => dataTable?.ajax.reload()
    };
})();

ReceiptDateModule.init();