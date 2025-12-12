using System.Collections.Generic;

namespace quickeats.Models
{
    public class GalleryViewModel
    {
        // Single Gallery object for the upload form
        public Gallery NewGallery { get; set; } = new Gallery();

        // List of all uploaded images for display
        public List<Gallery> AllImages { get; set; } = new List<Gallery>();
    }
}
