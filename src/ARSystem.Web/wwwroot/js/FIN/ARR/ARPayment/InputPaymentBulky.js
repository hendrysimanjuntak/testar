const InputPaymentBulkyModule = (() => {
    // ========================================
    // STATE
    // ========================================
    const state = {
        uploadedFile: null,
        processId: localStorage.getItem('bulkyProcessId') || null,
        modalInstance: null,
        hubs: [],
        signalRActive: false,
        isPolling: false,
        pollInterval: null,
        elapsedSeconds: parseInt(localStorage.getItem('bulkyElapsedSeconds') || '0'),
        allRecords: [],
        hasResumed: false,
        ackSent: false,
        isInitialized: false
    };

    // ========================================
    // SELECTORS & CONFIG
    // ========================================
    const SELECTORS = {
        section: '#bulky-section',
        loadingSection: '#bulky-loading-section',
        resultSection: '#bulky-result-section',

        txtFile: '#txtBulkyFile',
        fileInput: '#fiBulkyFile',
        fiUploadData: '#fiUploadData',

        modal: '#modalBulkyUpload',
        uploadArea: '#bulkyUploadArea',
        fileInfo: '#bulkyFileInfo',
        fileName: '#bulkyFileName',

        btnChooseFile: '#btnChooseBulkyFile',
        btnRemoveFile: '#btnRemoveBulkyFile',
        btnSubmitFile: '#btnSubmitBulkyFile',
        btnSubmitBulky: '#btnSubmitBulky',
        btnValidate: '#btnValidateBulky',
        btnSelectFile: '#btnSelectFile',
        btnDownloadTemplate: '#btnDownloadTemplate',
        btnCancel: '#btnCancelLoading',

        progressBar: '#bulkyProgressBar',
        progressMessage: '#bulkyProgressMessage',
        loadingTimer: '#loadingTimer',

        table: '#tblBulkyResult',
        txtRemarksBulky: '#txtRemarksBulky'
    };

    const STORAGE = {
        processId: 'bulkyProcessId',
        records: pid => `bulkyRecords-${pid}`,
        progress: pid => `bulkyProgress-${pid}`,
        elapsedSeconds: 'bulkyElapsedSeconds',
        fileName: 'bulkyFileName',
        isProcessing: 'bulkyIsProcessing'
    };

    const CONFIG = {
        allowedExtensions: ['xls', 'xlsx'],
        maxFileSize: 2 * 1024 * 1024,
        pollingInterval: 3000, 
        maxLocalStorageSize: 2 * 1024 * 1024
    };

    const API_ENDPOINTS = {
        validateBulky: '/ARPayment/ValidationBulky/Validate',
        getProgress: '/ARPayment/ValidationBulky/Progress',
        cancelValidation: '/ARPayment/ValidationBulky/Cancel',
        ackValidation: '/ARPayment/ValidationBulky/Ack',
        downloadTemplate: '/Finance/ARR/ARPayment/DownloadTemplate',
        submitBulky: '/ARPayment/ARPaymentRequest/SubmitBulky'
    };

    // ========================================
    // STORAGE HELPERS 
    // ========================================
    const StorageHelpers = {
        safeSetItem: (key, data) => {
            try {
                const str = typeof data === 'string' ? data : JSON.stringify(data);
                if (str.length > CONFIG.maxLocalStorageSize) {
                    console.warn(`[Storage] Data too large for localStorage: ${key}`);
                    return false;
                }
                localStorage.setItem(key, str);
                return true;
            } catch (e) {
                console.error(`[Storage Error] ${key}:`, e);
                if (e.name === 'QuotaExceededError') {
                    StorageHelpers.cleanupOldRecords();
                }
                return false;
            }
        },

        safeGetItem: (key, defaultValue = null) => {
            try {
                const item = localStorage.getItem(key);
                return item ? JSON.parse(item) : defaultValue;
            } catch (e) {
                console.error(`[Storage Parse Error] ${key}:`, e);
                return defaultValue;
            }
        },

        safeRemoveItem: (key) => {
            try {
                localStorage.removeItem(key);
            } catch (e) {
                console.error(`[Storage Remove Error] ${key}:`, e);
            }
        },

        cleanupOldRecords: () => {
            try {
                const currentPid = state.processId;
                Object.keys(localStorage).forEach(key => {
                    if (key.startsWith('bulkyRecords-') && key !== `bulkyRecords-${currentPid}`) {
                        StorageHelpers.safeRemoveItem(key);
                    }
                    if (key.startsWith('bulkyProgress-') && key !== `bulkyProgress-${currentPid}`) {
                        StorageHelpers.safeRemoveItem(key);
                    }
                });
            } catch (e) {
                console.error('[Storage Cleanup Error]:', e);
            }
        }
    };

    const getActiveBulkyRecordsKey = () => {
        return Object.keys(localStorage)
            .find(k => k.startsWith('bulkyRecords-')) || null;
    };

    const FinalCleanup = {
        complete(pid) {
            console.log('[FinalCleanup] Cleaning processing state, pid =', pid);

            [
                STORAGE.processId,
                STORAGE.isProcessing,
                STORAGE.elapsedSeconds
            ].forEach(key => {
                localStorage.removeItem(key);
            });

            if (pid) {
                const progressKey = STORAGE.progress(pid);
                localStorage.removeItem(progressKey);
            }

            console.log('[FinalCleanup] Records preserved in localStorage');
        }
    };

    // ========================================
    // API 
    // ========================================
    const API = {
        validateBulky: async (file) => {
            try {
                const formData = new FormData();
                formData.append('file', file);
                return await apiCall('ARR', API_ENDPOINTS.validateBulky, 'POST', formData);
            } catch (error) {
                console.error('[API Error] validateBulky:', error);
                throw error;
            }
        },

        getProgress: async (processId) => {
            try {
                return await apiCall(
                    'ARR',
                    `${API_ENDPOINTS.getProgress}/${processId}`,
                    'GET'
                );
            } catch (error) {
                if (error?.response?.status === 404) {
                    console.warn('[Progress] ReferenceId expired:', processId);
                    return { expired: true };
                }
                console.error('[API Error] getProgress:', error);
                throw error;
            }
        },

        cancelValidation: async (processId) => {
            try {
                return await apiCall('ARR', `${API_ENDPOINTS.cancelValidation}/${processId}`, 'POST');
            } catch (error) {
                console.error('[API Error] cancelValidation:', error);
                throw error;
            }
        },

        ackValidation: async (processId) => {
            try {
                return await apiCall('ARR', `${API_ENDPOINTS.ackValidation}/${processId}`, 'POST');
            } catch (error) {
                console.error('[API Error] ackValidation:', error);
                return null;
            }
        },

        submitBulky: async (payload) => {
            try {
                return await apiCall(
                    'ARR',
                    API_ENDPOINTS.submitBulky,
                    'POST',
                    payload
                );
            } catch (error) {
                console.error('[API Error] submitBulky:', error);
                throw error;
            }
        }
    };

    // ========================================
    // UI HELPERS 
    // ========================================
    const UIHelpers = {
        moveModalToBody: (modalSelector) => {
            try {
                const $modal = $(modalSelector);
                if ($modal.length && !$modal.parent().is('body')) {
                    $('body').append($modal);
                }
            } catch (e) {
                console.error('[UI Error] moveModalToBody:', e);
            }
        },

        showFileInfo: (file) => {
            try {
                $(SELECTORS.fileName).text(file.name);
                $(SELECTORS.fileInfo).removeClass('d-none');
                $(SELECTORS.uploadArea).addClass('d-none');
                $(SELECTORS.btnSubmitFile).prop('disabled', false);
            } catch (e) {
                console.error('[UI Error] showFileInfo:', e);
            }
        },

        resetFileInfo: () => {
            try {
                $(SELECTORS.fileInfo).addClass('d-none');
                $(SELECTORS.uploadArea).removeClass('d-none');
                $(SELECTORS.btnSubmitFile).prop('disabled', true);
            } catch (e) {
                console.error('[UI Error] resetFileInfo:', e);
            }
        },

        restoreFileDisplay: () => {
            const fileName = localStorage.getItem(STORAGE.fileName);
            if (fileName) {
                console.log('[UI] Restoring file display:', fileName);
                $(SELECTORS.txtFile).val(fileName);
                $(SELECTORS.fiUploadData).val(fileName);
            }
        }
    };

    // ========================================
    // VALIDATION, FILE, DRAG-DROP, MODAL, FILTER, DOWNLOAD
    // (tetap sama seperti kode Anda)
    // ========================================
    const ValidationHelpers = {
        validateFile: (file) => {
            if (!file) {
                Swal.fire('Error', 'No file selected', 'error');
                return false;
            }

            const ext = file.name.split('.').pop().toLowerCase();
            if (!CONFIG.allowedExtensions.includes(ext)) {
                Swal.fire('Invalid File', 'Only XLS/XLSX files are allowed', 'error');
                return false;
            }

            if (file.size > CONFIG.maxFileSize) {
                const maxSizeMB = CONFIG.maxFileSize / (1024 * 1024);
                Swal.fire('Invalid File', `Maximum file size is ${maxSizeMB} MB`, 'error');
                return false;
            }

            return true;
        }
    };

    const FileOperations = {
        handleFileSelected: (file) => {
            if (!file || !ValidationHelpers.validateFile(file)) return;
            state.uploadedFile = file;
            UIHelpers.showFileInfo(file);
        },

        resetFile: () => {
            state.uploadedFile = null;
            $(SELECTORS.fileInput).val('');
            $(SELECTORS.txtFile).val('');
            $(SELECTORS.fiUploadData).val('');
            UIHelpers.resetFileInfo();
            StorageHelpers.safeRemoveItem(STORAGE.fileName);
        },

        submitFile: () => {
            if (!state.uploadedFile) {
                Swal.fire('Warning', 'Please select a file first', 'warning');
                return;
            }

            const fileName = state.uploadedFile.name;
            StorageHelpers.safeSetItem(STORAGE.fileName, fileName);

            $(SELECTORS.fiUploadData).val(fileName);
            $(SELECTORS.txtFile).val(fileName);

            if (state.modalInstance) {
                state.modalInstance.hide();
            }
        }
    };

    const DragDropOperations = {
        initDragAndDrop: () => {
            const $area = $(SELECTORS.uploadArea);
            if (!$area.length) return;

            $area
                .on('dragover', e => {
                    e.preventDefault();
                    e.stopPropagation();
                    $area.addClass('drag-over');
                })
                .on('dragleave', e => {
                    e.preventDefault();
                    e.stopPropagation();
                    $area.removeClass('drag-over');
                })
                .on('drop', e => {
                    e.preventDefault();
                    e.stopPropagation();
                    $area.removeClass('drag-over');

                    const files = e.originalEvent.dataTransfer.files;
                    if (files && files.length) {
                        FileOperations.handleFileSelected(files[0]);
                    }
                });
        }
    };

    const ModalOperations = {
        openUploadModal: () => {
            const modalEl = document.querySelector(SELECTORS.modal);
            if (!modalEl) {
                console.error('[Modal] Element not found:', SELECTORS.modal);
                return;
            }

            try {
                state.modalInstance = bootstrap.Modal.getOrCreateInstance(modalEl, {
                    backdrop: 'static',
                    keyboard: false
                });

                state.modalInstance.show();
            } catch (e) {
                console.error('[Modal Error]:', e);
            }
        }
    };

    const FilterOperations = {
        applyRecordStatusFilter(status) {
            let filtered = state.allRecords;

            if (status === 'Valid') {
                filtered = filtered.filter(
                    r => r.validationStatus === 'Valid' || r.validationStatus === 'Warning'
                );
            } else if (status === 'Invalid') {
                filtered = filtered.filter(r => r.validationStatus === 'Invalid');
            }

            filtered.sort((a, b) => {
                if (a.validationStatus === b.validationStatus) return 0;
                if (a.validationStatus === 'Valid') return -1;
                return 1;
            });

            ResultOperations.renderTable(filtered);
        }
    };

    const DownloadOperations = {
        downloadTemplate: () => {
            try {
                window.open(API_ENDPOINTS.downloadTemplate, '_blank');
            } catch (e) {
                console.error('[Download Error]:', e);
                Swal.fire('Error', 'Failed to download template', 'error');
            }
        }
    };

    // ========================================
    // EVENT HANDLERS 
    // ========================================
    const EventHandlers = {
        chooseFile: e => {
            e.preventDefault();
            $(SELECTORS.fileInput).trigger('click');
        },

        fileInputChange: e => {
            const file = e.target.files?.[0];
            if (file) {
                FileOperations.handleFileSelected(file);
            }
        },

        removeFile: e => {
            e.preventDefault();
            FileOperations.resetFile();
        },

        submitFile: e => {
            e.preventDefault();
            FileOperations.submitFile();
        },

        validate: e => {
            e.preventDefault();
            ValidationOperations.validateBulkyPayment();
        },

        openModal: e => {
            e.preventDefault();
            ModalOperations.openUploadModal();
        },

        downloadTemplate: e => {
            e.preventDefault();
            DownloadOperations.downloadTemplate();
        },

        cancelValidation: async e => {
            e.preventDefault();

            if (!state.processId) {
                Swal.fire('Warning', 'No active process to cancel', 'warning');
                return;
            }

            try {
                const confirm = await Swal.fire({
                    title: 'Cancel Validation?',
                    text: 'Are you sure you want to cancel the validation process?',
                    icon: 'warning',
                    showCancelButton: true,
                    confirmButtonText: 'Yes',
                    cancelButtonText: 'No'
                });

                if (!confirm.isConfirmed) return;

                await API.cancelValidation(state.processId);
                ProgressOperations.stopTimer();
                ProgressOperations.stopFallback();
                ProgressOperations.disconnectSignalR();
                state.processId = null;
                state.elapsedSeconds = 0;
                state.ackSent = false;
                state.allRecords = [];
                [
                    STORAGE.processId,        // bulkyProcessId
                    STORAGE.elapsedSeconds,   // bulkyElapsedSeconds
                    STORAGE.isProcessing,     // bulkyIsProcessing
                    STORAGE.fileName          // bulkyFileName
                ].forEach(key => StorageHelpers.safeRemoveItem(key));
                LoadingOperations.hideLoading();
                ProgressOperations.stopFallback(); 

                state.processId = null;
                state.ackSent = false;
                StorageHelpers.safeRemoveItem(STORAGE.isProcessing);

                Swal.fire('Cancelled', 'Validation process has been cancelled', 'info');
            } catch (err) {
                console.error('[Cancel Error]:', err);
                Swal.fire('Error', err.message || 'Failed to cancel validation', 'error');
            }
        },

        submitBulky: async e => {
            e.preventDefault();

            const recordsKey = getActiveBulkyRecordsKey();

            if (!recordsKey) {
                Swal.fire('Warning', 'No records found to submit', 'warning');
                return;
            }

            const records = StorageHelpers.safeGetItem(recordsKey, []);

            console.log('submit record', records)

            if (!Array.isArray(records) || records.length === 0) {
                Swal.fire('Warning', 'No records available to submit', 'warning');
                return;
            }

            const validRecords = records.filter(r =>
                r.validationStatus === 'Valid' ||
                r.validationStatus === 'Warning'
            );

            if (validRecords.length === 0) {
                Swal.fire(
                    'Warning',
                    'There are no valid or warning records to submit',
                    'warning'
                );
                return;
            }

            const remarks = $(SELECTORS.txtRemarksBulky).val()?.trim() || '';

            const confirm = await Swal.fire({
                title: 'Submit Bulky Payment?',
                html: `
                    <div class="text-start">
                        <p>Total Records: <strong>${records.length}</strong></p>
                        <p>Submitting: <strong>${validRecords.length}</strong></p>
                        <p>Only Valid and Warning records will be submitted.</p>
                    </div>
                `,
                icon: 'warning',
                showCancelButton: true,
                confirmButtonText: 'Submit',
                cancelButtonText: 'Cancel'
            });

            if (!confirm.isConfirmed) return;

            try {
                Swal.fire({
                    title: 'Submitting...',
                    text: 'Please wait',
                    allowOutsideClick: false,
                    didOpen: () => Swal.showLoading()
                });

                const payload = {
                    remarks: remarks,
                    records: validRecords
                };
                const res = await API.submitBulky(payload);

                Swal.close();

                Swal.fire({
                    title: 'Success',
                    text: res?.data?.message || 'Bulky payment submitted successfully',
                    icon: 'success'
                });

                $(SELECTORS.resultSection).addClass('d-none');

                StateManager.resetComplete();
                ResultOperations.renderTable([]);
                state.allRecords = [];
                $(SELECTORS.txtRemarksBulky).val('');

            } catch (err) {
                Swal.close();

                const message =
                    err?.response?.data?.message ||
                    err.message ||
                    'Failed to submit bulky payment';

                Swal.fire('Error', message, 'error');
            }
        }
    };

    // ========================================
    // STATE MANAGER 
    // ========================================
    const StateManager = {
        resetMemory: () => {
            console.log('[StateManager] Resetting memory state only');
            state.uploadedFile = null;
            state.processId = null;
            state.elapsedSeconds = 0;
            state.allRecords = [];
            state.hasResumed = false;
            state.ackSent = false;
            state.isPolling = false;
        },

        resetComplete: () => {
            console.log('[StateManager] Complete reset with localStorage cleanup');

            const oldProcessId = state.processId;

            state.uploadedFile = null;
            state.processId = null;
            state.elapsedSeconds = 0;
            state.allRecords = [];
            state.hasResumed = false;
            state.ackSent = false;
            state.isPolling = false;

            StorageHelpers.safeRemoveItem(STORAGE.processId);
            StorageHelpers.safeRemoveItem(STORAGE.elapsedSeconds);
            StorageHelpers.safeRemoveItem(STORAGE.fileName);
            StorageHelpers.safeRemoveItem(STORAGE.isProcessing);

            if (oldProcessId) {
                StorageHelpers.safeRemoveItem(STORAGE.records(oldProcessId));
                StorageHelpers.safeRemoveItem(STORAGE.progress(oldProcessId));
            }
        },

        saveProgress: () => {
            if (state.processId) {
                StorageHelpers.safeSetItem(STORAGE.processId, state.processId);
                StorageHelpers.safeSetItem(STORAGE.elapsedSeconds, state.elapsedSeconds.toString());
                StorageHelpers.safeSetItem(STORAGE.isProcessing, 'true');

                // ❌ JANGAN simpan records di sini, nanti di akhir saja
            }
        }
    };

    const forceShowLoadingFromStorage = () => {
        const isProcessing = localStorage.getItem(STORAGE.isProcessing) === 'true';

        if (!isProcessing) return false;

        console.log('[Bulky] Force show loading from storage');

        $(SELECTORS.section).show();
        $(SELECTORS.loadingSection).removeClass('d-none');

        state.elapsedSeconds = parseInt(
            localStorage.getItem(STORAGE.elapsedSeconds) || '0'
        );

        ProgressOperations.startTimer();

        return true;
    };

    // ========================================
    // LOADING & PROGRESS
    // ========================================
    const LoadingOperations = {
        showLoading: () => {
            $(SELECTORS.loadingSection).removeClass('d-none');

            $(SELECTORS.progressBar)
                .css('width', '0%')
                .attr('aria-valuenow', 0)
                .removeClass('bg-success bg-danger')
                .addClass('progress-bar-striped progress-bar-animated');

            $(SELECTORS.progressMessage).text('Initializing...');

            const m = String(Math.floor(state.elapsedSeconds / 60)).padStart(2, '0');
            const s = String(state.elapsedSeconds % 60).padStart(2, '0');
            $(SELECTORS.loadingTimer).text(`${m}:${s}`);

            ProgressOperations.startTimer();
        },

        hideLoading: () => {
            $(SELECTORS.loadingSection).addClass('d-none');
            ProgressOperations.stopTimer();
            ProgressOperations.stopFallback(); 
        }
    };

    // ========================================
    // RESULT OPERATIONS
    // ========================================
    const ResultOperations = {
        showSection() {
            $(SELECTORS.resultSection).removeClass('d-none');
        },

        loadFromStorage(pid) {
            if (!pid) return [];

            const records = StorageHelpers.safeGetItem(
                STORAGE.records(pid),
                []
            );

            if (!Array.isArray(records)) return [];

            state.allRecords = records;
            return records;
        },

        renderTable(records) {
            if (!Array.isArray(records)) return;

            if ($.fn.DataTable.isDataTable(SELECTORS.table)) {
                $(SELECTORS.table).DataTable().clear().destroy();
            }

            const dt = $(SELECTORS.table).DataTable({
                data: records,
                rowId: '__rowKey',
                destroy: true,
                order: [],
                pageLength: 10,
                lengthChange: true,
                searching: true,
                ordering: true,
                info: true,
                autoWidth: false,
                scrollX: true,
                scrollCollapse: true,
                pagingType: 'simple_numbers',
                responsive: false,
                columns: [
                    {
                        data: 'invoiceID',
                        visible: false,
                        searchable: false
                    },
                    {
                        data: null,
                        title: 'Action',
                        orderable: false,
                        searchable: false,
                        className: 'text-center',
                        width: '90px',
                        render: () => {
                            return `
                                <button
                                    type="button"
                                    class="btn btn-xs btn-danger btn-delete"
                                    title="Delete">
                                    <i class="fa fa-trash"></i>
                                </button>
                                <button
                                    type="button"
                                    class="btn btn-xs btn-primary btn-edit"
                                    title="Edit">
                                    <i class="fa fa-edit"></i>
                                </button>
                            `;
                        }
                    },
                    {
                        data: null,
                        orderable: false,
                        className: 'text-center',
                        render: (data, type, row) => {
                            if (row.validationStatus === 'Invalid') {
                                return `
                                <button
                                    type="button"
                                    class="btn btn-danger btn-xs btn-invalid-reason"
                                    data-error="${encodeURIComponent(
                                    row.message || 'Invalid data detected.'
                                                )}">
                                    INVALID
                                </button>
                            `;
                                            }
                            if (row.validationStatus === 'Warning') {
                                return `
                                <button
                                    type="button"
                                    class="btn btn-warning btn-xs btn-invalid-reason"
                                    data-error="${encodeURIComponent(
                                                    row.message || 'Warning detected.'
                                                )}">
                                    VALID
                                </button>
                            `;
                                            }
                               return `
                            <button
                                type="button"
                                class="btn btn-success btn-xs"
                                disabled>
                                VALID
                            </button>
                        `;
                        }
                    },
                    { data: 'invoiceNumber' },
                    { data: 'documentPayment' },
                    { data: 'companyCode' },
                    { data: 'bankAccountNumber' },
                    { data: 'paidDate', render: d => Common.Format.ConvertJSONDate(d) },
                    { data: 'paidAmount', render: d => Common.Format.CommaSeparationUS(d) },
                    { data: 'rounding', render: d => Common.Format.CommaSeparationUS(d) },
                    { data: 'wapu', render: d => Common.Format.CommaSeparationUS(d) },
                    { data: 'rtgs', render: d => Common.Format.CommaSeparationUS(d) },
                    { data: 'penalty', render: d => Common.Format.CommaSeparationUS(d) },
                    {
                        data: null,
                        render: function (row) {
                            if (row.isPPNExpired === null || row.isPPNExpired === undefined) return '-';
                            if (row.isPPNExpired === false) return 'No';
                            if (row.isPPNExpired === true) {
                                const amount = Number(row.ppnExpiredAmount);
                                if (isNaN(amount)) return '-';
                                return amount.toLocaleString('en-US', {
                                    minimumFractionDigits: 2,
                                    maximumFractionDigits: 2
                                });
                            }
                            return '-'; 
                        },
                        defaultContent: '-'
                    },
                    { data: 'pphType' },
                    { data: 'totalPaid', render: d => Common.Format.CommaSeparationUS(d) },
                    { data: 'balance', render: d => Common.Format.CommaSeparationUS(d) },
                    { data: 'paidStatus' },
                    { data: 'dppAmount', render: d => Common.Format.CommaSeparationUS(d) },
                    { data: 'subTotal', render: d => Common.Format.CommaSeparationUS(d) }
                ],
                initComplete: function () {
                    this.api().columns.adjust();
                }
            });
            dt.columns.adjust().draw();
        },

        showResult(pid) {
            console.log('[Result] Showing result for pid:', pid);

            this.showSection();

            const records = this.loadFromStorage(pid);

            records.sort((a, b) => {
                if (a.validationStatus === b.validationStatus) return 0;
                if (a.validationStatus === 'Valid') return -1;
                return 1;
            });

            $('input[name="recordStatus"][value="All"]').prop('checked', true);

            this.renderTable(records);
        }
    };

    // ========================================
    // ✅ PROGRESS OPERATIONS - 
    // ========================================
    const ProgressOperations = {
        timerInterval: null,

        initSignalR() {
            if (state.signalRActive) {
                console.log('[SignalR] Already active, skipping init');
                return;
            }

            if (typeof signalR === 'undefined') {
                console.warn('[SignalR] Library not loaded');
                this.startFallback(); 
                return;
            }

            if (typeof hubUrls === 'undefined' || !Array.isArray(hubUrls) || !hubUrls.length) {
                console.warn('[SignalR] No hub URLs configured');
                this.startFallback();
                return;
            }

            this.disconnectSignalR();
            state.signalRActive = true;

            hubUrls.forEach(url => {
                try {
                    const userId = typeof CURRENT_USER_ID !== 'undefined' ? CURRENT_USER_ID : '';

                    const hub = new signalR.HubConnectionBuilder()
                        .withUrl(`${url}?userId=${userId}`)
                        .withAutomaticReconnect()
                        .build();

                    hub.on("Notify", payload => {
                        console.log('[SignalR Notify]', payload);
                        this.updateProgress(payload);
                        this.stopFallback(); 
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


                    hub.onclose(error => {
                        console.log('[SignalR Disconnected]', url, error);
                        state.signalRActive = false;
                        this.startFallback(); 
                    });

                    hub.onreconnected(() => {
                        console.log('[SignalR Reconnected]', url);
                        state.signalRActive = true;
                        this.stopFallback();
                    });

                    hub.start()
                        .then(() => {
                            console.log('[SignalR Connected]', url);
                            state.signalRActive = true;
                            this.stopFallback(); 
                        })
                        .catch(err => {
                            console.error('[SignalR Connection Error]', url, err);
                            state.signalRActive = false;
                            this.startFallback(); 
                        });

                    state.hubs.push(hub);
                } catch (e) {
                    console.error('[SignalR Init Error]', url, e);
                    this.startFallback();
                }
            });
        },

        disconnectSignalR() {
            if (!state.hubs.length) return;

            console.log('[SignalR] Disconnecting all hubs');

            state.hubs.forEach(hub => {
                try {
                    if (hub && typeof hub.stop === 'function') {
                        hub.stop();
                    }
                } catch (e) {
                    console.error('[SignalR Disconnect Error]:', e);
                }
            });

            state.hubs = [];
            state.signalRActive = false;
        },

        updateProgress(payload) {
            if (!payload) return;

            const pid = payload.processId || payload.referenceId;

            if (!pid || pid !== state.processId) {
                console.log('[Progress] Ignoring update for different process:', pid);
                return;
            }

            if (payload.percent != null) {
                const percent = Math.min(100, Math.max(0, Number(payload.percent) || 0));

                $(SELECTORS.progressBar)
                    .css('width', percent + '%')
                    .attr('aria-valuenow', percent);
            }

            if (payload.message) {
                $(SELECTORS.progressMessage).text(payload.message);
            }
        },

        async handleComplete(payload) {
            const pid = payload.processId || payload.referenceId;
            if (!pid) {
                console.error('[Progress] handleComplete() called without processId');
                return;
            }

            console.log('[Progress] Validation completed:', pid);

            if (Array.isArray(payload.records)) {
                payload.records.forEach(r => {
                    if (!r.__rowKey) {
                        r.__rowKey = crypto.randomUUID();
                    }
                });

                state.allRecords = payload.records;
                console.log('[handleComplete] Saving records to localStorage:', state.allRecords);
                StorageHelpers.safeSetItem(STORAGE.records(pid), state.allRecords);
            }

            $(SELECTORS.progressBar)
                .css('width', '100%')
                .attr('aria-valuenow', 100)
                .removeClass('progress-bar-striped progress-bar-animated')
                .addClass('bg-success');

            $(SELECTORS.progressMessage).text(payload.message || 'Validation completed');

            this.stopTimer();
            this.stopFallback(); 
            LoadingOperations.hideLoading();

            if (!state.ackSent) {
                state.ackSent = true;
                try {
                    await API.ackValidation(pid);
                    console.log('[ACK] Redis cleaned for', pid);
                    FinalCleanup.complete(pid);

                    ResultOperations.showResult(pid);

                } catch (err) {
                    console.error('[ACK ERROR]', err);
                }
            }

            state.processId = null;
            state.ackSent = false;

            if (payload.summary) {
                Swal.fire({
                    title: 'Validation Complete!',
                    html: `
                        <div class="text-start">
                            <p><strong>Total Rows:</strong> ${payload.summary.totalRows}</p>
                            <p><strong>Valid:</strong> ${payload.summary.validRows}</p>
                            <p><strong>Invalid:</strong> ${payload.summary.invalidRows}</p>
                        </div>
                    `,
                    icon: 'success'
                });
            }
        },

        startFallback() {
            if (state.isPolling) {
                console.log('[Fallback] Already polling, skipping');
                return;
            }

            if (!state.processId) {
                console.log('[Fallback] No processId, cannot start polling');
                return;
            }

            console.log('[Fallback] Starting polling for', state.processId);
            state.isPolling = true;

            state.pollInterval = setInterval(async () => {
                try {
                    const progress = await API.getProgress(state.processId);

                    if (!progress || progress.expired) {
                        console.warn('[Fallback] Process expired, stopping');
                        this.stopFallback();
                        StateManager.resetComplete();
                        LoadingOperations.hideLoading();
                        return;
                    }

                    if (progress?.data) {
                        console.log('[Fallback] Got progress:', progress.data);

                        this.updateProgress(progress.data);

                        if (progress.data.status === 'Completed') {
                            this.handleComplete(progress.data);
                            this.stopFallback();
                        }
                    }
                } catch (err) {
                    console.error('[Fallback Error]:', err);
                }
            }, CONFIG.pollingInterval);
        },

        stopFallback() {
            if (!state.isPolling) return;

            console.log('[Fallback] Stopping polling');

            if (state.pollInterval) {
                clearInterval(state.pollInterval);
                state.pollInterval = null;
            }

            state.isPolling = false;
        },

        startTimer() {
            if (this.timerInterval) {
                clearInterval(this.timerInterval);
                this.timerInterval = null;
            }

            console.log('[Timer] Started from', state.elapsedSeconds, 'seconds');

            this.timerInterval = setInterval(() => {
                state.elapsedSeconds++;

                const m = String(Math.floor(state.elapsedSeconds / 60)).padStart(2, '0');
                const s = String(state.elapsedSeconds % 60).padStart(2, '0');

                $(SELECTORS.loadingTimer).text(`${m}:${s}`);

                if (state.processId && state.elapsedSeconds % 2 === 0) {
                    StateManager.saveProgress();
                }
            }, 1000);
        },

        stopTimer() {
            if (this.timerInterval) {
                clearInterval(this.timerInterval);
                this.timerInterval = null;
                console.log('[Timer] Stopped at', state.elapsedSeconds, 'seconds');
            }
        }
    };

    // ========================================
    // CLEANUP OLD STORAGE 
    // ========================================
    const clearOldStorage = (newPid) => {
        console.log('[Storage] Cleaning old storage, keeping:', newPid);

        Object.keys(localStorage).forEach(key => {
            if (key.startsWith('bulkyRecords-') && key !== `bulkyRecords-${newPid}`) {
                StorageHelpers.safeRemoveItem(key);
            }
            if (key.startsWith('bulkyProgress-') && key !== `bulkyProgress-${newPid}`) {
                StorageHelpers.safeRemoveItem(key);
            }
        });

        const oldPid = localStorage.getItem(STORAGE.processId);
        if (oldPid && oldPid !== newPid) {
            StorageHelpers.safeRemoveItem(STORAGE.records(oldPid));
            StorageHelpers.safeRemoveItem(STORAGE.progress(oldPid));
        }

        if (oldPid !== newPid) {
            state.allRecords = [];
        }
    };

    // ========================================
    // VALIDATION 
    // ========================================
    const ValidationOperations = {
        async validateBulkyPayment() {
            if (!state.uploadedFile) {
                Swal.fire('Warning', 'Please upload a file first', 'warning');
                return;
            }

            try {
                const fileName = state.uploadedFile.name;
                StorageHelpers.safeSetItem(STORAGE.fileName, fileName);

                state.elapsedSeconds = 0;
                state.ackSent = false;
                StorageHelpers.safeRemoveItem(STORAGE.elapsedSeconds);

                LoadingOperations.showLoading();

                const res = await API.validateBulky(state.uploadedFile);

                if (res?.data?.status === 'invalidHeader') {
                    LoadingOperations.hideLoading();

                    Swal.fire(
                        'Validation Error',
                        res.data.headerErrorMessage || 'Invalid Excel file',
                        'error'
                    );

                    return; 
                }

                const referenceId = res?.data?.referenceId || res?.referenceId;
                if (!referenceId) {
                    throw new Error('Invalid server response: missing referenceId');
                }

                console.log('[Validation] Started with processId:', referenceId);

                clearOldStorage(referenceId);

                state.processId = referenceId;
                StorageHelpers.safeSetItem(STORAGE.processId, referenceId);
                StorageHelpers.safeSetItem(STORAGE.isProcessing, 'true');

                ProgressOperations.initSignalR();

            } catch (err) {
                console.error('[Validation Error]:', err);
                LoadingOperations.hideLoading();

                const message = err.response?.data?.message ||
                    err.message ||
                    'Failed to start validation';

                Swal.fire('Validation Error', message, 'error');
            }
        }
    };

    // ========================================
    // ✅ RESUME OPERATIONS - REVISI
    // ========================================
    const ResumeOperations = {
        async tryResume() {
            const pid = localStorage.getItem(STORAGE.processId);
            const isProcessing = localStorage.getItem(STORAGE.isProcessing);

            if (!pid || isProcessing !== 'true') {
                console.log('[Resume] No active process to resume');
                UIHelpers.restoreFileDisplay();
                return;
            }

            console.log('[Resume] Attempting to resume process:', pid);

            try {
                state.processId = pid;
                state.allRecords = StorageHelpers.safeGetItem(STORAGE.records(pid), []);
                state.elapsedSeconds = parseInt(localStorage.getItem(STORAGE.elapsedSeconds) || '0');
                state.ackSent = false;

                UIHelpers.restoreFileDisplay();

                LoadingOperations.showLoading();
                ProgressOperations.initSignalR(); 

                const progress = await API.getProgress(pid);

                if (!progress || progress.expired) {
                    console.warn('[Resume] Process expired, cleaning up');
                    StateManager.resetComplete();
                    LoadingOperations.hideLoading();
                    return;
                }

                if (progress?.data) {
                    console.log('[Resume] Got progress from server:', progress.data);
                    if (progress.data.status === 'Completed') {
                        ProgressOperations.handleComplete(progress.data);
                    } else {
                        ProgressOperations.updateProgress(progress.data);
                    }
                }

                state.hasResumed = true;

            } catch (err) {
                console.error('[Resume Error]:', err);
                LoadingOperations.hideLoading();
                StateManager.resetComplete();
                UIHelpers.restoreFileDisplay();
            }
        }
    };

    // ========================================
    // LIFECYCLE MANAGEMENT 
    // ========================================
    const Lifecycle = {
        onBeforeUnload: () => {
            console.log('[Lifecycle] Page unloading, saving state...');
            if (state.processId) {
                StateManager.saveProgress();
            }

            ProgressOperations.disconnectSignalR();
            ProgressOperations.stopTimer();
            ProgressOperations.stopFallback();
        },

        onPageHide: () => {
            console.log('[Lifecycle] Page hidden, saving state...');
            if (state.processId) {
                StateManager.saveProgress();
            }
        }
    };

    const refreshTable = () => {
        const pid = state.processId || localStorage.getItem(STORAGE.processId);

        if (!pid) {
            console.warn('[Bulky] No processId available for refresh');
            return;
        }

        console.log('[Bulky] Refreshing table for pid:', pid);

        const records = StorageHelpers.safeGetItem(STORAGE.records(pid), []);

        if (!Array.isArray(records) || records.length === 0) {
            console.warn('[Bulky] No records found for refresh');
            return;
        }

        state.allRecords = records;

        const currentFilter = $('input[name="recordStatus"]:checked').val() || 'All';

        let filtered = records;
        if (currentFilter === 'Valid') {
            filtered = records.filter(r => r.validationStatus === 'Valid');
        } else if (currentFilter === 'Invalid') {
            filtered = records.filter(r => r.validationStatus === 'Invalid');
        }

        filtered.sort((a, b) => {
            if (a.validationStatus === b.validationStatus) return 0;
            if (a.validationStatus === 'Valid') return -1;
            return 1;
        });

        ResultOperations.renderTable(filtered);
    };

    // ========================================
    // INIT
    // ========================================
    const initHelper = () => {
        if (state.isInitialized) {
            console.log('[Init] Already initialized, skipping');
            return;
        }

        console.log('[Init] Initializing InputPaymentBulkyModule');

        UIHelpers.moveModalToBody(SELECTORS.modal);
        DragDropOperations.initDragAndDrop();

        $(document).off('.bulky');

        $(document)
            .on('click.bulky', SELECTORS.fiUploadData, EventHandlers.openModal)
            .on('click.bulky', SELECTORS.btnSelectFile, EventHandlers.openModal)
            .on('click.bulky', SELECTORS.btnChooseFile, EventHandlers.chooseFile)
            .on('click.bulky', SELECTORS.btnRemoveFile, EventHandlers.removeFile)
            .on('click.bulky', SELECTORS.btnSubmitFile, EventHandlers.submitFile)
            .on('click.bulky', SELECTORS.btnValidate, EventHandlers.validate)
            .on('click.bulky', SELECTORS.btnSubmitBulky, EventHandlers.submitBulky)
            .on('click.bulky', SELECTORS.btnDownloadTemplate, EventHandlers.downloadTemplate)
            .on('click.bulky', SELECTORS.btnCancel, EventHandlers.cancelValidation);

        $(document)
            .on('change.bulky', 'input[name="recordStatus"]', function () {
                const status = $(this).val();
                FilterOperations.applyRecordStatusFilter(status);
            });

        $(document)
            .on('change.bulky', SELECTORS.fileInput, EventHandlers.fileInputChange);

        window.addEventListener('beforeunload', Lifecycle.onBeforeUnload);
        window.addEventListener('pagehide', Lifecycle.onPageHide);

        $(document).on('click', '.btn-invalid-reason', function () {
            const errorMessage = decodeURIComponent($(this).data('error'));
            $('#errorMessageContent').html(
                `<pre class="mb-0" style="white-space: pre-wrap;">${errorMessage}</pre>`
            );
            $('#copyStatusText').text('Copy');
            $('#btnCopyError').data('error', errorMessage);

            const modal = new bootstrap.Modal(document.getElementById('errorModal'));
            modal.show();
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
                }, 2000);
            }
        });

        $(document).on('click', '.btn-edit', function () {
            const table = $(SELECTORS.table).DataTable();
            const rowData = table.row($(this).closest('tr')).data();

            if (!rowData?.__rowKey) return;

            const recordsKey = getActiveBulkyRecordsKey();
            if (!recordsKey) {
                return;
            }

            const rowKey = rowData.__rowKey

            EditPaymentBulkyModule.init(recordsKey, rowKey);
        });

        $(document).on('click', '.btn-delete', function () {
            const table = $(SELECTORS.table).DataTable();
            const rowData = table.row($(this).closest('tr')).data();

            if (!rowData?.__rowKey) return;

            const recordsKey = getActiveBulkyRecordsKey();
            if (!recordsKey) return;

            Swal.fire({
                title: 'Delete record?',
                text: 'This record will be permanently removed.',
                icon: 'warning',
                showCancelButton: true,
                confirmButtonText: 'Yes',
                cancelButtonText: 'Cancel',
                confirmButtonColor: '#d33'
            }).then(result => {
                if (!result.isConfirmed) return;
                state.allRecords = state.allRecords.filter(
                    r => r.__rowKey !== rowData.__rowKey
                );

                StorageHelpers.safeSetItem(recordsKey, state.allRecords);

                const $activeRadio = $('input[name="recordStatus"]:checked');
                $activeRadio.trigger('change');

                Swal.fire({
                    icon: 'success',
                    title: 'Deleted',
                    text: 'Record has been deleted',
                    timer: 1200,
                    showConfirmButton: false
                });
            });
        });

        state.isInitialized = true;
    };

    const init = async () => {
        console.log('[Init] Starting module initialization');
        await ResumeOperations.tryResume();
    };

    // ========================================
    // PUBLIC API
    // ========================================
    return {
        initHelper,
        init,
        forceShowLoadingFromStorage,
        reset: FileOperations.resetFile,
        hasUploadedFile: () => !!state.uploadedFile,
        startProcessing: ValidationOperations.validateBulkyPayment,
        isProcessing: () => {
            return localStorage.getItem(STORAGE.isProcessing) === 'true';
        },
        refreshTable,
        //debugGetState: () => state,
        //debugGetRecords: () => state.allRecords
    };
})();