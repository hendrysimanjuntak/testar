
$(function () {
    Filter.Init();  
    TableSummary.Init();
    Control.Init();
});

var Control = {
    Init: function () {
        $("#btnCreateRequest").off("click").on("click", function () {
            Redirect.DataUploadValidationForm();
        });

        $("#btnSearch").off("click").on("click", function () {
            if ($("#formGrid").parsley().validate()) {
                TableSummary.Search();
                Data.TotalCount();
            }
        });

        $("#btnReset").off("click").on("click", function () {
            Reset.Filter();
            TableSummary.Init();
        });
    },
}

var Redirect = {
    DataUploadValidationForm: function () {
        var url = "/RevenueAssurance/ReconcilePKP/DataUploadValidation";
        window.location.href = url;
    }
}

var Filter = {
    Init: function () {
        Filter.DatePicker();
    },
    DatePicker: function () {
        var currDate = new Date();
        var sevenDaysDate = new Date(currDate.getFullYear(), 0, 7);

        $("#fRequestDateFrom").datepicker({
            language: 'id',
            format: 'dd-mm-yyyy',
            autoclose: true,
            todayHighlight: true,
        }).on('changeDate', function (e) {
            const from = e.date;

            //7 days next
            const maxTo = new Date(from);
            maxTo.setDate(maxTo.getDate() + 6);

            $("#fRequestDateFrom").datepicker('setStartDate', from);
            $("#fRequestDateFrom").datepicker('setEndDate', maxTo);

            $("#fRequestDateTo").datepicker('setStartDate', from);
            $("#fRequestDateTo").datepicker('setEndDate', maxTo);
        });

        $("#fRequestDateTo").datepicker({
            language: 'id',
            format: 'dd-mm-yyyy',
            autoclose: true,
            todayHighlight: true,
        }).on('changeDate', function (e) {
            const to = e.date;

            //7 days back
            const minFrom = new Date(to);
            minFrom.setDate(minFrom.getDate() - 6);

            $("#fRequestDateFrom").datepicker('setStartDate', minFrom);
            $("#fRequestDateFrom").datepicker('setEndDate', to);

            $("#fRequestDateTo").datepicker('setStartDate', minFrom);
            $("#fRequestDateTo").datepicker('setEndDate', to);
        });
    }
}

var Reset = {
    Filter: function () {
        $("#formGrid").parsley().reset();
        $("#fRequestDateFrom").val(null);
        $("#fRequestDateTo").val(null);

        $("#fRequestDateFrom").datepicker('setStartDate', null);
        $("#fRequestDateFrom").datepicker('setEndDate', null);

        $("#fRequestDateTo").datepicker('setStartDate', null);
        $("#fRequestDateTo").datepicker('setEndDate', null);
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
            var table = $('#tblSummary').DataTable();
            var dr = table.row($(this).closest('tr')).data();

            var params = {
                ID: dr.id,
                StatusProcessID: dr.statusProcessID,
                StatusProcessName: dr.statusProcessName,
                RequestNumber: dr.requestNumber,
                RequestDate: dr.requestDate,
                RequestDateString: dr.requestDateString,
                LastDuration: dr.lastDuration,
            }

            window.location.href = `/RevenueAssurance/ReconcilePKP/BulkProcessMonitoring/Detail?params=` + btoa(JSON.stringify(params));
        });
    },
    Filter: function() {
        params = {
            DateFromString: $("#fRequestDateFrom").val(),
            DateToString: $("#fRequestDateTo").val(),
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
                apiType: "RA",
                endpoint: "/ReconcilePKP/GridBulkProcessMonitoring",
                tableId: tableId,
                columns: ColumnBuilder([
                    {
                        data: 'id',
                        orderable: false,
                        render: function (data, type, full) {

                            var strReturn = '<div class="d-flex justify-content-center gap-2">';
                            strReturn += `<button class="btn btn-sm btn-primary btnDetail" title="Detail">
                                            <i class="fas fa-eye"></i>
                                         </button>`;
                            strReturn += `</div>`
                            return strReturn;
                        }
                    },
                    /*    { data: 'statusProcessName', title: 'Status' },*/
                    {
                        data: 'statusProcessName',
                        title: 'Status',
                        render: function (data, type, full) {

                            var color = "#4887F6"; 
                            if (full.statusProcessID == 2) {
                                color = "#F1CD49";  
                            }
                            else if (full.statusProcessID == 3) {
                                color = "#5ad1b3";   
                            }
                            else if (full.statusProcessID == 4) {
                                color = "#E2635E";  
                            }

                            return `<span style="color:${color}; font-weight:600;">${data}</span>`;
                        }
                    },

                    { data: 'requestNumber', title: 'Request Number' },
                    { data: 'requestDateString', title: 'Request Date' },
                    { data: 'requestorName', title: 'Request By' },
                    { data: 'totalData', title: 'Total Data', className: 'text-center' },
                    { data: 'totalFailed', title: 'Total Invalid Data', className: 'text-center' }
                ]),

                columnDefs: [
                    { targets: '_all', className: "text-center" }
                ],
                filter: () => ({ ...params }),
                order: [[0, 'desc']],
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
            //var url = "/Dashboard/Recurring/BillingMonitoring/Grid/ExportExcel?params=" + btoa(JSON.stringify(params));
            //window.location = url;data-id="${full.id}"
        } catch (error) {
            alert("Export failed: " + error.message);
        }
    }
};

Data = {
    TotalCount: async function () {
        try {
            TableSummary.Filter();
            const apiResponse = await apiCall(
                "RA",
                "/ReconcilePKP/GridBulkProcessMonitoring/single/total",
                "POST",
                params
            );
            const data = apiResponse.data;

            Object.keys(data).forEach(key => {
                const el = document.getElementById("txt" + key);
                if (el)
                    el.textContent = data[key] ?? "-";
            });

        } catch (error) {
            Common.Alert.Error(error?.cause?.errors?.[0] || error);
        }
    }
}

var Helper = {
    formatDateToLocalISO: function (input) {
        const parsedDate = new Date(Date.parse(input));
        return parsedDate.toISOString();
    }
}

var StatusProcess = {
    Enqueued: 1,
    Processing: 2,
    Succeeded: 3,
    Failed: 4
};
