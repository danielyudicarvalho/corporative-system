using Domain.Logic.Entities.Cadastro.Arquivo;

namespace Application.ViewModel.Fiscalizacao.Comunicado
{
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using Base;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.Entities.Fiscalizacao.Cadastro;
    using Domain.Logic.Entities.Fiscalizacao.Comunicado;

    public class AnalisarDefesaComunicadoFiscalizacaoViewModel : BaseViewModel
    {
        public AnalisarDefesaComunicadoFiscalizacaoViewModel()
        {
            Motivos = new List<MotivoFiscalizacao>();
            Anexos = new List<Anexo>();
        }

        public string NumeroComunicado { get; set; }
        public int DefesaComunicadoFiscalizacaoID { get; set; }
        public List<Anexo> Anexos { get; set; }
        public DefesaComunicadoFiscalizacao DefesaComunicadoFiscalizacao { get; set; }

        [Display(Name = "Decisão:"), Required(ErrorMessage = "Campo Obrigatório!")]
        public ESituacaoAnalisarDefesa? SituacaoDefesaValorID { get; set; }

        [Display(Name = "Quantidade Dias Prorrogar:"), Required(ErrorMessage = "Campo Obrigatório!")]
        public int? Prazo { get; set; }

        [Display(Name = "Motivo do Indeferimento:"), Required(ErrorMessage = "Campo Obrigatório!")]
        public int? MotivoFiscalizacaoDefesaID { get; set; }
        public IEnumerable<MotivoFiscalizacao> Motivos { get; set; }

        [Display(Name = "Justificativa do Indeferimento:"), Required(ErrorMessage = "Campo Obrigatório!")]
        public string JustificativaIndeferimento { get; set; }
    }
}