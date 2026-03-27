function CreateTable({
    apiType,
    endpoint,
    tableId,
    columns,
    filter = null,
    order = null,
    excelCall = null,
    footerCallback = null,
    fnDrawCallback = null,
    fnPreDrawCallback = null,
    columnDefs = null,
    serverSide = true,
    data = [],
    scrollX = true,
    dom = null,
    buttons = null
}) {
    if (typeof API_URLS === 'undefined') {
        throw new Error('Konfigurasi API_URLS tidak ditemukan. Pastikan sudah di-render dari Razor View.');
    }

    apiType = apiType.toLowerCase();
    const baseUrl = normalizedApiUrls[apiType];
    if (!baseUrl) {
        throw new Error("Tipe API tidak valid:" + apiType);
    }

    const fullUrl = baseUrl + endpoint;

    const mappedColumns = columns.map(col => {
        if (typeof col === 'string') {
            return { data: col };
        }

        return {
            data: col.data,
            render: col.render || undefined
        };
    });

    const defaultButtons = [
        {
            text: '<span class="d-flex align-items-center gap-1"><i class="bx bxs-file-export"></i> <span class="d-none d-sm-inline-block">Export</span></span>',
            titleAttr: 'Export to Excel',
            className: 'btn btn-outline-primary',
            action: function (e, dt, node, config) {
                if (typeof excelCall === 'function') {
                    excelCall();
                }
            }
        },
        {
            extend: 'colvis',
            className: 'btn btn-outline-secondary',
            text: '<span class="d-flex align-items-center gap-1"><i class="bx bx-columns"></i> <span class="d-none d-sm-inline-block">Column</span></span>',
            titleAttr: 'Show / Hide Columns'
        }
    ];

    const table = $(`${tableId}`).DataTable({
        scrollX: scrollX,
        autoWidth: false,
        processing: true,
        deferRender: true,
        scrollY: 400,
        scrollCollapse: true,
        orderCellsTop: true,
        serverSide: serverSide,
        paging: true,
        lengthMenu: [[10, 50, 100], ['10', '50', '100']],
        destroy: true,
        language: {
            "emptyTable": "No data available in table",
            paginate: {
                next: '<i class="bx bx-chevron-right scaleX-n1-rtl icon-sm"></i>',
                previous: '<i class="bx bx-chevron-left scaleX-n1-rtl icon-sm"></i>'
            }
        },
        fixedColumns: {
            leftColumns: 2
        },
        order: order || [],
        dom: dom,
        buttons: buttons || defaultButtons,
        ajax: serverSide ? {
            url: fullUrl,
            type: 'POST',
            contentType: 'application/json',
            xhrFields: {
                withCredentials: true
            },
            data: function (d) {
                const filterData = (typeof filter === 'function') ? filter() : {};
                return JSON.stringify({
                    ...d,
                    ...filterData
                });
            },
            dataSrc: 'data',
            dataFilter: function (rawData) {
                const json = JSON.parse(rawData);

                if (Array.isArray(json?.data)) {
                    return JSON.stringify({
                        draw: 0,
                        recordsTotal: json.data.length,
                        recordsFiltered: json.data.length,
                        data: json.data
                    });
                }

                const dtData = json?.data;

                if (dtData && Array.isArray(dtData.data)) {
                    return JSON.stringify({
                        draw: dtData.draw ?? 0,
                        recordsTotal: dtData.recordsTotal ?? 0,
                        recordsFiltered: dtData.recordsFiltered ?? 0,
                        data: dtData.data
                    });
                }

                return JSON.stringify({
                    draw: 0,
                    recordsTotal: 0,
                    recordsFiltered: 0,
                    data: []
                });
            }
        } : undefined,
        data: serverSide ? undefined : data,

        columns: mappedColumns,
        columnDefs: columnDefs || [],
        dom: "<'row'<'col-md-6 col-sm-12'l><'col-md-6 col-sm-12 text-end'<'d-flex flex-column align-items-end'<'dt-buttons-wrap mb-2'B><f>>>>" +
            "r<'table-scrollable't>" +
            "<'row'<'col-md-5 col-sm-12'i><'col-md-7 col-sm-12 text-end'p>>",
        footerCallback: footerCallback || undefined,
        fnDrawCallback: fnDrawCallback || undefined,
        fnPreDrawCallback: fnPreDrawCallback || undefined
    });

    // Post-init Sneat Pro class cleanup (matches Sneat Pro template pattern)
    setTimeout(() => {
        [
            { selector: `${tableId}_wrapper .dt-buttons .btn`, classToRemove: 'btn-secondary' },
            { selector: `${tableId}_wrapper .dt-search .form-control`, classToRemove: 'form-control-sm' },
            { selector: `${tableId}_wrapper .dt-length .form-select`, classToRemove: 'form-select-sm' },
            { selector: `${tableId}_wrapper .dt-layout-table`, classToRemove: 'row mt-2' },
            { selector: `${tableId}_wrapper .dt-layout-end`, classToAdd: 'mt-0' },
            { selector: `${tableId}_wrapper .dt-layout-start`, classToAdd: 'mt-0' },
        ].forEach(({ selector, classToRemove, classToAdd }) => {
            document.querySelectorAll(selector).forEach(el => {
                if (classToRemove) classToRemove.split(' ').forEach(c => el.classList.remove(c));
                if (classToAdd) classToAdd.split(' ').forEach(c => el.classList.add(c));
            });
        });
    }, 100);

    window._activeDataTables = window._activeDataTables || [];
    window._activeDataTables = window._activeDataTables.filter(dt => {
        return dt.table().node() !== $(tableId)[0];
    });
    window._activeDataTables.push(table);
    if (!window._resizeHandlerBound) {
        $(window).on('resize', function () {
            window._activeDataTables.forEach(dt => {
                if ($.fn.dataTable.isDataTable(dt.table().node())) {
                    dt.columns.adjust().responsive?.recalc?.();
                }
            });
        });
        window._resizeHandlerBound = true;
    }
    let searchDelayTimer;
    $(`${tableId}_filter input`)
        .off()
        .on('keyup', function () {
            const query = this.value;
            clearTimeout(searchDelayTimer);
            searchDelayTimer = setTimeout(function () {
                table.search(query).draw();
            }, 500);
        });

    return table;
}

function ColumnBuilder(cols) {
    return cols.map(col => {
        if (typeof col === 'string') {
            return { data: col };
        }

        const { data, render, type } = col;

        if (render) return { data, render };

        switch (type) {
            case 'currency':
                return {
                    data,
                    render: d => Common.Format.FormatCurrency(d)
                };
            case 'active':
                return {
                    data,
                    render: d => d == true ? "Active" : "InActive"
                };
            case 'datetime':
                return {
                    data,
                    render: d => Common.Format.ConvertJSONDateTime(d)
                };

            case 'actions':
                return {
                    data: null,
                    orderable: false,
                    searchable: false,
                    render: (data, type, row) => {
                        const buttons = col.buttons.map(btn => {
                            const visible = btn.showIf ? btn.showIf(row) : true;
                            if (!visible) return '';

                            const iconHtml = btn.icon || btn.label;
                            const title = btn.title || btn.label;

                            return `<button 
                                        class="btn btn-sm ${btn.className || 'btn-secondary'} action-btn" 
                                        data-action="${btn.label.toLowerCase()}" 
                                        data-id="${row.id}" 
                                        title="${title}" 
                                        aria-label="${title}">
                                        ${iconHtml}
                                    </button>`;
                        }).filter(Boolean);

                        return `<div class="d-flex justify-content-center gap-2">${buttons.join('')}</div>`;
                    }

                };

            default:
                return { data };
        }
    });
}

