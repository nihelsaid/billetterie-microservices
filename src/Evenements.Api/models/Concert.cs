namespace Evenements.Api.Models;

public class Concert
{
    public int Id { get; set; }
    public string Nom { get; set; } = "";
    public string Salle { get; set; } = "";
    public DateTime Date { get; set; }
    public int NombreDePlaces { get; set; }
    public decimal Prix { get; set; }
}