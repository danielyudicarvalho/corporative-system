namespace Application.ViewModel.Financeiro.TitulosReceber
{
    using Base;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.Financeiro;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;

    public class ConsultaTituloAReceberViewModel : BaseViewModel
    {
        [Display(Name = "CPF/CNPJ do Cliente:")]
        public string CpfCnpj { get; set; }

        [Display(Name = "Nome:")]
        public string Nome { get; set; }

        [Display(Name = "Número do Registro ou Visto:")]
        public string NumeroRegistroVisto { get; set; }

        [Display(Name = "Situação do Título:")]
        public ESituacaoTitulo? SituacaoValorID { get; set; }

        [Display(Name = "Tipo Critério Cobrança:")]
        public ETipoCriterioCobranca? TipoCriterioCobrancaID { get; set; }

        [Display(Name = "Tipo da Baixa:")]
        public ETipoBaixaTitulo? TipoBaixaValorID { get; set; }

        [Display(Name = "Com Saldo Até:")]
        public decimal? ComSaldoAte { get; set; }

        [Display(Name = "Taxa:")]
        public int? TaxaID { get; set; }

        [Display(Name = "Data de Vencimento Inicial:")]
        public DateTime? DataInicial { get; set; }

        [Display(Name = "Data de Vencimento Final:")]
        public DateTime? DataFinal { get; set; }

        [Display(Name = "ID:")]
        public int? TituloID { get; set; }

        [Display(Name = "Nosso Número:")]
        public string NossoNumero { get; set; }

        public List<ResultadoConsultaTituloAReceberViewModel> Titulos { get; set; } = new List<ResultadoConsultaTituloAReceberViewModel>();
    }
}