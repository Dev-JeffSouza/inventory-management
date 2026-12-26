using System.ComponentModel.DataAnnotations;

namespace InventoryManagement.Web.Models.Product
{
    public class CreateViewModel
    {
        [Required(ErrorMessage = "Descrição obrigatória.")]
        public required string Description { get; set; }


        [Required(ErrorMessage = "A unidade de volume é obrigatório.")]
        public int? Codvol { get; set; }


        [Required(ErrorMessage = "A marca é obrigatória.")]
        public required string Mark { get; set; }


        [Required(ErrorMessage = "O preço é obrigatório.")]
        [Range(0.01, 999999.99, ErrorMessage = "O preço deve ser maior que zero.")]
        public decimal? Price { get; set; }


        [Required(ErrorMessage = "O fornecedor é obrigatório.")]
        public int? CodParc { get; set; }


        [Required(ErrorMessage = "O custo é obrigatório.")]
        [Range(0.01, 999999.99, ErrorMessage = "O custo deve ser maior que zero.")]
        public decimal? Cost { get; set; }


        [Required(ErrorMessage = "O estoque inicial é obrigatório.")]
        [Range(0.01, 999999.99, ErrorMessage = "A quantidade em estoque deve ser maior que zero.")]
        public decimal? Quantity { get; set; }


        [Required(ErrorMessage = "O local de estoque é obrigatório.")]
        public int? CodLocal { get; set; }


        [Required(ErrorMessage = "O estoque mínimo é obrigatório.")]
        [Range(0, 999999.99, ErrorMessage = "O estoque mínimo não pode ser negativo.")]
        public decimal? StockMin { get; set; }


        [Required(ErrorMessage = "O estoque máximo é obrigatório.")]
        [Range(0.01, 999999.99, ErrorMessage = "A quantidade em Estoque Máximo deve ser maior que zero.")]
        public decimal? StockMax { get; set; }
    }
}