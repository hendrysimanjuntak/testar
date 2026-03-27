var WaitingPOTable = {
    dataTable : null,

    Init: function () {
        if (this.dataTable) {
            this.dataTable.destroy();
        }

        this.dataTable = $('#tblDataWaitingPO').DataTable({
            orderCellsTop: true,
            deferRender: true,
            processing: true,
            serverSide: true,
            deferLoading: 0,
            paging: true,
            searching: false,
            lengthMenu: [[10, 50, 100, -1], ['10', '50', '100', 'All']],
            pageLength: 10,
            responsive: false,
            scrollX: true,
            scrollCollapse: true,
            fixedHeader: true,
            language: {
                emptyTable: "No data available in table",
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
                    titleAttr: 'Export to Excel',
                    className: 'ar-dt-button-excel',
                    action: function () {
                        console.log('Export Excel action');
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
            ajax: async function (data, callback, settings) {
                try {
                    const response = { data: WaitingPOTable.GetMockData() };
                    callback({
                        draw: data.draw,
                        recordsTotal: response.data.length,
                        recordsFiltered: response.data.length,
                        data: response.data
                    });
                } catch (err) {
                    console.error(err);
                    callback({
                        draw: data.draw,
                        recordsTotal: 0,
                        recordsFiltered: 0,
                        data: []
                    });
                }
            },
            columns: [
                { data: 'No', className: 'text-center', width: '50px' },
                { data: 'SONumber', className: 'text-center' },
                { data: 'BAPSType', className: 'text-center' },
                { data: 'Customer', className: 'text-center' },
                { data: 'SiteID', className: 'text-center' },
                { data: 'SiteName', className: 'text-center' },
                { data: 'SiteIDCustomer', className: 'text-center' },
                { data: 'SiteNameCustomer', className: 'text-center' },
                { data: 'CompanyID', className: 'text-center' },
                { data: 'CompanyName', className: 'text-center' },
                { data: 'Siro', className: 'text-center' },
                { data: 'STIPCategory', className: 'text-center' },
                { data: 'Product', className: 'text-center' },
                { data: 'PONumber', className: 'text-center' },
                { data: 'POAmount', className: 'text-center' },
                { data: 'PODate', className: 'text-center' },
            ]
        });
    },

    LoadData: function () {
        if (this.dataTable) {
            this.dataTable.ajax.reload(null, false);
        } else {
            this.Init();
        }
    },

    GetMockData: function () {
        return [
            {
                No: 1,
                SONumber: 'SO-001',
                BAPSType: 'Type A',
                Customer: 'Telkomsel',
                SiteID: 'S-001',
                SiteName: 'Jakarta',
                SiteIDCustomer: 'CUST-001',
                SiteNameCustomer: 'Customer Jakarta',
                CompanyID: 'COMP-01',
                CompanyName: 'Telkom Group',
                Siro: 'SIRO-01',
                STIPCategory: 'Category A',
                Product: 'Fiber',
                PONumber: 'PO-001',
                POAmount: 10000000,
                PODate: '2025-01-15'
            },
            {
                No: 2,
                SONumber: 'SO-002',
                BAPSType: 'Type B',
                Customer: 'Indosat',
                SiteID: 'S-002',
                SiteName: 'Bandung',
                SiteIDCustomer: 'CUST-002',
                SiteNameCustomer: 'Customer Bandung',
                CompanyID: 'COMP-02',
                CompanyName: 'Indosat Ooredoo',
                Siro: 'SIRO-02',
                STIPCategory: 'Category B',
                Product: 'Wireless',
                PONumber: 'PO-002',
                POAmount: 20000000,
                PODate: '2025-02-15'
            }
        ];
    },
}

$(document).ready(function () {
    WaitingPOTable.Init();
});