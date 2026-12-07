(() => {

    const Evento = {
        tabla: null,

        init() {
            this.inicializarTabla();
            this.registrarEventos();
        },

        inicializarTabla() {
            this.tabla = new DataTable('#tblEvento', {
                ajax: {
                    url: '/Evento/ObtenerEventos',
                    dataSrc: ''
                },
                order: [[2, 'asc']],
                columns: [
                    {
                        data: 'banner',
                        orderable: false,
                        render: (data, type, row) => `<img class="miniatura-banner" src="${App.escapar(data)}" alt="Banner de ${App.escapar(row.nombre)}" />`
                    },
                    { data: 'nombre', render: DataTable.render.text() },
                    {
                        data: 'fecha',
                        render: (data, type) => type === 'display' ? App.fecha(data) : data
                    },
                    { data: 'lugar', render: DataTable.render.text() },
                    {
                        data: 'precio',
                        render: (data, type) => type === 'display' ? App.colones(data) : data
                    },
                    {
                        data: 'boletosVendidos',
                        render: (data, type, row) => {
                            if (type !== 'display') {
                                return data;
                            }
                            const clase = row.vendido ? 'estado-vendido' : 'estado-disponible';
                            return `<span class="estado ${clase}">${data} / ${row.capacidad}</span>`;
                        }
                    },
                    {
                        data: null,
                        orderable: false,
                        className: 'celda-acciones',
                        render: (data, type, row) => `
                            <div class="acciones-tabla">
                                <a class="btn-accion btn-accion-ver" href="/Evento/Detalle/${row.id}" title="Ver detalle" aria-label="Ver detalle de ${App.escapar(row.nombre)}">
                                    <i class="bi bi-eye"></i>
                                </a>
                                <button type="button" class="btn-accion btn-accion-editar btn-editar" data-id="${row.id}" title="Editar" aria-label="Editar ${App.escapar(row.nombre)}">
                                    <i class="bi bi-pencil"></i>
                                </button>
                                <button type="button" class="btn-accion btn-accion-eliminar btn-eliminar" data-id="${row.id}" title="Eliminar" aria-label="Eliminar ${App.escapar(row.nombre)}">
                                    <i class="bi bi-trash3"></i>
                                </button>
                            </div>`
                    }
                ],
                language: App.idiomaTabla
            });
        },

        registrarEventos() {
            $('#btnGuardarEvento').on('click', () => Evento.guardarEvento());
            $('#btnEditarEvento').on('click', () => Evento.editarEvento());

            $('#tblEvento').on('click', '.btn-editar', function () {
                Evento.cargarEvento($(this).data('id'));
            });

            $('#tblEvento').on('click', '.btn-eliminar', function () {
                Evento.eliminarEvento($(this).data('id'));
            });

            $('.campo-banner').on('input', function () {
                Evento.actualizarVistaPrevia($(this));
            });

            $('#modalCrearEvento').on('hidden.bs.modal', () => App.limpiarFormulario($('#formCrearEvento')));
        },

        actualizarVistaPrevia(campo) {
            const imagen = campo.closest('form').find('.banner-previa');
            imagen.attr('src', campo.val() || '/img/eventos/jazz.svg');
        },

        guardarEvento() {
            const form = $('#formCrearEvento');
            App.enviarFormulario(form, () => {
                $('#modalCrearEvento').modal('hide');
                Evento.tabla.ajax.reload();
            });
        },

        cargarEvento(id) {
            $.get(`/Evento/ObtenerEventoPorId?id=${encodeURIComponent(id)}`, (evento) => {
                if (!evento) {
                    App.error('El evento ya no existe.');
                    Evento.tabla.ajax.reload();
                    return;
                }

                const form = $('#formEditarEvento');
                App.limpiarFormulario(form);

                $('#IdEditar').val(evento.id);
                $('#NombreEditar').val(evento.nombre);
                $('#PrecioEditar').val(evento.precio);
                $('#FechaEditar').val(evento.fecha.substring(0, 16));
                $('#LugarEditar').val(evento.lugar);
                $('#DescripcionEditar').val(evento.descripcion);
                $('#BannerEditar').val(evento.banner);
                Evento.actualizarVistaPrevia($('#BannerEditar'));

                $('#modalEditarEvento').modal('show');
            });
        },

        editarEvento() {
            const form = $('#formEditarEvento');
            App.enviarFormulario(form, () => {
                $('#modalEditarEvento').modal('hide');
                Evento.tabla.ajax.reload();
            });
        },

        eliminarEvento(id) {
            App.confirmar('¿Eliminar este evento?', 'El evento dejará de mostrarse y no se puede recuperar.', 'Eliminar evento')
                .then((resultado) => {
                    if (resultado.isConfirmed) {
                        App.eliminar(`/Evento/EliminarEvento?id=${encodeURIComponent(id)}`, () => Evento.tabla.ajax.reload());
                    }
                });
        }
    };

    $(document).ready(() => Evento.init());

})();
