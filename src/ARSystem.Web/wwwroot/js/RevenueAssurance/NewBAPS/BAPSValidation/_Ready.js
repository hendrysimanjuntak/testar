$(document).ready(function () {
    Control.Init();
});

var Control = {
    Init: function () {
        FormReady.BackRecord();  
        ReadyTable.Init();        
    }
}

var FormReady = {
    EditRecord: function (row) {
        if (!row) {
            console.error('EditRecord dipanggil tanpa row');
            return;
        }
        if (window.RequestDetailReady && typeof RequestDetailReady.Init === 'function') {
            RequestDetailReady.Init(row);
        } else {
            window._pendingDetailRow = row;
            console.warn('RequestDetailReady belum siap — menyimpan row sementara');
        }

        $("#filter-section").hide();
        $("#result-section").hide();
        $("#request-detail-validation-section").hide();
        $("#request-detail-ready-section").show();
    },

    BackRecord: function () {
        $("#request-detail-validation-section").hide();
        $("#request-detail-ready-section").hide();
        $("#filter-section").show();
        $("#result-section").show();
    }
};

var API = {

}

var Binding = {

}

var ReadyTable = {
    dataTable: null,

    Init: function () {
        if (this.dataTable) {
            this.dataTable.destroy();
        }  
        this.dataTable = $('#tblDataReady').DataTable({
            orderCellsTop: true,
            deferRender: true,
            processing: true,
            serverSide: true,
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
            ajax: (data, callback) => {
                console.log("🔥 Ajax hit ReadyTable");
                Utility.ShowGlobalLoading(true);

                let payload = {
                    draw: data.draw,
                    start: data.start,
                    length: data.length,
                    search: data.search,
                    order: data.order.map(o => ({ column: o.column, dir: o.dir })),
                    customer: $("#ddlCustomer").val() || "",
                    siteIDCompany: $("#tbSiteIDCompany").val() || "",
                    soNumber: $("#tbSONumber").val() || "",
                    companyAlias: $("#ddlCompany").val() || "",
                    productType: $("#ddlProductType").val() || "",
                    startDate: $("#startDate").val() || null,
                    endDate: $("#endDate").val() || null,
                };

                apiCall("NewBAPS", "/BapsValidation/Grid", "POST", payload)
                    .then(response => {
                        callback({
                            draw: response.data.draw || data.draw,
                            recordsTotal: response.data.recordsTotal || 0,
                            recordsFiltered: response.data.recordsFiltered || 0,
                            data: response.data.data || []
                        });
                    })
                    .catch(err => {
                        console.error(err);
                        callback({
                            draw: data.draw,
                            recordsTotal: 0,
                            recordsFiltered: 0,
                            data: []
                        });
                    })
                    .finally(() => {
                        Utility.ShowGlobalLoading(false);
                    });
            },
            columns: [
                {
                    data: null,
                    className: "text-center",
                    render: (data, type, row, meta) => meta.row + 1
                },
                {
                    targets: 1,
                    className: 'text-center',
                    render: function (data, type, row, meta) {
                        return `
                            <div class="btn-group" role="group">
                                <button type="button" class="btn btn-primary btn-sm btn-edit" title="Edit" data-row='${JSON.stringify(row)}'>
                                    <i class="fa fa-edit"></i>
                                </button>
                            </div>
                        `
                },
                { data: "soNumber" },
                { data: "customer" },
                { data: "siteID" },
                { data: "siteName" },
                { data: "siteIDCustomer" },
                { data: "siteNameCustomer" },
                { data: "companyAlias" },
                { data: "companyName" },
                { data: "siro" },
                { data: "stipNumber" },
                { data: "stipCategory" },
                { data: "product" },
                { data: "mlaDate" },
                { data: "mlaNumber" },
                { data: "baukDate" },
                { data: "poDate" },
                { data: "checkingDocumentDate" }
            ]
        });
    },

    LoadData: function () {
        if (this.dataTable) {
            this.dataTable.ajax.reload(null, true);
        } else {
            this.Init();
        }
    },

    GetMockData: function () {
        return [
            {
                No: 1,
                SONumber: 'SO-001',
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
                PODate: '2025-01-15',
                CheckingDocDate: '2025-01-20'
            },
            {
                No: 2,
                SONumber: 'SO-002',
                Customer: 'Indosat',
                SiteID: 'S-002',
                SiteName: 'Bandung',
                SiteIDCustomer: 'CUST-002',
                SiteNameCustomer: 'Customer Bandung',
                CompanyID: 'COMP-02',
                CompanyName: 'Indosat Ooredoo',
                Siro: 'SIRO-02',
                STIPNumber: 'STIP-456',
                STIPCategory: 'Category B',
                Product: 'Wireless',
                MLADate: '2025-02-01',
                MLANumber: 'MLA-456',
                BAUKDate: '2025-02-10',
                PODate: '2025-02-15',
                CheckingDocDate: '2025-02-20'
            }
        ];
    }
};

$(document).ready(function () {
    ReadyTable.Init();
});
