const SmartWizardControl = (() => {
    const wizardData = {};

    const init = () => {
        $('#smartwizard').smartWizard({
            selected: 0,
            theme: 'default',
            enableURLhash: false,
            showProgress: true,
            transition: { animation: 'none' },
            toolbarSettings: { showNextButton: false, showPreviousButton: false },
            preserveState: true 
        });

        bindEvents();
        updateProgress(0);
    };

    const totalSteps = () => $('#smartwizard').smartWizard("getStepCount");

    const updateProgress = (stepIndex) => {
        const percent = (stepIndex / (totalSteps() - 1)) * 100;
        $('.progress-bar').css('width', percent + '%').attr('aria-valuenow', percent);
    };

    const clearError = ($input) => {
        if ($input.hasClass('select2-hidden-accessible')) {
            $input.next('.select2-container').next('.invalid-feedback').remove();
        } else if ($input.parent().hasClass('input-group')) {
            $input.parent().next('.invalid-feedback').remove();
        } else {
            $input.next('.invalid-feedback').remove();
        }
    };

    const showError = ($input, msg) => {
        if ($input.hasClass('select2-hidden-accessible')) {
            $input.next('.select2-container').after(`<div class="invalid-feedback d-block">${msg}</div>`);
        } else if ($input.parent().hasClass('input-group')) {
            $input.parent().after(`<div class="invalid-feedback d-block">${msg}</div>`);
        } else {
            $input.after(`<div class="invalid-feedback d-block">${msg}</div>`);
        }
    };

    const getFieldValue = ($input) => {
        if ($input.hasClass('select2-hidden-accessible')) {
            const data = $input.select2('data');
            return data && data.length > 0 ? data[0].id : '';
        }
        return $input.val() ? $input.val().trim() : '';
    };

    const saveStepData = ($context) => {
        $context.find('input, select, textarea').each(function () {
            const $el = $(this);
            wizardData[$el.attr('id')] = getFieldValue($el);
        });
    };

    const loadStepData = ($context) => {
        $context.find('input, select, textarea').each(function () {
            const $el = $(this);
            const id = $el.attr('id');
            if (wizardData[id] !== undefined) {
                if ($el.hasClass('select2-hidden-accessible')) {
                    $el.val(wizardData[id]).trigger('change.select2');
                } else if ($el.hasClass('datepicker')) {
                    $el.datepicker('update', wizardData[id]);
                } else {
                    $el.val(wizardData[id]).trigger('change');
                }
            }
        });
    };

    const validateFields = ($context) => {
        let isValid = true;
        let failedFields = [];

        $context.find('input[required]:visible, textarea[required]:visible').each(function () {
            const $input = $(this);
            const value = getFieldValue($input);
            const msg = $input.attr('data-parsley-required-message') || 'This field is required.';

            clearError($input);

            if (value === "" || value === null || value === undefined) {
                isValid = false;
                failedFields.push($input.attr('id') || $input.attr('name'));
                showError($input, msg);
            }

            $input.off('.validate')
                .on('input.validate change.validate changeDate.validate', function () {
                    if (getFieldValue($(this))) clearError($(this));
                });
        });

        $context.find('select[required]:visible').each(function () {
            const $select = $(this);
            const id = $select.attr('id');
            const value = getFieldValue($select);
            const msg = $select.attr('data-parsley-required-message') || 'This field is required.';

            clearError($select);

            const allowedZero = ["ddlDetailSIROForm", "ddlSIROSelectSONumber"];

            if (allowedZero.includes(id)) {
                if (value === "" || value === null || value === undefined) {
                    isValid = false;
                    failedFields.push(id);
                    showError($select, msg);
                }
            } else {
                if (
                    value === "" ||
                    value === null ||
                    value === undefined ||
                    value === "0" ||
                    value === 0 ||
                    (Array.isArray(value) && value.length === 0)
                ) {
                    isValid = false;
                    failedFields.push(id);
                    showError($select, msg);
                }
            }

            $select.off('.validate').on('change.validate', function () {
                const newVal = getFieldValue($(this));
                const idSel = $(this).attr('id');
                const allowZero = allowedZero.includes(idSel);
                if (
                    (allowZero && newVal !== "" && newVal !== null) ||
                    (!allowZero && newVal && newVal !== "0")
                ) {
                    clearError($(this));
                }
            });
        });

        const $company = $context.find('#ddlCompanySelectSONumber');
        if ($company.length) {
            const companyValue = getFieldValue($company);
            const companyMsg = $company.attr('data-parsley-required-message') || 'Please select Company';
            clearError($company);

            if (!companyValue || companyValue === "0") {
                isValid = false;
                failedFields.push("ddlCompanySelectSONumber");
                showError($company, companyMsg);
            }

            $company.off('.validate').on('change.select2', function () {
                if (getFieldValue($(this))) clearError($(this));
            });
        }

        console.groupEnd();

        if (!isValid) window.dispatchEvent(new Event('resize'));
        return isValid;
    };

    const bindEvents = () => {
        const $wizard = $('#smartwizard');

        $wizard.on("showStep", function (e, anchorObject, stepIndex) {
            updateProgress(stepIndex);
            const $stepPanel = $('#smartwizard').find(`.sw-content:eq(${stepIndex})`);
            loadStepData($stepPanel);
        });

        const ProductID = $("#ddlCompany").val() ?? "";
        const CustomerID = ($("#ddlCustomer").val() ?? "").trim();

        $("#hdnProductID").val(ProductID);
        $("#hdnCustomerID").val(CustomerID);

        $('#btnNext1').on('click', async function () {
            const $panel = $('#pnlSelectSONumber');
            if (validateFields($panel)) {
                saveStepData($panel);
                await FormControl.Init();
                $wizard.smartWizard("next");
            }
        });

        function parseIndoNumber(val) {
            if (!val) return 0;
            val = val.replace(/\./g, '');
            val = val.replace(/,/g, '.');

            return parseFloat(val) || 0;
        }

        $('#btnNext2').on('click', function () {
            const $form = $("#formBAPSAndInvoice");
            if (validateFields($form)) {
                if ($("#btnSaveCustomTotalAmount").is(":visible")) {
                    Swal.fire({
                        icon: "warning",
                        title: "Action Required",
                        text: "Please save custom amount approval before next step",
                        confirmButtonText: "OK"
                    });
                    return;
                } 
                saveStepData($form);

                const qs = new URLSearchParams(window.location.search);
                const enc = qs.get("e");

                let editObj = null;

                if (enc) {
                    try {
                        const bytes = CryptoJS.AES.decrypt(enc, "SECRET_KEY");
                        const decrypted = bytes.toString(CryptoJS.enc.Utf8);
                        if (decrypted) {
                            editObj = JSON.parse(decrypted);
                        }
                    } catch (err) {
                        console.error("Decrypt error:", err);
                        editObj = null;
                    }
                }
                const FormData = {
                    TrxARSONumberGroupID: editObj?.trxARSONumberGroupID ?? null,
                    // ========================
                    // 🔹 TENANT INFORMATION
                    // ========================
                    SONumber: $("#detailSONumber").text().trim(),
                    CompanyName: $("#detailCompanyName").text().trim(),
                    CompanyID: editObj?.trxARSONumberGroupID != null
                        ? window.AppState.CompanyID
                        : $("#ddlCompanySelectSONumber").val(), 
                    CustomerID: editObj?.trxARSONumberGroupID != null
                        ? window.AppState.CustomerID
                        : $("#ddlCustomerSelectSONumber").val(),
                    ProductName: $("#detailProduct").text().trim(),
                    ProductID : editObj?.trxARSONumberGroupID != null
                        ? window.AppState.ProductID
                        : $("#ddlProductSelectSONumber").val(),

                    SiteIDTBG: $("#detailSiteIDTBG").text().trim(),
                    STIPID: AppState.STIPID,
                    SiteName: $("#detailSiteName").text().trim(),
                    STIPCategory: $("#detailSTIPCategory").text().trim(),

                    // ========================
                    // 🔹 BAPS INFORMATION
                    // ========================
                    BAPSType: $("#ddlDetailBAPSTypeForm").select2('data')[0]?.text || "",
                    BAPSTypeID: parseInt($("#ddlDetailBAPSTypeForm").val(), 10) || 0,
                    PowerTypeID: parseInt($("#ddlDetailPowerTypeForm").val().trim(), 10) || 0,
                    PowerType: $("#ddlDetailPowerTypeForm").select2('data')[0]?.text || "",
                    SIRO: parseInt($("#ddlDetailSIROForm").val().trim(), 10) || 0,
                    StartLeaseDate: $("#dpDetailStartLeaseDateForm").val().trim(),
                    StartFreeRent: $("#dpDetailStartFreeRentForm").val().trim(),
                    BAPSDate: $("#dpDetailBAPSDateForm").val().trim(),
                    DocumentBAPS: $("#fiDetailUploadDocument")[0].files[0]?.name,
                    SiteIDCustomer: $("#tbDetailSiteIDCustomerForm").val().trim(),
                    SiteNameCustomer: $("#tbDetailSiteNameCustomerForm").val().trim(),
                    Remark: $("#tbDetailRemarkForm").val().trim(),
                    EndLeaseDate: $("#dpDetailEndLeaseDateForm").val().trim(),
                    EndFreeRent: $("#dpDetailEndFreeRentForm").val().trim(),
                    BAPSNo: $("#tbDetailBAPSNoForm").val().trim(),

                    // ========================
                    // 🔹 FIRST INVOICE
                    // ========================
                    InvoiceTermTypeID: parseInt($("#ddlDetailInvoiceTermTypeForm").val().trim(), 10) || 0,
                    InvoiceTermType: $("#ddlDetailInvoiceTermTypeForm").select2('data')[0]?.text || "",
                    CompanyInvoiceID: $("#ddlDetailCompanyInvoiceForm").val().trim(),
                    CompanyInvoice: $("#ddlDetailCompanyInvoiceForm").select2('data')[0]?.text || "",
                    CustomerInvoiceID: $("#ddlDetailCustomerInvoiceForm").val().trim(),
                    CustomerInvoice: $("#ddlDetailCustomerInvoiceForm").select2('data')[0]?.text || "",
                    StartFirstInvoice: $("#dpDetailStartFirstInvoiceForm").val().trim(),
                    EndFirstInvoice: $("#dpDetailEndFirstInvoiceForm").val().trim(),
                    BaseLeaseCurrency: $("#ddlDetailBaseLeaseCurrencyForm").val().trim(),
                    BaseLeaseFOCurrency: $("#ddlDetailBaseLeaseFOCurrencyForm").val().trim(),
                    ServiceCurrency: $("#ddlDetailServiceCurrencyForm").val().trim(),
                    BaseLeasePrice: $("#tbDetailBaseLeasePriceForm").val().trim(),
                    BaseLeasePriceFO: $("#tbDetailBaseLeasePriceFOForm").val().trim(),
                    ServicePrice: $("#tbDetailServicePriceForm").val().trim(),
                    OANumber: $("#tbDetailOANumberForm").val().trim(),
                    TotalAmount: $("#tbDetailTotalAmountForm").val().trim(),
                    CustomTotalAmount: $("#tbCustomTotalAmountForm").val().trim(),
                    RequestNumberBasic: $("#tbDetailRequestNumberBasicForm").val().trim(),
                    RequestNumberOM: $("#tbDetailRequestNumberOMForm").val().trim(),
                    OASignDate: $("#dpDetailOASignDateForm").val().trim(), 
                    OANumber: $("#tbDetailOANumberForm").val().trim(), 
                    DistanceCommercial: $("#tbDistanceCommercialForm").val().trim(), 
                    InstallationFee: $("#cbDetailInstallationFeeForm").is(":checked"),
                    installationAmount: parseFloat($("#tbDetailInstallationAmountForm").val().trim().replace(/\./g, "").replace(/,/g, ".")) || 0,
                    ProrateFormulation: $("#cbDetailProrateFormulationForm").is(":checked"),
                    TotalAmount: $("#tbDetailTotalAmountForm").val().trim(), 
                    BaseLeaseFOCurrency: $("#ddlDetailBaseLeaseFOCurrencyForm").val().trim(),
                    // ========================
                    // 🔹 SPLIT BILL
                    // ========================
                    isSplitBill: $("#cbDetailSplitBillForm").is(":checked"),
                    StartFirstBill: $("#dpDetailStartDateFirstSplitForm").val().trim(),
                    EndFirstBill: $("#dpDetailEndDateFirstSplitForm").val().trim(),
                    StartLastBill: $("#dpDetailStartDateLastSplitForm").val().trim(),
                    EndLastBill: $("#dpDetailEndDateLastSplitForm").val().trim(),
                    InvoiceAmountFirstBill: parseIndoNumber($("#tbDetailInvoiceAmountFirstSplitForm").val().trim()),
                    InvoiceAmountLastBill: parseIndoNumber($("#tbDetailInvoiceAmountLastSplitForm").val().trim()),
                };

                // -----------------------------
                // 🔥 Simpan ke sessionStorage
                // -----------------------------
                sessionStorage.setItem("FormData", JSON.stringify(FormData));
                if (typeof SummaryControll !== "undefined" && SummaryControll.init) {
                    SummaryControll.init();         
                }
                // Next step
                $wizard.smartWizard("next");

            } else {
                $('html, body').animate({ scrollTop: $form.offset().top - 100 }, 300);
            }
        });


        $('.btnPrev').on('click', () => $wizard.smartWizard("prev"));
        $('#btnCancel').on('click', () => {
            $wizard.smartWizard("reset");
            updateProgress(0);

            window.location.href = "/RevenueAssurance/NewBAPS/BAPSValidation/index";
        });

    };

    return { Init: init };
})();

$(function () { SmartWizardControl.Init(); });
