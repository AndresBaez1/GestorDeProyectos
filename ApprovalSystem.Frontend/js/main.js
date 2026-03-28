import { router } from './router.js';
import { getUser } from './session.js';

document.addEventListener('DOMContentLoaded', async () => {

    // 1. Cargar datos del usuario en el Navbar
    actualizarInfoUsuarioNavbar();

    // 2. Eventos Globales del Navbar
    const btnNew = document.getElementById('btn-new-project');
    if (btnNew) {
        btnNew.addEventListener('click', (e) => {
            e.preventDefault();
            router.loadView('nuevo-proyecto');
        });
    }

    const brand = document.querySelector('.navbar-brand-group');
    if (brand) {
        brand.style.cursor = 'pointer';
        brand.addEventListener('click', () => router.loadView('mis-proyectos'));
    }

    // 3. Iniciar la Aplicación
    const user = getUser();

    if (user) {

        await router.loadView('mis-proyectos');
    } else {

        await router.loadView('login');
    }
});

function actualizarInfoUsuarioNavbar() {
    const user = getUser();
    if (!user) return;

    const nameEl = document.getElementById('user-name');
    const roleEl = document.getElementById('user-role');
    const initialEl = document.getElementById('user-initial');

    const roles = {
        1: 'Líder de Área',
        2: 'Gerente',
        3: 'Director',
        4: 'Comité Técnico'
    };

    if (nameEl) nameEl.textContent = user.name || 'Usuario';
    if (roleEl) roleEl.textContent = roles[user.roleId] || 'Rol ' + user.roleId;
    if (initialEl) initialEl.textContent = (user.name || 'U').charAt(0).toUpperCase();
}