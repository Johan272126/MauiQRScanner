using MauiQRScanner.Models;
using MauiQRScanner.Services;

namespace MauiQRScanner;

public partial class PaginaSeleccionActividad : ContentPage
{
    private string folioEscaneado;
    private string diaSeleccionado;
    private ServicioCSV servicioCSV;

    private Dictionary<string, List<string>> actividadesPorDia = new Dictionary<string, List<string>>
    {
        { "1 Diciembre 2025", new List<string>
            {
                "Carrera de Radio Control",
                "Taller de mecánica de emergencia para mujeres"
            }
        },
        { "2 Diciembre 2025", new List<string>
            {
                "Competencia pitstop"
            }
        }
    };

    public PaginaSeleccionActividad(string folio, string dia)
    {
        InitializeComponent();
        folioEscaneado = folio;
        diaSeleccionado = dia;
        servicioCSV = new ServicioCSV();

        etiquetaFolio.Text = folio;
        etiquetaDia.Text = dia;

        CargarActividades();
    }

    private void CargarActividades()
    {
        if (actividadesPorDia.ContainsKey(diaSeleccionado))
        {
            var actividades = actividadesPorDia[diaSeleccionado];

            foreach (var actividad in actividades)
            {
                var boton = new Button
                {
                    Text = actividad,
                    HeightRequest = 70,
                    FontSize = 16,
                    BackgroundColor = Colors.Purple,
                    TextColor = Colors.White
                };

                boton.Clicked += async (s, e) => await AlClickActividad(actividad);

                contenedorActividades.Children.Add(boton);
            }
        }
    }

    private async Task AlClickActividad(string actividad)
    {
        var registro = new RegistroAsistencia(folioEscaneado, diaSeleccionado, actividad);

        bool guardado = await servicioCSV.GuardarRegistro(registro);
        if (guardado)
        {
            await DisplayAlert("¡Registrado!",
                $"Folio: {folioEscaneado}\nDía: {diaSeleccionado}\nActividad: {actividad}\n\n¡Registro exitoso!",
                "OK");

            await Navigation.PopToRootAsync();
        }
        else
        {
            await DisplayAlert("Ya registrado",
                "Este folio ya está registrado en esta actividad para este día.",
                "OK");
        }
    }

    private async void AlClickCancelar(object sender, EventArgs e)
    {
        await Navigation.PopToRootAsync();
    }
}