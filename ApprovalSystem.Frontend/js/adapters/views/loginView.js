import { showNotification } from '../../utils/notifications.js';

export class LoginView {
  constructor(selectId, btnId) {
    this.selectId = selectId || 'usuarioSelect';
    this.btnId = btnId || 'btnLogin';
    this.usuarios = [];
  }

  renderLayout(container) {
    container.innerHTML = `
            <div class="row justify-content-center align-items-center min-vh-100 fade-in">
                <div class="col-md-5 col-lg-4">
                    <div class="card border-0 shadow-lg rounded-4 overflow-hidden login-card-container">
                        <div class="card-body p-5 text-center">
                            
                            <div class="mb-4 text-primary login-icon-box">
                                <i class="bi bi-shield-lock-fill"></i>
                            </div>
                            
                            <h3 class="fw-bold mb-1 text-dark">Bienvenido</h3>
                            <p class="text-muted mb-4 small">Sistema de Gestión de Aprobaciones</p>

                            <div id="login-error-msg" class="alert alert-danger d-none text-start p-2 small mb-3"></div>

                            <div class="form-floating mb-3 text-start">
                                <select class="form-select fw-bold text-primary" id="${this.selectId}" aria-label="Seleccionar Usuario">
                                    <option value="" selected>Cargando usuarios...</option>
                                </select>
                                <label for="${this.selectId}">Usuario</label>
                            </div>

                            <button id="${this.btnId}" class="btn btn-primary w-100 py-3 fw-bold rounded-3 shadow-sm transition-btn">
                                INGRESAR AL SISTEMA
                            </button>
                        </div>
                        <div class="card-footer bg-light p-3 text-center border-0">
                            <small class="text-muted fw-bold footer-credits">Desarrollado por Andrés Báez</small>
                        </div>
                    </div>
                </div>
            </div>
        `;
  }

  renderUsuarios(users) {
    this.usuarios = users;
    const select = document.getElementById(this.selectId);

    if (select) {
      select.innerHTML = '<option value="" selected>-- Seleccionar Usuario --</option>';

      users.forEach(u => {
        const option = document.createElement('option');

        option.value = u.id || u.Id;


        const roleName = u.role?.name || u.Role?.Name || 'Usuario';
        const name = u.name || u.Name || 'Sin Nombre';

        option.textContent = `${name} (${roleName})`;
        select.appendChild(option);
      });
    }
  }

  mostrarError(mensaje) {
    const errorDiv = document.getElementById('login-error-msg');
    if (errorDiv) {
      errorDiv.textContent = mensaje;
      errorDiv.classList.remove('d-none');
    } else {
      showNotification(mensaje, 'error');
    }
  }

  onLoginSeleccionado(callback) {
    const btn = document.getElementById(this.btnId);
    const select = document.getElementById(this.selectId);

    if (btn && select) {
      btn.onclick = () => {
        const userId = select.value;

        if (!userId) {
          showNotification("⚠️ Por favor, selecciona un usuario.", "error");

          // Efecto visual de error
          select.classList.add('is-invalid');
          setTimeout(() => select.classList.remove('is-invalid'), 500);
          return;
        }

        const usuarioEncontrado = this.usuarios.find(u => (u.id || u.Id) == userId);

        if (usuarioEncontrado) {
          callback(usuarioEncontrado);
        } else {
          this.mostrarError("Error: El usuario seleccionado no es válido.");
        }
      };
    }
  }
}