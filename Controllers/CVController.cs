using System.Diagnostics;
using CVWebsite.Models;
using Microsoft.AspNetCore.Mvc;
using MySql.Data.MySqlClient;

namespace CVWebsite.Controllers
{
    public class CVController : Controller
    {    
        private string connectionString = "server=localhost;database=cvdatabase;user=root;password=Worldfamous; AllowPublicKeyRetrieval=True;SslMode=Disabled;";
        private IWebHostEnvironment _webHostEnvironment;
        public CVController(IWebHostEnvironment webHostEnvironment)
        {
            _webHostEnvironment = webHostEnvironment;
        }

        public IActionResult Index()
        { 
            var data = GetCVData();
            return View(data);
        }

        public IActionResult Gallery()
        {
            List<GalleryImage> images = new List<GalleryImage>();

            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                conn.Open();
                string sql = "SELECT * FROM GalleryImages ORDER BY UploadDate DESC";
                using (MySqlCommand cmd = new MySqlCommand(sql, conn))
                {
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            images.Add(new GalleryImage
                            {
                                Id = Convert.ToInt32(reader["Id"]),
                                FileName = reader["FileName"].ToString(),
                                UploaderName = reader["UploaderName"].ToString(),
                                UploadDate = Convert.ToDateTime(reader["UploadDate"])
                            });
                        }
                    }
                }
            }
            return View(images);
        }
        [HttpPost]
        public async Task<IActionResult> UploadToGallery(IFormFile photo, string uploaderName)
        {
            if (photo != null && photo.Length > 0)
            {
                var folderPath = Path.Combine(_webHostEnvironment.WebRootPath, "images", "gallery");
                if (!Directory.Exists(folderPath)) Directory.CreateDirectory(folderPath);

                var fileName = Guid.NewGuid().ToString() + Path.GetExtension(photo.FileName);
                var filePath = Path.Combine(folderPath, fileName);

                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await photo.CopyToAsync(stream);
                }

                using (MySqlConnection conn = new MySqlConnection(connectionString))
                {
                    conn.Open();
                    string sql = "INSERT INTO GalleryImages (FileName, UploaderName) VALUES (@fn, @un)";
                    using (MySqlCommand cmd = new MySqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@fn", fileName);
                        cmd.Parameters.AddWithValue("@un", uploaderName ?? "Visitor");
                        cmd.ExecuteNonQuery();
                    }
                }
            }
            return RedirectToAction("Gallery");
        }

        public IActionResult Education()
        {
            var data = GetCVData();
            return View(data);
        }
        
        public IActionResult Experience()
        {
            var data = GetCVData();
            return View(data);
        }
        
        public IActionResult Skills()
        {
            var data = GetCVData();
            return View(data);
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [HttpGet]
        [Route("CV/TaxCalculator")]
        public IActionResult TaxCalculator()
        {
            return View();
        }

        [HttpPost]
        [Route("CV/TaxCalculator")]
        public IActionResult TaxCalculator(decimal income, string country)
        {
            var taxCalculator = new TaxCalculation
            {
                TaxRate = GetTaxRate(country),
            };

            taxCalculator.TaxAmount = income * taxCalculator.TaxRate;
            taxCalculator.NetIncome = income - taxCalculator.TaxAmount;
            
            ViewBag.TaxAmount = taxCalculator.TaxAmount;
            ViewBag.TaxRate = taxCalculator.TaxRate;
            ViewBag.TaxResult = $"The estimated tax amount is: {taxCalculator.TaxAmount:C}, Net Income: {taxCalculator.NetIncome:C}";

            return View();
        }

        private static decimal GetTaxRate(string country)
        {
            return country switch
            {
                "Nigeria" => 0.2m,
                "USA" => 0.25m,
                "UK" => 0.22m,
                _ => 0.2m
            };
        }

        private static CVData GetCVData() =>
            new CVData
            {
                Name = "Chidinma, Ezenwaka Peace",
                Title = "Software Developer",
                Summary = "Entry-level software developer with expertise in C#, ASP.NET Core, and web development.",
                ProfileUrl = "/images/Dinma.jpg", 
                Education = new List<Education>
                {
                    new Education
                    {
                        Degree = "B.Sc. in Human Physiology",
                        Institution = "UNIVERSITY OF NIGERIA, ENUGU CAMPUS",
                        GraduationYear = "2024"
                    }
                },
                Experience = new List<Experience>
                {
                   new Experience
                   {
                        Company = "Odyssey Educational Foundation",
                        Role = "Intern",
                        StartYear = 2026,
                        EndYear = "Currently there",
                        Description = "Working currently as a volunteer"
                   },
                },
                Skills = new List<Skill>
                {
                    new Skill { Name = "C#" },
                    new Skill { Name = "ASP.NET Core" },
                    new Skill { Name = "COPYWRITING" }
                }
            };
    }
}