import { ProjectApi } from '../../infrastructure/api/projectApi.js';
import { getUser } from '../../session.js';
import { router } from '../../router.js';
import { showNotification } from '../../utils/notifications.js';

// === HELPERS ===
function getProp(obj, propName) {
    if (!obj) return null;
    return obj[propName] ||
        obj[propName.charAt(0).toLowerCase() + propName.slice(1)] ||
        obj[propName.charAt(0).toUpperCase() + propName.slice(1)] ||
        obj[propName.toLowerCase()];
}
function getId(obj) { return getProp(obj, 'Id') || getProp(obj, 'id'); }
function getName(obj) { return getProp(obj, 'Name') || getProp(obj, 'name'); }
function getStatusName(statusObj) {
    if (!statusObj) return '';
    return typeof statusObj === 'string' ? statusObj : getName(statusObj);
}

// === FUNCIÓN PRINCIPAL ===
export async function renderDetalleProyecto(container, id) {
    if (!id) return;

    container.innerHTML = '<div class="text-center p-5"><div class="spinner-border text-primary"></div></div>';

    let config, api;
    try {
        const response = await fetch('settings.json');
        config = await response.json();
        api = new ProjectApi(`${config.apiBaseUrl}/api`);
    } catch (e) {
        container.innerHTML = `<div class="alert alert-danger">Error de configuración</div>`;
        return;
    }

    const user = getUser();
    let proyecto;
    try {
        proyecto = await api.getById(id);
    } catch (error) {
        container.innerHTML = `<div class="alert alert-danger">Error: ${error.message}</div>`;
        return;
    }

    const steps = getProp(proyecto, 'Steps') || [];
    const statusObj = getProp(proyecto, 'Status');
    const estadoGlobal = getStatusName(statusObj);
    const createBy = getProp(proyecto, 'CreateBy');

    const esCreador = createBy && (String(getId(createBy)).toLowerCase() === String(user.id).toLowerCase());
    const proyectoBloqueado = ['Approved', 'Rejected'].includes(estadoGlobal);
    const pasoActual = steps.find(s => getStatusName(getProp(s, 'Status')) === 'Pending');

    let soyAprobadorDelPaso = false;
    let rolRequeridoNombre = "Nadie";

    if (pasoActual) {
        const approverRole = getProp(pasoActual, 'ApproverRole');
        rolRequeridoNombre = getName(approverRole);
        if (user.roleId == getId(approverRole)) soyAprobadorDelPaso = true;
    }

    // --- RENDERIZADO DEL HTML ---
    container.innerHTML = `
        <div class="fade-in">
            <div class="d-flex justify-content-between align-items-center mb-4">
                <h2 class="fw-bold text-dark mb-0">Detalle del Proyecto</h2>
                <button class="btn btn-white shadow-sm px-3 fw-bold text-secondary" id="btn-volver-top" type="button">
                    <i class="bi bi-arrow-left me-2"></i> Volver al listado
                </button>
            </div>

            <div class="row">
                <div class="col-lg-8">
                    <div class="card shadow-sm border-0 p-4 mb-4">
                        <div class="d-flex justify-content-between align-items-start mb-3">
                            <div>
                                <h2 class="fw-bold text-dark mb-1">${getProp(proyecto, 'Title')}</h2>
                                <div class="text-muted small">
                                    <i class="bi bi-person-fill"></i> Creado por: <strong>${getName(createBy)}</strong>
                                </div>
                            </div>
                            ${renderBadgeEstado(estadoGlobal)}
                        </div>
                        <hr class="text-muted opacity-25">
                        <h5 class="fw-bold text-dark mt-4">Descripción</h5>
                        <p class="text-muted project-description">${getProp(proyecto, 'Description') || 'Sin descripción'}</p>
                        <div class="row mt-4 p-4 bg-light rounded-3 border mx-1 g-3">
                             <div class="col-md-3 text-center border-end border-secondary border-opacity-10">
                                <small class="text-muted detail-label-sm text-uppercase fw-bold">Presupuesto</small>
                                <div class="fs-5 fw-bold text-primary mt-1">$ ${getProp(proyecto, 'EstimatedAmount').toLocaleString('es-AR')}</div>
                            </div>
                            <div class="col-md-3 text-center border-end border-secondary border-opacity-10">
                                <small class="text-muted detail-label-sm text-uppercase fw-bold">Duración</small>
                                <div class="fs-5 fw-bold text-dark mt-1">${getProp(proyecto, 'EstimatedDuration')} Meses</div>
                            </div>
                            <div class="col-md-3 text-center border-end border-secondary border-opacity-10">
                                <small class="text-muted detail-label-sm text-uppercase fw-bold">Área</small>
                                <div class="fs-6 fw-bold text-dark mt-1 text-truncate">${getName(getProp(proyecto, 'Area')) || 'N/A'}</div>
                            </div>
                            <div class="col-md-3 text-center">
                                <small class="text-muted detail-label-sm text-uppercase fw-bold">Tipo</small>
                                <div class="fs-6 fw-bold text-dark mt-1 text-truncate">${getName(getProp(proyecto, 'Type') || getProp(proyecto, 'ProjectType')) || 'N/A'}</div>
                            </div>
                        </div>
                    </div>

                    <div class="card shadow-sm border-0 p-4">
                        <h5 class="fw-bold mb-4">Historial de Aprobaciones</h5>
                        <div class="timeline">
                            ${steps.length > 0 ? steps.map(step => renderStep(step)).join('') : '<p class="text-muted">No hay pasos registrados.</p>'}
                        </div>
                    </div>
                </div>
                
                <div class="col-lg-4">
                    ${!esCreador && soyAprobadorDelPaso && !proyectoBloqueado && estadoGlobal !== 'Observed' ? `
                    <div class="card shadow border-0 mb-3 border-top border-4 border-primary">
                        <div class="card-body p-4">
                            <h5 class="fw-bold mb-3 text-primary">🎯 Tu Decisión</h5>
                            <textarea id="txt-observacion" class="form-control mb-3 bg-light" rows="3" placeholder="Comentario..."></textarea>
                            <div class="d-grid gap-2">
                                <button class="btn btn-success fw-bold py-2 shadow-sm" id="btn-aprobar">APROBAR</button>
                                <div class="row g-2">
                                    <div class="col-6"><button class="btn btn-warning w-100 text-dark fw-bold shadow-sm" id="btn-observar">OBSERVAR</button></div>
                                    <div class="col-6"><button class="btn btn-danger w-100 fw-bold shadow-sm" id="btn-rechazar">RECHAZAR</button></div>
                                </div>
                            </div>
                        </div>
                    </div>` : ''}

                    ${esCreador && soyAprobadorDelPaso && !proyectoBloqueado && estadoGlobal !== 'Observed' ? `
                    <div class="card border-0 mb-3 shadow-sm bg-white border-top border-4 border-info p-4 text-center">
                        <h6 class="fw-bold text-dark">Autoaprobación no permitida</h6>
                        <p class="small text-muted mb-0">Como creador, otro ${rolRequeridoNombre} debe evaluar esto.</p>
                    </div>` : ''}

                    ${esCreador && estadoGlobal === 'Observed' ? `
                    <div class="card shadow border-0 mb-3 border-top border-4 border-warning p-4 text-center">
                        <h5 class="fw-bold text-warning mb-2">Requiere Cambios</h5>
                        <button class="btn btn-warning w-100 fw-bold shadow-sm" id="btn-editar">Editar Proyecto</button>
                    </div>` : ''}
                    
                    ${pasoActual && !soyAprobadorDelPaso && !proyectoBloqueado && estadoGlobal !== 'Observed' ? `
                    <div class="card bg-light border-0 mb-3 text-center p-4">
                        <div class="mb-3 text-muted opacity-50"><i class="bi bi-hourglass-split fs-1"></i></div>
                        <h6 class="fw-bold text-dark">Esperando Aprobación</h6>
                        <p class="small text-muted mb-0">Turno de: <strong>${rolRequeridoNombre}</strong></p>
                    </div>` : ''}
                </div>
            </div>
        </div>`;

    // --- ASIGNACIÓN DE EVENTOS DIRECTA ---

    // Botón Volver
    const btnVolver = document.getElementById('btn-volver-top');
    if (btnVolver) {
        btnVolver.onclick = (e) => {
            e.preventDefault();
            router.loadView('mis-proyectos');
        };
    }

    // Botón Editar
    const btnEditar = document.getElementById('btn-editar');
    if (btnEditar) {
        btnEditar.onclick = (e) => {
            e.preventDefault();
            router.loadView('editar-proyecto', id);
        };
    }

    // Botones de Decisión
    if (soyAprobadorDelPaso && !esCreador && !proyectoBloqueado) {
        const projectId = getId(proyecto);
        const stepOrder = getProp(pasoActual, 'StepOrder');

        const bindAction = (btnId, statusId) => {
            const btn = document.getElementById(btnId);
            if (btn) btn.onclick = () => enviarDecision(projectId, stepOrder, statusId, api);
        };

        bindAction('btn-aprobar', 2);
        bindAction('btn-rechazar', 3);
        bindAction('btn-observar', 4);
    }
}

// === FUNCIONES DE SOPORTE ===

function renderBadgeEstado(estado) {
    let clase = 'bg-secondary', texto = estado || 'Desconocido', icon = '';
    if (estado === 'Approved') { clase = 'bg-success'; texto = 'APROBADO'; icon = '<i class="bi bi-check-circle-fill me-1"></i>'; }
    else if (estado === 'Rejected') { clase = 'bg-danger'; texto = 'RECHAZADO'; icon = '<i class="bi bi-x-circle-fill me-1"></i>'; }
    else if (estado === 'Pending') { clase = 'bg-info text-dark'; texto = 'PENDIENTE'; icon = '<i class="bi bi-clock-fill me-1"></i>'; }
    else if (estado === 'Observed') { clase = 'bg-warning text-dark'; texto = 'OBSERVADO'; icon = '<i class="bi bi-exclamation-triangle-fill me-1"></i>'; }
    return `<span class="badge ${clase} px-3 py-2 rounded-pill shadow-sm">${icon} ${texto}</span>`;
}

function renderStep(step) {
    const statusName = getStatusName(getProp(step, 'Status'));
    const fueEvaluado = ['Approved', 'Rejected', 'Observed'].includes(statusName);

    const approverUser = getProp(step, 'ApproverUser');
    const userName = getName(approverUser);
    const userEmail = getProp(approverUser, 'Email');
    const date = getProp(step, 'DecisionDate');

    // Búsqueda exhaustiva de comentarios
    const comments = getProp(step, 'Comments') || getProp(step, 'Observations') || getProp(step, 'Comment') || getProp(step, 'observation');

    let icon = 'bi-hourglass-split', iconColor = 'bg-secondary', statusLabel = 'Pendiente', borderColor = 'border-secondary';
    if (statusName === 'Approved') { icon = 'bi-check-lg'; iconColor = 'bg-success'; statusLabel = 'Aprobado'; borderColor = 'border-success'; }
    else if (statusName === 'Rejected') { icon = 'bi-x-lg'; iconColor = 'bg-danger'; statusLabel = 'Rechazado'; borderColor = 'border-danger'; }
    else if (statusName === 'Observed') { icon = 'bi-eye'; iconColor = 'bg-warning text-dark'; statusLabel = 'Observado'; borderColor = 'border-warning'; }

    let userInfoHtml = `<div class="mt-1 text-muted small fst-italic">Esperando acción...</div>`;
    if (fueEvaluado && userName) {
        userInfoHtml = `
            <div class="mt-1">
                <span class="fw-bold text-dark"><i class="bi bi-person-fill text-muted"></i> ${userName}</span>
                <span class="text-muted small ms-1">(${userEmail || 'S/E'})</span>
            </div>`;
    }

    const fechaStr = date ? new Date(date).toLocaleString('es-AR') : '';

    return `
        <div class="d-flex mb-4 timeline-item fade-in">
            <div class="timeline-connector"></div>
            <div class="flex-shrink-0 timeline-icon-wrap">
                <div class="${iconColor} text-white shadow-sm timeline-circle">
                    <i class="bi ${icon} fs-4"></i>
                </div>
            </div>
            <div class="flex-grow-1 ms-3">
                <div class="card border-0 shadow-sm ${statusName === 'Pending' ? 'bg-light' : 'bg-white border'}">
                    <div class="card-body p-3">
                        <div class="d-flex justify-content-between align-items-start">
                            <div>
                                <h6 class="fw-bold text-primary mb-0 role-header">${getName(getProp(step, 'ApproverRole'))}</h6>
                                ${userInfoHtml}
                            </div>
                            <div class="text-end">
                                <span class="badge ${iconColor} bg-opacity-75 rounded-pill mb-1">${statusLabel}</span>
                                <div class="small text-muted">${fechaStr}</div>
                            </div>
                        </div>
                        ${(fueEvaluado && comments) ? `
                        <div class="mt-3 p-2 rounded bg-light border-start border-4 ${borderColor} shadow-sm">
                            <div class="d-flex">
                                <i class="bi bi-chat-square-quote-fill text-muted fs-5 me-2"></i>
                                <div>
                                    <small class="fw-bold text-muted d-block text-uppercase observation-label">Observación:</small>
                                    <span class="text-dark fst-italic">"${comments}"</span>
                                </div>
                            </div>
                        </div>` : ''}
                    </div>
                </div>
            </div>
        </div>`;
}

async function enviarDecision(projectId, stepOrder, statusId, api) {
    const txtObs = document.getElementById('txt-observacion');
    const comments = txtObs ? txtObs.value : "";

    if ((statusId === 3 || statusId === 4) && !comments.trim()) {
        showNotification('⚠️ Debes ingresar una observación para rechazar u observar.', 'error');
        if (txtObs) txtObs.focus();
        return;
    }

    try {
        await api.approveStep(projectId, stepOrder, statusId, getUser().id, comments);
        showNotification('✅ Decisión registrada.', 'success');
        window.CACHE_PROYECTOS = null;
        renderDetalleProyecto(document.getElementById('app-content'), projectId);
    } catch (e) {
        showNotification(`Error: ${e.message}`, 'error');
    }
}