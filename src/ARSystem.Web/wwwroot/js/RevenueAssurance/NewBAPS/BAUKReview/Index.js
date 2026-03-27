var Table = {
    dataTable: null,

    Init: function () {
        if (this.dataTable) {
            this.dataTable.destroy();
        }

        this.dataTable = $('#tblData').DataTable({
            orderCellsTop: true,
            deferRender: true,
            processing: true,
            serverSide: true,
            deferLoading: 0,
            paging: true,
            searching: false,
            lengthMenu: [[10, 50, 100, -1], ['10', '50', '100', 'All']],
            pageLength: 10,
            responsive: false,
            scrollX: true,
            scrollCollapse: true,
            fixedHeader: true,
            language: {
                emptyTable: "No data available. Please fill in the criteria and click the search button to begin.",
                processing: "Loading data...",
                search: "Search:",
                lengthMenu: "Show _MENU_ entries"
            },
            buttons: [
                {
                    extend: 'copy',
                    className: 'btn btn-outline-secondary btn-sm',
                    exportOptions: { columns: ':visible' },
                    text: '<i class="bx bx-copy me-1"></i> Copy',
                    titleAttr: 'Copy'
                },
                {
                    text: '<i class="bx bx-file me-1"></i> Excel',
                    titleAttr: 'Export to Excel',
                    className: 'btn btn-outline-success btn-sm',
                    action: function () {
                        API.ExportNewBAPSExcel();
                    }
                },
                {
                    extend: 'colvis',
                    className: 'btn btn-outline-primary btn-sm',
                    text: '<i class="bx bx-columns me-1"></i> Column',
                    titleAttr: 'Show / Hide Columns'
                }
            ],
            dom:
                "<'row'<'col-md-6 col-sm-12'l><'col-md-6 col-sm-12 text-end'<'d-flex flex-column align-items-end'<'dt-buttons-wrap mb-2'B><f>>>>" +
                "r<'table-scrollable't>" +
                "<'row'<'col-md-5 col-sm-12'i><'col-md-7 col-sm-12 text-end'p>>",

            ajax: async function (data, callback, settings) {
                try {
                    let columnNames = [
                        "soNumber",
                        "customer",
                        "siteID",
                        "siteName",
                        "customerSiteID",
                        "siteNameCustomer",
                        "product",
                        "companyID",
                        "siro",
                        "stipNumber",
                        "stipCategory",
                        "mlaNumber",
                        "mlaDate",
                        "baukDate",
                        "baukNumber",
                        "foLength",
                        "bakDate"
                    ];


                    let columnsPayload = columnNames.map(c => ({
                        data: c,
                        name: "",
                        searchable: true,
                        orderable: true,
                        search: { value: "", regex: false }
                    }));

                    let payload = {
                        draw: data.draw,
                        start: data.start,
                        length: data.length,
                        search: data.search,
                        order: data.order.map(o => ({ column: o.column, dir: o.dir })),
                        columns: columnsPayload,

                        customer: $("#fsCustomer").val() || "",
                        siteIDCompany: $("#tbSiteIDCompany").val() || "",
                        soNumber: $("#tbSONumber").val() || "",
                        companyID: $("#fsCompany").val() || null,
                        productType: $("#fsProductType").val() || null,
                        status: $("#fsStatus").val() || null
                    };

                    const response = await apiCall("NewBAPS", "/BAUKReview/Grid", "POST", payload);

                    callback({
                        draw: response.data.draw || data.draw,
                        recordsTotal: response.data.recordsTotal || 0,
                        recordsFiltered: response.data.recordsFiltered || 0,
                        data: response.data.data || []
                    });

                } catch (error) {
                    console.error("API Error:", error);
                    callback({
                        draw: data.draw,
                        recordsTotal: 0,
                        recordsFiltered: 0,
                        data: []
                    });
                } finally {
                    if (window._searchSpinner) {
                        window._searchSpinner.stop();
                        window._searchSpinner = null;
                    }
                }
            },

            columns: [
                { data: null, width: "80px", orderable: false, searchable: false },
                { data: "soNumber" },
                { data: "customer" },
                { data: "siteID" },
                { data: "siteName" },
                { data: "customerSiteID" },
                { data: "siteNameCustomer" },
                { data: "product" },
                { data: "companyID" },
                { data: "siro" },
                { data: "stipNumber" },
                { data: "stipCategory" },
                { data: "mlaNumber" },
                { data: "mlaDate" },
                { data: "baukDate" },
                { data: "baukNumber" },
                { data: "foLength", visible: false },
                { data: "bakDate", visible: false },
            ],



            columnDefs: [
                {
                    targets: "_all",
                    className: "text-center"
                },
                {
                    targets: 0,
                    render: function (data, type, row, meta) {
                        if ($("#fsStatus").val() == 1) {
                            return `
                    <div class="text-center">
                        <button type="button" class="btn btn-primary btn-sm"
                            onclick='Table.EditRecord(${JSON.stringify(row)})'
                            title="Edit">
                            <i class="fa fa-edit"></i>
                        </button>
                    </div>`;
                        }
                        return "";
                    }
                },
                {
                    targets: [13], // mlaDate
                    render: function (data, type) {
                        if (!data) return "";
                        const d = new Date(data);
                        if (isNaN(d.getTime())) return ""; // <-- validasi
                        const months = ["Jan", "Feb", "Mar", "Apr", "May", "Jun",
                            "Jul", "Aug", "Sep", "Oct", "Nov", "Dec"];
                        return `${String(d.getUTCDate()).padStart(2, '0')}-${months[d.getUTCMonth()]}-${d.getUTCFullYear()}`;
                    }
                },
                {
                    targets: [14], // baukDate
                    render: function (data, type) {
                        if (!data) return "";
                        const d = new Date(data);
                        if (isNaN(d.getTime())) return ""; // <-- validasi
                        const months = ["Jan", "Feb", "Mar", "Apr", "May", "Jun",
                            "Jul", "Aug", "Sep", "Oct", "Nov", "Dec"];
                        return `${String(d.getUTCDate()).padStart(2, '0')}-${months[d.getUTCMonth()]}-${d.getUTCFullYear()}`;
                    }
                }
            ]

        });

        setTimeout(() => {
            this.dataTable.columns.adjust().draw(false);
        }, 150);

        $('#tblData').on('column-visibility.dt', () => {
            setTimeout(() => {
                this.dataTable.columns.adjust().draw(false);
            }, 100);
        });

        $(window).on('resize', () => {
            this.dataTable.columns.adjust();
        });
    },

    LoadData: function () {
        if (this.dataTable) {
            this.dataTable.ajax.reload(() => {
                setTimeout(() => {
                    Table.dataTable.columns.adjust();
                }, 100);
            }, true);
        } else {
            this.Init();
        }
    }
    ,
    ShowLoading: function (show) {
        try {
            if (show) {
                var $wrapper = $('#tblData').closest('.dataTables_wrapper');
                if ($wrapper.length) {
                    $wrapper.append('<div class="dt-loading-overlay"><div class="dt-loading-spinner">Loading...</div></div>');
                }
            } else {
                $('.dt-loading-overlay').remove();
            }
        } catch (error) {
            console.error('Error in ShowLoading:', error);
        }
    },

    FillRemarkApproval: function () {
        var textRemarks = '';
        var docCheckName = [
            { key: 'improper', value: 'Improper Content' },
            { key: 'uncompleted', value: 'Uncompleted Doc' },
            { key: 'wrongUpload', value: 'Wrong Upload' },
            { key: 'other', value: 'Other' }
        ];

        $("#tblDetailBAUKReview tbody tr").each(function (i) {
            var $row = $(this);
            var docName = $row.find("td:eq(1)").text().trim();
            var issue = $row.find("input[type=radio]:checked").val();
            var remarkText = "";

            if (issue) {
                var issueLabel = docCheckName.find(x => x.key === issue)?.value || "";
                if (issue === "other") {
                    var remarkVal = $row.find(".txt-remark").val() || "";
                    issueLabel += ": " + remarkVal;
                }
                remarkText = docName + " - " + issueLabel;
                textRemarks += (i + 1) + ". " + remarkText + "\n";
            }
        });

        $("#txtRemark").val(textRemarks);

        return textRemarks;
    },

    EditRecord: async function (rowData) {
        $('#filter-section, #result-section').fadeOut(150, function () {
            $('#detail-section').fadeIn(150);
        });

        try {

            // ===========================
            // 1. GET DATA API
            // ===========================
            const documentList = await apiCall(
                "NewBAPS",
                `/BAUKReview/DocumentList/${rowData.soNumber}/${rowData.siteID}/${rowData.customer}`,
                "GET"
            );

            const AditionalDocsResponse = await apiCall(
                "NewBAPS",
                `/BAUKReview/DocumentList/getDocumentSupport/?companyId=${encodeURIComponent(rowData.company)}&siteId=${encodeURIComponent(rowData.siteID)}`,
                "GET"
            );

            const AditionalDocs = AditionalDocsResponse?.data || [];


            // ===========================
            // 3. FILL FORM DETAIL
            // ===========================
            const fillForm = (data) => {
                const mappings = {
                    detailSONumber: data.soNumber,
                    detailCustomer: data.customer,
                    detailCompany: data.companyID,
                    detailSiteID: data.siteID,
                    detailCustomerSiteID: data.customerSiteID,
                    detailSIRO: data.siro,
                    detailSTIPNumber: data.stipNumber,
                    detailFOLength: data.foLength || '',
                    detailSiteName: data.siteName,
                    detailCustomerSiteName: data.siteNameCustomer,
                    detailProduct: data.product || '',
                    detailBAUKDate: Common.Format.ConvertJSONDate(data.baukDate),
                    detailBAUKNumber: data.baukNumber || '',
                    detailMLADate: Common.Format.ConvertJSONDate(data.mlaDate),
                    detailMLANumber: data.mlaNumber || '',
                    /* detailStartLeaseDate: data.startLeaseDate || ''*/
                    detailBAKDate: Common.Format.ConvertJSONDate(data.bakDate)
                };

                Object.entries(mappings).forEach(([id, value]) => {
                    const $el = $(`#${id}`);
                    if ($el.is('input, textarea, select')) {
                        $el.val(value);
                    } else {
                        $el.text(value);
                    }
                });
            };

            fillForm(rowData);


            // ===========================
            // 4. FUNGSI DESTROY TABLE DAN BUAT ULANG
            // ===========================
            function destroyAndCreateTable(selector, theadHtml) {
                const $table = $(selector);
                $table.empty();
                $table.append(`
                <thead>${theadHtml}</thead>
                <tbody></tbody>
            `);
            }

            function renderTable(selector, rows, rowTemplate) {
                const $tbody = $(`${selector} tbody`);
                $tbody.empty();

                if (!Array.isArray(rows) || rows.length === 0) {
                    $tbody.append(`
                    <tr>
                        <td colspan="10" class="text-center">No Data Available</td>
                    </tr>
                `);
                    return;
                }

                rows.forEach(row => {
                    $tbody.append(rowTemplate(row));
                });
            }


            // ===========================
            // 5. RENDER DETAIL BAUK REVIEW
            // ===========================
            destroyAndCreateTable("#tblDetailBAUKReview", `
            <tr>
                <th>File</th>
                <th>Document</th>
                <th>Checked</th>
                <th>Improper</th>
                <th>Uncompleted</th>
                <th>Wrong Upload</th>
                <th>Other</th>
                <th>Remark</th>
                <th>Description</th>
            </tr>
        `);

            renderTable("#tblDetailBAUKReview", documentList.data, (doc) => `
            <tr>
                <td class="text-center">
                    <a href="#"
                       class="lnk-doc"
                       data-path="${doc.linkFile}">
                       ${doc.fileName}
                    </a>
                </td>
                <td>${doc.docName}</td>
                <td class="text-center">
                    <input type="checkbox" ${doc.checkedProject ? "checked" : ""} disabled>
                </td>
                <td class="text-center">
                    <input type="radio" name="issue-${doc.id}" value="improper" class="form-check-input" data-id="${doc.id}" ${doc.improperProject ? "checked" : ""}>
                </td>
                <td class="text-center">
                    <input type="radio" name="issue-${doc.id}" value="uncompleted" class="form-check-input" data-id="${doc.id}" ${doc.uncompleted ? "checked" : ""}>
                </td>
                <td class="text-center">
                    <input type="radio" name="issue-${doc.id}" value="wrongUpload" class="form-check-input" data-id="${doc.id}" ${doc.wrongUpload ? "checked" : ""}>
                </td>
                <td class="text-center">
                    <input type="radio" name="issue-${doc.id}" value="other" class="form-check-input" data-id="${doc.id}" ${doc.other ? "checked" : ""}>
                </td>
                <td>
                    <input type="text" class="txt-remark" id="remark-${doc.id}" value="${doc.remarks || ""}" ${doc.other ? "" : "disabled"}>
                </td>
                <td>${doc.description || ""}</td>
            </tr>
        `);


            // ===========================
            // 6. BINDING EVENT RADIO
            // ===========================
            $(document)
                .off("change", ".form-check-input")
                .on("change", ".form-check-input", function () {
                    const id = $(this).data("id");
                    const $remarkInput = $(`#remark-${id}`);

                    if ($(this).val() === "other" && $(this).is(":checked")) {
                        $remarkInput.prop("disabled", false);
                    } else {
                        $remarkInput.prop("disabled", true).val("");
                    }
                });


            // ===========================
            // 7. RENDER ADDITIONAL DOCS
            // ===========================
            destroyAndCreateTable("#tblDetailAditional", `
            <tr>
                <th>No</th>
                <th>Name</th>
            </tr>
        `);

            renderTable("#tblDetailAditional", AditionalDocs, (doc) => `
            <tr>
                <td class="text-center">${doc.no}</td>
                <td>${doc.name}</td>
            </tr>
        `);


        } catch (err) {
            console.error("Error loading record:", err);
            alert("Failed to load record data");
        }
    }

};

var Binding = {
    Customer: async function () {
        API.GetddlCustomer().then(ResponseAPI => {
            const $customerSelect = $('#fsCustomer');
            $customerSelect.empty().append('<option value="">Select Customer</option>');

            ResponseAPI.data.forEach(customer => {
                $customerSelect.append(
                    `<option value="${customer.customerID}">
                        ${(customer.customerID ?? '')} - ${(customer.customerName ?? '')}
                    </option>`
                );
            });

            $customerSelect.select2({ placeholder: "Select Customer", width: "100%" });
        }).catch(error => {
            console.error('Error loading customers:', error);
            alert(error);
        });
    },
    ActionList: async function () {
        const $ddl = $('#ddlAction');
        $ddl.empty().append('<option value="">-- Select Action --</option>');

        const actions = [
            { value: "2", text: "Approve to BAPS Validation" },
            { value: "3", text: "Reject to Hold" }
        ];

        actions.forEach(a => {
            $ddl.append(`<option value="${a.value}">${a.text}</option>`);
        });

        $ddl.select2({
            placeholder: "-- Select Action --",
            width: "100%",
            allowClear: true,
            dropdownParent: $('#mdlBAUKReviewSave')
        });
    },

    Company: async function () {
        var companyGroup = $('#companyGroupSelect option:selected');
        var companyText = companyGroup.text();

        API.GetddlCompany().then(ResponseAPI => {
            const $companySelect = $('#fsCompany');
            $companySelect.empty().append('<option value="">Select Company</option>');

            ResponseAPI.forEach(company => {
                $companySelect.append(
                    `<option value="${company.companyAlias}" data-id="${company.companyID}">
                        ${company.companyName}
                    </option>`
                );
            });

            $companySelect.select2({ placeholder: "Select Company", width: "100%" });

            if (companyText === "UMU" || companyText === "PKP") {
                $companySelect.attr("required", true);
            } else {
                $companySelect.removeAttr("required");
            }

        }).catch(error => {
            console.error('Error loading companies:', error);
            alert(error);
        });
    },


    ProductType: async function () {
        API.GetddlProduct().then(ResponseAPI => {
            const $productTypeSelect = $('#fsProductType');
            $productTypeSelect.empty().append('<option value="">Select Product Type</option>');

            ResponseAPI.data.forEach(product => {
                $productTypeSelect.append(
                    `<option value="${product.productID}">${product.product}</option>`
                );
            });

            $productTypeSelect.select2({ placeholder: "Select Product Type", width: "100%" });
        }).catch(error => {
            console.error('Error loading companies:', error);
            alert(error);
        });
    },

    Status: async function () {
        try {
            const statuses = [
                { id: 1, text: 'Ready To Process' },
                { id: 2, text: 'Approved' },
                { id: 3, text: 'Rejected' }
            ];

            const $statusSelect = $('#fsStatus');
            $statusSelect.empty().append('<option value="">Select Status</option>');

            statuses.forEach(s => {
                $statusSelect.append(`<option value="${s.id}">${s.text}</option>`);
            });

            $statusSelect.val(1);

            $statusSelect.select2({
                placeholder: "Select Status"
            });

        } catch (error) {
            console.error('Error loading statuses:', error);
        }
    },


    HardCopyBAUK: async function () {
        try {
            var soNumber = $("#detailSONumber").val();
            const ResponseAPI = await API.GetHardCopyBAUKBySOnumber(soNumber);

            if (ResponseAPI && Array.isArray(ResponseAPI.data) && ResponseAPI.data.length > 0) {
                const hardCopy = ResponseAPI.data[0];

                $("#tanggalSerahTerima").val(hardCopy.ReceiveDate || "");
                $("#picSerahTerima").val(hardCopy.PICReceive || "");

                if (hardCopy.StatusDoc) {
                    $(`input[name='actionStatus'][value='${hardCopy.StatusDoc}']`).prop("checked", true);
                } else {
                    $("input[name='actionStatus']").prop("checked", false);
                }

                $("#txtRemark").val(hardCopy.Remark || "");
            } else {
                $("#tanggalSerahTerima").val("");
                $("#picSerahTerima").val("");
                $("input[name='actionStatus']").prop("checked", false);
                $("#txtRemark").val("");
                console.warn("Data HardCopy BAUK kosong untuk SONumber:", soNumber);
            }
        } catch (error) {
            console.error("Failed load HardCopyBAUK:", error);
        }
    }

};

var Search = {
    Init: function () {
        $('#btSearch').on('click', function () {
            var form = $('#formSearch');
            if (!form.parsley().validate()) {
                return;
            }

            window._searchSpinner = Spinner.Create(this);
            window._searchSpinner.start();

            try {
                $('#search-banner').slideUp(200, function () {
                    $('#result-section').slideDown(200);
                });

                const status = $('#fsStatus').val();
                Table.LoadData(status);
            } catch (err) {
                console.error('Error saat load data:', err);
                Swal.fire({
                    icon: 'error',
                    title: 'Oops...',
                    text: 'Terjadi kesalahan saat memuat data!'
                });
                if (window._searchSpinner) window._searchSpinner.stop();
            }
        });

        $(document).on('click', '.lnk-doc', function (e) {
            e.preventDefault();

            let filePath = $(this).data('path');

            filePath = '/tbigsysdoc/' + filePath.replace(/\\/g, '/').replace(/^\/+/, '');

            window.open(
                apiStorage("tbigsysdoc", filePath),
                '_blank'
            );
        });

        $('#btReset').on('click', function () {
            var s = Spinner.Create(this);
            s.start();

            $('#formSearch')[0].reset();

            $('#fsCustomer, #fsCompany, #fsProductType, #fsStatus').val(null).trigger('change');

            $('#formSearch').parsley().reset();

            s.stop();
        });


    },
    GetFormData: function () {
        const dt = Table.dataTable;
        const pageInfo = dt.page.info();

        return {
            draw: dt.settings()[0]._iDraw || 1,
            start: pageInfo.start,
            length: pageInfo.length,
            search: { value: '', regex: false },
            order: dt.settings()[0].aaSorting.map(s => ({ column: s[0], dir: s[1] })),
            columns: [
                { data: 'soNumber', name: '', searchable: true, orderable: true, search: { value: '', regex: false } },
                { data: 'customer', name: '', searchable: true, orderable: true, search: { value: '', regex: false } },
                { data: 'siteID', name: '', searchable: true, orderable: true, search: { value: '', regex: false } },
                { data: 'siteName', name: '', searchable: true, orderable: true, search: { value: '', regex: false } },
                { data: 'customerSiteID', name: '', searchable: true, orderable: true, search: { value: '', regex: false } },
                { data: 'siteNameCustomer', name: '', searchable: true, orderable: true, search: { value: '', regex: false } },
                { data: 'companyID', name: '', searchable: true, orderable: true, search: { value: '', regex: false } },
                { data: 'siro', name: '', searchable: true, orderable: true, search: { value: '', regex: false } },
                { data: 'stipNumber', name: '', searchable: true, orderable: true, search: { value: '', regex: false } },
                { data: 'stipCategory', name: '', searchable: true, orderable: true, search: { value: '', regex: false } },
                { data: 'mlaNumber', name: '', searchable: true, orderable: true, search: { value: '', regex: false } },
                { data: 'mlaDate', name: '', searchable: true, orderable: true, search: { value: '', regex: false } },
                { data: 'baukDate', name: '', searchable: true, orderable: true, search: { value: '', regex: false } }
            ],
            Customer: $('#fsCustomer').val() || '',
            SiteIDCompany: $('#tbSiteIDCompany').val() || '',
            SONumber: $('#tbSONumber').val() || '',
            CompanyID: $('#fsCompany').val() || '',
            ProductType: $('#fsProductType').val() || '',
            Status: $('#fsStatus').val() || 0
        };
    }
};

var API = {
    GetddlCustomer: async function () {
        try {
            const response = await apiCall(
                "TBIGSYSDB01_TBiGSys",
                `/mstCustomer/GetSimple`
            );

            return response;
        } catch (error) {
            throw error.cause?.errors?.[0] ?? error.message;
        }
    },

    GetddlCompany: async function () {
        try {
            const orderBy = encodeURIComponent("companyName asc");

            const response = await apiCall(
                "TBIGSYSDB01_TBGARSystem",
                `/mstCompany?orderBy=${orderBy}`
            );

            return response.data;

        } catch (error) {
            throw error.cause?.errors?.[0] ?? error.message;
        }
    },

    GetddlProduct: async function () {
        try {
            const orderBy = encodeURIComponent("product asc");

            const response = await apiCall(
                "TBIGSYSDB01_TBiGSys",
                `/mstProduct?orderBy=${orderBy}`
            );
            return response
        } catch (error) {
            throw error.cause?.errors?.[0] ?? error.message;
        }
    },

    GetHardCopyBAUKBySOnumber: async function (soNumber) {
        try {
            const response = await apiCall(
                "NewBAPS",
                `/BAUKReview/Receive?SONumber=${encodeURIComponent(soNumber)}`,
                "GET"
            );
            return response
        } catch (error) {
            throw error.cause?.errors?.[0] ?? error.message;
        }
    },
    GetActionList: async function (CurrentActivityName, ModuleName) {
        try {
            const response = await apiCall(
                "NewBAPS",
                `/Action/ActionList?CurrentActivityName=${encodeURIComponent(CurrentActivityName)}&ModuleName=${encodeURIComponent(ModuleName)}`,
                "GET"
            );
            return response
        } catch (error) {
            throw error.cause?.errors?.[0] ?? error.message;
        }
    },
    ExportNewBAPSExcel: function () {
        try {
            const params = new URLSearchParams({
                Customer: $("#fsCustomer").val() || '',
                SiteIDCompany: $("#tbSiteIDCompany").val() || '',
                SONumber: $("#tbSONumber").val() || '',
                CompanyID: $("#fsCompany").val() || '',
                ProductType: $("#fsProductType").val() || '',
                Status: $("#fsStatus").val() || ''
            });

            const url = `/RevenueAssurance/NewBAPS/BAUKReview/ExportExcelBAUKReview?${params.toString()}`;

            window.open(url, "_blank");

        } catch (error) {
            console.error("Export Excel Error:", error);
            alert(error?.message || "Failed to export Excel");
        }
    }
}
var ModalSubmit = {
    Save: async function (buttonElement) {
        var $form = $("#formBAUKReview");

        if (!$form.parsley().isValid()) {
            $form.parsley().validate();
            return;
        }

        var $rows = $("#tblDetailBAUKReview tbody tr");
        if ($rows.length === 0 || ($rows.length === 1 && $rows.find("td").text().trim() === "No Data Available")) {
            Swal.fire({
                icon: 'warning',
                title: 'Oops...',
                text: 'Tidak ada document untuk di-check.'
            });
            return;
        }

        var s = Spinner.Create(buttonElement);
        s.start();

        const params = {
            soNumber: $("#detailSONumber").text(),
            action: $("#ddlAction").val(),
            remarks: $("#txtRemark").val(),
            documentCheck: collectDocumentChecks(),
            bAUKReviewHardCopy: {
                picReceive: $("#picSerahTerima").val(),
                receiveDate: $("#tanggalSerahTerima").val() || null,
                actionID: $('input[name="actionStatus"]:checked').val() || 0,
                remark: $("#txtRemarkHardCopy").val()
            }
        };

        function collectDocumentChecks() {
            var checks = [];

            $('#tblDetailBAUKReview tbody tr').each(function () {
                var row = $(this);

                var selectedRadio = row.find('input[type=radio]:checked');
                if (selectedRadio.length === 0) return;

                var docId = selectedRadio.data('id');
                var checkListName = selectedRadio.val();
                var checkListType = 0;

                switch (checkListName) {
                    case "improper": checkListType = 1; break;
                    case "uncompleted": checkListType = 2; break;
                    case "wrongUpload": checkListType = 3; break;
                    case "other": checkListType = 4; break;
                }

                var item = {
                    DocumentId: parseInt(docId),
                    CheckListType: checkListType,
                    Remark: row.find('.txt-remark').val()
                };

                checks.push(item);
            });

            return checks;
        }

        try {
            const response = await apiCall(
                "NewBAPS",
                "/BAUKReview/BAUKReviewRequest/Create",
                "POST",
                params
            );

            if (response.statusCode === 200) {
                Swal.fire({
                    icon: 'success',
                    title: 'Success!',
                    text: 'Data has been successfully saved.'
                }).then(() => {
                    $('#mdlBAUKReviewSave').modal('hide');
                    location.reload();
                });
            } else {
                Swal.fire({
                    icon: 'error',
                    title: 'Failed',
                    text: response.message || 'Failed to save data.'
                });
            }
        } catch (err) {
            console.error(err);
            Swal.fire({
                icon: 'error',
                title: 'Error',
                text: err.message || 'Error.'
            });
        } finally {
            s.stop();
        }
    }
};

var Control = {
    Init: function () {
        Table.Init();
        Search.Init();

        Binding.Customer();
        Binding.Company();
        Binding.ProductType();
        Binding.Status();
        $('#mdlBAUKReviewSave').on('hidden.bs.modal', function () {
            $('#ddlAction').val(null).trigger('change');
            $('#txtRemark').val('');
            $('#formBAUKReview').parsley().reset();
            $("input[name='actionStatus']").prop("checked", false);
        });

        $('#btSubmit').on('click', function (e) {
            e.preventDefault();
            Binding.ActionList();
            var CustomerID = $("#detailCustomer").text();
            var remarks = Table.FillRemarkApproval();
            if (remarks.trim() !== "") {
                $('#mdlBAUKReviewSave').on('shown.bs.modal', function () {
                    $('#ddlAction').val('3').trigger('change');
                    $('#ddlAction').prop('disabled', true);
                });
            } else {
                $('#mdlBAUKReviewSave').on('shown.bs.modal', function () {
                    $('#ddlAction').val('').trigger('change');
                    $('#ddlAction').prop('disabled', false);
                });
            }
            if (CustomerID == "SMART8" || CustomerID == "SMART" || CustomerID == "HCPT" || CustomerID == "M8") {
                $("#statusReviewBAUKHardcopy").show();
                Binding.HardCopyBAUK();
            } else {
                $("#statusReviewBAUKHardcopy").hide();
            }
        });

        $('#btBack').on('click', function () {
            $('#detail-section').fadeOut(150, function () {
                $('#filter-section, #result-section').fadeIn(200);
            });
            Table.LoadData();
        });

        $("#btTrxSave").off("click").on("click", function (e) {
            console.log('hit trx')
            e.preventDefault();

            ModalSubmit.Save(this);
        });
    }
};

$(document).ready(function () {
    $('#search-banner').show();
    $('#result-section').hide();
    $('#formBAUKReview').parsley({
        errorClass: 'is-invalid',
        successClass: 'is-valid',
        errorsWrapper: '<div class="invalid-feedback"></div>',
        errorTemplate: '<div></div>',
        classHandler: function (ParsleyField) {
            return ParsleyField.$element;
        }
    });

    Control.Init();
});