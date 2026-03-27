
$(function () {
    Control.Init();
    Reset.Init();
});

var Redirect = {
    TaxInvoiceGrid: function () {
        blockPage();
        var url = "/Finance/ARD/TaxInvoice";
        window.location.href = url;
    }
}

var Control = {
    Init: function () {
        Control.Button();
        Control.FileChoose();
        Control.Submit();
    },
    Button: function () {
        $("#btnBack").off("click").on("click", function () {
            Redirect.TaxInvoiceGrid();
        });

        $("#btnPopUpChooseFile").off("click").on("click", function () {
            $("#mdlUpload").modal("show");
        });

        $("#btnDownloadTemplate").off("click").on("click", function () {
            var url = "/Finance/ARD/TaxInvoice/Generate/ExcelTemplate";
            window.open(url, '_blank');
        });
    },
    Submit: function () {
        const btnSubmit = document.querySelector(".card-footer button[type='submit']");
        const fileInput = document.getElementById("fileInput");

        btnSubmit.addEventListener("click", async function () {

            if (!$("#formGrid").parsley().validate()) return;

            const confirmResult = await Swal.fire({
                title: "Are you sure want to submit?",
                html: `<p> You will not be able to undo this process. </p>`,
                icon: "question",
                showCancelButton: true,
                cancelButtonText: "Cancel",
                confirmButtonText: "Yes",
                confirmButtonColor: "#0d47a1",
                cancelButtonColor: "#d33"
            });

            if (!confirmResult.isConfirmed) return;

            if (fileInput.files.length === 0) {
                alert("Choose File First!!");
                return;
            }

            let formData = new FormData();
            let moduleID = $("#fModule").val() === '' ? null : parseInt($("#fModule").val());

            formData.append("ModuleID", moduleID);
            formData.append("fileExcel", fileInput.files[0]);

            let totalRowExcel = 0;

            try {
                btnSubmit.disabled = true;
                blockPage();

                const response = await apiCallForm(
                    "ARD",
                    "/Invoices/TaxInvoice/UploadExcel",
                    formData
                );

                if (!response.ok) {
                    const errText = await response.text();
                    throw new Error(errText || "Upload Failed.");
                    unblockPage();
                }

                const result = await response.json();
                totalRowExcel = result.data.totalRowExcel;

                var subtextSubmit = "<p> 1 tax invoice number has been created. </p>";
                if (totalRowExcel > 1) {
                    subtextSubmit = `<p> <b>${totalRowExcel}</b> tax invoice numbers have been created. </p>`;
                }
                unblockPage();

                await Swal.fire({
                    icon: 'success',
                    title: 'Submitted Successfully',
                    html: subtextSubmit,
                    confirmButtonText: 'OK',
                });

                $("#mdlUpload").modal("hide");
                Redirect.TaxInvoiceGrid();

            } catch (err) {
                console.error(err);

                Swal.fire({
                    icon: 'error',
                    title: 'Upload Failed',
                    text: err.message || 'Something went wrong'
                });

            } finally {
                btnSubmit.disabled = false;
                unblockPage();
            }
        });
    },
    FileChoose: function () {
        const dropArea = document.getElementById("dropArea");
        const fileInput = document.getElementById("fileInput");

        const uploadTemplate = document.getElementById("uploadTemplate");
        const previewContainer = document.getElementById("previewContainer");
        const previewFileName = document.getElementById("previewFileName");
        const previewFileSize = document.getElementById("previewFileSize");
        const previewProgressBar = document.getElementById("previewProgressBar");
        const previewProgressText = document.getElementById("previewProgressText");

        const btnSave = document.querySelector(".modal-footer .saveData");
        const btnCancel = document.querySelector(".modal-footer .btn-secondary");
        const btnDeleteFile = document.getElementById("btnDeleteFile");

        let selectedFile = null;
        Func.Init();

        //SHOW PREVIEW + HIDE TEMPLATE
        function showPreviewContainer(file) {
            previewContainer.style.display = "block";
            uploadTemplate.style.display = "none";

            previewFileName.textContent = file.name;
            previewFileSize.textContent = (file.size / 1024).toFixed(1) + " KB";

            previewProgressBar.style.width = "0%";
            previewProgressText.textContent = "0%";

            btnSave.style.display = "inline-block";
        }

        // RESET STATE (DELETE FILE)
        function resetUpload() {
            selectedFile = null;
            fileInput.value = "";
            previewContainer.style.display = "none";
            uploadTemplate.style.display = "block";
            btnSave.style.display = "none";
            previewProgressBar.style.width = "0%";
            previewProgressText.textContent = "0%";

            $("#FormInput").parsley().reset();
        }

        // DELETE
        btnDeleteFile.addEventListener("click", function () {
            resetUpload();
            $("#txtAttachmentFile").val(null);
        });

        // CANCEL
        btnCancel.addEventListener("click", function () {
            if (selectedFile == null)
                resetUpload();

            else if ($("#txtAttachmentFile").val() == null) {
                resetUpload();
            }
            else if (previewProgressText.textContent != "100%") {
                $("#txtAttachmentFile").val(null);
            }
        });

        // FILE CHANGED (CHOOSE FILE)
        fileInput.addEventListener("change", function () {
            selectedFile = this.files[0];
            if (!selectedFile) return;

            $("#fileInput").parsley().validate();

            if ($("#fileInput").parsley().isValid()) {
                showPreviewContainer(selectedFile);
                handleFileUpload(selectedFile);
            }
        });

        // DRAG OVER
        dropArea.addEventListener("dragover", function (e) {
            e.preventDefault();
            dropArea.classList.add("bg-light");
        });

        // DRAG LEAVE
        dropArea.addEventListener("dragleave", function (e) {
            e.preventDefault();
            dropArea.classList.remove("bg-light");
        });

        // DROP FILE
        dropArea.addEventListener("drop", function (e) {
            e.preventDefault();
            dropArea.classList.remove("bg-light");

            const file = e.dataTransfer.files[0];
            if (!file) return;

            selectedFile = file;

            // Put file into input
            fileInput.files = e.dataTransfer.files;

            $("#fileInput").parsley().validate();

            if ($("#fileInput").parsley().isValid()) {
                showPreviewContainer(file);
                handleFileUpload(file);
            }
        });

        // SAVE
        btnSave.addEventListener("click", async function () {
            $("#txtAttachmentFile").val(fileInput.files[0].name);
            $("#mdlUpload").modal('hide');
            $("#formGrid").parsley().reset();
        })
    }
}


var Reset = {
    Init: function () {
        Reset.Filter();
        Reset.Validation();
    },
    Filter: function () {
        $("#formGrid").parsley().reset();
    },
    Validation: function () {
        $("#previewProgressNotif").show();
        $("#previewResultWarning").hide();
        $("#previewResultSuccess").hide();
        $("#previewResult_FillColumn").text(0);
        $("#previewResult_MissingColumn").text(0);
        $("#previewResult_EmptyColumn").text(0);
        $("#listMissingColumn").hide();
        $("#listEmptyColumn").hide();
        $("#resultInvoiceNumber").hide();
        $("#resultInvoiceNumberExist").hide();
        $("#resultTaxInvoiceNumber").hide();
    }
}

var Helper = {
    formatDateToLocalISO: function (input) {
        const parsedDate = new Date(Date.parse(input));
        return parsedDate.toISOString();
    }
}

var Func = {
    Init: function () {
        Func.ValidasiMaxSize();
        Func.ValidasiExtensionExcel();
    },
    FileSizeToMB: function (fileSize) {
        var sizeFile = fileSize / (1024 * 1024);
        return sizeFile;
    },
    ValidasiMaxSize: function () {
        //2Mb = 2048 Kb
        window.Parsley.addValidator('maxFileSize', {
            validateString: function (_value, maxSize, parsleyInstance) {
                if (!window.FormData) {
                    return true;
                }
                else {
                    var files = parsleyInstance.$element[0].files;
                    return files.length != 1 || files[0].size <= maxSize * 1024;
                }
            },
            requirementType: 'integer',
            messages: {
                en: 'Maximum file size is 2 Mb.',
            }
        });
    },
    ValidasiExtensionExcel: function () {
        window.Parsley.addValidator('fileextension', {
            requirementType: 'string',

            validateString: function (value, requirement, parsleyInstance) {
                if (!window.FormData) return true;

                let allowedExt = requirement.split(',');
                let file = parsleyInstance.$element[0].files[0];
                if (!file) return true;

                let fileExt = file.name.split('.').pop().toLowerCase();
                return allowedExt.includes(fileExt);
            },

            messages: {
                en: 'File must be XLS or XLSX.'
            }
        });
    }
}

function openFile() {
    const input = document.getElementById('fileInput');
    input.value = null;
    input.click();
}

async function handleFileUpload(file) {
    if (!file) return;

    uploadedFile = file;

    const allowedExtensions = ["xls", "xlsx"];
    const fileExt = file.name.split('.').pop().toLowerCase();
    const btnSave = document.querySelector(".modal-footer .saveData");
    const btnCancel = document.querySelector(".modal-footer .btn-secondary");
    const btnDeleteFile = document.getElementById("btnDeleteFile");


    if (!allowedExtensions.includes(fileExt)) {
        return Swal.fire("Invalid File", "Only XLS/XLSX allowed!", "error");
    }

    if (file.size > 2 * 1024 * 1024) {
        return Swal.fire("Too Large", "Max 2 MB allowed!", "error");
    }

    // UI Setup
    $("#previewFileName").text(file.name);
    $("#previewFileSize").text((file.size / 1024 / 1024).toFixed(2) + " MB");

    $("#previewProgressBar")
        .css("width", "0%")
        .addClass("progress-bar-striped progress-bar-animated");

    if (fileInput.files.length === 0) {
        alert("Choose File First!!");
        return;
    }

    let formData = new FormData();
    let moduleID = $("#fModule").val() == '' ? null : parseInt($("#fModule").val());
    formData.append("ModuleID", moduleID);
    formData.append("fileExcel", file);
    btnSave.disabled = true;
    btnCancel.disabled = true;
    btnDeleteFile.disabled = true;
    Reset.Validation();

    try {
        const response = await apiCallForm(
            "ARD",
            "/Invoices/TaxInvoice/ProgressUpload",
            formData
        );

        if (!response.ok) {
            const errText = await response.text();
            throw new Error(errText || "Upload Failed.");
            $("#previewProgressNotif").hide();
        }

        result = await response.json();
        $("#previewProgressBar").css("width", result.data.percent + "%");
        $("#previewProgressText").text(result.data.percent + "%");

        if (result.data.percent === 100) {
            btnSave.disabled = false;
            btnCancel.disabled = false;
            btnDeleteFile.disabled = false;
            $("#previewProgressNotif").hide();
            $("#previewResultSuccess").show();
        }
        else {
            btnCancel.disabled = false;
            btnDeleteFile.disabled = false;
            $("#previewProgressNotif").hide();
            $("#previewResultWarning").show();

            // Total Filled Column
            const countFilled = result.data.filledColumn;
            const idIconFilled = "#iconFilledColumn";
            const requiredCountFilled = result.data.totalColumn;
            $("#previewResult_FillColumn").text(countFilled);
            setColumnStatus(idIconFilled, countFilled, requiredCountFilled);

            if (countFilled > 0) {
                $(".excelEmpty").hide();
                $(".excelWarning").show();

                // Total Missing Column
                const countMissing = result.data.missingColumn.length;
                const idIconMissing = "#iconMissingColumn";
                const requiredCountMissing = 0;
                $("#previewResult_MissingColumn").text(countMissing);
                setColumnStatus(idIconMissing, countMissing, requiredCountMissing);

                if (countMissing > 0) {
                    $("#listMissingColumn").show();
                    let htmlMissingColumn = '';
                    $.each(result.data.missingColumn, function (i, item) {
                        htmlMissingColumn += `- ${item}<br>`;
                    });

                    $('#previewResult_MissingColumnList').html(htmlMissingColumn);
                }

                // Total Empty Column
                const countEmpty = result.data.emptyColumn.length;
                const idIconEmpty = "#iconEmptyColumn";
                const requiredCountEmpty = 0;
                $("#previewResult_EmptyColumn").text(countEmpty);
                setColumnStatus(idIconEmpty, countEmpty, requiredCountEmpty);

                if (countEmpty > 0) {
                    $("#listEmptyColumn").show();
                    let htmlEmptyColumn = '';
                    $.each(result.data.emptyColumn, function (i, item) {
                        htmlEmptyColumn += `- ${item}<br>`;
                    });

                    $('#previewResult_EmptyColumnList').html(htmlEmptyColumn);
                }
            }
            else {
                $(".excelWarning").hide();
                $(".excelEmpty").show();
            }

            if (result.data.invoiceNumber.length > 0) {
                $("#resultInvoiceNumber").show();
                $("#previewResult_InvoiceNumber").text(result.data.invoiceNumber.length);

                let htmlinvoiceNumberColumn = '';
                $.each(result.data.invoiceNumber, function (i, item) {
                    htmlinvoiceNumberColumn += `- ${item}<br>`;
                });
                $('#previewResult_InvoiceNumberList').html(htmlinvoiceNumberColumn);
            }

            if (result.data.invoiceNumberExist.length > 0) {
                $("#resultInvoiceNumberExist").show();
                $("#previewResult_InvoiceNumberExist").text(result.data.invoiceNumberExist.length);

                let htmlinvoiceNumberExistColumn = '';
                $.each(result.data.invoiceNumberExist, function (i, item) {
                    htmlinvoiceNumberExistColumn += `- ${item}<br>`;
                });
                $('#previewResult_InvoiceNumberExistList').html(htmlinvoiceNumberExistColumn);
            }

            if (result.data.taxInvoiceNumber.length > 0) {
                $("#resultTaxInvoiceNumber").show();
                $("#previewResult_TaxInvoiceNumber").text(result.data.taxInvoiceNumber.length);

                let htmltaxInvoiceNumberColumn = '';
                $.each(result.data.taxInvoiceNumber, function (i, item) {
                    htmltaxInvoiceNumberColumn += `- ${item}<br>`;
                });
                $('#previewResult_TaxInvoiceNumberList').html(htmltaxInvoiceNumberColumn);
            }
        }
    }
    catch (err) {
        console.error(err);
        alert(err.message);
    }
}

async function apiCallForm(apiType, endpoint, formData) {
    apiType = apiType.toLowerCase();
    const baseUrl = normalizedApiUrls[apiType];
    const fullUrl = baseUrl + endpoint;

    return await fetch(fullUrl, {
        method: "POST",
        body: formData,
        credentials: "include"
    });
}


function setColumnStatus(idIcon, count, requiredCount) {
    const icon = $(idIcon);
    icon.removeClass();

    if (count === requiredCount) {
        icon.addClass('bx bx-check text-success');
    } else {
        icon.addClass('bx bx-x text-danger');
    }
}

function blockPage() {
    $('#loadingOverlay').show();
}

function unblockPage() {
    $('#loadingOverlay').hide();
}