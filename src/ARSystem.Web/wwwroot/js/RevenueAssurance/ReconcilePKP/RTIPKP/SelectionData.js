
var TableNewCustomer = {
    Init: function () {
        $("#tblNewCustomer").DataTable({
            destroy: true,
            filter: false,
            order: false,
            data: []
        });
    },
    Filter: function () {
        var requestNumber = $('#fRequestNumber').val() == '' ? null : $('#fRequestNumber').val();
        params = {
            ReconcileNumber: requestNumber,
        }
    },
    Search: async function () {
        try {
            const tableId = "#tblNewCustomer";
            TableNewCustomer.Filter();

            if ($.fn.DataTable.isDataTable('#tblNewCustomer')) {
                $('#tblNewCustomer').DataTable().clear().destroy();
            }
            var tbl = CreateTable({
                apiType: "RA",
                endpoint: "/ReconcilePKP/GridReconcilePKPNew",
                tableId: tableId,
                columns: ColumnBuilder([
                    {
                        data: 'reconcilePKPCustomerID',
                        orderable: false,
                        className: 'text-center',
                        render: function (data, type, row, meta) {
                            return `
                                    <th class="text-center">
                                        <button type="button" id="btnNewAdd" class="btn btn-sm btn-primary" value="${data}">
                                            <i class="fa fa-plus"></i>
                                        </button>
                                    </th>
                            `;
                        }
                    },
                    { data: 'customerID' },
                    { data: 'customerName' },
                    { data: 'salesCode' },
                    { data: 'snont' },
                    { data: 'fat' },
                    { data: 'installer' },
                    { data: 'company' },
                    {
                        data: 'ikrAmount',
                        render: function (data) {
                            if (data == null)
                                return "";
                            return parseFloat(data).toLocaleString('en-US');
                        }
                    },
                    { data: 'activationDateString' },
                    { data: 'startLeaseDateString' },
                    { data: 'endLeaseDateString' },
                    {
                        data: 'sharingRevenueAmount',
                        render: function (data) {
                            if (data == null)
                                return "";
                            return parseFloat(data).toLocaleString('en-US'); // hasil: 10,000,000
                        }
                    },
                    { data: 'startInvoiceDateString' },
                    { data: 'endInvoiceDateString' },
                    { data: 'term' }
                ]),

                columnDefs: [
                    { targets: '_all', className: "text-center" }
                ],
                filter: () => ({ ...params }),
                order: [[0, 'asc']],
                excelCall: () => TableDetail.ExportExcel(params),
                initComplete: function () {
                    this.api().columns.adjust();
                }
            });
        } catch (err) {
            console.error("Error loading Table New Customer:", err);
            alert("Error loading Table New Customer: " + (err.message || err));
        }
    },
}

var TableNewSelectedCustomer = {
    Init: function () {
        $("#tblNewSelectedCustomer").DataTable({
            destroy: true,
            filter: false,
            order: false,
            data: []
        });
    },
    Search: function () {

    }
}

var TableRecurring = {
    Init: function () {
        $("#tblRecurring").DataTable({
            destroy: true,
            filter: false,
            order: false,
            data: []
        });
    },
    Search: function () {

    }
}


//var TableDetail = {
//    Init: function () {
//        $("#tblDetail").DataTable({
//            destroy: true,
//            filter: false,
//            order: false,
//            data: []
//        });

//        TableDetail.Search();
//    },
//    Filter: function () {
//        var validVal = $('input[name="statusFilter"]:checked').val();
//        var isvalid = validVal == 'null' ? null : (validVal == 'true' ? true : false);
//        params = {
//            trxBulkTransactionID: dataRow.ID,
//            IsValid: isvalid
//        }
//    },
//    Search: async function () {
//        try {
//            const tableId = "#tblDetail";
//            TableDetail.Filter();

//            if ($.fn.DataTable.isDataTable('#tblDetail')) {
//                $('#tblDetail').DataTable().clear().destroy();
//            }
//            var tbl = CreateTable({
//                apiType: "RAS",
//                endpoint: "/ReconcilePKP/GridBulkProcessMonitoringDetail",
//                tableId: tableId,
//                columns: ColumnBuilder([
//                    {
//                        data: 'statusValid',
//                        orderable: false,
//                        render: function (data, type, full) {
//                            const isValid = full.isValid === true;
//                            var result = result = ' <a class="btn btn-sm btn-success readonly"style="pointer-events: none; cursor: default;">Valid</a>';  
//                            if (!isValid) 
//                                result = '<a class="btn btn-sm btn-danger btnInvalid" title="Click for detail invalid data." >Invalid</a>';
//                            return result;
//                        }
//                    },
//                    { data: 'customerID' },
//                    { data: 'customerName' },
//                    { data: 'salesCode' },
//                    { data: 'snont' },
//                    { data: 'fat' },
//                    { data: 'installer' },
//                    { data: 'company' },
//                    {
//                        data: 'ikrAmount',
//                        render: function (data) {
//                            if (data == null)
//                                return "";
//                            return parseFloat(data).toLocaleString('en-US'); 
//                        }
//                    },
//                    { data: 'activationDateString' },
//                    { data: 'startLeaseDateString' },
//                    { data: 'endLeaseDateString' },
//                    {
//                        data: 'sharingRevenueAmount',
//                        render: function (data) {
//                            if (data == null)
//                                return "";
//                            return parseFloat(data).toLocaleString('en-US'); // hasil: 10,000,000
//                        }
//                    },
//                    { data: 'startInvoiceDateString' },
//                    { data: 'endInvoiceDateString' },
//                    { data: 'term' }
//                ]),

//                columnDefs: [
//                    { targets: '_all', className: "text-center" }
//                ],
//                filter: () => ({ ...params }),
//                order: [[0, 'asc']],
//                excelCall: () => TableDetail.ExportExcel(params),
//                initComplete: function () {
//                    this.api().columns.adjust();
//                }
//            });
//        } catch (err) {
//            console.error("Error loading bulk process monitoring detail:", err);
//            alert("Error loading bulk process monitoring detail: " + (err.message || err));
//        }
//    },
//    ExportExcel: async function (params) {
//        try {
//            //var url = "/Dashboard/Recurring/BillingMonitoring/Grid/ExportExcel/Commercial?params=" + btoa(JSON.stringify(params));
//            //window.location = url;
//        } catch (error) {
//            alert("Export failed: " + error.message);
//        }

//    }
//};

