var Data = {};
$(function () {
    Binding.FilterCompany();
    Binding.FilterOperator();
    Table.Init();
    $('#panelSummaryAdd').hide();
    Control.Init();
    ControlAdd.Init();
})


var Control = {
    Init: function () {
        Helper.DateTime.initDatePicker('.datepicker');

        /*        Helper.DateTime.initDatePicker('EffectiveDate', 'StartDate', 'EndDate');*/


        Helper.DateTime.initDatePicker('dpStartInvoice', 'tbSearchMonthStart', 'tbSearchYearStart', 'tbMonthPickerStart');
        Helper.DateTime.initDatePicker('dpEndInvoice', 'tbSearchMonthEnd', 'tbSearchYearEnd', 'tbMonthPickerEnd');
        //Helper.DateTime.initMonthYearPicker('dpPenaltyPeriod');

        $('#removeAttachmentBtn').on('click', function () {
            $('.upload-section').removeClass('d-none');
            $('.download-section').addClass('d-none');
            $('#rfileName').val('');
            $('#iFileUpload').val('');
        });

        $("#btSearch").off("click").on("click", function () {
            Table.Search();

        });

        $("#btReset").off("click").on("click", function () {
            ControlAdd.Reset();
        });

        $("#btBackAdd").off("click").on("click", function () {
            //$('#panelSummaryAdd').hide();
            //$('#pnlSummary').fadeIn();
            window.location.reload();
        });

        $(document).on('click', '.action-btn', function () {

            const action = $(this).data('action');
            const id = $(this).data('id');
            //const requestNumber = $(this).data('requestNumber'); // ✅ ambil langsung

            switch (action) {
                case 'edit':
                    Control.Edit(id);
                    break; // ✅ Hentikan di sini agar tidak lanjut ke loghistory

                case 'loghistory':

                    //$('#modalSONumber').text(requestNumber); // ✅ isi ke span
                    Control.ActionLog(id); // atau pass requestNumber juga kalau perlu
                    $('#modalLogHistory').modal('show'); // ✅ tampilkan modal
                    break;

                default:
                    console.warn('Unknown action:', action);
            }
        });

        $("#btnSaveAdd").off("click").on("click", function () {
            const id = $("#ID").val();
            if (!$("#FmCreate").valid()) return;

            // ✅ Tambahkan konfirmasi sebelum menyimpan
            Common.Alert.Confirm(
                "<strong>Are you sure you want to save this data?</strong><br><small>The previous data will no longer be active</small>",
                "Yes",
                function (isConfirmed) {
                    if (!isConfirmed) return;

                    if (!id || id.trim() === "") {
                        ActionAdd.SaveFormulaPenalty();    // 🆕 Save
                    } else {
                        ActionAdd.UpdateFormulaPenalty(); // ✏️ Update
                    }
                }
            );
        });

        $("#btBackLog").on('click', function () {
            $("#mdlLog").modal('hide');
        });

        //$("#selectFileButton").on('click', function () {
        //    $("#iFileUpload").trigger('click');
        //});
        $("#iFileUpload").on("change", function () {
            if (this.files && this.files.length > 0) {
                const fileName = this.files[0].name;
                $("#rfileName").val(fileName);
            } else {
                $("#rfileName").val('No file selected');
            }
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
                //$('#mdlLog').modal('show');
            }
        });

        $("#tblSummary tbody").on("click", ".btEdit", function () {
            const data = $('#tblSummary').DataTable().row($(this).closest('tr')).data();
            if (data != null) {
                $('#captionTitle').text("Edit"); // ← Tambahkan ini
                $('#panelSummaryAdd').fadeIn();
                $('#pnlSummary').hide();
                $('#ID').val(data.trxBADownTimeCompanyID);
                $('#CompanyID').html(`<option>${data.companyID}</option>`).val(data.companyID);
                $('#OperatorID').html(`<option>${data.operatorID}</option>`).val(data.operatorID);
                let formattedAmount = parseFloat(data.penaltyAmount).toLocaleString('id-ID');
                $('#PenaltyAmount').val(formattedAmount);

                /*$('#PenaltyPeriod').val(penaltyPeriod);*/
                $('#Remarks').val(data.remarks);

                Binding.Company();
                Binding.Operator();

                // Format tanggal ke yyyy-MM-dd
                if (data.penaltyPeriod) {
                    const date = new Date(data.penaltyPeriod);
                    const options = { month: 'long', year: 'numeric' };
                    const formatted = date.toLocaleString('en-US', options); // Contoh: July 2025

                    // Ganti spasi dengan tanda hubung jika mau jadi: July-2025
                    $('#PenaltyPeriod').val(formatted.replace(' ', '-'));
                };

                const statusID = parseInt(data.statusID);
                if (statusID == 2 || statusID == 3 || statusID == 4) {
                    $('#btnSaveAdd').hide(); // Sembunyikan tombol Save
                    // 🔒 Nonaktifkan semua inputan terkait
                    $('#CompanyID').prop('disabled', true);
                    $('#OperatorID').prop('disabled', true);
                    $('#PenaltyAmount').prop('disabled', true);
                    $('#PenaltyPeriod').prop('disabled', true);
                    $('#Remarks').prop('disabled', true);

                    // Nonaktifkan tombol pilih file
                    $('#selectFileButton').prop('disabled', true);
                    $('#iFileUpload').prop('disabled', true);
                } else {
                    $('#btnSaveAdd').show(); // Tampilkan kembali tombol Save
                    // 🔓 Aktifkan kembali semua inputan jika status bukan 3 atau 4
                    $('#CompanyID').prop('disabled', false);
                    $('#OperatorID').prop('disabled', false);
                    $('#PenaltyAmount').prop('disabled', false);
                    $('#PenaltyPeriod').prop('disabled', false);
                    $('#Remarks').prop('disabled', false);

                    // Aktifkan kembali tombol dan input file
                    $('#selectFileButton').prop('disabled', false);
                    $('#iFileUpload').prop('disabled', false);
                };
            }
        });

        //$('#EffectiveDate').datepicker({
        //    format: "dd MM yyyy",      // contoh: 17 September 2025
        //    autoclose: true,
        //    language: 'id',
        //    todayHighlight: true
        //}).on('changeDate', function (e) {
        //    const selectedDate = e.date;

        //    // Buat format simpan: "dd-mm-yyyy"
        //    const day = selectedDate.getDate().toString().padStart(2, '0');
        //    const month = (selectedDate.getMonth() + 1).toString().padStart(2, '0');
        //    const year = selectedDate.getFullYear();
        //    const formattedDate = `${day}-${month}-${year}`;

        //    // Ganti isi input dengan format tanggal simpan
        //    $('#EffectiveDate').val(formattedDate);
        //});
    },
    Add: function () {
        // Set judul modal menjadi "Add New BA Penalty"
        $('#captionTitle').text("Add Master");
        // Tampilkan form add, sembunyikan panel utama
        $('#panelSummaryAdd').fadeIn();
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

        // Jalankan binding untuk dropdown
        Binding.Company();
        Binding.Operator();
    },

    Edit: function (id) {
        const table = $('#tblSummary').DataTable();
        const data = table.rows().data().toArray().find(x => x.id == id); // Sesuaikan field ID jika berbeda
        if (data != null) {
            // Set Judul
            $('#captionTitle').text("Edit Master");
            // Tampilkan panel edit
            $('#panelSummaryAdd').fadeIn();
            $('#pnlSummary').hide();
            $('#mdlLog').modal('hide');

            // Set value input
            $('#ID').val(data.ID);
            // Dropdown (gunakan trigger jika pakai select2)
            $('#CompanyID').html(`<option>${data.companyID}</option>`).val(data.companyID).trigger('change');
            $('#CustomerID').html(`<option>${data.customerID}</option>`).val(data.customerID).trigger('change');

            $('#PenaltyType').val(data.penaltyType || '');
            $('#MaxDueDate').val(data.dueDate || '');
            $('#MaxPenalty').val(data.percentageMaxPenalty || '');
            $('#Numerator').val(data.numerator || '');
            $('#Denominator').val(data.denominator || '');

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

            //$('#StartDate').val(data.startDate || '');
            //$('#EndDate').val(data.endDate || '');
            $('#Remarks').val(data.description || '');
            $('#IsActive').val(data.isActive || '');
            
            // Binding ulang dropdown
            Binding.Company();
            Binding.Operator();

            //// Format tanggal penaltyPeriod → misalnya "July-2025"
            //if (data.penaltyPeriod) {
            //    const date = new Date(data.penaltyPeriod);
            //    const options = { month: 'long', year: 'numeric' };
            //    const formatted = date.toLocaleString('en-US', options);
            //    $('#PenaltyPeriod').val(formatted.replace(' ', '-'));
            //} else {
            //    $('#PenaltyPeriod').val('');
            //}

            //// Attachment handling
            //if (data.attachment && data.attachment) {
            //    const fullUrl = apiStorage("ARD", data.attachment);

            //    // Tampilkan download section
            //    $('.upload-section').addClass('d-none');
            //    $('.download-section').removeClass('d-none');

            //    $('#downloadAttachment')
            //        .text(data.attachmentFileName)
            //        .attr('href', '#') // pakai click handler, bukan href langsung
            //        .off('click')
            //        .on('click', function (e) {
            //            e.preventDefault();
            //            window.open(fullUrl, '_blank');
            //        });

            //    // Kosongkan input file
            //    $('#rfileName').val('');
            //    $('#iFileUpload').val('');
            //} else {
            //    // Jika tidak ada file
            //    $('.upload-section').removeClass('d-none');
            //    $('.download-section').addClass('d-none');
            //    $('#downloadAttachment')
            //        .addClass('text-muted')
            //        .attr('href', '#')
            //        .text('No Attachment Available')
            //        .off('click'); // Tidak perlu buka link
            //    $('#rfileName').val('');
            //    $('#iFileUpload').val('');
            //}

            // Lock input jika status read-only
            //const statusID = parseInt(data.statusID);
            //const isReadOnly = [2, 3].includes(statusID); // Status yang tidak bisa diedit

            //$('#btnSaveAdd').toggle(!isReadOnly);
            //$('#CompanyID, #OperatorID, #PenaltyAmount, #PenaltyPeriod, #Remarks, #selectFileButton, #iFileUpload')
            //    .prop('disabled', isReadOnly);
        } else {
            alert("Data tidak ditemukan.");
        }
    },

    ActionLog: function (id) {
        TableLogBAD.Search(id);
    }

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

        $('#selectFileButton').on('click', function () {
            $('#iFileUpload').click(); // trigger input file yang tersembunyi
        });

        $('#iFileUpload').on('change', function () {
            const file = this.files[0];

            if (file) {
                // tampilkan nama file di input text
                $('#rfileName').val(file.name);

                // validasi ukuran file maksimal 2MB
                const maxSize = 2 * 1024 * 1024;
                if (file.size > maxSize) {
                    alert('File size exceeds 2 MB.');
                    $('#iFileUpload').val(''); // reset input
                    $('#rfileName').val('');
                }
            } else {
                $('#rfileName').val('');
            }
        });
    },


    Reset: function () {
        // Reset dropdowns
        $("#fsCompanyID").val("").trigger("change");
        $("#fsOperatorID").val("").trigger("change");
        $("#slCompany").val("0").trigger("change");
        $("#fsStatus").val("0").trigger("change");
        // Reset text inputs
        $("#dpStartInvoice").val("");
        $("#dpEndInvoice").val("");
        $("#tbSONumber").val("");
    }
}

var ActionAdd = {
    SaveFormulaPenalty: async function () {

        var Dataform = {
            CompanyID: $('#CompanyID').val(),
            CustomerID: $('#CustomerID').val(),
            PenaltyType: $('#PenaltyType').val(),
            DueDate: $('#MaxDueDate').val(),
            PercentageMaxPenalty: $('#MaxPenalty').val(),
            Numerator: $('#Numerator').val(),
            Denominator: $('#Denominator').val(),
            Description: $('#Remarks').val(),
            StartDate: $('#StartDate').val(),
            EndDate: $('#EndDate').val()
            //IsActive: $("#IsActive").is(":checked")
        };
        debugger;
        API.SaveFormulaPenalty(Dataform).then(ResponseApi => {
            let message = ResponseApi.message;
            Common.Alert.Success(`${message}`, function () {
                window.location.reload();
            });
        }).catch(e => {
            Common.Alert.Error(e);
        }).finally(() => {
        });
    },

    UpdateFormulaPenalty: async function () {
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
            //Attachment: $('#iFileUpload')[0]?.files[0] || null,
            Remarks: $('#Remarks').val() || ''
        };
        API.UpdateFormulaPenalty(Dataform).then(ResponseApi => {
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
        var tbl = CreateTable({
            apiType: "ARD",
            endpoint: "/PenaltyKeterlambatan/Grid",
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
                            title: 'LogHistory',
                            showIf: () => true
                        },
                    ]
                },
                'companyID',
                'customerID',
                'description',
                { data: 'createdDate', type: 'datetime' },
                'createdBy',
                { data: 'startDate', type: 'datetime' },
                { data: 'endDate', type: 'datetime' }
            ]),
            filter: () => ({
                CompanyID: $("#fsCompanyID").val(),
                CustomerID: $("#fsOperatorID").val()
                /*StatusID: $("#fsStatus").val()*/
            }),
            //order: [[7, 'desc']], // Sort kolom ke-8 descending
            excelCall: Table.ExportExcel,
        });
    },

    ExportExcel: function () {
        const CompanyID = $("#fsCompanyID").val();
        const OperatorID = $("#fsOperatorID").val();
        const StartPeriod = $("#dpStartInvoice").val();
        const EndPeriod = $("#dpEndInvoice").val();
        const ReqNumber = $("#tbSONumber").val();
        const StatusID = $("#fsStatus").val();

        const payload = {
            CompanyID: CompanyID ? btoa(CompanyID) : null,
            OperatorID: OperatorID ? btoa(OperatorID) : null,
            StartPeriod: StartPeriod || null,
            EndPeriod: EndPeriod || null,
            ReqNumber: ReqNumber ? btoa(ReqNumber) : null,
            StatusID: StatusID ? btoa(StatusID) : null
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
    },

}

var Binding = {
    Company: async function () {
        API.GetCompanyList().then(ResponseAPI => {
            $("#CompanyID").append("<option></option>"); // Optional: placeholder kosong
            debugger;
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

            response.data.forEach(({ companyCode, companyName }) => {
                select.append(`<option value="${companyCode}">${companyName}</option>`);
            });
            select.select2({
                placeholder: "Select Company",
                width: "100%"
            });
        } catch (error) {
            alert(error);
        }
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
    GetGridBAD: async function (data) {
        try {
            const response = await apiCall("ARD", "/BADownTime/Grid", "POST", data);
            return response;
        } catch (error) {
            throw error.cause.errors[0] || error;
        }
    },

    GetGridLogBAD: async function (id) {
        try {
            const ID = id;
            //const response = await apiCall("ARD", `/BADownTime/GridLogBAD/${ID}`);
            const response = await apiCall("ARD", `/BADownTime/GridLogBAD/${ID}`);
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
            return responseData; // sudah berupa objek
        } catch (error) {
            throw error.cause?.errors?.[0] ?? error.message;
        }
    },

    SaveFormulaPenalty: async function (data) {
        try {
            const formdata = Helper.JSONToFormData(data);
            const response = await apiCall("ARD", "/PenaltyKeterlambatan/PenaltyKeterlambatanRequest/Create", "POST", formdata);
            return response;
        } catch (error) {
            throw eerror.cause.errors[0];
        }
    },


    UpdateFormulaPenalty: async function (data) {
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
        initDatePicker: function (selector) {
            $(selector).datepicker({
                language: 'id',
                format: 'dd-mm-yyyy',
                autoclose: true,
                todayHighlight: true
            });
        }
    },
    //DateTime: {
    //    initDatePicker: function (inputId, monthFieldId, yearFieldId, displayFieldId) {
    //        $('#' + inputId).datepicker({
    //            language: 'id',
    //            format: 'dd-mm-yyyy',
    //            autoclose: true,
    //            todayHighlight: true
    //        }).on('changeDate', function (e) {
    //            const selectedDate = e.date;
    //            const day = selectedDate.getDate();
    //            const month = selectedDate.getMonth(); // 0–11
    //            const year = selectedDate.getFullYear();

    //            const monthFormatted = selectedDate.toLocaleString('id-ID', { month: 'short' }).toUpperCase();
    //            const formattedDate = `${day.toString().padStart(2, '0')}-${monthFormatted}-${year}`;

    //            $('#' + monthFieldId).val(month + 1);
    //            $('#' + yearFieldId).val(year);
    //            $('#' + displayFieldId).val(formattedDate);
    //        });
    //    },

    //    initMonthYearPicker: function (inputId) {
    //        $('#' + inputId).datepicker({
    //            format: "mm-yyyy",
    //            startView: "months",
    //            minViewMode: "months",
    //            autoclose: true,
    //            language: 'id'
    //        });
    //    },
    //},
    ValidateNumber: function (text) {
        let raw = text.value.replace(/[^0-9]/g, '');
        text.value = Helper.FormatThousands(raw);
    },
    FormatThousands: function (value) {
        return value.replace(/\B(?=(\d{3})+(?!\d))/g, ".");
    },

    JSONToFormData: function (data) {
        let formData = new FormData();

        // Helper kecil untuk ubah format dd-MM-yyyy → yyyy-MM-dd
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

        API.GetGridLogBAD(id).then(ResponseApi => {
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