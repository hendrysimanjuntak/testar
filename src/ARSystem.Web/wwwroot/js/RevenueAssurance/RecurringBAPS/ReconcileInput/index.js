var Data = {};
var tblSummaryIndexReconcileInput;

$(function () {
    Binding.FilterCompany();
    Binding.FilterCustomer();
    Binding.FilterYear();
    Binding.FilterQuarter();
    Binding.FilterStatus();
    Binding.FilterProductType();
    Binding.FilterBAPSType();

    Table.Init();
    $('#panelSummaryView').hide();
    $('#panelSummaryEdit').hide();
    Control.Init();
    //ControlAdd.Init();

    $("#formRequest").off("click").on("click", function () {
        window.location.href = "/RevenueAssurance/NewBAPS/ReconcileInput/CreateReconcile";
        $('#smartwizard').smartWizard("fixHeight");
    });

})


var Control = {
    Init: function () {
        Helper.DateTime.initDatePicker('dpStartInvoice', 'tbSearchMonthStart', 'tbSearchYearStart', 'tbMonthPickerStart');
        Helper.DateTime.initDatePicker('dpEndInvoice', 'tbSearchMonthEnd', 'tbSearchYearEnd', 'tbMonthPickerEnd');
        Helper.DateTime.initMonthYearPicker('dpPenaltyPeriod');

        $("#btSearch").off("click").on("click", function () {
            Table.Create();
        });

        $("#btReset").off("click").on("click", function () {
            Control.Reset();
        });

        $("#btBackDetail").off("click").on("click", function () {
            $('#panelSummaryView').hide();
            $('#pnlSummary').fadeIn();
        });

        $("#btBackEdit").off("click").on("click", function () {
            $('#pnlSummary').fadeIn();
            $('#panelSummaryEdit').hide();
            $('#panelSummaryView').hide();
        });

        $(document).on('click', '.action-btn', function () {
            const action = $(this).data('action');

            const table = $('#tblSummaryIndexReconcileInput').DataTable();
            const rowData = table.row($(this).closest('tr')).data();

            if (!rowData) {
                console.error('Row data not found');
                return;
            }

            switch (action) {
                case 'detail':
                    Control.Detail(rowData.id);
                    break;

                case 'edit':
                    Control.Edit(rowData.id);
                    break;

                case 'loghistory':
                    Control.ActionLog(rowData.id);
                    $('#modalLogHistory').modal('show');
                    break;
            }
        });


        $("#btnSaveEditGrid").off("click").on("click", function () {
            Common.Alert.Confirm(
                "<strong>Are you sure you want to Update the data?</strong><br><small>The data will be Updated</small>",
                "Yes",
                function (isConfirmed) {
                    if (!isConfirmed) return;
                    UpdateGrid.SaveUpdate();
                }
            );
        });

        $("#btnSaveAdd").off("click").on("click", function () {
            const id = $("#ID").val();

            if (!$("#FmCreate").valid()) return;

            // ✅ Tambahkan konfirmasi sebelum menyimpan
            Common.Alert.Confirm(
                "<strong>Are you sure you want to save this request?</strong><br><small>The status will be Submitted</small>",
                "Yes",
                function (isConfirmed) {
                    if (!isConfirmed) return;

                    if (!id || id.trim() === "") {
                        ActionAdd.SaveEditGrid();    // 🆕 Save
                    } else {
                        ActionAdd.UpdateBADowntime(); // ✏️ Update
                    }
                }
            );
        });

        $("#btBackLog").on('click', function () {
            $("#mdlLog").modal('hide');
        });

        $('#dpStartInvoice').datepicker({
            language: 'id',
            format: 'dd-mm-yyyy', // gunakan huruf kecil: d = tanggal, m = bulan, y = tahun
            autoclose: true,
            todayHighlight: true
        }).on('changeDate', function (e) {
            const selectedDate = e.date;
            const day = selectedDate.getDate();
            const month = selectedDate.getMonth(); // 0-11
            const year = selectedDate.getFullYear();

            // Format tampilan bulan-tahun untuk display tambahan (misalnya input summary)
            const monthFormatted = selectedDate.toLocaleString('id-ID', { month: 'short' }).toUpperCase();
            const formattedDate = `${day.toString().padStart(2, '0')}-${monthFormatted}-${year}`;

            // Simpan ke hidden field
            $('#tbSearchMonth').val(month + 1); // bulan dalam 1–12
            $('#tbSearchYear').val(year);

            // Perbarui tampilan input lainnya (opsional)
            $('#tbMonthPicker').val(formattedDate);
        });

        $('#PenaltyPeriod').datepicker({
            format: "MM yyyy",              // Tampilkan: Juli 2025
            minViewMode: 1,                 // Tampilkan hanya bulan & tahun
            autoclose: true,
            language: 'id',
            todayHighlight: true
        }).on('changeDate', function (e) {
            const selectedDate = e.date;

            // Buat format simpan: "01-mm-yyyy"
            const month = (selectedDate.getMonth() + 1).toString().padStart(2, '0');
            const year = selectedDate.getFullYear();
            const formattedDate = `01-${month}-${year}`;

            // Ganti isi input dengan format tanggal simpan
            $('#PenaltyPeriod').val(formattedDate);
        });

        $("#tblSummary tbody").on("click", ".btnSelectHistory", function () {
            const rowData = $('#tblSummary').DataTable().row($(this).closest('tr')).data();
            console.log("Log history clicked for ID:", rowData.id);
            if (rowData != null) {
                TableLogBAD.Search(rowData.id);
            }
        });
    },
    Detail: function (id) { 
        //ActionLog: function (id) {
        
            TableDetail.Detail(id);
        //}
    },

    Edit: function (id) {
        //ActionLog: function (id) {
        
        TableDetail.Edit(id);
        //}
    },


    //    function formatDateSafe(value) {
    //        if (!value) return '-';

    //        // Handle /Date(1690000000000)/
    //        if (typeof value === 'string' && value.includes('/Date')) {
    //            value = parseInt(value.replace(/[^0-9]/g, ''), 10);
    //        }

    //        const date = new Date(value);
    //        if (isNaN(date.getTime())) return '-';

    //        const day = String(date.getDate()).padStart(2, '0');
    //        const month = String(date.getMonth() + 1).padStart(2, '0');
    //        const year = date.getFullYear();

    //        return `${day}/${month}/${year}`;
    //    };

    //    $('#captionTitle').text("Detail Data");
    //    $('#panelSummaryView').fadeIn();
    //    $('#pnlSummary').hide();


    //    // ===============================
    //    // Tenant Information
    //    // ===============================
    //    $('#tdSONumber').text(d.soNumber ?? '-');
    //    $('#tdSiteID').text(d.siteId ?? '-');
    //    $('#tdSiteName').text(d.siteName ?? '-');
    //    $('#tdSiteIDCustomer').text(d.siteIdCustomer ?? '-');
    //    $('#tdSiteNameCustomer').text(d.siteNameCustomer ?? '-');
    //    $('#tdCompanyAsset').text(d.companyAsset ?? '-');

    //    // ===============================
    //    // Invoice Information
    //    // ===============================
    //    $('#tdCompanyInvoice').text(d.companyInvoice ?? '-');
    //    $('#tdBapsType').text(d.bapsType ?? '-');
    //    $('#tdSIRO').text(d.siro ?? '-');
    //    $('#tdReconcileDate').text(d.reconcileDate ? formatDateSafe(d.reconcileDate) : '-');
    //    $('#tdRFIDate').text(d.rfiDate ? formatDateSafe(d.rfiDate) : '-');
    //    $('#tdBAUKDate').text(d.baukDate ? formatDateSafe(d.baukDate) : '-');


    //    // ===============================
    //    // Location
    //    // ===============================
    //    $('#tdFOLength').text(d.foLength ?? '-');
    //    $('#tdRegion').text(d.region ?? '-');
    //    $('#tdProvince').text(d.province ?? '-');
    //    $('#tdResidence').text(d.residence ?? '-');
    //    $('#tdAddress').text(d.address ?? '-');

    //    // ===============================
    //    // Commercial
    //    // ===============================
    //    $('#tdPenaltyAmount').text(d.penaltyAmount);
    //    $('#tdPenaltyPeriod').text(d.penaltyPeriod ?? '-');
    //    $('#tdRemarks').text(d.remarks ?? '-');
    //},

    //Edit: function (d) {
    //    $('#captionTitle').text("Edit Reconcile Input");
    //    $('#panelSummaryEdit').fadeIn();
    //    $('#panelSummaryView').hide();
    //    $('#pnlSummary').hide();


    //    // ===============================
    //    // Tenant Information
    //    // ===============================
    //    $('#tdSONumberEdit').text(d.soNumber ?? '-');
    //    $('#tdSiteIDEdit').text(d.siteId ?? '-');
    //    $('#tdSiteNameEdit').text(d.siteName ?? '-');
    //    $('#tdSiteIDCustomerEdit').text(d.siteIdCustomer ?? '-');
    //    $('#tdSiteNameCustomerEdit').text(d.siteNameCustomer ?? '-');
    //    $('#tdCompanyAssetEdit').text(d.companyAsset ?? '-');

    //    // ===============================
    //    // Invoice Information
    //    // ===============================
    //    $('#tdCompanyInvoiceEdit').text(d.companyInvoice ?? '-');
    //    $('#tdBapsTypeEdit').text(d.bapsType ?? '-');
    //    $('#tdSIROEdit').text(d.siro ?? '-');
    //    $('#tdReconcileDateEdit').text(d.reconcileDate ? formatDateSafe(d.reconcileDate) : '-');
    //    $('#tdRFIDateEdit').text(d.rfiDate ? formatDateSafe(d.rfiDate) : '-');
    //    $('#tdBAUKDateEdit').text(d.baukDate ? formatDateSafe(d.baukDate) : '-');


    //    // ===============================
    //    // Location
    //    // ===============================
    //    $('#tdFOLengthEdit').text(d.foLength ?? '-');
    //    $('#tdRegionEdit').text(d.region ?? '-');
    //    $('#tdProvinceEdit').text(d.province ?? '-');
    //    $('#tdResidenceEdit').text(d.residence ?? '-');
    //    $('#tdAddressEdit').text(d.address ?? '-');

    //    // ===============================
    //    // Commercial
    //    // ===============================
    //    $('#tdPenaltyAmountEdit').text(d.penaltyAmount);
    //    $('#tdPenaltyPeriodEdit').text(d.penaltyPeriod ?? '-');
    //    $('#tdRemarksEdit').text(d.remarks ?? '-');
    //},
    ActionLog: function (id) {
        TableLogBAD.Search(id);
    },

    GridDetail: function (id) {
        TableLogBAD.Search(id);
    },
    Reset: function () {
        $("#fsCompany").val("").trigger("change");
        $("#fsCustomer").val("").trigger("change");
        $("#fsYear").val("").trigger("change");
        $("#fsQuarter").val("").trigger("change");
        $("#fsProductType").val("").trigger("change");
        $("#fsBAPSType").val("").trigger("change");
        $("#fsStatus").val("").trigger("change");

        $("#fsStartInvPeriod").val("");
        $("#fsEndInvPeriod").val("");
        $("#fsStartSubmitReconcile").val("");
        $("#fsEndSubmitReconcile").val("");
        $("#fsBatch").val("");
        $("#tblSummaryIndexReconcileInput").DataTable().ajax.reload();
    },
}


var ControlAdd = {
    Init: function () {

        $('#tbMonthPicker').datepicker({
            language: 'id',
            format: 'MM-yyyy',
            startView: "months",
            minViewMode: "months",
            autoclose: true
        }).on('changeDate', function (e) {
            const selectedDate = e.date;
            const month = selectedDate.getMonth();  // 0–11
            const year = selectedDate.getFullYear();

            const monthFormatted = selectedDate.toLocaleString('id-ID', { month: 'short' }).toUpperCase();
            const formattedDate = monthFormatted + '-' + year;
            // Simpan ke hidden field
            $('#tbSearchMonth').val(month + 1);
            $('#tbSearchYear').val(year);
            // Perbarui tampilan input
            $('#tbMonthPicker').val(formattedDate);
        });
    }
}


var UpdateGrid = {
    //SaveUpdate: async function () {
    //    debugger;
    //    var DataformUpdateGrid = {
    //        TrxReconcileID: $('#hdnTrxReconcileID').val(),
    //        SONumber: $('#tdSONumberEdit').text().trim(),
    //        // =========================
    //        // Tenant Information
    //        // =========================
    //        SiteIDCustomer: $('#txtSiteIDCustomerEdit').val(),
    //        SiteNameCustomer: $('#txtSiteNameCustomerEdit').val(),
    //        CompanyInvoice: $('#txtCompanyInvoiceEdit').val(),
    //        ReconcileDate: $('#txtReconcileDateEdit').val(),
    //        // =========================
    //        // Invoice Information
    //        // =========================
    //        MLANumber: $('#txtMLANumberEdit').val(),
    //        // =========================
    //        // Additional Information
    //        // =========================
    //        LineOA: $('#txtLineOAEdit').val(),
    //        LineOAReff: $('#txtLineOAReffEdit').val(),
    //        RegionalCustomer: $('#txtRegionalCustomerEdit').val(),
    //        SOW: $('#txtSOWEdit').val(),
    //        POReffTsel: $('#txtPOReffTselEdit').val(),
    //        KeteranganPLN: $('#txtKeteranganPLNEdit').val(),
    //        KeteranganMBP: $('#txtKeteranganMBPEdit').val(),
    //        // =========================
    //        // Commercial Information
    //        // =========================
    //        InvoiceAmount: $('#tdAmountInvoice').val(),
    //        BaseLeaseAmount: $('#tdAmountBaseLease').val(),
    //        AdditionalAmount: $('#tdAmountAdditional').val(),
    //        InflationAmount: $('#tdAmountInflation').val(),
    //        ServiceAmount: $('#tdAmountService').val(),
    //        TotalProrateAmount: $('#tdAmountTotalProrate').val(),
    //        DeductionAmount: $('#tdAmountDeduction').val(),
    //        PenaltyAmount: $('#tdAmountPenalty').val(),
    //        CustomerTotalProrateAmount: $('#tdAmountCustomTotalProrate').val()
    //    };


    //    API.ApiSaveEditGrid(DataformUpdateGrid).then(ResponseApi => {
    //        let message = ResponseApi.message;
    //        Common.Alert.Success(`${message}`, function () {
    //            window.location.reload();
    //        });
    //    }).catch(e => {
    //        Common.Alert.Error(e);
    //    }).finally(() => {
    //        //close ladda
    //    });
    //}

    SaveUpdate: async function () {
        debugger;
        try {
            const data = {
                /* =========================
                 * KEY
                 * ========================= */
                TrxReconcileID: $('#hdnTrxReconcileID').val(),
                SONumber: $('#tdSONumberEdit').text().trim(),

                /* =========================
                 * Tenant Information
                 * ========================= */
                SiteIDCustomer: $('#txtSiteIDCustomerEdit').val(),
                SiteNameCustomer: $('#txtSiteNameCustomerEdit').val(),
                CompanyInvoice: $('#txtCompanyInvoiceEdit').val(),
                ReconcileDate: $('#txtReconcileDateEdit').val(),

                /* =========================
                 * Invoice Information
                 * ========================= */
                MLANumber: $('#txtMLANumberEdit').val(),

                /* =========================
                 * Additional Information
                 * ========================= */
                LineOA: $('#txtLineOAEdit').val(),
                LineOAReff: $('#txtLineOAReffEdit').val(),
                RegionalCustomer: $('#txtRegionalCustomerEdit').val(),
                SOW: $('#txtSOWEdit').val(),
                POReffTsel: $('#txtPOReffTselEdit').val(),
                KeteranganPLN: $('#txtKeteranganPLNEdit').val(),
                KeteranganMBP: $('#txtKeteranganMBPEdit').val(),

                /* =========================
                 * Commercial Information
                 * ========================= */
                AmountInvoice: parseCurrency($('#tdAmountInvoice').val()),
                AmountBaseLease: parseCurrency($('#tdAmountBaseLease').val()),
                AdditionalAmount: parseCurrency($('#tdAmountAdditional').val()),
                InflationAmount: parseCurrency($('#tdAmountInflation').val()),
                AmountService: parseCurrency($('#tdAmountService').val()),
                AmountTotalProrate: parseCurrency($('#tdAmountTotalProrate').val()),
                DeductionAmount: parseCurrency($('#tdAmountDeduction').val()),
                AmountPenalty: parseCurrency($('#tdAmountPenalty').val()),
                AmountCustomerTotalProrate: parseCurrency($('#tdAmountCustomTotalProrate').val())
            };

            const response = await API.ApiSaveEditGrid(data);

            Common.Alert.Success(response.message, function () {
                window.location.reload();
            });

        } catch (e) {
            Common.Alert.Error(e);
        }
    }
}

var ActionAdd = {
    SaveEditGrid: async function () {
        debugger;
        blockPanelSummaryEdit(); // 🔒 BLOCK UI

        var rawPeriod = $('#PenaltyPeriod').val(); // contoh: "July 2025"
        var penaltyDate = null;

        if (rawPeriod) {
            // Pecah menjadi ["July", "2025"]
            var parts = rawPeriod.trim().split(" ");
            if (parts.length === 2) {
                var monthName = parts[0];
                var year = parts[1];

                // Daftar nama bulan ke index (1-based)
                var monthMap = {
                    "January": "01", "February": "02", "March": "03",
                    "April": "04", "May": "05", "June": "06",
                    "July": "07", "August": "08", "September": "09",
                    "October": "10", "November": "11", "December": "12"
                };

                var month = monthMap[monthName];

                if (month) {
                    // Format ISO dengan default tanggal 1
                    penaltyDate = new Date(`${year}-${month}-01T00:00:00Z`).toISOString();
                } else {
                    console.error("Bulan tidak valid:", monthName);
                }
            }
        }
        function parseAmount(val) {
            if (!val) return 0;
            return val.replace(/\./g, '').replace(/,/g, '');
        }


        var Dataform = {

            /* ============================
             * KEY / INDEX
             * ============================ */

            TrxReconcileID: $('#hdnTrxReconcileID').val(),
            SONumber: $('#tdSONumberEdit').text().trim(),

            /* ============================
             * Tenant Information
             * ============================ */
            SiteIDCustomer: $('#txtSiteIDCustomerEdit').val(),
            SiteNameCustomer: $('#txtSiteNameCustomerEdit').val(),
            CompanyInvoice: $('#txtCompanyInvoiceEdit').val(),
            ReconcileDate: $('#txtReconcileDateEdit').val(),

            /* ============================
             * Invoice Information
             * ============================ */
            MLANumber: $('#txtMLANumberEdit').val(),

            /* ============================
             * Additional Information
             * ============================ */
            LineOA: $('#txtLineOAEdit').val(),
            LineOAReff: $('#txtLineOAReffEdit').val(),
            RegionalCustomer: $('#txtRegionalCustomerEdit').val(),
            SOW: $('#txtSOWEdit').val(),
            POReffTsel: $('#txtPOReffTselEdit').val(),
            KeteranganPLN: $('#txtKeteranganPLNEdit').val(),
            KeteranganMBP: $('#txtKeteranganMBPEdit').val(),

            /* ============================
             * Commercial Information
             * ============================ */
            AmountInvoice: parseAmount($('#tdAmountInvoice').val()),
            AmountBaseLease: parseAmount($('#tdAmountBaseLease').val()),
            AmountAdditional: parseAmount($('#tdAmountAdditional').val()),
            AmountInflation: parseAmount($('#tdAmountInflation').val()),
            AmountService: parseAmount($('#tdAmountService').val()),
            AmountTotalProrate: parseAmount($('#tdAmountTotalProrate').val()),
            AmountDeduction: parseAmount($('#tdAmountDeduction').val()),
            AmountPenalty: parseAmount($('#tdAmountPenalty').val()),
            AmountCustomerTotalProrate: parseAmount($('#tdAmountCustomTotalProrate').val())
        };

        
        API.SaveEditGrid(Dataform).then(ResponseApi => {
            let message = ResponseApi.message;
            Common.Alert.Success(`${message}`, function () {
                window.location.reload();
            });
        }).catch(e => {
            Common.Alert.Error(e);
        }).finally(() => {
            //close ladda
            unblockPanelSummaryEdit();
        });
    },

    UpdateBADowntime: async function () {
        var rawPeriod = $('#PenaltyPeriod').val(); // contoh: "July 2025"
        var penaltyDate = null;


        if (rawPeriod) {
            var parts = rawPeriod.trim().split(" ");
            if (parts.length === 2) {
                var monthName = parts[0];
                var year = parts[1];
                var monthMap = {
                    "January": "01", "February": "02", "March": "03",
                    "April": "04", "May": "05", "June": "06",
                    "July": "07", "August": "08", "September": "09",
                    "October": "10", "November": "11", "December": "12"
                };
                var month = monthMap[monthName];
                if (month) {
                    penaltyDate = new Date(`${year}-${month}-01T00:00:00Z`).toISOString();
                } else {
                    console.error("Bulan tidak valid:", monthName);
                }
            }
        }

        var Dataform = {
            ID: $('#ID').val() || null,
            CompanyID: $('#CompanyID').val() || null,
            OperatorID: $('#OperatorID').val() || null,
            PenaltyAmount: ($('#PenaltyAmount').val() || '0').replace(/\./g, ''),
            PenaltyPeriod: penaltyDate || null,
            Remarks: $('#Remarks').val() || ''
        };
        
        API.UpdateBADownTime(Dataform).then(ResponseApi => {
            let message = ResponseApi.message;
            Common.Alert.Success(`${message}`, function () {
                window.location.reload();
            });
        }).catch(e => {
            Common.Alert.Error(e);
        }).finally(() => {
            //close ladda
        });
    }
}
function parseApiError(e) {
    return e?.cause?.errors?.[0] || e?.message || JSON.stringify(e) || "Terjadi kesalahan";
}

var Table = {
    Init: function () {
        var tblSummary = $('#tblSummary').DataTable({
            "filter": false,
            "destroy": true,
            "data": []
        });
        Table.Create();
    },
    Create: function () {
        var tbl = CreateTable({
            apiType: "RecTsel",
            endpoint: "/ReconcileInput/Grid",
            tableId: "#tblSummaryIndexReconcileInput",
            columns: ColumnBuilder([
                {
                    title: 'Action',
                    data: 'id',
                    orderable: false,
                    searchable: false,
                    render: function (data, type, row) {

                        const isDetail = row.reconcileStatus === 1;

                        const mainAction = isDetail
                            ? {
                                action: 'detail',
                                title: 'View Detail',
                                icon: 'fa-eye'
                            }
                            : {
                                action: 'edit',
                                title: 'Edit',
                                icon: 'fa-edit'
                            };

                        return `
                        <button
                            type="button"
                            class="btn btn-sm btn-primary action-btn me-1"
                            data-action="${mainAction.action}"
                            data-id="${row.id}"
                            title="${mainAction.title}">
                            <i class="fa ${mainAction.icon}"></i>
                        </button>

                        <button
                            type="button"
                            class="btn btn-sm btn-primary action-btn"
                            data-action="loghistory"
                            data-id="${row.id}"
                            title="Log History">
                            <i class="fa fa-history"></i>
                        </button>
                    `;
                    }
                },
                'soNumber',
                'companyInv',
                'customerInv',
                'recurringYear',
                'quarter',
                'productType',
                { data: 'startInvDate', type: 'datetime' },
                { data: 'endInvDate', type: 'datetime' },
                //{
                //    data: 'endInvDate',
                //    render: function (data) {
                //        return Common.Format.ConvertJSONDateTime(data);
                //    }
                //},
                //'submitReconcileDate',
                { data: 'submitReconcileDate', type: 'datetime' },
                'batch',
                'reconcileStatus',
                { data: 'createdDate', type: 'datetime' }
            ]),
            filter: () => ({
                CompanyInv: $("#fsCompany").val(),
                CustomerInv: $("#fsCustomer").val(),

                RecurringYear: $("#fsYear").val()
                    ? parseInt($("#fsYear").val())
                    : null,

                Quarter: $("#fsQuarter").val() 
                    ? parseInt($("#fsQuarter").val())
                    : null,

                ProductType: $("#fsProductType").val()
                    ? parseInt($("#fsProductType").val())
                    : null,

                BAPSType: $("#fsBAPSType").val(),

                StartInvPeriod: $("#fsStartInvPeriod").val(),
                EndInvPeriod: $("#fsEndInvPeriod").val(),
                StartReconcilePeriod: $("#fsStartSubmitReconcile").val(),
                EndReconcilePeriod: $("#fsEndSubmitReconcile").val(),

                Batch: $("#fsBatch").val()
                    ? parseInt($("#fsBatch").val()) 
                    : null,

                ReconcileStatus: $("#fsStatus").val()
                    ? parseInt($("#fsStatus").val())
                    : null
            }),
            order: [[1, 'desc']],
            excelCall: Table.ExportExcel,
        });
    },

    ExportExcel: function () {
        const CompanyInv = $("#fsCompany").val();
        const CustomerInv = $("#fsCustomer").val();
        const RecurringYear = $("#fsYear").val();
        const Quarter = $("#fsQuarter").val();
        const ProductType = $("#fsProductType").val();
        const BAPSType = $("#fsBAPSType").val();
        const StartInvPeriod = $("#fsStartInvPeriod").val();
        const EndInvPeriod = $("#fsEndInvPeriod").val();
        const StartReconcilePeriod = $("#fsStartSubmitReconcile").val();
        const EndReconcilePeriod = $("#fsEndSubmitReconcile").val();
        const Batch = $("#fsBatch").val();
        const ReconcileStatus = $("#fsStatus").val();
        

        const payload = {
            CompanyInv: CompanyInv ? btoa(CompanyInv) : null,
            CustomerInv: CustomerInv ? btoa(CustomerInv) : null,
            RecurringYear: RecurringYear || null,
            Quarter: Quarter || null,
            ProductType: ProductType ? btoa(ProductType) : null,
            BAPSType: BAPSType ? btoa(BAPSType) : null,
            StartInvPeriod: StartInvPeriod || null,
            EndInvPeriod: EndInvPeriod || null,
            StartReconcilePeriod: StartReconcilePeriod || null,
            EndReconcilePeriod: EndReconcilePeriod || null,
            Batch: Batch ? btoa(Batch) : null,
            ReconcileStatus: ReconcileStatus ? btoa(ReconcileStatus) : null
        };


        fetch("/Finance/ARD/BADownTime/ExportBADownTime", {
            method: "POST",
            headers: {
                "Content-Type": "application/json"
            },
            body: JSON.stringify(payload)
        })
            .then(response => {
                if (!response.ok) throw response;
                return response.blob(); // Assuming Excel is returned as blob
            })
            .then(blob => {
                // Trigger download
                const url = window.URL.createObjectURL(blob);
                const a = document.createElement("a");
                a.href = url;
                a.download = "Payment Deduction Document.xlsx";
                document.body.appendChild(a);
                a.click();
                a.remove();
                window.URL.revokeObjectURL(url);
            })
            .catch(async error => {
                let errorMsg = "Export failed.";
                if (error.json) {
                    const err = await error.json();
                    errorMsg = err.details || errorMsg;
                }
                alert(errorMsg);
            });
    }
}

var Binding = {
    FilterCompany: async function () {
        API.GetCompanyList().then(ResponseAPI => {
            $("#fsCompany").append("<option></option>");
            ResponseAPI.data.forEach(({ companyName }) => {
                $("#fsCompany").append(`<option>${companyName}</option>`);
            });
            $("#fsCompany").select2({ placeholder: "Select Company Invoice", width: "100%" });
        }).catch(error => {
            alert(error);
        }).finally(() => {
        });
    },
    FilterCustomer: async function () {
        API.GetOperatorList().then(ResponseAPI => {
            $("#fsCustomer").append("<option></option>");
            ResponseAPI.data.forEach(({ operatorId }) => {
                $("#fsCustomer").append(`<option>${operatorId}</option>`);
            });
            $("#fsCustomer").select2({ placeholder: "Select Customer Invoice", width: "100%" });
        }).catch(error => {
            alert(error);
        }).finally(() => {
        });
    },
    FilterYear: function () {

        const select = $("#fsYear");
        select.empty().append("<option></option>"); // placeholder kosong

        const currentYear = new Date().getFullYear();
        const startYear = currentYear - 3;
        const endYear = currentYear + 3;

        // Generate list tahun
        for (let year = startYear; year <= endYear; year++) {
            select.append(`<option value="${year}">${year}</option>`);
        }

        // Aktifkan select2
        select.select2({
            placeholder: "Select Year",
            width: "100%"
        });
    },
    FilterQuarter: function () {

        const select = $("#fsQuarter");
        select.empty().append("<option></option>"); // placeholder kosong

        const quarters = [
            { id: "1", text: "Quarter 1 (Q1)" },
            { id: "2", text: "Quarter 2 (Q2)" },
            { id: "3", text: "Quarter 3 (Q3)" },
            { id: "4", text: "Quarter 4 (Q4)" }
        ];

        quarters.forEach(q => {
            select.append(`<option value="${q.id}">${q.text}</option>`);
        });

        // Aktifkan select2
        select.select2({
            placeholder: "Select Quarter",
            width: "100%"
        });
    },
    FilterStatus: function () {

        const select = $("#fsStatus");
        select.empty().append("<option></option>"); // placeholder

        const statuses = [
            { id: 1, text: "Done" },
            { id: 2, text: "Hold" },
            { id: 3, text: "Reject" },
            { id: 4, text: "Update Amount" }
        ];

        statuses.forEach(s => {
            select.append(`<option value="${s.id}">${s.text}</option>`);
        });

        // Aktifkan select2
        select.select2({
            placeholder: "Select Status",
            width: "100%"
        });
    },
    FilterProductType: async function () {
        API.GetProductTypeList().then(ResponseAPI => {
            $("#fsProductType").append("<option></option>");

            ResponseAPI.data.forEach(({ product }) => {
                $("#fsCompany").append(`<option>${product}</option>`);
            });

            $("#fsProductType").select2({
                placeholder: "Select Product Type",
                width: "100%"
            });
        }).catch(error => {
            alert(error);
        }).finally(() => {
            // Close loader / ladda (jika ada)
        });
    },
    FilterBAPSType: async function () {
        API.GetBAPSTypeList().then(ResponseAPI => {
            $("#fsBAPSType").append("<option></option>");

            ResponseAPI.data.forEach(({ bapsType }) => {
                $("#fsBAPSType").append(`<option>${bapsType}</option>`);
            });

            $("#fsBAPSType").select2({
                placeholder: "Select BAPS Type",
                width: "100%"
            });
        }).catch(error => {
            alert(error);
        }).finally(() => {
        });
    }
}

var API = {
    GetLogReconcileInput: async function (id) {
        
        try {
            const ID = id;
            const response = await apiCall("RecTsel", `/ReconcileInput/${ID}`);
            return response;
        } catch (error) {
            throw error.cause.errors[0] || error;
        }
    },

    GetDetailGrid: async function (id) {
        debugger;
        try {
            const ID = id;
            const response = await apiCall("RecTsel", `/ReconcileInput/Grid/DetailGrid/${ID}`);
            return response;
        } catch (error) {
            throw error.cause.errors[0] || error;
        }
    },

    GetCompanyList: async function () {
        try {
            const response = await apiCall("TBIGSYSDB01_TBGARSystem", "/mstCompany");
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
    GetOperatorList: async function () {
        try {
            const responseData = await apiCall("TBIGSYSDB01_TBGARSystem", "/mstOperator");
            return responseData; // sudah berupa objek
        } catch (error) {
            throw error.cause?.errors?.[0] ?? error.message;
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
    GetReconcileDetail: async function (id) {
        return await apiCall(
            "RecTsel",
            `/ReconcileInput/Grid/${id}`,
            "GET"
        );
    },
    //ApiSaveEditGrid: async function (data) {
    //    debugger;
    //    try {
    //        const formdata = Helper.JSONToFormData(data);

    //        const response = await apiCall("RecTsel", "/ReconcileInput/ReconcileInputRequest/Update", "PUT", formdata);
    //        return response;
    //    } catch (error) {
    //        throw eerror.cause.errors[0];
    //    }
    //},
    ApiSaveEditGrid: async function (data) {
        try {
            const formData = Helper.JSONToFormData(data);

            return await apiCall(
                "RecTsel",
                "/ReconcileInput/ReconcileInputRequest/Update",
                "PUT",
                formData
            );
        } catch (error) {
            throw error?.cause?.errors?.[0] ?? error;
        }
    },

    UpdateBADownTime: async function (data) {
        try {
            const response = await apiCall("ARD", "/BADownTime/BADownTimeRequest/Update", "PUT", data);
            return response;
        } catch (error) {
            throw eerror.cause.errors[0];
        }
    },
}

var Helper = {
    DateTime: {
        initDatePicker: function (inputId, monthFieldId, yearFieldId, displayFieldId) {
            $('#' + inputId).datepicker({
                language: 'id',
                format: 'dd-mm-yyyy',
                autoclose: true,
                todayHighlight: true
            }).on('changeDate', function (e) {
                const selectedDate = e.date;
                const day = selectedDate.getDate();
                const month = selectedDate.getMonth(); // 0–11
                const year = selectedDate.getFullYear();

                const monthFormatted = selectedDate.toLocaleString('id-ID', { month: 'short' }).toUpperCase();
                const formattedDate = `${day.toString().padStart(2, '0')}-${monthFormatted}-${year}`;

                $('#' + monthFieldId).val(month + 1);
                $('#' + yearFieldId).val(year);
                $('#' + displayFieldId).val(formattedDate);
            });
        },

        initMonthYearPicker: function (inputId) {
            $('#' + inputId).datepicker({
                format: "mm-yyyy",
                startView: "months",
                minViewMode: "months",
                autoclose: true,
                language: 'id'
            });
        },
    },
    ValidateNumber: function (text) {
        let raw = text.value.replace(/[^0-9]/g, '');
        text.value = Helper.FormatThousands(raw);
    },
    FormatThousands: function (value) {
        return value.replace(/\B(?=(\d{3})+(?!\d))/g, ".");
    },

    //JSONToFormData: function () {
    //    let formData = new FormData();

    //    formData.append('id', $('#hdnTrxReconcileID').val());
    //    formData.append('SONumber',$('#tdSONumberEdit').text().trim());
    //    /* ============================
    //     * Tenant Information (Editable)
    //     * ============================ */
    //    formData.append('SiteIDCustomer', $('#txtSiteIDCustomerEdit').val());
    //    formData.append('SiteNameCustomer', $('#txtSiteNameCustomerEdit').val());
    //    formData.append('CompanyInvoice', $('#txtCompanyInvoiceEdit').val());
    //    formData.append('ReconcileDate', $('#txtReconcileDateEdit').val());

    //    /* ============================
    //     * Invoice Information (Editable)
    //     * ============================ */
    //    formData.append('MLANumber', $('#txtMLANumberEdit').val());

    //    /* ============================
    //     * Additional Information
    //     * ============================ */
    //    formData.append('LineOA', $('#txtLineOAEdit').val());
    //    formData.append('LineOAReff', $('#txtLineOAReffEdit').val());
    //    formData.append('RegionalCustomer', $('#txtRegionalCustomerEdit').val());
    //    formData.append('SOW', $('#txtSOWEdit').val());
    //    formData.append('POReffTsel', $('#txtPOReffTselEdit').val());
    //    formData.append('KeteranganPLN', $('#txtKeteranganPLNEdit').val());
    //    formData.append('KeteranganMBP', $('#txtKeteranganMBPEdit').val());

    //    /* ============================
    //     * Commercial Information
    //     * ============================ */
    //    formData.append('AmountInvoice', parseCurrency($('#tdAmountInvoice').val()));
    //    formData.append('AmountBaseLease', parseCurrency($('#tdAmountBaseLease').val()));
    //    formData.append('AmountAdditional', parseCurrency($('#tdAmountAdditional').val()));
    //    formData.append('AmountInflation', parseCurrency($('#tdAmountInflation').val()));
    //    formData.append('AmountService', parseCurrency($('#tdAmountService').val()));
    //    formData.append('AmountTotalProrate', parseCurrency($('#tdAmountTotalProrate').val()));
    //    formData.append('AmountDeduction', parseCurrency($('#tdAmountDeduction').val()));
    //    formData.append('AmountPenalty', parseCurrency($('#tdAmountPenalty').val()));
    //    formData.append(
    //        'AmountCustomerTotalProrate',
    //        parseCurrency($('#tdAmountCustomTotalProrate').val())
    //    );
    //    return formData;
    //},
    JSONToFormData: function (data) {
        const formData = new FormData();

        Object.keys(data).forEach(key => {
            if (data[key] !== null && data[key] !== undefined) {
                formData.append(key, data[key]);
            }
        });

        return formData;
    },



    Format: {
        NumberID: function (value) {
            return (value ?? 0).toLocaleString('id-ID');
        },
        DateID: function (value) {
            if (!value) return '-';
            return moment(value).format('DD-MM-YYYY');
        }
    }
}

var TableLogBAD = {
    Init: function () {
        var tblSummaryLogGrid = $('#tblSummaryLogGrid').dataTable({
            "filter": false,
            "destroy": true,
            "data": []
        });

        TableLogBAD.Search()
    },
    Search: function (id) {
        
        API.GetLogReconcileInput(id).then(ResponseApi => {
            var dataGrid = ResponseApi.data;

            var tblSummaryLogGrid = $("#tblSummaryLogGrid").DataTable({
                "orderCellsTop": true,
                "deferRender": true,
                "processing": true,
                "serverSide": true,
                "paging": true,
                "filter": false,
                "lengthMenu": [[10, 25, 50], ['10', '25', '50']],
                "destroy": true,
                "language": {
                    "emptyTable": "No data available in table"
                },
                "data": dataGrid,
                "buttons": [
                ],
                "order": [0, 'desc'], // ✅ Tambahkan baris 
                "columns": [
                    { /*6*/
                        data: 'createdDate', render: function (data) {
                            return Common.Format.ConvertJSONDateTime(data);
                        }
                    },
                    { data: "createdBy" },
                    { data: "remarks" },
                    { data: "status" },
                ],
                "columnDefs": [
                    { "targets": [0, 1, 2, 3], "className": "text-center" }
                ],
                "dom": "<'row' <'col-md-12'B>><'row'<'col-md-6 col-sm-12'l><'col-md-6 col-sm-12'f>r><'table-scrollable't><'row'<'col-md-5 col-sm-12'i><'col-md-7 col-sm-12'p>>",
                "fnDrawCallback": function () {
                },
                "autoWidth": false
            });
            
            const requestNumber = Array.isArray(dataGrid)
                ? (dataGrid.length > 0 ? dataGrid[0].requestNumber : '-')
                : dataGrid.requestNumber;

            $('#modalSONumber').text(requestNumber);
            $('#mdlLog').modal('show');
        }).catch(e => {
            Common.Alert.Error(parseApiError(e));
        }).finally(() => {
        });
    }
}

var TableDetail = {

    Detail: async function (id) {
        

        try {
            const response = await API.GetDetailGrid(id);

            if (!response || !response.data) {
                console.warn("Detail data not found");
                return;
            }
            const d = response.data[0]; // ⬅️ DATA BY ID (hasil hit ulang)
            
            //this.showPanel();
            $('#captionTitle').text("Detail Data");
            $('#panelSummaryView').fadeIn();
            $('#pnlSummary').hide();
            //this.renderDetail(d);
            
            const formatDateSafe = (value) => {
                if (!value) return '-';

                if (typeof value === 'string' && value.includes('/Date')) {
                    value = parseInt(value.replace(/[^0-9]/g, ''), 10);
                }

                const date = new Date(value);
                if (isNaN(date.getTime())) return '-';

                return date.toLocaleDateString('en-GB');
            };

            // ===============================
            // Tenant Information
            // ===============================
            $('#tdSONumber').text(d.length ?? '-');
            $('#tdSiteID').text(d.siteId ?? '-');
            $('#tdSiteName').text(d.siteName ?? '-');
            $('#tdSiteIDCustomer').text(d.siteIdCustomer ?? '-');
            $('#tdSiteNameCustomer').text(d.siteNameCustomer ?? '-');
            $('#tdCompanyAsset').text(d.companyAsset ?? '-');

            // ===============================
            // Invoice Information
            // ===============================
            $('#tdCompanyInvoice').text(d.companyInvoice ?? '-');
            $('#tdBapsType').text(d.bapsType ?? '-');
            $('#tdSIRO').text(d.siro ?? '-');
            $('#tdReconcileDate').text(formatDateSafe(d.reconcileDate));
            $('#tdRFIDate').text(formatDateSafe(d.rfiDate));
            $('#tdBAUKDate').text(formatDateSafe(d.baukDate));

            // ===============================
            // Location
            // ===============================
            $('#tdFOLength').text(d.foLength ?? '-');
            $('#tdRegion').text(d.region ?? '-');
            $('#tdProvince').text(d.province ?? '-');
            $('#tdResidence').text(d.residence ?? '-');
            $('#tdAddress').text(d.address ?? '-');

            // ===============================
            // Commercial
            // ===============================
            $('#tdPenaltyAmount').text(d.penaltyAmount ?? '-');
            $('#tdPenaltyPeriod').text(d.penaltyPeriod ?? '-');
            $('#tdRemarks').text(d.remarks ?? '-');

        } catch (error) {
            console.error("Failed to load detail:", error);
        }
    },

    Edit: async function (id) {
        try {
            const response = await API.GetDetailGrid(id);   

            if (!response || !response.data) {
                console.warn("Detail data not found");
                return;
            }
            const d = response.data[0]; 
                $('#captionTitle').text("Edit Reconcile Input");
                $('#panelSummaryEdit').fadeIn();
                $('#panelSummaryView').hide();
                $('#pnlSummary').hide();
            
            const formatDateSafe = (value) => {
                if (!value) return '-';

                if (typeof value === 'string' && value.includes('/Date')) {
                    value = parseInt(value.replace(/[^0-9]/g, ''), 10);
                }

                const date = new Date(value);
                if (isNaN(date.getTime())) return '-';

                return date.toLocaleDateString('en-GB').replace(/\//g, '-');
            };

            // ===============================
            // Tenant Information
            // ===============================
            $('#hdnTrxReconcileID').val(d.id);
            $('#tdSONumberEdit').text(d.soNumber ?? '-');
            $('#tdSiteIDEdit').text(d.siteID ?? '-');
            $('#tdSiteNameEdit').text(d.siteName ?? '-');
            $('#tdCompanyAssetEdit').text(d.companyAsset ?? '-');
            $('#tdBapsTypeEdit').text(d.bAPSType ?? '-');
            $('#tdSiteIDCustomerEdit').text(d.siteIDCustomer ?? '-');
            $('#tdSiteNameCustomerEdit').text(d.siteNameCustomer ?? '-');
            $('#tdSIROEdit').text(d.siro ?? '-');
            $('#tdFOLengthEdit').text(d.fOLength ?? '-');
            $('#tdRegionEdit').text(d.region ?? '-');
            $('#tdRFIDateEdit').text(formatDateSafe(d.rFIDate));
            $('#tdBAUKDateEdit').text(formatDateSafe(d.bAUKDate));
            $('#tdCompanyInvoiceEdit').text(d.companyInv ?? '-');
            $('#tdReconcileDateEdit').text(formatDateSafe(d.submitReconcileDate));
            $('#tdProvinceEdit').text(d.province ?? '-');
            $('#tdResidenceEdit').text(d.residence ?? '-');
            $('#tdAddressEdit').text(d.address ?? '-');

            // ===============================
            // Invoice Information
            // ===============================
            $('#tdInitialPONumberEdit').text(d.initialPONumber ?? '-');
            $('#tdCustomerInvoiceEdit').text(d.customerInv ?? '-');
            $('#tdCustomerAssetEdit').text(d.customerAsset ?? '-');
            $('#txtMLANumberEdit').text(d.mLANumber ?? '-');
            $('#tdInvoiceTermTypeEdit').text(d.term ?? '-');
            $('#tdTermEdit').text(d.term ?? '-');
            $('#tdStartLeaseDateEdit').text(formatDateSafe(d.startLeaseDate));
            $('#tdEndLeaseDateEdit').text(formatDateSafe(d.endLeaseDate));
            $('#tdStartInvoiceDateEdit').text(formatDateSafe(d.invoiceStartDate));
            $('#tdEndInvoiceDateEdit').text(formatDateSafe(d.invoiceEndDate));

            // ===============================
            // Additional Information
            // ===============================
            $('#txtLineOAEdit').text(d.lineOA ?? '-');
            $('#txtLineOAReffEdit').text(d.lineOAReff ?? '-');
            $('#txtRegionalCustomerEdit').text(d.RegionalCustomer ?? '-');
            $('#txtSOWEdit').text(d.SOW ?? '-');
            $('#txtPOReffTselEdit').text(d.POReffTSEL ?? '-');
            $('#txtKeteranganPLNEdit').text(d.KeteranganPLN ?? '-');
            $('#txtKeteranganMBPEdit').text(d.KeteranganMBP ?? '-');

            // ===============================
            // Commercial Information
            // ===============================
            $('#tdAmountInvoice').text(parseCurrency(d.invoiceAmount));
            $('#tdAmountBaseLease').text(parseCurrency(d.baseLeaseAmount));
            $('#tdAmountAdditional').text(parseCurrency(d.additionalAmount));
            $('#tdAmountInflation').text(parseCurrency(d.inflationAmount));
            $('#tdAmountService').text(parseCurrency(d.serviceAmount));
            $('#tdAmountTotalProrate').text(parseCurrency(d.totalProrate));
            $('#tdAmountDeduction').text(parseCurrency(d.deductionAmount));
            $('#tdAmountPenalty').text(parseCurrency(d.penaltyAmount));
            $('#tdAmountCustomTotalProrate').text(parseCurrency(d.customTotalProrate));

        } catch (error) {
            console.error("Failed to load detail:", error);
        }
    }

};


function parseCurrency(value) {
    if (value === undefined || value === null || value === '') {
        return '0';
    }

    return value
        .toString()
        .replace(/,/g, '')   // hapus ribuan
        .replace(/\s/g, ''); // hapus spasi
}

function blockPanelSummaryEdit() {
    $('#panelSummaryEdit').block({
        message: `
            <div class="d-flex align-items-center gap-2">
                <span class="spinner-border spinner-border-sm"></span>
                <span>Processing...</span>
            </div>
        `,
        css: {
            border: 'none',
            backgroundColor: 'transparent',
            color: '#fff'
        },
        overlayCSS: {
            backgroundColor: '#000',
            opacity: 0.4,
            cursor: 'wait'
        }
    });
}

function unblockPanelSummaryEdit() {
    $('#panelSummaryEdit').unblock();
}
