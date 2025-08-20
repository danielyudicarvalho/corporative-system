namespace Application.ViewModel.RecuperacaoCredito.Visualizar
{
    using Base;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.Processo.AutoInfracao;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    public class VisualizarRecuperacaoCreditoViewModel : BaseViewModel
    {
        public int RecuperacaoCreditoID { get; set; }
        public int? ProcessoAdministrativoID { get; set; }
        public int PessoaID { get; set; }
        public int? TituloID { get; set; }
        public decimal? ValorDevidoOriginal { get; set; }
        public bool PodeCancelar { get; internal set; }
        public bool PodeGerarBoletoResidual { get; internal set; }
        public bool PodeGerar2ViaBoletoResidual { get; internal set; }
        public bool PodeEncaminharParaDividaAtiva { get; internal set; }
        public bool PodeAtivarAposEncaminharParaDividaAtiva { get; internal set; }
        public bool DeveAssinarTermoConfissao { get; internal set; }
        public EAbaPainelVisualizacaoRecuperacaoCredito? AbaAtivaPainelVisualizacao { get; set; }

        [Display(Name = "Número:")]
        public string NumeroTermo { get; set; }

        [Display(Name = "Valor Celebrado:")]
        public decimal? ValorTermoCelebrado { get; set; }

        [Display(Name = "Data da Celebração:")]
        public DateTime? DataCelebracaoTermo { get; set; }

        [Display(Name = "Quantidade de Parcelas:")]
        public int? QuantidadeTotalParcelasTermo { get; set; }

        [Display(Name = "Quantidade de Parcelas Pagas:")]
        public int? QuantidadeTotalParcelasPagasTermo { get; set; }

        [Display(Name = "Valor do Juros de Mora:")]
        public decimal? ValorTotalJurosTermo { get; set; }

        [Display(Name = "Valor Parcela:")]
        public decimal? ValorParcelaTermo { get; set; }

        [Display(Name = "Número:")]
        public string ProcessoAINumero { get; set; }

        [Display(Name = "Data do Último Julgamento:")]
        public DateTime? ProcessoAIDataUltimoJulgamento { get; set; }

        [Display(Name = "Penalidade:")]
        public string ProcessoAINomePenalidade { get; set; }

        [Display(Name = "Situação Penalidade:")]
        public ESituacaoPenalidadeRecuperacaoCreditoProcessoAI? ProcessoAISituacaoPenalidadeValorID { get; set; }

        [Display(Name = "Ano:")]
        public int? ProcessoAIAno { get; set; }

        [Display(Name = "Valor Devido:")]
        public decimal ValorDevido { get; set; }

        [Display(Name = "Valor Total Devido:")]
        public decimal ValorTotalDevido { get; set; }

        [Display(Name = "Valor Total Devido Com Desconto:")]
        public decimal ValorTotalDevidoComDesconto { get; set; }

        [Display(Name = "Valor Total Juros de Mora:")]
        public decimal ValorTotalJuros { get; set; }

        [Display(Name = "Valor Total Juros de Mora Com Desconto:")]
        public decimal ValorTotalJurosComDesconto { get; set; }

        [Display(Name = "Porcentagem de Desconto Sobre Juros de Mora:")]
        public int? PorcentagemDescontoJuros { get; set; }

        [Display(Name = "Total de Parcelas:")]
        public int TotalParcelas { get; set; }

        [Display(Name = "Total de Parcelas Pagas:")]
        public int? TotalParcelasPagas { get; set; }

        [Display(Name = "Tipo de Débito:")]
        public ETipoDividaRecuperacaoCredito TipoDividaRecuperacaoCreditoValorID { get; set; }

        [Display(Name = "Nome:")]
        public string Nome { get; set; }

        [Display(Name = "Razão Social:")]
        public string RazaoSocial { get; set; }

        [Display(Name = "CPF/CNPJ:")]
        public string CpfCnpj { get; set; }

        [Display(Name = "Número Protocolo:")]
        public string NumeroProtocoloFormatado { get; set; }

        [Display(Name = "Situação:")]
        public ESituacaoRecuperacaoCredito SituacaoValorID { get; set; }

        [Display(Name = "Situação do Pagamento:")]
        public ESituacaoPagamentoRecuperacaoCredito? SituacaoPagamentoValorID { get; set; }

        [Display(Name = "Data de Cadastro:")]
        public DateTime DataCadastro { get; set; }

        [Display(Name = "Data de Atualização:")]
        public DateTime? DataAtualizacao { get; set; }

        [Display(Name = "Usuário de Cadastro:")]
        public string UsuarioCadastro { get; set; }

        [Display(Name = "Usuário de Atualização:")]
        public string UsuarioAtualizacao { get; set; }

        public List<VisualizarRecuperacaoCreditoSituacaoViewModel> Situacoes { get; set; } = new List<VisualizarRecuperacaoCreditoSituacaoViewModel>();
        public List<VisualizarRecuperacaoCreditoParcelaViewModel> ParcelasAtivas { get; set; } = new List<VisualizarRecuperacaoCreditoParcelaViewModel>();
        public List<VisualizarRecuperacaoCreditoParcelaTermoViewModel> ParcelasTermoConfissaoAtivas { get; set; } = new List<VisualizarRecuperacaoCreditoParcelaTermoViewModel>();
        public List<VisualizarRecuperacaoCreditoAnuidadeViewModel> Anuidades { get; set; } = new List<VisualizarRecuperacaoCreditoAnuidadeViewModel>();
        public List<VisualizarRecuperacaoCreditoDividaAtivaViewModel> DividasAtivas { get; set; } = new List<VisualizarRecuperacaoCreditoDividaAtivaViewModel>();

        public string AbaPainelVisualizacaoEhAtiva(EAbaPainelVisualizacaoRecuperacaoCredito abaPainelVisualizacaoRecuperacaoCredito)
        {
            if (abaPainelVisualizacaoRecuperacaoCredito == AbaAtivaPainelVisualizacao || !AbaAtivaPainelVisualizacao.HasValue && abaPainelVisualizacaoRecuperacaoCredito == EAbaPainelVisualizacaoRecuperacaoCredito.Dívida) return "active";

            return string.Empty;
        }
    }

    public enum EAbaPainelVisualizacaoRecuperacaoCredito
    {
        Dívida,
        Parcelamento,
        Situacao
    }
}