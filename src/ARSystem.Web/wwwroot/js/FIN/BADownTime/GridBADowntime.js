var Data = {};
$(function () {
    Binding.FilterCompany();
    Binding.FilterOperator();
    Binding.FilterStatus();
    Table.Init();
    $('#panelSummaryAdd').hide();
    Control.Init();
    ControlAdd.Init();
})


var Control = {
    Init: function () {
        Helper.DateTime.initDatePicker('dpStartInvoice', 'tbSearchMonthStart', 'tbSearchYearStart', 'tbMonthPickerStart');
        Helper.DateTime.initDatePicker('dpEndInvoice', 'tbSearchMonthEnd', 'tbSearchYearEnd', 'tbMonthPickerEnd');
        Helper.DateTime.initMonthYearPicker('dpPenaltyPeriod');

        $('#removeAttachmentBtn').on('click', function () {
            $('.upload-section').removeClass('d-none');
            $('.download-section').addClass('d-none');
            $('#rfileName').val('');
            $('#iFileUpload').val('');
        });

        $("#btSearch").off("click").on("click", function () {
            //Table.Search();

            Table.Create();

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
                    debugger;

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
                "<strong>Are you sure you want to save this request?</strong><br><small>The status will be Submitted</small>",
                "Yes",
                function (isConfirmed) {
                    if (!isConfirmed) return;

                    if (!id || id.trim() === "") {
                        ActionAdd.SaveBADowntime();    // 🆕 Save
                    } else {
                        ActionAdd.UpdateBADowntime(); // ✏️ Update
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
            debugger;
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
    },
    Add: function () {
        // Set judul modal menjadi "Add New BA Penalty"
        $('#captionTitle').text("Add New BA Penalty");

        // Tampilkan form add, sembunyikan panel utama
        $('#panelSummaryAdd').fadeIn();
        $('#pnlSummary').hide();

        // Reset semua input form
        $('#ID').val('');
        $('#CompanyID').val('').trigger('change');
        $('#OperatorID').val('').trigger('change');
        $('#PenaltyAmount').val('');
        $('#Remarks').val('');

        // Tampilkan bagian upload file, sembunyikan bagian download file
        $('.upload-section').removeClass('d-none');
        $('.download-section').addClass('d-none');
        $('#rfileName').val('');
        $('#iFileUpload').val('');

        // Jalankan binding untuk dropdown
        Binding.Company();
        Binding.Operator();
    },

    Edit: function (id) {
        const table = $('#tblSummaryTest').DataTable();
        const data = table.rows().data().toArray().find(x => x.id == id); // Sesuaikan field ID jika berbeda

        if (data != null) {
            // Set Judul
            $('#captionTitle').text("Edit BA Penalty");

            // Tampilkan panel edit
            $('#panelSummaryAdd').fadeIn();
            $('#pnlSummary').hide();
            $('#mdlLog').modal('hide');

            // Set value input
            $('#ID').val(data.trxBADownTimeCompanyID);

            // Dropdown (gunakan trigger jika pakai select2)
            $('#CompanyID').html(`<option>${data.companyID}</option>`).val(data.companyID).trigger('change');
            $('#OperatorID').html(`<option>${data.operatorID}</option>`).val(data.operatorID).trigger('change');

            // Format penalty amount
            let formattedAmount = parseFloat(data.penaltyAmount || 0).toLocaleString('id-ID');
            $('#PenaltyAmount').val(formattedAmount);

            // Remarks
            $('#Remarks').val(data.remarks || '');

            // Binding ulang dropdown
            Binding.Company();
            Binding.Operator();

            // Format tanggal penaltyPeriod → misalnya "July-2025"
            if (data.penaltyPeriod) {
                const date = new Date(data.penaltyPeriod);
                const options = { month: 'long', year: 'numeric' };
                const formatted = date.toLocaleString('en-US', options);
                $('#PenaltyPeriod').val(formatted.replace(' ', '-'));
            } else {
                $('#PenaltyPeriod').val('');
            }

            // Attachment handling
            if (data.attachment && data.attachment) {
                const fullUrl = apiStorage("ARD", data.attachment);

                // Tampilkan download section
                $('.upload-section').addClass('d-none');
                $('.download-section').removeClass('d-none');

                $('#downloadAttachment')
                    .text(data.attachmentFileName)
                    .attr('href', '#') // pakai click handler, bukan href langsung
                    .off('click')
                    .on('click', function (e) {
                        e.preventDefault();
                        window.open(fullUrl, '_blank');
                    });

                // Kosongkan input file
                $('#rfileName').val('');
                $('#iFileUpload').val('');
            } else {
                // Jika tidak ada file
                $('.upload-section').removeClass('d-none');
                $('.download-section').addClass('d-none');
                $('#downloadAttachment')
                    .addClass('text-muted')
                    .attr('href', '#')
                    .text('No Attachment Available')
                    .off('click'); // Tidak perlu buka link
                $('#rfileName').val('');
                $('#iFileUpload').val('');
            }

            // Lock input jika status read-only
            const statusID = parseInt(data.statusID);
            const isReadOnly = [2, 3].includes(statusID); // Status yang tidak bisa diedit

            $('#btnSaveAdd').toggle(!isReadOnly);
            $('#CompanyID, #OperatorID, #PenaltyAmount, #PenaltyPeriod, #Remarks, #selectFileButton, #iFileUpload')
                .prop('disabled', isReadOnly);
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
    SaveBADowntime: async function () {
        var rawPeriod = $('#PenaltyPeriod').val(); // contoh: "July 2025"
        var penaltyDate = null;

        if (rawPeriod) {
            // Pecah menjadi ["July", "2025"]
            var parts = rawPeriod.trim().split(" ");
            if (parts.length === 2) {
                var monthName = parts[0];
                var year = parts[1];

                // Daftar nama bulan ke index (1-based)
                var monthMap = {
                    "January": "01", "February": "02", "March": "03",
                    "April": "04", "May": "05", "June": "06",
                    "July": "07", "August": "08", "September": "09",
                    "October": "10", "November": "11", "December": "12"
                };

                var month = monthMap[monthName];

                if (month) {
                    // Format ISO dengan default tanggal 1
                    penaltyDate = new Date(`${year}-${month}-01T00:00:00Z`).toISOString();
                } else {
                    console.error("Bulan tidak valid:", monthName);
                }
            }
        }


        var Dataform = {
            CompanyID: $('#CompanyID').val(),
            OperatorID: $('#OperatorID').val(),
            PenaltyAmount: $('#PenaltyAmount').val().replace(/\./g, ''),
            PenaltyPeriod: penaltyDate,
            //Attachment = $('#slAttachment').val(),
            Attachment: $('#iFileUpload')[0]?.files[0] || null,
            Remarks: $('#Remarks').val()
        };
        debugger;
        API.SaveBADownTime(Dataform).then(ResponseApi => {
            let message = ResponseApi.message;
            Common.Alert.Success(`${message}`, function () {
                window.location.reload();
            });
        }).catch(e => {
            Common.Alert.Error(e);
        }).finally(() => {
            //close ladda
        });
    },

    UpdateBADowntime: async function () {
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
        debugger;
        API.UpdateBADownTime(Dataform).then(ResponseApi => {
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
        //Table.Search();
        Table.Create();
    },

    Search: function () {
        //var l = Ladda.create(document.querySelector("#btSearch"))
        //l.start();
        debugger;
        var fsCompanyID = $("#fsCompanyID").val();
        var fsOperatorID = $("#fsOperatorID").val();
        var fsStartPeriod = $("#dpStartInvoice").val();
        var fsEndPeriod = $("#dpEndInvoice").val();
        var fsReqNumber = $("#tbSONumber").val();
        var fsStatus = $("#fsStatus").val();

        var params = {
            CompanyID: fsCompanyID,
            OperatorID: fsOperatorID,
            StartPeriod: fsStartPeriod,
            EndPeriod: fsEndPeriod,
            ReqNumber: fsReqNumber,
            StatusID: fsStatus
        };

        API.GetGridBAD(params).then(ResponseApi => {
            var dataGrid = ResponseApi.data.data;
            var tblSummary = $("#tblSummary").DataTable({
                "order": [[1, 'desc']], // ✅ Tambahkan baris 
                "orderCellsTop": true,
                "deferRender": true,
                "processing": true,
                "serverSide": false,
                "paging": true,
                "filter": true,
                "lengthMenu": [[10, 25, 50], ['10', '25', '50']],
                "destroy": true,
                "language": {
                    "emptyTable": "No data available in table"
                },
                "data": dataGrid,
                "buttons": [
                    {
                        extend: 'copy',
                        className: 'ar-dt-button-copy',
                        exportOptions: { columns: ':visible' },
                        text: '<i class="fa-regular fa-clone"></i> Copy',
                        titleAttr: 'Copy'
                    },
                    {
                        text: '<i class="fa-regular fa-file-excel"></i> Excel',
                        titleAttr: 'Export to Excel',
                        className: 'ar-dt-button-excel',
                        action: function (e, dt, node, config) {
                            Table.ExportExcel();
                        }
                    },
                    {
                        extend: 'colvis',
                        className: 'ar-dt-button-columns',
                        text: '<i class="fa fa-columns"></i> Column',
                        titleAttr: 'Show / Hide Columns'
                    }
                ],
                "columns": [
                    {
                        orderable: false,
                        render: function (data, type, full) {
                            var strHtml = "";
                            strHtml += "<div style='display: flex; justify-content: center; align-items: center; gap: 5px;'>";

                            // Tombol Edit
                            strHtml += `<button type='button' title='Edit' class='btn btn-sm btn-primary btEdit' value='${full.id}'>`;
                            strHtml += `<i class='fa fa-edit'></i>`;
                            strHtml += `</button>`;

                            // Tombol Log History
                            strHtml += `<button type='button' title='Log History' class='btn btn-sm btn-primary btnSelectHistory'>`;
                            strHtml += `<i class='fa fa-history'></i>`;
                            strHtml += `</button>`;

                            return strHtml;
                        }
                    },
                    { data: "id" },
                    {
                        data: "requestNumber",
                        render: function (data, type, row, meta) {
                            return '<div style="text-align: center;">' + data + '</div>';
                        }
                    },
                    { data: "companyID" },
                    { data: "operatorID" },
                    { data: "status" },
                    { data: "activityOwner" },
                    { data: "submitBy" },
                    { /*7*/
                        data: 'createdDate',
                        render: function (data) {
                            if (!data) return '';
                            const date = new Date(data);
                            const day = String(date.getDate()).padStart(2, '0');
                            const monthNames = ["Jan", "Feb", "Mar", "Apr", "May", "Jun",
                                "Jul", "Aug", "Sep", "Oct", "Nov", "Dec"];
                            const month = monthNames[date.getMonth()];
                            const year = date.getFullYear();
                            return `${day}-${month}-${year}`;
                        }
                    }
                ],
                "columnDefs": [
                    { "targets": [0], "orderable": false },
                    { "targets": [0, 1, 2, 3, 4, 5, 6, 7, 8], "className": "text-center" },
                    { "targets": [1], "visible": false }
                ],
                "dom": "<'row'<'col-md-6 col-sm-12'l><'col-md-6 col-sm-12 text-end'<'d-flex flex-column align-items-end'<'dt-buttons-wrap mb-2'B><f>>>>" +
                    "r<'table-scrollable't>" +
                    "<'row'<'col-md-5 col-sm-12'i><'col-md-7 col-sm-12 text-end'p>>",
                "fnDrawCallback": function () {
                    ////l.stop();
                    //App.blockUI({ target: "#tblSummary", animate: !0 });
                    //Common.CheckError.List(tblSummary.data());
                    //App.unblockUI("#tblSummary");
                },
                "autoWidth": true
            });
        }).catch(e => {
            Common.Alert.Error(parseApiError(e));
        }).finally(() => {
            //close ladda
        });
    },
    Create: function () {
        function formatDateForApi(dateStr) {
            if (!dateStr) return null;

            const d = new Date(dateStr);
            if (isNaN(d)) return null;

            return d.toISOString().split("T")[0]; // 2025-01-31
        }

        var tbl = CreateTable({
            apiType: "ARD",
            endpoint: "/BADownTime/Grid",
            tableId: "#tblSummaryTest",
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
                        }
                    ]
                },
                //'id',
                'requestNumber',
                'companyID',
                'operatorID',
                'status',
                'activityOwner',
                'submitBy',
                { data: 'createdDate', type: 'datetime' }
            ]),
            filter: () => ({
                CompanyID: $("#fsCompanyID").val(),
                OperatorID: $("#fsOperatorID").val(),
                //StartDate: $("#dpStartInvoice").val(),
                //EndDate: $("#dpEndInvoice").val(),
                StartDate: formatDateForApi($("#dpStartInvoice").val()),
                EndDate: formatDateForApi($("#dpEndInvoice").val()),
                RequestNumber: $("#tbSONumber").val(),
                StatusID: $("#fsStatus").val(),
            }),
            order: [[7, 'desc']], // Sort kolom ke-8 descending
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
        debugger;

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

            ResponseAPI.data.forEach(({ id, companyName }) => {
                $("#CompanyID").append(`<option value="${id}">${companyName}</option>`);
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
        API.GetCompanyList().then(ResponseAPI => {
            $("#fsCompanyID").append("<option></option>");
            ResponseAPI.data.forEach(({ companyName }) => {
                $("#fsCompanyID").append(`<option>${companyName}</option>`);
            });
            $("#fsCompanyID").select2({ placeholder: "Select Company", width: "100%" });
        }).catch(error => {
            alert(error);
        }).finally(() => {
            //close ladda
        });
    },

    Operator: async function () {
        API.GetOperatorList().then(ResponseAPI => {
            $("#OperatorID").append("<option></option>");
            ResponseAPI.data.forEach(({ operatorId }) => {
                $("#OperatorID").append(`<option>${operatorId}</option>`);
            });
            $("#OperatorID").select2({ placeholder: "Select Operator", width: "100%" });
        }).catch(error => {
            alert(error);
        }).finally(() => {
            //close ladda
        });
    },

    FilterOperator: async function () {
        API.GetOperatorList().then(ResponseAPI => {
            $("#fsOperatorID").append("<option></option>");
            ResponseAPI.data.forEach(({ operatorId }) => {
                $("#fsOperatorID").append(`<option>${operatorId}</option>`);
            });
            $("#fsOperatorID").select2({ placeholder: "Select Operator", width: "100%" });
        }).catch(error => {
            alert(error);
        }).finally(() => {
            //close ladda
        });
    },

    FilterStatus: async function () {
        try {
            $("#fsStatus").empty();
            const statusList = [
                { value: "0", text: "Select Status" },
                { value: "2", text: "Submitted" },
                { value: "3", text: "Received" },
                { value: "4", text: "Rejected" },
            ];
            statusList.forEach(({ value, text }) => {
                $("#fsStatus").append(`<option value="${value}">${text}</option>`);
            });
            $("#fsStatus").select2({
                placeholder: "Select Status",
                width: "100%"
            });
        }
        catch (error) {
            alert(error);
        }
        finally {
        }
    },

}

var API = {
    GetGridBAD: async function (data) {
        debugger;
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

    //GetOperatorList: async function () {
    //    try {
    //        const response = await apiCall("TBIGSYSDB01_TBGARSystem", "/mstOperator");
    //        return response;
    //    } catch (error) {
    //        throw error.cause.errors[0];
    //    }
    //},

    GetOperatorList: async function () {
        try {
            const responseData = await apiCall("TBIGSYSDB01_TBGARSystem", "/mstOperator");
            return responseData; // sudah berupa objek
        } catch (error) {
            throw error.cause?.errors?.[0] ?? error.message;
        }
    },

    SaveBADownTime: async function (data) {
        try {
            const formdata = Helper.JSONToFormData(data);

            const response = await apiCall("ARD", "/BADownTime/BADownTimeRequest/Create", "POST", formdata);
            return response;
        } catch (error) {
            throw eerror.cause.errors[0];
        }
    },

    UpdateBADownTime: async function (data) {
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
        initDatePicker: function (inputId, monthFieldId, yearFieldId, displayFieldId) {
            $('#' + inputId).datepicker({
                language: 'id',
                format: 'dd-mm-yyyy',
                autoclose: true,
                todayHighlight: true
            }).on('changeDate', function (e) {
                const selectedDate = e.date;
                const day = selectedDate.getDate();
                const month = selectedDate.getMonth(); // 0–11
                const year = selectedDate.getFullYear();

                const monthFormatted = selectedDate.toLocaleString('id-ID', { month: 'short' }).toUpperCase();
                const formattedDate = `${day.toString().padStart(2, '0')}-${monthFormatted}-${year}`;

                $('#' + monthFieldId).val(month + 1);
                $('#' + yearFieldId).val(year);
                $('#' + displayFieldId).val(formattedDate);
            });
        },

        initMonthYearPicker: function (inputId) {
            $('#' + inputId).datepicker({
                format: "mm-yyyy",
                startView: "months",
                minViewMode: "months",
                autoclose: true,
                language: 'id'
            });
        },
    },
    ValidateNumber: function (text) {
        let raw = text.value.replace(/[^0-9]/g, '');
        text.value = Helper.FormatThousands(raw);
    },
    FormatThousands: function (value) {
        return value.replace(/\B(?=(\d{3})+(?!\d))/g, ".");
    },

    JSONToFormData: function (data) {
        let formData = new FormData();
        formData.append('CompanyID', data.CompanyID);
        formData.append('OperatorID', data.OperatorID);
        formData.append('PenaltyPeriod', data.PenaltyPeriod ? new Date(data.PenaltyPeriod).toISOString() : '');
        formData.append('PenaltyAmount', (data.PenaltyAmount || '0').toString().replace(/\./g, ''));
        formData.append('Remarks', data.Remarks || '');
        if (data.Attachment instanceof File) {
            formData.append('Attachment', data.Attachment);
        } else if (typeof data.Attachment === 'string' && data.Attachment !== '') {
            // Jika file sudah tersimpan sebelumnya (optional: jika kamu ingin kirim path)
            formData.append('Attachment', data.Attachment);
        }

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
        debugger;
        API.GetGridLogBAD(id).then(ResponseApi => {
            var dataGrid = ResponseApi.data;
            debugger;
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
                    {
                        data: 'createdDate', render: function (data) {
                            return Common.Format.ConvertJSONDateTime(data);
                        }
                    },
                    { data: "createdBy" },
                    { data: "remarks" },
                    { data: "status" }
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
            debugger;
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