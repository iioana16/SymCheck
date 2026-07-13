namespace SymCheck.Server.Domain.Models
{
    public class DiseaseDetails
    {
        public string Disease { get; set; }

        public string Description { get; set; }

        public List<string> Symptoms { get; set; } = new();

        public List<string> Precautions { get; set; } = new();
    }
}