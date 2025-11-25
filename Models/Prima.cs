namespace PrimaAPI.Models;

public class Prima
{
    // Mapeo de las columnas de tu Excel
    public string PolTxtPrestacion { get; set; }
    public decimal PolNumPrima { get; set; }
    public int IdPeriodo { get; set; } 
    public bool EsValida { get; set; }
}