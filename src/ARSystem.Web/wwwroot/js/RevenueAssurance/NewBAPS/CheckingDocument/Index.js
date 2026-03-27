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
                emptyTable: "No data available in table",
                processing: "Loading data...",
                search: "Search:",
                lengthMenu: "Show _MENU_ entries"
            },
            buttons: [
                {
                    extend: 'copy',
                    className: 'ar-dt-button-copy',
                    exportOptions: { columns: ':visible' },
                    text: '<i class="fa-regular fa-clone"></i> Copy',
                    titleAttr: 'Copy'
                },
                {
                    text: '<i class="fa-regular fa-file-excel"></i> Excel',
                    titleAttr: 'Export to Excel',
                    className: 'ar-dt-button-excel',
                    action: function () {
                        API.ExportNewBAPSExcel();
                    }
                },
                {
                    extend: 'colvis',
                    className: 'ar-dt-button-columns',
                    text: '<i class="fa fa-columns"></i> Column',
                    titleAttr: 'Show / Hide Columns'
                }
            ],
            dom:
                "<'row'<'col-md-6 col-sm-12'l><'col-md-6 col-sm-12 text-end'<'d-flex flex-column align-items-end'<'dt-buttons-wrap mb-2'B><f>>>>" +
                "r<'table-scrollable't>" +
                "<'row'<'col-md-5 col-sm-12'i><'col-md-7 col-sm-12 text-end'p>>",

            ajax: async function (data, callback, settings) {
                try {
                    let columnNames = ["soNumber", "customer", "siteID", "siteName", "customerSiteID", "siteNameCustomer", "companyID", "siro", "stipNumber", "stipCategory", "mlaNumber", "mlaDate", "baukDate", "foLength"];

                    let columnsPayload = columnNames.map(c => ({
                        data: c,
                        name: "",
                        searchable: true,
                        orderable: true,
                        search: { value: "", regex: false }
                    }));
                    let payload = {
                        "draw": data.draw,
                        "start": data.start,
                        "length": data.length,
                        "search": data.search,
                        "order": data.order.map(o => ({ column: o.column, dir: o.dir })),
                        "columns": columnsPayload,
                        "customer": $("#fsCustomer").val() || "",
                        "siteIDCompany": $("#tbSiteIDCompany").val() || "",
                        "soNumber": $("#tbSONumber").val() || "",
                        "companyID": $("#fsCompany").val() || "",
                        "productType": $("#fsProductType").val() || "",
                        "status": $("#fsStatus").val() || ""
                    }
                    
                    const response = await apiCall("NewBAPS", "/CheckingDocument/Grid", "POST", payload);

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
                { data: "soNumber", width: "120px" },
                { data: "customer", width: "150px" },
                { data: "siteID", width: "100px" },
                { data: "siteName", width: "200px" },
                { data: "customerSiteID", width: "120px" },
                { data: "siteNameCustomer", width: "200px" },
                { data: "companyID", width: "120px" },
                { data: "siro", width: "100px" },
                { data: "stipNumber", width: "120px" },
                { data: "stipCategory", width: "120px" },
                { data: "mlaNumber", width: "120px" },
                { data: "mlaDate", width: "100px" },
                { data: "baukDate", width: "100px" },
                { data: "foLength", visible: false }
            ],

            columnDefs: [
                {
                    targets: 0,
                    render: function (data, type, row, meta) {
                        return `
                    <div class="btn-group" role="group">
                        <button type="button" class="btn btn-primary btn-sm" onclick='Table.EditRecord(${JSON.stringify(row)})' title="Edit">
                            <i class="fa fa-edit"></i>
                        </button>
                    </div>
                `;
                    }
                },
                {
                    targets: [12], // mlaDate
                    render: function (data, type, row) {
                        if (!data) return "";
                        if (type === 'display' || type === 'filter') {
                            const date = new Date(data);
                            const day = String(date.getDate()).padStart(2, '0');
                            const month = String(date.getMonth() + 1).padStart(2, '0');
                            const year = date.getFullYear();
                            return `${day}-${month}-${year}`;
                        }
                        return data; 
                    }
                },
                {
                    targets: [13], // baukDate
                    render: function (data, type, row) {
                        if (!data) return "";
                        if (type === 'display' || type === 'filter') {
                            const date = new Date(data);
                            const day = String(date.getDate()).padStart(2, '0');
                            const month = String(date.getMonth() + 1).padStart(2, '0');
                            const year = date.getFullYear();
                            return `${day}-${month}-${year}`;
                        }
                        return data; 
                    }
                }

            ]
        });
    },

    LoadData: function () {
        if (this.dataTable) {
            this.dataTable.ajax.reload(null, true);
        } else {
            this.Init();
        }
    }
    ,
    ShowLoading: function(show) {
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

        $("#tblDetailCheckingDocument tbody tr").each(function (i) {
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
        $('#filter-section, #result-section').hide();
        $('#detail-section').show();
        try {
            const documentList = await apiCall(
                "NewBAPS",
                `/CheckingDocument/DocumentList/${rowData.soNumber}/${rowData.siteID}/${rowData.customer}`,
                "GET"
            );

            const AditionalDocsResponse = await apiCall(
                "NewBAPS",
                `/CheckingDocument/DocumentList/getDocumentSupport/?companyId=${encodeURIComponent(rowData.detailCompany)}&siteId=${encodeURIComponent(rowData.detailSiteID)}`,
                "GET"
            );

            const AditionalDocs = AditionalDocsResponse?.data || [];

            const formatDate = (dateStr) => {
                if (!dateStr) return '';
                const date = new Date(dateStr);
                const day = String(date.getDate()).padStart(2, '0');
                const month = String(date.getMonth() + 1).padStart(2, '0');
                const year = date.getFullYear();
                return `${day}-${month}-${year}`;
            };

            const fillForm = (data) => {
                Object.entries({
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
                    detailBAUKDate: formatDate(data.baukDate),
                    detailBAUKNumber: data.baukNumber || '',
                    detailMLADate: formatDate(data.mlaDate),
                    detailMLANumber: data.mlaNumber,
                    detailStartLeaseDate: data.startLeaseDate || '',
                    detailFOLength: data.foLength || ''
                }).forEach(([id, value]) => $(`#${id}`).text(value));
            };

            fillForm(rowData);
            const renderTable = (selector, rows, rowTemplate) => {
                $(selector + " tbody").remove();
                const tbody = $("<tbody></tbody>");

                if (Array.isArray(rows) && rows.length > 0) {
                    rows.forEach(row => tbody.append(rowTemplate(row)));
                } else {
                    tbody.append(`
                <tr>
                    <td colspan="10" class="text-center">No Data Available</td>
                </tr>
            `);
                }

                $(selector).append(tbody);
            };

            renderTable("#tblDetailCheckingDocument", documentList.data, (doc) => `
            <tr>
                <td class="text-center">
                    <a href="${doc.linkFile}" target="_blank">${doc.fileName}</a>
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
                    <input type="text" class="txt-remark" id="remark-${doc.id}" 
                        value="${doc.remarks || ""}" ${doc.other ? "" : "disabled"}>
                </td>
                <td>${doc.description || ""}</td>
            </tr>
        `);

            $(document).off("change", ".form-check-input").on("change", ".form-check-input", function () {
                const id = $(this).data("id");
                const $remarkInput = $(`#remark-${id}`);

                if ($(this).is(":checked") && $(this).val() === "other") {
                    $remarkInput.prop("disabled", false);
                } else if ($(this).is(":checked")) {
                    $remarkInput.prop("disabled", true).val("");
                }
            });

            if (AditionalDocs.length === 0) {
                renderTable("#tblDetailAditional", [], () => `
                <tr>
                    <td colspan="2" class="text-center">No Data Available</td>
                </tr>
            `);
            } else {
                renderTable("#tblDetailAditional", AditionalDocs, doc => `
                <tr>
                    <td class="text-center">${doc.no}</td>
                    <td>${doc.name}</td>
                </tr>
            `);
            }
        } catch {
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
                    `<option value="${customer.operatorId}">${customer.operator}</option>`
                );
            });

            $customerSelect.select2({ placeholder: "Select Customer", width: "100%" });
        }).catch(error => {
            console.error('Error loading customers:', error);
            alert(error);
        });
    },

    ActionList: async function () {
        var currentActivity = $("#fsStatus").val();
        var customerID = $("#detailCustomer").text();

        API.GetActionList(currentActivity, customerID).then(ResponseAPI => {
            const $ddl = $('#ddlAction');
            $ddl.empty().append('<option value="">-- Select Action --</option>');

            if (ResponseAPI.data && ResponseAPI.data.length > 0) {
                ResponseAPI.data.forEach(action => {
                    $ddl.append(
                        `<option value="${action.value}">${action.text}</option>`
                    );
                });
            } else {
                $ddl.append('<option value="">(No Action Available)</option>');
            }

        }).catch(error => {
            console.error('Error loading action list:', error);
            alert(error);
        });
    },
   
    Company: async function () {
        var companyGroup = $('#companyGroupSelect option:selected');
        var companyText = companyGroup.text();

        API.GetddlCompany().then(ResponseAPI => {
            const $companySelect = $('#fsCompany');
            $companySelect.empty().append('<option value="">Select Company</option>');
            
            ResponseAPI.forEach(company => {
                console.log('Company:', company);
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
                { id: 13, text: 'Ready To Process' },
                { id: 14, text: 'Approved' },
                { id: 0, text: 'Reject' }
            ];

            const $statusSelect = $('#fsStatus');
            $statusSelect.empty().append('<option value="">Select Status</option>');

            statuses.forEach(s => {
                $statusSelect.append(`<option value="${s.id}">${s.text}</option>`);
            });

            $statusSelect.val(13);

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
            console.error("Gagal load HardCopyBAUK:", error);
        }
    }

};

var Search = {
    Init: function () {
        $('#btSearch').on('click', function () {
            window._searchSpinner = Spinner.Create(this);
            window._searchSpinner.start();
            try {
                var companyGroup = $('#companyGroupSelect option:selected');
                var companyText = companyGroup.text();
                const customer = $('#fsCustomer').val();
                const SONumber = $('#tbSONumber').val();

                var company = $('#fsCompany').val();
                /*if ((companyText === "UMU" || companyText === "PKP") && (company === null || company === undefined || company === "")) {*/
                if (company === null || company === undefined || company === "") {
                    Swal.fire({
                        icon: 'warning',
                        title: 'Peringatan',
                        text: 'Silakan pilih company terlebih dahulu!'
                    });
                    window._searchSpinner.stop();
                    return;
                }

                if ((customer === "" && SONumber === "")) {
                    Swal.fire({
                        icon: 'warning',
                        title: 'Peringatan',
                        text: 'Silakan pilih customer terlebih dahulu!'
                    });
                    window._searchSpinner.stop();
                    return;
                }

                $('#search-banner').slideUp(200, function () {
                    $('#result-section').slideDown(200);
                });

                Table.LoadData();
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

        $('#btReset').on('click', function () {
            var s = Spinner.Create(this);
            s.start();
            $('#formSearch')[0].reset();
            $('#fsCustomer').val(null).trigger('change');
            $('#fsCompany').val(null).trigger('change');
            $('#fsProductType').val("0").trigger('change');
            $('#fsStatus').val(13).trigger('change');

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
            const response = await apiCall("TBIGSYSDB01_TBGARSystem", "/mstOperator");
            return response
        } catch (error) {
            throw error.cause?.errors?.[0] ?? error.message;
        }
    },

    GetddlCompany: async function () {
        try {
            const response = await apiCall("TBIGSYSDB01_TBGARSystem", "/mstCompany");
            var companyGroup = $('#companyGroupSelect option:selected');
            var companyText = companyGroup.text();
/*            var companyText = "UMU"*/
            let filteredData = response.data;

            if (companyText === "UMU") {
                filteredData = response.data.filter(item => item.companyGroupID === 2);
            } else if (companyText === "PKP") {
                filteredData = response.data.filter(item => item.companyGroupID === 3);
            } else {
                filteredData = response.data;
            }

            return filteredData;
        } catch (error) {
            throw error.cause?.errors?.[0] ?? error.message;
        }
    },

    GetddlProduct: async function () {
        try {
            const response = await apiCall("TBIGSYSDB01_TBGARSystem", "/mstProduct");
            return response
        } catch (error) {
            throw error.cause?.errors?.[0] ?? error.message;
        }
    },

    GetHardCopyBAUKBySOnumber: async function (soNumber) {
        try {
            const response = await apiCall(
                "NewBAPS",
                `/CheckingDocument/Receive?SONumber=${encodeURIComponent(soNumber)}`,
                "GET"
            );
            return response
        } catch (error) {
            throw error.cause?.errors?.[0] ?? error.message;
        }
    },
    GetActionList: async function (currentActivity, customerID) {
        try {
            const response = await apiCall(
                "NewBAPS",
                `/Action/ActionList?currentActivity=${encodeURIComponent(currentActivity)}&customerID=${encodeURIComponent(customerID)}`,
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

            const url = `/RevenueAssurance/BAPSNew/CheckingDocument/ExportExcelCheckingDocument?${params.toString()}`;

            window.open(url, "_blank");

        } catch (error) {
            console.error("Export Excel Error:", error);
            alert(error?.message || "Gagal export Excel");
        }
    }
}
var ModalSubmit = {
    Save: async function () {
        var s = Spinner.Create(this);
        s.start();

        var $form = $("#formCheckingDoc");
        if (!$form.parsley().isValid()) {
            $form.parsley().validate(); 
            return;
        }

        var $rows = $("#tblDetailCheckingDocument tbody tr");
        if ($rows.length === 0 || ($rows.length === 1 && $rows.find("td").text().trim() === "No Data Available")) {
            Swal.fire({
                icon: 'warning',
                title: 'Oops...',
                text: 'Tidak ada document untuk di-check.'
            });
            s.stop();
            return;
        }

        const params = {
            CustomerID: $("#detailCustomer").text(),
            SoNumber: $("#detailSONumber").text(),
            SiteID: $("#detailSiteID").text(),
            Action: $("#ddlAction").val(),
            mstRAActivityID: $("#ddlAction").val(),
            Remarks: $("#txtRemark").val(),
            ValidationRemarks: $("#txtRemark").val(),
            ValidationAction: "Submit",
            CompanyAlias: $("#detailCompany").text(),
            DocumentCheck: collectDocumentChecks(),
            Email: {
                soNumber: $("#detailSONumber").text(), 
                customerSiteID: $("#detailCustomerSiteID").text(), 
                customerSiteName: $("#detailCustomerSiteName").text(), 
                customerName: $("#detailCustomer").text(),
                company: $("#detailCompany").text(),
                product: $("#detailProduct").text(),
                statusName: $("#ddlAction").text(),
                remark: $("#txtRemark").val(),
            }
        };

        function collectDocumentChecks() {
            var checks = [];

            $('#tblDetailCheckingDocument tbody tr').each(function () {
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
                    SoNumber: $("#detailSONumber").text(),
                    CheckListType: checkListType,
                    CheckListName: checkListName,
                    Remark: row.find('.txt-remark').val()
                };

                checks.push(item);
            });

            return checks;
        }

        try {
            const response = await apiCall(
                "NewBAPS",
                "/CheckingDocument/CheckingDocumentRequest/Create",
                "POST",
                params
            );

            if (response.statusCode === 200) {
                Swal.fire({
                    icon: 'success',
                    title: 'Berhasil!',
                    text: 'Data berhasil disimpan.'
                }).then(() => {
                    $('#mdlTrxCheckingDocSave').modal('hide');
                    location.reload();
                });
            } else {
                Swal.fire({
                    icon: 'error',
                    title: 'Gagal',
                    text: response.message || 'Gagal menyimpan data.'
                });
            }
        } catch (err) {
            console.error(err);
            Swal.fire({
                icon: 'error',
                title: 'Error',
                text: err.message || 'Error tidak diketahui.'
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
        $('#mdlTrxCheckingDocSave').on('shown.bs.modal', function () {
            $('#ddlAction').val('0').trigger('change');
            $('#ddlAction').prop('disabled', true);
        });

        $('#btSubmit').on('click', function (e) {
            e.preventDefault();
            Binding.ActionList();
            var CustomerID = $("#detailCustomer").val();
            var remarks = Table.FillRemarkApproval();
            if (remarks.trim() !== "") {
                $('#mdlTrxCheckingDocSave').on('shown.bs.modal', function () {
                    $('#ddlAction').val('0').trigger('change');
                    $('#ddlAction').prop('disabled', true);
                });
            } else {
                $('#mdlTrxCheckingDocSave').on('shown.bs.modal', function () {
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
            $('#detail-section').hide();
            $('#filter-section, #result-section').show();
            Table.LoadData(); 
        });

        $("#btTrxSave").off("click").on("click", function (e) {
            e.preventDefault();
            ModalSubmit.Save();
        });
    }
};

$(document).ready(function () {
    $('#search-banner').show();
    $('#result-section').hide();
    $('#formCheckingDoc').parsley({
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