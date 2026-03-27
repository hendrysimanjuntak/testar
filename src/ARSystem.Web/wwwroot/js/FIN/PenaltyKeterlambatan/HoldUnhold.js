/*var Data = {};*/
let UploadInformation = {};
let AllPreviewList = [];
let ValidPreviewList = [];
let InvalidPreviewList = [];
let SelectedSONumb = [];
let AllPreviewCount = 0;
let InvalidCount = 0;
let ValidCount = 0;

$(function () {
    Binding.FilterCompany();
    Binding.FilterRequestType();
    Binding.FilterEditRequestType();
    Binding.FilterStatus();
    Binding.FilterOperator();
    Table.Init();
    $('#panelSummaryUpload').hide();
    $("#pnlUploadPreview").hide();
    $("#panelSummaryEdit").hide();

    $("#StartPeriod, #EndPeriod").datepicker({
        format: "dd-M-yyyy",
        autoclose: true
    });

    Control.Init();

    $(document).on("click", ".linkRemark", function () {
        var message = $(this).attr("rmrk");
        $("#rmrk").text(message);
        $("#mdlRemarkMessage").modal("show");
    });

    $(document).on("click", ".linkWarning", function () {
        var message = $(this).attr("rmrk");
        $("#rmrk").text(message);
        $("#mdlRemarkMessage").modal("show");
    });


    $(document).on("change", 'input[type="file"][asp-for="UploadInvoiceFile"]', function () {

        var file = this.files[0];
        if (!file) return;

        var fileName = file.name;
        var ext = fileName.split('.').pop().toLowerCase();
        var size = file.size;

        var allowedExt = ["xls", "xlsx"];
        var maxSize = 2 * 1024 * 1024; // 2 MB

        if ($.inArray(ext, allowedExt) === -1) {
            showUploadWarning("File tidak valid. Hanya XLS atau XLSX yang diperbolehkan.");
            resetFileInput(this);
            return;
        }

        if (size > maxSize) {
            showUploadWarning("Ukuran file maksimal 2 MB.");
            resetFileInput(this);
            return;
        }

        // valid
        $("#rfileName").val(fileName);
    });


});



var Control = {
    Init: function () {
        Helper.DateTime.initDatePicker('.datepicker');
        Helper.DateTime.initDatePicker('dpStartInvoice', 'tbSearchMonthStart', 'tbSearchYearStart', 'tbMonthPickerStart');
        Helper.DateTime.initDatePicker('dpEndInvoice', 'tbSearchMonthEnd', 'tbSearchYearEnd', 'tbMonthPickerEnd');
        /*Helper.DateTime.initDatePicker('StartPeriod', 'EndPeriod');*/

        $("#btSearch").off("click").on("click", function () {
            Table.Search();
        });
        $("#btReset").off("click").on("click", function () {
            $("#fsCustomerID").val("").trigger("change");
            $("#fsStatus").val("0").trigger("change");
            $("#fsCompanyID").val("").trigger("change");
            $("#fsInvNumber").val("").trigger("change");
        });
        $("#btBackAdd").off("click").on("click", function () {
            window.location.reload();
        });
        $("#btBackEdit").off("click").on("click", function () {
            window.location.reload();
        });
        $("#btBackPreview").off("click").on("click", function () {
            $("#pnlUploadPreview").hide();
        });
        $("#btBackLog").on('click', function () {
            $("#modalLogHistory").modal('hide');
        });

        $(document).on('click', '.action-btn', function () {
            const action = $(this).data('action');
            const id = $(this).data('id');

            switch (action) {
                case 'edit':
                    Control.Edit(id);
                    break; // ✅ Hentikan di sini agar tidak lanjut ke loghistory

                case 'loghistory':
                    Control.ActionLog(id); // atau pass requestNumber juga kalau perlu
                    $('#modalLogHistory').modal('show'); // ✅ tampilkan modal
                    break;

                case 'download': // ✅ Tambahan baru
                    Control.Download(id);
                    break;

                default:
                    console.warn('Unknown action:', action);
            }
        });

        $("#btnSaveUpdate").off("click").on("click", function () {
            const ID = $("#ID").val();
            const ReqType = $("#ReqType").val();
            const Reason = $("#Reason").val();
            if (!$("#FmCreate").valid()) return;
            // ✅ Tambahkan konfirmasi sebelum menyimpan
            Common.Alert.Confirm(
                "<strong>Are you sure want to save this request_type?</strong><br><small>The status will be changed to request_type</small>",
                "Confirmation",
                function (isConfirmed) {
                    if (!isConfirmed) return;
                    if (!ID || ID.trim() === "") {
                        ActionAdd.SaveHoldUnhold({
                            ReqType: ReqType,
                            Reason: Reason
                        });
                    } else {
                        ActionAdd.UpdateHoldUnhold(); // ✏️ Update
                    }
                }
            );
        });


        $("#btnSaveAdd").off("click").on("click", function () {
            const ID = $("#ID").val();
            const ReqType = $("#ReqType").val();
            const Reason = $("#Reason").val();
            const Attachment = $('#iFileUploadPdf')[0]?.files[0] || null;

            if (!$("#FmCreate").valid()) return;

            Common.Alert.Confirm(
                "<strong>Are you sure want to save this request_type?</strong><br><small>The status will be changed to request_type</small>",
                "Confirmation",
                function (isConfirmed) {
                    if (!isConfirmed) return;

                    if (!ID || ID.trim() === "") {
                        ActionAdd.SaveHoldUnhold({
                            ReqType: ReqType,
                            Reason: Reason,
                            Attachment: Attachment   // ✔ Dikirim ke SaveHoldUnhold
                        });
                    } else {
                        ActionAdd.UpdateHoldUnhold();
                    }
                }
            );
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
                TableLogHoldUnhold.Search(rowData.id);
                //$('#mdlLog').modal('show');
            }
        });

        $("#selectFileButton").on('click', function () {
            $("#UploadInvoiceFile").trigger('click');
        });

        $("#UploadInvoiceFile").on("change", function () {

            if (!this.files || this.files.length === 0) {
                $("#rfileName").val("No file selected");
                return;
            }

            var file = this.files[0];
            var fileName = file.name;
            var ext = fileName.split('.').pop().toLowerCase();
            var size = file.size;

            var allowedExt = ["xls", "xlsx"];
            var maxSize = 2 * 1024 * 1024; // 2 MB

            // ❌ extension tidak valid
            if ($.inArray(ext, allowedExt) === -1) {
                showUploadWarning(
                    "File tidak valid.<br>Hanya <b>XLS</b> atau <b>XLSX</b> yang diperbolehkan."
                );
                resetInvoiceFile();
                return;
            }

            // ❌ size terlalu besar
            if (size > maxSize) {
                showUploadWarning("Ukuran file maksimal <b>2 MB</b>.");
                resetInvoiceFile();
                return;
            }

            // ✅ valid
            $("#rfileName").val(fileName);
        });


        $("#btnPreview").off("click").on("click", async function () {
            const isValid = $("#UploadInvoiceFile").valid();
            if (isValid) await Control.UploadSONumber();

        });

        $("#btnDownloadTemplate").off("click").on("click", function () {
            window.open(`/Finance/ARR/PenaltyKeterlambatan/DownloadTemplate`, '_blank');
        })
    },

    Add: function () { //Disini
        // Set judul modal menjadi "Add New BA Penalty"
        $('#captionTitle').text("Upload Invoice");
        // Tampilkan form add, sembunyikan panel utama
        $('#panelSummaryUpload').fadeIn();
        $('#pnlSummary').hide();

        // Reset semua input form
        $('#ID').val('');
        $('#CompanyID').val('').trigger('change');
        $('#OperatorID').val('').trigger('change');
        $('#PenaltyType').val('');
        $('#MaxDueDate').val('');
        $('#MaxPenalty').val('');
        $('#Numerator').val('');
        $('#Denominator').val('');
        $('#StartDate').val('');
        $('#EndDate').val('');
        $('#Description').val('');
        $('#IsActive').val('');

        $('#selectFileButtonPdf').on('click', function () {
            $('#iFileUploadPdf').click(); // trigger input file yang tersembunyi
        });

        $('#iFileUploadPdf').on('change', function () {
            debugger;
            const file = this.files[0];

            if (!file) {
                $('#rfileNamePdf').val('');
                return;
            }

            const fileName = file.name;
            const fileSize = file.size;
            const ext = fileName.split('.').pop().toLowerCase();

            const allowedExt = ['pdf', 'xls', 'xlsx'];
            const maxSize = 2 * 1024 * 1024; // 2 MB

            // ❌ VALIDASI TIPE FILE
            if (!allowedExt.includes(ext)) {
                showUploadWarning(
                    'Please upload a <b>PDF</b>, <b>XLS</b>, or <b>XLSX</b> file only.'
                );
                resetPdfFile();
                return;
            }

            // ❌ VALIDASI UKURAN
            if (fileSize > maxSize) {
                showUploadWarning('Maximum file size is <b>2 MB</b>.');
                resetPdfFile();
                return;
            }

            // ✅ VALID
            $('#rfileNamePdf').val(fileName);
        });



        // Jalankan binding untuk dropdown
        Binding.Company();
        Binding.Operator();
    },

    Edit: function (id) {
        const table = $('#tblSummary').DataTable();
        const data = table.rows().data().toArray().find(x => x.id == id); // Sesuaikan field ID jika berbeda
        if (data != null) {
            // Set Judul
            $('#captionTitle').text("Unhold Invoice");
            $('#panelSummaryEdit').fadeIn();
            $('#pnlSummary').hide();
            $('#mdlLog').modal('hide');
            // Set value input
            $('#ID').val(data.id);
            $('#InvNo').val(data.invNo);
            $('#EditCompanyID').val(data.companyID);
            $('#OperatorID').val(data.customerID);
            $('#EditReason').val(data.reason);
            $('#EditReqType').val(data.requestType);
            function formatDate(dateStr) {
                if (!dateStr) return "";
                const date = new Date(dateStr);
                const day = String(date.getDate()).padStart(2, '0');
                const month = String(date.getMonth() + 1).padStart(2, '0'); // bulan mulai dari 0
                const year = date.getFullYear();
                return `${day}-${month}-${year}`;
            }

            $('#StartDate').val(formatDate(data.startDate));
            $('#EndDate').val(formatDate(data.endDate));
            $('#Remarks').val(data.description || '');
            $('#IsActive').val(data.isActive || '');

            Binding.Company();
            Binding.Operator();
        } else {
            alert("Data tidak ditemukan.");
        }
    },

    ActionLog: function (id) {
        TableLogHoldUnhold.Search(id);
    },

    UploadSONumber: async function () {

        var fileInput = document.getElementById("UploadInvoiceFile");
        var formData = new FormData();
        formData.append('File', fileInput.files[0]);
        //formData.append('SubmissionTypeID', RequestData.SubmissionTypeID);
        //formData.append('TenantTypeCategory', RequestData.TenantTypeCategory);
        var s = Spinner.Create("#btnPreview");
        s.start();
        API.InvNumber(formData).then(ResponseApi => {
            AllPreviewList = [];
            ValidPreviewList = [];
            InvalidPreviewList = [];
            AllPreviewCount = 0;
            InvalidCount = 0;
            ValidCount = 0;
            $.each(ResponseApi.data, function (i, item) {

                AllPreviewCount++;
                if (item.errorMessage.trim() == "") {
                    ValidCount++;
                } else {
                    InvalidCount++;
                }
                var _DataPreview = {
                    InvNumber: item.invNo,
                    InvPenalty: item.invPenalty,
                    ReceiptFromOperator: item.receiptDate,
                    PenaltyAmount: item.penaltyAmount,
                    ErrorMessage: item.errorMessage,
                    //warningmessage: item.warningmessage,
                    WarningMessage: item.warningmessage,


                    CompanyID: item.companyID,
                    CustomerID: item.customerID,
                    Dpp: item.dPPAmount,
                    PercentagePenaltyToDPP: item.percentagePenaltyToDPP
                };
                if (item.errorMessage.trim() == "") {
                    ValidPreviewList.push(_DataPreview);
                } else {
                    InvalidPreviewList.push(_DataPreview);
                }
            });
            Table.Preview.LoadData();
            //Control.ValidationMessage();
            UploadInformation.TotalValid = ValidPreviewList.length;
            UploadInformation.TotalInvalid = InvalidPreviewList.length;
        }).catch(error => {
            Common.Alert.Error(error.message);
        }).finally(() => {
            s.stop();
            $("#pnlUploadPreview").fadeIn();
            $(window).trigger('resize');
        });
    },

    Download: function (id) {
        debugger;
        const table = $('#tblSummary').DataTable();
        const data = table.rows().data().toArray().find(x => x.id == id);

        if (!data) {
            Common.Alert.Warning("Data tidak ditemukan.");
            return;
        }

        if (!data.pathAttachment) {
            Common.Alert.Warning("Attachment tidak tersedia.");
            return;
        }

        // Sesuaikan dengan field mana yang kamu simpan dari backend
        const filePath = data.pathAttachment;
        const fullUrl = window.location.origin + filePath;

        window.open(fullUrl, "_blank");
    }

}

var ActionAdd = {
    //SaveHoldUnhold: async function () {

    //    //var Dataform = {
    //    //    CompanyID: $('#CompanyID').val(),
    //    //    CustomerID: $('#CustomerID').val(),
    //    //    PenaltyType: $('#PenaltyType').val(),
    //    //    DueDate: $('#MaxDueDate').val(),
    //    //    PercentageMaxPenalty: $('#MaxPenalty').val(),
    //    //    Numerator: $('#Numerator').val(),
    //    //    Denominator: $('#Denominator').val(),
    //    //    Description: $('#Remarks').val(),
    //    //    StartDate: $('#StartDate').val(),
    //    //    EndDate: $('#EndDate').val()
    //    //    //IsActive: $("#IsActive").is(":checked")
    //    //};
    //    
    //    API.SaveHoldUnhold(_DataPreview).then(ResponseApi => {
    //        let message = ResponseApi.message;
    //        Common.Alert.Success(`${message}`, function () {
    //            window.location.reload();
    //        });
    //    }).catch(e => {
    //        Common.Alert.Error(e);
    //    }).finally(() => {
    //    });
    //},

    SaveHoldUnhold: async function (param) {
        var s = Spinner.Create(this);
        try {
            s.start();

            if (!ValidPreviewList || ValidPreviewList.length === 0) {
                Common.Alert.Warning("No valid data to save.");
                return;
            }
            debugger;
            const RequestData = {
                RequestType: param.ReqType,
                Reason: param.Reason,
                Action: "saveHoldUnhold",
                HoldUnholdList: ValidPreviewList,
                Attachment: param.Attachment     // ✔ file masuk sini
            };

            const response = await API.SaveHoldUnhold(RequestData);
            Common.Alert.Success(response.message || "Data berhasil disimpan.", function () {
                window.location.reload();
            });

        } catch (error) {
            Common.Alert.Error(error.message || error);
        } finally {
            s.stop();
        }
    },


    UpdateHoldUnhold: async function () {
        var Dataform = {
            ID: $('#ID').val() || null,
            InvNo: $('#InvNo').val() || null,
            CompanyID: $('#EditCompanyID').val(),
            CustomerID: $('#OperatorID').val(),
            Reason: $('#EditReason').val(),
            RequestType: $('#EditReqType').val(),
            StatusID: $('#EditReqType').val()
        };
        API.UpdateHoldUnhold(Dataform).then(ResponseApi => {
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
        Table.Search();
    },
    Search: function () {
        //debugger;
        var tbl = CreateTable({
            apiType: "ARD",
            endpoint: "/PenaltyKeterlambatan/HoldUnhold",
            //endpoint: "/PenaltyKeterlambatan/Grid",
            //apiType: "ARD",
            //endpoint: "/BADownTime/Grid",
            tableId: "#tblSummary",
            columns: ColumnBuilder([
                {
                    type: 'actions',
                    buttons: [
                        {
                            label: 'Edit',
                            icon: '<i class="fa fa-edit"></i>',
                            className: 'btn-primary',
                            title: 'Edit',
                            showIf: () => true
                        },
                        {
                            label: 'LogHistory',
                            icon: '<i class="fa fa-history"></i>',
                            className: 'btn-primary',
                            title: 'Log History',
                            showIf: () => true
                        },
                        {
                            label: 'Download',
                            icon: '<i class="fa fa-download"></i>',
                            className: 'btn-primary',
                            title: 'Download Attachment',
                            showIf: (row) => !!row.pathAttachment // muncul kalau ada file
                        }
                    ]
                },
                'id',
                'requestType',
                'invNo',
                'invNoPayment',
                'companyID',
                'customerID',
                'status',
                {
                    data: 'dppAmount',
                    render: function (data) {
                        if (data == null)
                            return "";
                        return parseFloat(data).toLocaleString('en-US'); // hasil: 10,000,000
                    }
                },
                {
                    data: 'penaltyAmount',
                    render: function (data) {
                        if (data == null)
                            return "";
                        return parseFloat(data).toLocaleString('en-US'); // hasil: 10,000,000
                    }
                },
                'percentagePenaltyToDPP'
            ]),
            filter: () => ({
                CustomerID: $("#fsCustomerID").val(),
                CompanyID: $("#fsCompanyID").val(),
                StatusID: $("#fsStatus").val(),
                InvNo: $("#fsInvNumber").val(),
                StartPeriod: $("#StartPeriod").val(),
                EndPeriod: $("#EndPeriod").val()
            }),
            columnDefs: [
                { targets: '_all', className: "text-center" },
                { targets: (1, 2), visible: false }
            ],
            //order: [[7, 'desc']], // Sort kolom ke-8 descending
            excelCall: Table.ExportExcel,
        });
    },
    ExportExcel: function () {
        const CustomerID = $("#fsCustomerID").val();
        const CompanyID = $("#fsCompanyID").val();
        const StatusID = $("#fsStatus").val();
        const InvNo = $("#fsInvNumber").val();

        const payload = {
            CustomerID: CustomerID ? btoa(CustomerID) : null,
            CompanyID: CompanyID ? btoa(CompanyID) : null,
            StatusID: StatusID ? btoa(StatusID) : null,
            InvNo: InvNo ? btoa(InvNo) : null
        };

        fetch("/Finance/ARR/PenaltyKeterlambatan/ExportHoldUnhold", { //Disini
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
    },

    Preview: {
        LoadData: function () {

            var previewFilter = $('input[name="previewFilter"]:checked').val();
            switch (previewFilter) {
                case "All":
                    this.LoadTable(ValidPreviewList.concat(InvalidPreviewList));
                    break;
                case "Valid":
                    this.LoadTable(ValidPreviewList);
                    break;
                case "Invalid":
                    this.LoadTable(InvalidPreviewList);
                    break;
                default:
                    alert("Preview Type not valid.");
                    break; linkRemark
            }
        },
        LoadTable: function (dataToLoad) {
            var tblUploadPreview = $("#tblUploadPreview").DataTable({
                "orderCellsTop": true,
                "deferRender": true,
                "proccessing": true,
                "serverSide": false,
                "paging": true,
                "filter": true,
                "lengthMenu": [[10, 50, 100], ['10', '50', '100']],
                //"destroy": true,
                "destroy": false,
                "data": dataToLoad,
                "lengthMenu": [[5, 10, 25, 50], ['5', '10', '25', '50']],
                "buttons": [
                    {
                        text: '<i class="fa-regular fa-file-excel"></i> Excel',
                        titleAttr: 'Export to Excel',
                        className: 'ar-dt-button-excel',
                        action: function (e, dt, node, config) {
                        }
                    },
                    {
                        extend: 'colvis',
                        className: 'ar-dt-button-columns',
                        text: '<i class="fa fa-columns"></i> Column',
                        titleAttr: 'Show / Hide Columns'
                    }
                ],
                "dom": "<'row'<'col-md-6 col-sm-12'l><'col-md-6 col-sm-12 text-end'<'d-flex flex-column align-items-end'<'dt-buttons-wrap mb-2'B><f>>>>" +
                    "r<'table-scrollable't>" +
                    "<'row'<'col-md-5 col-sm-12'i><'col-md-7 col-sm-12 text-end'p>>",
                "columns": [
                    {
                        "data": null,
                        "render": function (data, type, row, meta) {
                            return meta.row + 1;
                        }
                    },
                    {
                        data: null, render: function (val, type, full) {
                            if (full.ErrorMessage != null && full.ErrorMessage != "" && full.ErrorMessage != undefined) {
                                return Helper.RenderLink(val, full, 'remark');
                            } else if (full.WarningMessage != null && full.WarningMessage != "" && full.WarningMessage != undefined) {
                                return Helper.RenderLink(val, full, 'warning');
                            } else {
                                return `<span style="color: #4CAF50;"><i class="fa-solid fa-circle-check"></i> Success</span>`;
                            }
                        }
                    },
                    {
                        data: "InvNumber"
                    },
                    {
                        data: "InvPenalty"
                    },
                    {
                        data: "ReceiptFromOperator", render: function (data) {
                            return Common.Format.ConvertJSONDate(data);
                        }
                    },
                    {
                        data: "PenaltyAmount", render: function (data) {
                            return Common.Format.FormatCurrency(data);
                        }
                    },

                    {
                        data: "CompanyID"
                    },
                    {
                        data: "CustomerID"
                    },
                    //{
                    //    data: "Dpp"
                    //},
                    {
                        data: "PercentagePenaltyToDPP"
                    }
                ],
                "columnDefs": [
                    { "targets": [0, 1, 2, 3, 4, 5], "orderable": false, "className": "dt-center" },
                    { "targets": [6, 7, 8], "visible": false },
                ],
                "createdRow": function (row, data, dataIndex) {
                    if (data.ErrorMessage != "" && data.ErrorMessage != null) {
                        $(row).addClass("highlight-error");
                    }
                    if (data.WarningMessage != "" && data.WarningMessage != null) {
                        $(row).addClass("highlight-warning");
                    }
                }
            });
        }
    }
}

var Binding = {
    Company: async function () {
        API.GetCompanyList().then(ResponseAPI => {
            $("#CompanyID").append("<option></option>"); // Optional: placeholder kosong
            ResponseAPI.data.forEach(({ companyCode, companyName }) => {
                $("#CompanyID").append(`<option value="${companyCode}">${companyName}</option>`);
            });
            $("#CompanyID").select2({
                placeholder: "Select Company",
                width: "100%"
            });
        }).catch(error => {
            alert(error);
        }).finally(() => {
            // Close loader / ladda (jika ada)
        });
    },
    FilterCompany: async function () {
        try {
            const response = await API.GetCompanyList();
            const select = $("#fsCompanyID");
            select.empty().append('<option></option>');

            response.data.forEach(({ companyAlias }) => {
                select.append(`<option value="${companyAlias}">${companyAlias}</option>`);
            });

            select.select2({
                placeholder: "Select Company",
                width: "100%"
            });
        } catch (error) {
            alert(error);
        }
    },

    FilterRequestType: function () {
        const requestTypeList = [
            { id: "1", name: "HOLD" },
            { id: "2", name: "UNHOLD" },
            { id: "3", name: "STOP" }
        ];

        const select = $("#ReqType");
        select.empty().append('<option value="">-- Select Request Type --</option>');

        requestTypeList.forEach(({ id, name }) => {
            select.append(`<option value="${id}">${name}</option>`);
        });

        // Jika ingin pakai Select2
        select.select2({
            placeholder: "-- Select Request Type --",
            width: "100%"
        });
    },

    FilterEditRequestType: function () {
        const requestTypeList = [
            { id: "1", name: "HOLD" },
            { id: "2", name: "UNHOLD" },
            { id: "3", name: "STOP" }
        ];

        const select = $("#EditReqType");
        select.empty().append('<option value="">-- Select Request Type --</option>');

        requestTypeList.forEach(({ id, name }) => {
            select.append(`<option value="${id}">${name}</option>`);
        });

        // Jika ingin pakai Select2
        select.select2({
            placeholder: "-- Select Request Type --",
            width: "100%"
        });
    },

    FilterStatus: async function () {
        const statusList = [
            //{ statusValue: "1", statusName: "Active" },
            //{ statusValue: "0", statusName: "Hold" }
            { statusValue: "1", statusName: "HOLD" },
            { statusValue: "2", statusName: "UNHOLD" },
            { statusValue: "3", statusName: "STOP" }
        ];

        const select = $("#fsStatus");
        select.empty().append('<option></option>');

        statusList.forEach(({ statusValue, statusName }) => {
            select.append(`<option value="${statusValue}">${statusName}</option>`);
        });

        select.select2({
            placeholder: "Select Status",
            width: "100%"
        });
    },
    Operator: async function () {
        API.GetOperatorList().then(ResponseAPI => {
            $("#CustomerID").append("<option></option>");
            ResponseAPI.data.forEach(({ operatorId }) => {
                $("#CustomerID").append(`<option>${operatorId}</option>`);
            });
            $("#CustomerID").select2({ placeholder: "Select Operator", width: "100%" });
        }).catch(error => {
            alert(error);
        }).finally(() => {
            //close ladda
        });
    },

    FilterOperator: async function () {
        API.GetOperatorList().then(ResponseAPI => {
            $("#fsCustomerID").append("<option></option>");
            ResponseAPI.data.forEach(({ operatorId }) => {
                $("#fsCustomerID").append(`<option>${operatorId}</option>`);
            });
            $("#fsCustomerID").select2({ placeholder: "Select Operator", width: "100%" });
        }).catch(error => {
            alert(error);
        }).finally(() => {
            //close ladda
        });
    },
}

var API = {
    InvNumber: async function (formData) {
        try {
            const response = await apiCall("ARD", `/PenaltyKeterlambatan/ValidateSonumb/ValidateSonumb`, "POST", formData);
            return response;
        } catch (error) {
            throw error;
        }
    },

    GetGridLogHoldUnhold: async function (id) {
        try {
            const ID = id;
            const response = await apiCall("ARD", `/PenaltyKeterlambatan/GridLogHoldUnhold/${ID}`);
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

    GetOperatorList: async function () {
        try {
            const responseData = await apiCall("TBIGSYSDB01_TBGARSystem", "/mstOperator");
            return responseData;
        } catch (error) {
            throw error.cause?.errors?.[0] ?? error.message;
        }
    },

    SaveHoldUnhold: async function (data) {
        try {

            const formData = Helper.JSONToFormDataHoldUnhold(data);
            const response = await apiCall("ARD", "/PenaltyKeterlambatan/HoldUnhold/Create", "POST", formData);
            return response;
        } catch (error) {
            throw error;
        }
    },


    UpdateHoldUnhold: async function (data) {
        try {
            const formdata = Helper.JSONToFormDataUpdate(data);
            const response = await apiCall("ARD", "/PenaltyKeterlambatan/HoldUnhold/Update", "PUT", formdata);
            return response;
        } catch (error) {
            throw eerror.cause.errors[0];
        }
    },
}

var Helper = {
    DateTime: {
        initDatePicker: function (selector) {
            $(selector).datepicker({
                language: 'id',
                format: 'dd-mm-yyyy',
                autoclose: true,
                todayHighlight: true
            });
        }
    },

    JSONToFormData: function (data) {
        let formData = new FormData();
        function parseDateString(dateStr) {
            if (!dateStr) return '';
            if (/^\d{2}-\d{2}-\d{4}$/.test(dateStr)) {
                const [day, month, year] = dateStr.split('-');
                return `${year}-${month}-${day}`;
            }
            return dateStr; // kalau sudah format lain, biarkan apa adanya
        }

        formData.append('CompanyID', data.CompanyID || '');
        formData.append('CustomerID', data.CustomerID || '');
        formData.append('PenaltyType', data.PenaltyType || '');
        formData.append('DueDate', (data.DueDate || '').toString());
        formData.append('PercentageMaxPenalty', (data.PercentageMaxPenalty || '0').toString().replace(/\./g, ''));
        formData.append('Numerator', (data.Numerator || '').toString());
        formData.append('Denominator', (data.Denominator || '').toString());
        formData.append('Description', data.Description || '');

        // 🔸 Ubah dulu format sebelum buat Date
        const startDateStr = parseDateString(data.StartDate);
        const endDateStr = parseDateString(data.EndDate);

        formData.append('StartEffectiveDate', startDateStr ? new Date(startDateStr).toISOString() : '');
        formData.append('EndDate', endDateStr ? new Date(endDateStr).toISOString() : '');
        formData.append('IsActive', data.IsActive ? 'true' : 'false');

        return formData;
    },

    JSONToFormDataUpdate: function (data) {
        let formData = new FormData();
        formData.append('ID', data.ID || '');
        formData.append('InvNo', data.InvNo || '');
        formData.append('InvNoPayment', data.InvNoPayment || '');
        formData.append('CompanyID', data.CompanyID || '');
        formData.append('CustomerID', data.CustomerID || '');
        formData.append('StatusID', data.StatusID || '');
        formData.append('Reason', data.Reason || '');
        formData.append('RequestType', data.RequestType || '');
        return formData;
    },

    JSONToFormDataHoldUnhold: function (data) {

        let formData = new FormData();

        formData.append('Action', data.Action || 'saveHoldUnhold');
        formData.append('RequestType', data.RequestType || '');
        formData.append('Reason', data.Reason || '');

        if (data.Attachment instanceof File) {
            formData.append('Attachment', data.Attachment);
        } else if (typeof data.Attachment === 'string' && data.Attachment !== '') {
            // Jika file sudah tersimpan sebelumnya (optional: jika kamu ingin kirim path)
            formData.append('Attachment', data.Attachment);
        }

        if (Array.isArray(data.HoldUnholdList)) {
            //data.HoldUnholdList.forEach((item, i) => {
            //    formData.append(`HoldUnholdList[${i}].InvNo`, item.InvNumber || '');
            //    formData.append(`HoldUnholdList[${i}].InvPenalty`, item.InvPenalty || 0);
            //    formData.append(`HoldUnholdList[${i}].ReceiptFromOperator`, item.ReceiptFromOperator || '');
            //    formData.append(`HoldUnholdList[${i}].PenaltyAmount`, item.PenaltyAmount || 0);
            //});

            data.HoldUnholdList.forEach((item, i) => {
                formData.append(`HoldUnholdList[${i}].InvNo`, item.InvNumber || '');
                formData.append(`HoldUnholdList[${i}].InvNoPayment`, item.InvPenalty || '');
                formData.append(`HoldUnholdList[${i}].ReceiptFromOperator`, item.ReceiptFromOperator || '');
                formData.append(`HoldUnholdList[${i}].PenaltyAmount`, item.PenaltyAmount || 0);
                formData.append(`HoldUnholdList[${i}].CompanyID`, item.CompanyID || '');
                formData.append(`HoldUnholdList[${i}].CustomerID`, item.CustomerID || '');
                formData.append(`HoldUnholdList[${i}].PercentagePenaltyToDPP`, item.PercentagePenaltyToDPP ?? '');
            });
        }
        for (let [k, v] of formData.entries()) {
            console.log(k, v);
        }

        return formData;
    },

    RenderLink: function (val, full, type) {

        var link;
        if (type == 'remark') {
            link = `<a class='linkRemark' style="color: red; cursor: pointer;" rmrk='${full.ErrorMessage}' title='Click for detail validation'><i class="fa-solid fa-circle-exclamation" style="color: red;"></i> Failed</a>`;
        } else if (type == 'warning') {
            link = `<a class='linkWarning' style="color: #DAA520; cursor: pointer;" rmrk='${full.WarningMessage}' title='Click for detail validation'><i class='fa-solid fa-triangle-exclamation' style="color: #DAA520;"></i>  Warning</a>`;
        }
        else if (type == 'detail') {
            link = "<a class='editRow' >" + full.SONumber + "</a>";
        }
        return link;
    },
}

var TableLogHoldUnhold = {
    Init: function () {
        var tblSummaryLogGrid = $('#tblSummaryLogGrid').dataTable({
            "filter": false,
            "destroy": true,
            "data": []
        });

        TableLogHoldUnhold.Search()
    },
    Search: function (id) {
        API.GetGridLogHoldUnhold(id).then(ResponseApi => {
            var dataGrid = ResponseApi.data;
            var tblSummaryLogGrid = $("#tblSummaryLogGrid").DataTable({
                "orderCellsTop": true,
                "deferRender": true,
                "processing": true,
                "serverSide": false,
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
                    //{ data: "iD" },
                    //{ data: "trxHoldUndolID" },
                    { data: "createdBy" },
                    { /*6*/
                        data: 'createdDate', render: function (data) {
                            return Common.Format.ConvertJSONDateTime(data);
                        }
                    },
                    { data: "remarks" },
                    { data: "reqType" }
                ],
                "columnDefs": [
                    { "targets": [0, 1, 2, 3], "className": "text-center" }
                ],
                "dom": "<'row' <'col-md-12'B>><'row'<'col-md-6 col-sm-12'l><'col-md-6 col-sm-12'f>r><'table-scrollable't><'row'<'col-md-5 col-sm-12'i><'col-md-7 col-sm-12'p>>",
                "fnDrawCallback": function () {
                    ////l.stop();
                    //App.blockUI({ target: "#tblSummary", animate: !0 });
                    //Common.CheckError.List(tblSummary.data());
                    //App.unblockUI("#tblSummary");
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
            //close ladda
        });
    }
}

function showUploadWarning(message) {
    $('#uploadWarningMessage').html(message);
    $('#mdlUploadWarning').modal('show');
}

function resetPdfFile() {
    $('#iFileUploadPdf').val('');
    $('#rfileNamePdf').val('');
}