using System.Linq;

namespace Application.ViewModel.RecuperacaoCredito.Visualizar
{
    using System.Collections.Generic;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.Processo.AutoInfracao;
    using System;
    using System.ComponentModel.DataAnnotations;

    public class VisualizarRecuperacaoCreditoSimplificadoViewModel 
    {
        public int RecuperacaoCreditoID { get; set; }
        public int? ProcessoAdministrativoID { get; set; }
        public int PessoaID { get; set; }
        public int? TituloID { get; set; }
        public decimal? ValorDevidoOriginal { get; set; }
        public string NumeroProtocoloFormatado { get; set; }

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

        [Display(Name = "Situação:")]
        public ESituacaoRecuperacaoCredito SituacaoValorID { get; set; }

        [Display(Name = "Data de Cadastro:")]
        public DateTime DataCadastro { get; set; }

        [Display(Name = "Data de Atualização:")]
        public DateTime? DataAtualizacao { get; set; }

        [Display(Name = "Usuário de Cadastro:")]
        public string UsuarioCadastro { get; set; }

        [Display(Name = "Usuário de Atualização:")]
        public string UsuarioAtualizacao { get; set; }

        [Display(Name = "Situação Pagamento:")]
        public ESituacaoPagamentoRecuperacaoCredito? SituacaoPagamentoValorID { get; set; }

        public  List<int> Exercicios { get; set; } = new List<int>();

        public string ObterExercicios()
        {
            return !Exercicios.Any() ? null : $" - Exercícios: {string.Join(", ", Exercicios.Select(x => x.ToString()))}";
        }

    }
}