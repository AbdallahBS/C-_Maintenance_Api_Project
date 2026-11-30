namespace MaintenanceApi.DTOs;

public class UpdateInterventionDto
{
    public string Equipement { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Priorite { get; set; } = "Moyenne";
    public string Statut { get; set; } = "En attente";
}