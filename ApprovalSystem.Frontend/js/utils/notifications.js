export function showNotification(message, type = 'success') {
    // 1. Buscar o crear el contenedor principal
    let container = document.getElementById('toast-container');
    if (!container) {
        container = document.createElement('div');
        container.id = 'toast-container';
        document.body.appendChild(container);
    }

    // 2. Crear la tarjeta de la notificación
    const toast = document.createElement('div');
    toast.className = `toast-modern ${type}`;

    // Iconos según el tipo
    const icon = type === 'success' ? 'bi-check-circle-fill' : 'bi-x-circle-fill';

    toast.innerHTML = `
        <i class="bi ${icon}"></i>
        <span class="toast-msg">${message}</span>
    `;

    // 3. Agregar al contenedor
    container.appendChild(toast);

    // 4. Autodestrucción en 3 segundos
    setTimeout(() => {
        toast.classList.add('toast-hiding');
        toast.addEventListener('animationend', () => {
            toast.remove();
        });
    }, 3000);
}