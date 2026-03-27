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
        Helper.DateTime.initDatePicker('dpStartInvoice', 'tbSearchMonthStart', 'tbSearchYearStart', 'tbMonthPickerStart');
        Helper.DateTime.initDatePicker('dpEndInvoice', 'tbSearchMonthEnd', 'tbSearchYearEnd', 'tbMonthPickerEnd');
        Helper.DateTime.initMonthYearPicker('dpPenaltyPeriod');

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

        $("#btBackLog").on('click', function () {
            $("#mdlLog").modal('hide');
        });

        $("#btnSaveAdd").off().on('click', function () {
            if (!$("#FmCreate").valid()) {
                return;
            }
            ActionAdd.UpdateApproval(); //Save
        });

        $("#selectFileButton").on('click', function () {
            $("#iFileUpload").trigger('click');
        });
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
                $('#mdlLog').modal('show');
                TableLogBAD.Search(rowData.id);
            }
        });

        $("#tblSummary tbody").on("click", ".btEdit", function () {
            debugger;
            const data = $('#tblSummary').DataTable().row($(this).closest('tr')).data();
            Binding.AddInvoice(data.companyID, data.operatorID);
            if (data.attachment) {
                const filePath = data.attachment;
                const fullUrl = apiStorage("ARD", filePath); // Generate full URL
                $('#downloadLink')
                    .attr('href', '#')
                    .text('Download File')
                    .removeClass('d-none')
                    .off('click') // Hapus event lama jika ada
                    .on('click', function (e) {
                        e.preventDefault();
                        window.open(fullUrl, '_blank');
                    });

            } else {
                $('#downloadLink')
                    .attr('href', '#')
                    .text('No Attachment Available')
                    .addClass('d-none'); // sembunyikan jika tidak ada file
            }

            if (data != null) {
                $('#panelSummaryAdd').fadeIn();
                $('#pnlSummary').hide();
                $('#captionTitle').text("Edit"); // ← Tambahkan ini
                // ID dan Request Number
                $('#IDCompany').val(data.trxBADownTimeCompanyID);
                $('#ID').val(data.id);
                $('#RequestNumber').val(data.requestNumber);

                // Company dan Operator
                $('#CompanyID').html(`<option value="${data.companyID}">${data.companyID}</option>`).val(data.companyID);
                $('#OperatorID').html(`<option value="${data.operatorID}">${data.operatorID}</option>`).val(data.operatorID);

                // Penalty Amount (format Rupiah)
                const formattedAmount = parseFloat(data.penaltyAmount || 0).toLocaleString('id-ID');
                $('#PenaltyAmount').val(formattedAmount);

                // Remarks
                $('#RemarksReq').val(data.remarks);

                // Invoice Number (split string jadi array, tambahkan opsi jika perlu)
                const Status = parseInt(data.statusID);
                let invArray = [];

                if (Status !== 2 && data.invNo) {
                    invArray = data.invNo.split(',').map(x => x.trim());

                    invArray.forEach(inv => {
                        if ($(`#InvNo option[value="${inv}"]`).length === 0) {
                            $('#InvNo').append(`<option value="${inv}">${inv}</option>`);
                        }
                    });

                    $('#InvNo').val(invArray).trigger('change');
                } else {
                    // StatusID = 4 → kosongkan pilihan invoice
                    $('#InvNo').val(null).trigger('change');
                }


                // Status
                //if ($(`#StatusID option[value="${data.status}"]`).length === 0) {
                //    $('#StatusID').append(`<option value="${data.status}">${data.status}</option>`);
                //}
                //$('#StatusID').val(data.status).trigger('change');

                // Penalty Period
                if (data.penaltyPeriod) {
                    const date = new Date(data.penaltyPeriod);
                    const month = date.toLocaleString('id-ID', { month: 'long' });
                    const year = date.getFullYear();
                    $('#PenaltyPeriod').val(`${month}-${year}`);
                }

                // Status-based form logic
                const statusID = parseInt(data.statusID);
                const isReadonly = statusID === 3 || statusID === 4;

                $('#btnSaveAdd').toggle(!isReadonly); // Show/hide button

                // Enable or disable fields based on status
                $('#InvNo').prop('disabled', isReadonly);
                $('#StatusID').prop('disabled', isReadonly);
                $('#Remarks').prop('disabled', isReadonly);
                $('#captionTitle').text("Add New BA Penalty");

            }
        });

    },
    Add: function () {
        $('#panelSummaryAdd').fadeIn();
        $('#pnlSummary').hide();
        Binding.Company();
        Binding.Operator();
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
    },

    Reset: function () {
        // Reset dropdowns
        $("#fsCompanyID").val("").trigger("change");
        $("#fsOperatorID").val("").trigger("change");
        $("#slCompany").val("0").trigger("change"); // atau "" jika ingin benar-benar kosong

        // Reset text inputs
        $("#fsStatus").val("2");
        $("#dpStartInvoice").val("");
        $("#dpEndInvoice").val("");
        $("#tbSONumber").val("");
    }
}

var ActionAdd = {
    UpdateApproval: async function () {
        debugger;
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

        /*var selectedInvNos = $('#InvNo').val(); // ambil semua selected InvNo*/

        var Dataform = {
            ID: $('#ID').val(),
            StatusID: $('#StatusID').val(),
            RemarksReq: $('#RemarksReq').val(),
            InvNoList: $('#InvNo').val() // kalau select multiple, val() hasilnya array string

            //ListInvBADT: selectedInvNos.map(function (inv) {
            //    return { InvNo: inv };
            //})
        };
        API.UpdateApproval(Dataform).then(ResponseApi => {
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
        function formatDateForApi(dateStr) {
            if (!dateStr) return null;

            const d = new Date(dateStr);
            if (isNaN(d)) return null;

            return d.toISOString().split("T")[0]; // "2025-01-31"
        }


        debugger;
        var fsStartPeriod = $("#dpStartInvoice").val();
        var fsEndPeriod = $("#dpEndInvoice").val();
        var fsReqNumber = $("#tbSONumber").val();
        var fsStatus = $("#fsStatus").val();

        if (fsStatus == "0") {
            fsStatus = "2";
        }

        var params = {
            StartDate: formatDateForApi(fsStartPeriod),
            EndDate: formatDateForApi(fsEndPeriod),
            RequestNumber: fsReqNumber,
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
                //"order": [[1, 'asc']],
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
                    {
                        data: 'penaltyAmount',
                        render: function (data) {
                            if (data == null || data === '') return '0';
                            const amount = parseFloat(data);
                            return new Intl.NumberFormat('id-ID', {
                                minimumFractionDigits: 0,
                                maximumFractionDigits: 0
                            }).format(amount);
                        }
                    },
                    { data: "status" },
                    {
                        data: 'createdDate',
                        render: function (data) {
                            if (!data) return '';
                            const date = new Date(data);

                            const day = String(date.getDate()).padStart(2, '0');
                            const monthNames = ["Jan", "Feb", "Mar", "Apr", "May", "Jun",
                                "Jul", "Aug", "Sep", "Oct", "Nov", "Dec"];
                            const month = monthNames[date.getMonth()];
                            const year = date.getFullYear();

                            const hours = String(date.getHours()).padStart(2, '0');
                            const minutes = String(date.getMinutes()).padStart(2, '0');

                            return `${day}-${month}-${year} ${hours}:${minutes}`;
                        }
                    },
                    //{ data: 'createdDate', type: 'datetime' },
                    { data: "submitBy" }
                ],
                "columnDefs": [
                    { "targets": [0], "orderable": false },
                    { "targets": [0, 1, 3, 4, 5], "className": "text-center" },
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

    Export: function () {
        var month = $("#tbSearchMonth").val();
        var year = $("#tbSearchYear").val();
        var statusID = $("#slSearchStatus").val();

        var params = {
            Month: month,
            Year: year,
            StatusID: statusID
        };

        var link = "/Forecast/ListForecastCashFlowMonthlyExport?paramEncrypted=" + btoa(JSON.stringify(params));
        window.open(link, "_blank");
    }

}

var Binding = {

    AddInvoice: async function (companyId, operatorId) {
        try {
            const ResponseAPI = await API.GetInvNo(companyId, operatorId);
            $("#InvNo").empty().append("<option></option>");
            const invoiceList = ResponseAPI?.data?.data;
            if (Array.isArray(invoiceList)) {
                invoiceList.forEach(({ invNo2 }) => {
                    $("#InvNo").append(`<option value="${invNo2}">${invNo2}</option>`);
                });
                $("#InvNo").select2({
                    placeholder: "Select Invoice Number",
                    width: "100%"
                });
            } else {
                console.warn("Data bukan array:", invoiceList);
                alert("Format data tidak sesuai");
            }
        } catch (error) {
            console.error("Gagal mengambil invoice:", error);
            alert("Gagal mengambil data invoice");
        }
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

    GetInvNo: async function (companyId, operatorId) {
        try {
            const data = { companyId, operatorId };
            const response = await apiCall("ARD", "/BADownTime/bADInvoice/", "POST", data);
            return response;
        } catch (error) {
            throw error.cause?.errors?.[0] || error;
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

    UpdateApproval: async function (data) { //disini
        debugger;
        try {
            const response = await apiCall("ARD", "/BADownTime/BADownTimeRequest/Approval", "PUT", data);
            return response;
        } catch (error) {
            console.error("DEBUG Error Cause:", error.cause);

            if (error.cause?.errors?.[0]) {
                throw error.cause.errors[0];
            }

            throw new Error(error.message || "Terjadi kesalahan saat memproses permintaan.");
        }
    }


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
            var data = [];
            data.push(dataGrid);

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
                //"order": [[1, 'asc']],
                "columns": [
                    { /*6*/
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
                a.download = "PenaltyDedction.xlsx";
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
    }
}