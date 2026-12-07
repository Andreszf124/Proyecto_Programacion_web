const App = (() => {

    const token = $('input[name="__RequestVerificationToken"]').first().val();

    // Todas las peticiones AJAX envian el token antiforgery en el encabezado
    $.ajaxSetup({
        headers: { 'RequestVerificationToken': token }
    });

    const formatoColones = new Intl.NumberFormat('es-CR', {
        style: 'currency',
        currency: 'CRC',
        maximumFractionDigits: 0
    });

    return {
        idiomaTabla: {
            search: 'Buscar:',
            lengthMenu: 'Mostrar _MENU_ registros',
            info: 'Mostrando _START_ a _END_ de _TOTAL_ registros',
            infoEmpty: 'Sin registros para mostrar',
            infoFiltered: '(filtrado de _MAX_ registros)',
            zeroRecords: 'No se encontraron resultados',
            emptyTable: 'No hay registros todavía',
            loadingRecords: 'Cargando...',
            paginate: { first: 'Primera', previous: 'Anterior', next: 'Siguiente', last: 'Última' }
        },

        colones(monto) {
            return formatoColones.format(monto ?? 0);
        },

        fecha(valor) {
            return new Date(valor).toLocaleString('es-CR', { dateStyle: 'medium', timeStyle: 'short' });
        },

        escapar(texto) {
            return $('<div>').text(texto ?? '').html();
        },

        exito(mensaje) {
            return Swal.fire({ icon: 'success', title: 'Listo', text: mensaje, confirmButtonColor: '#6B2F8F' });
        },

        error(mensaje) {
            return Swal.fire({ icon: 'error', title: 'No se pudo completar', text: mensaje, confirmButtonColor: '#6B2F8F' });
        },

        confirmar(titulo, texto, textoBoton) {
            return Swal.fire({
                icon: 'warning',
                title: titulo,
                text: texto,
                showCancelButton: true,
                confirmButtonText: textoBoton,
                cancelButtonText: 'Cancelar',
                confirmButtonColor: '#B42335'
            });
        },

        mensajeDeError(xhr) {
            const json = xhr.responseJSON;

            if (json && json.mensaje) {
                return json.mensaje;
            }

            if (json && json.errors) {
                return Object.values(json.errors).flat().join(' ');
            }

            if (json && typeof json === 'object') {
                return Object.values(json).flat().join(' ');
            }

            return 'No se pudo conectar con el servidor. Intente de nuevo.';
        },

        // Envia un formulario por AJAX y muestra el resultado con el patron Respuesta
        enviarFormulario(form, alCompletar) {
            if (!form.valid()) {
                return;
            }

            $.ajax({
                url: form.attr('action'),
                type: 'POST',
                data: form.serialize(),
                success: (respuesta) => {
                    if (respuesta.esCorrecto) {
                        App.exito(respuesta.mensaje);
                        alCompletar();
                    }
                    else {
                        App.error(respuesta.mensaje);
                    }
                },
                error: (xhr) => App.error(App.mensajeDeError(xhr))
            });
        },

        eliminar(url, alCompletar) {
            $.ajax({
                url: url,
                type: 'DELETE',
                success: (respuesta) => {
                    if (respuesta.esCorrecto) {
                        App.exito(respuesta.mensaje);
                    }
                    else {
                        App.error(respuesta.mensaje);
                    }

                    alCompletar();
                },
                error: (xhr) => App.error(App.mensajeDeError(xhr))
            });
        },

        limpiarFormulario(form) {
            form[0].reset();
            form.validate().resetForm();
            form.find('.is-invalid').removeClass('is-invalid');
        }
    };
})();

if (window.DataTable) {
    DataTable.ext.errMode = () => App.error('No se pudieron cargar los datos de la tabla. Actualice la página e intente de nuevo.');
}
