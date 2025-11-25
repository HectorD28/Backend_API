namespace PrimaAPI.Models;

public class PrimaOutput
{
    public int IdPrima { get; set; }
    public string TipoPrestacion { get; set; }
    public decimal PrimaEmitida { get; set; }
    public decimal PrimaContabilidad { get; set; }
    public decimal Contabilidad { get; set; }
}