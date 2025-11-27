using ZXing.Net.Maui;

namespace MauiQRScanner;

public partial class MainPage : ContentPage
{
    private bool isScanning = true;
    private bool isTorchOn = false;
    private string lastScannedCode = string.Empty;

    public MainPage()
    {
        InitializeComponent();
        CheckCameraPermissions();
    }

    private async void CheckCameraPermissions()
    {
        var status = await Permissions.CheckStatusAsync<Permissions.Camera>();

        if (status != PermissionStatus.Granted)
        {
            status = await Permissions.RequestAsync<Permissions.Camera>();
        }

        if (status != PermissionStatus.Granted)
        {
            await DisplayAlert("Permiso denegado",
                "Se necesita acceso a la cámara para escanear códigos QR.",
                "OK");
        }
    }

    private void OnBarcodesDetected(object sender, BarcodeDetectionEventArgs e)
    {
        if (!isScanning) return;

        var barcode = e.Results?.FirstOrDefault();

        if (barcode != null && barcode.Value != lastScannedCode)
        {
            lastScannedCode = barcode.Value;

            MainThread.BeginInvokeOnMainThread(async () =>
            {
                barcodeResult.Text = barcode.Value;
                barcodeFormat.Text = $"Formato: {barcode.Format}";
                copyButton.IsVisible = true;

                try
                {
                    Vibration.Vibrate(TimeSpan.FromMilliseconds(200));
                }
                catch { }

                isScanning = false;
                cameraBarcodeReaderView.IsDetecting = false;
                toggleButton.Text = "Reanudar";

                // Navegar a selección de día
                await Navigation.PushAsync(new PaginaSeleccionDia(barcode.Value));
            });
        }
    }
    private void OnToggleScanning(object sender, EventArgs e)
    {
        isScanning = !isScanning;
        cameraBarcodeReaderView.IsDetecting = isScanning;
        toggleButton.Text = isScanning ? "Pausar" : "Reanudar";
    }

    private void OnToggleTorch(object sender, EventArgs e)
    {
        isTorchOn = !isTorchOn;
        cameraBarcodeReaderView.IsTorchOn = isTorchOn;
        torchButton.Text = isTorchOn ? "Apagar Luz" : "Encender Luz";
    }

    private async void OnCopyClicked(object sender, EventArgs e)
    {
        if (!string.IsNullOrEmpty(lastScannedCode))
        {
            await Clipboard.SetTextAsync(lastScannedCode);
            await DisplayAlert("Copiado", "El código ha sido copiado al portapapeles", "OK");
        }
    }
    private async void AlClickExportar(object sender, EventArgs e)
    {
        try
        {
            var servicioCSV = new Services.ServicioCSV();
            string rutaArchivo = servicioCSV.ObtenerRutaArchivo();

            if (File.Exists(rutaArchivo))
            {
                await Share.Default.RequestAsync(new ShareFileRequest
                {
                    Title = "Exportar Registros de Asistencia",
                    File = new ShareFile(rutaArchivo)
                });
            }
            else
            {
                await DisplayAlert("Sin registros", "No hay registros guardados aún.", "OK");
            }
        }
        catch (Exception ex)
        {
            await DisplayAlert("Error", $"No se pudo exportar: {ex.Message}", "OK");
        }
    }
}