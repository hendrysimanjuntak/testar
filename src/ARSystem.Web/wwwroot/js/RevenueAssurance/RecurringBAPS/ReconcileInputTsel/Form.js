var tblListSONumber;
var tblSelectedSONumber;


window.AppState = {
    ProductID: null,
    STIPID: null,
};


$(function () {


})


const formatFileSize = (bytes) => {
    if (bytes === 0) return '0 Bytes';
    const k = 1024;
    const sizes = ['Bytes', 'KB', 'MB'];
    const i = Math.floor(Math.log(bytes) / Math.log(k));
    return parseFloat((bytes / Math.pow(k, i)).toFixed(2)) + ' ' + sizes[i];
};

function handleDataSourceUI() {
    const value = $('input[name="dataSource"]:checked').val(); // UPLOAD / EXISTING
    const isUpload = value === 'UPLOAD';
    const hasFile = $('#fiUploadReceiptDate').val()?.trim() !== '';

    // Toggle section
    $('#sectionUploadNewData').toggle(isUpload);
    $('#sectionUsingExistingData').toggle(!isUpload);

    // Toggle Search button
    $('#btnSearch_2').toggle(!isUpload);

    // 🔥 RULE FINAL VALIDATE
    if (!isUpload) {
        // EXISTING → selalu hide
        $('#btnValidate_2').hide();
    } else {
        // UPLOAD → hanya muncul kalau sudah ada file
        $('#btnValidate_2').toggle(hasFile);
    }

    // Handle required field (Parsley friendly)
    $('#fiUploadReceiptDate')
        .prop('required', isUpload)
        .attr('data-parsley-required', isUpload);

    $('#txtRequestNumber')
        .prop('required', !isUpload)
        .attr('data-parsley-required', !isUpload);

    // Reset error state
    $('#formUpload').parsley().reset();

    // Fix wizard height
    $('#smartwizard').smartWizard("fixHeight");
}

const state = {
    uploadedFile: null,
    processId: localStorage.getItem('processId') || null,
    timerInterval: null,
    redisPollInterval: null,
    allRecords: [],
    elapsedSeconds: 0,
    hubs: [],

    signalRActive: false,
    isPolling: false,
    hasResumed: false
};

const FormControl = (() => {

    const init = async () => {

        /* =======================
                UPLOAD DOCUMENT
         * ======================= */
        $(document).on('change', 'input[name="dataSource"]', function () {
            handleDataSourceUI();
        });
        $(document).on('click', '#fiUploadReceiptDate', function () {
            $('#modalUploadReceipt').modal('show');
        });
        $(document).on('click', '#chooseFileLink', function () {
            $('#fiUploadReceipt').trigger('click');
        });
        $(document).on('dragover', '#uploadArea', function (e) {
            e.preventDefault();
            e.stopPropagation();
            $(this).addClass('border-primary');
        });
        $(document).on('dragleave', '#uploadArea', function () {
            $(this).removeClass('border-primary');
        });
        $(document).on('drop', '#uploadArea', function (e) {
            e.preventDefault();
            e.stopPropagation();
            $(this).removeClass('border-primary');

            const files = e.originalEvent.dataTransfer.files;
            if (files.length > 0) {
                $('#fiUploadReceipt')[0].files = files;
                $('#fiUploadReceipt').trigger('change');
            }
        });
        $(document).on('change', '#fiUploadReceipt', function () {
            const file = this.files[0];
            if (!file) return;

            const allowedExt = ['xls', 'xlsx'];
            const ext = file.name.split('.').pop().toLowerCase();

            if (!allowedExt.includes(ext)) {
                Swal.fire({
                    icon: 'error',
                    title: 'Invalid File',
                    text: 'Only XLS or XLSX files are allowed'
                });
                this.value = '';
                return;
            }

            const maxSize = 2 * 1024 * 1024;
            if (file.size > maxSize) {
                Swal.fire({
                    icon: 'error',
                    title: 'File Too Large',
                    text: 'Maximum file size is 2 MB'
                });
                this.value = '';
                return;
            }

            $('#fileName').text(file.name);
            $('#fileSize').text(`(${formatFileSize(file.size)})`);
            $('#fileInfo').fadeIn();
        });
        $(document).on('click', '#removeFile', function () {
            $('#fiUploadReceipt').val('');
            $('#fiUploadReceiptDate').val('');
            $('#fileInfo').hide();

            // ✅ RESET STATE
            state.uploadedFile = null;

            handleDataSourceUI();
        });

        $(document).on('click', '#btnSubmitUpload', function () { //Disini
            const fileInput = $('#fiUploadReceipt')[0];

            if (!fileInput.files.length) {
                Swal.fire({
                    icon: 'warning',
                    title: 'No File Selected',
                    text: 'Please select a file first'
                });
                return;
            }

            const file = fileInput.files[0];

            // ✅ SIMPAN KE STATE (INI KUNCINYA)
            state.uploadedFile = file;

            // tampilkan nama file di textbox wizard
            $('#fiUploadReceiptDate').val(file.name);

            $('#modalUploadReceipt').modal('hide');
            handleDataSourceUI();
        });
        $('#btnDownloadTemplate').on('click', () => {
            window.open('/RevenueAssurance/NewBAPS/ReconcileInputTsel/DownloadTemplate', '_blank'); //Disini
        });

        $('#btnCancelValidate').on('click', () => {

            $wizard.smartWizard("reset");
            updateProgress(0);

            window.location.href = "/RevenueAssurance/NewBAPS/ReconcileInputTsel";
        });


        $(document).on('click', '#btnValidate_2', async function () {
            if (!state.uploadedFile) {
                Swal.fire(
                    'File Required',
                    'Please upload Excel file first.',
                    'warning'
                );
                return;
            }

            Swal.fire({
                title: 'Validating...',
                allowOutsideClick: false,
                didOpen: () => Swal.showLoading()
            });
            try {
                const res = await APIForm.validateReconcileInputExcel(state.uploadedFile);
                Swal.close();

                if (!res?.data?.isValid) {
                    debugger; // 👈 STOP hanya kalau INVALID
                }


                //if (res?.data?.isValid) {
                //    Swal.fire(
                //        'Success',
                //        res.data.message || 'File valid',
                //        'success'
                //    );
                //} else {
                //    Swal.fire(
                //        'Validation Failed',
                //        res?.data?.message || 'Invalid data',
                //        'error'
                //    );
                //}
                if (res?.data?.status === 'queued') {
                    Swal.fire(
                        'Validation Started',
                        'File is being validated. Please wait...',
                        'info'
                    );

                    const referenceId = res.data.referenceId;

                    // mulai polling progress
                    startValidationProgressPolling(referenceId);

                    return;
                } else {
                        Swal.fire(
                            'Validation Failed',
                            res?.data?.message || 'Invalid data',
                            'error'
                        );
                    }


            } catch (err) {
                Swal.close();

                const data = err?.responseJSON || err?.response?.data;

                if (data?.status === 'invalidHeader') {
                    Swal.fire(
                        'Invalid Excel Header',
                        `
            ${data.message}<br><br>
            <b>Missing columns:</b><br>
            ${data.missingColumns.join('<br>')}
            `,
                        'error'
                    );
                } else {
                    Swal.fire(
                        'Error',
                        data?.message || 'The uploaded file does not match the required template.',
                        'error'
                    );
                }
            }
        });




        /* =======================
                     LIST
         * ======================= */
        $("#btnBackDetailSONumber").on("click", function (e) {

            e.preventDefault();

            // Tampilkan section detail
            $("#sectionDetailSONumber").hide();
            // Hide kedua card lain
            $("#pnlListSONumber").fadeIn();
            $("#pnlSelectedSONumber").fadeIn();
        });
        $(document).on('change', '#chkUpdateAmountBulky', function () {

            let panel = $('#AdjustAmountBulky');
            let footer = $('.card-footer');

            if (this.checked) {

                // HIDE tombol Back & Next
                footer.hide();

                // pastikan tinggi dihitung full sebelum animasi
                panel.stop(true, true).hide();

                let fullHeight = panel.prop("scrollHeight");

                panel
                    .css({ height: 0, display: 'block' })
                    .animate({ height: fullHeight }, 300, function () {
                        $(this).css('height', 'auto');
                        $('#smartwizard').smartWizard("fixHeight");
                    });

            } else {

                // SHOW kembali tombol Back & Next
                footer.show();

                panel
                    .stop(true, true)
                    .animate({ height: 0 }, 300, function () {
                        $(this).hide().css('height', 'auto');
                        $('#smartwizard').smartWizard("fixHeight");
                    });
            }
        });
        $(document).on('click', '#btnAddAllSO', function () {

            var rows = tblListSONumber.rows({ search: 'applied' });

            if (rows.data().length === 0) {
                alert('No data to add');
                return;
            }

            // Simpan data yang akan dipindahkan
            var dataToMove = rows.data().toArray();

            // Ambil key yang sudah ada di tabel bawah
            var existingKeys = new Set(
                tblSelectedSONumber.rows().data().toArray().map(x => x.SONumber)
            );

            // Tambahkan ke tabel bawah
            dataToMove.forEach(function (rowData) {
                if (!existingKeys.has(rowData.SONumber)) {
                    tblSelectedSONumber.row.add(rowData);
                    existingKeys.add(rowData.SONumber);
                }
            });

            tblSelectedSONumber.draw(false);

            // 🔴 INI KUNCINYA — hapus hanya row yang dipindahkan
            rows.remove().draw(false);
        });
        $(document).on('click', '.btn-add', function () {
            var row = tblListSONumber.row($(this).closest('tr'));
            var rowData = row.data();

            // Tambahkan ke table bawah
            tblSelectedSONumber.row.add(rowData).draw(false);

            // Hapus dari table atas
            row.remove().draw(false);
        });
        $(document).on('click', '.btn-remove', function () {
            var row = tblSelectedSONumber.row($(this).closest('tr'));
            var rowData = row.data();

            // Balik ke table atas
            tblListSONumber.row.add(rowData).draw(false);

            // Hapus dari table bawah
            row.remove().draw(false);
        });
        $(document).on('click', '.btn-EditForm', function () {
            $('#pnlEditForm').show();
        });
        $(document).on('click', '#btnUpdateAmount', function () {
            Common.Alert.Confirm(
                "<strong>Are you sure you want to Update the data?</strong><br><small>The data will be Updated</small>",
                "Yes",
                function (isConfirmed) {
                    if (!isConfirmed) return;
                    UpdateGrid.SaveUpdate();
                }
            );
        });
        $('input[name="dataSource"]:checked').trigger('change');
    };

    return {
        Init: init
    };

})();

function toggleSearchMethodUI(searchMethod) {

    const method = (searchMethod || '').trim().toUpperCase();
    const isList = method === 'LIST';

    console.log('isList:', isList);

    $('#pnlListSONumber').toggle(isList);
    $('#pnlSelectedSONumber').toggle(isList);
    $('#pnlUploadSONumber').toggle(!isList);
    debugger;
    if (isList) {
        TableForm2.CreateList();
        TableForm2.CreateSelected();

        // ⏳ kasih waktu DataTable render
        setTimeout(() => {
            $('#smartwizard').smartWizard("fixHeight");
        }, 300);
    } else {
        // upload panel
        setTimeout(() => {
            $('#smartwizard').smartWizard("fixHeight");
        }, 100);
    }

}

var TableForm2 = {
    Init: function () {
        debugger;

        //TableForm2.CreateList();
        //TableForm2.CreateSelected();

        $('#pnlEditForm').hide();

        // 🔥 handle show / hide by search method
        toggleSearchMethodUI(ReconcileWizard.step1.searchMethod);

    },

    CreateList: function () {

        tblListSONumber = CreateTable({
            apiType: "RecTsel",
            endpoint: "/ReconcileInput/Grid/ListSONumb",
            tableId: "#TblListofSONumber",
            columns: ColumnBuilder([
                {
                    title: 'action',
                    data: null,
                    orderable: false,
                    searchable: false,
                    render: function () {
                        return `
                        <button
                            type="button"
                            class="btn btn-sm btn-primary btn-add"
                            title="add">
                            <i class="fa fa-plus"></i>
                        </button>`;
                    }
                },
                'soNumber',
                'siteName',
                'siteNameCustomer',
                'siro',
                { data: 'startInvoiceDate', type: 'datetime' },
                { data: 'endInvoiceDate', type: 'datetime' },
                {
                    data: "baseLeasePrice",
                    defaultContent: "0",
                    className: "text-end",
                    render: d => Common.Format.CommaSeparationUS(d)
                },
                {
                    data: "servicePrice",
                    defaultContent: "0",
                    className: "text-end",
                    render: d => Common.Format.CommaSeparationUS(d)
                },
                'revenueStatus'
            ]),
            order: [[1, 'desc']]
        });
    },
    CreateSelected: function () {
        tblSelectedSONumber = $('#TblSelectedSONumber').DataTable({
            paging: false,
            searching: false,
            info: false,
            data: [],
            columns: [
                {
                    data: null,
                    orderable: false,
                    render: function () {
                        return `
                        <button
                            type="button"
                            class="btn btn-sm btn-danger btn-remove"
                            title="Remove">
                            <i class="fa fa-minus"></i>
                        </button>`;
                    }
                },
                //{
                //    orderable: false,
                //    className: "dt-center",
                //    render: function () {
                //        return `
                //            <button class="btn btn-sm btn-danger btn-remove"
                //                    title="Remove"
                //                    style="padding:2px 6px; font-size:12px; border-radius:4px;">
                //                <i class="fa-solid fa-minus"></i>
                //            </button>`;
                //    }
                //},
                {
                    data: null,
                    orderable: false,
                    render: function () {
                        return `
                        <button
                            type="button"
                            class="btn btn-sm btn-primary btn-EditForm"
                            title="Detail">
                            <i class="fa fa-edit"></i>
                        </button>`;
                    }
                },
                { data: 'soNumber' },
                { data: 'siteName' },
                { data: 'siteNameCustomer' },
                { data: 'siro' },
                { data: 'startInvoiceDate', type: 'datetime' },
                { data: 'endInvoiceDate', type: 'datetime' },
                {
                    data: "baseLeasePrice",
                    defaultContent: "0",
                    className: "text-end",
                    render: d => Common.Format.CommaSeparationUS(d)
                },
                {
                    data: "servicePrice",
                    defaultContent: "0",
                    className: "text-end",
                    render: d => Common.Format.CommaSeparationUS(d)
                },
                { data: 'revenueStatus' }
            ]
        });
    },
    ExportExcel: function () {
        const CompanyInv = $("#fsCompany").val();
        const CustomerInv = $("#fsCustomer").val();
        const RecurringYear = $("#fsYear").val();
        const Quarter = $("#fsQuarter").val();
        const ProductType = $("#fsProductType").val();
        const BAPSType = $("#fsBAPSType").val();
        const StartInvPeriod = $("#fsStartInvPeriod").val();
        const EndInvPeriod = $("#fsEndInvPeriod").val();
        const StartReconcilePeriod = $("#fsStartSubmitReconcile").val();
        const EndReconcilePeriod = $("#fsEndSubmitReconcile").val();
        const Batch = $("#fsBatch").val();
        const ReconcileStatus = $("#fsStatus").val();


        const payload = {
            CompanyInv: CompanyInv ? btoa(CompanyInv) : null,
            CustomerInv: CustomerInv ? btoa(CustomerInv) : null,
            RecurringYear: RecurringYear || null,
            Quarter: Quarter || null,
            ProductType: ProductType ? btoa(ProductType) : null,
            BAPSType: BAPSType ? btoa(BAPSType) : null,
            StartInvPeriod: StartInvPeriod || null,
            EndInvPeriod: EndInvPeriod || null,
            StartReconcilePeriod: StartReconcilePeriod || null,
            EndReconcilePeriod: EndReconcilePeriod || null,
            Batch: Batch ? btoa(Batch) : null,
            ReconcileStatus: ReconcileStatus ? btoa(ReconcileStatus) : null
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
    }
}

var TableDetailSonumber = {
    Init: function () {
        var tblSummary = $('#tblSummary').DataTable({
            "filter": false,
            "destroy": true,
            "data": []
        });

        TableDetailSonumber.DetailInit();
    },
    DetailInit: function () {
        var tbl = CreateTable({
            apiType: "RecTsel",
            endpoint: "/ReconcileInput/Grid/DetailListSONumb",
            tableId: "#TblDetailSONumber",
            columns: ColumnBuilder([
                'soNumber',
                'siteID',
                'siteName',
                'siteIDCustomer',
                'siteNameCustomer',
            ]),
            //filter: () => ({
            //    CompanyInv: $("#fsCompany").val(),
            //    CustomerInv: $("#fsCustomer").val(),

            //    RecurringYear: $("#fsYear").val()
            //        ? parseInt($("#fsYear").val())
            //        : null,

            //    Quarter: $("#fsQuarter").val()
            //        ? parseInt($("#fsQuarter").val())
            //        : null,

            //    ProductType: $("#fsProductType").val()
            //        ? parseInt($("#fsProductType").val())
            //        : null,

            //    BAPSType: $("#fsBAPSType").val(),

            //    StartInvPeriod: $("#fsStartInvPeriod").val(),
            //    EndInvPeriod: $("#fsEndInvPeriod").val(),
            //    StartReconcilePeriod: $("#fsStartSubmitReconcile").val(),
            //    EndReconcilePeriod: $("#fsEndSubmitReconcile").val(),

            //    Batch: $("#fsBatch").val()
            //        ? parseInt($("#fsBatch").val())
            //        : null,

            //    ReconcileStatus: $("#fsStatus").val()
            //        ? parseInt($("#fsStatus").val())
            //        : null
            //}),
            order: [[1, 'desc']],
            excelCall: Table.ExportExcel,
        });
    },
    ExportExcel: function () {
        const CompanyInv = $("#fsCompany").val();
        const CustomerInv = $("#fsCustomer").val();
        const RecurringYear = $("#fsYear").val();
        const Quarter = $("#fsQuarter").val();
        const ProductType = $("#fsProductType").val();
        const BAPSType = $("#fsBAPSType").val();
        const StartInvPeriod = $("#fsStartInvPeriod").val();
        const EndInvPeriod = $("#fsEndInvPeriod").val();
        const StartReconcilePeriod = $("#fsStartSubmitReconcile").val();
        const EndReconcilePeriod = $("#fsEndSubmitReconcile").val();
        const Batch = $("#fsBatch").val();
        const ReconcileStatus = $("#fsStatus").val();


        const payload = {
            CompanyInv: CompanyInv ? btoa(CompanyInv) : null,
            CustomerInv: CustomerInv ? btoa(CustomerInv) : null,
            RecurringYear: RecurringYear || null,
            Quarter: Quarter || null,
            ProductType: ProductType ? btoa(ProductType) : null,
            BAPSType: BAPSType ? btoa(BAPSType) : null,
            StartInvPeriod: StartInvPeriod || null,
            EndInvPeriod: EndInvPeriod || null,
            StartReconcilePeriod: StartReconcilePeriod || null,
            EndReconcilePeriod: EndReconcilePeriod || null,
            Batch: Batch ? btoa(Batch) : null,
            ReconcileStatus: ReconcileStatus ? btoa(ReconcileStatus) : null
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
    }
}

var UpdateAamount = {
    SaveUpdate: async function () {
        var DataformUpdateGrid = {
            SONumber: $('#txtSONumnber').val(),
            BaseLeasePrice: $('#txtBaseLeaseAmount').FormControl(),
            ServiceOM: $('#txtServiceAmount').val(),
            Inflation: $('#txtInflationAmount').val(),
            Additional: $('#txtAdditionalAmount').val(),
        };


        APIForm.SaveUpdateAmount(DataformUpdateGrid).then(ResponseApi => {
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

var APIForm = {
    SaveUpdateAmount: async function (data) {
        try {
            const formdata = Helper.JSONToFormData(data);

            const response = await apiCall("RecTsel", "/ReconcileInput/ReconcileInputRequestTsel/UpdateBulkyAmount", "PUT", formdata);
            return response;
        } catch (error) {
            throw eerror.cause.errors[0];
        }
    },

    validateReconcileInputExcel: async function (file) {
        debugger;
        try {
            const formData = new FormData();
            formData.append('file', file);

            const response = await apiCall(
                "RecTsel", "/ReconcileInput/ReconcileInputRequestTsel/Validate", "POST", formData
            );
            console.log('API validate response = ', response);
            console.log('API validate response.data = ', response?.data);

            debugger;
            return response;
        } catch (error) {
            debugger;
            throw error;
        }
    }
}

var HelperForm = {
    Format: {
        NumberID: function (value) {
            return (value ?? 0).toLocaleString('id-ID');
        },
        DateID: function (value) {
            if (!value) return '-';
            return moment(value).format('DD-MM-YYYY');
        }
    }
}


function bindForm(data) {

    $('#txtCompany').val(data.company);
    $('#txtCustomer').val(data.customer);
    $('#txtYear').val(data.year);
    $('#txtProductType').val(data.productType);
    $('#txtBapsType').val(data.bapsType);
    $('#txtBatch').val(data.batch);
    $('#txtSearchMethod').val(data.searchMethod);
}

$('#smartwizard').on('showStep', async function (e, anchorObject, stepIndex) { //Penganti Document.ready

    // STEP INDEX DIMULAI DARI 0
    if (stepIndex !== 1) return; // step 2

    console.group('📦 Wizard Step 2 Loaded');
    console.log('Step1 Data:', ReconcileWizard.step1);
    console.groupEnd();

    // safety check
    if (!ReconcileWizard.step1 || !ReconcileWizard.step1.company) {
        alert('Data Step 1 belum tersedia');
        return;
    }

    // bind ke form / label / hidden
    bindForm(ReconcileWizard.step1);

    // init table / api / dll
    await FormControl.Init();
});




