namespace CVWebsite.Models

{

    public class GalleryImage

    {

        public int Id { get; set; }

        public string? FileName { get; set; }

        public string? UploaderName { get; set; }

        public DateTime UploadDate { get; set; } = DateTime.Now;

        public string ImagePath => "/images/gallery/" + FileName;

    }
}