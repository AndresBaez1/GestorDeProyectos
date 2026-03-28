import { ProjectApi } from '../../infrastructure/api/projectApi.js';
import { router } from '../../router.js';
import { showNotification } from '../../utils/notifications.js';

const getProp = (obj, propName) => {
    if (!obj) return null;
    return obj[propName] ||
        obj[propName.charAt(0).toLowerCase() + propName.slice(1)] ||
        obj[propName.charAt(0).toUpperCase() + propName.slice(1)] ||
        obj[propName.toLowerCase()];
};

export async function renderEditarProyecto(container, id) {
    if (!id) {
        console.warn("Intento de editar sin ID");
        router.loadView('mis-proyectos');
        return;
    }

    container.innerHTML = '<div class="d-flex justify-content-center p-5"><div class="spinner-border text-primary"></div></div>';

    let api;
    try {
        const config = await fetch('settings.json').then(r => r.json());
        api = new ProjectApi(`${config.apiBaseUrl}/api`);
    } catch (error) {
        showNotification("Error de configuración", "error");
        return;
    }

    let proyecto;
    try {
        proyecto = await api.getById(id);
    } catch (e) {
        showNotification("Error al cargar proyecto: " + e.message, 'error');
        router.loadView('mis-proyectos');
        return;
    }

    // --- 1. CAPTURA DEL ESTADO ORIGINAL  ---
    const datosOriginales = {
        title: (getProp(proyecto, 'Title') || '').trim(),
        description: (getProp(proyecto, 'Description') || '').trim(),
        estimatedDuration: parseInt(getProp(proyecto, 'EstimatedDuration')) || 0
    };

    const formatoMoneda = new Intl.NumberFormat('es-AR', { style: 'currency', currency: 'ARS' });
    const montoVisual = formatoMoneda.format(getProp(proyecto, 'EstimatedAmount') || 0);
    const areaNombre = getProp(getProp(proyecto, 'Area'), 'Name') || 'Sin Área';
    const tipoNombre = getProp(getProp(proyecto, 'Type') || getProp(proyecto, 'ProjectType'), 'Name') || 'Sin Tipo';

    // --- 2. RENDERIZADO  ---
    container.innerHTML = `
        <div class="row justify-content-center fade-in">
            <div class="col-lg-8">
                <div class="card shadow-sm border-0">
                    <div class="card-body p-4">
                        <div class="d-flex justify-content-between align-items-center mb-4 border-bottom pb-3">
                            <div>
                                <h3 class="fw-bold text-primary mb-1">Editar Proyecto</h3>
                                <small class="text-muted">ID: ${id}</small>
                            </div>
                            <span class="badge bg-warning text-dark border border-warning shadow-sm">
                                <i class="bi bi-pencil-square me-1"></i> Modo Edición
                            </span>
                        </div>

                        <form id="form-editar">
                            <div class="bg-light p-3 rounded-3 mb-4 border border-primary border-opacity-25">
                                <h6 class="fw-bold text-primary mb-3"><i class="bi bi-unlock-fill me-2"></i>Datos Modificables</h6>
                                
                                <div class="mb-3">
                                    <label class="form-label fw-bold small text-muted text-uppercase">Título del Proyecto</label>
                                    <input type="text" id="titulo" class="form-control fw-bold" required value="${datosOriginales.title}">
                                </div>
                                
                                <div class="mb-3">
                                    <label class="form-label fw-bold small text-muted text-uppercase">Descripción</label>
                                    <textarea id="descripcion" class="form-control" rows="4" required>${datosOriginales.description}</textarea>
                                </div>

                                <div class="">
                                    <label class="form-label fw-bold small text-muted text-uppercase">Duración (Meses)</label>
                                    <input type="number" id="duracion" class="form-control" required min="1" value="${datosOriginales.estimatedDuration}">
                                </div>
                            </div>

                            <div class="opacity-75">
                                <h6 class="fw-bold text-secondary mb-3"><i class="bi bi-lock-fill me-2"></i>Datos Bloqueados</h6>
                                <div class="row g-3">
                                    <div class="col-md-4">
                                        <label class="form-label fw-bold small text-muted text-uppercase">Monto</label>
                                        <input type="text" class="form-control bg-light" disabled value="${montoVisual}">
                                    </div>
                                    <div class="col-md-4">
                                        <label class="form-label fw-bold small text-muted text-uppercase">Área</label>
                                        <input type="text" class="form-control bg-light" disabled value="${areaNombre}">
                                    </div>
                                    <div class="col-md-4">
                                        <label class="form-label fw-bold small text-muted text-uppercase">Tipo</label>
                                        <input type="text" class="form-control bg-light" disabled value="${tipoNombre}">
                                    </div>
                                </div>
                            </div>

                            <div class="d-flex justify-content-end gap-3 mt-5 pt-3 border-top">
                                <button type="button" class="btn btn-light border px-4" id="btn-cancelar">
                                    Cancelar
                                </button>
                                <button type="submit" class="btn btn-primary px-4 fw-bold shadow-sm" id="btn-guardar">
                                    <i class="bi bi-save-fill me-2"></i> Guardar Cambios
                                </button>
                            </div>
                        </form>
                    </div>
                </div>
            </div>
        </div>
    `;

    // --- 3. ASIGNACIÓN DE EVENTOS ---

    container.onclick = (e) => {
        if (e.target.closest('#btn-cancelar')) {
            router.loadView('detalle', id);
        }
    };

    document.getElementById('form-editar').onsubmit = async (e) => {
        e.preventDefault();

        const proyectoEditado = {
            title: document.getElementById('titulo').value.trim(),
            description: document.getElementById('descripcion').value.trim(),
            estimatedDuration: parseInt(document.getElementById('duracion').value)
        };

        // Dirty Checking
        const hayCambios =
            proyectoEditado.title !== datosOriginales.title ||
            proyectoEditado.description !== datosOriginales.description ||
            proyectoEditado.estimatedDuration !== datosOriginales.estimatedDuration;

        if (!hayCambios) {
            showNotification("⚠️ No se detectaron cambios. Modifica el proyecto para volver a enviarlo a revisión.", "warning");
            return;
        }

        try {
            const btn = document.getElementById('btn-guardar');
            if (btn) btn.disabled = true;

            await api.update(id, proyectoEditado);
            window.CACHE_PROYECTOS = null;
            showNotification("¡Proyecto actualizado correctamente!", 'success');

            setTimeout(() => {
                router.loadView('detalle', id);
            }, 800);

        } catch (error) {
            console.error(error);
            showNotification("Error al guardar: " + error.message, 'error');
            const btn = document.getElementById('btn-guardar');
            if (btn) btn.disabled = false;
        }
    };
}