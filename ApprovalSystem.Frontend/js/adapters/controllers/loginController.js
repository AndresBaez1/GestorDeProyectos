import { UserApi } from "../../infrastructure/api/userApi.js";
import { setUser } from "../../session.js";
import { LoginView } from "../views/loginView.js";
import { router } from "../../router.js";

export async function initLogin(container) {

  // 1. CONFIGURACIÓN DINÁMICA
  let api;
  try {
    const config = await fetch('settings.json').then(r => r.json());
    api = new UserApi(`${config.apiBaseUrl}/api`);
  } catch (error) {
    console.error("Error cargando configuración:", error);
    container.innerHTML = `<div class="alert alert-danger">Error: No se pudo cargar la configuración del sistema.</div>`;
    return;
  }

  // 2. INICIALIZAR VISTA
  const view = new LoginView();

  // 3. RENDERIZAR (DIBUJAR EN PANTALLA)
  view.renderLayout(container);

  // 4. CARGAR DATOS DE USUARIOS
  try {
    const users = await api.getAll();

    if (users && users.length > 0) {
      view.renderUsuarios(users);
    } else {
      view.mostrarError("No se pudieron cargar los usuarios. Verifica la conexión con la API.");
    }
  } catch (error) {
    console.error("Error crítico cargando usuarios:", error);
    view.mostrarError(`Error de conexión: ${error.message}`);
  }

  // 5. EVENTO DE LOGIN
  view.onLoginSeleccionado(async (usuario) => {
    if (!usuario) {
      alert("Por favor seleccione un usuario");
      return;
    }

    setUser(usuario);

    await router.loadView('mis-proyectos');
  });
}