export function setUser(user) {


  // 1. Detectamos el ID del rol 
  let roleId = 0;
  let roleName = "Usuario";

  if (user.role && user.role.id) {
    roleId = user.role.id;
    roleName = user.role.name;
  }
  else if (user.Role && user.Role.Id) {
    roleId = user.Role.Id;
    roleName = user.Role.Name;
  }

  else if (user.roleId) {
    roleId = user.roleId;
  }

  // 2. Creamos un objeto de usuario
  const usuarioNormalizado = {
    ...user,
    roleId: Number(roleId),
    roleName: roleName
  };

  console.log("✅ Usuario guardado en sesión:", usuarioNormalizado);
  sessionStorage.setItem('app_user', JSON.stringify(usuarioNormalizado));
}

export function getUser() {
  const userStr = sessionStorage.getItem('app_user');
  if (!userStr) return null;
  try {
    return JSON.parse(userStr);
  } catch (e) {
    console.error("Error sesión:", e);
    return null;
  }
}

export function logout() {
  sessionStorage.removeItem('app_user');
  sessionStorage.removeItem('proyectosRecientes');
}