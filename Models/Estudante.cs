using System.ComponentModel.DataAnnotations;
// Um namespace (espaço de nomes) agrupa identificadores relacionados (classes, funções, variáveis) para evitar conflitos de nomes em programação.
namespace CadastroEstudanteApi.Models
{
    public class Estudante
    {
        [Key]
        public int Id { get; set; }
        [Required(ErrorMessage = "O Nome do estudante é Obrigatorio")]
        public string Nome { get; set; }      
    }
}