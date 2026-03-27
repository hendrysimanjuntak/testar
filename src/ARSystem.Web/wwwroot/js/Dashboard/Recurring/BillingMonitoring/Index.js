
$(function () {
    Filter.Init();  
    TableSummary.Init();
    Control.Init();
});

var Control = {
    Init: function () {
        Reset.Filter();

        $("#btnSearch").off("click").on("click", function () {
            if ($("#formGrid").parsley().validate()) {
                TableSummary.Search();
            }
        });

        $("#btnReset").off("click").on("click", function () {
            Reset.Filter();
            TableSummary.Init();
        });
    },
}

var Filter = {
    Init: function () {
        Filter.Company();
        Filter.Customer();
        Filter.ProductType();
        Filter.Region();
    },
    Company: async function () {
        try {
            const response = await API.GetCompanyList();
            const select = $("#fCompany");
            select.empty().append('<option></option>');

            var dataResponse = response.data.sort((a, b) => a.companyName.localeCompare(b.companyName));

            dataResponse.forEach(({ companyCode, companyName }) => {
                select.append(`<option value="${companyCode}">${companyName}</option>`);
            });
            select.select2({
                placeholder: "Select Company",
                width: "100%"
            });
        } catch (error) {
            alert(error);
        }
    },
    Customer: async function () {
        try {
            const response = await API.GetCustomerList();
            const select = $("#fCustomer");
            select.empty().append('<option></option>');

            var dataResponse = response.data.sort((a, b) => a.operator.localeCompare(b.operator));

            dataResponse.forEach(({ operatorId, operator }) => {
                var customer = operatorId + " - " + operator
                    select.append(`<option value="${operatorId}">${customer}</option>`);
            });
            select.select2({
                placeholder: "Select Customer",
                width: "100%"
            });
        } catch (error) {
            alert(error);
        }
    },
    ProductType: async function () {
        try {
            const response = await API.GetProductTypeList();
            const select = $("#fProductType");
            select.empty().append('<option></option>');

            var dataResponse = response.data.sort((a, b) => a.product.localeCompare(b.product));

            dataResponse.forEach(({ productID, product }) => {
                select.append(`<option value="${productID}">${product}</option>`);
            });
            select.select2({
                placeholder: "Select Product Type",
                width: "100%"
            });
        } catch (error) {
            alert(error);
        }
    },
    Region: async function () {
        try {
            const response = await API.GetRegionList();
            const select = $("#fRegion");
            select.empty().append('<option></option>');

            var dataResponse = response.data.sort((a, b) => a.regionName.localeCompare(b.regionName));

            dataResponse.forEach(({ regionId, regionName }) => {
                select.append(`<option value="${regionId}">${regionName}</option>`);
            });
            select.select2({
                placeholder: "Select Region",
                width: "100%",
            });
        } catch (error) {
            alert(error);
        }
    },
}

var API = {
    GetCompanyList: async function () {
        try {
            const response = await apiCall("TBIGSYSDB01_TBGARSystem", "/mstCompany");
            return response;
        } catch (error) {
            throw error.cause.errors[0];
        }
    },
    GetCustomerList: async function () {
        try {
            const response = await apiCall("TBIGSYSDB01_TBGARSystem", "/mstOperator");
            return response;
        } catch (error) {
            throw error.cause.errors[0];
        }
    },
    GetProductTypeList: async function () {
        try {
            const response = await apiCall("TBIGSYSDB01_TBGARSystem", "/mstProduct");
            return response;
        } catch (error) {
            throw error.cause.errors[0];
        }
    },
    GetRegionList: async function () {
        try {
            const response = await apiCall("TBIGSYSDB01_TBGARSystem", "/mstRegion");
            return response;
        } catch (error) {
            throw error.cause.errors[0];
        }
    },
}

var Reset = {
    Filter: function () {
        $("#formGrid").parsley().reset();
        $("#fCompany").val("").trigger('change');
        $("#fRegion").val("").trigger('change');
        $("#fCustomer").val("").trigger('change');
        $("#fProductType").val("").trigger('change');
        $("#fSONumber").val("");
    }
}

var TableSummary = {
    Init: function () {
        $("#tblSummary").DataTable({
            destroy: true,
            filter: false,
            order: false,
            data: []
        });

        $('#tblSummary tbody').off("click", ".btnDetail").on("click", ".btnDetail", function () {
            var trxID = $(this).attr("data-id");
            var sonumb = $(this).attr("data-sonumber");
            TableSummary.Filter();
            params.BAPSID = parseInt(trxID);
            params.SONumber = sonumb;
            var url = "/Dashboard/Recurring/BillingMonitoring/Detail?params=" + btoa(JSON.stringify(params));
            window.open(url, '_blank');
        });
    },
    Filter: function() {
        params = {
            CompanyID: $("#fCompany").val().trim(),
            CustomerID: $("#fCustomer").val().trim(),
            RegionID: $("#fRegion").val().trim() == "" ? null : $("#fRegion").val().trim(),
            ProductTypeID: $("#fProductType").val().trim() == "" ? null : $("#fProductType").val().trim(),
            SONumber: $("#fSONumber").val().trim(), 
        }
    },
    Search: async function () {
        try {
            const tableId = "#tblSummary";
            TableSummary.Filter();

            if ($.fn.DataTable.isDataTable('#tblSummary')) {
                $('#tblSummary').DataTable().clear().destroy();
            }
            var tbl = CreateTable({
                apiType: "RecTsel",
                endpoint: "/BillingMonitoring/GridStaging",
                tableId: tableId,
                columns: ColumnBuilder([
                    {
                        data: 'id',
                        orderable: false,
                        render: function (data, type, full) {

                            let strReturn = '<div class="d-flex justify-content-center gap-2">';
                            strReturn += `
                                        <button 
                                            class="btn btn-sm btn-primary btnDetail"
                                            data-id="${full.mstBAPSID}"
                                            data-sonumber="${full.soNumber}"
                                            title="Details">
                                            <i class="fas fa-eye"></i>
                                        </button>`;
                            strReturn += '</div>';
                            return strReturn;
                        }
                    },
                    { data: 'soNumber' },
                    { data: 'siteID' },
                    { data: 'siteName' },
                    { data: 'customerSiteID' },
                    { data: 'customerSiteName' },
                    { data: 'productType' },
                    { data: 'stipCategory' },
                    { data: 'companyInvoice' },
                    { data: 'regionName' },
                    { data: 'statusRevenue' },
                    { data: 'statusDevice' },
                    { data: 'statusSite' },
                    { 
                        data: 'lastInvoicePeriodStart', render: function (data) {
                            return Common.Format.ConvertJSONDate(data);
                        }
                    },
                    {
                        data: 'lastInvoicePeriodEnd', render: function (data) {
                            return Common.Format.ConvertJSONDate(data);
                        }
                    },
                ]),

                columnDefs: [
                    { targets: '_all', className: "text-center" }
                ],
                filter: () => ({ ...params }),
                order: [[0, 'asc']],
                excelCall: () => TableSummary.ExportExcel(params),
                initComplete: function () {
                    this.api().columns.adjust();
                }
            });
        } catch (err) {
            console.error("Error loading summary table:", err);
            alert("Error loading summary table: " + (err.message || err));
        }
    },
    ExportExcel: async function (params) {
        try {
            var url = "/Dashboard/Recurring/BillingMonitoring/Grid/ExportExcel?params=" + btoa(JSON.stringify(params));
            window.location = url;
        } catch (error) {
            alert("Export failed: " + error.message);
        }
    }
};

var Helper = {
    formatDateToLocalISO: function (input) {
        const parsedDate = new Date(Date.parse(input));
        return parsedDate.toISOString();
    }
}