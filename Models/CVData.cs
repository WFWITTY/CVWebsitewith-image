using System.Collections.Generic;

namespace CVWebsite.Models
{
    public class CVData
    {
        public string Name { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public string Summary { get; set; } = string.Empty;
        public string ProfileUrl { get; set; } = "/images/Dinma.jpg"; 
        
        // Changed back to match your Controller's expectations
        public List<Education> Education { get; set; } = new List<Education>();
        public List<Experience> Experience { get; set; } = new List<Experience>();
        public List<Skill> Skills { get; set; } = new List<Skill>();
    }

    public class Education
    {
        public string Degree { get; set; } = string.Empty;
        public string Institution { get; set; } = string.Empty;
        public string GraduationYear { get; set; } = string.Empty; // Kept as string to match your CVController data
    }

    public class Experience
    {
        public string Role { get; set; } = string.Empty;
        public string Company { get; set; } = string.Empty;
        public int StartYear { get; set; }
        public string EndYear { get; set; } = string.Empty; // Changed to string for "Currently there" text
        public string Description { get; set; } = string.Empty;
    }

    public class Skill
    {
        public string Name { get; set; } = string.Empty;
    }

    public class TaxCalculation
    {
        public decimal TaxRate { get; set; }
        public decimal TaxAmount { get; set; }
        public decimal NetIncome { get; set; }
    }
}