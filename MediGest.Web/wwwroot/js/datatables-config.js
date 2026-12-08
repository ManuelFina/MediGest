
document.addEventListener("DOMContentLoaded", function () {

    // Configuración común de DataTables para MediGest.
    const defaultLanguage = {
        decimal: ",",
        thousands: ".",
        processing: "Procesando...",
        search: "Buscar:",
        lengthMenu: "Mostrar _MENU_ registros",
        info: "Mostrando _START_ a _END_ de _TOTAL_ registros",
        infoEmpty: "Mostrando 0 a 0 de 0 registros",
        infoFiltered: "(filtrado de _MAX_ registros totales)",
        loadingRecords: "Cargando...",
        zeroRecords: "No se encontraron resultados",
        emptyTable: "No hay datos disponibles",
        paginate: {
            first: "Primero",
            previous: "Anterior",
            next: "Siguiente",
            last: "Último"
        },
        aria: {
            orderable: "Ordenar por esta columna",
            orderableReverse: "Invertir el orden de esta columna"
        }
    };

    // Inicializar solamente las tablas marcadas.
    const tables = document.querySelectorAll("table[data-datatable]");

    tables.forEach(function (table) {

        // Evitar inicializaciones duplicadas.
        if (DataTable.isDataTable(table)) {
            return;
        }

        const enableSearch =
            table.dataset.datatableSearch !== "false";

        const enableOrdering =
            table.dataset.datatableOrdering !== "false";

        const pageLength =
            Number(table.dataset.datatablePageLength) || 10;

        const options = {
            language: defaultLanguage,
            pageLength: pageLength,
            lengthMenu: [5, 10, 25, 50, 100],
            searching: enableSearch,
            ordering: enableOrdering,
            paging: true,
            info: true,
            autoWidth: false,
            order: [],
            layout: {
                topStart: "pageLength",
                topEnd: enableSearch ? "search" : null,
                bottomStart: "info",
                bottomEnd: "paging"
            }
        };

        // Las columnas de acciones no necesitan búsqueda ni ordenamiento.
        if (table.dataset.datatableActionsColumn === "true") {
            options.columnDefs = [
                {
                    targets: -1,
                    orderable: false,
                    searchable: false
                }
            ];
        }

        new DataTable(table, options);
    });

});
