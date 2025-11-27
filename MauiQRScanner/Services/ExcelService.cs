using OfficeOpenXml;
using MauiQRScanner.Models;

namespace MauiQRScanner.Services;

public class ExcelService
{
    private readonly string _fileName = "RegistroAsistencia.xlsx";
    private string _filePath;

    public ExcelService()
    {
        OfficeOpenXml.ExcelPackage.LicenseContext = OfficeOpenXml.LicenseContext.NonCommercial;
        _filePath = Path.Combine(FileSystem.AppDataDirectory, _fileName);
    }

    public async Task<bool> GuardarRegistro(RegistroAsistencia registro)
    {
        try
        {
            FileInfo file = new FileInfo(_filePath);

            using (var package = new ExcelPackage(file))
            {
                var worksheet = package.Workbook.Worksheets.FirstOrDefault()
                    ?? package.Workbook.Worksheets.Add("Registros");

                // Crear encabezados si es nuevo
                if (worksheet.Dimension == null)
                {
                    worksheet.Cells[1, 1].Value = "Folio";
                    worksheet.Cells[1, 2].Value = "Día";
                    worksheet.Cells[1, 3].Value = "Actividad";
                }

                // Validar duplicados
                if (await ExisteRegistro(registro))
                {
                    return false; // Ya existe
                }

                // Agregar nuevo registro
                int row = worksheet.Dimension?.Rows + 1 ?? 2;
                worksheet.Cells[row, 1].Value = registro.Folio;
                worksheet.Cells[row, 2].Value = registro.Dia;
                worksheet.Cells[row, 3].Value = registro.Actividad;

                await package.SaveAsync();
                return true;
            }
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
            FileInfo file = new FileInfo(_filePath);

            if (!file.Exists)
                return false;

            using (var package = new ExcelPackage(file))
            {
                var worksheet = package.Workbook.Worksheets.FirstOrDefault();

                if (worksheet == null || worksheet.Dimension == null)
                    return false;

                for (int row = 2; row <= worksheet.Dimension.Rows; row++)
                {
                    var folio = worksheet.Cells[row, 1].Value?.ToString();
                    var dia = worksheet.Cells[row, 2].Value?.ToString();
                    var actividad = worksheet.Cells[row, 3].Value?.ToString();

                    if (folio == registro.Folio &&
                        dia == registro.Dia &&
                        actividad == registro.Actividad)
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

    public string GetFilePath()
    {
        return _filePath;
    }
}