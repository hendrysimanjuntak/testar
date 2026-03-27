const ViewDetailSoNumberAPI = {
    async getDetailSONumber(invoiceId) {
        try {
            const res = await apiCall(
                "ARR",
                `/ARProcess/DetailSONumber/GetDetailSONumber?invoiceID=${encodeURIComponent(invoiceId)}`,
                "GET"
            );

            return res?.data ?? [];
        } catch (e) {
            throw e?.cause?.errors?.[0] ?? e.message ?? "Failed to get SO Number detail";
        }
    }

};

const ViewDetailSoNumber = {
    dataTable: null,

    init() {
        this.bindEvents();
    },

    initDataTable() {
        this.dataTable = $('#tblView').DataTable({
            responsive: false, 
            scrollX: true,
            processing: true,
            serverSide: false,
            searching: true,
            paging: true,
            ordering: true,
            info: true,
            autoWidth: false,
            data: [],
            language: {
                emptyTable: "No data available. Please fill in the criteria and click the search button to begin.",
                processing: "Loading data..."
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
                    className: 'ar-dt-button-excel',
                    action: () => this.exportToExcel()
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
            columns: [
                {
                    data: 'soNumber',
                    defaultContent: '-'
                },
                {
                    data: 'siteID',
                    defaultContent: '-'
                },
                {
                    data: 'siteName',
                    defaultContent: '-'
                },
                {
                    data: 'term',
                    defaultContent: '-',
                    className: 'dt-body-center'
                },
                {
                    data: 'baseLeasePrice',
                    defaultContent: '0',
                    className: 'dt-body-right',
                    render: (data) => {
                        return data ? formatCurrency(data) : '0';
                    }
                },
                {
                    data: 'servicePrice',
                    defaultContent: '0',
                    className: 'dt-body-right',
                    render: (data) => {
                        return data ? formatCurrency(data) : '0';
                    }
                },
                //{
                //    data: 'discountBaseLeaseAmount',
                //    defaultContent: '0',
                //    className: 'dt-body-right',
                //    render: (data) => {
                //        return data ? formatCurrency(data) : '0';
                //    }
                //},
                //{
                //    data: 'discountServiceAmount',
                //    defaultContent: '0',
                //    className: 'dt-body-right',
                //    render: (data) => {
                //        return data ? formatCurrency(data) : '0';
                //    }
                //},
                {
                    data: 'totalAmount',
                    defaultContent: '0',
                    className: 'dt-body-right',
                    render: (data) => {
                        return data ? formatCurrency(data) : '0';
                    }
                }
            ],
            language: {
                emptyTable: "No data available",
                processing: '<i class="fa fa-spinner fa-spin fa-3x fa-fw"></i><span class="sr-only">Loading...</span>'
            },
            dom:
                "<'row'<'col-md-6 col-sm-12'l><'col-md-6 col-sm-12 text-end'<'d-flex flex-column align-items-end'<'dt-buttons-wrap mb-2'B><f>>>>" +
                "r<'table-scrollable't>" +
                "<'row'<'col-md-5 col-sm-12'i><'col-md-7 col-sm-12 text-end'p>>",
        });
    },

    bindEvents() {
        $(document).on('click', '.btn-view', async (e) => {
            const $btn = $(e.currentTarget);
            const invoiceId = $btn.data('invoice-id');
            await this.showViewPanel(invoiceId);
        });

        $(document).on('click', '#btnBackView', () => {
            this.closeViewPanel();
        });
    },

    async showViewPanel(invoiceId) {
        try {
            $('#pnlGrid').addClass('d-none');
            $('#pnlReceipt').addClass('d-none');
            $('#pnlPICA').addClass('d-none');
            $('#pnlView').removeClass('d-none');
            if (!this.dataTable) {
                this.initDataTable();
            }

            Swal.fire({
                title: 'Loading...',
                text: 'Please wait while loading SO Number details',
                allowOutsideClick: false,
                allowEscapeKey: false,
                didOpen: () => {
                    Swal.showLoading();
                }
            });

            const data = await ViewDetailSoNumberAPI.getDetailSONumber(invoiceId);
            console.log(data)
            this.dataTable.clear();
            this.dataTable.rows.add(data);
            this.dataTable.draw();

            Swal.close();

        } catch (error) {
            console.error('Error loading SO Number details:', error);

            Swal.fire({
                icon: 'error',
                title: 'Load Failed',
                text: error.message || 'An error occurred while loading SO Number details.',
                confirmButtonColor: '#3085d6'
            });

            this.closeViewPanel();
        }
    },

    closeViewPanel() {
        $('#pnlView').addClass('d-none');
        $('#pnlGrid').removeClass('d-none');
        if (this.dataTable) {
            this.dataTable.clear().draw();
        }
    },

    exportToExcel() {
        const rawData = this.dataTable.rows({ search: 'applied' }).data().toArray();

        if (!rawData.length) {
            Swal.fire({
                icon: 'warning',
                title: 'No Data',
                text: 'There is no data to export.'
            });
            return;
        }

        const filteredData = rawData.map(row => ({
            SONumber: row.soNumber ?? '',
            SiteID: row.siteID ?? '',
            SiteName: row.siteName ?? '',
            Term: row.term ?? 0,
            BaseLeasePrice: row.baseLeasePrice ?? 0,
            ServicePrice: row.servicePrice ?? 0,
            TotalAmount: row.totalAmount ?? 0
        }));

        const worksheet = XLSX.utils.json_to_sheet(filteredData);
        const workbook = XLSX.utils.book_new();
        XLSX.utils.book_append_sheet(workbook, worksheet, "SO Detail");

        XLSX.writeFile(workbook, "SO_Number_Detail.xlsx");
    }


};

function formatCurrency(value) {
    if (!value) return '0';

    return new Intl.NumberFormat('id-ID', {
        minimumFractionDigits: 2,
        maximumFractionDigits: 2
    }).format(value);
}

$(document).ready(() => ViewDetailSoNumber.init());