import { router } from '../../router.js';
import { getUser } from '../../session.js';
import { ProjectApi } from '../../infrastructure/api/projectApi.js';

// Helper para acceder a propiedades ignorando mayúsculas/minúsculas
const getProp = (obj, propName) => {
  if (!obj) return null;
  return obj[propName] ||
    obj[propName.charAt(0).toLowerCase() + propName.slice(1)] ||
    obj[propName.charAt(0).toUpperCase() + propName.slice(1)] ||
    obj[propName.toLowerCase()];
};

export function renderListaProyectos(container, proyectosIniciales) {
  const user = getUser();
  const ITEMS_POR_PAGINA = 10;
  const STATE_KEY = 'projectListState';
  const configPromise = fetch('settings.json').then(r => r.json());

  let todosLosProyectos = proyectosIniciales || [];
  let proyectosRelevantes = [];
  let datosCompletos = false;
  let proyectosFiltrados = [];

  const savedState = JSON.parse(sessionStorage.getItem(STATE_KEY)) || {};
  const soyAprobador = user.roleId >= 1;

  let modoVista = savedState.modo || (soyAprobador ? 'para_aprobar' : 'mis_creaciones');
  let paginaActual = savedState.pagina || 1;
  let filtroBusqueda = savedState.busqueda || '';
  let filtroEstado = savedState.estado || '';
  let filtroOrden = savedState.orden || 'az';

  // --- LÓGICA DE NEGOCIO ---
  const getStatusName = (status) => typeof status === 'string' ? status : (getProp(status, 'Name') || 'Pending');

  const soyResponsableAhora = (p) => {
    if (getStatusName(getProp(p, 'Status')) !== 'Pending') return false;
    const steps = getProp(p, 'Steps') || [];
    const paso = steps.find(st => getStatusName(getProp(st, 'Status')) === 'Pending');
    return paso && getProp(getProp(paso, 'ApproverRole'), 'Id') == user.roleId;
  };

  const soyCreador = (p) => {
    const creator = getProp(p, 'CreateBy') || getProp(p, 'User');
    return (getProp(creator, 'Id') || creator) === user.id;
  };

  const yaParticipe = (p) => {
    const steps = getProp(p, 'Steps') || [];
    return steps.some(s => getProp(getProp(s, 'ApproverUser'), 'Id') === user.id && getProp(s, 'DecisionDate') != null);
  };

  const procesarListado = () => {
    let listaBase = datosCompletos ? proyectosRelevantes : todosLosProyectos;

    if (modoVista === 'mis_creaciones') listaBase = listaBase.filter(p => soyCreador(p));
    else if (modoVista === 'para_aprobar') listaBase = listaBase.filter(p => soyResponsableAhora(p) && !soyCreador(p));
    else if (modoVista === 'ya_evaluados') listaBase = listaBase.filter(p => yaParticipe(p) && !soyResponsableAhora(p) && !soyCreador(p));

    return listaBase.filter(p => {
      const matchesSearch = (getProp(p, 'Title') || '').toLowerCase().includes(filtroBusqueda.toLowerCase());
      const matchesStatus = (modoVista === 'para_aprobar') ? true : (filtroEstado === "" || getStatusName(getProp(p, 'Status')) === filtroEstado);
      return matchesSearch && matchesStatus;
    }).sort((a, b) => {
      if (filtroOrden === 'az') return (getProp(a, 'Title') || '').localeCompare(getProp(b, 'Title') || '');
      if (filtroOrden === 'za') return (getProp(b, 'Title') || '').localeCompare(getProp(a, 'Title') || '');
      if (filtroOrden === 'monto_mayor') return (getProp(b, 'EstimatedAmount') || 0) - (getProp(a, 'EstimatedAmount') || 0);
      return 0;
    });
  };

  // --- RENDERIZADO INICIAL ---
  container.innerHTML = `
    <div class="fade-in">
        <div class="d-flex justify-content-between align-items-center mb-4">
            <h2 class="fw-bold text-dark mb-0">Mis Gestiones</h2>
            <div id="loader-detalles" class="text-primary small fw-bold sync-loader is-visible">
                <div class="spinner-border spinner-border-sm me-1"></div> Sincronizando...
            </div>
        </div>

        <div class="row mb-4 g-3 row-cols-2 row-cols-md-3 row-cols-lg-5">
            <div class="col"><div class="card border-0 shadow-sm border-bottom border-4 border-primary h-100"><div class="card-body text-center p-3"><h3 class="fw-bold mb-0 text-primary" id="stat-total">-</h3><small class="text-muted stat-label">TOTAL</small></div></div></div>
            <div class="col"><div class="card border-0 shadow-sm border-bottom border-4 border-info h-100"><div class="card-body text-center p-3"><h3 class="fw-bold mb-0 text-info" id="stat-pend">-</h3><small class="text-muted stat-label">PENDIENTES</small></div></div></div>
            <div class="col"><div class="card border-0 shadow-sm border-bottom border-4 border-success h-100"><div class="card-body text-center p-3"><h3 class="fw-bold mb-0 text-success" id="stat-aprob">-</h3><small class="text-muted stat-label">APROBADOS</small></div></div></div>
            <div class="col"><div class="card border-0 shadow-sm border-bottom border-4 border-warning h-100"><div class="card-body text-center p-3"><h3 class="fw-bold mb-0 text-warning" id="stat-obs">-</h3><small class="text-muted stat-label">OBSERVADOS</small></div></div></div>
            <div class="col"><div class="card border-0 shadow-sm border-bottom border-4 border-danger h-100"><div class="card-body text-center p-3"><h3 class="fw-bold mb-0 text-danger" id="stat-rech">-</h3><small class="text-muted stat-label">RECHAZADOS</small></div></div></div>
        </div>

        <div class="card border-0 shadow-sm mb-4">
            <div class="card-body p-2">
                <ul class="nav nav-pills nav-fill gap-2 p-1 bg-light rounded-3">
                    <li class="nav-item">
                        <button class="nav-link fw-bold btn-tab" data-mode="mis_creaciones">
                            Mis Proyectos <span class="badge bg-secondary bg-opacity-25 text-dark ms-2" id="badge-mios">0</span>
                        </button>
                    </li>
                    ${soyAprobador ? `
                    <li class="nav-item">
                        <button class="nav-link fw-bold btn-tab" data-mode="para_aprobar">
                            Para Aprobar <span class="badge bg-secondary bg-opacity-25 text-dark ms-2" id="badge-pendientes">0</span>
                        </button>
                    </li>
                    <li class="nav-item">
                        <button class="nav-link fw-bold btn-tab" data-mode="ya_evaluados">
                            Ya Evaluados <span class="badge bg-secondary bg-opacity-25 text-dark ms-2" id="badge-evaluados">0</span>
                        </button>
                    </li>
                    <li class="nav-item">
                        <button class="nav-link fw-bold btn-tab" data-mode="relevantes">
                            Ver Todo <span class="badge bg-secondary bg-opacity-25 text-dark ms-2" id="badge-todos">0</span>
                        </button>
                    </li>` : ''}
                </ul>
            </div>
        </div>

        <div class="row g-2 mb-3">
            <div class="col-md-5" id="contenedor-busqueda">
                <input type="text" id="input-busqueda" class="form-control" placeholder="Buscar por título..." value="${filtroBusqueda}">
            </div>
            <div class="col-md-4" id="contenedor-filtro-estado">
                <select id="select-filtro-estado" class="form-select">
                    <option value="">Todos los Estados</option>
                    <option value="Pending">Pendiente</option>
                    <option value="Approved">Aprobado</option>
                    <option value="Rejected">Rechazado</option>
                    <option value="Observed">Observado</option>
                </select>
            </div>
            <div class="col-md-3">
                <select id="select-orden" class="form-select bg-light fw-bold text-primary">
                    <option value="az">🔤 A-Z</option>
                    <option value="za">🔠 Z-A</option>
                    <option value="monto_mayor">💰 Mayor Monto</option>
                </select>
            </div>
        </div>

        <div class="card border-0 shadow-sm overflow-hidden">
            <div class="table-responsive">
                <table class="table table-hover mb-0 align-middle table-proyectos">
                    <thead class="bg-primary text-white">
                        <tr>
                            <th class="ps-4 py-3 col-proyecto">PROYECTO</th>
                            <th class="py-3 text-center col-area">ÁREA</th>
                            <th class="py-3 text-center col-tipo">TIPO</th>
                            <th class="py-3 text-center pe-3 col-monto">MONTO</th> 
                            <th class="py-3 text-center col-estado">ESTADO</th>
                            <th class="text-center pe-4 col-acciones">ACCIONES</th>
                        </tr>
                    </thead>
                    <tbody id="tabla-body"></tbody>
                </table>
            </div>
            <div id="panel-vacio" class="text-center p-5 d-none">
                <i class="bi bi-filter-circle fs-1 text-muted"></i>
                <h5 class="text-muted mt-2">No se encontraron proyectos</h5>
            </div>
            <div class="card-footer bg-white border-top py-3 d-flex justify-content-between align-items-center d-none" id="paginacion-container">
                <small class="text-muted fw-bold" id="info-paginacion"></small>
                <nav>
                    <ul class="pagination pagination-sm mb-0 gap-2">
                        <li class="page-item"><button class="btn btn-light rounded-circle shadow-sm border" id="btn-prev"> < </button></li>
                        <li class="page-item"><span class="fw-bold text-primary mx-2 mt-1 d-block" id="num-pagina">1</span></li>
                        <li class="page-item"><button class="btn btn-light rounded-circle shadow-sm border" id="btn-next"> > </button></li>
                    </ul>
                </nav>
            </div>
        </div>
    </div>
  `;

  // --- FUNCIONES DE ACTUALIZACIÓN ---

  const actualizarTabla = () => {
    const tbody = document.getElementById('tabla-body');
    const panelVacio = document.getElementById('panel-vacio');
    const paginacionContainer = document.getElementById('paginacion-container');

    tbody.innerHTML = '';
    if (proyectosFiltrados.length === 0) {
      panelVacio?.classList.remove('d-none');
      paginacionContainer?.classList.add('d-none');
      return;
    }
    panelVacio?.classList.add('d-none');
    paginacionContainer?.classList.remove('d-none');

    const inicio = (paginaActual - 1) * ITEMS_POR_PAGINA;
    const pageItems = proyectosFiltrados.slice(inicio, inicio + ITEMS_POR_PAGINA);

    document.getElementById('info-paginacion').innerText = `Mostrando ${inicio + 1}-${Math.min(inicio + ITEMS_POR_PAGINA, proyectosFiltrados.length)} de ${proyectosFiltrados.length}`;
    document.getElementById('num-pagina').innerText = paginaActual;
    document.getElementById('btn-prev').disabled = paginaActual === 1;
    document.getElementById('btn-next').disabled = inicio + ITEMS_POR_PAGINA >= proyectosFiltrados.length;

    tbody.innerHTML = pageItems.map(p => {
      const status = getStatusName(getProp(p, 'Status'));
      const monto = new Intl.NumberFormat('es-AR', { style: 'currency', currency: 'ARS' }).format(getProp(p, 'EstimatedAmount') || 0);
      const badgeClass = status === 'Approved' ? 'bg-success' : status === 'Rejected' ? 'bg-danger' : status === 'Pending' ? 'bg-info text-dark' : 'bg-warning text-dark';

      return `
        <tr class="fade-in cursor-pointer row-clickable" data-id="${getProp(p, 'Id')}">
            <td class="ps-4 py-4 text-truncate">
                <div class="fw-bold text-dark">${getProp(p, 'Title') || 'Sin Título'}</div>
                <div class="small text-muted"><i class="bi bi-person"></i> ${getProp(getProp(p, 'CreateBy'), 'Name') || 'Desconocido'}</div>
            </td>
            <td class="text-center py-4 text-secondary small">${getProp(getProp(p, 'Area'), 'Name') || 'N/A'}</td>
            <td class="text-center py-4 text-secondary small"><span class="bg-light border px-2 py-1 rounded text-dark">${getProp(getProp(p, 'Type') || getProp(p, 'ProjectType'), 'Name') || 'N/A'}</span></td>
            <td class="text-center fw-bold text-secondary pe-3 py-4">${monto}</td>
            <td class="text-center py-4"><span class="badge ${badgeClass} rounded-pill px-3">${status}</span></td>
            <td class="text-center pe-4 py-4">
                <button class="btn btn-soft-primary btn-sm px-3 rounded-pill fw-bold btn-detalle" data-id="${getProp(p, 'Id')}">
                    <i class="bi bi-eye-fill me-1"></i> Ver Detalle
                </button>
            </td>
        </tr>`;
    }).join('');

    document.querySelectorAll('.row-clickable, .btn-detalle').forEach(el => {
      el.onclick = (e) => { e.stopPropagation(); router.loadView('detalle', el.getAttribute('data-id')); };
    });
  };

  const gestionarVisibilidadFiltros = () => {
    const contenedorFiltro = document.getElementById('contenedor-filtro-estado');
    const colBusqueda = document.getElementById('contenedor-busqueda');
    if (modoVista === 'para_aprobar') {
      contenedorFiltro?.classList.add('d-none');
      colBusqueda?.classList.replace('col-md-5', 'col-md-9');
      filtroEstado = '';
    } else {
      contenedorFiltro?.classList.remove('d-none');
      colBusqueda?.classList.replace('col-md-9', 'col-md-5');
    }
  };

  const ejecutarFiltros = (resetPagina = true) => {
    filtroBusqueda = document.getElementById('input-busqueda')?.value.trim() || '';
    filtroEstado = document.getElementById('select-filtro-estado')?.value || '';
    filtroOrden = document.getElementById('select-orden')?.value || 'az';
    proyectosFiltrados = procesarListado();
    if (resetPagina) paginaActual = 1;
    sessionStorage.setItem(STATE_KEY, JSON.stringify({ modo: modoVista, pagina: paginaActual, busqueda: filtroBusqueda, estado: filtroEstado, orden: filtroOrden }));
    actualizarTabla();
  };

  const actualizarUICompleta = () => {
    const loader = document.getElementById('loader-detalles');
    if (loader) {
      loader.innerHTML = '<i class="bi bi-check-circle-fill text-success"></i> Sincronizado';
      setTimeout(() => loader.classList.remove('is-visible'), 2000);
    }
    const total = proyectosRelevantes.length;
    const setC = (id, val) => { const el = document.getElementById(id); if (el) el.innerText = val; };
    setC('stat-total', total);
    setC('stat-pend', proyectosRelevantes.filter(p => getStatusName(getProp(p, 'Status')) === 'Pending').length);
    setC('stat-aprob', proyectosRelevantes.filter(p => getStatusName(getProp(p, 'Status')) === 'Approved').length);
    setC('stat-obs', proyectosRelevantes.filter(p => getStatusName(getProp(p, 'Status')) === 'Observed').length);
    setC('stat-rech', proyectosRelevantes.filter(p => getStatusName(getProp(p, 'Status')) === 'Rejected').length);
    setC('badge-mios', proyectosRelevantes.filter(soyCreador).length);
    setC('badge-pendientes', proyectosRelevantes.filter(p => soyResponsableAhora(p) && !soyCreador(p)).length);
    setC('badge-evaluados', proyectosRelevantes.filter(p => yaParticipe(p) && !soyResponsableAhora(p) && !soyCreador(p)).length);
    setC('badge-todos', total);
    gestionarVisibilidadFiltros();
    ejecutarFiltros(false);
  };

  const hidratarDatos = async () => {
    try {
      const config = await configPromise;
      const api = new ProjectApi(`${config.apiBaseUrl}/api`);
      const listaBase = await api.getProjects(null);
      const detalles = await Promise.all(listaBase.map(p => api.getById(getProp(p, 'Id')).catch(() => null)));
      window.CACHE_PROYECTOS = detalles.filter(p => p !== null);
      todosLosProyectos = window.CACHE_PROYECTOS;
      proyectosRelevantes = todosLosProyectos.filter(p => soyCreador(p) || soyResponsableAhora(p) || yaParticipe(p));
      datosCompletos = true;
      actualizarUICompleta();
    } catch (e) { console.error(e); }
  };

  // --- ASIGNACIÓN DE EVENTOS ---
  document.querySelectorAll('.btn-tab').forEach(btn => {
    if (btn.getAttribute('data-mode') === modoVista) btn.classList.add('active');

    btn.onclick = (e) => {
      modoVista = e.currentTarget.getAttribute('data-mode');
      document.querySelectorAll('.btn-tab').forEach(b => b.classList.remove('active'));
      e.currentTarget.classList.add('active');

      filtroBusqueda = '';
      const input = document.getElementById('input-busqueda');
      if (input) input.value = '';

      gestionarVisibilidadFiltros();
      ejecutarFiltros(true);
    };
  });

  document.getElementById('input-busqueda').oninput = () => ejecutarFiltros(true);
  document.getElementById('select-filtro-estado').onchange = () => ejecutarFiltros(true);
  document.getElementById('select-orden').onchange = () => ejecutarFiltros(true);
  document.getElementById('btn-prev').onclick = () => { if (paginaActual > 1) { paginaActual--; actualizarTabla(); } };
  document.getElementById('btn-next').onclick = () => { if (paginaActual * ITEMS_POR_PAGINA < proyectosFiltrados.length) { paginaActual++; actualizarTabla(); } };

  // Ejecución inicial
  if (window.CACHE_PROYECTOS) {
    proyectosRelevantes = window.CACHE_PROYECTOS.filter(p => soyCreador(p) || soyResponsableAhora(p) || yaParticipe(p));
    datosCompletos = true;
    actualizarUICompleta();
  } else {
    proyectosFiltrados = procesarListado();
    actualizarTabla();
    hidratarDatos();
  }
}