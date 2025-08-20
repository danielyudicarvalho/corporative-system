namespace Application.ViewModel.Fiscalizacao.Cadastro.MotivoFiscalizacao
{
    using System.ComponentModel.DataAnnotations;
    using System.Linq;
    using Base;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.Fiscalizacao;
    using Domain.Logic.Entities.Fiscalizacao.Cadastro;
    public class PesquisaMotivoFiscalizacaoViewModel : BaseViewModel
    {
        [StringLength(256, ErrorMessage = "Máximo 200 caracteres!")]
        [Display(Name = "Descrição:")]
        public string Descricao { get; set; }

        [Display(Name = "Tipo:")]
        public ETipoMotivoFiscalizacao? TipoMotivoFiscalizacaoValorID { get; set; }

        [Display(Name = "Situação:")]
        public ESituacaoMotivoFiscalizacao? SituacaoValorID { get; set; }

        [Display(Name = "Apresentar motivo no mapa da fiscalização?")]
        public bool PermiteVisualizarMapa { get; set; }

        public IQueryable<MotivoFiscalizacao> Motivos { get; set; }
    }
}
