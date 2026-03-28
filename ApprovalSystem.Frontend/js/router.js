import { initLogin } from './adapters/controllers/loginController.js';
import { renderListaProyectos } from './adapters/views/projectListView.js';
import { renderDetalleProyecto } from './adapters/views/projectView.js';
import { renderNuevoProyecto } from './adapters/views/projectCreateView.js';
import { renderEditarProyecto } from './adapters/views/ProjectEditView.js';
import { ProjectApi } from './infrastructure/api/projectApi.js';
import { actualizarBarraNavegacion } from './utils/uiController.js';
import { getUser } from './session.js';

const contentArea = document.getElementById('app-content');
const navbar = document.querySelector('.navbar-enterprise');

export const router = {
    loadView: async (viewName, params = null) => {

        // 1. Control de Navegación y Auth
        const user = getUser();

        // Si intenta entrar a una vista protegida sin usuario, redirigir a login
        if (viewName !== 'login' && !user) {
            viewName = 'login';
        }

        // Mostrar/Ocultar Navbar
        if (viewName === 'login') {
            if (navbar) navbar.classList.add('d-none');
        } else {
            if (navbar) navbar.classList.remove('d-none');
            actualizarBarraNavegacion();
            // Inicializar el Logout cada vez que cargamos una vista interna
            inicializarLogout();
        }

        // Spinner de carga mientras resolvemos la vista
        contentArea.innerHTML = '<div class="d-flex justify-content-center mt-5"><div class="spinner-border text-primary"></div></div>';

        // Configuración de API
        let config;
        let projectApi;

        try {
            config = await fetch('settings.json').then(r => r.json());
            projectApi = new ProjectApi(`${config.apiBaseUrl}/api`);
        } catch (e) {
            console.error("Error cargando configuración", e);
        }

        // 2. Switch de Vistas
        switch (viewName) {
            case 'login':
                await initLogin(contentArea);
                break;

            case 'mis-proyectos':
                let proyectos = [];
                try {
                    proyectos = await projectApi.getProjects(null);
                } catch (e) {
                    console.error("Error cargando proyectos", e);
                    contentArea.innerHTML = `<div class="alert alert-danger">Error de conexión: ${e.message}</div>`;
                    return;
                }
                renderListaProyectos(contentArea, proyectos);
                break;

            case 'detalle':
                await renderDetalleProyecto(contentArea, params);
                break;

            case 'nuevo-proyecto':
                await renderNuevoProyecto(contentArea);
                break;

            case 'editar-proyecto':
                await renderEditarProyecto(contentArea, params);
                break;

            default:
                if (user) {
                    router.loadView('mis-proyectos');
                } else {
                    router.loadView('login');
                }
        }
    }
};

// === LÓGICA DE LOGOUT ===
function inicializarLogout() {
    const btnOpen = document.getElementById('btn-logout');
    const modal = document.getElementById('modal-logout');
    const btnCancel = document.getElementById('btn-cancel-logout');
    const btnConfirm = document.getElementById('btn-confirm-logout');

    // ABRIR
    if (btnOpen) {
        // Clonar nodo para limpiar eventos previos (Evita múltiples listeners)
        const newBtnOpen = btnOpen.cloneNode(true);
        btnOpen.parentNode.replaceChild(newBtnOpen, btnOpen);

        newBtnOpen.addEventListener('click', (e) => {
            e.preventDefault();
            if (modal) {
                modal.classList.remove('d-none');
                modal.style.display = 'flex'; // Forzar display flex para centrar
            }
        });
    }

    // CANCELAR
    if (btnCancel && modal) {
        const newBtnCancel = btnCancel.cloneNode(true);
        btnCancel.parentNode.replaceChild(newBtnCancel, btnCancel);

        newBtnCancel.addEventListener('click', (e) => {
            e.preventDefault();
            modal.classList.add('d-none');
            modal.style.display = 'none';
        });
    }

    // CONFIRMAR SALIDA
    if (btnConfirm) {
        const newBtnConfirm = btnConfirm.cloneNode(true);
        btnConfirm.parentNode.replaceChild(newBtnConfirm, btnConfirm);

        newBtnConfirm.addEventListener('click', (e) => {
            e.preventDefault();
            ejecutarSalida();
        });
    }
}

function ejecutarSalida() {
    sessionStorage.clear(); // Limpia todo (User + Estados de filtros)

    // Ocultar modal visualmente
    const modal = document.getElementById('modal-logout');
    if (modal) {
        modal.classList.add('d-none');
        modal.style.display = 'none';
    }

    // Redirigir
    router.loadView('login');
}