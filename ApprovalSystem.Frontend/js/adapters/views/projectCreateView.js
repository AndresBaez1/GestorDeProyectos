import { ProjectApi } from '../../infrastructure/api/projectApi.js';
import { getUser } from '../../session.js';
import { router } from '../../router.js';
import { showNotification } from '../../utils/notifications.js';

export async function renderNuevoProyecto(container) {
    // Spinner inicial
    container.innerHTML = '<div class="d-flex justify-content-center p-5"><div class="spinner-border text-primary"></div></div>';

    // 1. Configuración de API
    let api;
    try {
        const config = await fetch('settings.json').then(r => r.json());
        api = new ProjectApi(`${config.apiBaseUrl}/api`);
    } catch (e) {
        container.innerHTML = '<div class="alert alert-danger">Error cargando configuración.</div>';
        return;
    }

    const user = getUser();
    let areas = [], tipos = [];

    // 2. Carga de Listas 
    try {
        const [resAreas, resTipos] = await Promise.all([
            api.getAreas(),
            api.getProjectTypes()
        ]);
        areas = resAreas || [];
        tipos = resTipos || [];
    } catch (error) {
        console.error(error);
        showNotification("Error cargando listas: " + error.message, 'error');
    }

    // 3. Renderizado del HTML
    container.innerHTML = `
        <div class="row justify-content-center fade-in">
            <div class="col-lg-8">
                <div class="card shadow-sm border-0">
                    <div class="card-body p-4">
                        
                        <div class="d-flex justify-content-between align-items-center mb-4 border-bottom pb-3">
                            <div>
                                <h3 class="fw-bold text-primary mb-1">Nuevo Proyecto</h3>
                                <small class="text-muted">Completa los datos para iniciar una solicitud</small>
                            </div>
                            <div class="bg-primary bg-opacity-10 p-3 rounded-circle text-primary">
                                <i class="bi bi-folder-plus fs-3"></i>
                            </div>
                        </div>

                        <form id="form-crear">
                            <div class="mb-3">
                                <label class="form-label fw-bold small text-muted text-uppercase">Título del Proyecto</label>
                                <input type="text" id="titulo" class="form-control" placeholder="Ej: Renovación de Equipos" required>
                            </div>
                            
                            <div class="mb-3">
                                <label class="form-label fw-bold small text-muted text-uppercase">Descripción Detallada</label>
                                <textarea id="descripcion" class="form-control" rows="4" placeholder="Explica el objetivo y alcance..." required></textarea>
                            </div>

                            <div class="row g-3 mb-3">
                                <div class="col-md-6">
                                    <label class="form-label fw-bold small text-muted text-uppercase">Área Solicitante</label>
                                    <select id="select-area" class="form-select" required>
                                        <option value="" selected disabled>Seleccionar Área...</option>
                                        ${areas.map(a => `<option value="${a.id || a.Id}">${a.name || a.Name}</option>`).join('')}
                                    </select>
                                </div>
                                <div class="col-md-6">
                                    <label class="form-label fw-bold small text-muted text-uppercase">Tipo de Proyecto</label>
                                    <select id="select-tipo" class="form-select" required>
                                        <option value="" selected disabled>Seleccionar Tipo...</option>
                                        ${tipos.map(t => `<option value="${t.id || t.Id}">${t.name || t.Name}</option>`).join('')}
                                    </select>
                                </div>
                            </div>

                            <div class="row g-3 mb-4">
                                <div class="col-md-6">
                                    <label class="form-label fw-bold small text-muted text-uppercase">Monto Estimado</label>
                                    <div class="input-group">
                                        <span class="input-group-text bg-light border-end-0 text-muted">$</span>
                                        <input type="text" id="monto" class="form-control border-start-0 ps-1" placeholder="0,00" required autocomplete="off">
                                    </div>
                                    <div class="form-text small">Usa coma (,) para los decimales.</div>
                                </div>

                                <div class="col-md-6">
                                    <label class="form-label fw-bold small text-muted text-uppercase">Duración (Meses)</label>
                                    <input type="number" id="duracion" class="form-control" placeholder="Ej: 12" min="1" required>
                                </div>
                            </div>

                            <div class="d-flex justify-content-end gap-3 mt-4 pt-3 border-top">
                                <button type="button" class="btn btn-light border px-4" id="btn-cancelar">Cancelar</button>
                                <button type="submit" class="btn btn-primary px-4 fw-bold shadow-sm">
                                    <i class="bi bi-send-fill me-2"></i> Crear Proyecto
                                </button>
                            </div>
                        </form>
                    </div>
                </div>
            </div>
        </div>
    `;

    // 4. LÓGICA DE MÁSCARA DECIMAL 
    const inputMonto = document.getElementById('monto');

    inputMonto.addEventListener('input', (e) => {
        let valor = e.target.value;
        // Solo números y coma
        valor = valor.replace(/[^0-9,]/g, '');

        // Evitar múltiples comas
        if ((valor.match(/,/g) || []).length > 1) {
            valor = valor.substring(0, valor.lastIndexOf(','));
        }

        const partes = valor.split(',');
        let enteros = partes[0];
        let decimales = partes[1];

        // Formatear miles si hay enteros
        if (enteros && enteros !== "") {
            // Quitamos puntos previos para re-calcular
            const numeroLimpio = parseInt(enteros.replace(/\./g, ''), 10);
            if (!isNaN(numeroLimpio)) {
                enteros = new Intl.NumberFormat('es-AR').format(numeroLimpio);
            }
        }

        // Reconstruir
        if (decimales !== undefined) {
            e.target.value = `${enteros},${decimales.substring(0, 2)}`;
        } else {
            e.target.value = enteros;
        }
    });

    // 5. EVENTOS
    document.getElementById('btn-cancelar').onclick = () => router.loadView('mis-proyectos');

    document.getElementById('form-crear').onsubmit = async (e) => {
        e.preventDefault();

        // A. Parseo del Monto (1.500,50 -> 1500.50)
        const montoVisual = document.getElementById('monto').value;
        const montoNormalizado = montoVisual.replace(/\./g, '').replace(',', '.');
        const montoFinal = parseFloat(montoNormalizado);

        if (isNaN(montoFinal) || montoFinal <= 0) {
            showNotification("El monto ingresado no es válido.", "error");
            return;
        }

        // B. Construcción del Objeto 
        const nuevoProyecto = {
            Title: document.getElementById('titulo').value,
            Description: document.getElementById('descripcion').value,
            AreaId: document.getElementById('select-area').value,
            TypeId: document.getElementById('select-tipo').value,
            EstimatedAmount: montoFinal,
            EstimatedDuration: document.getElementById('duracion').value,
            CreatorId: user.id
        };

        // C. Envío
        try {
            await api.create(nuevoProyecto);

            // Forzamos recarga de caché
            window.CACHE_PROYECTOS = null;

            showNotification("¡Proyecto creado con éxito!", 'success');
            setTimeout(() => router.loadView('mis-proyectos'), 1000);

        } catch (error) {
            console.error(error);
            showNotification(`Error: ${error.message}`, 'error');
        }
    };
}