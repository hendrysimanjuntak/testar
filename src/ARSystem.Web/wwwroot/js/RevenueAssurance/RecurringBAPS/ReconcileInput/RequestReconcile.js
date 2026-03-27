// === GLOBAL STATE (SATU-SATUNYA) ===
window.ReconcileWizard = {
    step1: {},
    step2: {},
    step3: {},

    reset: function () {
        this.step1 = {};
        this.step2 = {};
        this.step3 = {};
    }
};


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
        //$wizard.on("showStep", function (e, anchorObject, stepIndex) {

        //    // STEP 1
        //    if (stepIndex === 0) {

        //        const method =
        //            ReconcileWizard.step1?.searchMethod
        //            || $('input[name="searchMethod"]:checked').val();

        //        toggleSearchMethodUI(method);
        //    }
        //}); //Disini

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

        //$('#btnNext1').on('click', async function () {
        //    

        //    const $panel = $('#pnlSelectCriteria');
        //    const Method = $("input[name='searchMethod']:checked").val() || "";

        //    if (!validateFields($panel)) return;

        //    saveStepData($panel);

        //    await FormControl.Init(Method);

        //    // PINDAH STEP DULU
        //    $wizard.smartWizard("next");

        //    // TUNGGU STEP KE-2 AKTIF & RENDER
        //    setTimeout(() => {
        //        Table.Init();
        //        $('#pnlEditForm').hide();
        //        // WAJIB untuk DataTable dalam wizard
        //        if ($.fn.DataTable.isDataTable('#TblSelectedSONumber')) {
        //            $('#TblSelectedSONumber')
        //                .DataTable()
        //                .columns.adjust()
        //                .draw();
        //        }
        //    }, 150);
        //});

        $('#btnNext1').on('click', async function (e) {
            
            e.preventDefault();
            e.stopPropagation();

            $wizard.smartWizard("next");
            TableSummaryRI.Init();
        });

        $('#btnNext12NonTsel').on('click', async function (e) {
            
            // ===============================
            // Ambil nilai Step 1
            // ===============================
            const step1Data = {
                company: $('#ddlCompanySelectSONumber').val(),
                customer: $('#ddlCustomerSelectSONumber').val(),
                year: $('#ddlRecuringYear').val(),
                productType: $('#ddlProductType').val(),
                bapsType: $('#ddlBAPSType').val(),
                batch: $('#ddlSIROSelectBatch').val(),
                searchMethod: $('input[name="searchMethod"]:checked').val()
            };
            // ===============================
            // 1️⃣ LOG KE CONSOLE (WAJIB)
            // ===============================
            console.group('🧭 Wizard Step 1 Data');
            console.table(step1Data);
            console.groupEnd();

            // ===============================
            // 2️⃣ CEK APAKAH ADA YANG KOSONG
            // ===============================
            const emptyFields = Object.entries(step1Data)
                .filter(([k, v]) => v === null || v === undefined || v === '')
                .map(([k]) => k);

            //if (emptyFields.length > 0) {
            //    console.warn('❌ Field kosong di Step 1:', emptyFields);
            //    alert('Mohon lengkapi field: ' + emptyFields.join(', '));
            //    return;
            //}

            // ===============================
            // 3️⃣ SIMPAN KE WIZARD STATE
            // ===============================
            ReconcileWizard.step1 = step1Data;

            console.info('✅ Step 1 tersimpan:', ReconcileWizard.step1);

            // ===============================
            // PINDAH STEP
            // ===============================
            $wizard.smartWizard("next");

            // ===============================
            // STEP 2 INIT
            // ===============================
            setTimeout(() => {
                TableForm2.Init();
                $('#pnlEditForm').hide();

                if ($.fn.DataTable.isDataTable('#TblSelectedSONumber')) {
                    $('#TblSelectedSONumber')
                        .DataTable()
                        .columns.adjust()
                        .draw();
                }
            }, 150);
        });

        $('#btnNext2').on('click', async function (e) {
            e.preventDefault();
            e.stopPropagation();
            
            const step1Data = {
                company: $('#ddlCompanySelectSONumber').val(),
                customer: $('#ddlCustomerSelectSONumber').val(),
                year: $('#ddlRecuringYear').val(),
                productType: $('#ddlProductType').val(),
                bapsType: $('#ddlBAPSType').val(),
                batch: $('#ddlSIROSelectBatch').val(),
                searchMethod: $('input[name="searchMethod"]:checked').val()
            };

            // ===============================
            // 1️⃣ LOG KE CONSOLE (WAJIB)
            // ===============================
            console.group('🧭 Wizard Step 1 Data');
            console.table(step1Data);
            console.groupEnd();

            // ===============================
            // 2️⃣ CEK APAKAH ADA YANG KOSONG
            // ===============================
            const emptyFields = Object.entries(step1Data)
                .filter(([k, v]) => v === null || v === undefined || v === '')
                .map(([k]) => k);

            //if (emptyFields.length > 0) {
            //    console.warn('❌ Field kosong di Step 1:', emptyFields);
            //    alert('Mohon lengkapi field: ' + emptyFields.join(', '));
            //    return;
            //}

            // ===============================
            // 3️⃣ SIMPAN KE WIZARD STATE
            // ===============================
            ReconcileWizard.step1 = step1Data;

            console.info('✅ Step 1 tersimpan:', ReconcileWizard.step1);


            $wizard.smartWizard("next");
            TableSummaryRI.Init();
        });


        //$('#btnNext24').on('click', async function () {
        //    

        //    const $panel = $('#pnlSelectCriteria');
        //    //const Method = $("input[name='searchMethod']:checked").val() || "";

        //    if (!validateFields($panel)) return;

        //    saveStepData($panel);

        //    //await FormControl.Init(Method);

        //    // PINDAH STEP DULU
        //    $wizard.smartWizard("next");

        //    // TUNGGU STEP KE-2 AKTIF & RENDER
        //    setTimeout(() => {
        //        //Table.Init();
        //        $('#pnlEditForm').hide();
        //        // WAJIB untuk DataTable dalam wizard
        //        if ($.fn.DataTable.isDataTable('#TblSelectedSONumber')) {
        //            $('#TblSelectedSONumber')
        //                .DataTable()
        //                .columns.adjust()
        //                .draw();
        //        }
        //    }, 150);
        //});

        //$('#btnNext23').on('click', function () {
        //    //console.log('hit next2')
        //    //const $form = $("#formBAPSAndInvoice");
        //    ////
        //    //if (validateFields($form)) {
        //    //    saveStepData($form);

        //    //    const qs = new URLSearchParams(window.location.search);
        //    //    const enc = qs.get("e");

        //    //    let editObj = null;

        //    //    if (enc) {
        //    //        try {
        //    //            const bytes = CryptoJS.AES.decrypt(enc, "SECRET_KEY");
        //    //            const decrypted = bytes.toString(CryptoJS.enc.Utf8);
        //    //            if (decrypted) {
        //    //                editObj = JSON.parse(decrypted);
        //    //            }
        //    //        } catch (err) {
        //    //            console.error("Decrypt error:", err);
        //    //            editObj = null;
        //    //        }
        //    //    }
        //    //    //
        //    //    const FormData = {
        //    //        // ========================
        //    //        // 🔹 Select Criteria
        //    //        // ========================
        //    //        CompanyInvoice: $("#ddlCompanySelectSONumber").val() || "",
        //    //        CustomerInvoice: $("#ddlCustomerSelectSONumber").val() || "",
        //    //        RecurringYear: ($("#ddlRecuringYear").val() || "").trim(),
        //    //        ProductType: $("#ddlProductType").val() || "",
        //    //        BAPSType: $("#ddlBAPSType").val() || "",
        //    //        Batch: $("#ddlSIROSelectBatch").val() || "",
        //    //        Method: $("input[name='searchMethod']:checked").val() || ""
        //    //    };
        //    //    //
        //    //    // -----------------------------
        //    //    // 🔥 Simpan ke sessionStorage
        //    //    // -----------------------------
        //    //    sessionStorage.setItem("FormData", JSON.stringify(FormData));
        //    //    if (typeof SummaryControll !== "undefined" && SummaryControll.init) {
        //    //        SummaryControll.init();
        //    //    }
        //    //    // Next step
        //    //    $wizard.smartWizard("next");

        //    //} else {
        //    //    $('html, body').animate({ scrollTop: $form.offset().top - 100 }, 300);
        //    //}
        //    //

        //    //const $panel = $('#pnlSelectSONumber');
        //    //const Method = $("input[name='searchMethod']:checked").val() || "";

        //    //if (!validateFields($panel)) return;

        //    //saveStepData($panel);

        //    //await FormControl.Init(Method);

        //    // PINDAH STEP DULU
        //    //$wizard.smartWizard("next");
        //    //
        //    // //TUNGGU STEP KE-2 AKTIF & RENDER
        //    //setTimeout(() => {
        //    //    
        //    //    TableSummary.Init();
        //    //    // WAJIB untuk DataTable dalam wizard
        //    //    //    if ($.fn.DataTable.isDataTable('#SummaryReconcileInput')) {
        //    //    //        $('#SummaryReconcileInput')
        //    //    //            .DataTable()
        //    //    //            .columns.adjust()
        //    //    //            .draw();
        //    //    //    }
        //    //}, 150);
        //    //
        //    $wizard.smartWizard("next");


        //});

        $("#formDetailSONumber").on("click", function (e) {
            e.preventDefault();
            $("#pnlListSONumber").hide();
            $("#pnlSelectedSONumber").hide();
            $("#sectionDetailSONumber").fadeIn();
            if ($.fn.DataTable.isDataTable('#TblDetailSONumber')) {
                $('#TblDetailSONumber').DataTable().ajax.reload();
            } else {
                TableDetailSonumber.Init();
            }
        });

        //$('#ddlDecision').on('change', function () {
        //    
        //    const decision = $(this).val();

        //    if (decision === 'Hold') {
        //        $('#holdSection').slideDown(200);
        //    } else {
        //        $('#holdSection').slideUp(200);

        //        // Optional: reset value jika bukan Hold
        //        $('#holdSection')
        //            .find('select, input') 
        //            .val('')
        //            .trigger('change');
        //    }
        //});



        function parseIndoNumber(val) {
            if (!val) return 0;
            val = val.replace(/\./g, '');
            val = val.replace(/,/g, '.');

            return parseFloat(val) || 0;
        }

        

        $('#btnBack1').on('click', async function () {
            //

            const $panel = $('#pnlSelectSONumber');
            const Method = $("input[name='searchMethod']:checked").val() || "";

            if (!validateFields($panel)) return;

            saveStepData($panel);

            await FormControl.Init(Method);

            // PINDAH STEP DULU
            $wizard.smartWizard("next");

            // TUNGGU STEP KE-2 AKTIF & RENDER
            setTimeout(() => {
                Table.Init();

                // WAJIB untuk DataTable dalam wizard
                if ($.fn.DataTable.isDataTable('#TblSelectedSONumber')) {
                    $('#TblSelectedSONumber')
                        .DataTable()
                        .columns.adjust()
                        .draw();
                }
            }, 150);
        });


        $('.btnPrev').on('click', () => $wizard.smartWizard("prev"));
        $('#btnCancel').on('click', () => {
            
            $wizard.smartWizard("reset");
            updateProgress(0);

            window.location.href = "/RevenueAssurance/NewBAPS/ReconcileInput";
        });

        $('#btnCancelSummary').on('click', () => {
            
            $wizard.smartWizard("reset");
            updateProgress(0);

            window.location.href = "/RevenueAssurance/NewBAPS/ReconcileInput";
        });

    };

    return { Init: init };
})();


$(function () { SmartWizardControl.Init(); });
