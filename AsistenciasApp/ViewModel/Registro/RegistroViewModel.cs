using System.Globalization;
using AsistenciasApp.Dto;
using AsistenciasApp.Helpers;
using AsistenciasApp.Services;
using Prism.AppModel;

namespace AsistenciasApp.ViewModel.Registro
{
    public class RegistroViewModel : ViewModelBase, IPageLifecycleAware
    {
        private readonly IAsistenciaService asistenciaService;
        private readonly CultureInfo espanol = new("es-MX");
        private readonly IDispatcherTimer reloj;

        private string metodo = "Huella"; // lo que eligió el usuario: "Huella" o "Face ID"
        private string tipo = "Entrada";
        private bool camaraLista;
        private bool abierta; // false cuando ya salieron de la pantalla

        private Location? ubicacion;
        private DateTime horaUbicacion;

        // La página los llena, porque solo ella tiene la cámara
        public Func<Task>? EncenderCamara { get; set; }
        public Func<Task<byte[]>>? TomarFoto { get; set; }

        // ----- Lo que se ve -----
        private string titulo = "";
        public string Titulo { get => titulo; set => SetProperty(ref titulo, value); }

        private bool conRostro;
        public bool ConRostro
        {
            get => conRostro;
            set
            {
                SetProperty(ref conRostro, value);
                RaisePropertyChanged(nameof(ConHuella)); // depende de ConRostro
            }
        }
        public bool ConHuella => !ConRostro;

        private string mensaje = "";
        public string Mensaje { get => mensaje; set => SetProperty(ref mensaje, value); }

        private string fecha = "";
        public string Fecha { get => fecha; set => SetProperty(ref fecha, value); }

        private string hora = "";
        public string Hora { get => hora; set => SetProperty(ref hora, value); }

        private string latitud = "";
        public string Latitud { get => latitud; set => SetProperty(ref latitud, value); }

        private string longitud = "";
        public string Longitud { get => longitud; set => SetProperty(ref longitud, value); }

        private bool isRunning;
        public bool IsRunning { get => isRunning; set => SetProperty(ref isRunning, value); }

        public DelegateCommand Regresa { get; }
        public DelegateCommand Registra { get; }

        public RegistroViewModel(INavigationService navigationService, IPageDialogService pageDialogService,
                                 IAsistenciaService asistenciaService)
            : base(navigationService, pageDialogService)
        {
            this.asistenciaService = asistenciaService;

            Regresa = new DelegateCommand(async () => await NavigationService.GoBackAsync());
            Registra = new DelegateCommand(Registrar);

            // Mantiene la hora al día mientras la pantalla está abierta
            reloj = Application.Current!.Dispatcher.CreateTimer();
            reloj.Interval = TimeSpan.FromSeconds(1);
            reloj.Tick += (s, e) => MostrarHora();
        }

        // Recibe lo que mandó el menú, antes de que se vea la pantalla
        public override void Initialize(INavigationParameters parameters)
        {
            metodo = parameters.GetValue<string>("Metodo") ?? "Huella";
            tipo = asistenciaService.SiguienteTipo();

            ConRostro = metodo == "Face ID";
            Titulo = "Registrar " + tipo.ToLower();
            Mensaje = ConRostro ? "Abriendo la cámara…" : "Coloca tu dedo en el lector";
            Latitud = Longitud = "Buscando…";
            MostrarHora();
        }

        public async void OnAppearing()
        {
            abierta = true;
            reloj.Start();

            // Uno después del otro: el teléfono solo puede pedir un permiso a la vez
            if (ConRostro)
                await PrepararCamara();

            await BuscarUbicacion();
        }

        public void OnDisappearing()
        {
            abierta = false;
            reloj.Stop();
        }

        private void MostrarHora()
        {
            Fecha = DateTime.Now.ToString("dd/MM/yyyy", espanol);
            Hora = DateTime.Now.ToString("h:mm tt", espanol);
        }

        private void MostrarInstruccion()
        {
            Mensaje = ConRostro ? "Centra tu rostro en el óvalo" : "Coloca tu dedo en el lector";
        }

        private async Task PrepararCamara()
        {
            try
            {
                if (EncenderCamara == null || !await Permisos.Pedir<Permissions.Camera>())
                {
                    Mensaje = "Permite la cámara en los ajustes del teléfono";
                    return;
                }

                await EncenderCamara();
                camaraLista = true;
                MostrarInstruccion();
            }
            catch (Exception e)
            {
                Mensaje = "No se pudo abrir la cámara";
                Console.WriteLine("Error: PrepararCamara " + e);
            }
        }

        private async Task BuscarUbicacion()
        {
            ubicacion = null;
            Latitud = Longitud = "Buscando…";

            try
            {
                if (!await Permisos.Pedir<Permissions.LocationWhenInUse>())
                {
                    Mensaje = "Permite la ubicación en los ajustes del teléfono";
                }
                else
                {
                    var solicitud = new GeolocationRequest(GeolocationAccuracy.High, TimeSpan.FromSeconds(15));
                    ubicacion = await Geolocation.Default.GetLocationAsync(solicitud);
                    horaUbicacion = DateTime.Now;

                    if (ubicacion == null)
                        Mensaje = "No se encontró tu ubicación";
                }
            }
            catch (FeatureNotEnabledException)
            {
                Mensaje = "Enciende la ubicación del teléfono";
            }
            catch (Exception e)
            {
                Mensaje = "No se encontró tu ubicación";
                Console.WriteLine("Error: BuscarUbicacion " + e);
            }

            Latitud = ubicacion?.Latitude.ToString("0.0000", espanol) ?? "Sin dato";
            Longitud = ubicacion?.Longitude.ToString("0.0000", espanol) ?? "Sin dato";
        }

        private async void Registrar()
        {
            if (IsRunning) // evita registrar dos veces si tocan rápido
                return;

            try
            {
                IsRunning = true;
                MostrarInstruccion();

                // 1. Cámara y ubicación listas; si falta algo, Mensaje dice qué
                if (ConRostro && !camaraLista)
                    await PrepararCamara();
                if (ConRostro && !camaraLista)
                    return;

                if (ubicacion == null || DateTime.Now - horaUbicacion > TimeSpan.FromMinutes(1))
                    await BuscarUbicacion();
                Location? lugar = ubicacion;
                if (lugar == null || !abierta)
                    return;

                // 2. El teléfono debe tener una huella o un rostro registrado
                string aprobadaCon = await Biometria.ObtenerMetodo(metodo);
                if (aprobadaCon == "")
                {
                    await PageDialogService.DisplayAlertAsync("No se puede usar " + metodo,
                        "El teléfono no tiene nada registrado para confirmar que eres tú. Regístralo en sus ajustes o elige el otro método.", "OK");
                    return;
                }

                // 3. Foto de la persona
                byte[] foto = Array.Empty<byte>();
                if (ConRostro && TomarFoto != null)
                    foto = await TomarFoto();

                // 4. El teléfono confirma que es la persona
                if (!await Biometria.Confirmar(Titulo, "Confirma que eres tú"))
                {
                    if (ConRostro)
                        await PrepararCamara(); // enciende la cámara para otra foto

                    Mensaje = "No se confirmó tu identidad";
                    return;
                }

                // 5. El objeto con todo
                var asistencia = new DtoAsistencia
                {
                    ID_USUARIO = ObtenerUsuario()?.ID_USUARIO ?? 0,
                    TIPO = tipo,
                    FECHA_HORA = DateTime.Now,
                    LATITUD = lugar.Latitude,
                    LONGITUD = lugar.Longitude,
                    FOTO = foto,
                    APROBADA_CON = aprobadaCon,
                    ID_DISPOSITIVO = Dispositivo.ObtenerId()
                };
                asistenciaService.Registrar(asistencia);

                await PageDialogService.DisplayAlertAsync(tipo + " registrada",
                    $"{asistencia.FECHA_HORA.ToString("h:mm tt", espanol)}, aprobada con {aprobadaCon}.", "OK");
                await NavigationService.GoBackAsync();
            }
            catch (Exception e)
            {
                camaraLista = false; // en el siguiente intento se vuelve a encender
                Mensaje = "No se pudo registrar. Inténtalo de nuevo";
                Console.WriteLine("Error: Registrar " + e);
            }
            finally
            {
                IsRunning = false;
            }
        }
    }
}