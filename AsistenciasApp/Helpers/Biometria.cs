using Plugin.Maui.Biometric;

namespace AsistenciasApp.Helpers
{
    // Huella y Face ID. La app nunca recibe la huella ni el rostro: el teléfono solo contesta sí o no
    public static class Biometria
    {
        // Con qué puede confirmar este teléfono según lo que eligió el usuario; "" si no hay nada registrado
        public static async Task<string> ObtenerMetodo(string elegido)
        {
            BiometricType[] tipos = await BiometricAuthenticationService.Default.GetEnrolledBiometricTypesAsync();

            if (elegido == "Face ID" && tipos.Contains(BiometricType.Face))
                return "Face ID";

            // La mayoría de los Android no prestan el rostro a las apps: se confirma con la huella
            return tipos.Contains(BiometricType.Fingerprint) ? "Huella" : "";
        }

        // Muestra la ventana del sistema y devuelve true si reconoció a la persona
        public static async Task<bool> Confirmar(string titulo, string mensaje)
        {
            var solicitud = new AuthenticationRequest
            {
                Title = titulo,
                Subtitle = mensaje,
                Description = "",
                NegativeText = "Cancelar",
                AllowPasswordAuth = false,                // no acepta el PIN en lugar de la huella
                AuthStrength = AuthenticatorStrength.Weak // acepta todos los lectores que Android presta a las apps
            };

            AuthenticationResponse respuesta =
                await BiometricAuthenticationService.Default.AuthenticateAsync(solicitud, CancellationToken.None);

            return respuesta.Status == BiometricResponseStatus.Success;
        }
    }
}