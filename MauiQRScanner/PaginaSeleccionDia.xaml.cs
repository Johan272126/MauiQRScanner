namespace MauiQRScanner;

public partial class PaginaSeleccionDia : ContentPage
{
    private string folioEscaneado;

    public PaginaSeleccionDia(string folio)
    {
        InitializeComponent();
        folioEscaneado = folio;
        etiquetaFolio.Text = folio;
    }

    private async void AlClickDia1(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new PaginaSeleccionActividad(folioEscaneado, "1 Diciembre 2025"));
    }

    private async void AlClickDia2(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new PaginaSeleccionActividad(folioEscaneado, "2 Diciembre 2025"));
    }

    private async void AlClickCancelar(object sender, EventArgs e)
    {
        await Navigation.PopToRootAsync();
    }
}