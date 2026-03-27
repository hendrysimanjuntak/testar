var TableRequestDetail;
$(async function () {
    await Control.Init();
    $(".btnBack").off("click").on("click", function () {
        window.location.href = "/Accounting/RAS/ApprovalException";
    });
    $("#btnSubmit").on("click", function () {
        let isValid = $("#formApproval").valid();
        if (isValid) {
            Transaction.SubmitApproval();
        }
    })
});

var Control = {
    Init: async function () {
        Table.Init();
        await this.DataPreparation.DetailData();
    },
    DataPreparation: {
        DetailData: async function () {
            const ID = $("#headerID").val();
            const response = await apiCall("RAS", `/ApprovalException/Detail/${ID}`);
            const data = response.data[0];
            $("#txtRequestNumber").text(data.requestNumber);

            const date = new Date(data.requestDate);
            const options = { day: '2-digit', month: 'short', year: 'numeric' };
            const formattedDate = date.toLocaleDateString('en-GB', options).replace(',', '');
            $("#txtRequestDate").text(formattedDate);
            $("#txtTotalSONumb").text(data.totalSONumb)
            if (data.attachment) {
                var path = data.filePath;
                const fileUrl = apiStorage("RAS", path);
                $("#txtAttachment").html(`<a href="${fileUrl}" style="color:#007bff; text-decoration:underline;" target="_blank" download>${data.attachment}</a>`);
            }
            DDL.Decision();
            const apiResponse = await apiCall("RAS", `/ApprovalException/Detail/SONumbException/${ID}`);
            TableRequestDetail.clear().rows.add(apiResponse.data).draw();
        }
    }
}
var Table = {
    Init: function () {
        TableRequestDetail = $("#tblRequestDetail").DataTable({
            "serverSide": false,
            "filter": true,
            "destroy": true,
            "async": false,
            "paging": true,
            "lengthMenu": [[5, 10, 25, 50], ['5', '10', '25', '50']],
            "buttons": [
                {
                    extend: 'copy',
                    className: 'btn btn-outline-secondary',
                    exportOptions: { columns: ':visible' },
                    text: '<i class="bx bx-copy"></i> Copy',
                    titleAttr: 'Copy'
                },
                {
                    text: '<i class="bx bx-file"></i> Excel',
                    titleAttr: 'Export to Excel',
                    className: 'btn btn-outline-primary',
                    action: function (e, dt, node, config) {
                        Table.ExportExcelDetail();
                    }
                },
                {
                    extend: 'colvis',
                    className: 'btn btn-outline-secondary',
                    text: '<i class="bx bx-columns"></i> Column',
                    titleAttr: 'Show / Hide Columns'
                }
            ],
            "dom": "<'row'<'col-md-6 col-sm-12'l><'col-md-6 col-sm-12 text-end'<'d-flex flex-column align-items-end'<'dt-buttons-wrap mb-2'B><f>>>>" +
                "r<'table-scrollable't>" +
                "<'row'<'col-md-5 col-sm-12'i><'col-md-7 col-sm-12 text-end'p>>",
            "columns": [
                { data: "soNumber" },
                { data: "siteID" },
                { data: "siteName" },
                {
                    data: "startLeaseDate", render: function (data) {
                        if (!data) return "-";
                        var date = new Date(data);
                        var dd = String(date.getDate()).padStart(2, '0');
                        var mm = String(date.getMonth() + 1).padStart(2, '0');
                        var yyyy = date.getFullYear();
                        return `${yyyy}-${mm}-${dd}`;
                    }
                },
                {
                    data: "endLeaseDate", render: function (data) {
                        if (!data) return "-";
                        var date = new Date(data);
                        var dd = String(date.getDate()).padStart(2, '0');
                        var mm = String(date.getMonth() + 1).padStart(2, '0');
                        var yyyy = date.getFullYear();
                        return `${yyyy}-${mm}-${dd}`;
                    }
                },
                {
                    data: "dismantleDate", render: function (data) {
                        if (!data) return "-";
                        var date = new Date(data);
                        var dd = String(date.getDate()).padStart(2, '0');
                        var mm = String(date.getMonth() + 1).padStart(2, '0');
                        var yyyy = date.getFullYear();
                        return `${yyyy}-${mm}-${dd}`;
                    }
                },
                { data: "remarks" },

            ],
            "columnDefs": [
                { "targets": "_all", "className": "dt-center" },
            ]
        });
        this.Events();
    },
    Events: function () {
        $('#tblRequestDetail tbody').off("click", ".btnDownloadAttachment").on("click", ".btnDownloadAttachment", function () {
            let table = $('#tblRequestDetail').DataTable();
            let rowData = table.row($(this).closest('tr')).data();
            var filePath = rowData.filePath;
            window.open(apiStorage("RAS", filePath), '_blank');
        });
    },
    ExportExcelDetail: function () {
        const ID = $("#headerID").val();

        const params = new URLSearchParams();
        if (ID) {
            params.append("ID", btoa(ID));
        }

        const queryString = params.toString();
        window.open(`/Accounting/RAS/ApprovalException/ExportExcelDetail?${queryString}`, '_blank');

    },
}
var DDL = {
    Decision: async function () {
        $("#Decision").html("");
        $("#Decision").append("<option></option>");
        $("#Decision").append("<option value='Approve'>Approve</option>");
        $("#Decision").append("<option value='Reject'>Reject</option>");
        $("#Decision").select2({ placeholder: "--Select Decision--", width: '100%' });
    }
}
var Transaction = {
    SubmitApproval: async function () {
        let data = {
            trxSONumbExceptionID: $("#headerID").val(),
            Decision: $("#Decision").val(),
            Remarks: $("#Remarks").val()
        }
        const confirmResult = await Swal.fire({
            title: "Confirmation",
            text: "Are you sure want to save this approval?",
            icon: "warning",
            showCancelButton: true,
            confirmButtonText: "Yes",
            cancelButtonText: "No",
            confirmButtonColor: "#0d47a1",
            cancelButtonColor: "#d33"
        });
        if (!confirmResult.isConfirmed) return;

        var spinner = Spinner.Create("#btnSubmit");
        spinner.start();
        try {
            const response = await apiCall("RAS", `/ApprovalException/Approval/SubmitApproval`, "PUT", data);
            Common.Alert.Success(response.message, function () {
                window.location.href = "/Accounting/RAS/ApprovalException/Index";
            });
        } catch (error) {
            Common.Alert.Error(error?.cause?.errors[0] || error);
        } finally {
            spinner.stop();
        }
    }
}
