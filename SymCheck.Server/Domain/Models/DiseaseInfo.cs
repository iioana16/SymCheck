namespace SymCheck.Server.Domain.Models
{
    public class DiseaseInfo
    {
        public string Disease { get; set; }
        public string Description { get; set; }
        public List<string> Precautions { get; set; }
    }
}
