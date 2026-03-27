
var SelectedValues = [];

$(function () {
    TableSummary.Init();
    TableSummary.Search();
    Reset.Init();
    Control.Init();
});

var Control = {
    Init: function () {
        Control.Submit();

        $("#btnSearch").off("click").on("click", function () {
            Reset.Checked();
            TableSummary.Search();
        });

        $("#btnReset").off("click").on("click", function () {
            Reset.Init();
            TableSummary.Search();
        });

        $('#checkboxAll').on('change', function () {
            if (!$.fn.DataTable.isDataTable('#tblSummary')) {
                this.checked = false;
                return;
            }

            let table = $('#tblSummary').DataTable();
            let total = table.rows().count();

            if (total === 0) {
                this.checked = false;
                return;
            }

            let isChecked = this.checked;

            table.rows({ page: 'current' }).every(function () {
                $(this.node()).find('.chkRow').prop('checked', isChecked);
            });

            GetSelectedValue();
        });

    },
    Submit: function () {

        document.querySelectorAll(".btnSubmit").forEach(btn => {

            btn.addEventListener("click", async function (e) {
                e.preventDefault();

                const decision = this.dataset.decision;
                const decisionTextMap = {
                    Approve: {
                        action: "approve",
                        result: "Approved"
                    },
                    Reject: {
                        action: "reject",
                        result: "Rejected"
                    }
                };

                const totalData = SelectedValues.length;
                const decisionAction = decisionTextMap[decision].action;
                const decisionResult = decisionTextMap[decision].result;

                const confirmResult = await Swal.fire({
                    title: `Are you sure want to ${decisionAction}?`,
                    html: `
                              <div style="font-size:16px;">
                                  <p>You will not be able to undo this process.</p>
                                  <strong>${totalData} data will be ${decisionResult.toLowerCase()}.</strong>
                              </div>
                          `,
                    icon: "warning",
                    showCancelButton: true,
                    confirmButtonText: "Yes",
                    cancelButtonText: "Cancel",
                    confirmButtonColor: decision === "Approve" ? "#696cff" : "#ff3e1d",
                    cancelButtonColor: "#8592a3"
                });

                if (!confirmResult.isConfirmed) return;

                try {
                    blockPage();
                    this.disabled = true;

                    const params = {
                        TaxInvoiceEditIDList: SelectedValues,
                        Decision: decision
                    };

                    const response = await apiCallJson(
                        "ARD",
                        "/Invoices/TaxInvoiceApproval/Update",
                        params
                    );

                    if (!response.ok) {
                        throw new Error(await response.text());
                    }

                    unblockPage();
                    await Swal.fire({
                        icon: "success",
                        title: `${decision} Succesfully!`,
                        html: `${totalData} data has been ${decisionResult.toLowerCase()}.`,
                        confirmButtonText: "OK",
                        confirmButtonColor: "#696cff"
                    });

                    TableSummary.Search();

                } catch (err) {
                    Swal.fire({
                        icon: "error",
                        title: "Error",
                        text: err.message,
                        confirmButtonColor: "#696cff"
                    });
                } finally {
                    unblockPage();
                }
            });

        });
    }

}

var Reset = {
    Init: function () {
        Reset.Filter();
        Reset.Checked();
    },
    Filter: function () {
        $("#fInvoiceNumber").val("");
        $("#fTaxInvoiceNumber").val("");
    },
    Checked: function () {
        SelectedValues = [];
        $('#checkboxAll').prop('checked', false);
        $('.btnDisabled').prop('disabled', true);
    }
}

var TableSummary = {
    Init: function () {
        $("#tblSummary").DataTable({
            destroy: true,
            filter: false,
            orderable: false,
            data: []
        });

        $('#tblSummary').on('change', '.chkRow', function () {
            let table = $('#tblSummary').DataTable();

            let total = table.rows({ page: 'current' }).count();
            let checked = table.rows({ page: 'current' }).nodes()
                .to$()
                .find('.chkRow:checked').length;

            $('#checkboxAll').prop('checked', total > 0 && total === checked);

            GetSelectedValue();
        });
    },
    Filter: function () {
        params = {
            InvoiceNumber: $("#fInvoiceNumber").val().trim() == "" ? null : $("#fInvoiceNumber").val().trim(),
            TaxInvoiceNumber: $("#fTaxInvoiceNumber").val().trim() == "" ? null : $("#fTaxInvoiceNumber").val().trim(),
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
                apiType: "ARD",
                endpoint: "/Invoices/GridTaxInvoiceApproval",
                tableId: tableId,
                columns: ColumnBuilder([
                    {
                        data: 'id',
                        orderable: false,
                        className: 'text-center',
                        render: function (data, type, row, meta) {
                            return `
                                    <div class="form-check d-flex justify-content-center">
                                        <input class="form-check-input chkRow" type="checkbox" value="${data}">
                                    </div>
                            `;
                        }
                    },
                    { data: 'invoiceNumber' },
                    { data: 'taxInvoiceNumber' },
                    { data: 'taxInvoiceNumberNew' },
                    { data: 'taxInvoiceDateString' },
                    { data: 'remarks' },
                    { data: 'modifyBy' },
                    {
                        data: 'modifyDate', render: function (data) {
                            return Common.Format.ConvertJSONDate(data);
                        }
                    },
                ]),

                columnDefs: [
                    {
                        targets: [0],
                        orderable: false
                    }
                ],
                filter: () => ({ ...params }),
                order: [[7, 'desc']],
                excelCall: () => TableSummary.ExportExcel(params),
                dom: '<"row"<"col-md-12"<"d-flex justify-content-between align-items-center" B>>>t<"row"<"col-md-6"i><"col-md-6"p>>',
                buttons: [
                    {
                        extend: 'colvis',
                        text: '<i class="bx bx-show me-1"></i> Columns',
                        className: 'btn btn-sm btn-label-secondary dropdown-toggle'
                    },
                    {
                        extend: 'excel',
                        text: '<i class="bx bx-download me-1"></i> Export',
                        className: 'btn btn-sm btn-label-secondary',
                        action: function (e, dt, node, config) {
                            TableSummary.ExportExcel(params);
                        }
                    },
                    {
                        text: '<i class="bx bx-check-circle me-1"></i> Approve',
                        className: 'btn btn-sm btn-primary btnDisabled btnSubmit',
                        attr: {
                            'data-decision': 'Approve',
                            'disabled': true
                        }
                    },
                    {
                        text: '<i class="bx bx-x-circle me-1"></i> Reject',
                        className: 'btn btn-sm btn-danger btnDisabled btnSubmit',
                        attr: {
                            'data-decision': 'Reject',
                            'disabled': true
                        }
                    }
                ],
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
            var url = "/Finance/ARD/TaxInvoiceEditApproval/Grid/ExportExcel?params=" + btoa(JSON.stringify(params));
            window.location = url;

        } catch (error) {
            alert("Export failed: " + error.message);
        }
    },
};

var Helper = {
    formatDateToLocalISO: function (input) {
        const parsedDate = new Date(Date.parse(input));
        return parsedDate.toISOString();
    }
}

function GetSelectedValue() {
    $('.chkRow').each(function () {
        const val = $(this).val();

        if (this.checked) {
            if (!SelectedValues.includes(val)) {
                SelectedValues.push(val);
            }
        } else {
            SelectedValues = SelectedValues.filter(x => x !== val);
        }

        if (SelectedValues.length > 0)
            $('.btnDisabled').prop('disabled', false);
        else
            $('.btnDisabled').prop('disabled', true);

    });
}

async function apiCallJson(apiType, endpoint, param) {
    apiType = apiType.toLowerCase();
    const baseUrl = normalizedApiUrls[apiType];
    const fullUrl = baseUrl + endpoint;

    return await fetch(fullUrl, {
        method: "POST",
        headers: {
            "Content-Type": "application/json"
        },
        body: JSON.stringify(param),
        credentials: "include"
    });
}

function blockPage() {
    $('#loadingOverlay').show();
}

function unblockPage() {
    $('#loadingOverlay').hide();
}