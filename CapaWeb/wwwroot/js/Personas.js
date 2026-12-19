
let tablaData = null;
let idEditar = 0;
let pickerFecha = null;

function escaparHtml(texto) {
    return $('<div>').text(texto ?? '').html();
}

function manejarSesionExpirada() {
    Toast.fire({ icon: 'warning', title: 'Su sesión ha expirado. Redirigiendo al inicio de sesión...' });
    setTimeout(() => window.location.replace('/Auth/Login'), 1500);
}

$(function () {
    pickerFecha = flatpickr('#txtFecha', {
        dateFormat: 'd/m/Y',
        defaultDate: 'today',
        maxDate: 'today',
        allowInput: false,
        locale: 'es'
    });

    inicializarTablaPersonas();
});

function inicializarTablaPersonas() {
    tablaData = $('#tbData').DataTable({
        responsive: true,
        serverSide: true,
        processing: true,
        ajax: {
            url: '/Personas/ListarPersonasPaginado',
            type: 'POST',
            contentType: 'application/json; charset=utf-8',
            dataType: 'json',
            data: function (d) {
                return JSON.stringify({
                    Draw: d.draw,
                    Omitir: d.start,
                    TamanoPagina: d.length,
                    Buscar: d.search.value || ''
                });
            },
            dataSrc: function (json) {
                if (!json || !json.Estado) {
                    Toast.fire({
                        icon: json?.Valor || 'warning',
                        title: json?.Mensaje || 'No fue posible listar las personas.'
                    });
                }

                const total = json?.recordsTotal || 0;
                const filtrados = json?.recordsFiltered || 0;

                $('#lblTotalPersonas').text(total);
                if (filtrados !== total) {
                    $('#lblFiltradosPersonas').text(filtrados);
                    $('#badgeFiltrados').removeClass('d-none');
                } else {
                    $('#badgeFiltrados').addClass('d-none');
                }

                return json?.data || [];
            },
            error: function (xhr) {
                if (xhr.status === 401) {
                    manejarSesionExpirada();
                    return;
                }
                Toast.fire({ icon: 'error', title: 'Error de comunicación al cargar las personas.' });
            }
        },
        columns: [
            {
                data: null,
                render: function (data) {
                    const esMasculino = data.Sexo === 'M';
                    const avatarClass = esMasculino
                        ? 'bg-primary-subtle text-primary'
                        : 'bg-danger-subtle text-danger';
                    const icono = esMasculino ? 'fa-mars' : 'fa-venus';
                    const nombre = escaparHtml(`${data.Nombres || ''} ${data.Apellidos || ''}`.trim());
                    const direccion = escaparHtml(data.Direccion || 'Sin dirección registrada');

                    return `
                        <div class="d-flex align-items-center gap-3">
                            <span class="d-inline-flex align-items-center justify-content-center rounded-circle flex-shrink-0 ${avatarClass}"
                                  style="width: 38px; height: 38px;">
                                <i class="fas ${icono}"></i>
                            </span>
                            <div class="min-w-0">
                                <div class="fw-semibold text-truncate">${nombre}</div>
                                <div class="small text-body-secondary text-truncate">
                                    <i class="fas fa-map-marker-alt me-1 opacity-75"></i>${direccion}
                                </div>
                            </div>
                        </div>`;
                }
            },
            {
                data: null,
                render: function (data) {
                    const ci = escaparHtml(data.NroCi || '-');
                    const celular = escaparHtml(data.Celular || 'Sin celular');

                    return `
                        <div class="d-flex flex-column gap-1">
                            <span class="fw-semibold">
                                <i class="fas fa-id-card text-primary me-1"></i>${ci}
                            </span>
                            <span class="small text-body-secondary">
                                <i class="fas fa-mobile-alt me-1"></i>${celular}
                            </span>
                        </div>`;
                }
            },
            {
                data: null,
                render: function (data) {
                    const esMasculino = data.Sexo === 'M';
                    const sexoTexto = esMasculino ? 'Masculino' : 'Femenino';
                    const badgeSexo = esMasculino ? 'text-bg-primary' : 'text-bg-danger';
                    const edad = escaparHtml(data.Edad || 'Sin fecha');

                    return `
                        <div class="d-flex flex-column align-items-start gap-1">
                            <span class="badge ${badgeSexo} bg-opacity-75">${sexoTexto}</span>
                            <span class="small text-body-secondary">
                                <i class="fas fa-cake-candles me-1"></i>${edad}
                            </span>
                        </div>`;
                }
            },
            {
                data: null,
                orderable: false,
                searchable: false,
                className: 'text-center',
                render: function () {
                    return `
                        <button type="button" class="btn btn-outline-primary btn-sm rounded-pill px-3 btn-editar" title="Editar persona">
                            <i class="fas fa-pen me-1"></i>Editar
                        </button>`;
                }
            }
        ],
        order: [],
        language: {
            url: '/assets/plugins/datatables.net/es-ES.json'
        }
    });
}

function limpiarFormulario() {
    const $modal = $('#modalPersona');
    $modal.find('.model').val('');
    $('#cboSexo').val('');
}

// Abrir modal para nuevo registro
$('#addPersonaBtn').on('click', function () {
    idEditar = 0;
    $('#modalPersonaLabel').html('<i class="fas fa-user-plus me-2"></i>Registrar Persona');
    limpiarFormulario();

    if (pickerFecha) {
        pickerFecha.setDate('today', true);
    }

    $('#modalPersona').modal('show');
    setTimeout(() => $('#txtNroCi').trigger('focus'), 350);
});

// Abrir modal para editar
$('#tbData tbody').on('click', '.btn-editar', function () {
    let fila = $(this).closest('tr');
    if (fila.hasClass('child')) {
        fila = fila.prev();
    }

    const data = tablaData.row(fila).data();
    if (!data) return;

    idEditar = data.IdPersona;
    $('#modalPersonaLabel').html('<i class="fas fa-user-edit me-2"></i>Editar Persona');

    $('#txtNroCi').val(data.NroCi || '');
    $('#txtNombres').val(data.Nombres || '');
    $('#txtApellidos').val(data.Apellidos || '');
    $('#cboSexo').val(data.Sexo || '');
    $('#txtCelular').val(data.Celular || '');
    $('#txtDireccion').val(data.Direccion || '');

    if (pickerFecha) {
        if (data.FechaNacimientoStr) {
            pickerFecha.setDate(data.FechaNacimientoStr, true, 'd/m/Y');
        } else {
            pickerFecha.clear();
        }
    } else {
        $('#txtFecha').val(data.FechaNacimientoStr || '');
    }

    $('#modalPersona').modal('show');
});

// Guardar / Editar (soporta clic en botón o tecla Enter)
$('#frmPersona').on('submit', async function (e) {
    e.preventDefault();

    // Validar campos obligatorios
    let campoInvalido = null;
    $('#modalPersona').find('.model[data-obligatorio="1"]').each(function () {
        if (!$(this).val() || $(this).val().toString().trim() === '') {
            campoInvalido = $(this);
            return false;
        }
    });

    if (campoInvalido) {
        const etiqueta = campoInvalido.data('label') || campoInvalido.attr('name');
        Toast.fire({ icon: 'warning', title: `Debe completar el campo: ${etiqueta}` });
        campoInvalido.trigger('focus');
        return;
    }

    const fechaNacimientoStr = $('#txtFecha').val().trim();
    const partes = fechaNacimientoStr.split('/');
    if (partes.length !== 3) {
        Toast.fire({ icon: 'warning', title: 'La fecha de nacimiento no es válida.' });
        return;
    }

    const fechaNacimiento = new Date(
        parseInt(partes[2], 10),
        parseInt(partes[1], 10) - 1,
        parseInt(partes[0], 10)
    );
    const hoy = new Date();
    hoy.setHours(0, 0, 0, 0);

    if (isNaN(fechaNacimiento.getTime()) || fechaNacimiento > hoy) {
        Toast.fire({ icon: 'warning', title: 'La fecha de nacimiento no puede ser mayor a hoy.' });
        return;
    }

    const objeto = {
        IdPersona: idEditar,
        NroCi: $('#txtNroCi').val().trim(),
        Nombres: $('#txtNombres').val().trim(),
        Apellidos: $('#txtApellidos').val().trim(),
        Sexo: $('#cboSexo').val(),
        FechaNacimientoStr: fechaNacimientoStr,
        Celular: $('#txtCelular').val().trim() || null,
        Direccion: $('#txtDireccion').val().trim() || null
    };

    const $btnGuardar = $('#btnGuardarCambios');
    const $modalContent = $('#modalPersona').find('div.modal-content');

    $btnGuardar.prop('disabled', true);
    $modalContent.LoadingOverlay('show');

    try {
        const response = await fetch('/Personas/GuardarOrEditPersona', {
            method: 'POST',
            headers: { 'Content-Type': 'application/json; charset=utf-8' },
            body: JSON.stringify(objeto)
        });

        if (response.status === 401) {
            manejarSesionExpirada();
            return;
        }

        if (!response.ok) {
            throw new Error(`HTTP ${response.status}`);
        }

        const resp = await response.json();
        Toast.fire({
            icon: resp.Valor || 'info',
            title: resp.Mensaje || 'Proceso finalizado.'
        });

        if (resp.Estado) {
            $('#modalPersona').modal('hide');
            if (tablaData) {
                tablaData.ajax.reload(null, false);
            }
        }
    } catch (err) {
        console.error('Error al guardar persona:', err);
        Toast.fire({ icon: 'error', title: 'Ocurrió un error al guardar la persona.' });
    } finally {
        $btnGuardar.prop('disabled', false);
        $modalContent.LoadingOverlay('hide');
    }
});

// fin Abrir modal para nuevo registro