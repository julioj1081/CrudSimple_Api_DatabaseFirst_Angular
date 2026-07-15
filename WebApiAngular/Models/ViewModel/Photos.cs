using System.ComponentModel.DataAnnotations;

namespace WebApiAngular.Models.ViewModel
{
    public class Photos
    {
        public int IdPhoto { get; set; }
        [Required]
        public string Nombre { get; set; }
        [Required]
        public string Descripcion { get; set; }
        [Required]
        public string Url { get; set; }
    }
}
