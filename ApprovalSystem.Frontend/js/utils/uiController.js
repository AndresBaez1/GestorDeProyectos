import { getUser } from '../session.js';

export function actualizarBarraNavegacion() {
    const user = getUser();

    if (!user) return;

    // 1. Referencias al DOM
    const lblName = document.getElementById('user-name');
    const lblRole = document.getElementById('user-role');
    const lblInit = document.getElementById('user-initial');

    // 2. Mapeo de Roles 
    const roles = {
        1: 'Líder de Área',
        2: 'Gerente',
        3: 'Director',
        4: 'Comité Técnico'
    };

    // 3. Inyectar datos
    if (lblName) {
        lblName.innerText = user.name || 'Usuario';
    }

    if (lblRole) {
        // Muestra el nombre del rol o "Rol X" si no está en la lista
        lblRole.innerText = roles[user.roleId] || `Rol ${user.roleId}`;
    }

    if (lblInit) {
        // Primera letra del nombre en mayúscula
        lblInit.innerText = (user.name || 'U').charAt(0).toUpperCase();
    }
}