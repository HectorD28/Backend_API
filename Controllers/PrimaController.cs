using Microsoft.AspNetCore.Mvc;
using PrimaAPI.Models; 
using OfficeOpenXml; 
using System.Globalization;

namespace PrimaAPI.Controllers;

[Route("api/[controller]")]
[ApiController]
public class PrimasController : ControllerBase
{
    // POST: api/Primas/Subir
    [HttpPost("Subir")]
    public async Task<ActionResult<IEnumerable<PrimaOutput>>> CargarExcel(IFormFile file)
    {
        if (file == null || file.Length == 0)
            return BadRequest("Por favor sube un archivo Excel.");

        //ExcelPackage.LicenseContext = LicenseContext.NonCommercial;
        var listaResultados = new List<PrimaOutput>();

        // Valores de contabilidad teóricos
        var primasContabilidad = new Dictionary<string, decimal>
        {
            { "SOBREVIVENCIA", 24546728.33m },
            { "INVALIDEZ", 2914568.39m },
            { "JUBILACIÓN ANTICIPADA", 1118992.38m },
            { "JUBILACIÓN LEGAL", 145900.42m }
        };

        using (var stream = new MemoryStream())  
        {
            await file.CopyToAsync(stream);
            using (var package = new ExcelPackage(stream))
            {
                var worksheet = package.Workbook.Worksheets[0];
                int rowCount = worksheet.Dimension.Rows;
                var entradas = new List<Prima>();

                // 1. LEER EXCEL 
                for (int row = 2; row <= rowCount; row++)
                {
                    var polTxtPrestacion = worksheet.Cells[row, 5].Text.Trim();
                    if (!string.IsNullOrEmpty(polTxtPrestacion))
                    {
                        entradas.Add(new Prima
                        {
                            PolTxtPrestacion = polTxtPrestacion,
                            PolNumPrima = worksheet.Cells[row, 19].GetValue<int>(),
                            IdPeriodo = worksheet.Cells[row, 169].GetValue<int>(),
                            EsValida = true
                        });
                    }
                }

                // 2. PROCESAR (LINQ)
                listaResultados = entradas
                    .Where(x => x.EsValida)
                    .Select(x => new 
                    {
                        x.IdPeriodo,
                        TipoPrestacion = x.PolTxtPrestacion.StartsWith("INVALIDEZ")  ? "INVALIDEZ" : x.PolTxtPrestacion,
                        x.PolNumPrima
                    })
                    .GroupBy(x => x.TipoPrestacion)
                    .Select(g => 
                    {
                        var tipo = g.Key;
                        var primaContabilidad = primasContabilidad.ContainsKey(tipo) ? primasContabilidad[tipo] : 0;
                        var primaEmitida = g.Sum(x => x.PolNumPrima);
                        
                        return new PrimaOutput 
                        {
                            IdPrima = g.First().IdPeriodo,
                            TipoPrestacion = tipo,
                            PrimaEmitida = primaEmitida,
                            PrimaContabilidad = primaContabilidad,
                            Contabilidad = primaEmitida - primaContabilidad
                        };
                    })
                    .ToList();
            }
        }

        return Ok(listaResultados);
    }
}