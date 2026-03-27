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

        //$("#btnSaveAdd").off("click").on('click', function () {
        //    //if (!$("#formAddThreshold").valid()) {
        //    //    return;
        //    //}
        //    //Common.Alert.Confirm("Are you sure you want to save BADownTime ?", function (isConfirmed) {
        //    Common.Alert.Confirm(function (isConfirmed) {
        //        if (isConfirmed) {
        //            //if ($("#requestNumber").val() == "") { 
        //            ActionAdd.SaveBADowntime(); //Save
        //            //} else {
        //            //    ActionAdd.UpdateBADowntime();
        //            //}
        //        }
        //    }, "Are you sure you want to save BADownTime ?");
        //});


        $("#btnSaveAdd").off().on('click', function () {
            if (!$("#FmCreate").valid()) {
                return;
            }

            //if ($("#ID").val() == "") {
            //    ActionAdd.SaveBADowntime();
            //} else {
            //    ActionAdd.UpdateThreshold();
            //}
            ActionAdd.SaveBADowntime(); //Save
        });


        //$("#tblSummary tbody").on("click", "button.btEdit", function (e) {
        //    debugger;
        //    $('#panelSummaryAdd').fadeIn();
        //    $('#pnlSummary').hide();
        //    //var table = $("#tblSummaryDataForecast").DataTable();
        //    //var dataObj = table.row($(this).closest("tr")).data();
        //    //debugger;

        //    //if (dataObj) {
        //    //    var id = dataObj.ID;
        //    //    var status = dataObj.Status;
        //    //    var stmonth = dataObj.StartMonthYear;
        //    //    var endmonth = dataObj.EndMonthYear;


        //    //    debugger;
        //    //    if (status == 'TEST1' || status == 'TEST2') {
        //    //        Common.Alert.Warning("Can Not Edited Forecast with this status");
        //    //    } else {
        //    //        params = {
        //    //            ID: dataObj.ID,
        //    //            StartMonthYear: dataObj.StartMonthYear,
        //    //            EndMonthYear: dataObj.EndMonthYear,
        //    //            StartMonthYearArd: dataObj.StartMonthYearArd,
        //    //            EndMonthYearArd: dataObj.EndMonthYearArd,
        //    //            StatusID: dataObj.StatusID,
        //    //            RequestDate: dataObj.RequestDate,
        //    //            Remarks: dataObj.Remarks
        //    //        }
        //    //        debugger;
        //    //        let link = "/ForecastARR/EditCashFlowMonthlyARR?paramencrypted=" + btoa(JSON.stringify(params));
        //    //        window.open(link, "_self");
        //    //    }
        //    //} else {
        //    //    console.error("Not Found");
        //    //}
        //});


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

        //disini
        $("#tblSummary tbody").on("click", ".btEdit", function () {
            const rowData = $('#tblSummary').DataTable().row($(this).closest('tr')).data();
            //console.log("Log history clicked for ID:", rowData.id);
            debugger;
            // Lakukan sesuatu seperti buka modal, panggil API, dsb
            $('#panelSummaryAdd').fadeIn();
            $('#pnlSummary').hide();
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
            Remarks: $('#Remarks').val()
        };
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
        //var l = Ladda.create(document.querySelector("#btSearch"))
        //l.start();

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
                    {
                        text: '<i class="fa fa-file-excel-o"></i>',
                        titleAttr: 'Export to Excel',
                        className: 'btn yellow btn-outline',
                        action: function (e, dt, node, config) {
                            //var l = Ladda.create(document.querySelector(".yellow"));
                            //l.start();
                            Table.Export();
                            //l.stop();
                        }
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
                            // Tombol Log History
                            strHtml += `<button type='button' title='Log History' class='btn btn-sm btn-primary btnSelectHistory' style='padding: 4px;'>`;
                            strHtml += `<i class='fa fa-list-alt'></i>`;
                            strHtml += `</button>`;

                            return strHtml;
                        }
                    },
                    {
                        data: "requestNumber",
                        render: function (data, type, row, meta) {
                            return '<div style="text-align: center;">' + data + '</div>';
                        }
                    },
                    { data: "companyID" },
                    { data: "operatorID" },
                    { data: "status" },
                    { data: "updatedBy" },
                    { /*7*/
                        data: 'updatedDate', render: function (data) {
                            return Common.Format.ConvertJSONDateTimeComplete(data);
                        }
                    },
                ],
                "columnDefs": [
                    { "targets": [0], "orderable": false },
                    { "targets": [0, 1, 2, 3, 4, 5], "className": "text-center" }
                    //{ "targets": [5], "visible": false }
                ],
                "dom": "<'row' <'col-md-12'B>><'row'<'col-md-6 col-sm-12'l><'col-md-6 col-sm-12'f>r><'table-scrollable't><'row'<'col-md-5 col-sm-12'i><'col-md-7 col-sm-12'p>>",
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
        debugger;
        try {
            const HeaderID = id;
            const response = await apiCall("RAS", `/BADownTime/GridLogBAD/${HeaderID}`);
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
            const response = await apiCall("ARD", "/BADownTime/BADownTimeRequest/Create", "POST", data);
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
            var dataGrid = ResponseApi.data.data;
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
                    {
                        text: '<i class="fa fa-file-excel-o"></i>',
                        titleAttr: 'Export to Excel',
                        className: 'btn yellow btn-outline',
                        action: function (e, dt, node, config) {
                            //var l = Ladda.create(document.querySelector(".yellow"));
                            //l.start();
                            Table.Export();
                            //l.stop();
                        }
                    }
                ],
                //"order": [[1, 'asc']],
                "columns": [
                    { data: "UpdateDate" },
                    { data: "UpdateBy" },
                    { data: "Remarks" },
                    { data: "Status" }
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
                "autoWidth": true
            });
        }).catch(e => {
            Common.Alert.Error(parseApiError(e));
        }).finally(() => {
            //close ladda
        });
    },

    ExportLog: function () {

        var params = {
            HeaderID: ID
        };

        var link = "/ForecastARR/ListForecastMonthlyArrLogExport?paramEncrypted=" + btoa(JSON.stringify(params));
        window.open(link, "_blank");
    }
}