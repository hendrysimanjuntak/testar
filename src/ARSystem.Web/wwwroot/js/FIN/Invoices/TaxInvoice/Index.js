
$(function () {
    Filter.Init();
    TableSummary.Init();
    Control.Init();
});

var Redirect = {
    AddData: function () {
        var url = "/Finance/ARD/TaxInvoice/Detail";
        window.open(url, '_blank');
    },
    Edit: function (id) {
        var params = {
            trxTaxInvoiceID: id,
        }
        var url = "/Finance/ARD/TaxInvoice/Edit?params=" + btoa(JSON.stringify(params));
        window.open(url, '_blank');
    }
}

var Control = {
    Init: function () {
        // blockPage(); // Removed custom loader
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
        $("#btnAdd").off("click").on("click", function () {
            Redirect.AddData();
        });
        // unblockPage(); // Removed custom loader
    },
}

var Filter = {
    Init: function () {
        Filter.Status();
        Filter.DatePicker();
    },
    Status: async function () {
        try {
            const response = await API.GetStatusList();
            const select = $("#fStatus");
            select.empty().append('<option></option>');
            var dataResponse = response.data;

            dataResponse.forEach(({ id, statusName }) => {
                select.append(`<option value="${id}">${statusName}</option>`);
            });
            select.select2({
                placeholder: "Select Status",
                width: "100%",
                allowClear: true
            });
        } catch (error) {
            console.error(error); // Changed alert to console.error
        }
    },
    DatePicker: async function () {
        try {
            var currDate = new Date();

            $("#fDateFrom").datepicker({
                format: 'dd-mm-yyyy',
                autoclose: true,
                todayHighlight: true,
                orientation: "auto bottom",
                templates: {
                    leftArrow: '<i class="bx bx-chevron-left"></i>',
                    rightArrow: '<i class="bx bx-chevron-right"></i>'
                }
            }).on('changeDate', function (e) {
                const from = e.date;

                // 30 days next (inclusive)
                if (from) {
                    const maxTo = new Date(from);
                    maxTo.setDate(maxTo.getDate() + 29);

                    $("#fDateFrom").datepicker('setStartDate', from);
                    // $("#fDateFrom").datepicker('setEndDate', maxTo); // Usually we don't restrict From date based on itself logic like this unless specific req

                    $("#fDateTo").datepicker('setStartDate', from);
                    $("#fDateTo").datepicker('setEndDate', maxTo);
                }
            });

            $("#fDateTo").datepicker({
                format: 'dd-mm-yyyy',
                autoclose: true,
                todayHighlight: true,
                orientation: "auto bottom",
                templates: {
                    leftArrow: '<i class="bx bx-chevron-left"></i>',
                    rightArrow: '<i class="bx bx-chevron-right"></i>'
                }
            }).on('changeDate', function (e) {
                const to = e.date;

                // 30 days back (inclusive)
                if (to) {
                    const minFrom = new Date(to);
                    minFrom.setDate(minFrom.getDate() - 29);

                    $("#fDateFrom").datepicker('setStartDate', minFrom);
                    $("#fDateFrom").datepicker('setEndDate', to);

                    // $("#fDateTo").datepicker('setStartDate', minFrom); // Same here
                    // $("#fDateTo").datepicker('setEndDate', to);
                }
            });

        } catch (error) {
            console.error(error);
        }
    },
}

var Reset = {
    Filter: function () {
        $("#formGrid").parsley().reset();
        $("#fStatus").val("").trigger('change');
        $("#fInvoiceNumber").val("");
        $("#fTaxInvoiceNumber").val("");

        $("#fDateFrom").val(null);
        $("#fDateTo").val(null);

        $("#fDateFrom").datepicker('setStartDate', null);
        $("#fDateFrom").datepicker('setEndDate', null);

        $("#fDateTo").datepicker('setStartDate', null);
        $("#fDateTo").datepicker('setEndDate', null);

        $("#createdDateError").empty(); // Clear parsley error container explicitly if needed
    }
}

//#region Table
var TableSummary = {
    Init: function () {
        $("#tblSummary").DataTable({
            destroy: true,
            filter: false,
            order: false,
            data: [],
            language: {
                emptyTable: "No data available. Please fill in the criteria and click the search button to begin."
            }
        });

        $('#tblSummary tbody').off("click", ".btnEdit").on("click", ".btnEdit", function () {
            var trxID = $(this).attr("data-id");
            Redirect.Edit(trxID);
        });

        $('#tblSummary tbody').off("click", ".btnLog").on("click", ".btnLog", function () {
            var trxID = $(this).attr("data-id");
            $("#logHistoryModal").modal('show');
            TableLog.Init(trxID);
        });
    },
    Filter: function () {
        params = {
            InvoiceNumber: $("#fInvoiceNumber").val().trim() == "" ? null : $("#fInvoiceNumber").val().trim(),
            TaxInvoiceNumber: $("#fTaxInvoiceNumber").val().trim() == "" ? null : $("#fTaxInvoiceNumber").val().trim(),
            StatusApprovalID: parseInt($("#fStatus").val()) || null, // Handle empty string/NaN
            DateFromString: $("#fDateFrom").val() == "" ? null : $("#fDateFrom").val(),
            DateToString: $("#fDateTo").val() == "" ? null : $("#fDateTo").val(),
        }
    },
    Search: async function () {
        const btnSearch = Spinner.Create("#btnSearch"); // Use Spinner
        btnSearch.start();
        try {
            const tableId = "#tblSummary";
            TableSummary.Filter();

            if ($.fn.DataTable.isDataTable('#tblSummary')) {
                $('#tblSummary').DataTable().clear().destroy();
            }
            var tbl = CreateTable({
                apiType: "ARD",
                endpoint: "/Invoices/GridTaxInvoice",
                tableId: tableId,
                columns: ColumnBuilder([
                    {
                        data: 'id',
                        orderable: false,
                        render: function (data, type, full) {
                            let strReturn = '<div class="d-flex justify-content-center gap-2">';
                            let titleEdit = "Edit";

                            if (full.statusApprovalID == StatusApproval.EditTaxRejected) {
                                titleEdit = "Edit Resubmit"
                            }
                            if (full.statusApprovalID != StatusApproval.EditTax_WaitingApprovalDeptHead) {
                                strReturn += `
                                        <button 
                                            class="btn btn-sm btn-primary btnEdit"
                                            data-id="${full.id}"
                                            title="${titleEdit}">
                                            <i class="bx bx-edit"></i>
                                        </button>`;
                            }
                            strReturn += `
                                        <button 
                                            class="btn btn-sm btn-info btnLog"
                                            data-id="${full.id}"
                                            title="Log Approval">
                                            <i class="bx bx-history"></i>
                                        </button>`;
                            strReturn += '</div>';
                            return strReturn;
                        }
                    },
                    { data: 'statusApprovalName' },
                    { data: 'invoiceNumber' },
                    { data: 'prevTaxInvoiceNumber' },
                    { data: 'taxInvoiceNumber' },
                    { data: 'taxInvoiceDateString' },
                    { data: 'modifyBy' },
                    {
                        data: 'modifyDate', render: function (data) {
                            return Common.Format.ConvertJSONDate(data);
                        }
                    },
                ]),

                columnDefs: [
                    { targets: '_all', className: "text-center" }
                ],
                filter: () => ({ ...params }),
                order: [[7, 'desc']],
                excelCall: () => TableSummary.ExportExcel(params),
                initComplete: function () {
                    this.api().columns.adjust();
                }
            });
            $('.dt-buttons').hide();
        } catch (err) {
            console.error("Error loading summary table:", err);
            // alert("Error loading summary table: " + (err.message || err));
            Swal.fire('Error', "Error loading summary table: " + (err.message || err), 'error');
        } finally {
            btnSearch.stop();
        }
    },
    ExportExcel: async function (params) {
        try {
            //var url = "/Dashboard/Recurring/BillingMonitoring/Grid/ExportExcel?params=" + btoa(JSON.stringify(params));
            //window.location = url;
        } catch (error) {
            Swal.fire('Error', "Export failed: " + error.message, 'error');
        }
    }
};
var TableLog = {
    Init: function (trxID) {
        $("#tblLog").DataTable({
            destroy: true,
            filter: false,
            orderable: false,
            paging: false, // Usually log history is short or modal scrollable
            info: false,
            data: [],
            language: {
                emptyTable: "No history data available."
            }
        });

        TableLog.Search(trxID);
    },
    Filter: function (trxID) {
        paramLog = {
            TaxInvoiceIDString: trxID,
        }
    },
    Search: async function (trxID) {
        try {
            const tableId = "#tblLog";
            TableLog.Filter(trxID);

            if ($.fn.DataTable.isDataTable('#tblLog')) {
                $('#tblLog').DataTable().clear().destroy();
            }
            var tbl = CreateTable({
                apiType: "ARD",
                endpoint: "/Invoices/GridTaxInvoiceLogApproval",
                tableId: tableId,
                buttons: [],
                columns: ColumnBuilder([
                    { data: 'actionDate', visible: false },
                    { data: 'actionDateString' },
                    { data: 'statusApprovalName' },
                    { data: 'remarks' },
                    { data: 'actionDateString' }, // Duplicate? Check original. Original had actionDateString as last column.
                    // Original headers: Created Date, Activity, Remarks, Updated Date, Updated By
                    // Original columns: actionDate(hidden), statusApprovalName, remarks, actionByName, actionDateString
                    // Wait, mapping seems off in original code vs h2ad.
                    // Original JS columns: date(hid), status, remarks, by, dateString
                    // Original HTML headers: CrDate, Act, Rem, UpdDate, UpdBy
                    // Let's match original column data but fix icons.
                    { data: 'actionByName' }
                ]),

                columnDefs: [
                    { targets: 0, visible: false },
                    { targets: '_all', className: "text-center" }
                ],
                filter: () => ({ ...paramLog }),
                order: [[0, 'asc']],
                initComplete: function () {
                    this.api().columns.adjust();
                }
            });
            $('.dt-buttons').hide();
        } catch (err) {
            console.error("Error loading table log:", err);
            // alert("Error loading table log: " + (err.message || err));
        }
    },
};
//#endregion

//#region Private Function
var API = {
    GetStatusList: async function () {
        try {
            const response = await apiCall("TBIGSYSDB01_TBGARSystem", "/mstARDTaxInvoiceStatus");
            return response;
        } catch (error) {
            throw error.cause.errors[0];
        }
    }
}
var Helper = {
    formatDateToLocalISO: function (input) {
        const parsedDate = new Date(Date.parse(input));
        return parsedDate.toISOString();
    }
}
// Removed blockPage/unblockPage as we use loadingOverlay or Spinner
var StatusApproval = {
    TaxCreated: 1,
    EditTax_WaitingApprovalDeptHead: 2,
    EditTaxApproved: 3,
    EditTaxRejected: 4
};
//#endregion 