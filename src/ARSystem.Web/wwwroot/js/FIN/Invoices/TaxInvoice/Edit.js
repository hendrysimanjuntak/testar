
var dr = $("#DataReq").val();
var dataReq = JSON.parse(dr);

$(async function () {
    await Control.Init();

});

var Redirect = {
    TaxInvoiceGrid: function () {
        blockPage();
        var url = "/Finance/ARD/TaxInvoice";
        window.location.href = url;
    }
}

var Control = {
    Init: async function () {
        Control.DatePicker();
        Control.Submit();
        $(".btnBack").off("click").on("click", function () {
            Redirect.TaxInvoiceGrid();
        });
        $('#btnTaxInvoiceDate').on('click', function () {
            $('#txtTaxInvoiceDate').datepicker('show');
        });

    },
    DatePicker: async function () {
        try {
            var currDate = new Date();


            $("#txtTaxInvoiceDate").datepicker({
                language: 'id',
                format: 'dd-mm-yyyy',
                autoclose: true,
                todayHighlight: true,
                orientation: "auto bottom",
                templates: {
                    leftArrow: '<i class="bx bx-chevron-left"></i>',
                    rightArrow: '<i class="bx bx-chevron-right"></i>'
                }
            })
        } catch (error) {
            alert(error);
        }
    },
    Submit: function () {
        const btnSubmit = document.querySelector(".btnSubmit");

        btnSubmit.addEventListener("click", async function (e) {
            e.preventDefault();

            if (!$("#formGrid").parsley().validate()) return;

            //validate for is that any data edit
            var editData = 0;
            if (dataReq.TaxInvoiceNumber.trim() != $("#txtTaxInvoiceNumber").val().trim()) {
                editData += 1
            }
            if (formatDate(dataReq.TaxInvoiceDate) != $("#txtTaxInvoiceDate").val()) {
                editData += 1
            }
            if (dataReq.Remarks != $("#txtRemarks").val().trim()) {
                editData += 1
            }
            if (editData == 0) {
                await Swal.fire({
                    icon: "warning",
                    title: "There is no edit data.",
                    confirmButtonText: "OK",
                    confirmButtonColor: "#696cff"
                });
                return;
            }

            const confirmResult = await Swal.fire({
                title: "Edit Tax Information Needs Approval.",
                text: "Before continue to the next process, you have to wait approval for the changes.",
                icon: "warning",
                showCancelButton: true,
                confirmButtonText: "Yes",
                cancelButtonText: "Cancel",
                confirmButtonColor: "#696cff",
                cancelButtonColor: "#ff3e1d"
            });

            if (!confirmResult.isConfirmed) return;


            try {
                blockPage();
                btnSubmit.disabled = true;

                const params = {
                    TaxInvoiceID: dataReq.ID,
                    TaxInvoiceEditID: dataReq.taxInvoiceEditID,
                    RequestNumber: dataReq.RequestNumber,
                    InvoiceNumber: dataReq.InvoiceNumber,
                    TaxInvoiceNumber: $("#txtTaxInvoiceNumber").val().trim(),
                    TaxInvoiceDateString: $("#txtTaxInvoiceDate").val(),
                    Remarks: $("#txtRemarks").val().trim(),
                    StatusApprovalID: dataReq.StatusApprovalID,
                    CreatedBy: dataReq.RequestorID,
                    CreatedDate: dataReq.CreatedDate,
                    CompanyGroupID: dataReq.CompanyGroupID,
                    CompanyID: dataReq.CompanyID,
                    IsActive: dataReq.IsActive,
                };

                const response = await apiCallJson(
                    "ARD",
                    "/Invoices/TaxInvoiceEdit/Update",
                    params
                );

                if (!response.ok) {
                    throw new Error(await response.text());
                }

                unblockPage();

                await Swal.fire({
                    icon: "success",
                    title: "Updated Successfully",
                    text: "Tax invoice from invoice number " + dataReq.InvoiceNumber + " has been updated.",
                    confirmButtonText: "OK",
                    confirmButtonColor: "#696cff"
                });

                Redirect.TaxInvoiceGrid();

            } catch (err) {
                Swal.fire({
                    icon: "error",
                    title: "Error",
                    text: err.message,
                    confirmButtonColor: "#696cff"
                });
            } finally {
                btnSubmit.disabled = false;
                unblockPage();
            }
        });
    }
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

function formatDate(dateTimeString) {
    if (!dateTimeString) return '';

    const [datePart] = dateTimeString.split('T'); // 2025-01-08
    const [year, month, day] = datePart.split('-');

    return `${day}-${month}-${year}`;
}


function blockPage() {
    $('#loadingOverlay').show();
}

function unblockPage() {
    $('#loadingOverlay').hide();
}