namespace Application.ViewModel.Diaria.Especie.Manutencao
{
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using Base;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.Diaria;
    public class ConsultaDiariaEspeciePagamentoViewModel : BaseViewModel
    {
        [Display(Name = "Espécie:")]
        public EEspeciePagamento? EspecieValorID { get; set; }
        [Display(Name = "Tipo beneficiário:")]
        public ETipoBeneficiario? TipoBeneficiarioValorID { get; set; }
        [Display(Name = "Exercício:")]

        [Range(2020,9999,ErrorMessage = "Informe um exercício válido!")]
        public int? Exercicio { get; set; }

        [Display(Name = "Situação:")]
        public ESituacaoDiariaEspeciePagamento? SituacaoValorID { get; set; }
        public IList<ResultadoConsultaDiariaEspeciePagamentoViewModel> EspeciesPagamento { get; set; } = new List<ResultadoConsultaDiariaEspeciePagamentoViewModel>();

    }
}
