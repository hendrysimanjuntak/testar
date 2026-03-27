var dr = $("#hDataRow").val();
var dataRow = JSON.parse(dr);

$(async function () {
    await Control.Init();
});

var Redirect = {
    BulkProcessMonitoringGrid: function () {
        var url = "/RevenueAssurance/ReconcilePKP/BulkProcessMonitoring";
        window.location.href = url;
    }
}

var Control = {
    Init: async function () {
        TableDetail.Init();
        TableDetail.CountValidData();
        $(".btnBack").off("click").on("click", function () {
            Redirect.BulkProcessMonitoringGrid();
        });
        
        $('input[name="statusFilter"]').on('change', function () {
            TableDetail.Search();
        });
    },
}

var TableDetail = {
    Init: function () {
        $("#tblDetail").DataTable({
            destroy: true,
            filter: false,
            order: false,
            data: []
        });

        TableDetail.Search();
        $('#tblDetail tbody').off("click", ".btnInvalid").on("click", ".btnInvalid", function () {
            var table = $('#tblDetail').DataTable();
            var dr = table.row($(this).closest('tr')).data();
            Data.PopUpValidation(dr.id);          
        });
    },
    Filter: function () {
        var validVal = $('input[name="statusFilter"]:checked').val();
        var isvalid = validVal == 'null' ? null : (validVal == 'true' ? true : false);
        params = {
            trxBulkTransactionID: dataRow.ID,
            IsValid: isvalid
        }
    },
    Search: async function () {
        try {
            blockPage();
            const tableId = "#tblDetail";
            TableDetail.Filter();

            if ($.fn.DataTable.isDataTable('#tblDetail')) {
                $('#tblDetail').DataTable().clear().destroy();
            }
            var tbl = CreateTable({
                apiType: "RA",
                endpoint: "/ReconcilePKP/GridBulkProcessMonitoringDetail",
                tableId: tableId,
                columns: buildColumns(dynamicColumns),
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
            unblockPage();
            console.error("Error loading bulk process monitoring detail:", err);
            alert("Error loading bulk process monitoring detail: " + (err.message || err));
        } finally {
            unblockPage();
        }
    },
    ExportExcel: async function (params) {
        try {
            //var url = "/Dashboard/Recurring/BillingMonitoring/Grid/ExportExcel/Commercial?params=" + btoa(JSON.stringify(params));
            //window.location = url;
        } catch (error) {
            alert("Export failed: " + error.message);
        }
    },
    CountValidData: async function() {
        params = {
            trxBulkTransactionID: dataRow.ID,
            IsValid: null
        }

        const result = await apiCallJson(
            "RA",
            "/ReconcilePKP/GridBulkProcessMonitoringDetail",
            params
        );

        var data = result.data.data;
        $('.btnDelete').prop('disabled', true);
        $('.btnSubmitValid').prop('disabled', true);

        if (data != null) {
            $('.btnDelete').prop('disabled', false);
            $('.btnSubmitValid').prop('disabled', false);

            var dataValid = data.filter(x => x.isValid === true);
            if (dataValid.length == 0) {
                $('.btnDelete').prop('disabled', false);
                $('.btnSubmitValid').prop('disabled', true);
            }
        }
    },
};

var Data = {
    PopUpValidation: async function (trxRecPKPID) {
        try {
            var params = {
                trxBulkTransactionID: dataRow.ID,
                trxReconcilePKPID: trxRecPKPID
            }

            const result = await apiCallJson(
                "RA",
                "/ReconcilePKP/BulkProcessMonitoring/list/validation",
                params
            );

            var html = '';
            result.data.forEach(function (item, i) {
                html += `
                         <div style="padding:5px 15px; color:#fff;">
                             <div class="d-flex align-items-start">
                                 <span style="color:#ff4d4f; font-size:18px; margin-right:10px;">&#9888;</span>
                                 <span>
                                    ${item.finalErrorMessage}
                                 </span>
                             </div>
                         </div>
                `;
            });

            $("#txDetailValidasi").html(html);
            $('#mdlValidation').modal('show');
        } catch (error) {
            Common.Alert.Error(error?.cause?.errors[0] || error);
        }
    },
    Delete: async function () {
        try {
            const confirmDelete = await Swal.fire({
                title: "Are you sure want to delete this request?",
                text: "The system will remove it permanently.",
                icon: "question",
                showCancelButton: true,
                cancelButtonText: "Cancel",
                confirmButtonText: "Yes",
                confirmButtonColor: "#0d47a1",
                cancelButtonColor: "#d33"
            });
            var isSuccess = false;
            if (!confirmDelete.isConfirmed) return;

            var params = {
                trxBulkTransactionID: dataRow.ID,
                ProcessValidType: "DELETE",
            }

            const result = await apiCallJson(
                "RA",
                "/ReconcilePKP/BulkProcessMonitoring/create",
                params
            );

            var html = '';
            var data = result.data;
            isSuccess = result.isSuccess;
        } catch (error) {
            Common.Alert.Error(error?.cause?.errors[0] || error);
        }
        finally {
            unblockPage();
            if (isSuccess == false) return;

            const result = await Swal.fire({
                icon: 'success',
                title: 'Delete Successfully',
                html: `<p> Request Number [<b>${dataRow.RequestNumber}</b>] successfully deleted.</p>`,
            });

            Redirect.BulkProcessMonitoringGrid();
        }
    },
    SubmitValid: async function () {
        try {
            const confirmSubmit = await Swal.fire({
                title: "Submit Valid Data Only",
                html: `
                          <i>Only valid data will be submitted. Any invalid data will be removed from this process.</i>
                           <br/>
                           <br/>
                          <h3><b>Do you want to continue?</b></h3>
                      `,
                icon: "warning",
                showCancelButton: true,
                cancelButtonText: "Cancel",
                confirmButtonText: "Yes, Continue",
                confirmButtonColor: "#0d47a1",
                cancelButtonColor: "#d33"
            });

            var isSuccess = false;
            if (!confirmSubmit.isConfirmed) return;

            var params = {
                trxBulkTransactionID: dataRow.ID,
                ProcessValidType: "CREATE",
            }

            const result = await apiCallJson(
                "RA",
                "/ReconcilePKP/BulkProcessMonitoring/create",
                params
            );

            var html = '';
            var data = result.data;
            isSuccess = result.isSuccess;

        } catch (error) {
            Common.Alert.Error(error?.cause?.errors[0] || error);
        }
        finally {
            unblockPage();
            if (isSuccess == false) return;

            if (data.DataInsertedCount == 0) {
                const result = await Swal.fire({
                    icon: 'warning',
                    title: 'No data was submitted. Invalid data has been removed.',
                });

                Redirect.BulkProcessMonitoringGrid();
                return;
            }

            const result = await Swal.fire({
                icon: 'success',
                title: 'Submitted Successfully',
                html: `<p> Request Number [<b>${dataRow.RequestNumber}</b>] successfully submitted to 
                            <a id="goRTI"
                               style="color:#0d47a1; text-decoration:underline; cursor:pointer;">
                               RTI PKP
                            </a>.
                       </p>`,
                showConfirmButton: false,
                allowOutsideClick: false,
                allowEscapeKey: false,
                didOpen: () => {
                    document
                        .getElementById('goRTI')
                        .addEventListener('click', () => {
                            var url = "/RevenueAssurance/ReconcilePKP/RTIPKP";
                            window.location.href = url;
                        });
                }
            });
        }
    }
}

async function apiCallJson(apiType, endpoint, body) {
    apiType = apiType.toLowerCase();
    const baseUrl = normalizedApiUrls[apiType];
    const fullUrl = baseUrl + endpoint;

    const response = await fetch(fullUrl, {
        method: "POST",
        headers: {
            "Content-Type": "application/json"
        },
        credentials: "include",
        body: JSON.stringify(body)
    });

    if (!response.ok) {
        const errText = await response.text();
        throw new Error(errText || "Request Failed.");
    }
    return await response.json();
}

function buildColumns(columnsFromServer) {
    return columnsFromServer.map(col => {
        var columnName = col.columnCamelName;
        if (columnName === "statusValid") {
            return {
                data: columnName,
                orderable: false,
                render: function (data, type, full) {

                    const isValid = full.isValid === true;
                    let result = '<a class="btn btn-sm btn-success readonly" style="pointer-events: none; cursor: default;">Valid</a>';

                    if (!isValid)
                        result = '<a class="btn btn-sm btn-danger btnInvalid" title="Click for detail invalid data.">Invalid</a>';

                    return result;
                }
            };
        }
        if (columnName.toLowerCase().includes("amount")) {
            return {
                data: columnName,
                render: function (data) {
                    if (data == null) return "";
                    return parseFloat(data).toLocaleString('en-US');
                }
            };
        }
        if (columnName.toLowerCase().includes("date")) {
            return {
                data: columnName,
                render: function (data) {
                    if (data == null) return "";
                    return Common.Format.ConvertJSONDate(data);
                }
            };
        }
        // Default column
        return {
            data: columnName
        };
    });
}

function blockPage() {
    $('#loader')
        .removeClass('overlay-hidden')
        .css('display', 'flex');
}

function unblockPage() {
    $('#loader')
        .addClass('overlay-hidden')
        .css('display', 'none');
}