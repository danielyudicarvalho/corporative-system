using System.ComponentModel.DataAnnotations;
using Application.ViewModel.Base;
using Application.ViewModel.Cadastro.Arquivo.Anexo;

namespace Application.ViewModel.Ouvidoria.Manifesto
{
    public class ConsultaPublicaManifestoViewModel : BaseViewModel
    {
        [Required(ErrorMessage = "Informe o número da figura!"), Display(Name = "Verificação de segurança:")]
        public string ValorCaptcha { get; set; }

        [Display(Name = "Nº Protocolo:"), Required(ErrorMessage = "Informe o Nº do Protocolo!"), StringLength(17, ErrorMessage = "Máximo 17 caracteres!")]
        public string NumeroProtocolo { get; set; }
        
        public Domain.Logic.Entities.Ouvidoria.Manifesto Manifesto { get; set; }

        public AnexoViewModel AnexoViewModel { get; set; }

    }
}