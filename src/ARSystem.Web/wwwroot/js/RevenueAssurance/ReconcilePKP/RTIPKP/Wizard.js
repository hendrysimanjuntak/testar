
let currentStep = 0;
const totalStep = 3;

$(async function () {
    await Control.Init();

});

var Redirect = {
    RTIGrid: function () {
        var url = "/RevenueAssurance/ReconcilePKP/RTIPKP";
        window.location.href = url;
    }
}

var Control = {
    Init: async function () {
        Reset.Init();
        updateWizard();

        $("#btnCancel").off("click").on("click", function () {
            Redirect.RTIGrid();
        });

        $("#btnSearch").off("click").on("click", function () {
            var valInvoiceType = $("input[name='fInvoiceType']:checked").val();
            if (valInvoiceType == '1') {
                Reset.SearchNew();

            } else if (valInvoiceType == '2') {
                Reset.SearchRecurring();
            }
        });

        $("#btnReset").off("click").on("click", function () {
            var valInvoiceType = $("input[name='fInvoiceType']:checked").val();
            if (valInvoiceType == '1') {
                Reset.New();

            } else if (valInvoiceType == '2') {
                Reset.Recurring();
            }
        });

        $('input[name="fInvoiceType"]').on('change', function () {
            var valInvoiceType = $("input[name='fInvoiceType']:checked").val();
            if (valInvoiceType == '1') {
                Reset.New();

            } else if (valInvoiceType == '2') {
                Reset.Recurring();
            }
        });
    },
}

Reset = {
    Init: function () {
        Reset.New();
    },
    New: function () {
        $('#filterRequestNumber').show();
        $('#filterDeploymentGroup').hide();
        $('#tableNew').hide();
        $('#tableRecurring').hide();
        TableNewCustomer.Init();
        TableNewSelectedCustomer.Init();
        TableRecurring.Init();
        $('#fDeploymentGroup').val(null);
        $('#fRequestNumber').val(null);
    },
    Recurring: function () {
        $('#filterDeploymentGroup').show();
        $('#filterRequestNumber').hide();
        $('#tableNew').hide();
        $('#tableRecurring').hide();
        TableNewCustomer.Init();
        TableNewSelectedCustomer.Init();
        TableRecurring.Init();
        $('#fDeploymentGroup').val(null);
        $('#fRequestNumber').val(null);
    },
    SearchNew: function () {
        $('#tableNew').show();
        $('#tableRecurring').hide();
        TableNewCustomer.Init();
        TableNewSelectedCustomer.Init();
        TableNewCustomer.Search();
        TableNewSelectedCustomer.Search();
    },
    SearchRecurring: function () {
        $('#tableNew').hide();
        $('#tableRecurring').show();
        TableRecurring.Init();
        TableRecurring.Search();
    },
    Cancel: function () {
        btnCancelAfter
    }
}

function updateWizard() {
    $('.wizard-step').each(function (index) {
        $(this).removeClass('active completed');

        if (index < currentStep) {
            $(this).addClass('completed');
        }
        else if (index === currentStep) {
            $(this).addClass('active');
        }
    });

    $('.wizard-line').each(function (index) {
        $(this).removeClass('active completed');

        if (index < currentStep) {
            $(this).addClass('completed');
        }
        else if (index === currentStep) {
            $(this).addClass('active');
        }
    });

    $('.wizard-step-content')
        .removeClass('active')
        .eq(currentStep)
        .addClass('active');

    let percent = (currentStep / (totalStep - 1)) * 100;
    $('.progress-bar')
        .css('width', percent + '%')
        .attr('aria-valuenow', percent);

    $('#btnCancel').toggle(currentStep === 0);
    $('#btnPrev').toggle(currentStep > 0);

    if (currentStep === totalStep - 1) {
        $('#btnNext').html('<i class="fa fa-save me-1"></i> Submit');
    } else {
        $('#btnNext').text('Next >>');
    }
}

$('#btnNext').click(function () {
    if (!validateStep(currentStep)) return;

    if (currentStep < totalStep - 1) {
        currentStep++;
        updateWizard();
    } else {
        // SUBMIT ACTION
        //submitForm();
    }
});

$('#btnPrev').click(function () {
    if (currentStep > 0) {
        currentStep--;
        updateWizard();
    }
});

function validateStep(step) {

    //if (step === 0) {
    //    if (!$('#RequestNumber').val()) {
    //        alert("Request Number wajib diisi");
    //        return false;
    //    }
    //}

    //if (step === 1) {
    //    if (!$('#RTINumber').val()) {
    //        alert("RTI Number wajib diisi");
    //        return false;
    //    }
    //}

    return true;
}



