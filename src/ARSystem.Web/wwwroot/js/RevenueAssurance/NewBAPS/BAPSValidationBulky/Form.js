let dtForm = [];
let trxARSONumberGroupID = null;
let DocumentBAPSName = null;

const FormHelper = {
    reverseFormatCurrency: function (value) {
        if (value === null || value === undefined || value === "" || value === "-")
            return null;

        value = value.toString().trim();
        value = value.replace(/,/g, "");
        var number = parseFloat(value);
        return isNaN(number) ? null : number;
    }
};

const FormControl = (() => {
    // ======================================================
    // 🔹 Function: Calculate End Lease Date
    // ======================================================
    const calculateEndLease = () => {
        const start = $('#dpDetailStartLeaseDateForm').datepicker('getDate');
        const term = parseInt($('#dpDetailTermForm').val());

        if (!start || isNaN(term)) return;

        const end = new Date(start);
        end.setFullYear(end.getFullYear() + term);
        end.setDate(end.getDate() - 1);

        $('#dpDetailEndLeaseDateForm').datepicker('setDate', end);
    };

    // ======================================================
    // 🔹 Function: Load Invoice Term Type Dropdown
    // ======================================================
    const InvoiceTermType = async (selectedValue) => {
        try {
            const ResponseAPI = await APIForm.GetDdlInvoiceTermType();
            const $invoiceTermType = $('#ddlDetailInvoiceTermTypeForm');
            $invoiceTermType.empty().append('<option value="">Select Invoice Term Type</option>');

            (ResponseAPI.data || []).forEach(item => {
                $invoiceTermType.append(
                    `<option value="${item.id}">${item.description}</option>`
                );
            });

            if ($invoiceTermType.data('select2')) $invoiceTermType.select2('destroy');
            $invoiceTermType.select2({ placeholder: "Select Invoice Term Type", width: "100%" });

            $invoiceTermType.val(selectedValue || 1).trigger("change");
            $invoiceTermType.prop('disabled', true);

        } catch (error) {
            console.error('Error loading Invoice Term Type:', error);
            alert(error);
        }
    };

    // ======================================================
    // 🔹 Function: Load Customer Invoice Dropdown
    // ======================================================
    const CustomerInvoice = async (selectedCustomerId) => {
        try {
            const ResponseAPI = await APIForm.GetDdlCustomerInvoice();
            const $CustomerInvoice = $('#ddlDetailCustomerInvoiceForm');
            $CustomerInvoice.empty().append('<option value="">Select Customer Invoice</option>');

            (ResponseAPI.data || []).forEach(item => {
                $CustomerInvoice.append(
                    `<option value="${item.operatorId.trim()}">${item.operator}</option>`
                );
            });

            $CustomerInvoice.val(selectedCustomerId || "TELKOM").trigger('change');
            $CustomerInvoice.prop('disabled', true);

            if ($CustomerInvoice.data('select2')) $CustomerInvoice.select2('destroy');
            $CustomerInvoice.select2({ placeholder: "Select Customer Invoice", width: "100%" });

        } catch (error) {
            console.error('Error loading Customer Invoice:', error);
            alert(error);
        }
    };

    // ======================================================
    // 🔹 Function: Load Company Invoice Dropdown
    // ======================================================
    const CompanyInvoice = async (selectedCompanyId) => {
        try {
            const ResponseAPI = await APIForm.GetDdlCompanyInvoice();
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

        } catch (error) {
            console.error('Error loading Company Invoice:', error);
            alert(error);
        }
    };

    // ======================================================
    // 🔹 Function: Load Base Price
    // ======================================================
    const LoadBasePrice = async (SONumber) => {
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
            console.error("Error loading Base Price:", error);
            alert("Failed to load Base Price data.");
        }
    };

    // ======================================================
    // 🔹 Function: Load Currency Dropdowns
    // ======================================================
    const LoadCurrencyDropdowns = async (baseLeaseCurrency, serviceCurrency) => {
        const currencies = ['IDR', 'USD'];

        const dropdowns = [
            { id: "#ddlDetailBaseLeaseCurrencyForm", value: baseLeaseCurrency },
            { id: "#ddlDetailServiceCurrencyForm", value: serviceCurrency }
        ];

        dropdowns.forEach(d => {
            const $select = $(d.id);

            $select.empty().append('<option value="">Select</option>');
            currencies.forEach(c => $select.append(`<option value="${c}">${c}</option>`));

            if ($select.data('select2')) $select.select2('destroy');
            $select.select2({ placeholder: "Select Currency", width: "100%" });
            $select.val("IDR").trigger('change');

            if (d.value) {
                $select.val(d.value).trigger('change');
            }
        });
    };

    // ======================================================
    // 🔹 Init Function
    // ======================================================
    const init = async () => {
        const priceFields = '#tbDetailServicePriceForm, #tbDetailInstallationAmountForm, #tbDetailBaseLeasePriceForm';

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

        const qs = new URLSearchParams(window.location.search);
        const enc = qs.get("e");

        if (enc) {
            console.log("Mode Edit");
            await BindingEditMode(enc);
        } else {
            console.log("Mode Create");
            await BindingCreateMode();
        }
    };

    // ======================================================
    // 🔹 Binding Edit Mode
    // ======================================================
    const BindingEditMode = async (enc) => {
        const bytes = CryptoJS.AES.decrypt(enc, "SECRET_KEY");
        const editObj = JSON.parse(bytes.toString(CryptoJS.enc.Utf8));
        const res = await APIForm.GetEditDetail(editObj.trxARSONumberGroupID);
        trxARSONumberGroupID = editObj.trxARSONumberGroupID;
        const d = res.data;

        console.log('d', d);

        DocumentBAPSName = d.fileName;

        const setVal = (id, val) => $(id).val(val ?? "");

        const bapsMap = {
            "#dpDetailStartLeaseDateForm": Common.Format.ConvertJSONDate(d.startLeaseDate),
            "#dpDetailBAPSDateForm": Common.Format.ConvertJSONDate(d.bapsDate),
            "#tbDetailRemarkForm": d.remark,
            "#dpDetailEndLeaseDateForm": Common.Format.ConvertJSONDate(d.endLeaseDate),
            "#tbDetailBAPSNoForm": d.bapsNumber,
        };
        Object.entries(bapsMap).forEach(([k, v]) => setVal(k, v));

        const invoiceMap = {
            "#ddlDetailCompanyInvoiceForm": d.companyInvoiceID,
            "#dpDetailStartFirstInvoiceForm": Common.Format.ConvertJSONDate(d.firstInvoiceStartDate),
            "#ddlDetailBaseLeaseCurrencyForm": d.baseLeaseCurrency,
            "#ddlDetailCustomerInvoiceForm": d.customerInvoiceID,
            "#dpDetailEndFirstInvoiceForm": Common.Format.ConvertJSONDate(d.firstInvoiceEndDate),
            "#tbDetailBaseLeasePriceForm": Common.Format.CommaSeparationUS(d.baseLeasePrice),
            "#tbDetailServicePriceForm": Common.Format.CommaSeparationUS(d.servicePrice),
            "#tbDetailTotalAmountForm": Common.Format.CommaSeparationUS(d.totalAmount),
        };
        Object.entries(invoiceMap).forEach(([k, v]) => setVal(k, v));

        await InvoiceTermType(d.mstRAInvoiceTermTypeID);
        await LoadCurrencyDropdowns(d.baseLeaseCurrency, d.serviceCurrency);
        await CustomerInvoice(d.customerInvoiceID);
        await CompanyInvoice(d.companyInvoiceID);

        const datepickerOptions = {
            format: 'dd-M-yyyy',
            autoclose: true,
            todayHighlight: true
        };

        const datePickerFields = [
            "#dpDetailStartLeaseDateForm",
            "#dpDetailBAPSDateForm",
            "#dpDetailEndLeaseDateForm",
            "#dpDetailStartFirstInvoiceForm",
            "#dpDetailEndFirstInvoiceForm"
        ].join(", ");

        $(datePickerFields).datepicker(datepickerOptions);
        FormEvent.EventEditDocument(d.filePath);
        FormEvent.EventGetTotalAmount();
        FormEvent.EventTriggerAmount();
        FormEvent.EventDateSync();
    };

    // ======================================================
    // 🔹 Binding Create Mode
    // ======================================================
    const BindingCreateMode = async () => {
        await CompanyInvoice();
        await InvoiceTermType();
        await CustomerInvoice();

        const datepickerOptions = {
            format: 'dd-M-yyyy',
            autoclose: true,
            todayHighlight: true
        };

        const datePickerFields = [
            "#dpDetailStartLeaseDateForm",
            "#dpDetailBAPSDateForm",
            "#dpDetailEndLeaseDateForm",
            "#dpDetailStartFirstInvoiceForm",
            "#dpDetailEndFirstInvoiceForm"
        ].join(", ");

        $(datePickerFields).datepicker(datepickerOptions);

        await LoadCurrencyDropdowns();

        FormEvent.EventGetTotalAmount();
        FormEvent.EventTriggerAmount();
        FormEvent.EventDateSync();

        // ======================================================
        // 🔹 Allowed TERM values
        // ======================================================
        const allowedTerm = [0, 1, 5, 10];
        let lastTerm = 10;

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
                lastTerm = parseInt($(this).val()) || 10;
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
                let current = parseInt($(this).val()) || 10;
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
    };

    // ======================================================
    // 🔹 Button Next Handler
    // ======================================================
    $("#btnNext2").on("click", async function () {
        FormEvent.GetFormValues();
        await SummaryControll.Init();
    });

    return {
        Init: init
    };

})();

// ======================================================
// 🔹 Form Event Handlers
// ======================================================
const FormEvent = {
    EventGetTotalAmount: async function () {
        const CustomerID = ($('#ddlDetailCustomerInvoiceForm').val() || "").toString().trim();
        const InvoiceStartDate = $('#dpDetailStartFirstInvoiceForm').val();
        const InvoiceEndDate = $('#dpDetailEndFirstInvoiceForm').val();
        const InvoiceAmount = $('#tbDetailBaseLeasePriceForm').val();
        const ServiceAmount = $('#tbDetailServicePriceForm').val();
        const InstallationAmount = 0;

        var params = {
            CustomerId: CustomerID,
            StartDate: InvoiceStartDate,
            EndDate: InvoiceEndDate,
            InvoiceAmount: FormHelper.reverseFormatCurrency(InvoiceAmount) || 0,
            ServiceAmount: FormHelper.reverseFormatCurrency(ServiceAmount) || 0,
            InstallationAmount: FormHelper.reverseFormatCurrency(InstallationAmount) || 0,
            DropFODistance: 0,
            ProductID: 0,
            STIPID: 0,
            ProrateFormulation: false
        };

        try {
            const ResponseAPI = await APIForm.GetDetailTotalAmount(params);
            if (ResponseAPI && ResponseAPI.data) {
                const result = ResponseAPI.data;
                $("#tbDetailTotalAmountForm").val(Common.Format.CommaSeparationUS(result || ""));
                $("#tbCustomTotalAmountForm").val(Common.Format.CommaSeparationUS(result || ""));
            } else {
                console.warn("No data returned from API.");
            }

        } catch (error) {
            console.error("Error loading total amount:", error);
            alert("Failed to load total amount.");
        }
    },

    EventTriggerAmount: async function () {
        const triggerSelectors = [
            '#dpDetailEndFirstInvoiceForm',
            '#tbDetailBaseLeasePriceForm',
            '#tbDetailServicePriceForm'
        ];

        let debounceTimer;

        $(document).on('input change', triggerSelectors.join(','), function () {
            clearTimeout(debounceTimer);

            debounceTimer = setTimeout(() => {
                FormEvent.EventGetTotalAmount();
            }, 1300);
        });
    },

    GetFormValues: async function () {
        const data = {
            // --- BAPS Information ---
            startLeaseDate: $("#dpDetailStartLeaseDateForm").val(),
            bapsDate: $("#dpDetailBAPSDateForm").val(),
            documentBAPS: $("#fiDetailUploadDocument")[0]?.files[0] || null,
            remark: $("#tbDetailRemarkForm").val(),
            endLeaseDate: $("#dpDetailEndLeaseDateForm").val(),
            bapsNo: $("#tbDetailBAPSNoForm").val(),

            // --- First Invoice ---
            invoiceTermTypeValue: $("#ddlDetailInvoiceTermTypeForm").val(),
            invoiceTermTypeText: $("#ddlDetailInvoiceTermTypeForm").select2('data')[0].text,
            companyInvoiceValue: $("#ddlDetailCompanyInvoiceForm").val(),
            companyInvoiceText: $("#ddlDetailCompanyInvoiceForm").select2('data')[0].text,
            startFirstInvoice: $("#dpDetailStartFirstInvoiceForm").val(),
            baseLeaseCurrency: $("#ddlDetailBaseLeaseCurrencyForm").val(),
            serviceCurrency: $("#ddlDetailServiceCurrencyForm").val(),
            customerInvoice: $("#ddlDetailCustomerInvoiceForm").val(),
            endFirstInvoice: $("#dpDetailEndFirstInvoiceForm").val(),
            baseLeasePrice: $("#tbDetailBaseLeasePriceForm").val(),
            servicePrice: $("#tbDetailServicePriceForm").val(),
            totalAmount: $("#tbDetailTotalAmountForm").val()
        };

        dtForm = data;
    },

    EventDateSync: async function () {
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

            if (selected == "1") {
                endDate.setMonth(endDate.getMonth() + 1);
            } else if (selected == "2") {
                endDate.setMonth(endDate.getMonth() + 3);
            } else if (selected == "3") {
                endDate.setFullYear(endDate.getFullYear() + 1);
            }

            endDate.setDate(endDate.getDate() - 1);

            $("#dpDetailEndFirstInvoiceForm")
                .datepicker("setDate", endDate)
                .val(Common.Format.ConvertJSONDate(endDate));
        });

        $("#dpDetailStartFirstInvoiceForm").on("changeDate", function () {
            $("#ddlDetailInvoiceTermTypeForm").trigger("change");
        });
    },

    EventEditDocument: async function (filePath) {
        console.log('hit');
        if (filePath) {
            $("#uploadInputWrapper").addClass("d-none");
            $("#fileActionWrapper").removeClass("d-none");

            // Set action download
            $("#btnDownloadFile").off("click").on("click", function () {
                window.open(apiStorage("NewBAPS", filePath), '_blank');
            });

            // Remove file
            $("#btnRemoveFile").off("click").on("click", function () {
                $("#uploadInputWrapper").removeClass("d-none");
                $("#fileActionWrapper").addClass("d-none");
                $("#fiDetailUploadDocument").val("");
            });

        } else {
            $("#uploadInputWrapper").removeClass("d-none");
            $("#fileActionWrapper").addClass("d-none");
        }
    }
};

// ======================================================
// 🔹 API Calls
// ======================================================
const APIForm = {
    GetDdlInvoiceTermType: async function () {
        try {
            const response = await apiCall("TBIGSYSDB01_TBGARSystem", "/mstInvoiceTermType");
            return response;
        } catch (error) {
            throw error.cause?.errors?.[0] ?? error.message;
        }
    },
    GetDdlCustomerInvoice: async function () {
        try {
            const response = await apiCall("TBIGSYSDB01_TBGARSystem", "/mstOperator");
            return response;
        } catch (error) {
            throw error.cause?.errors?.[0] ?? error.message;
        }
    },
    GetDdlCompanyInvoice: async function () {
        try {
            const response = await apiCall("TBIGSYSDB01_TBGARSystem", "/mstCompany");
            return response;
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
    GetEditDetail: async function (trxARSONumberGroupID) {
        try {
            const response = await apiCall(
                "NewBAPS",
                `/BAPSValidationBulky/BAPSValidationBulkyDetail/GetEditDetailBAPSValidationBulky?trxARSONumberGroupID=${encodeURIComponent(trxARSONumberGroupID)}`,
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
    }
};

$(document).ready(async function () {
    await FormControl.Init();
});