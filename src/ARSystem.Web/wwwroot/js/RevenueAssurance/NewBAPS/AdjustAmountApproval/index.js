var Control = {
    Init: function () {
        Binding.DdlSONumber();
        Search.Init();
        Table.Init();

        // event check all
        $('#tblData').on('draw.dt', function () {
            $('#checkAll').off('change').on('change', function () {
                const isChecked = $(this).prop('checked');
                $('#tblData .row-check').prop('checked', isChecked);
            });

            $('#tblData').off('change', '.row-check').on('change', '.row-check', function () {
                if (!$(this).prop('checked')) {
                    $('#checkAll').prop('checked', false);
                } else {
                    const allChecked = $('.row-check').length === $('.row-check:checked').length;
                    $('#checkAll').prop('checked', allChecked);
                }
            });
        });

        // tombol approve / reject
        $('#btnApprove').off('click').on('click', Action.Approve);
        $('#btnReject').off('click').on('click', Action.Reject);
    }
}

var Search = {
    Init: function () {
        $('#btSearch').on('click', function () {
            window._searchSpinner = Spinner.Create(this);
            window._searchSpinner.start();
            try {
                $('#search-banner').slideUp(200, function () {
                    $('#result-section').slideDown(200, function () {
                        if (Table.dataTable) {
                            Table.dataTable.ajax.reload();
                        } else {
                            Table.Init();
                        }
                    });
                });
            } catch (err) {
                console.error('Error saat load data:', err);
                Swal.fire({ icon: 'error', title: 'Oops...', text: 'Terjadi kesalahan saat memuat data!' });
            }
            if (window._searchSpinner) window._searchSpinner.stop();
        });

        $('#btReset').on('click', function () {
            $('#ddlSONumber').val(null).trigger('change');
        });
    }
};

var API = {
    GetDdlSONumber: async function () {
        try {
            const response = await apiCall("NewBAPS", `/AdjustAmountApproval/SONumberList/GetDdlSONumber`, "GET");
            return response.data;
        } catch (error) {
            throw error.cause?.errors?.[0] ?? error.message;
        }
    }
}

var Binding = {
    DdlSONumber: async function () {
        API.GetDdlSONumber().then(ResponseAPI => {
            const $ddl = $('#ddlSONumber');
            $ddl.empty().append('<option value="">Select SO Number</option>');
            (ResponseAPI || []).forEach(item => {
                $ddl.append(`<option value="${item}">${item}</option>`);
            });
            if ($ddl.data('select2')) $ddl.select2('destroy');
            $ddl.select2({ placeholder: "Select SONumber", width: "100%" });
        }).catch(error => {
            console.error('Error loading SONumber:', error);
            alert(error);
        });
    },
}

var Table = {
    dataTable: null,

    Init: function () {
        if (this.dataTable) this.dataTable.destroy();

        this.dataTable = $('#tblData').DataTable({
            orderCellsTop: true,
            deferRender: true,
            processing: true,
            serverSide: true,
            deferLoading: 0,
            paging: true,
            searching: false,
            lengthMenu: [[10, 50, 100, -1], ['10', '50', '100', 'All']],
            pageLength: 10,
            scrollX: true,
            scrollCollapse: true,
            language: {
                emptyTable: "No data available in table",
                processing: "Loading data..."
            },
            ajax: async function (data, callback) {
                try {
                    const payload = {
                        draw: data.draw,
                        start: data.start,
                        length: data.length,
                        soNumber: $("#ddlSONumber").val() || []
                    };

                    // Contoh mock API
                    const response = await apiCall("NewBAPS", "/AdjustAmountApproval/Grid", "POST", payload);
                    callback({
                        draw: data.draw,
                        recordsTotal: response.data.recordsTotal || 0,
                        recordsFiltered: response.data.recordsFiltered || 0,
                        data: response.data.data || []
                    });
                } catch (error) {
                    console.error("Error ajax:", error);
                    callback({ data: [] });
                }
            },
            columns: [
                { data: "no", width: "80px" },
                {
                    data: null,
                    width: "60px",
                    orderable: false,
                    className: "text-center",
                    title: `<input type="checkbox" id="checkAll" />`,
                    render: function (data, type, row) {
                        return `<input type="checkbox" id="chk_${row.id}" class="row-check" value="${row.id}" />`;
                    }
                },
                { data: "soNumber", width: "120px" },
                { data: "bapsType", width: "150px" },
                {
                    data: "startDateInvoice", width: "100px",
                    render: function (data) {
                        return Common.Format.ConvertJSONDate(data);
                    }
                },
                {
                    data: "invoiceAmountCustom", width: "200px",
                    render: function (data) {
                        return Common.Format.CommaSeparationUS(data);
                    }
                },
                {
                    data: "invoiceAmountCalculation", width: "200px",
                    render: function (data) {
                        return Common.Format.CommaSeparationUS(data);
                    }
                },
                { data: "createdBy", width: "150px" },
                {
                    data: "createdDate", width: "120px",
                    render: function (data) {
                        return Common.Format.ConvertJSONDate(data);
                    }
                },
                { data: "updatedBy", width: "150px" },
                {
                    data: "updatedDate", width: "120px",
                    render: function (data) {
                        return Common.Format.ConvertJSONDate(data);
                    }
                }
            ],
            drawCallback: function () {
                const api = this.api();

                $("#checkAll").prop("checked", false);

                $("#checkAll").off("change").on("change", function () {
                    $(".row-check").prop("checked", $(this).prop("checked"));
                });

                api.columns.adjust();
            }

        });
    },

    // Ambil semua data yang dicentang
    getSelectedRows: function () {
        const rows = [];
        $('#tblData tbody tr').each(function () {
            const checkbox = $(this).find('.row-check');
            if (checkbox.prop('checked')) {
                const rowData = Table.dataTable.row(this).data();
                rows.push(rowData);
            }
        });
        return rows;
    }
};

// fungsi approve dan reject
var Action = {
    Approve: async function () {
        const selectedRows = Table.getSelectedRows();
        if (selectedRows.length === 0)
            return Swal.fire({ icon: 'warning', title: 'No Selection', text: 'Please select at least one record to approve.' });

        const confirm = await Swal.fire({
            icon: 'question',
            title: 'Confirm Approval',
            html: `You are about to <b>approve</b> <u>${selectedRows.length}</u> records    . Proceed?`,
            showCancelButton: true,
            confirmButtonText: 'Yes, Approve'
        });

        if (confirm.isConfirmed) {
            try {
                const payload = {
                    Ids: selectedRows.map(x => x.id)
                };

                const spinner = Spinner.Create('#btnApprove');
                spinner.start();

                const response = await apiCall("NewBAPS", "/AdjustAmountApproval/AdjustAmountApprovalRequest/Approve", "POST", payload);
                Swal.fire({ icon: 'success', title: 'Approved', text: response.message || 'Data approved successfully.' });
                Table.dataTable.ajax.reload(null, false);
                spinner.stop();
            } catch (error) {
                Swal.fire({ icon: 'error', title: 'Error', text: error.message || 'Error approving data.' });
            }
        }
    },

    Reject: async function () {
        const selectedRows = Table.getSelectedRows();
        if (selectedRows.length === 0)
            return Swal.fire({ icon: 'warning', title: 'No Selection', text: 'Please select at least one record to reject.' });

        const { value: reason } = await Swal.fire({
            icon: 'warning',
            title: 'Reject Confirmation',
            showCancelButton: true,
            confirmButtonText: 'Reject'
        });

        if (reason) {
            try {
                const payload = {
                    Ids: selectedRows.map(x => x.id)
                };

                const spinner = Spinner.Create('#btnReject');
                spinner.start();

                const response = await apiCall("NewBAPS", "/AdjustAmountApproval/AdjustAmountApprovalRequest/Reject", "POST", payload);
                Swal.fire({ icon: 'success', title: 'Rejected', text: response.message || 'Data rejected successfully.' });
                Table.dataTable.ajax.reload(null, false);
                spinner.stop();
            } catch (error) {
                Swal.fire({ icon: 'error', title: 'Error', text: error.message || 'Error rejecting data.' });
            }
        }
    }
};

$(document).ready(function () {
    Control.Init();
});