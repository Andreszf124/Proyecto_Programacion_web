(() => {

    const Compra = {
        contenedor: null,
        seleccion: [],

        init() {
            this.contenedor = $('#compra');
            this.registrarEventos();
        },

        registrarEventos() {
            $('.asiento:not(.ocupado)').on('click', function () {
                Compra.alternarAsiento($(this));
            });

            $('#listaSeleccion').on('click', '.quitar-asiento', function () {
                const asiento = $(this).data('asiento');
                Compra.alternarAsiento($(`.asiento[data-asiento="${asiento}"]`));
            });

            $('#btnComprar').on('click', () => Compra.comprar());
        },

        alternarAsiento(boton) {
            const asiento = boton.data('asiento');
            const maximo = Number(this.contenedor.data('maximo'));

            if (this.seleccion.includes(asiento)) {
                this.seleccion = this.seleccion.filter(a => a !== asiento);
                boton.removeClass('seleccionado').attr('aria-pressed', 'false');
            }
            else {
                if (this.seleccion.length >= maximo) {
                    App.error(`Puede comprar como máximo ${maximo} asientos por compra.`);
                    return;
                }
                this.seleccion.push(asiento);
                boton.addClass('seleccionado').attr('aria-pressed', 'true');
            }

            this.actualizarResumen();
        },

        actualizarResumen() {
            const precio = Number(this.contenedor.data('precio'));
            const cantidad = this.seleccion.length;
            const lista = $('#listaSeleccion').empty();

            this.seleccion.forEach(asiento => {
                lista.append(`<li>${asiento}<button type="button" class="quitar-asiento" data-asiento="${asiento}" aria-label="Quitar asiento ${asiento}"><i class="bi bi-x"></i></button></li>`);
            });

            $('#resumenVacio').toggle(cantidad === 0);
            $('#cantidadSeleccion').text(cantidad);
            $('#totalCompra').text(App.colones(precio * cantidad));
            $('#btnComprar')
                .prop('disabled', cantidad === 0)
                .text(cantidad === 0 ? 'Comprar boletos' : `Comprar ${cantidad} ${cantidad === 1 ? 'boleto' : 'boletos'}`);
        },

        comprar() {
            $('#btnComprar').prop('disabled', true);

            $.ajax({
                url: '/Boleto/ComprarBoletos',
                type: 'POST',
                traditional: true,
                data: {
                    Fkevento: this.contenedor.data('id-evento'),
                    Asientos: this.seleccion
                },
                success: (respuesta) => {
                    if (respuesta.esCorrecto) {
                        App.exito(respuesta.mensaje).then(() => window.location.href = '/Boleto/MisBoletos');
                    }
                    else {
                        App.error(respuesta.mensaje).then(() => window.location.reload());
                    }
                },
                error: (xhr) => {
                    App.error(App.mensajeDeError(xhr));
                    $('#btnComprar').prop('disabled', false);
                }
            });
        }
    };

    $(document).ready(() => Compra.init());

})();
