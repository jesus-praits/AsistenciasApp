namespace AsistenciasApp.Helpers
{
    // Pide permisos del teléfono: ubicación, cámara, etc.
    public static class Permisos
    {
        // Devuelve true si el usuario dio el permiso
        public static async Task<bool> Pedir<TPermiso>() where TPermiso : Permissions.BasePermission, new()
        {
            // 1. Revisa si ya lo había dado
            PermissionStatus estado = await Permissions.CheckStatusAsync<TPermiso>();

            // 2. Si no, muestra la ventana del sistema
            if (estado != PermissionStatus.Granted)
                estado = await Permissions.RequestAsync<TPermiso>();

            return estado == PermissionStatus.Granted;
        }
    }
}