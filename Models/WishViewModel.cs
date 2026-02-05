using System.ComponentModel.DataAnnotations;

namespace WishListWeb.Models
{
    public class WishViewModel
    {
        public int Id { get; set; }
        
        [Required(ErrorMessage = "Título é obrigatório")]
        [MaxLength(200)]
        public string Titulo { get; set; }
        
        [MaxLength(1000)]
        public string Descricao { get; set; }
        
        [Required(ErrorMessage = "Categoria é obrigatória")]
        public string Categoria { get; set; }
        
        [Required(ErrorMessage = "Prioridade é obrigatória")]
        public string Prioridade { get; set; }
        
        [MaxLength(500)]
        public string Link { get; set; }
        
        [MaxLength(500)]
        public string ImagemUrl { get; set; }
        
        public string Status { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}