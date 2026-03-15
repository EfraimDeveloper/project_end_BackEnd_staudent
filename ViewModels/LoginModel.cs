using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;
namespace AlunosApi.ViewModels
{
    public class LoginModel
    {
        [Required(ErrorMessage ="Email é obrigatório")]
        [EmailAddress(ErrorMessage ="Formato de email inválido")]
        public string Email { get; set; }

        [Required(ErrorMessage ="Senha é obrigatória")]
        [StringLength(12,ErrorMessage = "A {0} senha deve conter no mínimo {2} e no máximo {1} caracteres", 
            MinimumLength = 6)]
        [DataType(DataType.Password)]
        public string Password { get; set; }


    }
}
