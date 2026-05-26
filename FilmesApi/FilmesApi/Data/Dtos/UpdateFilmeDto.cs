using System.ComponentModel.DataAnnotations;

namespace FilmesApi.Data.Dtos
{
    public class UpdateFilmeDto
    {
        [Required(ErrorMessage = "Titulo do filme é obrigatório")]
        public string Titulo { get; set; }
        [Required(ErrorMessage = "O genredo do filme é obrigatorio")]
        [StringLength(50, ErrorMessage = "O Tamanho nao pode execeder 50 caracteres")]
        public string Genero { get; set; }

        [Required]
        [Range(70, 600, ErrorMessage = "O tamanho minimo é de 70 minutos e maior é de 600minutos")]
        public int Duracao { get; set; }


    }
}
