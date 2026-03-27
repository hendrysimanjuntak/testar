$(function () {
    /* =======================
     * STATE & CONFIG
     * ======================= */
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

    const fileConfig = {
        allowedExtensions: ['xls', 'xlsx'],
        maxSize: 2 * 1024 * 1024
    };

    const el = {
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

    if (state.processId && !state.hasResumed) {
        state.hasResumed = true;
        el.loadingSection.removeClass('d-none');
        startLoader();

        setTimeout(() => {
            if (!state.signalRActive) startPolling(state.processId);
        }, 2000);
    }

    /* =======================
     * API
     * ======================= */
    const API = {
        async validateReceiptExcel(file) {
            const formData = new FormData();
            formData.append('file', file);
            return apiCall("ARR", "/ReceiptDateFromCustomer/ReceiptDateFromCustomerRequest/Validate", "POST", formData);
        },
        async cancelValidation(processId) {
            return apiCall("ARR", `/ReceiptDateFromCustomer/ReceiptDateFromCustomerRequest/Cancel?referenceId=${processId}`, "POST", { referenceId: processId });
        },
        async getProgress(processId) {
            return apiCall("ARR", `/ReceiptDateFromCustomer/ReceiptDateFromCustomerRequest/Progress/${processId}`, "GET");
        },
        async testAPI() {
            return apiCall("ARR", "/ReceiptDateFromCustomer/ReceiptDateFromCustomerRequest/Debug/Start", "POST");
        },
        async submitValidInvoices(payload) {
            return apiCall("ARR","/ReceiptDateFromCustomer/ReceiptDateFromCustomerRequest/SubmitValid","POST",payload);
        },
        async ackProgress(processId) {
            return apiCall(
                "ARR",
                `/ReceiptDateFromCustomer/ReceiptDateFromCustomerRequest/${processId}/ack`,
                "POST"
            );
        }


    };

    /* =======================
     * FILE HANDLING
     * ======================= */
    function handleSelectedFile(file) {
        const validation = validateFile(file);
        if (!validation.isValid) {
            Swal.fire('Invalid File', validation.message, 'error');
            return;
        }
        state.uploadedFile = file;
        showFileInfo(file);
    }

    function validateFile(file) {
        const ext = file.name.split('.').pop().toLowerCase();
        if (!fileConfig.allowedExtensions.includes(ext)) return { isValid: false, message: 'Only XLS or XLSX files are allowed.' };
        if (file.size > fileConfig.maxSize) return { isValid: false, message: 'File size must not exceed 2 MB.' };
        return { isValid: true };
    }

    function validateExcel(file) {
        const ext = file.name.split('.').pop().toLowerCase();

        if (!fileConfig.allowedExtensions.includes(ext)) {
            return { isValid: false, message: 'Only XLS or XLSX files are allowed.' };
        }

        if (file.size > fileConfig.maxSize) {
            return { isValid: false, message: 'File size must not exceed 2 MB.' };
        }

        return { isValid: true };
    }

    /* =======================
     * UI HANDLER
     * ======================= */
    function showFileInfo(file) {
        $('#fileName').text(file.name);
        $('#fileSize').text(`(${(file.size / 1024 / 1024).toFixed(2)} MB)`);
        $('#uploadArea').hide();
        $('#fileInfo').show();
        $('#btnSubmitUpload').prop('disabled', false);
    }

    function resetUploadModal() {
        el.fileInputHidden.val('');
        $('#fileInfo').hide();
        $('#uploadArea').show();
        $('.upload-content').show();
        $('#btnSubmitUpload').prop('disabled', true);
    }

    /* =======================
     * MODAL EVENTS
     * ======================= */
    el.fileInputDisplay.on('click', () => {
        el.modal.modal('show');
        if (state.uploadedFile) showFileInfo(state.uploadedFile);
    });
    $('#chooseFileLink').on('click', e => { e.preventDefault(); el.fileInputHidden.trigger('click'); });
    el.fileInputHidden.on('change', function () { const file = this.files[0]; if (file) handleSelectedFile(file); });
    $('#removeFile').on('click', () => { state.uploadedFile = null; el.fileInputDisplay.val(''); resetUploadModal(); });
    el.modal.on('hidden.bs.modal', () => { if (!state.uploadedFile) resetUploadModal(); });
    $('#btnSubmitUpload').on('click', () => { if (!state.uploadedFile) return; el.fileInputDisplay.val(state.uploadedFile.name).parsley().validate(); el.modal.modal('hide'); });
    $('#btnDownloadTemplate').on('click', () => { window.open('/Finance/ARR/ReceiptDateFromCustomer/DownloadTemplate', '_blank'); });

    /* =======================
     * FILTER LOGIC
     * ======================= */
    $('input[name="receiptStatus"]').on('change', function () {
        const selectedStatus = $(this).val(); 

        if (selectedStatus === 'All') {
            populateValidationTable(state.allRecords);
        } else {
            const filtered = state.allRecords.filter(r => r.validationStatus === selectedStatus);
            populateValidationTable(filtered);
        }
    });

    // =======================
    // DRAG & DROP
    // =======================
    el.uploadArea.addEventListener('dragover', e => {
        e.preventDefault();
        el.uploadArea.classList.add('drag-over'); 
    });

    el.uploadArea.addEventListener('dragleave', e => {
        el.uploadArea.classList.remove('drag-over');
    });

    el.uploadArea.addEventListener('drop', e => {
        e.preventDefault();
        el.uploadArea.classList.remove('drag-over');
        const file = e.dataTransfer.files[0];
        if (file) handleSelectedFile(file);
    });

    $('#btnReset').on('click', function () {
        state.uploadedFile = null;
        state.allRecords = [];
        state.processId = null;
        localStorage.removeItem('processId');

        el.fileInputDisplay.val('');
        resetUploadModal();

        $('#validation-result-section').addClass('d-none');
        $('#rbAll').prop('checked', true);
        $('#tblValidationData tbody').remove();
    });

    $('#btnSubmitValid').on('click', async function () {

        const validRecords = state.allRecords.filter(r => r.validationStatus === 'Valid');

        if (!validRecords.length) {
            Swal.fire({
                icon: 'warning',
                title: 'No Valid Data',
                text: 'There is no valid invoice to submit.'
            });
            return;
        }

        const payload = validRecords.map(r => ({
            invoiceNumber: r.invoiceNumber,
            receiptDateFromCustomer: r.receiptDateFromCustomer
        }));

        const confirm = await Swal.fire({
            title: "Submit Valid Data Only",
            text: "Invalid data will not be included in this submission. Do you want to continue without them?",
            icon: "warning",
            showCancelButton: true,
            cancelButtonText: "Cancel",
            confirmButtonText: "Yes",
            buttonsStyling: false,
            customClass: {
                cancelButton: "btn btn-light swal-cancel-gap",
                confirmButton: "btn btn-primary"
            }
        });

        if (!confirm.isConfirmed) return;

        try {
            Swal.fire({
                title: 'Submitting...',
                text: 'Please wait',
                allowOutsideClick: false,
                didOpen: () => Swal.showLoading()
            });

            const res = await API.submitValidInvoices({
                referenceId: state.processId,
                invoices: payload
            });

            Swal.fire({
                icon: 'success',
                title: 'Submitted Successfully',
                text: `(${payload.length}) Receipt Date from Customer successfully submitted`,
                confirmButtonText: "OK"
            }).then((result) => {
                if (result.isConfirmed) {
                    window.location.href = '/Finance/ARR/ReceiptDateFromCustomer';
                }
            });


            $('#btnSubmitValid').prop('disabled', true);

        } catch (err) {
            Swal.fire(
                'Error',
                err?.message || 'Failed to submit valid invoices',
                'error'
            );
        }
    });


    /* =======================
     * VALIDATE BACKEND (API)
     * ======================= */
    $('#btnValidate').on('click', async function () {
        if (!state.uploadedFile) {
            Swal.fire('File Required', 'Please upload Excel file first.', 'warning');
            return;
        }

        // =======================
        // RESET TIMER DAN STATE
        // =======================
        stopLoader();                
        state.elapsedSeconds = 0;     
        localStorage.removeItem('elapsedSeconds');

        // =======================
        // HIDE SECTION DAN RESET TABEL
        // =======================
        $('#validation-result-section').addClass('d-none');      
        $('#tblValidationData tbody').remove();                  
        state.allRecords = [];
        $('#rbAll').prop('checked', true);                   
        $('#rbValid, #rbInvalid').prop('checked', false);

        // =======================
        // START VALIDATION
        // =======================
        startLoader(); 
        try {
            const res = await API.validateReceiptExcel(state.uploadedFile);

            if (res.data && res.data.status === 'invalidHeader') {
                stopLoader(); 
                Swal.fire({
                    icon: 'error',
                    title: 'Invalid Excel Header',
                    text: res.data.headerErrorMessage || 'Excel header is not valid. Required columns missing.'
                });
                return; 
            }

            state.processId = res.data.referenceId;
            localStorage.setItem('processId', state.processId);
            joinBatchRoom(state.processId);
            startPolling(state.processId);


        } catch (err) {
            stopLoader();
            Swal.fire('Error', err.message || 'Failed to start validation', 'error');
        }
    });

    $('#btnBack').on('click', function () {
        window.location.href = "/Finance/ARR/ReceiptDateFromCustomer";
    });
    /* =======================
     * CANCEL BUTTON
     * ======================= */
    el.btnCancel.on('click', function () {
        if (!state.processId) return;
        API.cancelValidation(state.processId)
            .then(() => {
                stopLoader(); 
                Swal.fire('Cancelled', 'Validation process cancelled', 'info');
                localStorage.removeItem('processId');
            })
            .catch(() => { Swal.fire('Error', 'Failed to cancel validation', 'error'); });
    });

    /* =======================
     * POPULATE TABLE
     * ======================= */
    let validationTable = null;
    function populateValidationTable(records) {
        if ($.fn.DataTable.isDataTable('#tblValidationData')) {
            validationTable.clear().destroy();
        }

        validationTable = $('#tblValidationData').DataTable({
            data: records || [],
            pageLength: 10,
            lengthMenu: [10, 25, 50, 100],
            searching: true,
            ordering: false,
            info: true,
            autoWidth: false,
            deferRender: true, 
            columns: [
                {
                    data: null,
                    className: 'text-center',
                    render: function (data) {
                        const isValid = data.validationStatus === 'Valid';
                        if (isValid) {
                            return `<button class="btn btn-success btn-xs" disabled>Valid</button>`;
                        }
                        return `<button class="btn btn-danger btn-xs btn-show-error"
                        data-message="${escapeHtml(data.message)}"
                        data-invoice="${escapeHtml(data.invoiceNumber)}">
                        Invalid
                    </button>`;
                    }
                },
                {
                    data: 'invoiceNumber',
                    className: 'text-center',
                    defaultContent: ''
                },
                {
                    data: 'receiptDateFromCustomer',
                    className: 'text-center',
                    defaultContent: ''
                }
            ],
            drawCallback: function () {
                attachInvalidButtonEvents();
            },
            language: {
                emptyTable: "No data available"
            }
        });
    }

    function escapeHtml(text) {
        if (!text) return '';
        const map = {
            '&': '&amp;',
            '<': '&lt;',
            '>': '&gt;',
            '"': '&quot;',
            "'": '&#039;'
        };
        return text.replace(/[&<>"']/g, m => map[m]);
    }

    function attachInvalidButtonEvents() {
        $('.btn-show-error').off('click').on('click', function () {
            const message = $(this).data('message');
            $('#errorMessageContent').text(message);
            $('#errorModal').modal('show');
        });

        $('#btnCopyError').off('click').on('click', function () {
            const textToCopy = $('#errorMessageContent').text().trim();
            const $statusText = $('#copyStatusText');

            if (textToCopy) {
                navigator.clipboard.writeText(textToCopy).then(() => {
                    $statusText.text('Copied!');
                    setTimeout(() => {
                        $statusText.text('Copy');
                    }, 2000);
                });
            }
        });
    }

    /* =======================
     * SIGNALR & PROGRESS
     * ======================= */
    const toastChannel = new BroadcastChannel("progress-toast-channel");

    function updateProgressUI(payload) {
        if (!payload || payload.userId !== CURRENT_USER_ID || payload.processId !== state.processId) return;

        if (payload.percent != null) el.progressBar.css('width', payload.percent + '%');
        if (payload.message) el.progressMessage.text(payload.message);

        if (["Completed", "Failed", "Canceled"].includes(payload.status)) {

            const finishedProcessId = state.processId;

            if (state.timerInterval) { clearInterval(state.timerInterval); state.timerInterval = null; }
            if (state.redisPollInterval) { clearInterval(state.redisPollInterval); state.redisPollInterval = null; }

            el.loadingSection.addClass('d-none');
            localStorage.removeItem('processId');
            state.processId = null;

            if (payload.status === "Completed") {
                $('#validation-result-section').removeClass('d-none');
                state.allRecords = payload.records || [];
                $('#rbAll').prop('checked', true);
                populateValidationTable(state.allRecords);

                Swal.fire('Success', payload.message || 'Validation complete', 'success');

                if (finishedProcessId) {
                    console.log('ACK');
                    API.ackProgress(finishedProcessId)
                        .catch(err => console.warn("ACK failed:", err));
                }
            }
            else if (payload.status === "Failed") {
                Swal.fire('Error', payload.message || 'Validation failed', 'error');
            }
            else if (payload.status === "Canceled") {
                Swal.fire('Cancelled', payload.message || 'Validation cancelled', 'info');
            }
        }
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

    function stopPolling() {
        state.isPolling = false;
        clearInterval(state.redisPollInterval);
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
                    localStorage.removeItem('processId'); 
                    state.processId = null;
                    Swal.fire('Info', 'Previous process no longer exists.', 'info');
                } else { console.error("Polling failed:", err); }
            });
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

    function stopLoader() {
        clearInterval(state.timerInterval);
        clearInterval(state.redisPollInterval);
        el.loadingSection.addClass('d-none');
        localStorage.removeItem('elapsedSeconds'); 
    }


    function startPolling(processId) {
        state.redisPollInterval = setInterval(() => { pollProgressFromServer(processId); }, 5000);
    }

    /* =======================
     * SIGNALR CONNECTION
     * ======================= */
    hubUrls.forEach(url => {
        const hub = new signalR.HubConnectionBuilder()
            .withUrl(`${url}?userId=${CURRENT_USER_ID}`)
            .withAutomaticReconnect()
            .build();

        hub.on("Notify", payload => {
            state.signalRActive = true;
            stopPolling();              
            updateProgressUI(payload);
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

    // Sinkronisasi antar tab menggunakan localStorage
    window.addEventListener('storage', (e) => {
        if (e.key === 'processId') {
            state.processId = e.newValue;
            if (state.processId) {
                el.loadingSection.removeClass('d-none');
                startLoader();
                startPolling(state.processId);
            } else {
                stopLoader();
            }
        }
    });

    toastChannel.onmessage = event => updateProgressUI(event.data);
});
