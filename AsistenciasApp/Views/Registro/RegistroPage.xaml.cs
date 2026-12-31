using AsistenciasApp.Helpers;
using AsistenciasApp.ViewModel.Registro;
using CommunityToolkit.Maui.Core;
using CommunityToolkit.Maui.Views;

namespace AsistenciasApp.Views.Registro
{
    public partial class RegistroPage : ContentPage
    {
        private CameraView? camara;
        private bool visible;

        public RegistroPage()
        {
            InitializeComponent();
        }

        // Le presta al ViewModel las dos acciones de la cámara
        protected override void OnBindingContextChanged()
        {
            base.OnBindingContextChanged();

            if (BindingContext is RegistroViewModel vm)
            {
                vm.EncenderCamara = EncenderCamara;
                vm.TomarFoto = TomarFoto;
            }
        }

        protected override void OnAppearing()
        {
            base.OnAppearing();
            visible = true;

            if (BindingContext is RegistroViewModel vm && vm.ConRostro)
                BarraEstado.IconosClaros();
            else
                BarraEstado.IconosOscuros();
        }

        // Al salir se apaga la cámara
        protected override async void OnDisappearing()
        {
            base.OnDisappearing();
            visible = false;

            if (camara?.Handler == null)
                return;

            camara.StopCameraPreview();

            // Si salieron muy rápido, la cámara apenas se estaba conectando: se apaga otra vez y se suelta
            await Task.Delay(3000);
            if (!visible)
            {
                camara.StopCameraPreview();
                camara.Handler?.DisconnectHandler();
            }
        }

        private async Task EncenderCamara()
        {
            // Ya existe: quita la foto y vuelve a mostrar el video
            if (camara != null)
            {
                await camara.StartCameraPreview(CancellationToken.None);
                imagenFoto.IsVisible = false;
                return;
            }

            // Se crea aquí y no en el XAML para que con Huella nunca se encienda
            var nueva = new CameraView { ImageCaptureResolution = new Size(1280, 960) };
            nueva.HandlerChanged += LlenarPantalla;
            HandlerProperties.SetDisconnectPolicy(nueva, HandlerDisconnectPolicy.Manual); // la suelta OnDisappearing

            var camaras = await nueva.GetAvailableCameras(CancellationToken.None);
            nueva.SelectedCamera = camaras.FirstOrDefault(c => c.Position == CameraPosition.Front) ?? camaras.First();

            // Si regresaron mientras se preparaba, ya no se enciende
            if (!visible)
                return;

            camara = nueva;
            marcoCamara.Content = camara;
        }

        private async Task<byte[]> TomarFoto()
        {
            // Si en 10 segundos no hay foto, deja de esperar y marca error
            using var limite = new CancellationTokenSource(TimeSpan.FromSeconds(10));
            using Stream captura = await camara!.CaptureImage(limite.Token);
            using var memoria = new MemoryStream();
            await captura.CopyToAsync(memoria);
            byte[] foto = memoria.ToArray();

            // Deja la foto a la vista y suelta la cámara, porque Face ID también la necesita
            imagenFoto.Source = ImageSource.FromStream(() => new MemoryStream(foto));
            imagenFoto.IsVisible = true;
            camara.StopCameraPreview();

            return foto;
        }

        // Android deja franjas negras a los lados del video; iOS ya lo muestra completo
        private void LlenarPantalla(object? sender, EventArgs e)
        {
#if ANDROID
            if (camara?.Handler?.PlatformView is AndroidX.Camera.View.PreviewView vista)
                vista.SetScaleType(AndroidX.Camera.View.PreviewView.ScaleType.FillCenter!);
#endif
        }
    }
}