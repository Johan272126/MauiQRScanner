namespace MauiQRScanner.Models;

public class RegistroAsistencia
{
    public string Folio { get; set; }
    public string Dia { get; set; }
    public string Actividad { get; set; }

    public RegistroAsistencia()
    {
        Folio = string.Empty;
        Dia = string.Empty;
        Actividad = string.Empty;
    }

    public RegistroAsistencia(string folio, string dia, string actividad)
    {
        Folio = folio;
        Dia = dia;
        Actividad = actividad;
    }
}