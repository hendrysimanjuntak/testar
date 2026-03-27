$(function () {
    Control.Init();
    $("#btnAdd").off().on('click', function () {
        Action.AddThreshold();
    });
    $("#btnBack").off().on('click', function () {
        Control.Back();
    });
    $("#btnSearch").off().on('click', function () {
        Table.Create();
    });
    $("#btnResetFilter").off().on('click', function () {
        Table.ClearFilter();
    });
    $("#btnSave").off().on('click', function () {
        if (!$("#formAddThreshold").valid()) {
            return;
        }

        if ($("#ID").val() == "") {
            Action.CreateThreshold();
        } else {
            Action.UpdateThreshold();
        }
    });
    $('.moneyInput').each(function (i, obj) {
        var id = $(this).attr("id");
        $("#" + id).off().on("blur", function () {
            Control.NumericInput("#" + id);
        })
    });
    $(document).on('click', '.action-btn', function () {

        const action = $(this).data('action');
        const id = $(this).data('id');

        switch (action) {
            case 'edit':

                Action.Edit(id);
                Control.OpenAddThreshold();
                break;

            case 'detail':
                handleDetail(id);
                break;

            case 'approve':
                handleApprove(id);
                break;

            default:
                console.warn('Unknown action:', action);
        }
    });

})

var Control = {
    Init: function () {
        Form.ClearFilter();
        $("#pnlAdd").hide();
        $("#pnlList").fadeIn();
        Binding.Directorate();
        Binding.PeriodYear();
        Table.Create();
    },
    Refresh: function () {
        $("#pnlAdd").hide();
        $("#pnlList").fadeIn();
        Table.Recreate();
    },
    OpenAddThreshold: function () {
        $("#pnlList").hide();
        $("#pnlFilter").hide();
        $("#pnlAdd").fadeIn();
    },
    Back: function () {
        $("#pnlAdd").hide();
        $("#pnlList").fadeIn();
        $("#pnlFilter").fadeIn();
    },
    NumericInput: function (element) {
        var value = $(element).val();
        if (value != "") {
            $(element).val(Common.Format.CommaSeparation(value));
        } else {
            $(element).val("0.00");
        }
        var elementValue = parseFloat($(element).val().replace(/,/g, ""));
        if (elementValue == null || elementValue == undefined || elementValue == "")
            elementValue = 0;
    },
}

var Action = {
    AddThreshold: function () {
        Form.ResetFormThreshold();
        Control.OpenAddThreshold();
    },
    CreateThreshold: async function () {

        var param = {
            "Amount": (function (val) {
                if (!val) return 0;
                val = val.replace(/\./g, '');
                val = val.replace(/,/g, '.');
                return parseFloat(val) || 0;
            })($("#Amount").val()),
            "Directorate": $("#Directorate").val(),
            "PeriodYear": $("#PeriodYear").val(),
            "IsActive": $("#IsActive").is(":checked")
        }
        API.SaveThreshold(param).then(ResponseApi => {

            let message = ResponseApi.message;
            Common.Alert.Success(`${message}`, function () {
                window.location.reload();
            });
        }).catch(e => {
            Common.Alert.Error(e.message);
        }).finally(() => {
        });
    },
    Edit: function (selectedID) {
        API.GetSelectedData(selectedID).then(ResponseApi => {

            let dataResponse = ResponseApi.data;
            $("#ID").val(dataResponse.id);
            $("#Amount").val(dataResponse.amount).trigger("blur");
            $("#Directorate").val(dataResponse.directorate).trigger("change");
            $("#PeriodYear").val(dataResponse.periodYear).trigger("change");
            $("#IsActive").bootstrapToggle(dataResponse.isActive ? 'on' : 'off');
            Control.OpenAddThreshold();
        }).catch(e => {

            Common.Alert.Error(e);
        }).finally(() => {
            //close ladda
        });
    },
    UpdateThreshold: async function () {

        var param = {
            "ID": $("#ID").val(),
            "Amount": (function (val) {
                if (!val) return 0;
                val = val.replace(/\./g, '');
                val = val.replace(/,/g, '.');
                return parseFloat(val) || 0;
            })($("#Amount").val()),
            "Directorate": $("#Directorate").val(),
            "PeriodYear": $("#PeriodYear").val(),
            "IsActive": $("#IsActive").is(":checked")
        }
        API.UpdateThreshold(param).then(ResponseApi => {
            let message = ResponseApi.message;
            Common.Alert.Success(`${message}`, function () {
                window.location.reload();
            });
        }).catch(e => {

            Common.Alert.Error(e)
        }).finally(() => {
            //close ladda
        });
    },
}

var Table = {
    Init: function () {
        var tblGridThreshold = $("#tblGridThreshold").DataTable({
            "orderCellsTop": true,
            "paging": true,
            "filter": true,
            "destroy": false,
            "language": {
                "emptyTable": "No data available in table",
            },
            "order": false
        });
    },
    Load: async function () {
        /* var l = Ladda.create(document.querySelector(".btnSearchHeader1"));*/
        /*l.start();*/
        API.GetGrid().then(ResponseApi => {

            var dataGrid = ResponseApi.data;
            var TblSummary = $("#tblGridThreshold").DataTable({
                "orderCellsTop": true,
                "deferRender": true,
                "serverSide": false,
                "paging": true,
                "filter": true,
                "lengthMenu": [[10, 50, 100], ['10', '50', '100']],
                "destroy": true,
                "language": {
                    "emptyTable": "No data available in table",
                },
                "data": dataGrid,
                "buttons": [
                    { extend: 'copy', className: 'btn red btn-outline', exportOptions: { columns: ':visible' }, text: '<i class="fa fa-copy" title="Copy"></i> Copy', titleAttr: 'Copy' },

                    {
                        text: '<i class="fa fa-file-excel-o"></i> Excel', titleAttr: 'Export to Excel', className: 'btn yellow btn-outline', action: function (e, dt, node, config) {
                            //var l = Ladda.create(document.querySelector(".yellow"));
                            //l.start();
                            Table.Export();
                            //l.stop();
                        }
                    },
                    { extend: 'colvis', className: 'btn dark btn-outline', text: '<i class="fa fa-columns"></i> Column', titleAttr: 'Show / Hide Columns' }
                ],
                "columns": [
                    {
                        orderable: false,
                        render: function (data, type, full) {
                            var strReturn = "";
                            strReturn += `<button type='button' title='Edit' class='btn btn-sm btn-primary btnEdit' value='${full.id}'><i class='fa fa-edit'></i></button>`;
                            return strReturn;
                        }
                    },
                    { /*1*/
                        data: 'id'
                    },
                    { /*2*/
                        data: 'directorateName'
                    },
                    { /*3*/
                        data: 'periodYear'
                    },
                    { /*4*/
                        data: 'amount', render: function (data) {
                            return `Rp. ${Common.Format.FormatCurrency(data)}`;
                        }
                    },
                    { /*5*/
                        data: 'isActive',
                        render: function (data, type, full) {

                            return data == true ? "Active" : "InActive";
                        }
                    },
                    { /*6*/
                        data: 'createdBy'
                    },
                    { /*7*/
                        data: 'createdDate', render: function (data) {
                            return Common.Format.ConvertJSONDateTime(data);
                        }
                    },
                    { /*8*/
                        data: 'updatedBy'
                    },
                    { /*9*/
                        data: 'updatedDate', render: function (data) {
                            return Common.Format.ConvertJSONDateTime(data);
                        }
                    }
                ],
                "columnDefs": [
                    {
                        "targets": [0], "className": "text-center", "orderable": false
                    },
                    {
                        "targets": [1, 3, 5, 6, 8], "className": "text-center"
                    },
                    {
                        "targets": [7, 9], "className": "text-center", width: "225px"
                    },
                    {
                        "targets": [4], "className": "text-left", width: "200px"
                    }
                ],
                "dom": "<'row' <'col-md-12'B>><'row'<'col-md-6 col-sm-12'l><'col-md-6 col-sm-12 text-end'f>r><'table-scrollable't><'row'<'col-md-5 col-sm-12'i><'col-md-7 col-sm-12 text-end'p>>",
                "fnPreDrawCallback": function () {
                    //App.blockUI({ target: ".panelSearchResult", boxed: true });
                },
                "fnDrawCallback": function () {
                    //App.unblockUI('.panelSearchResult');
                },
                "order": [],
            });
            Table.Event();
        }).catch(e => {

            Common.Alert.Error(e.cause.errors[0]);
        }).finally(() => {
            //close ladda
        });
    },
    Event: function () {
        $('#tblGridThreshold').on("click", ".btnEdit", function () {

            let selectedID = $(this).val();
            Action.Edit(selectedID);
            Control.OpenAddThreshold();
        })
    },
    Create: function () {
        var selector = '#tblGridThreshold';
        if ($.fn.DataTable.isDataTable(selector)) {
            $(selector).DataTable().clear().destroy();
        }
        var tbl = CreateTable({
            apiType: "RAS",
            endpoint: "/StopAccrue/GridThreshold/grid",
            tableId: selector,
            columns: ColumnBuilder([
                {
                    type: 'actions',
                    buttons: [
                        {
                            label: 'Edit',
                            icon: '<i class="fa fa-edit"></i>', //disini
                            className: 'btn-primary',
                            title: 'Edit',
                            showIf: () => true
                        },
                    ]
                },
                'directorateName',
                'periodYear',
                { data: 'amount', type: 'currency' },
                { data: 'isActive', type: 'active' },
                'createdBy',
                { data: 'createdDate', type: 'datetime' },
                'updatedBy',
                { data: 'updatedDate', type: 'datetime' },
            ]),
            filter: Table.GetFilter,
            excelCall: Table.ExportExcel,
            scrollX: false
        });
    },
    GetFilter: function () {
        const fDir = $("#fDirectorate").val() ?? '';
        const fStatusRaw = $("#fStatus").val();
        const fStatus = fStatusRaw === "active"
            ? true
            : fStatusRaw === "inactive"
                ? false
                : null;
        const fYear = $("#fPeriodYear").val() == '' ? 0 : $("#fPeriodYear").val();

        return {
            Directorate: fDir,
            Status: fStatus,
            PeriodYear: fYear
        };
    },

    ClearFilter: function () {
        $("#fDirectorate").val('').trigger("change");
        $("#fStatus").val('').trigger("change");
        $("#fPeriodYear").val('').trigger("change");
    },

    Recreate: function () {
        var selector = '#tblGridThreshold'; // default selector
        if ($.fn.DataTable.isDataTable(selector)) {
            $(selector).DataTable().clear().destroy();
        }
        return this.Create();
    },
    ExportExcel: function () {
        window.open(`/Accounting/RAS/StopAccrue/ExportThreshold`, '_blank');
    }
}

var Form = {
    GetFilter: function () {
        var filter = {
            "fID": $("#fID").val(),
            "fDirectorateName": $("#fDirectorateName").val()
        }
        return filter;
    },
    ClearFilter: function () {
        $("#fID").val('');
        $("#fDirectorateName").val('');
    },
    ResetFormThreshold: function () {
        $('#formAddThreshold')[0].reset();
        $('#IsActive').bootstrapToggle('on');
        $('#Directorate').val("").trigger('change');
        $('#PeriodYear').val("").trigger('change');
    }
}

var Binding = {
    Directorate: async function () {
        API.GetDirectorateList().then(ResponseAPI => {
            $("#Directorate, #fDirectorate").append("<option></option>");
            ResponseAPI.data.forEach(({ directorateCode, directorateName }) => {
                $("#Directorate, #fDirectorate").append(`<option value="${directorateCode}">${directorateName}</option>`);
            });
            $("#Directorate, #fDirectorate").select2({ placeholder: "Select Directorate", width: "100%" });
        }).catch(error => {
            Common.Alert.Error(error.message);
        }).finally(() => {
            //close ladda
        });
    },
    PeriodYear: async function () {

        const currentYear = new Date().getFullYear();
        const startYear = currentYear - 10;
        const endYear = currentYear + 10;
        $("#PeriodYear, #fPeriodYear").append("<option></option>");
        for (let year = startYear; year <= endYear; year++) {
            $('#PeriodYear, #fPeriodYear').append(`<option value="${year}">${year}</option>`);
        }
        $("#PeriodYear, #fPeriodYear").select2({ placeholder: "Select Year", width: "100%" });
    }
}

var Helper = {
    ValidateNumber: function (text) {
        text.value = text.value.replace(/[^0-9]/g, '');
    }
}

var API = {
    GetDirectorateList: async function () {
        try {
            const response = await apiCall("RAS", "/StopAccrue/Directorate");
            return response;
        } catch (error) {
            throw error;
        }
    },
    SaveThreshold: async function (data) {
        try {

            const response = await apiCall("RAS", "/StopAccrue/Threshold/Create", "POST", data);
            return response;
        } catch (error) {
            throw error;
        }
    },
    UpdateThreshold: async function (data) {
        try {

            const response = await apiCall("RAS", "/StopAccrue/Threshold/Update", "PUT", data);
            return response;
        } catch (error) {

            throw error;
        }
    },
    GetGrid: async function () {
        try {

            const response = await apiCall("RAS", "/StopAccrue/GridThreshold/");
            return response;
        } catch (error) {
            throw error;
        }
    },
    GetSelectedData: async function (selectedID) {
        try {

            const response = await apiCall("RAS", `/StopAccrue/GridThreshold/${selectedID}`); //disini
            return response;
        } catch (error) {
            throw error;
        }
    }
}