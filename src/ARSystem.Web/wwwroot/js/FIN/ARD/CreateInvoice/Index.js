var RejectSO = {};
var DetailData = {};
var CreateInvoice = {};
CreateInvoice.DiscountAmount = 0;
CreateInvoice.PenaltyAmount = 0;
var totalInvoice = 0;
var dpp = 0;
var ppn = 0;
var pph = 0;
var dataList = [];
var masterPPH = [];
var FlaggingDiff = [];

$(function () {
    OnChange.Init();
    TableListSONumber.Init();
    TableSONumberSelected.Init();
    DatePicker.Init();
    DDL.Init();
    ButtonOnClick.Init();
    SmartWizard.Init();
});

var LoadData = {
    Form: function () {
        $("#txtTotalSONumber").val(CreateInvoice.TotalSONumber);
        $("#txtTotalAmount").val(formatNumber(CreateInvoice.TotalAmount));
        $("#txtDPP").val(formatNumber(dpp));
        LoadData.Calculate();

        $("#loadingOverlay").hide();
    },
    Calculate: function () {
        const isRoundDown = $('#cbxRoundDown').prop('checked');
        dpp = (CreateInvoice.TotalAmount - CreateInvoice.DiscountAmount) * (11 / 12);
        $("#txtDPP").val(formatNumber(dpp));

        const ppnRate = $('#cbxUsePPN').prop('checked')
            ? (CreateInvoice.PPNRate === null ? 12 : CreateInvoice.PPNRate)
            : 0;

        const pphRate = $('#cbxUsePPH').prop('checked') ? masterPPH.find(x => x.id === CreateInvoice.PPHID)?.pphValue : 0;

        ppn = ppnRate ? (ppnRate / 100) * dpp : 0;

        totalInvoice = CreateInvoice.TotalAmount - CreateInvoice.DiscountAmount + ppn - CreateInvoice.PenaltyAmount;

        pph = pphRate ? pphRate * totalInvoice : 0;

        totalInvoice = pph > 0 ? totalInvoice - pph : totalInvoice;
        totalInvoice = truncate2(totalInvoice);

        if (isRoundDown) {
            totalInvoice = Math.floor(totalInvoice);
            CreateInvoice.TotalInvoiceRounding = totalInvoice;
        }
        else {
            CreateInvoice.TotalInvoice = totalInvoice;
        }


        $("#txtPPN").val(formatNumber(ppn));
        $("#txtPPH").val(formatNumber(pph));
        $("#txtTotalInvoice").val(formatNumber(totalInvoice));

        CreateInvoice.IsRoundDown = isRoundDown;
        CreateInvoice.DPPAmount = dpp;
        CreateInvoice.PPNAmount = ppn;
        CreateInvoice.PPHAmount = pph;

        if (totalInvoice > 0) {
            let words = terbilang(totalInvoice).replace(/\s+/g, ' ').trim();
            $("#txtAmountInWords").val(words);
            CreateInvoice.AmountInWords = words;
        } else {
            $("#txtAmountInWords").val('');
            CreateInvoice.AmountInWords = '';
        }
    },
    ShowSONumberModal: function () {
        const tableSelected = $('#tblSONumberSelected').DataTable();
        const selectedData = tableSelected.rows().data().toArray();

        if (selectedData.length === 0) {
            Swal.fire({
                icon: "info",
                title: "No Data",
                text: "No SO Number selected."
            });
            return;
        }

        LoadData.PopulateSONumberModalTable(selectedData);

        $("#modalViewSONumbers").modal("show");
    },

    PopulateSONumberModalTable: function (data) {
        if ($.fn.DataTable.isDataTable('#tblViewSONumbers')) {
            $('#tblViewSONumbers').DataTable().destroy();
        }

        $('#tblViewSONumbers').DataTable({
            "scrollX": true,
            "autoWidth": false,
            "destroy": true,
            "processing": false,
            "serverSide": false,
            "paging": true,
            "filter": true,
            "data": data,
            "lengthMenu": [[10, 25, 50, 100], ['10', '25', '50', '100']],
            "language": {
                "emptyTable": "No data available."
            },
            buttons: [
                {
                    extend: 'copy',
                    className: 'ar-dt-button-copy',
                    exportOptions: { columns: ':visible:not(.no-export), .export-only' },
                    text: '<i class="bx bx-copy"></i> Copy',
                    titleAttr: 'Copy'
                },
                {
                    extend: 'excel',
                    text: '<i class="bx bx-file"></i> Excel',
                    titleAttr: 'Export to Excel',
                    className: 'ar-dt-button-excel',
                    filename: 'SO_Numbers_' + moment().format('YYYY-MM-DD_HHmmss'),
                    title: null,
                    exportOptions: {
                        columns: ':visible:not(.no-export), .export-only',
                        modifier: {
                            page: 'all'
                        },
                        format: {
                            body: function (data, row, column, node) {
                                if (typeof data === 'string' && data.includes('%')) {
                                    return '\u200C' + data;
                                }
                                return data;
                            }
                        }
                    },
                    customize: function (xlsx) {
                        const sheet = xlsx.xl.worksheets['sheet1.xml'];
                        $('row:first c', sheet).attr('s', '51');
                        $('row:not(:first) c', sheet).attr('s', '50');
                        const amountCols = ['K', 'L', 'M', 'Y', 'Z'];

                        amountCols.forEach(col => {
                            $(`row:not(:first) c[r^="${col}"]`, sheet).attr('s', '52');
                        });

                        const percentCols = ['O'];
                        percentCols.forEach(col => {
                            $(`row:not(:first) c[r^="${col}"]`, sheet).attr('s', '50');
                        });
                    }
                },
                {
                    extend: 'colvis',
                    className: 'ar-dt-button-columns',
                    text: '<i class="bx bx-columns"></i> Column',
                    titleAttr: 'Show / Hide Columns',
                    columns: ':not(.no-colvis)'
                }
            ],
            "columns": [
                { data: "soNumber", title: "SO Number" },
                { data: 'siteID', title: "Site ID" },
                {
                    data: 'siteName',
                    title: "Site Name",
                    render: function (data) {
                        return data ? data : "-";
                    }
                },
                {
                    data: 'siteIDCustomer',
                    title: "Site ID Customer",
                    render: function (data) {
                        return data ? data : "-";
                    }
                },
                { data: 'mstCompanyInvoiceID', title: "Company Invoice" },
                { data: 'mstCustomerInvoiceID', title: "Customer Invoice" },
                { data: 'product', title: "Product" },
                { data: 'bapsType', title: "BAPS Type" },
                {
                    data: "startDateInvoice",
                    render: data => data ? moment(data).format("DD-MMM-YYYY") : "-"
                },
                {
                    data: "endDateInvoice",
                    render: data => data ? moment(data).format("DD-MMM-YYYY") : "-"
                },
                {
                    data: 'baseLeasePrice',
                    title: "Base Lease Price",
                    render: function (data, type) {
                        if (type === 'export') {
                            return data != null ? parseFloat(data) : 0;
                        }
                        if (data == null) return "Rp 0.00";
                        return "Rp " + parseFloat(data)
                            .toLocaleString('en-US', { minimumFractionDigits: 2, maximumFractionDigits: 2 });
                    }
                },
                {
                    data: 'servicePrice',
                    render: function (data) {
                        if (data == null) return "Rp 0.00";

                        return "Rp " + parseFloat(data)
                            .toLocaleString('en-US', { minimumFractionDigits: 2, maximumFractionDigits: 2 });
                    }
                },
                {
                    data: 'amount',
                    title: "Total Amount",
                    render: function (data) {
                        if (data == null) return "Rp 0.00";

                        return "Rp " + parseFloat(data)
                            .toLocaleString('en-US', { minimumFractionDigits: 2, maximumFractionDigits: 2 });
                    }
                },
                {
                    data: 'invoiceType',
                    render: function (data) {
                        return data ? data : "-";
                    }
                },
                {
                    data: 'pphType',
                    render: function (data) {
                        return data ? data : "-";
                    }
                },
                {
                    data: 'isLossPPN',
                    render: function (data) {
                        if (data === true) return "NO";
                        if (data === false) return "CLAIM";
                        return "-";
                    }
                },
                {
                    data: 'companyID',
                    title: "Company ID",
                    visible: false,
                    className: 'export-only no-colvis',
                    render: function (data) {
                        return data ? data : "-";
                    }
                },
                {
                    data: 'customerID',
                    title: "Customer ID",
                    visible: false,
                    className: 'export-only no-colvis',
                    render: function (data) {
                        return data ? data : "-";
                    }
                },
                {
                    data: 'bapsNumber',
                    title: "BAPS Number",
                    visible: false,
                    className: 'export-only no-colvis',
                    render: function (data) {
                        return data ? data : "-";
                    }
                },
                {
                    data: 'invoiceTermType',
                    title: "Invoice Term Type",
                    visible: false,
                    className: 'export-only no-colvis',
                    render: function (data) {
                        return data ? data : "-";
                    }
                },
                {
                    data: 'startLeaseDate',
                    title: "Start Lease Date",
                    visible: false,
                    className: 'export-only no-colvis',
                    render: data => data ? moment(data).format("DD-MMM-YYYY") : "-"
                },
                {
                    data: 'endLeaseDate',
                    title: "End Lease Date",
                    visible: false,
                    className: 'export-only no-colvis',
                    render: data => data ? moment(data).format("DD-MMM-YYYY") : "-"
                },
                {
                    data: 'baseLeaseCurrency',
                    title: "Base Lease Currency",
                    visible: false,
                    className: 'export-only no-colvis',
                    render: function (data) {
                        return data ? data : "-";
                    }
                },
                {
                    data: 'serviceCurrency',
                    title: "Service Currency",
                    visible: false,
                    className: 'export-only no-colvis',
                    render: function (data) {
                        return data ? data : "-";
                    }
                },
                {
                    data: 'ppnAmount',
                    title: "PPN Amount",
                    visible: false,
                    className: 'export-only no-colvis',
                    render: function (data) {
                        if (data == null) return "Rp 0.00";

                        return "Rp " + parseFloat(data)
                            .toLocaleString('en-US', { minimumFractionDigits: 2, maximumFractionDigits: 2 });
                    }
                },
                {
                    data: 'lossPPNAmount',
                    title: "Loss PPN Amount",
                    visible: false,
                    className: 'export-only no-colvis',
                    render: function (data) {
                        if (data == null) return "Rp 0.00";

                        return "Rp " + parseFloat(data)
                            .toLocaleString('en-US', { minimumFractionDigits: 2, maximumFractionDigits: 2 });
                    }
                },
                {
                    data: 'lengthFO',
                    title: "Length FO (m)",
                    visible: false,
                    className: 'export-only no-colvis',
                    render: function (data) {
                        return data ? data : "-";
                    }
                },
                {
                    data: 'poNumber',
                    title: "PO Number",
                    visible: false,
                    className: 'export-only no-colvis',
                    render: function (data) {
                        return data ? data : "-";
                    }
                }
            ],
            "columnDefs": [
                { targets: '.no-export', orderable: false, className: 'dt-center' },
                { targets: '.export-only', visible: false, searchable: false },
                { targets: '_all', className: 'dt-center' }
            ],
            "dom": "<'row'<'col-md-6 col-sm-12'l><'col-md-6 col-sm-12 text-end'<'d-flex flex-column align-items-end'<'dt-buttons-wrap mb-2'B><f>>>>" +
                "r<'table-scrollable't>" +
                "<'row'<'col-md-5 col-sm-12'i><'col-md-7 col-sm-12 text-end'p>>",
        });
    }
}

var ButtonOnClick = {
    Init: function () {
        ButtonOnClick.Add();
        ButtonOnClick.Remove();
        ButtonOnClick.Detail();
        ButtonOnClick.UpdateAmount();
        ButtonOnClick.Form();
    },
    Add: function () {
        $("#tblListSONumber tbody").on("click", ".btnAdd", function () {
            const table = $("#tblListSONumber").DataTable();
            const rowData = table.row($(this).closest("tr")).data();

            handleAddSO(rowData);
        });

        $("#btnAddAllSO").on("click", function () {
            const table = $("#tblListSONumber").DataTable();

            const data = table.rows({ filter: 'applied' }).data().toArray();

            if (!data.length) {
                alert("No data to add.");
                return;
            }

            data.forEach(row => handleAddSO(row));
        });
    },
    Remove: function () {
        $("#tblSONumberSelected tbody").on("click", ".btnRemove", function () {
            var table = $("#tblSONumberSelected").DataTable();
            const row = table.row($(this).closest("tr"));
            const rowData = row.data();

            if (!rowData) return;

            TableListSONumber.table.row.add(rowData).draw(false);

            row.remove().draw(false);
            checkPPNPPHDifferences();
        });
        $("#btnRemoveAllSO").on("click", function () {
            const table = $("#tblSONumberSelected").DataTable();

            const data = table.rows({ filter: 'applied' }).data().toArray();

            if (!data.length) {
                alert("No data to remove.");
                return;
            }

            data.forEach(row => handleRemoveSO(row));
        });
    },
    Detail: function () {
        $("#modalDetailSONumber").on('hidden.bs.modal', function () {
            $('#cbxNeedRounding').prop('checked', false).trigger('change');
        });
        $('#tblSONumberSelected tbody').off("click", ".btnDetail").on("click", ".btnDetail", async function () {
            const table = $("#tblSONumberSelected").DataTable();
            const data = table.row($(this).closest("tr")).data();
            DetailData = data;
            $("#dSONumber").text(data.soNumber);
            $("#dSiteID").text(data.siteID);
            $("#dSiteName").text(data.siteName);
            $("#dSiteCustomer").text(data.siteIDCustomer);
            $("#dCompanyInvoice").text(data.companyID);
            $("#dCustomerInvoice").text(data.customerID);
            $("#dStartLease").text(data.startLeaseDate ? moment(data.startLeaseDate).format("YYYY-MM-DD") : "-");
            $("#dEndLease").text(data.endLeaseDate ? moment(data.endLeaseDate).format("YYYY-MM-DD") : "-");
            $("#dStartInvoice").text(data.startDateInvoice ? moment(data.startDateInvoice).format("YYYY-MM-DD") : "-");
            $("#dEndInvoice").text(data.endDateInvoice ? moment(data.endDateInvoice).format("YYYY-MM-DD") : "-");
            $("#dInvoiceTerm").text(data.invoiceTermType);
            $("#dCurrency").text(data.currency);

            $("#dMasterPrice").text(formatNumber(data.basicPrice));
            $("#dOverdaya").text(formatNumber(data.overdayaPrice));
            $("#dOverblast").text(formatNumber(data.overblastPrice));
            $("#dRental").text(formatNumber(data.rentalPrice));
            $("#dService").text(formatNumber(data.servicePrice));
            $("#dInflasi").text(formatNumber(data.inflasiPrice));
            $("#dDiscount").text(formatNumber(data.discountPrice));
            $("#dPenalty").text(formatNumber(data.penaltyPrice));
            $("#dAmount").text(formatNumber(data.amount));

            $("#modalDetailSONumber").modal("show");
        });
    },
    UpdateAmount: function () {
        $("#btnUpdateAmount").on("click", async function () {
            const confirmResult = await Swal.fire({
                title: "Are you sure want to update?",
                text: "You will not be able to undo this process",
                icon: "warning",
                showCancelButton: true,
                cancelButtonText: "Cancel",
                confirmButtonText: "Yes",
                customClass: {
                    confirmButton: 'swal-btn-primary',
                    cancelButton: 'swal-btn-light'
                },
                reverseButtons: true
            });
            if (!confirmResult.isConfirmed) return;

            await Swal.fire({
                icon: "success",
                title: "Updated successfully",
                text: "Amount updated successfully for SO Number (" + DetailData.soNumber + ")",
                showConfirmButton: true
            });

            const newAmount = parseFormattedNumber($('#txtAmountRounding').val());
            DetailData.amount = newAmount;

            const table = $("#tblSONumberSelected").DataTable();
            table.rows().every(function () {
                const data = this.data();
                if (data.id === DetailData.id) {
                    data.amount = newAmount;
                    this.invalidate();
                    return false;
                }
            });

            table.draw(false);

            $("#dAmount").text(formatNumber(newAmount));

            $("#modalDetailSONumber").modal("hide");

        });
    },
    Form: function () {
        $("#btnTotalSONumber").off("click").on("click", function (e) {
            LoadData.ShowSONumberModal();
        });
        $("#txtDiscount, #btnDiscount").on("click", function () {
            $("#modalDiscount").modal("show");
            DDL.DiscountPIC();
        });

        $("#btnSaveDiscount").on("click", function () {
            const amount = $("#txtDiscountAmount").data("discount-value");
            const pic = $("#ddlDiscountPIC").val();
            const pica = $("#txtDiscountPICA").val();

            if (!amount || amount == 0 || !pic || !pica) {
                Swal.fire({
                    icon: "warning",
                    title: "Field Mandatory",
                    text: "Please fill all required fields."
                });
                return;
            }

            CreateInvoice.DiscountAmount = amount;
            CreateInvoice.DiscountPIC = pic;
            CreateInvoice.DiscountPICA = pica;

            $("#txtDiscount").val(formatNumber(amount));

            LoadData.Calculate();

            $("#modalDiscount").modal("hide");
        });

        $("#txtPenalty, #btnPenalty").on("click", function () {
            $("#modalPenalty").modal("show");
            DDL.PenaltyPIC();
        });

        $("#btnSavePenalty").on("click", function () {
            const amount = $("#txtPenaltyAmount").data("penalty-value");
            const pic = $("#ddlPenaltyPIC").val();
            const pica = $("#txtPenaltyPICA").val();

            if (!amount || !pic || !pica) {
                Swal.fire({
                    icon: "warning",
                    title: "Field Mandatory",
                    text: "Please fill all required fields."
                });
                return;
            }

            CreateInvoice.PenaltyAmount = amount;
            CreateInvoice.PenaltyPIC = pic;
            CreateInvoice.PenaltyPICA = pica;

            $("#txtPenalty").val(formatNumber(amount));

            LoadData.Calculate();

            $("#modalPenalty").modal("hide");
        });
    }
}

var DatePicker = {
    Init: function () {
        DatePicker.FilterInvoiceDate();
        DatePicker.InvoiceDate();
    },
    FilterInvoiceDate: function () {
        const $start = $("#fInvoicePeriodStartDate");
        const $end = $("#fInvoicePeriodEndDate");

        $start.datepicker({
            format: "dd-M-yyyy",
            autoclose: true
        });

        $end.datepicker({
            format: "dd-M-yyyy",
            autoclose: true
        }).prop("disabled", true);

        $start.on("changeDate", function (e) {
            const startDate = e.date;

            $end.prop("disabled", false);

            $end.datepicker("setStartDate", startDate);

            const endDate = $end.datepicker("getDate");
            if (endDate && endDate < startDate) {
                $end.datepicker("clearDates");
            }
        });
    },
    InvoiceDate: async function () {
        $("#txtInvoiceDate").datepicker({
            format: "dd-M-yyyy",
            autoclose: true
        });
        $("#txtInvoiceDate").datepicker('setDate', new Date());
        $("#calendarIcon").on('click', function () {
            $("#txtInvoiceDate").datepicker('show');
        });
    }
};

var OnChange = {
    Init: function () {
        OnChange.Reject();
        OnChange.NeedRounding();
        OnChange.DiscountAmount();
        OnChange.PenaltyAmount();
        OnChange.PPN();
        OnChange.PPH();
        OnChange.UseRoundDown();
        OnChange.ChangePPN();
        OnChange.UsePPN();
        OnChange.UsePPH();
    },
    NeedRounding: function () {
        $('#modalDetailSONumber').on('change', '#cbxNeedRounding', function () {
            const isNeedRounding = this.checked;

            if (isNeedRounding) {
                let amount = Number(
                    String(DetailData.amount).replace(/[^\d.]/g, '')
                ) || 0;

                amount = Math.floor(amount);

                $('#dAmountRounding').show();
                $("#btnUpdateAmount").show();
                $('#txtAmountRounding').val(formatNumber(amount));
            } else {
                $('#dAmountRounding').attr('style', 'display: none !important');
                $("#btnUpdateAmount").hide();
                $('#txtAmountRounding').val('');
            }
        });
    },
    Reject: function () {
        $('#ddlRejectType').on('change', function () {
            const selectedId = $(this).val();

            if (!selectedId) {
                $('#txtEmailRecipient').val('');
                $('#txtEmailCC').val('');

                $("#ddlCategory").empty();
                $("#ddlCategory").append("<option value=''>Select Category</option>");
                if ($("#ddlCategory").hasClass("select2-hidden-accessible")) {
                    $("#ddlCategory").select2('destroy');
                }
                $("#ddlCategory").select2({ placeholder: "Select Category" });
                return;
            }

            const selectedRejectType = RejectSO.rejectTypeData.find(item => item.id == selectedId);

            if (selectedRejectType) {
                $('#txtEmailRecipient').val(selectedRejectType.recipient || '');
                $('#txtEmailCC').val(selectedRejectType.cc || '');

                const filteredCategories = RejectSO.categoryData.filter(
                    cat => cat.mstPICATypeID == selectedId
                );

                $("#ddlCategory").empty();
                $("#ddlCategory").append("<option value=''>Select Category</option>");
                filteredCategories.forEach(({ id, description }) => {
                    $("#ddlCategory").append(`<option value="${id}">${description}</option>`);
                });

                if ($("#ddlCategory").hasClass("select2-hidden-accessible")) {
                    $("#ddlCategory").select2('destroy');
                }
                $("#ddlCategory").select2({ placeholder: "Select Category" });
            }
        });
    },
    DiscountAmount: function () {
        $('#modalDiscount').on('input', '#txtDiscountAmount', function () {
            let value = $(this).val().replace(/[^\d]/g, '');
            $(this).val(value);
            $(this).data('discount-value', value);
        });

        $('#modalDiscount').on('blur', '#txtDiscountAmount', function () {
            let value = $(this).val().replace(/[^\d]/g, '');

            if (value) {
                let number = parseInt(value);
                let formatted = new Intl.NumberFormat('en-US', {
                    minimumFractionDigits: 2,
                    maximumFractionDigits: 2
                }).format(number);

                $(this).val(formatted);
                $(this).data('discount-value', value);
            } else {
                $(this).val('');
                $(this).data('discount-value', '');
            }
        });

        $('#modalDiscount').on('focus', '#txtDiscountAmount', function () {
            let discountValue = $(this).data('discount-value') || '';
            $(this).val(discountValue);
        });
    },
    PenaltyAmount: function () {
        $('#modalPenalty').on('input', '#txtPenaltyAmount', function () {
            let value = $(this).val().replace(/[^\d]/g, '');
            $(this).val(value);
            $(this).data('penalty-value', value);
        });

        $('#modalPenalty').on('blur', '#txtPenaltyAmount', function () {
            let value = $(this).val().replace(/[^\d]/g, '');

            if (value) {
                let number = parseInt(value);
                let formatted = new Intl.NumberFormat('en-US', {
                    minimumFractionDigits: 2,
                    maximumFractionDigits: 2
                }).format(number);

                $(this).val(formatted);
                $(this).data('penalty-value', value);
            } else {
                $(this).val('');
                $(this).data('penalty-value', '');
            }
        });

        $('#modalPenalty').on('focus', '#txtPenaltyAmount', function () {
            let penaltyValue = $(this).data('penalty-value') || '';
            $(this).val(penaltyValue);
        });
    },
    UseRoundDown: function () {
        $("#cbxRoundDown").on("change", function () {
            LoadData.Calculate();
        });
    },
    PPN: function () {
        $("#ddlUsePPN").on('change', function () {
            ValidateBtnNext2();
            LoadData.Calculate();
        });
    },
    PPH: function () {
        $("#ddlUsePPH").on('change', function () {
            ValidateBtnNext2();
            LoadData.Calculate();
        });
    },
    ChangePPN: function () {
        $("#cbxChangePPN").on("change", function () {
            checkPPNPPHDifferences();
            if ($(this).is(":checked")) {
                $("#pnlPPN").removeClass("d-none");
            } else {
                $("#pnlPPN").addClass("d-none");

                $("#ddlUsePPN").val('').trigger('change');
                $("#ddlUsePPH").val('').trigger('change');
                DDL.PPNType();
            }
            checkPPNPPHDifferences();
            ValidateBtnNext2();
            $('#smartwizard').smartWizard('fixHeight');
        });
        $("#cbxChangePPN").trigger("change");
    },
    UsePPN: function () {
        $("#cbxUsePPN").on("change", function () {
            LoadData.Calculate();
        })
    },
    UsePPH: function () {
        $("#cbxUsePPH").on("change", function () {
            LoadData.Calculate();
        })
    }
}

var DDL = {
    Init: async function () {
        await DDL.Company();
        await DDL.Customer();
        await DDL.ProductType();
        await DDL.BAPSType();
        await DDL.InvoiceTermType();
        await DDL.Currency();
        await DDL.RejectType();
        await DDL.Category();
        await DDL.PPNType();
        await DDL.PPHType();
        await DDL.IsLossPPN();
        await DDL.Signature();
        $('#smartwizard').smartWizard('fixHeight');
    },
    Company: async function () {
        try {
            const apiResponse = await API.GetCompanyList();
            $("#fCompanyInvoice").empty().append("<option></option>");
            apiResponse.data.forEach(({ companyAlias, companyName }) => {
                $("#fCompanyInvoice").append(`<option value="${companyAlias}">${companyName}</option>`);
            });
            $("#fCompanyInvoice").select2({ placeholder: "Select Company Invoice" });
        } catch (e) { }
    },
    Customer: async function () {
        try {
            const apiResponse = await API.GetCustomerList();
            $("#fCustomerInvoice").empty().append("<option></option>");
            apiResponse.data.forEach(({ customerID, customerName }) => {
                $("#fCustomerInvoice").append(`<option value="${customerID}">${customerID} - ${customerName}</option>`);
            });
            $("#fCustomerInvoice").select2({ placeholder: "Select Customer Invoice" });
        } catch (e) { }
    },
    ProductType: async function () {
        try {
            const apiResponse = await API.GetProductTypeList();
            $("#fProductType").empty().append("<option></option>");
            apiResponse.data.forEach(({ productID, product }) => {
                $("#fProductType").append(`<option value="${productID}">${product}</option>`);
            });
            $("#fProductType").select2({ placeholder: "Select Product Type" });
        } catch (e) { }
    },
    BAPSType: async function () {
        try {
            const apiResponse = await API.GetBAPSTypeList();
            $("#fBAPSType").empty().append("<option></option>");
            apiResponse.data.forEach(({ id, bapsType }) => {
                $("#fBAPSType").append(`<option value="${id}">${bapsType}</option>`);
            });
            $("#fBAPSType").select2({ placeholder: "Select BAPS Type" });
        } catch (e) { }
    },
    InvoiceTermType: async function () {
        try {
            const apiResponse = await API.GetInvoiceTermTypeList();
            $("#fInvoiceTermType").empty().append("<option></option>");
            apiResponse.data.forEach(({ id, description }) => {
                $("#fInvoiceTermType").append(`<option value="${id}">${description}</option>`);
            });
            $("#fInvoiceTermType").select2({ placeholder: "Select Term Type" });
        } catch (e) { }
    },
    Currency: async function () {
        try {
            const apiResponse = await API.GetCurrencyList();
            $("#fCurrency").empty().append("<option></option>");
            apiResponse.data.forEach(({ id, currencyCode }) => {
                $("#fCurrency").append(`<option value="${id}">${currencyCode}</option>`);
            });
            $("#fCurrency").select2({ placeholder: "Select Currency" });
        } catch (e) { }
    },
    RejectType: async function () {
        try {
            const apiResponse = await API.GetRejectTypeList();
            RejectSO.rejectTypeData = apiResponse.data;
            $("#ddlRejectType").empty().append("<option></option>");
            apiResponse.data.filter(x => x.id >= 3 && x.id <= 7).forEach(({ id, description }) => {
                $("#ddlRejectType").append(`<option value="${id}">${description}</option>`);
            });
            $("#ddlRejectType").select2({ placeholder: "Select Reject Type" });
        } catch (e) { }
    },
    Category: async function () {
        try {
            const apiResponse = await API.GetCategoryList();
            RejectSO.categoryData = apiResponse.data;
            $("#ddlCategory").empty().append("<option></option>");
            apiResponse.data.forEach(({ id, description }) => {
                $("#ddlCategory").append(`<option value="${id}">${description}</option>`);
            });
            $("#ddlCategory").select2({ placeholder: "Select Category" });
        } catch (e) { }
    },
    PPNType: async function () {
        try {
            const apiResponse = await API.GetPPNTypeList();
            $("#ddlUsePPN").empty().append("<option></option>");
            apiResponse.data.filter(x => x.modul == "Create Invoice").forEach(({ id, ppnType, ppnValue }) => {
                $("#ddlUsePPN").append(`<option value="${ppnValue}" data-id="${id}">${ppnType}</option>`);
            });
            $("#ddlUsePPN").select2({ placeholder: "Select PPN Type" });
            const defaultOption = $('#ddlUsePPN option[data-id="1"]');
            if (defaultOption.length) {
                $("#ddlUsePPN").val(defaultOption.val()).trigger('change');
            }
        } catch (e) { }
    },
    PPHType: async function () {
        try {
            const apiResponse = await API.GetPPHTypeList();
            masterPPH = apiResponse.data;
            $("#ddlUsePPH").empty().append("<option></option>");
            apiResponse.data.filter(x => x.modul == "Create Invoice").forEach(({ id, pphType, pphValue }) => {
                $("#ddlUsePPH").append(`<option value="${pphValue}" data-id="${id}">${pphType}</option>`);
            });
            $("#ddlUsePPH").select2({ placeholder: "Select PPH Type" });

            $("#fPPHType").empty().append("<option></option>");
            apiResponse.data.filter(x => x.modul != "Create Invoice").forEach(({ id, pphType, pphValue }) => {
                $("#fPPHType").append(`<option value="${id}">${pphType}</option>`);
            });
            $("#fPPHType").select2({ placeholder: "Select PPH Type" });
        } catch (e) { }
    },
    IsLossPPN: async function () {
        $("#fLossPPNStatus").empty()
            .append("<option></option>")
            .append('<option value="true">CLAIM</option>')
            .append('<option value="false">NO</option>');

        $("#fLossPPNStatus").select2({ placeholder: "Select Status" });
    },
    DiscountPIC: async function () {
        try {
            const apiResponse = await API.GetPICList();
            $("#ddlDiscountPIC").empty().append("<option></option>");
            apiResponse.data.forEach(({ id, pic }) => {
                $("#ddlDiscountPIC").append(`<option value="${id}">${pic}</option>`);
            });
            $("#ddlDiscountPIC").select2({ placeholder: "Select PIC", dropdownParent: $("#modalDiscount") });
        } catch (e) { }
    },
    PenaltyPIC: async function () {
        try {
            const apiResponse = await API.GetPICList();
            $("#ddlPenaltyPIC").empty().append("<option></option>");
            apiResponse.data.forEach(({ id, pic }) => {
                $("#ddlPenaltyPIC").append(`<option value="${id}">${pic}</option>`);
            });
            $("#ddlPenaltyPIC").select2({ placeholder: "Select PIC", dropdownParent: $("#modalPenalty") });
        } catch (e) { }
    },
    RegionalCustomer: async function () {
        try {
            const apiResponse = await API.GetCustomerRegionalList();
            $("#ddlRegionalCustomer").empty().append("<option></option>");
            apiResponse.data.forEach(({ customerRegion }) => {
                $("#ddlRegionalCustomer").append(`<option value="${customerRegion}">${customerRegion}</option>`);
            });
            $("#ddlRegionalCustomer").select2({ placeholder: "Select Regional" });
        } catch (e) { }
    },
    AccountNumber: async function () {
        try {
            const apiResponse = await API.GetAccountNumberList();
            $("#ddlAccountNumber").empty().append("<option></option>");
            apiResponse.data.forEach(({ bankGroupID, accountNumber }, index) => {
                $("#ddlAccountNumber").append(`<option value="${accountNumber}">${bankGroupID} - ${accountNumber}</option>`);
                if (index === 0) {
                    $("#ddlAccountNumber").val(accountNumber);
                }
            });
            $("#ddlAccountNumber").select2({ placeholder: "Select Bank Account" });
        } catch (e) { }
    },
    Signature: async function () {
        try {
            const apiResponse = await API.GetSignatureUserList();
            $("#ddlSignature").empty().append("<option></option>");

            let defaultUserID = null;

            apiResponse.data.forEach(({ userID, name, positionCode }) => {
                $("#ddlSignature").append(`<option value="${userID}">${name}</option>`);
                if (positionCode === "PC3088") {
                    defaultUserID = userID;
                }
            });
            $("#ddlSignature").select2({ placeholder: "Select Bank Account" });

            if (defaultUserID) {
                $("#ddlSignature").val(defaultUserID).trigger('change');
            }
        } catch (e) { }
    }
}

var API = {
    GetCompanyList: async function () {
        try {
            const response = await apiCall("TBIGSYSDB01_TBGARSystem", "/mstCompany/GetCompanyList");
            return response;
        } catch (error) {
            throw error.cause.errors[0];
        }
    },
    GetCustomerList: async function () {
        try {
            const response = await apiCall("TBIGSYSDB01_TBiGSys", "/mstCustomer/GetSimple?isTelco=true");
            return response;
        } catch (error) {
            throw error.cause.errors[0];
        }
    },
    GetProductTypeList: async function () {
        try {
            const response = await apiCall("TBIGSYSDB01_TBiGSys", "/mstProduct");
            return response;
        } catch (error) {
            throw error.cause.errors[0];
        }
    },
    GetBAPSTypeList: async function () {
        try {
            const response = await apiCall("TBIGSYSDB01_TBGARSystem", "/mstBAPSType");
            return response;
        } catch (error) {
            throw error.cause.errors[0];
        }
    },
    GetInvoiceTermTypeList: async function () {
        try {
            const response = await apiCall("TBIGSYSDB01_TBGARSystem", "/mstInvoiceTermType");
            return response;
        } catch (error) {
            throw error.cause.errors[0];
        }
    },
    GetCurrencyList: async function () {
        try {
            const response = await apiCall("TBIGSYSDB01_TBiGSys", "/mstCurrency");
            return response;
        } catch (error) {
            throw error.cause.errors[0];
        }
    },
    GetRejectTypeList: async function () {
        try {
            const response = await apiCall("TBIGSYSDB01_TBGARSystem", "/mstPICAType");
            return response;
        } catch (error) {
            throw error.cause.errors[0];
        }
    },
    GetCategoryList: async function () {
        try {
            const response = await apiCall("TBIGSYSDB01_TBGARSystem", "/mstPICADetail");
            return response;
        } catch (error) {
            throw error.cause.errors[0];
        }
    },
    GetPPNTypeList: async function () {
        try {
            const response = await apiCall("TBIGSYSDB01_TBGARSystem", "/mstPPN");
            return response;
        } catch (error) {
            throw error.cause.errors[0];
        }
    },
    GetPPHTypeList: async function () {
        try {
            const response = await apiCall("TBIGSYSDB01_TBGARSystem", "/mstPPH");
            return response;
        } catch (error) {
            throw error.cause.errors[0];
        }
    },
    GetGridListSONumber: async function () {
        try {
            var params = {
                mstCompanyInvoiceID: $("#fCompanyInvoice").val(),
                mstCustomerInvoiceID: $("#fCustomerInvoice").val(),
                Product: $("#fProductType option:selected").text(),
                BapsType: $("#fBAPSType option:selected").text(),
                StartDateInvoice: $("#fInvoicePeriodStartDate").val(),
                EndDateInvoice: $("#fInvoicePeriodEndDate").val(),
                InvoiceTermType: $("#fInvoiceTermType option:selected").text(),
                Currency: $("#fCurrency option:selected").text(),
                PPHType: $("#fPPHType option:selected").text(),
                IsLossPPN: $("#fLossPPNStatus").val() || null,
                BAPSNumber: $("#fBAPSNumber").val(),
                PONumber: $("#fPONumber").val()
            };
            const response = await apiCall("ARD", "/CreateInvoice/Grid", "POST", params);
            return response;
        } catch (error) {
            Common.Alert.Error(error.cause.errors[0] || error);
        }
    },
    GetPICList: async function () {
        try {
            const response = await apiCall("TBIGSYSDB01_TBGARSystem", "/mstInvoicePIC");
            return response;
        } catch (error) {
            throw error.cause.errors[0];
        }
    },
    GetCustomerRegionalList: async function () {
        try {
            const response = await apiCall("TBIGSYSDB01_TBGARSystem", `/mstCustomerRegional/GetCustomerRegional?customerInvoice=${CreateInvoice.CustomerInvoiceID}`);
            return response;
        } catch (error) {
            throw error.cause.errors[0];
        }
    },
    GetAccountNumberList: async function () {
        try {
            const response = await apiCall("TBIGSYSDB01_TBGARSystem", `/mstPaymentBank/GetPaymentBank?companyInvoice=${CreateInvoice.CompanyInvoiceID}`);
            return response;
        } catch (error) {
            throw error.cause.errors[0];
        }
    },
    GetSignatureUserList: async function () {
        try {
            const response = await apiCall("TBIGSYSDB01_TBGARSystem", "/vwSignatureUser/GetSignatureUser");
            return response;
        } catch (error) {
            throw error.cause.errors[0];
        }
    },
    Submit: async function (data) {
        try {
            const response = await apiCall("ARD", "/CreateInvoice/Submit", "POST", data);
            return response;
        } catch (error) {
            throw error.cause.errors[0];
        }
    },
}

var SmartWizard = {
    Init: function () {
        $('#smartwizard').smartWizard({
            selected: 0,
            theme: 'dots',
            justified: true,
            autoAdjustHeight: true,
            toolbar: {
                position: 'none'
            },
            transition: {
                animation: 'slideHorizontal',
            },
            keyboard: {
                keyNavigation: false
            }
        }).on('leaveStep', function (e, anchorObject, stepIndex, stepDirection) {
            let isValid = true;
            const currentStep = '#step-' + (stepIndex + 1);

            if (stepDirection === "forward") {
                if (stepIndex === 0) {
                    isValid = $(currentStep + ' :input').valid();
                } else if (stepIndex === 1) {
                    isValid = $(currentStep + ' :input').valid();
                } else if (stepIndex === 2) {
                    isValid = $(currentStep + ' :input').valid();
                } else {

                }
            }

            if (!isValid) {
                e.preventDefault();
                return false;
            }

            return true;
        });
        $('#smartwizard').smartWizard('reset');
        SmartWizard.Step1.Init();
        SmartWizard.Step2.Init();
        SmartWizard.Step3.Init();
    },
    Step1: {
        Init: function () {
            $("#btnNext1").off('click').on('click', function () {
                const fields = [
                    { input: '#fCompanyInvoice', error: '#companyInvoiceError' },
                    { input: '#fCustomerInvoice', error: '#customerInvoiceError' },
                    { input: '#fProductType', error: '#productTypeError' },
                    { input: '#fBAPSType', error: '#bapsTypeError' },
                    { input: '#fInvoiceTermType', error: '#invoiceTermTypeError' }
                ];

                fields.forEach(({ input, error }) => {
                    $(input).on('change', function () {
                        const value = input.includes('txt') ? $(this).val().trim() : $(this).val();
                        $(error).toggleClass('d-none', !!value);
                        $('#smartwizard').smartWizard('fixHeight');
                    });
                });

                fields.forEach(({ input, error }) => {
                    const value = input.includes('txt') ? $(input).val().trim() : $(input).val();
                    $(error).toggleClass('d-none', !!value);
                });

                const isValid = fields.every(({ input, error }) => {
                    const value = input.includes('txt') ? $(input).val().trim() : $(input).val();
                    $(error).toggleClass('d-none', !!value);
                    return !!value;
                });

                if (!isValid) {
                    $('#smartwizard').smartWizard('fixHeight');
                    return;
                }

                $('#smartwizard').smartWizard('next');
                $("#loadingOverlay").show();
                CreateInvoice.CompanyInvoiceID = $("#fCompanyInvoice").val();
                CreateInvoice.CustomerInvoiceID = $("#fCustomerInvoice").val();
                CreateInvoice.mstInvoiceTermTypeID = $("#fInvoiceTermType").val();
                CreateInvoice.BAPSType = $("#fBAPSType").val();
                TableListSONumber.Load();
                TableSONumberSelected.Init();
            });
            $("#btnReset").off("click").on("click", function () {
                $("[id^='f']").each(function () {
                    if ($(this).is('select')) {
                        $(this).val('').trigger('change');
                    } else if ($(this).is(':checkbox') || $(this).is(':radio')) {
                        $(this).prop("checked", false);
                    } else if ($(this).is('input')) {
                        $(this).val("");
                    }
                });
                $("[id$='Error']").addClass('d-none');
                $('#smartwizard').smartWizard('fixHeight');
            })
        }
    },
    Step2: {
        Init: function () {
            $("#btnNext2").off('click').on('click', function () {
                const tableSelected = $('#tblSONumberSelected').DataTable();
                const allData = tableSelected.rows().data().toArray();

                const currency = [...new Set(allData.map(row => row.currency))];
                CreateInvoice.Currency = currency[0];
                CreateInvoice.TotalSONumber = tableSelected.rows().count();
                CreateInvoice.TotalAmount = tableSelected.rows().data().toArray().reduce((sum, row) => {
                    return sum + (parseFloat(row.amount) || 0);
                }, 0);

                if (CreateInvoice.TotalSONumber === 0) {
                    Swal.fire({
                        icon: "warning",
                        title: "Invalid",
                        text: `Choose minimum 1 SONumber.`
                    });
                    return;
                }
                DDL.RegionalCustomer();
                DDL.AccountNumber();

                CreateInvoice.Decision = $('input[name="decisionBy"]:checked').val();
                if (CreateInvoice.Decision === "Confirm") {
                    $("#pnlConfirm").show();
                    $("#pnlReject").hide();
                }
                else {
                    $("#pnlReject").show();
                    $("#pnlConfirm").hide();
                }
                if ($("#ddlUsePPN").val()) {
                    CreateInvoice.PPNRate = $("#ddlUsePPN").val() * 100;
                }
                if ($("#ddlUsePPH").val()) {
                    CreateInvoice.PPHID = $("#ddlUsePPH option:selected").data("id");
                }
                $('#smartwizard').smartWizard('next');
                $("#loadingOverlay").show();
                LoadData.Form();
            });
            $("#btnBack2").off("click").on("click", function () {
                $('#smartwizard').smartWizard('prev');
                $("#pnlPPN").addClass("d-none");
                $("#warningBox").addClass("d-none");
                $("#ddlUsePPN").val('').trigger('change');
                $("#ddlUsePPH").val('').trigger('change');
                $("#cbxChangePPN").prop("checked", false);
                $("#btnNext2").prop("disabled", false);
            });
        }
    },
    Step3: {
        Init: function () {
            $("#btnSubmit").off("click").on("click", async function () {
                if (CreateInvoice.Decision === "Reject") {
                    const fields = [
                        { input: '#ddlRejectType', error: '#rejectTypeError' },
                        { input: '#ddlCategory', error: '#categoryError' },
                        { input: '#txtRemarks', error: '#remarksError' }
                    ];

                    fields.forEach(({ input, error }) => {
                        $(input).on('change', function () {
                            const value = input.includes('txt') ? $(this).val().trim() : $(this).val();
                            $(error).toggleClass('d-none', !!value);
                            $('#smartwizard').smartWizard('fixHeight');
                        });
                    });

                    fields.forEach(({ input, error }) => {
                        const value = input.includes('txt') ? $(input).val().trim() : $(input).val();
                        $(error).toggleClass('d-none', !!value);
                    });

                    const isValid = fields.every(({ input, error }) => {
                        const value = input.includes('txt') ? $(input).val().trim() : $(input).val();
                        $(error).toggleClass('d-none', !!value);
                        return !!value;
                    });

                    if (!isValid) {
                        $('#smartwizard').smartWizard('fixHeight');
                        return;
                    }

                    CreateInvoice.RejectType = $("#ddlRejectType").val();
                    CreateInvoice.RejectTypeText = $("#ddlRejectType option:selected").text();
                    CreateInvoice.Category = $("#ddlCategory").val();
                    CreateInvoice.CategoryText = $("#ddlCategory option:selected").text();
                    CreateInvoice.EmailRecipient = $("#txtEmailRecipient").val();
                    CreateInvoice.EmailCC = $("#txtEmailCC").val();
                    CreateInvoice.Remarks = $("#txtRemarks").val();
                }
                else {
                    const fields = [
                        { input: '#txtInvoiceDate', error: '#invoiceDateError' },
                        { input: '#txtDescription', error: '#descriptionError' },
                        { input: '#ddlRegionalCustomer', error: '#regionalCustomerError' },
                        { input: '#ddlAccountNumber', error: '#accountNumberError' },
                        { input: '#ddlSignature', error: '#signatureError' }
                    ];

                    fields.forEach(({ input, error }) => {
                        $(input).on('change', function () {
                            const value = input.includes('txt') ? $(this).val().trim() : $(this).val();
                            $(error).toggleClass('d-none', !!value);
                            $('#smartwizard').smartWizard('fixHeight');
                        });
                    });

                    fields.forEach(({ input, error }) => {
                        const value = input.includes('txt') ? $(input).val().trim() : $(input).val();
                        $(error).toggleClass('d-none', !!value);
                    });

                    const isValid = fields.every(({ input, error }) => {
                        const value = input.includes('txt') ? $(input).val().trim() : $(input).val();
                        $(error).toggleClass('d-none', !!value);
                        return !!value;
                    });

                    if (!isValid) {
                        $('#smartwizard').smartWizard('fixHeight');
                        return;
                    }

                    CreateInvoice.UseGR = $('#cbxUseGR').prop('checked');
                }

                const btn = Spinner.Create("#btnSubmit");
                const confirmResult = await Swal.fire({
                    title: "Are you sure want to submit?",
                    text: "You will not be able to undo this process",
                    icon: "warning",
                    showCancelButton: true,
                    cancelButtonText: "Cancel",
                    confirmButtonText: "Yes",
                    customClass: {
                        confirmButton: 'swal-btn-primary',
                        cancelButton: 'swal-btn-light'
                    },
                    reverseButtons: true
                });

                if (!confirmResult.isConfirmed) return;
                btn.start();

                const tableSelected = $('#tblSONumberSelected').DataTable();
                const selectedData = tableSelected.rows().data().toArray();

                const data = {
                    logARActivityID: selectedData.map(x => x.logARActivityID),
                    CompanyInvoiceID: CreateInvoice.CompanyInvoiceID,
                    CustomerInvoiceID: CreateInvoice.CustomerInvoiceID,
                    mstInvoiceTermTypeID: CreateInvoice.mstInvoiceTermTypeID,
                    DiscountAmount: CreateInvoice.DiscountAmount,
                    DiscountPICID: CreateInvoice.DiscountPIC,
                    DiscountPICA: CreateInvoice.DiscountPICA,
                    PenaltyAmount: CreateInvoice.PenaltyAmount,
                    PenaltyPICID: CreateInvoice.PenaltyPIC,
                    PenaltyPICA: CreateInvoice.PenaltyPICA,
                    DPPAmount: CreateInvoice.DPPAmount,
                    PPNAmount: CreateInvoice.PPNAmount,
                    PPHAmount: CreateInvoice.PPHAmount,
                    TotalAmount: CreateInvoice.TotalAmount,
                    TotalInvoice: CreateInvoice.TotalInvoice,
                    TotalInvoiceRounding: CreateInvoice.IsRoundDown ? CreateInvoice.TotalInvoiceRounding : null,
                    Currency: CreateInvoice.Currency,
                    PPHID: CreateInvoice.PPHID,
                    IsRoundDown: CreateInvoice.IsRoundDown,
                    IsGR: CreateInvoice.UseGR,
                    IsReject: CreateInvoice.Decision == "Confirm" ? false : true,
                    mstPICATypeID: CreateInvoice.RejectType,
                    mstPICADetailID: CreateInvoice.Category,
                    Remarks: CreateInvoice.Remarks,
                    listSONumber: selectedData.map(x => ({
                        trxARSONumberGroupID: x.trxRABAPSValidationID,
                        TotalAmount: x.amount
                    })),
                    dataPosting: {
                        InvoiceDate: new Date($("#txtInvoiceDate").val()),
                        CustomerRegional: $("#ddlRegionalCustomer option:selected").text(),
                        AccountNumber: $("#ddlAccountNumber").val(),
                        Description: $("#txtDescription").val(),
                        AdditionalNote: $("#txtAdditionalNote").val(),
                        SignaturePIC: $("#ddlSignature").val()
                    }
                };

                try {
                    const ResponseApi = await API.Submit(data);
                    btn.stop();
                    let message = ResponseApi.message;
                    const actionUrl = "/Finance/ARD/PrintInvoice";

                    let htmlMessage = `${message}`;
                    let titleMessage = null;

                    if (data.IsReject == false) {
                        htmlMessage += `
                            <br/>
                            You can continue to<a href="${actionUrl}" class="fw-bold text-primary"> Print Invoice </a> menu`;
                        titleMessage = "Submitted Successfully"
                    } else {
                        titleMessage = "Rejected Successfully"
                    }

                    Swal.fire({
                        icon: "success",
                        title: titleMessage,
                        html: htmlMessage,
                        confirmButtonText: "OK"
                    }).then(() => {
                        window.location.href = "/Finance/ARD/CreateInvoice";
                    });
                } catch (error) {
                    Common.Alert.Error(error.message);

                }
            });
            $("#btnBack3").off("click").on("click", function () {
                $('#smartwizard').smartWizard('prev');
            });
        }
    }
}

var TableListSONumber = {
    searchTags: [],
    table: null,
    Init: function () {
        $("#tblListSONumber").DataTable({
            "scrollX": true,
            "destroy": true,
            "filter": true,
            "order": false,
            "data": [],
            "language": {
                "emptyTable": "No data available."
            },
            "dom": "<'row'<'col-md-6 col-sm-12'l><'col-md-6 col-sm-12 text-end'<'d-flex flex-column align-items-end'<'dt-buttons-wrap mb-2'B><f>>>>" +
                "r<'table-scrollable't>" +
                "<'row'<'col-md-5 col-sm-12'i><'col-md-7 col-sm-12 text-end'p>>"
        })
    },
    ReplaceSearchWithTags: function () {
        const self = this;
        const $searchWrapper = $('#tblListSONumber_wrapper').find('.dataTables_filter');

        if ($searchWrapper.length > 0) {
            const tagSearchHTML = `
                <div class="tag-search-container" style="width: 100%; min-width:500px;">
                    <div class="search-tag-wrapper" style="border: 1px solid #d9dee3; border-radius: 0.375rem; padding: 0.4375rem 0.875rem; min-height: 40px; max-height: 200px; overflow-y: auto; display: flex; flex-wrap: wrap; align-items: center; background-color: #fff; margin-bottom: 10px; width: 100%; box-sizing: border-box;">
                        <div id="searchTagsContainer" style="display: flex; flex-wrap: wrap; gap: 4px; align-items: center; width: 100%;"></div>
                        <input 
                            type="text" 
                            class="search-tag-input form-control shadow-none border-0 p-0" 
                            id="searchTagInput" 
                            placeholder="Search SONumber (max. 100 SONumber)"
                            style="flex: 1 1 auto; min-width: 150px; max-width: 100%; font-size: 0.8125rem;"
                        />
                    </div>
                    <button class="btn btn-primary w-100" id="btnSearchTags" type="button" disabled>
                        Search
                    </button>
                </div>
            `;

            $searchWrapper.html(tagSearchHTML);

            this.InitTagSearchEvents();
        }
    },
    InitTagSearchEvents: function () {
        const self = this;

        $(document).on('keydown', '#searchTagInput', function (e) {
            const inputVal = $(this).val().trim();

            if ((e.key === 'Enter' || e.key === ',' || e.key === ';') && inputVal) {
                e.preventDefault();

                const values = inputVal
                    .split(/[,;]/)
                    .map(v => v.trim())
                    .filter(v => v.length > 0);

                let addedCount = 0;
                let skippedDuplicate = 0;
                let exceededLimit = false;

                values.forEach(function (cleanVal) {
                    if (self.searchTags.length < 100) {
                        if (!self.searchTags.includes(cleanVal)) {
                            self.searchTags.push(cleanVal);
                            addedCount++;
                        } else {
                            skippedDuplicate++;
                        }
                    } else {
                        exceededLimit = true;
                    }
                });

                if (addedCount > 0) {
                    self.RenderTags();
                    self.UpdateSearchButtonState();
                }
                if (exceededLimit) {
                    alert('Max. 100 SONumber in Search');
                }
                if (skippedDuplicate > 0 && !exceededLimit) {
                    console.log(`${skippedDuplicate} duplicate(s) skipped`);
                }
                $(this).val('');
            }

            else if (e.key === 'Backspace' && !inputVal && self.searchTags.length > 0) {
                self.searchTags.pop();
                self.RenderTags();
                self.UpdateSearchButtonState();
            }
        });

        $(document).on('paste', '#searchTagInput', function (e) {
            e.preventDefault();

            const pastedText = (e.originalEvent.clipboardData || window.clipboardData).getData('text');

            const values = pastedText
                .split(/[,;]/)
                .map(v => v.trim())
                .filter(v => v.length > 0);

            let addedCount = 0;
            let skippedDuplicate = 0;
            let exceededLimit = false;

            values.forEach(function (cleanVal) {
                if (self.searchTags.length < 100) {
                    if (!self.searchTags.includes(cleanVal)) {
                        self.searchTags.push(cleanVal);
                        addedCount++;
                    } else {
                        skippedDuplicate++;
                    }
                } else {
                    exceededLimit = true;
                }
            });

            if (addedCount > 0) {
                self.RenderTags();
                self.UpdateSearchButtonState();
            }

            if (exceededLimit) {
                alert(`Max. 100 SONumber in Search. Added ${addedCount} items.`);
            }

            if (skippedDuplicate > 0 && !exceededLimit) {
                console.log(`${skippedDuplicate} duplicate(s) skipped`);
            }
        });

        $(document).on('click', '#btnSearchTags', function () {
            self.ApplyTagFilter();
            $('#smartwizard').smartWizard("fixHeight");
        });
    },
    RenderTags: function () {
        const self = this;
        const $tagsContainer = $('#searchTagsContainer');
        $tagsContainer.empty();

        this.searchTags.forEach(function (tag, index) {
            const $tag = $(`
            <span class="badge tag-item" style="background-color:#0d47a1; color:#fff; font-size: 14px; padding: 8px 12px; display: inline-flex; align-items: center; gap: 8px; border-radius: 20px; max-width: 100%; word-break: break-word; flex-shrink: 0;">
                <span style="max-width: 200px; overflow: hidden; text-overflow: ellipsis; white-space: nowrap;" title="${self.escapeHtml(tag)}">${self.escapeHtml(tag)}</span>
                <button type="button" class="btn-close btn-close-white btn-tag-remove" 
                        style="font-size: 10px; padding: 0; width: 14px; height: 14px; opacity: 0.8; flex-shrink: 0;" 
                        data-index="${index}"></button>
            </span>
        `);

            $tag.find('.btn-tag-remove').on('click', function () {
                const idx = $(this).data('index');
                self.searchTags.splice(idx, 1);
                self.RenderTags();
                self.UpdateSearchButtonState();
            });

            $tagsContainer.append($tag);
        });

        if (this.searchTags.length >= 100) {
            $('#searchTagInput').prop('disabled', true).css({
                'background-color': '#f8f9fa',
                'cursor': 'not-allowed'
            });
        }
        if (this.searchTags.length == 0) {
            self.ApplyTagFilter();
        }
        else {
            $('#searchTagInput').prop('disabled', false).css({
                'background-color': '#fff',
                'cursor': 'text'
            });
        }
    },
    escapeHtml: function (text) {
        const map = {
            '&': '&amp;',
            '<': '&lt;',
            '>': '&gt;',
            '"': '&quot;',
            "'": '&#039;'
        };
        return text.replace(/[&<>"']/g, function (m) { return map[m]; });
    },
    ApplyTagFilter: function () {
        if (!this.table) return;

        $.fn.dataTable.ext.search = $.fn.dataTable.ext.search.filter(function (fn) {
            return fn.name !== 'tagSearch';
        });

        if (this.searchTags.length === 0) {
            this.table.draw();
            return;
        }

        const tagSearchFn = function tagSearch(settings, data, dataIndex) {
            if (settings.nTable.id !== 'tblListSONumber') return true;

            const soNumber = (data[1] || '').toString().trim();

            return TableListSONumber.searchTags.includes(soNumber);
        };

        $.fn.dataTable.ext.search.push(tagSearchFn);

        this.table.draw();
    },
    UpdateSearchButtonState: function () {
        const hasTags = this.searchTags.length > 0;

        $('#btnSearchTags')
            .prop('disabled', !hasTags)
            .toggleClass('disabled', !hasTags);
    },
    Load: async function () {
        const self = this;
        const apiResponse = await API.GetGridListSONumber();
        dataList = apiResponse.data || [];

        this.table = $("#tblListSONumber").DataTable({
            "searching": true,
            "scrollX": true,
            "autoWidth": false,
            "orderCellsTop": true,
            "deferRender": true,
            "processing": true,
            "serverSide": false,
            "paging": true,
            "filter": true,
            "language": {
                "processing": '<div class="d-flex justify-content-center align-items-center" style="height:50px;">' +
                    '<div class="spinner-border text-primary" role="status"></div>' +
                    '<span class="ms-2">Loading...</span>' +
                    '</div>',
                "emptyTable": "No data available."
            },
            "lengthMenu": [[10, 50, 100], ['10', '50', '100']],
            "destroy": true,
            "data": dataList,
            "buttons": [
                {
                    extend: 'copy',
                    className: 'ar-dt-button-copy',
                    exportOptions: { columns: ':visible:not(.no-export), .export-only' },
                    text: '<i class="fa-regular fa-clone"></i> Copy',
                    titleAttr: 'Copy'
                },
                {
                    extend: 'excel',
                    text: '<i class="fa-regular fa-file-excel"></i> Excel',
                    titleAttr: 'Export to Excel',
                    className: 'ar-dt-button-excel',
                    filename: 'SO_Numbers_' + moment().format('YYYY-MM-DD_HHmmss'),
                    title: null,
                    exportOptions: {
                        columns: ':visible:not(.no-export), .export-only',
                        modifier: {
                            page: 'all'
                        },
                        format: {
                            body: function (data, row, column, node) {
                                if (typeof data === 'string' && data.includes('%')) {
                                    return '\u200C' + data;
                                }
                                return data;
                            }
                        }
                    },
                    customize: function (xlsx) {
                        const sheet = xlsx.xl.worksheets['sheet1.xml'];
                        $('row:first c', sheet).attr('s', '51');
                        $('row:not(:first) c', sheet).attr('s', '50');
                        const amountCols = ['K', 'L', 'M', 'Y', 'Z'];

                        amountCols.forEach(col => {
                            $(`row:not(:first) c[r^="${col}"]`, sheet).attr('s', '52');
                        });

                        const percentCols = ['O'];
                        percentCols.forEach(col => {
                            $(`row:not(:first) c[r^="${col}"]`, sheet).attr('s', '50');
                        });
                    }
                },
                {
                    extend: 'colvis',
                    className: 'ar-dt-button-columns',
                    text: '<i class="fa fa-columns"></i> Column',
                    titleAttr: 'Show / Hide Columns',
                    columns: ':not(.no-colvis)'
                }
            ],
            "columns": [
                {
                    data: null,
                    orderable: false,
                    className: 'no-export',
                    render: function (data, type, full) {
                        var strReturn = '<div class="d-flex justify-content-center gap-2">';
                        strReturn += `<button class="btn btn-sm btn-primary btnAdd" data-id="${full.id}" title="Select" style="padding:2px 6px; font-size:12px; border-radius:4px;">
                                                <i class="fa-solid fa-plus"></i>
                                              </button>`;
                        strReturn += `</div>`
                        return strReturn;
                    }
                },
                { data: "soNumber" },
                { data: 'siteID' },
                {
                    data: 'siteName',
                    render: function (data) {
                        return data ? data : "-";
                    }
                },
                {
                    data: 'siteIDCustomer',
                    render: function (data) {
                        return data ? data : "-";
                    }
                },
                { data: 'mstCompanyInvoiceID', title: 'Company Invoice' },
                { data: 'mstCustomerInvoiceID', title: 'Customer Invoice' },
                { data: 'product' },
                { data: 'bapsType' },
                {
                    data: "startDateInvoice",
                    render: data => data ? moment(data).format("DD-MMM-YYYY") : "-"
                },
                {
                    data: "endDateInvoice",
                    render: data => data ? moment(data).format("DD-MMM-YYYY") : "-"
                },
                {
                    data: 'baseLeasePrice',
                    title: "Base Lease Price",
                    render: function (data, type) {
                        if (type === 'export') {
                            return data != null ? parseFloat(data) : 0;
                        }
                        if (data == null) return "Rp 0.00";
                        return "Rp " + parseFloat(data)
                            .toLocaleString('en-US', { minimumFractionDigits: 2, maximumFractionDigits: 2 });
                    }
                },
                {
                    data: 'servicePrice',
                    render: function (data) {
                        if (data == null) return "Rp 0.00";

                        return "Rp " + parseFloat(data)
                            .toLocaleString('en-US', { minimumFractionDigits: 2, maximumFractionDigits: 2 });
                    }
                },
                {
                    data: 'amount',
                    title: "Total Amount",
                    render: function (data) {
                        if (data == null) return "Rp 0.00";

                        return "Rp " + parseFloat(data)
                            .toLocaleString('en-US', { minimumFractionDigits: 2, maximumFractionDigits: 2 });
                    }
                },
                {
                    data: 'invoiceType',
                    render: function (data) {
                        return data ? data : "-";
                    }
                },
                {
                    data: 'pphType',
                    render: function (data) {
                        return data ? data : "-";
                    }
                },
                {
                    data: 'isLossPPN',
                    render: function (data) {
                        if (data === true) return "NO";
                        if (data === false) return "CLAIM";
                        return "-";
                    }
                },
                {
                    data: 'companyID',
                    title: "Company ID",
                    visible: false,
                    className: 'export-only no-colvis',
                    render: function (data) {
                        return data ? data : "-";
                    }
                },
                {
                    data: 'customerID',
                    title: "Customer ID",
                    visible: false,
                    className: 'export-only no-colvis',
                    render: function (data) {
                        return data ? data : "-";
                    }
                },
                {
                    data: 'bapsNumber',
                    title: "BAPS Number",
                    visible: false,
                    className: 'export-only no-colvis',
                    render: function (data) {
                        return data ? data : "-";
                    }
                },
                {
                    data: 'invoiceTermType',
                    title: "Invoice Term Type",
                    visible: false,
                    className: 'export-only no-colvis',
                    render: function (data) {
                        return data ? data : "-";
                    }
                },
                {
                    data: 'startLeaseDate',
                    title: "Start Lease Date",
                    visible: false,
                    className: 'export-only no-colvis',
                    render: data => data ? moment(data).format("DD-MMM-YYYY") : "-"
                },
                {
                    data: 'endLeaseDate',
                    title: "End Lease Date",
                    visible: false,
                    className: 'export-only no-colvis',
                    render: data => data ? moment(data).format("DD-MMM-YYYY") : "-"
                },
                {
                    data: 'baseLeaseCurrency',
                    title: "Base Lease Currency",
                    visible: false,
                    className: 'export-only no-colvis',
                    render: function (data) {
                        return data ? data : "-";
                    }
                },
                {
                    data: 'serviceCurrency',
                    title: "Service Currency",
                    visible: false,
                    className: 'export-only no-colvis',
                    render: function (data) {
                        return data ? data : "-";
                    }
                },
                {
                    data: 'ppnAmount',
                    title: "PPN Amount",
                    visible: false,
                    className: 'export-only no-colvis',
                    render: function (data) {
                        if (data == null) return "Rp 0.00";

                        return "Rp " + parseFloat(data)
                            .toLocaleString('en-US', { minimumFractionDigits: 2, maximumFractionDigits: 2 });
                    }
                },
                {
                    data: 'lossPPNAmount',
                    title: "Loss PPN Amount",
                    visible: false,
                    className: 'export-only no-colvis',
                    render: function (data) {
                        if (data == null) return "Rp 0.00";

                        return "Rp " + parseFloat(data)
                            .toLocaleString('en-US', { minimumFractionDigits: 2, maximumFractionDigits: 2 });
                    }
                },
                {
                    data: 'lengthFO',
                    title: "Length FO (m)",
                    visible: false,
                    className: 'export-only no-colvis',
                    render: function (data) {
                        return data ? data : "-";
                    }
                },
                {
                    data: 'poNumber',
                    title: "PO Number",
                    visible: false,
                    className: 'export-only no-colvis',
                    render: function (data) {
                        return data ? data : "-";
                    }
                }
            ],
            "columnDefs": [
                { targets: '.no-export', orderable: false, className: 'dt-center' },
                { targets: '.export-only', visible: false, searchable: false },
                { targets: '_all', className: 'dt-center' }
            ],
            "dom": "<'row'<'col-md-6 col-sm-12'l><'col-md-6 col-sm-12 text-end'<'d-flex flex-column align-items-end'<'dt-buttons-wrap mb-2'B><f>>>>" +
                "r<'table-scrollable't>" +
                "<'row'<'col-md-5 col-sm-12'i><'col-md-7 col-sm-12 text-end'p>>",
            "order": [],
            "initComplete": function (settings, json) {
                self.ReplaceSearchWithTags();

                $('#smartwizard').smartWizard('fixHeight');
                $("#loadingOverlay").hide();
                const api = this.api();

                setTimeout(() => {
                    api.columns.adjust().draw(false);
                }, 300);
            }
        });
    }
}

var TableSONumberSelected = {
    table: null,
    Init: function () {
        this.table = $("#tblSONumberSelected").DataTable({
            scrollX: true,
            autoWidth: false,
            destroy: true,
            processing: true,
            serverSide: false,
            paging: true,
            filter: true,
            deferRender: true,
            language: {
                emptyTable: "No data available."
            },
            lengthMenu: [[10, 50, 100], ['10', '50', '100']],

            data: [],
            buttons: [
                {
                    extend: 'copy',
                    className: 'ar-dt-button-copy',
                    exportOptions: { columns: ':visible:not(.no-export), .export-only' },
                    text: '<i class="fa-regular fa-clone"></i> Copy',
                    titleAttr: 'Copy'
                },
                {
                    extend: 'excel',
                    text: '<i class="fa-regular fa-file-excel"></i> Excel',
                    titleAttr: 'Export to Excel',
                    className: 'ar-dt-button-excel',
                    filename: 'SO_Numbers_' + moment().format('YYYY-MM-DD_HHmmss'),
                    title: null,
                    exportOptions: {
                        columns: ':visible:not(.no-export), .export-only',
                        modifier: {
                            page: 'all'
                        },
                        format: {
                            body: function (data, row, column, node) {
                                if (typeof data === 'string' && data.includes('%')) {
                                    return '\u200C' + data;
                                }
                                return data;
                            }
                        }
                    },
                    customize: function (xlsx) {
                        const sheet = xlsx.xl.worksheets['sheet1.xml'];
                        $('row:first c', sheet).attr('s', '51');
                        $('row:not(:first) c', sheet).attr('s', '50');
                        const amountCols = ['K', 'L', 'M', 'Y', 'Z'];

                        amountCols.forEach(col => {
                            $(`row:not(:first) c[r^="${col}"]`, sheet).attr('s', '52');
                        });

                        const percentCols = ['O'];
                        percentCols.forEach(col => {
                            $(`row:not(:first) c[r^="${col}"]`, sheet).attr('s', '50');
                        });
                    }
                },
                {
                    extend: 'colvis',
                    className: 'ar-dt-button-columns',
                    text: '<i class="fa fa-columns"></i> Column',
                    titleAttr: 'Show / Hide Columns',
                    columns: ':not(.no-colvis)'
                }
            ],
            rowId: function (row) {
                return "so-selected-" + row.id;
            },
            columns: [
                {
                    data: null,
                    orderable: false,
                    className: "no-export dt-center",
                    render: function () {
                        return `
                            <button class="btn btn-sm btn-danger btnRemove"
                                    title="Remove"
                                    style="padding:2px 6px; font-size:12px; border-radius:4px;">
                                <i class="fa-solid fa-minus"></i>
                            </button>`;
                    }
                },
                {
                    orderable: false,
                    className: "no-export dt-center",
                    render: function () {
                        return `
                            <button type="button" class="btn btn-sm btn-primary btnDetail"
                                    title="Detail"
                                    style="padding:2px 6px; font-size:12px; border-radius:4px;">
                                <i class="fa-solid fa-eye"></i>
                            </button>`;
                    }
                },
                { data: "soNumber" },
                { data: 'siteID' },
                {
                    data: 'siteName',
                    render: function (data) {
                        return data ? data : "-";
                    }
                },
                {
                    data: 'siteIDCustomer',
                    render: function (data) {
                        return data ? data : "-";
                    }
                },
                { data: 'mstCompanyInvoiceID', title: 'Company Invoice' },
                { data: 'mstCustomerInvoiceID', title: 'Customer Invoice' },
                { data: 'product' },
                { data: 'bapsType' },
                {
                    data: "startDateInvoice",
                    render: data => data ? moment(data).format("DD-MMM-YYYY") : "-"
                },
                {
                    data: "endDateInvoice",
                    render: data => data ? moment(data).format("DD-MMM-YYYY") : "-"
                },
                {
                    data: 'baseLeasePrice',
                    title: "Base Lease Price",
                    render: function (data, type) {
                        if (type === 'export') {
                            return data != null ? parseFloat(data) : 0;
                        }
                        if (data == null) return "Rp 0.00";
                        return "Rp " + parseFloat(data)
                            .toLocaleString('en-US', { minimumFractionDigits: 2, maximumFractionDigits: 2 });
                    }
                },
                {
                    data: 'servicePrice',
                    render: function (data) {
                        if (data == null) return "Rp 0.00";

                        return "Rp " + parseFloat(data)
                            .toLocaleString('en-US', { minimumFractionDigits: 2, maximumFractionDigits: 2 });
                    }
                },
                {
                    data: 'amount',
                    title: "Total Amount",
                    render: function (data) {
                        if (data == null) return "Rp 0.00";

                        return "Rp " + parseFloat(data)
                            .toLocaleString('en-US', { minimumFractionDigits: 2, maximumFractionDigits: 2 });
                    }
                },
                {
                    data: 'invoiceType',
                    render: function (data) {
                        return data ? data : "-";
                    }
                },
                {
                    data: 'pphType',
                    render: function (data) {
                        return data ? data : "-";
                    }
                },
                {
                    data: 'isLossPPN',
                    render: function (data) {
                        if (data === true) return "NO";
                        if (data === false) return "CLAIM";
                        return "-";
                    }
                },
                {
                    data: 'companyID',
                    title: "Company ID",
                    visible: false,
                    className: 'export-only no-colvis',
                    render: function (data) {
                        return data ? data : "-";
                    }
                },
                {
                    data: 'customerID',
                    title: "Customer ID",
                    visible: false,
                    className: 'export-only no-colvis',
                    render: function (data) {
                        return data ? data : "-";
                    }
                },
                {
                    data: 'bapsNumber',
                    title: "BAPS Number",
                    visible: false,
                    className: 'export-only no-colvis',
                    render: function (data) {
                        return data ? data : "-";
                    }
                },
                {
                    data: 'invoiceTermType',
                    title: "Invoice Term Type",
                    visible: false,
                    className: 'export-only no-colvis',
                    render: function (data) {
                        return data ? data : "-";
                    }
                },
                {
                    data: 'startLeaseDate',
                    title: "Start Lease Date",
                    visible: false,
                    className: 'export-only no-colvis',
                    render: data => data ? moment(data).format("DD-MMM-YYYY") : "-"
                },
                {
                    data: 'endLeaseDate',
                    title: "End Lease Date",
                    visible: false,
                    className: 'export-only no-colvis',
                    render: data => data ? moment(data).format("DD-MMM-YYYY") : "-"
                },
                {
                    data: 'baseLeaseCurrency',
                    title: "Base Lease Currency",
                    visible: false,
                    className: 'export-only no-colvis',
                    render: function (data) {
                        return data ? data : "-";
                    }
                },
                {
                    data: 'serviceCurrency',
                    title: "Service Currency",
                    visible: false,
                    className: 'export-only no-colvis',
                    render: function (data) {
                        return data ? data : "-";
                    }
                },
                {
                    data: 'ppnAmount',
                    title: "PPN Amount",
                    visible: false,
                    className: 'export-only no-colvis',
                    render: function (data) {
                        if (data == null) return "Rp 0.00";

                        return "Rp " + parseFloat(data)
                            .toLocaleString('en-US', { minimumFractionDigits: 2, maximumFractionDigits: 2 });
                    }
                },
                {
                    data: 'lossPPNAmount',
                    title: "Loss PPN Amount",
                    visible: false,
                    className: 'export-only no-colvis',
                    render: function (data) {
                        if (data == null) return "Rp 0.00";

                        return "Rp " + parseFloat(data)
                            .toLocaleString('en-US', { minimumFractionDigits: 2, maximumFractionDigits: 2 });
                    }
                },
                {
                    data: 'lengthFO',
                    title: "Length FO (m)",
                    visible: false,
                    className: 'export-only no-colvis',
                    render: function (data) {
                        return data ? data : "-";
                    }
                },
                {
                    data: 'poNumber',
                    title: "PO Number",
                    visible: false,
                    className: 'export-only no-colvis',
                    render: function (data) {
                        return data ? data : "-";
                    }
                }
            ],
            "columnDefs": [
                { targets: '.no-export', orderable: false, className: 'dt-center' },
                { targets: '.export-only', visible: false, searchable: false },
                { targets: '_all', className: 'dt-center' }
            ],
            "dom": "<'row'<'col-md-6 col-sm-12'l><'col-md-6 col-sm-12 text-end'<'d-flex flex-column align-items-end'<'dt-buttons-wrap mb-2'B><f>>>>" +
                "r<'table-scrollable't>" +
                "<'row'<'col-md-5 col-sm-12'i><'col-md-7 col-sm-12 text-end'p>>",
            "initComplete": function (settings, json) {
                $('#smartwizard').smartWizard('fixHeight');
            }
        });
    }
};
function handleAddSO(rowData) {
    if (!rowData || !rowData.id) return;

    const sourceTable = $("#tblListSONumber").DataTable();
    const targetTable = $("#tblSONumberSelected").DataTable();

    const exists = targetTable
        .rows()
        .data()
        .toArray()
        .some(r => r.id === rowData.id);

    if (exists) return;

    targetTable.row.add(rowData).draw(false);

    sourceTable
        .row(function (idx, data) {
            return data.id === rowData.id;
        })
        .remove()
        .draw(false);
    checkPPNPPHDifferences();
}

function handleRemoveSO(rowData) {
    if (!rowData || !rowData.id) return;

    const sourceTable = $("#tblListSONumber").DataTable();
    const selectedTable = $("#tblSONumberSelected").DataTable();

    sourceTable.row.add(rowData).draw(false);

    selectedTable
        .row(function (idx, data) {
            return data.id === rowData.id;
        })
        .remove()
        .draw(false);
    checkPPNPPHDifferences();
}

function formatNumber(data) {
    if (data == null) return "-";
    return parseFloat(data).toLocaleString('en-US', { minimumFractionDigits: 2, maximumFractionDigits: 2 });
}
function formatNumberInput(num) {
    if (!num) return '';
    return num.toString().replace(/\B(?=(\d{3})+(?!\d))/g, ",");
}
function parseFormattedNumber(formattedNum) {
    if (!formattedNum) return 0;
    return parseFloat(formattedNum.toString().replace(/,/g, '')) || 0;
}

function terbilang(n) {
    const satuan = [
        "", "Satu", "Dua", "Tiga", "Empat", "Lima",
        "Enam", "Tujuh", "Delapan", "Sembilan", "Sepuluh", "Sebelas"
    ];

    if (typeof n === 'string') {
        n = n.replace(/,/g, '');
    }

    const parts = n.toString().split('.');
    const integerPart = parseInt(parts[0]);
    const decimalPart = parts[1] ? parts[1].substring(0, 2).padEnd(2, '0') : null;

    function convertToWords(num) {
        num = Math.floor(num);
        if (num < 12) {
            return satuan[num];
        } else if (num < 20) {
            return satuan[num - 10] + " Belas";
        } else if (num < 100) {
            return convertToWords(Math.floor(num / 10)) + " Puluh " + convertToWords(num % 10);
        } else if (num < 200) {
            return "Seratus " + convertToWords(num - 100);
        } else if (num < 1000) {
            return convertToWords(Math.floor(num / 100)) + " Ratus " + convertToWords(num % 100);
        } else if (num < 2000) {
            return "Seribu " + convertToWords(num - 1000);
        } else if (num < 1000000) {
            return convertToWords(Math.floor(num / 1000)) + " Ribu " + convertToWords(num % 1000);
        } else if (num < 1000000000) {
            return convertToWords(Math.floor(num / 1000000)) + " Juta " + convertToWords(num % 1000000);
        } else if (num < 1000000000000) {
            return convertToWords(Math.floor(num / 1000000000)) + " Miliar " + convertToWords(num % 1000000000);
        } else {
            return "";
        }
    }

    let result = convertToWords(integerPart).trim();

    if (integerPart > 0) {
        result += " Rupiah";
    }

    if (decimalPart && parseInt(decimalPart) > 0) {
        const senValue = parseInt(decimalPart);
        result += " " + convertToWords(senValue).trim() + " Sen";
    }

    return result.replace(/\s+/g, ' ').trim();
}

function truncate2(num) {
    return Math.trunc(num * 100) / 100;
}

function checkPPNPPHDifferences() {
    const targetTable = $("#tblSONumberSelected").DataTable();
    const allData = targetTable.rows().data().toArray();

    const lossPPNValues = [...new Set(allData.map(row => row.isLossPPN))];
    FlaggingDiff.PPN = lossPPNValues;
    let isPPNDiff = FlaggingDiff.PPN.length > 1;

    let pphTypes = [...new Set(allData.map(row => row.pphType))];
    FlaggingDiff.PPH = pphTypes;
    let isPPHDiff = FlaggingDiff.PPH.length > 1;

    let pphTypeDisplay = null;
    let pphValue = null;
    let pphMaster = null;

    if (allData.length <= 1) {
        $("#warningBox").addClass("d-none");
        $("#markPPN").addClass("d-none");
        $("#markPPH").addClass("d-none");
        $("#btnNext2").prop("disabled", false);
        pphTypeDisplay = pphTypes[0]?.includes('%') ? pphTypes[0] : "0%";

        pphValue = (parseFloat(pphTypeDisplay.replace('%', '')) / 100).toString();

        pphMaster = masterPPH.find(item => item.pphValue === pphValue && item.modul !== "Create Invoice");

        CreateInvoice.PPHID = pphMaster ? pphMaster.id : null;
        return;
    }

    if (lossPPNValues.length > 1 || pphTypes.length > 1) {
        let message = "These SONumbers have different ";

        if (isPPNDiff && isPPHDiff) {
            message += "PPN & PPH types,";
        }
        else if (isPPNDiff) {
            message += "PPN types,";
        }
        else if (isPPHDiff) {
            message += "PPH types,";
        }

        message += "<br>Please change before proceeding to the next step.";

        $("#warningBox")
            .removeClass("d-none")
            .find("p")
            .remove();

        $("#warningBox").append(`<p class="mb-0 mt-1">${message}</p>`);
        if (isPPNDiff) {
            $("#markPPN").removeClass("d-none");
        } else {
            $("#markPPN").addClass("d-none");
        }

        if (isPPHDiff) {
            $("#markPPH").removeClass("d-none");
        } else {
            $("#markPPH").addClass("d-none");
        }

        $("#btnNext2").prop("disabled", true);
    } else {
        $("#warningBox").addClass("d-none");
        $("#markPPN").addClass("d-none");
        $("#markPPH").addClass("d-none");
        $("#btnNext2").prop("disabled", false);
        pphTypeDisplay = pphTypes[0]?.includes('%') ? pphTypes[0] : "0%";

        pphValue = (parseFloat(pphTypeDisplay.replace('%', '')) / 100).toString();

        pphMaster = masterPPH.find(item => item.pphValue === pphValue && item.modul !== "Create Invoice");

        CreateInvoice.PPHID = pphMaster ? pphMaster.id : null;

    }
    $('#smartwizard').smartWizard('fixHeight');
}

function ValidateBtnNext2() {
    let btnDisabled = false;

    if (FlaggingDiff.PPN.length > 1 && !$("#ddlUsePPN").val()) {
        btnDisabled = true;
    }
    if (FlaggingDiff.PPN.length > 1 && !$('#cbxChangePPN').prop('checked')) {
        btnDisabled = true;
    }

    if (FlaggingDiff.PPH.length > 1 && !$("#ddlUsePPH").val()) {
        btnDisabled = true;
    }

    $("#btnNext2").prop("disabled", btnDisabled);
}