var Data = {};
var tblSummaryIndexReconcileInput;
var state = {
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
var el = {
    uploadArea: document.getElementById('uploadArea'),
    fileInputHidden: $('#fiUploadReceipt'),
    fileInputDisplay: $('#fiUploadReceiptDate'),
    modal: $('#modalUploadReceipt'),
    btnCancel: $('#btnCancelLoading'),
    progressBar: $('#loadingProgressBar'),
    progressMessage: $('#loadingMessage'),
    timer: $('#loadingTimer'),
    loadingSection: $('#loading-section')
};

$(function () {
    Control.Init();
    Control.UploadDocument();

    //var processId = "064a149e-5927-47c1-b020-dd68caf9f1c7"
    //API.getProgress(processId);
})


var Control = {
    Init: function () {
        const today = new Date();
        $('#Period').datepicker({
            format: "MM yyyy",              // Tampilkan: Juli 2025
            minViewMode: 1,                 // Tampilkan hanya bulan & tahun
            autoclose: true,
            language: 'id',
            todayHighlight: true
        }) // set default ke bulan & tahun sekarang
            .datepicker('setDate', today)
            .on('changeDate', function (e) {
                const selectedDate = e.date;

                // Format simpan: 01-mm-yyyy
                const month = (selectedDate.getMonth() + 1).toString().padStart(2, '0');
                const year = selectedDate.getFullYear();
                const formattedDate = `01-${month}-${year}`;

                $('#PenaltyPeriod').val(formattedDate);
            });

        // Optional: set juga PenaltyPeriod saat pertama load
        const month = (today.getMonth() + 1).toString().padStart(2, '0');
        const year = today.getFullYear();
        $('#PenaltyPeriod').val(`01-${month}-${year}`);

        /* =======================
         * SIGNALR CONNECTION
         * ======================= */
        hubUrls.forEach(url => {
            const hub = new signalR.HubConnectionBuilder()
                .withUrl(`${url}?userId=${CURRENT_USER_ID}`)
                .withAutomaticReconnect()
                .build();

            hub.on("Notify", payload => {
                console.log('payload', payload)
                state.signalRActive = true;
                stopPolling();
                updateProgressUI(payload);
            });

            hub.on("Notify", payload => {
                console.log('[SignalR ValidationComplete]', payload);

                const percent = payload?.Percent ?? payload?.percent ?? 0;
                if (percent === 100) {
                    this.handleComplete(payload);
                    this.stopFallback();
                } else {
                    console.log('[ValidationComplete] Percent < 100, skipping handleComplete');
                }
            });

            hub.start().then(() => {
                state.signalRActive = true;
                stopPolling();

                if (state.processId) joinBatchRoom(state.processId);
            });

            hub.onclose(() => {
                state.signalRActive = false;
                if (state.processId) startPolling(state.processId);
            });

            state.hubs.push(hub);
        });

        $(document).on('click', '.btn-show-error', function () {
            debugger;
            const message = $(this).data('message');
            const soNumber = $(this).data('invoice');

            $('#errorMessageContent').text(message);
            $('#errorModal').modal('show');
        });


        $(document).on('click', '.btn-show-warning', function () {
            debugger;
            const message2 = $(this).data('message');

            $('#errorMessageContent').text(message2);
            $('#errorModal').modal('show');
        });

        $('input[name="receiptStatus"]').on('change', function () {
            const selectedStatus = $(this).val();

            if (selectedStatus === 'All') {
                populateValidationTable(state.allRecords);
            } else {
                const filtered = state.allRecords.filter(r => r.validationStatus === selectedStatus);
                populateValidationTable(filtered);
            }
        });

    },
    UploadDocument: function () {
        const formatFileSize = (bytes) => {
            if (bytes === 0) return '0 Bytes';
            const k = 1024;
            const sizes = ['Bytes', 'KB', 'MB'];
            const i = Math.floor(Math.log(bytes) / Math.log(k));
            return parseFloat((bytes / Math.pow(k, i)).toFixed(2)) + ' ' + sizes[i];
        };

        $(document).on('change', 'input[name="dataSource"]', function () {
            Control.UploadDocument2();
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

            Control.UploadDocument2();
        });
        $(document).on('click', '#btnSubmitUpload', function () { 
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

            $('#fiUploadReceiptDate').val(file.name);
            $('#modalUploadReceipt').modal('hide');
        });

        $('#btnDownloadTemplate').on('click', () => {
            window.open('/RevenueAssurance/NewBAPS/DataCorrective/DownloadTemplate', '_blank'); 
        });

        $(document).on('click', '#btnValidate', async function () {
            $('#Period').prop('disabled', true);
            $('#fiUploadReceiptDate').prop('disabled', true);
            const $btn = $(this);
            const $periodInput = $('#Period');
            const $periodValidation = $('span[data-valmsg-for="Period"]');
            const period = $periodInput.val()?.trim();

            // =======================
            // RESET VALIDATION UI
            // =======================
            $periodInput.removeClass('is-invalid');
            $periodValidation.text('');

            // =======================
            // VALIDASI FILE
            // =======================
            if (!state.uploadedFile) {
                Swal.fire('File Required', 'Please upload Excel file first.', 'warning');
                return;
            }

            // =======================
            // VALIDASI PERIOD
            // =======================
            if (!period) {
                $periodInput.addClass('is-invalid');
                $periodValidation.text('Period is required.');
                $periodInput.focus();
                return;
            }

            // =======================
            // LOCK BUTTON
            // =======================
            $btn.prop('disabled', true).text('Validating...');

            // =======================
            // RESET TIMER & STATE
            // =======================
            stopLoader();
            state.elapsedSeconds = 0;
            localStorage.removeItem('elapsedSeconds');

            // =======================
            // RESET RESULT UI
            // =======================
            $('#validation-result-section').addClass('d-none');
            $('#tblValidationData tbody').remove();

            state.allRecords = [];

            $('#rbAll').prop('checked', true);
            $('#rbValid, #rbInvalid').prop('checked', false);

            // =======================
            // START LOADER
            // =======================
            startLoader();

            try {

                // =======================
                // CALL API
                // =======================
                const res = await API.ValidateData(state.uploadedFile, period);

                if (!res) {
                    throw new Error('Invalid server response.');
                }

                if (res.data.status === 'emptyBody') {
                    stopLoader();

                    Swal.fire({
                        icon: 'warning',
                        title: 'No Data',
                        text: res.message || 'Data upload is empty. Please upload a file that contains data'
                    });

                    return;
                }

                // =======================
                // INVALID HEADER CHECK
                // =======================
                if (res.data.status === 'invalidHeader') {

                    stopLoader();

                    Swal.fire({
                        icon: 'error',
                        title: 'Invalid Excel Header',
                        text: res.data.headerErrorMessage ||
                            'Excel header is not valid. Required columns missing.'
                    });

                    return;
                }

                // =======================
                // SAVE PROCESS ID
                // =======================
                state.processId = res.data.referenceId;

                if (!state.processId) {
                    throw new Error('Process ID not returned from server.');
                }

                localStorage.setItem('processId', state.processId);

                // =======================
                // START REALTIME TRACKING
                // =======================
                joinBatchRoom(state.processId);
                startPolling(state.processId);
                
            } catch (err) {
                
                stopLoader();

                console.error('Validation Error:', err);

                Swal.fire({
                    icon: 'error',
                    title: 'Validation Failed',
                    text: err.message || 'Failed to start validation.'
                });

            } finally {

                // =======================
                // UNLOCK BUTTON
                // =======================
                $btn.prop('disabled', false).text('Validate');

            }

        });

        $(document).on('click', '.btnDelete', function () {
            
            const soNumber = $(this).data('soNumber');

            console.log("Delete:", soNumber);

            // contoh hapus dari state
            state.allRecords = state.allRecords.filter(x => x.soNumber !== soNumber);

            populateValidationTable(state.allRecords);

        });

        $(document).on('click', '#btnSubmitValid', async function () {

            const period = $('#Period').val();

            if (!period) {
                Swal.fire('Validation', 'Period wajib dipilih', 'warning');
                return;
            }

            const validRecords = state.allRecords
                .filter(x => x.validationStatus === "Valid");

            if (!validRecords.length) {
                Swal.fire('No valid data', 'Tidak ada data valid untuk disubmit', 'warning');
                return;
            }

            // ⭐ masukkan period di setiap record
            const payload = validRecords.map(x => ({
                soNumber: x.soNumber,
                remarkAdjustment: x.remarkAdjustment,
                amountAdjustment: x.amountAdjustment,
                generateType: x.generateType,
                adjustmentOthers: x.adjustmentOthers,
                period: period
            }));

            try {

                Swal.fire({
                    title: 'Submitting...',
                    allowOutsideClick: false,
                    didOpen: () => Swal.showLoading()
                });
                
                const res = await API.SubmitValid(payload); // kirim ARRAY langsung

                Swal.close();

                Swal.fire('Success', 'Data berhasil disimpan', 'success')
                    .then(() => {
                        window.location.reload();
                    });
            } catch (err) {

                Swal.close();

                Swal.fire('Error', err.message, 'error');

                console.error(err);
            }

        });


        $(document).on('click', '#btnCancelValidate', async function () {
            location.reload();
        });


        $(document).on('click', '#btnReset', async function () {
            state.uploadedFile = null;
            state.allRecords = [];
            state.processId = null;
            localStorage.removeItem('processId');

            el.fileInputDisplay.val('');
            resetUploadModal();
            location.reload();
            //$('#validation-result-section').addClass('d-none');
            //$('#rbAll').prop('checked', true);
            //$('#tblValidationData tbody').remove();
            //$('#btnSubmitUpload').prop('disabled', false);
        });
    },
    UploadDocument2: function () {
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
            $('#btnValidate').hide();
        } else {
            // UPLOAD → hanya muncul kalau sudah ada file
            $('#btnValidate').toggle(hasFile);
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
    }
}

var API = {
    ValidateData: async function (file) {
        const formData = new FormData();
        formData.append('file', file);

        try {
            const response = await apiCall(
                "RecTsel",
                "/ReconcileInput/CorrectiveDataRequest/Validate",
                "POST",
                formData
            );
            
            return response; // ⬅️ JANGAN throw di sini kalau 
        } catch (error) {
            
            throw error; // ⬅️ hanya throw kalau benar-benar error
        }
    },

    async SubmitValid(payload) {
        
        return apiCall("RecTsel", "/ReconcileInput/CorrectiveDataRequest/SubmitValid", "POST", payload);
    },

    //SubmitValid: async function (validRecords) {
    //    try {
    //        const response = await apiCall("RecTsel", "/ReconcileInput/CorrectiveDataRequest/SubmitValid/Create", "POST", validRecords);
    //        return response;
    //    } catch (error) {
    //        console.error(error);
    //        throw error;
    //    }
    //},

    async getProgress(processId) {

        return apiCall("RecTsel", `/ReconcileInput/CorrectiveDataRequest/Progress/${processId}`, "GET");
    },
}

var Helper = {
    JSONToFormData: function (validRecords) {
        let formData = new FormData();
        
        validRecords.forEach(record => {
            formData.append('soNumber', record.soNumber);
        });
        
        return formData;
    }
}

function toDecimal(val) {
    if (val === "" || val === null || val === undefined)
        return null;
    return Number(val);
}
function joinBatchRoom(processId) {
    const groupName = `batch-${processId}-${CURRENT_USER_ID}`;

    state.hubs.forEach(hub => {
        if (hub.state === signalR.HubConnectionState.Connected) {
            hub.invoke("JoinGroup", groupName)
                .catch(err => console.error("JoinGroup failed:", err));
        } else {
            console.warn("Hub not connected yet, skipping JoinGroup for now");
        }
    });
}
function startPolling(processId) {
    //state.redisPollInterval = setInterval(() => { pollProgressFromServer(processId)stopPolling; }, 5000);
    if (state.redisPollInterval) return; // sudah jalan

    state.isPolling = true;

    state.redisPollInterval = setInterval(() => {
        pollProgressFromServer(processId);
    }, 5000);
}
function stopPolling() {
    //state.isPolling = false;
    //clearInterval(state.redisPollInterval);

    if (state.redisPollInterval) {
        clearInterval(state.redisPollInterval);
        state.redisPollInterval = null;
    }

    state.isPolling = false;
}
function stopLoader() {
    clearInterval(state.timerInterval);
    clearInterval(state.redisPollInterval);
    el.loadingSection.addClass('d-none');
    localStorage.removeItem('elapsedSeconds');
}
function startLoader() {
    // Ambil dari localStorage kalau ada
    state.elapsedSeconds = parseInt(localStorage.getItem('elapsedSeconds') || '0');

    el.progressBar.css('width', '0%');
    el.progressMessage.text('Initializing...');
    el.timer.text(formatTime(state.elapsedSeconds));
    el.loadingSection.removeClass('d-none');

    state.timerInterval = setInterval(() => {
        state.elapsedSeconds++;
        localStorage.setItem('elapsedSeconds', state.elapsedSeconds);
        el.timer.text(formatTime(state.elapsedSeconds));
    }, 1000);
}
function formatTime(seconds) {
    const minutes = String(Math.floor(seconds / 60)).padStart(2, '0');
    const secs = String(seconds % 60).padStart(2, '0');
    return `${minutes}:${secs}`;
}
function pollProgressFromServer(processId) {
    if (!processId) return;

    API.getProgress(processId)
        .then(res => { if (res && res.data) updateProgressUI(res.data); })
        .catch(err => {
            if (err && err.response && err.response.status === 404) {
                console.warn('Process not found, stopping polling:', processId);
                if (state.redisPollInterval) { clearInterval(state.redisPollInterval); state.redisPollInterval = null; }
                el.loadingSection.addClass('d-none');
                stopPolling();   // 🔴 WAJIB
                localStorage.removeItem('processId');
                state.processId = null;
                Swal.fire('Info', 'Previous process no longer exists.', 'info');
            } else { console.error("Polling failed:", err); }
        });
}
function updateProgressUI(payload) {
    if (!payload || payload.userId !== CURRENT_USER_ID || payload.processId !== state.processId) return;

    if (payload.percent != null) el.progressBar.css('width', payload.percent + '%');
    if (payload.message) el.progressMessage.text(payload.message);
    if (["Completed", "Failed", "Canceled"].includes(payload.status)) {
        if (state.timerInterval) { clearInterval(state.timerInterval); state.timerInterval = null; }
        if (state.redisPollInterval) { clearInterval(state.redisPollInterval); state.redisPollInterval = null; }

        el.loadingSection.addClass('d-none');
        localStorage.removeItem('processId');
        state.processId = null;

        if (payload.status === "Completed") {
            $('#validation-result-section').removeClass('d-none');
            state.allRecords = payload.records || [];
            $('#rbAll').prop('checked', true);
            console.log('before populate table')
            populateValidationTable(state.allRecords);

            Swal.fire('Success', payload.message || 'Validation complete', 'success');
        } else if (payload.status === "Failed") {
            
            Swal.fire('Error', payload.message || 'Validation failed', 'error');
        } else if (payload.status === "Canceled") {
            Swal.fire('Cancelled', payload.message || 'Validation cancelled', 'info');
        }
    }
}

let validationTable = null;
function populateValidationTable(records) {
    //w
    //if ($.fn.DataTable.isDataTable('#tblValidationData')) {
    //    //validationTable.clear().destroy();
    //    $('#tblValidationData').DataTable().clear().destroy();
    //    
    //}
    debugger;
    console.log('record table', records);
    console.log(Array.isArray(records));

    if ($.fn.DataTable.isDataTable('#tblValidationData')) {

        validationTable.clear();
        validationTable.rows.add(records);
        validationTable.draw();

    } else {

        validationTable = $('#tblValidationData').DataTable({
            data: records,
            pageLength: 10,
            lengthMenu: [10, 25, 50, 100],
            searching: true,
            ordering: false,
            info: true,
            autoWidth: false,
            deferRender: false, // sementara false dulu
            destroy: true,
            columns: [
                {
                    data: null,
                    className: 'text-center',
                    orderable: false,
                    render: function (data, type, row) {
                        return `
                        <button class="btn btn-sm btn-danger btnDelete"
                            data-so-number="${row.soNumber}">
                            <i class="fa fa-trash"></i>
                        </button>
                    `;
                    }

                },
                {
                    data: null,
                    className: 'text-center',
                    render: function (data) {

                        console.log("ROW:", data);

                        const isValid = data.validationStatus === 'Valid';
                        const adjustmentOthers = (data.adjustmentOthers || '').toLowerCase();
                        const message = data.message || '';
                        const soNumber = data.soNumber || '';

                        // ===============================
                        // ⚠️ VALID tapi Dismantle → WARNING (kuning)
                        // ===============================
                        if (isValid && adjustmentOthers === 'dismantle') {
                            return `
                <button class="btn btn-warning btn-xs btn-show-warning"
                    data-message="${escapeHtml(message)}"
                    data-invoice="${escapeHtml(soNumber)}">
                    Valid
                </button>
            `;
                        }

                        // ===============================
                        // ✅ VALID normal → HIJAU
                        // ===============================
                        if (isValid) {
                            return `
                <button class="btn btn-success btn-xs" disabled>
                    Valid
                </button>
            `;
                        }

                        // ===============================
                        // ❌ INVALID → MERAH
                        // ===============================
                        return `
            <button class="btn btn-danger btn-xs btn-show-error"
                data-message="${escapeHtml(message)}"
                data-invoice="${escapeHtml(soNumber)}">
                Invalid
            </button>
        `;
                    }
                },
                { data: 'soNumber', className: 'text-center' },
                { data: 'siteID', className: 'text-center' },
                { data: 'siteName', className: 'text-center' },
                { data: 'remarkAdjustment', className: 'text-center' },
                {
                    data: "amountAdjustment",
                    className: "text-end",
                    render: function (d) {

                        if (d === null || d === undefined) {
                            return "";
                        }

                        return d.toLocaleString("id-ID", { minimumFractionDigits: 2 });
                    }
                },
                { data: 'generateType', className: 'text-center' },
                { data: 'adjustmentOthers', className: 'text-center' }
            ]
        });

    }

}
function escapeHtml(text) {

    if (text === null || text === undefined)
        return '';

    return text.toString()
        .replace(/&/g, "&amp;")
        .replace(/</g, "&lt;")
        .replace(/>/g, "&gt;")
        .replace(/"/g, "&quot;")
        .replace(/'/g, "&#039;");
}

function resetUploadModal() {
    el.fileInputHidden.val('');
    $('#fileInfo').hide();
    $('#uploadArea').show();
    $('.upload-content').show();
    $('#btnSubmitUpload').prop('disabled', true);
}