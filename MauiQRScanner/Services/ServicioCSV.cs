using MauiQRScanner.Models;

namespace MauiQRScanner.Services;

public class ServicioCSV
{
    private readonly string _nombreArchivo = "RegistroAsistencia.csv";
    private string _rutaArchivo;

    public ServicioCSV()
    {
        _rutaArchivo = Path.Combine(FileSystem.AppDataDirectory, _nombreArchivo);

        // Crear archivo con encabezados si no existe
        if (!File.Exists(_rutaArchivo))
        {
            File.WriteAllText(_rutaArchivo, "Folio,Dia,Actividad\n");
        }
    }

    public async Task<bool> GuardarRegistro(RegistroAsistencia registro)
    {
        try
        {
            // Validar duplicados
            if (await ExisteRegistro(registro))
            {
                return false;
            }

            // Agregar nueva línea al CSV
            string linea = $"{registro.Folio},{registro.Dia},{registro.Actividad}\n";
            await File.AppendAllTextAsync(_rutaArchivo, linea);

            return true;
        }
        catch
        {
            return false;
        }
    }

    public async Task<bool> ExisteRegistro(RegistroAsistencia registro)
    {
        try
        {
            if (!File.Exists(_rutaArchivo))
                return false;

            var lineas = await File.ReadAllLinesAsync(_rutaArchivo);

            foreach (var linea in lineas.Skip(1)) // Saltar encabezado
            {
                var partes = linea.Split(',');

                if (partes.Length >= 3)
                {
                    if (partes[0] == registro.Folio &&
                        partes[1] == registro.Dia &&
                        partes[2] == registro.Actividad)
                    {
                        return true;
                    }
                }
            }

            return false;
        }
        catch
        {
            return false;
        }
    }

    public string ObtenerRutaArchivo()
    {
        return _rutaArchivo;
    }
}