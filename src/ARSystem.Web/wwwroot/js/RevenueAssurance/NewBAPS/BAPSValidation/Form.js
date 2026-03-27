window.AppState = {
    ProductID: null,
    STIPID: null,
    CompanyID: null,
    CustomerID: null,
    DocumentBAPSName: null
};
const FormHelper = {
    formatToDatepicker(dateStr) {
        if (!dateStr) return "";

        const d = new Date(dateStr);
        if (isNaN(d)) return "";

        const day = String(d.getDate()).padStart(2, "0");
        const month = ["Jan", "Feb", "Mar", "Apr", "May", "Jun", "Jul", "Aug", "Sep", "Oct", "Nov", "Dec"][d.getMonth()];
        const year = d.getFullYear().toString().slice(-2);

        return `${day}-${month}-${year}`;
    },
    reverseFormatCurrency: function (value) {
        if (value === null || value === undefined || value === "" || value === "-")
            return null;

        value = value.toString().trim();

        value = value.replace(/,/g, "");

        var number = parseFloat(value);

        return isNaN(number) ? null : number;
    }

};

function toggleBaseLeaseByFO() {
    const dropFO =
        FormHelper.reverseFormatCurrency($('#tbDistanceCommercialForm').val()) || 0;

    if (dropFO > 0) {
        // FO aktif
        $('#tbDetailBaseLeasePriceFOForm').closest('.form-group').show();
        $('#tbDetailBaseLeasePriceForm').closest('.form-group').hide();
    } else {
        // FO tidak aktif
        $('#tbDetailBaseLeasePriceFOForm').closest('.form-group').hide();
        $('#tbDetailBaseLeasePriceForm').closest('.form-group').show();
    }
}



const FormControl = (() => {

    const init = async () => {
        const priceFields =
            '#tbDetailServicePriceForm, #tbCustomTotalAmountForm, #tbDetailInstallationAmountForm, #tbDetailBaseLeasePriceForm';

        $(priceFields)
            .on('input', function () {
                this.value = this.value.replace(/[^0-9,]/g, "");
            })
            .on('change', function () {
                let v = this.value;

                if (!v) {
                    this.value = "";
                    return;
                }

                v = v.replace(/,/g, "");

                let num = parseFloat(v);
                if (isNaN(num)) {
                    this.value = "";
                    return;
                }

                // Format US 1,000,000.00
                this.value = num.toLocaleString("en-US", {
                    minimumFractionDigits: 2,
                    maximumFractionDigits: 2
                });

            });

        $('#fiDetailUploadDocument').on('change', function () {
            const file = this.files[0];
            if (!file) return;

            const allowedType = "application/pdf";
            if (file.type !== allowedType) {
                Swal.fire({
                    icon: 'error',
                    title: 'Invalid File',
                    text: 'Only PDF files are allowed.'
                });
                $(this).val('');
                return;
            }

            const maxSize = 10 * 1024 * 1024;
            if (file.size > maxSize) {
                Swal.fire({
                    icon: 'error',
                    title: 'File Too Large',
                    text: 'Maximum file size is 10 MB.'
                });
                $(this).val('');
                return;
            }
        });

        $(document).on('click', '.lnk-doc', function (e) {
            e.preventDefault();

            let filePath = $(this).data('path');

            if (!filePath) {
                console.error("File path tidak ditemukan");
                return;
            }

            filePath = '/tbigsysdoc/' + filePath
                .replace(/\\/g, '/')
                .replace(/^\/+/, '');

            window.open(
                apiStorage("tbigsysdoc", filePath),
                '_blank'
            );
        });


        const qs = new URLSearchParams(window.location.search);
        const enc = qs.get("e");

        if (enc) {
            const bytes = CryptoJS.AES.decrypt(enc, "SECRET_KEY");
            const editObj = JSON.parse(bytes.toString(CryptoJS.enc.Utf8));
            const res = await APIForm.GetEditDetail(editObj.trxARSONumberGroupID);
            const d = res.data;

            AppState.ProductID = d.productID ?? null;
            AppState.STIPID = d.stipid ?? null;
            AppState.CompanyID = d.companyID ?? null;
            AppState.CustomerID = d.customerID ?? null;
            AppState.DocumentBAPSName = d.fileName ?? null;

            await Binding(d);
            bindEvents(d);
            FormEvent.ShowSplitBillDetail();
            FormEvent.EventCustomTotalAmout();
            FormEvent.EventDistanceCommercial();
            FormEvent.EventDateSync();
            FormEvent.EventGetTotalAmount();
            FormEvent.EventTriggerAmount();
            FormEvent.EventEditDocument(d.filePath);
        } else {
            let soData = null;
            const storedData = sessionStorage.getItem("selectedSOData"); // from SelectSONumber.js
            soData = JSON.parse(storedData);
            if (!storedData) {
                return;
            }
            AppState.ProductID = soData.productID ?? null;
            AppState.STIPID = soData.stipID ?? null;

            await Binding(soData);
            bindEvents(soData);
            FormEvent.ShowSplitBillDetail();
            FormEvent.EventCustomTotalAmout();
            FormEvent.EventDistanceCommercial();
            FormEvent.EventDateSync();
            FormEvent.EventGetTotalAmount();
            FormEvent.EventTriggerAmount();
            $("#ddlDetailInvoiceTermTypeForm").val("1").trigger("change");
        }
    };

    const Binding = async (d = {}) => {
        const { bapsTypeID, productID, customerID } = d;

        // ---------------------------------------------------------
        // 🔹 Show/Hide Groups
        // ---------------------------------------------------------
        const groupRules = [
            { cond: [45, 79, 83, 84].includes(productID), selector: ".groupTypeFO" },
            { cond: bapsTypeID == 3, selector: ".groupTypePower" },
            { cond: customerID?.trim() === "XL", selector: ".groupTypeXL" },
            { cond: customerID?.trim() === "TSEL", selector: ".groupTypeTSEL" }
        ];

        // hide semua kecuali STIP10 (STIP10 selalu tampil)
        $(".groupTypePower, .groupTypeFO, .groupTypeXL, .groupTypeTSEL").hide();
        groupRules.forEach(g => g.cond && $(g.selector).show());

        // ===============================
        // STIP10 
        // ===============================
        $(".groupTypeSTIP10").show();

        if (d.stipid != 10) {
            $("#cbDetailInstallationFeeForm, #cbDetailProrateFormulationForm").prop("disabled", true);
            $(".groupTypeSTIP10").css({ opacity: 0.6 });
        } else {
            $("#cbDetailInstallationFeeForm, #cbDetailProrateFormulationForm").prop("disabled", false);
            $(".groupTypeSTIP10").css({ opacity: 1, cursor: "default" });
        }

        // ======================================================
        // 🔹 Allowed TERM values
        // ======================================================
        const allowedTerm = [0, 1, 5, 10];
        let lastTerm = 0;

        // ======================================================
        // 🔹 Disable end lease di awal page load
        // ======================================================
        $('#dpDetailEndLeaseDateForm').prop('disabled', true);

        // ======================================================
        // 🔹 Start Lease → Enable End Lease + Auto Calculate
        // ======================================================
        $('#dpDetailStartLeaseDateForm').on('changeDate', function () {
            const start = $(this).datepicker('getDate');

            if (!start) {
                $('#dpDetailEndLeaseDateForm').val('').prop('disabled', true);
                return;
            }

            $('#dpDetailEndLeaseDateForm').prop('disabled', false);
            calculateEndLease();
        });

        // ======================================================
        // 🔹 End Lease Validation
        // ======================================================
        $('#dpDetailEndLeaseDateForm').on('changeDate', function () {
            const start = $('#dpDetailStartLeaseDateForm').datepicker('getDate');
            const end = $(this).datepicker('getDate');

            // 🔹 Jika end date kosong, hentikan validasi
            if (!end) return;

            if (start && end < start) {
                Swal.fire({
                    icon: 'warning',
                    title: 'Invalid Date Range',
                    text: 'End date cannot be earlier than start date.'
                });
                $(this).datepicker('setDate', null);
            }
        });

        // ======================================================
        // 🔹 TERM: Spinner + Keyboard + Manual Input Control
        // ======================================================
        $("#dpDetailTermForm").val(10);

        $('#dpDetailTermForm')
            .on('focus', function () {
                lastTerm = parseInt($(this).val()) || 0;
            })
            .on('input', function () {
                let current = parseInt($(this).val());

                if (isNaN(current)) {
                    $(this).val(lastTerm);
                    return;
                }

                const idx = allowedTerm.indexOf(lastTerm);
                let newVal = lastTerm;

                if (current > lastTerm && idx < allowedTerm.length - 1) {
                    newVal = allowedTerm[idx + 1];
                } else if (current < lastTerm && idx > 0) {
                    newVal = allowedTerm[idx - 1];
                }

                $(this).val(newVal);
                lastTerm = newVal;

                calculateEndLease();
            })
            .on('keydown', function (e) {
                let current = parseInt($(this).val()) || 0;
                let idx = allowedTerm.indexOf(current);

                if (e.key === "ArrowUp") {
                    e.preventDefault();
                    if (idx < allowedTerm.length - 1) {
                        $(this).val(allowedTerm[idx + 1]).trigger("input");
                    }
                }

                if (e.key === "ArrowDown") {
                    e.preventDefault();
                    if (idx > 0) {
                        $(this).val(allowedTerm[idx - 1]).trigger("input");
                    }
                }
            });

        // ======================================================
        // 🔹 Function Hitung End Lease
        // ======================================================
        function calculateEndLease() {
            const start = $('#dpDetailStartLeaseDateForm').datepicker('getDate');
            const term = parseInt($('#dpDetailTermForm').val());

            if (!start || isNaN(term)) return;

            const end = new Date(start);
            end.setFullYear(end.getFullYear() + term);
            end.setDate(end.getDate() - 1);

            $('#dpDetailEndLeaseDateForm').datepicker('setDate', end);
            $('#dpDetailEndFirstInvoiceForm').datepicker('setDate', end);

        }

        // ======================================================
        // 🔹 First Invoice Date Validation
        // ======================================================
        $('#dpDetailEndFirstInvoiceForm').on('changeDate', function () {
            const start = $('#dpDetailStartFirstInvoiceForm').datepicker('getDate');
            const end = $('#dpDetailEndFirstInvoiceForm').datepicker('getDate');

            if (!end) return;

            if (start && end < start) {
                Swal.fire({
                    icon: 'warning',
                    title: 'Invalid Date Range',
                    text: 'End date cannot be earlier than start date.'
                });

                // Reset end date
                $('#dpDetailEndFirstInvoiceForm').datepicker('setDate', null);
            }
        });


        // Event ketika Invoice Term Type berubah
        $("#ddlDetailInvoiceTermTypeForm").on("change", function () {
            const selected = $(this).val();
            const startDateStr = $("#dpDetailStartFirstInvoiceForm").val();

            if (!startDateStr) return;

            const startDate = $("#dpDetailStartFirstInvoiceForm").datepicker("getDate");
            if (!startDate) return;

            let endDate = new Date(startDate);

            // Rule sesuai pilihan
            if (selected == "1") {
                endDate.setMonth(endDate.getMonth() + 1); // +1 bulan
            } else if (selected == "2") {
                endDate.setMonth(endDate.getMonth() + 3); // +3 bulan
            } else if (selected == "3") {
                endDate.setFullYear(endDate.getFullYear() + 1); // +1 tahun
            }

            // Update End Date
            // Kurangi 1 hari dari endDate
            endDate.setDate(endDate.getDate() - 1);

            $("#dpDetailEndFirstInvoiceForm")
                .datepicker("setDate", endDate)
                .val(Common.Format.ConvertJSONDate(endDate));

        });

        // Event ketika Start Date berubah → otomatis update End Date juga
        $("#dpDetailStartFirstInvoiceForm").on("changeDate", function () {
            $("#ddlDetailInvoiceTermTypeForm").trigger("change");
        });

        // ---------------------------------------------------------
        // 🔹 Helper Binding
        // ---------------------------------------------------------
        const setText = (id, val) => $(id).text(val ?? "-");
        const setVal = (id, val) => $(id).val(val ?? "");

        // ---------------------------------------------------------
        // 🔹 Tenant Info
        // ---------------------------------------------------------
        const tenantMap = {
            "#detailSONumber": d.soNumber,
            "#detailCompanyName": d.companyName,
            /*        "#detailCompanyID": d.companyID,*/
            "#detailCustomerID": d.customerID,
            "#detailProduct": d.product,
            "#detailSiteIDTBG": d.siteID,
            "#detailSiteName": d.siteName,
            "#detailSTIPCategory": d.stipCategory,
            "#detailFOLength": d.foLength,
        };
        Object.entries(tenantMap).forEach(([k, v]) => setText(k, v));

        // ---------------------------------------------------------
        // 🔹 BAPS Information
        // ---------------------------------------------------------
        const bapsMap = {
            "#tbBAPSTypeForm": d.bapsType,
            "#tbSIROForm": d.siro,
            "#dpDetailStartLeaseDateForm": Common.Format.ConvertJSONDate(d.startLeaseDate),
            "#dpDetailStartFreeRentForm": Common.Format.ConvertJSONDate(d.startFreeRent),
            "#dpDetailBAPSDateForm": Common.Format.ConvertJSONDate(d.bapsDate),
            "#tbDetailSiteIDCustomerForm": d.siteIDCustomer,
            "#tbDetailSiteNameCustomerForm": d.siteNameCustomer,
            "#tbDetailRemarkForm": d.remark,
            "#dpDetailEndLeaseDateForm": Common.Format.ConvertJSONDate(d.endLeaseDate),
            "#dpDetailEndFreeRentForm": Common.Format.ConvertJSONDate(d.endFreeRent),
            "#tbDetailBAPSNoForm": d.bapsNumber,
        };
        Object.entries(bapsMap).forEach(([k, v]) => setVal(k, v));

        // ---------------------------------------------------------
        // 🔹 First Invoice
        // ---------------------------------------------------------
        const invoiceMap = {
            /*            "#ddlDetailInvoiceTermTypeForm": d.mstRAInvoiceTermTypeID,*/
            "#ddlDetailCompanyInvoiceForm": d.companyInvoiceID,
            "#dpDetailStartFirstInvoiceForm": Common.Format.ConvertJSONDate(d.firstInvoiceStartDate),
            "#ddlDetailBaseLeaseCurrencyForm": d.baseLeaseCurrency,
            "#ddlDetailServiceCeurrencyForm": d.serviceCurrency,
            "#dpDetailOASignDateForm": Common.Format.ConvertJSONDate(d.oaSignDate),
            "#tbDetailOANumberForm": d.oaNumber,
            "#ddlDetailCustomerInvoiceForm": d.customerInvoiceID,
            "#dpDetailEndFirstInvoiceForm": Common.Format.ConvertJSONDate(d.firstInvoiceEndDate),
            "#tbDetailBaseLeasePriceForm": Common.Format.CommaSeparationUS(d.baseLeasePrice),
            "#tbDetailServicePriceForm": Common.Format.CommaSeparationUS(d.servicePrice),
            "#tbDetailRequestNumberBasicForm": d.requestNumberBasic,
            "#tbDetailRequestNumberOMForm": d.requestNumberOM,
            "#tbDetailTotalBaseLeasePriceForm": d.totalBaseLeasePrice,
            "#tbDetailTotalAmountForm": Common.Format.CommaSeparationUS(d.totalAmount),
            "#tbCustomTotalAmountForm": Common.Format.CommaSeparationUS(d.customTotalAmount),
            "#tbSIROForm": d.SIRO,
        };
        Object.entries(invoiceMap).forEach(([k, v]) => setVal(k, v));

        // ---------------------------------------------------------
        // 🔹 Switches
        // ---------------------------------------------------------
        await bindSwitchLabel("#cbDetailProrateFormulationForm", "#switchLabel");

        await bindSwitchLabel("#cbDetailInstallationFeeForm", "#slDetailInstallationFeeForm", isChecked => {
            $(".InstallationAmount").toggle(isChecked);
        });

        // ---------------------------------------------------------
        // 🔹 Load Dropdowns & Other Data
        // ---------------------------------------------------------
        await LoadBAPSType(bapsTypeID);
        await LoadSIRO(d.siro);
        await InvoiceTermType(d.mstRAInvoiceTermTypeID);
        await PowerType();
        await LoadCurrencyDropdowns(d.baseLeaseCurrency, d.serviceCurrency, d.baseLeaseFOCurrency);
        await CustomerInvoice(d.customerInvoiceID);
        await CompanyInvoice(d.companyInvoiceID);
        if (!d.servicePrice) {
            await LoadBasePrice(d.soNumber);
        }
        await LoadDetailFO(d.soNumber);

        // ---------------------------------------------------------
        // 🔹 Datepicker Init
        // ---------------------------------------------------------
        const datepickerOptions = {
            format: 'dd-M-yyyy',
            autoclose: true,
            todayHighlight: true
        };

        const datePickerFields = [
            "#dpDetailStartLeaseDateForm",
            "#dpDetailStartFreeRentForm",
            "#dpDetailBAPSDateForm",
            "#dpDetailEndLeaseDateForm",
            "#dpDetailEndFreeRentForm",
            "#dpDetailStartFirstInvoiceForm",
            "#dpDetailEndFirstInvoiceForm",
            "#dpDetailStartDateFirstSplitForm",
            "#dpDetailEndDateFirstSplitForm",
            "#dpDetailStartDateLastSplitForm",
            "#dpDetailEndDateLastSplitForm",

            "#dpDetailOASignDateForm",
        ].join(", ");

        $(datePickerFields).datepicker({
            format: 'dd-M-yyyy',
            autoclose: true,
            todayHighlight: true
        });


        $(datePickerFields).datepicker(datepickerOptions);
    };

    const bindSwitchLabel = async (switchSelector, labelSelector, extraAction = null) => {
        const $switch = $(switchSelector);
        const $label = $(labelSelector);

        const updateLabel = (triggeredByChange = false) => {
            const isChecked = $switch.is(":checked");
            $label.text(isChecked ? "Yes" : "No");
            if (extraAction && triggeredByChange) extraAction(isChecked);
        };

        updateLabel(true);

        $switch.off("change").on("change", function () {
            updateLabel(true);
        });
    };

    async function LoadSIRO(selectedSIRO) {
        const $siroSelect = $('#ddlDetailSIROForm');

        $siroSelect.empty().append('<option value="">Select SIRO</option>');

        const siroOptions = [0, 1, 2, 3];

        siroOptions.forEach(siro => {
            $siroSelect.append(`<option value="${siro}">${siro}</option>`);
        });

        if (selectedSIRO !== undefined && selectedSIRO !== null) {
            $siroSelect.val(selectedSIRO).trigger('change');
        }

        $siroSelect.prop('disabled', true);

        if ($siroSelect.data('select2')) $siroSelect.select2('destroy');
        $siroSelect.select2({ placeholder: "Select SIRO", width: "100%" });
    }

    async function LoadBAPSType(selectedBAPSTypeID) {
        try {
            const response = await API.GetDdlBAPSType();
            const $bapsTypeSelect = $('#ddlDetailBAPSTypeForm');

            $bapsTypeSelect.empty().append('<option value="">Select BAPS Type</option>');

            (response.data || []).forEach(baps => {
                $bapsTypeSelect.append(
                    `<option value="${baps.id}">${baps.bapsType}</option>`
                );
            });

            if ($bapsTypeSelect.data('select2')) $bapsTypeSelect.select2('destroy');
            $bapsTypeSelect.select2({ placeholder: "Select BAPS Type", width: "100%" });

            if (selectedBAPSTypeID) {
                $bapsTypeSelect.val(selectedBAPSTypeID).trigger('change');
            }

            $bapsTypeSelect.prop('disabled', true);

        } catch (error) {
            console.error('Error loading BAPS types:', error);
            alert(error);
        }
    }

    async function InvoiceTermType(selectedValue) {
        APIForm.GetDdlInvoiceTermType().then(ResponseAPI => {
            const $invoiceTermType = $('#ddlDetailInvoiceTermTypeForm');
            $invoiceTermType.empty().append('<option value="">Select Invoice Term Type</option>');

            (ResponseAPI.data || []).forEach(item => {
                $invoiceTermType.append(
                    `<option value="${item.id}">${item.description}</option>`
                );
            });

            if ($invoiceTermType.data('select2')) $invoiceTermType.select2('destroy');
            $invoiceTermType.select2({ placeholder: "Select Invoice Term Type", width: "100%" });

            if (selectedValue) {
                $invoiceTermType.val(selectedValue).trigger("change");
            }

        }).catch(error => {
            console.error('Error loading Invoice Term Type:', error);
            alert(error);
        });
    }

    async function PowerType() {
        APIForm.GetDdlPowerType().then(ResponseAPI => {
            const $powerType = $('#ddlDetailPowerTypeForm');
            $powerType.empty().append('<option value="">Select Power Type</option>');

            (ResponseAPI.data || []).forEach(item => {
                $powerType.append(
                    `<option value="${item.id}">${item.powerType}</option>`
                );
            });

            if ($powerType.data('select2')) $powerType.select2('destroy');
            $powerType.select2({ placeholder: "Select Power Type", width: "100%" });

        }).catch(error => {
            console.error('Error loading Power Type:', error);
            alert(error);
        });
    }

    async function CustomerInvoice(selectedCustomerId) {
        APIForm.GetDdlCustomerInvoice().then(ResponseAPI => {
            const $CustomerInvoice = $('#ddlDetailCustomerInvoiceForm');
            $CustomerInvoice.empty().append('<option value="">Select Customer Invoice</option>');

            (ResponseAPI.data || []).forEach(item => {
                $CustomerInvoice.append(
                    `<option value="${item.operatorId.trim()}">${item.operator}</option>`
                );
            });

            if (selectedCustomerId) {
                $CustomerInvoice.val(selectedCustomerId).trigger('change');
            }

            if ($CustomerInvoice.data('select2')) $CustomerInvoice.select2('destroy');
            $CustomerInvoice.select2({ placeholder: "Select Customer Invoice", width: "100%" });

        }).catch(error => {
            console.error('Error loading Customer Invoice:', error);
            alert(error);
        });
    }

    async function CompanyInvoice(selectedCompanyId) {
        APIForm.GetDdlCompanyInvoice().then(ResponseAPI => {
            const $CompanyInvoice = $('#ddlDetailCompanyInvoiceForm');
            $CompanyInvoice.empty().append('<option value="">Select Company Invoice</option>');

            (ResponseAPI.data || []).forEach(item => {
                $CompanyInvoice.append(
                    `<option value="${item.companyAlias}">${item.companyName}</option>`
                );
            });

            if (selectedCompanyId) {
                $CompanyInvoice.val(selectedCompanyId).trigger('change');
            }

            if ($CompanyInvoice.data('select2')) $CompanyInvoice.select2('destroy');
            $CompanyInvoice.select2({ placeholder: "Select Company Invoice", width: "100%" });

        }).catch(error => {
            console.error('Error loading Company Invoice:', error);
            alert(error);
        });
    }

    async function LoadDetailFO(SONumber) {
        try {
            const ResponseAPI = await APIForm.GetDetailFO(SONumber);

            if (!ResponseAPI || ResponseAPI.statusCode !== 200 || !ResponseAPI.data) {
                alert("Failed to load detail FO.");
                return;
            }
            const data = ResponseAPI.data;

            $("#tbDetailBaseLeasePriceFOForm").val(Common.Format.CommaSeparationUS(data.baseLeasePriceFO ?? 0));
            $("#tbDetailDistanceFOForm").val(data.foLength ?? 0);
            $("#tbDistanceCommercialForm").val(data.foLength ?? 0);
            toggleBaseLeaseByFO();
        } catch (error) {
            console.error("Error loading  Detail FO", error);
            alert("Failed to load Detail FO.");
        }
    }

    async function LoadBasePrice(SONumber) {
        try {
            const ResponseAPI = await APIForm.GetDetailBasePrice(SONumber);
            if (ResponseAPI && ResponseAPI.data) {
                const data = ResponseAPI.data;
                $("#tbDetailBaseLeasePriceForm").val(Common.Format.CommaSeparationUS(data.first5Year || ""));
                $("#tbDetailServicePriceForm").val(Common.Format.CommaSeparationUS(data.omPrice || ""));
            } else {
                console.warn("No data returned from API.");
            }

        } catch (error) {
            console.error("Error loading Company Invoice:", error);
            alert("Failed to load Company Invoice data.");
        }
    }

    async function LoadCurrencyDropdowns(baseLeaseCurrency, serviceCurrency, baseleaseFOCurrency) {
        const currencies = ['IDR', 'USD'];

        const dropdowns = [
            { id: "#ddlDetailBaseLeaseCurrencyForm", value: baseLeaseCurrency },
            { id: "#ddlDetailServiceCurrencyForm", value: serviceCurrency },
            { id: "#ddlDetailBaseLeaseFOCurrencyForm", value: baseleaseFOCurrency }
        ];

        dropdowns.forEach(d => {
            const $select = $(d.id);

            $select.empty().append('<option value="">Select</option>');
            currencies.forEach(c => $select.append(`<option value="${c}">${c}</option>`));

            if ($select.data('select2')) $select.select2('destroy');
            $select.select2({ placeholder: "Select Currency", width: "100%" });

            if (d.value) {
                $select.val(d.value).trigger('change');
            } else {
                $select.val("IDR").trigger('change');
            }
        });
    }


    // 🔹 Event Binding
    const bindEvents = (d = {}) => {
        $(document).off("click", "#btnViewDetailTenant").on("click", "#btnViewDetailTenant", async function () {
            var $btn = $(this);
            $btn.prop("disabled", true);
            $("#detailSONumberForm").text(d.soNumber || "-");
            $("#detailSiteIDTBGForm").text(d.siteID || "-");
            $("#detailCompanyIDForm").text(d.companyID || "-");
            $("#detailCompanyNameForm").text(d.companyName || "-");
            $("#detailCustomerIDForm").text(d.customerID || "-");
            $("#detailSiteNameForm").text(d.siteName || "-");
            $("#detailProductForm").text(d.product || "-");
            $("#detailSTIPCategoryForm").text(d.stipCategory || "-");
            $("#detailPONumberForm").text(d.poNumber || "-");
            $("#detailBAUKNumberForm").text(d.baukNumber || "-");

            $("#detailBAUKDateForm").text(
                d.baukDate ? Common.Format.ConvertJSONDate(d.baukDate) : "-"
            );

            $("#detailMLANumberForm").text(d.mlaNumber || "-");
            $("#detailMLADateForm").text(
                d.mlaDate ? Common.Format.ConvertJSONDate(d.mlaDate) : "-"
            );

            //const soNumber = "0010000880011";    // mockup dulu
            //const siteID = "1648862007";     // mockup dulu
            //const customer = "TSEL";  // mockup dulu
            const soNumber = d.soNumber;    // mockup dulu
            const siteID = d.siteID;     // mockup dulu
            const customer = d.customerID;  // mockup dulu

            try {
                const $baukTable = $("#baukDocumentTableBody");
                const $additionalTable = $("#additionalSupportTableBody");

                $baukTable.html(`<tr><td colspan="2" class="text-center">Loading...</td></tr>`);
                $additionalTable.html(`<tr><td colspan="2" class="text-center">Loading...</td></tr>`);

                const baukData = await APIForm.GetDetailDataBAUKDocument(soNumber, siteID, customer);
                $baukTable.empty();
                if (baukData) {
                    $.each(baukData.data, function (i, doc) {
                        const fileLink = doc.linkFile.replace(/\\/g, '/');
                        $baukTable.append(`
                        <tr>
                            <td>
                                <div style="overflow-x:auto; white-space:nowrap;">
                                    ${doc.docName}
                                </div>
                            </td>
                            <td>
                                <div style="overflow-x:auto; white-space:nowrap;">
                                    ${doc.fileName}
                                </div>
                            </td>
                            <td class="text-center">
                                <a href="#"
                                   class="btn btn-sm btn-primary lnk-doc"
                                   data-path="${doc.linkFile}"
                                   title="Download">
                                    <i class="fa fa-download"></i>
                                </a>
                            </td>
                        </tr>
                        `);

                    });

                } else {
                    $baukTable.html(`<tr><td colspan="3" class="text-center">No Data</td></tr>`);
                }

                const supportData = {
                    data: [
                        { docName: "SupportDoc1_LongName_Example.pdf", fileName: "SupportDoc1.pdf", linkFile: "/files/SupportDoc1.pdf" },
                        { docName: "SupportDoc2.pdf", fileName: "SupportDoc2.pdf", linkFile: "/files/SupportDoc2.pdf" },
                        { docName: "SupportDoc3_LongName_Example.pdf", fileName: "SupportDoc3.pdf", linkFile: "/files/SupportDoc3.pdf" }
                    ]
                };
                $additionalTable.empty();
                if (supportData) {
                    $.each(supportData.data, function (i, sup) {
                        const fileLink = sup.linkFile;
                        $additionalTable.append(`
                            <tr>
                                <td>
                                    <div style="overflow-x:auto; white-space:nowrap;">
                                        ${sup.docName}
                                    </div>
                                </td>
                                <td>
                                    <div style="overflow-x:auto; white-space:nowrap;">
                                        ${sup.fileName}
                                    </div>
                                </td>
                                <td class="text-center">
                                    <a href="${fileLink}" target="_blank" class="btn btn-sm btn-primary" title="Download">
                                        <i class="fa fa-download"></i>
                                    </a>
                                </td>
                            </tr>
                        `);
                    });
                } else {
                    $additionalTable.html(`<tr><td colspan="2" class="text-center">No Data</td></tr>`);
                }

                $("#modalTenantDetail").modal("show");

            } catch (error) {
                console.error(error);
                alert("Gagal mengambil data!");
            } finally {
                $btn.prop("disabled", false);
            }
        });
    };

    return {
        Init: init
    };

})();

const FormEvent = {
    ShowSplitBillDetail: function () {
        $("#cbDetailSplitBillForm").on("change", function () {
            const $split = $("#detailSplitBill");
            const isChecked = $(this).is(":checked");

            if (isChecked) {
                $split
                    .stop(true, true)
                    .slideDown(250, function () {
                        this.offsetHeight;
                        window.dispatchEvent(new Event('resize'));
                    });
            } else {
                $split
                    .stop(true, true)
                    .slideUp(200, function () {
                        this.offsetHeight;
                        window.dispatchEvent(new Event('resize'));
                    });
            }
        });
    },

    EventCustomTotalAmout: async function () {
        $("#btnRefreshCustomTotalAmount, #btnSaveCustomTotalAmount").hide();

        $("#btnEditCustomTotalAmount").on("click", function () {
            $("#tbCustomTotalAmountForm").prop("disabled", false);
            $("#btnEditCustomTotalAmount").hide();
            $("#btnRefreshCustomTotalAmount, #btnSaveCustomTotalAmount").show();
        });

        $("#btnRefreshCustomTotalAmount").on("click", function () {
            const originalValue = $("#tbDetailTotalAmountForm").val();
            $("#tbCustomTotalAmountForm").val(originalValue);

            $("#tbCustomTotalAmountForm").prop("disabled", true);
            $("#btnEditCustomTotalAmount").show();
            $("#btnRefreshCustomTotalAmount, #btnSaveCustomTotalAmount").hide();
        });

        $("#btnSaveCustomTotalAmount").off("click").on("click", async function () {
            const result = await Swal.fire({
                title: "Custom Total Amount Needs Approval",
                text: "Before continue to the next process, you have to wait approval for amount adjustment",
                icon: "warning",
                showCancelButton: true,
                confirmButtonText: "Yes",
                cancelButtonText: "Cancel",
                reverseButtons: true
            });

            $("#tbCustomTotalAmountForm").prop("disabled", true);
            $("#btnEditCustomTotalAmount").show();
            $("#btnRefreshCustomTotalAmount, #btnSaveCustomTotalAmount").hide();

            if (!result.isConfirmed) {
                const originalValue = $("#tbDetailTotalAmountForm").val();
                $("#tbCustomTotalAmountForm").val(originalValue);
                return;
            }

            try {
                const customAmount = $("#tbCustomTotalAmountForm").val();
                Swal.fire({
                    icon: "success",
                    title: "Success",
                    text: "Custom amount saved. Waiting for approval.",
                    showConfirmButton: false
                });

            } catch (error) {
                console.error("Error saving custom amount:", error);
                Swal.fire({
                    icon: "error",
                    title: "Error",
                    text: "Failed to save custom amount.",
                });
            }
        });
    },

    EventDistanceCommercial: async function () {
        $("#btnRefreshDistanceCommercial, #btnSaveDistanceCommercial").hide();

        let originalValue = $("#tbDistanceCommercialForm").val();

        $("#btnEditDistanceCommercial").off("click").on("click", function () {
            originalValue = $("#tbDistanceCommercialForm").val();
            $("#tbDistanceCommercialForm").prop("disabled", false);
            $("#btnEditDistanceCommercial").hide();
            $("#btnRefreshDistanceCommercial, #btnSaveDistanceCommercial").show();
        });

        $("#btnRefreshDistanceCommercial").off("click").on("click", function () {
            $("#tbDistanceCommercialForm").val(originalValue);
            $("#tbDistanceCommercialForm").prop("disabled", true);
            $("#btnEditDistanceCommercial").show();
            $("#btnRefreshDistanceCommercial, #btnSaveDistanceCommercial").hide();
        });

        $("#btnSaveDistanceCommercial").off("click").on("click", async function () {
            const value = $("#tbDistanceCommercialForm").val();
            /* const SONumber = "0030245600031"; // contoh*/
            const SONumber = $("#detailSONumber").text();
            const params = {
                SONumber: SONumber,
                Distance: FormHelper.reverseFormatCurrency(value) || 0
            };

            try {
                const response = await APIForm.UpdateDetailDistanceCommercial(params);

                if (response && response.statusCode === 200) {
                    Swal.fire({
                        icon: "success",
                        title: "Berhasil",
                        text: "Data berhasil disimpan.",
                    });

                    originalValue = value;
                    $("#tbDistanceCommercialForm").prop("disabled", true);
                    $("#btnEditDistanceCommercial").show();
                    $("#btnRefreshDistanceCommercial, #btnSaveDistanceCommercial").hide();

                    toggleBaseLeaseByFO();
                    FormEvent.EventGetTotalAmount();
                }
                else {
                    Swal.fire({
                        icon: "error",
                        title: "Gagal",
                        text: response.message || "Gagal menyimpan data.",
                    });
                }
            } catch (err) {
                console.error(err);
                Swal.fire({
                    icon: "error",
                    title: "Error",
                    text: err.message || "Terjadi kesalahan saat menyimpan data.",
                });
            }
        });
    },

    EventDateSync: async function () {

        // ===============================
        // ELEMENT REFERENCES
        // ===============================
        const $startLeaseDate = $("#dpDetailStartLeaseDateForm");
        const $endLeaseDate = $("#dpDetailEndLeaseDateForm");

        const $firstInvoice = $("#dpDetailStartFirstInvoiceForm");
        const $endFirstInvoice = $("#dpDetailEndFirstInvoiceForm");

        const $splitCheckbox = $("#cbDetailSplitBillForm");

        const $splitStart = $("#dpDetailStartDateFirstSplitForm");
        const $endFirstSplit = $("#dpDetailEndDateFirstSplitForm");
        const $startLastSplit = $("#dpDetailStartDateLastSplitForm");
        const $splitEnd = $("#dpDetailEndDateLastSplitForm");

        const $amountFirst = $("#tbDetailInvoiceAmountFirstSplitForm");
        const $amountLast = $("#tbDetailInvoiceAmountLastSplitForm");

        // ===============================
        // HELPERS
        // ===============================
        const getDate = ($el) => $el.datepicker("getDate");

        const setDate = ($el, dateValue) => {
            if (!dateValue) {
                $el.datepicker("update", "");
                return;
            }

            const dateObj = dateValue instanceof Date
                ? dateValue
                : new Date(dateValue);

            if (isNaN(dateObj.getTime())) {
                $el.datepicker("update", "");
                return;
            }

            // FORMAT PAKAI COMMON (dd-M-yyyy)
            const formattedDate = Common.Format.ConvertJSONDate(dateObj);

            // SET SEBAGAI STRING → FORMAT TIDAK BALIK mm/dd/yyyy
            $el.datepicker("update", formattedDate);
        };



        const resetSplitAmounts = () => {
            $amountFirst.val(0);
            $amountLast.val(0);
        };

        // ===============================
        // SPLIT DATE LOGIC
        // ===============================
        const updateStartLastSplit = () => {
            if (!$splitCheckbox.is(":checked")) {
                setDate($startLastSplit, null);
                return;
            }

            const leaseStart = getDate($startLeaseDate);
            const leaseEnd = getDate($endLeaseDate);
            const endFirst = getDate($endFirstSplit);

            if (!leaseStart || !leaseEnd || !endFirst) {
                setDate($startLastSplit, null);
                return;
            }

            if (endFirst < leaseStart || endFirst >= leaseEnd) {
                alert("Invalid Range Date!");

                setDate($endFirstSplit, null);
                setDate($startLastSplit, null);
                resetSplitAmounts();
                return;
            }

            const startLast = new Date(endFirst);
            startLast.setDate(startLast.getDate() + 1);

            setDate($startLastSplit, startLast);
        };

        // ===============================
        // EVENTS - LEASE DATE
        // ===============================
        $startLeaseDate.on("changeDate", function () {
            const startDate = getDate($startLeaseDate);
            if (!startDate) return;

            // Sync invoice start
            setDate($firstInvoice, startDate);

            if ($splitCheckbox.is(":checked")) {
                setDate($splitStart, startDate);
                updateStartLastSplit();
            }
        });

        $endLeaseDate.on("changeDate", function () {
            if (!$splitCheckbox.is(":checked")) return;

            const endInvoice = getDate($endFirstInvoice);
            if (endInvoice) {
                setDate($splitEnd, endInvoice);
            }

            updateStartLastSplit();
        });

        // ===============================
        // EVENTS - SPLIT CHECKBOX
        // ===============================
        $splitCheckbox.on("change", function () {

            if (this.checked) {
                const firstInvoice = getDate($firstInvoice);
                const endInvoice = getDate($endFirstInvoice);

                if (firstInvoice) setDate($splitStart, firstInvoice);
                if (endInvoice) setDate($splitEnd, endInvoice);

                updateStartLastSplit();
            } else {
                setDate($splitStart, null);
                setDate($endFirstSplit, null);
                setDate($startLastSplit, null);
                setDate($splitEnd, null);
                resetSplitAmounts();
            }
        });

        // ===============================
        // EVENTS - END FIRST SPLIT
        // ===============================
        $endFirstSplit.on("changeDate", function () {
            updateStartLastSplit();
            calculateProrateAmounts();
        });

        // ===============================
        // PRORATE CALCULATION
        // ===============================
        const calculateProrateAmounts = async () => {

            if (!$splitCheckbox.is(":checked")) return;

            const CustomerID = $('#ddlDetailCustomerInvoiceForm').val()?.trim();
            if (!CustomerID) return;

            const startInvoice = getDate($firstInvoice);
            const endInvoice = getDate($endFirstInvoice);
            const endSplit = getDate($endFirstSplit);

            if (!startInvoice || !endInvoice || !endSplit) return;

            // 🔹 Parse angka PAKAI HELPER (AMAN)
            const baseLease = FormHelper.reverseFormatCurrency(
                $('#tbDetailBaseLeasePriceForm').val()
            ) || 0;

            const serviceAmount = FormHelper.reverseFormatCurrency(
                $('#tbDetailServicePriceForm').val()
            ) || 0;

            const installationAmount = FormHelper.reverseFormatCurrency(
                $('#tbDetailInstallationAmountForm').val()
            ) || 0;

            const dropFODistance = FormHelper.reverseFormatCurrency(
                $('#tbDistanceCommercialForm').val()
            ) || 0;

            // 🔹 Hitung total hari
            const totalDays =
                Math.floor((endInvoice - startInvoice) / 86400000) + 1;

            const firstSplitDays =
                Math.floor((endSplit - startInvoice) / 86400000) + 1;

            const lastSplitDays = totalDays - firstSplitDays;

            if (firstSplitDays <= 0 || lastSplitDays <= 0) {
                resetSplitAmounts();
                return;
            }

            try {
                const params = {
                    CustomerId: CustomerID,
                    StartDate: Common.Format.FormatToApiDate(
                        Common.Format.ConvertJSONDate(startInvoice)
                    ),
                    EndDate: Common.Format.FormatToApiDate(
                        Common.Format.ConvertJSONDate(endInvoice)
                    ),
                    InvoiceAmount: baseLease,
                    ServiceAmount: serviceAmount,
                    InstallationAmount: installationAmount,
                    DropFODistance: dropFODistance,
                    ProductID: AppState.ProductID,
                    STIPID: AppState.STIPID,
                    ProrateFormulation: $('#cbDetailProrateFormulationForm').is(':checked')
                };

                const response = await APIForm.GetDetailTotalAmount(params);

                if (response?.data != null) {
                    const totalAmount = Number(response.data) || 0;

                    // 🔹 PRORATE PROPORSIONAL
                    const firstAmount = Math.round(
                        totalAmount * firstSplitDays / totalDays
                    );

                    const lastAmount = totalAmount - firstAmount;

                    $amountFirst.val(Common.Format.CommaSeparationUS(firstAmount));
                    $amountLast.val(Common.Format.CommaSeparationUS(lastAmount));
                }

            } catch (err) {
                console.error("Prorate calculation error:", err);
            }
        };

    },

    EventGetTotalAmount: async function () {

        const CustomerID = ($('#ddlDetailCustomerInvoiceForm').val() || "").trim();
        if (!CustomerID) return;

        const dropFO =
            FormHelper.reverseFormatCurrency($('#tbDistanceCommercialForm').val()) || 0;

        const leaseSelector =
            dropFO > 0
                ? '#tbDetailBaseLeasePriceFOForm'
                : '#tbDetailBaseLeasePriceForm';

        const InvoiceAmount =
            FormHelper.reverseFormatCurrency($(leaseSelector).val()) || 0;

        const ServiceAmount =
            FormHelper.reverseFormatCurrency($('#tbDetailServicePriceForm').val()) || 0;

        const InstallationAmount =
            FormHelper.reverseFormatCurrency($('#tbDetailInstallationAmountForm').val()) || 0;

        const params = {
            CustomerId: CustomerID,
            StartDate: $('#dpDetailStartFirstInvoiceForm').val(),
            EndDate: $('#dpDetailEndFirstInvoiceForm').val(),
            InvoiceAmount: InvoiceAmount,
            ServiceAmount: ServiceAmount,
            InstallationAmount: InstallationAmount,
            DropFODistance: dropFO,
            ProductID: AppState.ProductID,
            STIPID: AppState.STIPID,
            ProrateFormulation: $('#cbDetailProrateFormulationForm').is(':checked')
        };

        try {
            const res = await APIForm.GetDetailTotalAmount(params);

            if (res?.data != null) {
                const total = Number(res.data) || 0;
                $("#tbDetailTotalAmountForm").val(Common.Format.CommaSeparationUS(total));
                $("#tbCustomTotalAmountForm").val(Common.Format.CommaSeparationUS(total));
            }

        } catch (error) {
            console.error("Error loading total amount:", error);
        }
    },


    EventTriggerAmount: async function () {

        const selectors = [
            '#dpDetailEndFirstInvoiceForm',
            '#tbDetailBaseLeasePriceForm',
            '#tbDetailBaseLeasePriceFOForm',
            '#tbDetailServicePriceForm',
            '#tbDetailInstallationAmountForm',
            '#tbDistanceCommercialForm'
        ];

        let timer;

        $(document).on('input change', selectors.join(','), function () {
            clearTimeout(timer);
            timer = setTimeout(() => {
                toggleBaseLeaseByFO();
                FormEvent.EventGetTotalAmount();
            }, 800);
        });
    },


    EventEditDocument: async function (filePath) {
        if (filePath) {
            $("#uploadInputWrapper").addClass("d-none");
            $("#fileActionWrapper").removeClass("d-none");

            // Set action download
            $("#btnDownloadFile").off("click").on("click", function () {
                window.open(apiStorage("NewBAPS", filePath), '_blank');
            });

            // Remove file
            $("#btnRemoveFile").off("click").on("click", function () {
                // Tampilkan input file kembali
                $("#uploadInputWrapper").removeClass("d-none");
                $("#fileActionWrapper").addClass("d-none");

                // Reset file input
                $("#fiDetailUploadDocument").val("");

            });

        } else {
            // Jika tidak ada file → tampilkan input file
            $("#uploadInputWrapper").removeClass("d-none");
            $("#fileActionWrapper").addClass("d-none");
        }
    }
}

const APIForm = {
    GetDetailDataBAUKDocument: async function (SONumber, SiteID, Customer) {
        try {
            const response = await apiCall(
                "NewBAPS",
                `/BAUKReview/DocumentList/${SONumber}/${SiteID}/${Customer}`,
                "GET"
            );
            return response
        } catch (error) {
            throw error.cause?.errors?.[0] ?? error.message;
        }
    },
    GetDetailDataAditionalSupport: async function (Company, SiteID) {
        try {
            const response = await apiCall(
                "NewBAPS",
                `/BAUKReview/DocumentList/getDocumentSupport/?companyId=${encodeURIComponent(Company)}&siteId=${encodeURIComponent(SiteID)}`,
                "GET"
            );
            return response
        } catch (error) {
            throw error.cause?.errors?.[0] ?? error.message;
        }
    },
    GetDdlBAPSType: async function () {
        try {
            const response = await apiCall("TBIGSYSDB01_TBGARSystem", "/mstBAPSType");
            return response
        } catch (error) {
            throw error.cause?.errors?.[0] ?? error.message;
        }
    },
    GetDdlInvoiceTermType: async function () {
        try {
            const response = await apiCall("TBIGSYSDB01_TBGARSystem", "/mstInvoiceTermType");
            return response
        } catch (error) {
            throw error.cause?.errors?.[0] ?? error.message;
        }
    },
    GetDdlPowerType: async function () {
        try {
            const response = await apiCall("TBIGSYSDB01_TBGARSystem", "/mstBAPSPowerType");
            return response
        } catch (error) {
            throw error.cause?.errors?.[0] ?? error.message;
        }
    },
    GetDdlCustomerInvoice: async function () {
        try {
            const response = await apiCall("TBIGSYSDB01_TBGARSystem", "/mstOperator");
            return response
        } catch (error) {
            throw error.cause?.errors?.[0] ?? error.message;
        }
    },
    GetDdlCompanyInvoice: async function () {
        try {
            const response = await apiCall("TBIGSYSDB01_TBGARSystem", "/mstCompany");
            return response
        } catch (error) {
            throw error.cause?.errors?.[0] ?? error.message;
        }
    },
    GetDetailBasePrice: async function (SONumber) {
        try {
            const response = await apiCall(
                "NewBAPS",
                `/BapsValidation/BAPSValidationDetail/GetDetailBasePrice?SONumber=${encodeURIComponent(SONumber)}`,
                "POST"
            );
            return response;
        } catch (error) {
            throw error.cause?.errors?.[0] ?? error.message;
        }
    },
    GetDetailFO: async function (SONumber) {
        try {
            const response = await apiCall(
                "NewBAPS",
                `/BapsValidation/BAPSValidationDetail/GetDetailFO?SONumber=${encodeURIComponent(SONumber)}`,
                "POST"
            );
            return response;
        } catch (error) {
            throw error.cause?.errors?.[0] ?? error.message;
        }
    },
    GetEditDetail: async function (trxARSONumberGroupID) {
        try {
            const response = await apiCall(
                "NewBAPS",
                `/BapsValidation/BAPSValidationDetail/GetEditDetail?trxARSONumberGroupID=${encodeURIComponent(trxARSONumberGroupID)}`,
                "POST"
            );
            return response;
        } catch (error) {
            throw error.cause?.errors?.[0] ?? error.message;
        }
    },

    GetDetailTotalAmount: async function (params) {
        try {
            const response = await apiCall(
                "NewBAPS",
                "/BapsValidation/BAPSValidationDetail/GetTotalAmount",
                "POST",
                params
            );
            return response;
        } catch (error) {
            throw error.cause?.errors?.[0] ?? error.message;
        }
    },
    UpdateDetailDistanceCommercial: async function (params) {
        try {
            const response = await apiCall(
                "NewBAPS",
                "/BapsValidation/BAPSValidationRequest/UpdateDetailDistanceCommercial",
                "POST",
                params
            );

            return response;
        } catch (err) {
            throw error.cause?.errors?.[0] ?? error.message;
        }
    },
    UpdateAmount: async function (params) {
        try {
            const response = apiCall(
                "NewBAPS",
                "/BapsValidation/BAPSValidationRequest/UpdateAmount",
                "POST",
                params
            );

            return response;
        } catch (err) {
            throw error.cause?.errors?.[0] ?? error.message;
        }
    }
}

$(document).ready(async function () {
    await FormControl.Init();
});


