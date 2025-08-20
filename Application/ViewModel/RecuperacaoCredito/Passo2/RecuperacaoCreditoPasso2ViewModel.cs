namespace Application.ViewModel.RecuperacaoCredito.Passo2
{
    using Domain.Logic.ConstantTypes.Processo.AutoInfracao;
    using Fiscalizacao.FichaVisita;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;

    public class RecuperacaoCreditoPasso2ViewModel : RecuperacaoCreditoMenuViewModel
    {
        public int PessoaID { get; set; }
        public int? ProcessoAutoInfracaoID { get; set; }
        public DateTime DataLimiteDebito { get; set; }

        [Display(Name = "Número do Processo:"), Required(ErrorMessage = "Campo obrigatório!"), StringLength(20, ErrorMessage = "O número do processo deve possuir no máximo 20 caracteres!")]
        public string ProcessoAINumero { get; set; }

        [Display(Name = "Data do Último Julgamento:"), Required(ErrorMessage = "Campo obrigatório!")]
        public DateTime? ProcessoAIDataUltimoJulgamento { get; set; }

        [Display(Name = "Situação da Penalidade:"), Required(ErrorMessage = "Campo obrigatório!")]
        public ESituacaoPenalidadeRecuperacaoCreditoProcessoAI? ProcessoAISituacaoPenalidadeValorID { get; set; }

        [Display(Name = "Penalidade:"), Required(ErrorMessage = "Campo obrigatório!")]
        public int? ProcessoAIPenalidadeID { get; set; }
        public string NomePenalidade { get; set; }
        public IEnumerable<PenalidadeViewModel> Penalidades { get; set; } = new List<PenalidadeViewModel>();

        [Display(Name = "Ano:"), Required(ErrorMessage = "Campo obrigatório!")]
        public int? ProcessoAIAno { get; set; }

        [Display(Name = "Valor Atual Devido:"), Required(ErrorMessage = "Campo obrigatório!")]
        public decimal? ValorDevido { get; set; }

        [Display(Name = "Com Termo de Confissão?"), Required(ErrorMessage = "Campo obrigatório!")]
        public bool ComTermoConfissao { get; set; }

        [Display(Name = "Número do Termo:"), Required(ErrorMessage = "Campo obrigatório!"), StringLength(20, ErrorMessage = "O número do termo deve possuir no máximo 20 caracteres!")]
        public string NumeroTermo { get; set; }

        [Display(Name = "Valor do Termo Celebrado (VTC):"), Required(ErrorMessage = "Campo obrigatório!")]
        public decimal? ValorTermoCelebrado { get; set; }

        [Display(Name = "Data da Celebração do Termo:"), Required(ErrorMessage = "Campo obrigatório!")]
        public DateTime? DataCelebracaoTermo { get; set; }

        [Display(Name = "Quantidade Total de Parcelas (QTP):"), Required(ErrorMessage = "Campo obrigatório!")]
        public int? QuantidadeTotalParcelasTermo { get; set; }

        [Display(Name = "Quantidade Total de Parcelas Pagas (QPP):"), Required(ErrorMessage = "Campo obrigatório!")]
        public int? QuantidadeTotalParcelasPagasTermo { get; set; }

        [Display(Name = "Valor da Parcela (VP):"), Required(ErrorMessage = "Campo obrigatório!")]
        public decimal? ValorParcelaTermo { get; set; }

        public List<RecuperacaoCreditoDividaAtivaPasso2ViewModel> DividasAtivas { get; set; } = new List<RecuperacaoCreditoDividaAtivaPasso2ViewModel>();
        public List<RecuperacaoCreditoAnuidadePasso2ViewModel> Anuidades { get; set; } = new List<RecuperacaoCreditoAnuidadePasso2ViewModel>();
        public List<RecuperacaoCreditoParcelaTermoPasso2ViewModel> ParcelasTermoConfissao { get; set; } = new List<RecuperacaoCreditoParcelaTermoPasso2ViewModel>();

        public string StyleDivComTermoConfissao => ComTermoConfissao ? string.Empty : "style=display:none";
    }
}