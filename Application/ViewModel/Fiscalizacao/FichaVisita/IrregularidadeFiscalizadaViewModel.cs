namespace Application.ViewModel.Fiscalizacao.FichaVisita
{
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.Entities.Fiscalizacao;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.Web.Mvc;

    public class IrregularidadeFiscalizadaViewModel
    {
        public int AtividadeResponsavelFichaVisitaID { get; set; }
        public List<int> IrregularidadesFiscalizadaIDExcluir { get; set; }

        [Display(Name = "Irregularidade:"), Required(ErrorMessage = "Campo Obrigatório!")]
        public int IrregularidadeFiscalizadaID { get; set; }
        public List<IrregularidadeFiscalizada> Irregularidades { get; set; } = new List<IrregularidadeFiscalizada>();

        [Display(Name = "Observação para o Auto de Infração:"), AllowHtml, StringLength(5000, ErrorMessage = "A {0} deve possuir no máximo {1} caracteres!")]
        public string ObservacaoAutoInfracao { get; set; }

        public string Nome { get; set; }
        public string Descricao { get; set; }
        public int InfracaoID { get; set; }
        public int PenalidadeID { get; set; }
        public ESituacaoIrregularidadeFiscalizada SituacaoValorID { get; set; }

        public PenalidadeViewModel Penalidade { get; set; }
        public InfracaoViewModel Infracao { get; set; }
    }
}