using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Domain.Logic.Entities.Fiscalizacao.Cadastro;
using Domain.Logic.Entities.Fiscalizacao.Comunicado;

namespace Application.ViewModel.Fiscalizacao.Comunicado
{
    public class ArquivarViewModel
    {
        public ArquivarViewModel()
        {
            Motivos = new List<MotivoFiscalizacao>();
        }

        public int ComunicadoFiscalizacaoID { get; set; }
        public ComunicadoFiscalizacao ComunicadoFiscalizacao { get; set; }

        [Display(Name = "Motivo:"), Required(ErrorMessage = "Campo Obrigatório!")]
        public int? MotivoFiscalizacaoArquivamentoID { get; set; }
        public IEnumerable<MotivoFiscalizacao> Motivos { get; set; }

        [Display(Name = "Justificativa:"), Required(ErrorMessage = "Campo Obrigatório!")]
        public string ObservacaoJustificativaArquivamento { get; set; }
    }
}