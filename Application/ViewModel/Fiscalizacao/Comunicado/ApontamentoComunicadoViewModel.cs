using System.ComponentModel.DataAnnotations;

namespace Application.ViewModel.Fiscalizacao.Comunicado
{
    public class ApontamentoComunicadoViewModel
    {

        public int ComunicadoFiscalizacaoID { get; set; }

        [Display(Name = "Observação:"), Required(ErrorMessage = "Campo Obrigatório!")]
        public string ObservacaoJustificativaArquivamento { get; set; }
    }
}