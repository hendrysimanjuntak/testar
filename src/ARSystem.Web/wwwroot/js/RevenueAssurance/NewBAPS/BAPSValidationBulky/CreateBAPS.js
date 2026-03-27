const SmartWizardControl = (() => {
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

    //const saveStepData = ($context) => {
    //    $context.find('input, select, textarea').each(function () {
    //        const $el = $(this);
    //        wizardData[$el.attr('id')] = getFieldValue($el);
    //    });
    //};

    //const loadStepData = ($context) => {
    //    $context.find('input, select, textarea').each(function () {
    //        const $el = $(this);
    //        const id = $el.attr('id');
    //        if (wizardData[id] !== undefined) {
    //            if ($el.hasClass('select2-hidden-accessible')) {
    //                $el.val(wizardData[id]).trigger('change.select2');
    //            } else if ($el.hasClass('datepicker')) {
    //                $el.datepicker('update', wizardData[id]);
    //            } else {
    //                $el.val(wizardData[id]).trigger('change');
    //            }
    //        }
    //    });
    //};

    const validateFields = ($context) => {
        let isValid = true;
        let failedFields = [];

        console.groupCollapsed("🔍 [validateFields] Checking form:", $context.attr("id"));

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
    /*        loadStepData($stepPanel);*/
        });

        const ProductID = $("#ddlCompany").val() ?? "";
        const CustomerID = ($("#ddlCustomer").val() ?? "").trim();

        $("#hdnProductID").val(ProductID);
        $("#hdnCustomerID").val(CustomerID);

        $('#btnNext1').on('click', async function () {
            const $panel = $('#pnlSelectSONumber');
            if (validateFields($panel)) {

                const company = $("#ddlCompanySelectSONumber").val();
                const customer = $("#ddlCustomerSelectSONumber").val();
                const product = $("#ddlProductSelectSONumber").val();
                const bapsType = $("#ddlBAPSTypeSelectSONumber").val();
                const siro = $("#ddlSIROSelectSONumber").val();

                selectedCriteria = [
                    { key: "Company", value: company },
                    { key: "Customer", value: customer },
                    { key: "ProductType", value: product },
                    { key: "BAPSType", value: bapsType },
                    { key: "SIRO", value: siro },
                ];

                console.log('selectedCriteria ', selectedCriteria);

          /*      saveStepData($panel);*/
                await FormControl.Init();
                $wizard.smartWizard("next");
            }
        });

        $('#btnNext2').on('click', function () {
            const $form = $("#formBAPSAndInvoice");

            if (validateFields($form)) {                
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

            window.location.href = "/RevenueAssurance/NewBAPS/BAPSValidationBulky/index";
        });

    };

    return { Init: init };
})();

$(function () { SmartWizardControl.Init(); });
