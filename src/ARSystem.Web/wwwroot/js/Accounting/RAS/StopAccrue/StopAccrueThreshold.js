jQuery(document).ready(function () {
    Control.Init();
    Table.InitAndLoad();
    $("#btnAdd").unbind().on('click', function () {
        Action.AddThreshold();
    });
    $("#btnBack").unbind().on('click', function () {
        Control.Back();
    });
    $('.moneyInput').each(function (i, obj) {
        var id = $(this).attr("id");
        $("#" + id).unbind().on("blur", function () {
            Control.NumericInput("#" + id);
        })
    });
})

var Control = {
    Init: function () {
        Form.ClearFilter();
        $("#pnlAdd").hide();
        $("#pnlList").fadeIn();
    },
    OpenAddThreshold: function () {
        $("#pnlList").hide();
        $("#pnlAdd").fadeIn();
    },
    Back: function () {
        $("#pnlAdd").hide();
        $("#pnlList").fadeIn();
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
        Binding.Directorate();
        Control.OpenAddThreshold();
    }

}

var Table = {
    Init: function () {
        var param = Form.GetFilter();
        var tblGridThreshold = $("#tblGridThreshold").DataTable({
            "orderCellsTop": true,
            "paging": true,
            "filter": false,
            "destroy": true,
            "language": {
                "emptyTable": "No data available in table",
            },
            "order": false
        });
    },
    Load: function () {
        var param = Form.GetFilter();
        var l = Ladda.create(document.querySelector(".btnSearchHeader"));
        l.start();

        var TblSummary = $("#tblGridThreshold").DataTable({
            "orderCellsTop": true,
            "deferRender": true,
            "processing": true,
            "serverSide": true,
            "paging": true,
            "filter": false,
            "lengthMenu": [[10, 50, 100], ['10', '50', '100']],
            "destroy": true,
            "language": {
                "emptyTable": "No data available in table",
            },
            "ajax": {
                "url": "/api/vwFINStopAccrueThreshold/grid",
                "type": "POST",
                "datatype": "json",
                "data": param,

            },
            buttons: [
                { extend: 'copy', className: 'btn red btn-outline', exportOptions: { columns: ':visible' }, text: '<i class="fa fa-copy" title="Copy"></i> Copy', titleAttr: 'Copy' },

                {
                    text: '<i class="fa fa-file-excel-o"></i> Excel', titleAttr: 'Export to Excel', className: 'btn yellow btn-outline', action: function (e, dt, node, config) {
                        var l = Ladda.create(document.querySelector(".yellow"));
                        l.start();
                        Table.Export()
                        l.stop();
                    }
                },
                { extend: 'colvis', className: 'btn dark btn-outline', text: '<i class="fa fa-columns"></i> Column', titleAttr: 'Show / Hide Columns' }
            ],
            "columns": [
                { /*0*/
                    data: null, render: function (data, type, row, meta) {
                        return meta.row + 1;
                    },
                },
                {
                    orderable: false,
                    Render: function (data, type, full) {
                        var strReturn = "";
                        strReturn += "<button type='button' title='Edit' class='btn btn-xs green btnEdit'><i class='fa fa-edit'></i></button>";
                        return strReturn;
                    }
                },
                { /*2*/
                    data: 'ID'
                },
                { /*3*/
                    data: 'Directorate'
                },
                { /*4*/
                    data: 'IsActive',
                    Render: function (data, type, full) {
                        return data == 1 ? "Active" : "InActive";
                    }
                },
                { /*5*/
                    data: 'CreatedBy'
                },
                { /*6*/
                    data: 'CreatedDate', render: function (data) {
                        return Common.Format.ConvertJSONDateTimeComplete(data);
                    }
                },
                { /*7*/
                    data: 'UpdatedBy'
                },
                { /*8*/
                    data: 'UpdatedDate', render: function (data) {
                        return Common.Format.ConvertJSONDateTimeComplete(data);
                    }
                }
            ],
            "columnDefs": [
                {
                    "targets": [0], "orderable": false
                },
                {
                    "targets": [1, 2, 3, 4, 5, 6, 7, 8], "className": "text-left"
                }
            ],
            "dom": "<'row' <'col-md-12'B>><'row'<'col-md-6 col-sm-12'l><'col-md-6 col-sm-12'f>r><'table-scrollable't><'row'<'col-md-5 col-sm-12'i><'col-md-7 col-sm-12'p>>",
            "fnPreDrawCallback": function () {
                App.blockUI({ target: ".panelSearchResult", boxed: true });
            },
            "fnDrawCallback": function () {
                l.stop();
                App.unblockUI('.panelSearchResult');
            },
            "order": false
        });
    },
    InitAndLoad: function () {
        Table.Init();
        Table.Load();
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
    }
}

var Binding = {
    Directorate: function () {
        $("#iDirectorateName").html("<option></option>");
        $("#iDirectorateName").append("<option value='1'>RAS</option>");
        $("#iDirectorateName").append("<option value='2'>BUS</option>");
        $("#iDirectorateName").append("<option value='3'>FIN</option>");
        $("#iDirectorateName").append("<option value='4'>PRJ</option>");
        $("#iDirectorateName").select2({ placeholder: "Select Directorate", width: null });
    }
}

var Helper = {
    ValidateNumber: function (text) {
        text.value = text.value.replace(/[^0-9]/g, '');
    }
}