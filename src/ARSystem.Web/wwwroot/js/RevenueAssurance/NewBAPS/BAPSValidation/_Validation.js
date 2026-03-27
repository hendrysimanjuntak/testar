var ValidationTable = {
    dataTable: null,

    Init: function() {
        if (this.dataTable) {
            this.dataTable.destroy();
        }
        this.dataTable = $('#tblDataValidation').DataTable({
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
                    const response = { data: ValidationTable.GetMockData() };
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
                { data: null, width: "80px", orderable: false, searchable: false },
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
                { data: 'STIPNumber', className: 'text-center' },
                { data: 'STIPCategory', className: 'text-center' },
                { data: 'Product', className: 'text-center' },
                { data: 'MLADate', className: 'text-center' },
                { data: 'MLANumber', className: 'text-center' },
                { data: 'BAUKDate', className: 'text-center' },   
                { data: 'PONumber', className: 'text-center' },
                { data: 'POInputDate', className: 'text-center' },
                { data: 'PODate', className: 'text-center' },
                { data: 'POAmount', className: 'text-center' }   
            ],
            columnDefs: [
                {
                    targets: 1,
                    className: 'text-center',
                    render: function (data, type, row, meta) {
                        return `
                            <div class="btn-group" role="group">
                                <button type="button" class="btn btn-primary btn-sm" onclick='ValidationTable.EditRecord(${JSON.stringify(row)})' title="Edit">
                                    <i class="fa fa-edit"></i>
                                </button>
                            </div>
                        `;
                    }
                }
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
                STIPNumber: 'STIP-123',
                STIPCategory: 'Category A',
                Product: 'Fiber',
                MLADate: '2025-01-01',
                MLANumber: 'MLA-123',
                BAUKDate: '2025-01-10',     
                PONumber: 'PO-001',
                POInputDate: '2025-01-12',
                PODate: '2025-01-15',
                POAmount: 10000000          
            }
        ];
    },
    EditRecord: function (rowData) {
        alert('Edit clicked for SONumber: ' + rowData.SONumber);
        console.log('Row data:', rowData);
    }
}
$(document).ready(function () {
    ValidationTable.Init();
});