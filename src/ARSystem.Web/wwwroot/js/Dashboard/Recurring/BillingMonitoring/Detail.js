

$(async function () {
    await Control.Init();
    $(".btnBack").off("click").on("click", function () {
        window.location.href = "/Dashboard/Recurring/BillingMonitoring";
    });
});

var Control = {
    Init: async function () {
        Filter.Init();
        Data.Init();
        TableCommercial.Init();

        $('#fBAPSType').off('change').on('change', function () {
            TableCommercial.Init();
        });
    },
}

var Data = {
    Init: function () {
        Data.TenantInfo();
        Data.TechnicalInfo();
    },
    TenantInfo: async function () {
        try {
            const trxID = $("#htrxID").val();
            const apiResponse = await apiCall("RecTsel", "/BillingMonitoring/DetailTenantInfo/" + trxID);
            data = apiResponse.data[0];

            // Isi Data
            Object.keys(data).forEach(key => {
                const el = $("#txt" + key);
                $("#txt" + key).text(data[key] ? data[key] : "-");
            });
        } catch (error) {
            Common.Alert.Error(error?.cause?.errors[0] || error);
        } finally {
        }
    },
    TechnicalInfo: async function () {
        try {
            const trxID = $("#htrxID").val();
            const apiResponse = await apiCall("RecTsel", "/BillingMonitoring/DetailTechnicalInfo/" + trxID);
            data = apiResponse.data[0];

            // Isi Data
            Object.keys(data).forEach(key => {
                const el = $("#txt" + key);
                $("#txt" + key).text(data[key] ? data[key] : "-");
            });
        } catch (error) {
            Common.Alert.Error(error?.cause?.errors[0] || error);
        } finally {
        }
    }
}

var TableCommercial = {
    Init: function () {
        $("#tblCommercialInformation").DataTable({
            destroy: true,
            filter: false,
            order: false,
            data: []
        });
        $('#tblCommercialInformation tbody').off("click", ".btnDownload").on("click", ".btnDownload", function () {
            var trxRTIID = parseInt($(this).attr("data-id"));
            var filepath = $(this).attr("data-filepath");
            var filename = $(this).attr("data-filename");
            var contenttype = $(this).attr("data-contenttype");
            var params = {
                RTIID: trxRTIID,
                FilePath: filepath,
                FileName: filename,
                ContentType: contenttype
            }
           // window.location.href = "/Dashboard/Recurring/BillingMonitoring/Download/Commercial?params=" + btoa(JSON.stringify(params));
        });

        TableCommercial.Search();
    },
    Filter: function () {
        var bapsType_TOWER = 5;

        params = {
            //BAPSID: $("#htrxID").val(),
            BAPSTypeID: $("#fBAPSType").val() == null ? bapsType_TOWER : $("#fBAPSType").val(),
            SONumber: $("#hSONumber").val(),
        }
    },
    Search: async function () {
        try {
            const tableId = "#tblCommercialInformation";
            TableCommercial.Filter();

            if ($.fn.DataTable.isDataTable('#tblCommercialInformation')) {
                $('#tblCommercialInformation').DataTable().clear().destroy();
            }

            blockPage();

            var tbl = CreateTable({
                apiType: "RecTsel",
                endpoint: "/BillingMonitoring/DetailCommercialInfo/grid",
                tableId: tableId,
                columns: ColumnBuilder([
                    {
                        data: null,
                        orderable: false,
                        render: function (data, type, full) {
                            var strReturn = '';
                            if (full.fileName != null && full.isRTIExist == true) {
                                strReturn = '<div class="d-flex justify-content-center gap-2">';
                                strReturn += ' <button class="btn btn-sm btn-primary btnDownload" data-id="' + full.id + '" '+
                                                                                                    'data-filepath="' + full.filePath + '" ' +
                                                                                                    'data-filename="' + full.fileName + '" ' +
                                                                                                    'data-contenttype="' + full.contentType + '" ' +
                                                                                                    '" title="Download">';
                                strReturn += ' <i class="fa-solid fa-download"></i>';
                                strReturn += ' </button>';
                                strReturn += ' </div>';
                            } else {
                                strReturn = '<div class="d-flex justify-content-center gap-2" title="Cannot downloaded. File Attachment RTI not exist." >';
                                strReturn += ' <button class="btn btn-sm btn-primary btnDownload"';
                                strReturn += ' disabled>';
                                strReturn += ' <i class="fa-solid fa-download"></i>';
                                strReturn += ' </button>';
                                strReturn += ' </div>';
                            }
                            return strReturn;
                        }
                    },
                    { data: 'mlaNumber' },
                    {
                        data: 'startLeaseDate', render: function (data) {
                            return Common.Format.ConvertJSONDate(data);
                        }
                    },
                    {
                        data: 'endLeaseDate', render: function (data) {
                            return Common.Format.ConvertJSONDate(data);
                        }
                    },
                    { data: 'siro' },
                    { data: 'term' },
                    { data: 'poNumber' },
                    {
                        data: 'poDate', render: function (data) {
                            return Common.Format.ConvertJSONDate(data);
                        }
                    },
                    { data: 'bapsNumber' },
                    {
                        data: 'bapsDate', render: function (data) {
                            return Common.Format.ConvertJSONDate(data);
                        }
                    },
                    { data: 'bapsType' },
                    {
                        data: 'baseLeasePrice',
                        render: function (data) {
                            if (data == null)
                                return "";
                            return parseFloat(data).toLocaleString('en-US'); 
                        }
                    },
                    {
                        data: 'servicePrice',
                        render: function (data) {
                            if (data == null)
                                return "";
                            return parseFloat(data).toLocaleString('en-US'); 
                        }
                    },
                    {
                        data: 'totalProrate',
                        render: function (data) {
                            if (data == null)
                                return "";
                            return parseFloat(data).toLocaleString('en-US'); 
                        }
                    },
                    { data: 'companyInvoice' },
                    { data: 'companyAsset' },
                    {
                        data: 'invoiceStartDate', render: function (data) {
                            return Common.Format.ConvertJSONDate(data);
                        }
                    },
                    {
                        data: 'invoiceEndDate', render: function (data) {
                            return Common.Format.ConvertJSONDate(data);
                        }
                    },
                    { data: 'billingCycle' },
                    {
                        data: 'submitRTIDate', render: function (data) {
                            return Common.Format.ConvertJSONDate(data);
                        }
                    },
                    {
                        data: 'financeConfirmDate', render: function (data) {
                            return Common.Format.ConvertJSONDate(data);
                        }
                    },
                    {
                        data: 'createInvoiceDate', render: function (data) {
                            return Common.Format.ConvertJSONDate(data);
                        }
                    },
                    {
                        data: 'postingInvoiceDate', render: function (data) {
                            return Common.Format.ConvertJSONDate(data);
                        }
                    },
                    { data: 'invoiceNumber' },
                    { data: 'statusActivity' },
                ]),

                columnDefs: [
                    { targets: '_all', className: "text-center" }
                ],
                filter: () => ({ ...params }),
                order: [[0, 'asc']],
                excelCall: () => TableCommercial.ExportExcel(params),
                initComplete: function () {
                    this.api().columns.adjust();
                },
            });

            $(tableId).on('xhr.dt', function () {
                unblockPage();
            });

        } catch (err) {
            console.error("Error loading commercial table:", err);
            alert("Error loading commercial table: " + (err.message || err));
        }
    },
    ExportExcel: async function (params) {
        try {
            var url = "/Dashboard/Recurring/BillingMonitoring/Grid/ExportExcel/Commercial?params=" + btoa(JSON.stringify(params));
            window.location = url;
        } catch (error) {
            alert("Export failed: " + error.message);
        }

    }
};

var Filter = {
    Init: function () {
        Filter.BAPSType();
    },
    BAPSType: async function () {
        try {
            const response = await API.GetBAPSTypeList();
            const select = $("#fBAPSType");
            select.empty().append('<option></option>');

            response.data.forEach(({ id, bapsType }) => {
                select.append(`<option value="${id}">${bapsType}</option>`);
            });
            select.select2({
                placeholder: "Select BAPS Type",
                width: "100%"
            });
            var bapsType_TOWER = 5;
            $("#fBAPSType").val(bapsType_TOWER).trigger("change");
        } catch (error) {
            alert(error);
        }
    },
}

var API = {
    GetBAPSTypeList: async function () {
        try {
            const response = await apiCall("TBIGSYSDB01_TBGARSystem", "/mstBAPSType");
            return response;
        } catch (error) {
            throw error.cause.errors[0];
        }
    },
}

function blockPage() {
    $('#loader')
        .removeClass('overlay-hidden')
        .css('display', 'flex');
}

function unblockPage() {
    $('#loader')
        .addClass('overlay-hidden')
        .css('display', 'none');
}