(() => {

    const Usuario = {
        tabla: null,

        init() {
            this.inicializarTabla();
            this.registrarEventos();
        },

        inicializarTabla() {
            this.tabla = new DataTable('#tblUsuario', {
                ajax: {
                    url: '/Usuario/ObtenerUsuarios',
                    dataSrc: ''
                },
                columns: [
                    { data: 'nombre', render: DataTable.render.text() },
                    { data: 'correo', render: DataTable.render.text() },
                    {
                        data: 'rol',
                        render: (data, type) => {
                            if (type !== 'display') {
                                return data;
                            }
                            const clase = data === 'Administrador' ? 'estado-admin' : 'estado-cliente';
                            return `<span class="estado ${clase}">${App.escapar(data)}</span>`;
                        }
                    },
                    {
                        data: null,
                        orderable: false,
                        className: 'celda-acciones',
                        render: (data, type, row) => `
                            <div class="acciones-tabla">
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
            $('#btnGuardarUsuario').on('click', () => Usuario.guardarUsuario());
            $('#btnEditarUsuario').on('click', () => Usuario.editarUsuario());

            $('#tblUsuario').on('click', '.btn-editar', function () {
                Usuario.cargarUsuario($(this).data('id'));
            });

            $('#tblUsuario').on('click', '.btn-eliminar', function () {
                Usuario.eliminarUsuario($(this).data('id'));
            });

            $('#modalCrearUsuario').on('hidden.bs.modal', () => App.limpiarFormulario($('#formCrearUsuario')));
        },

        guardarUsuario() {
            const form = $('#formCrearUsuario');
            App.enviarFormulario(form, () => {
                $('#modalCrearUsuario').modal('hide');
                Usuario.tabla.ajax.reload();
            });
        },

        cargarUsuario(id) {
            $.get(`/Usuario/ObtenerUsuarioPorId?id=${encodeURIComponent(id)}`, (usuario) => {
                if (!usuario) {
                    App.error('El usuario ya no existe.');
                    Usuario.tabla.ajax.reload();
                    return;
                }

                const form = $('#formEditarUsuario');
                App.limpiarFormulario(form);

                $('#IdEditar').val(usuario.id);
                $('#NombreEditar').val(usuario.nombre);
                $('#CorreoEditar').val(usuario.correo);
                $('#ContrasenaEditar').val('');
                $('#FkrolEditar').val(usuario.fkrol);

                $('#modalEditarUsuario').modal('show');
            });
        },

        editarUsuario() {
            const form = $('#formEditarUsuario');
            App.enviarFormulario(form, () => {
                $('#modalEditarUsuario').modal('hide');
                Usuario.tabla.ajax.reload();
            });
        },

        eliminarUsuario(id) {
            App.confirmar('¿Eliminar este usuario?', 'La persona ya no podrá iniciar sesión.', 'Eliminar usuario')
                .then((resultado) => {
                    if (resultado.isConfirmed) {
                        App.eliminar(`/Usuario/EliminarUsuario?id=${encodeURIComponent(id)}`, () => Usuario.tabla.ajax.reload());
                    }
                });
        }
    };

    $(document).ready(() => Usuario.init());

})();
