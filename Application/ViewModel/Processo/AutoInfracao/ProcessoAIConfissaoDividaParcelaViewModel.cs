namespace Application.ViewModel.Processo.AutoInfracao
{
    using Domain.Logic.ConstantTypes;
    using System;
    using System.Collections.Generic;

    public class ProcessoAIConfissaoDividaParcelaViewModel
    {
        public ProcessoAIConfissaoDividaParcelaViewModel()
        {
            ParcelasSubstituidas = new List<ProcessoAIConfissaoDividaParcelaViewModel>();
        }

        public int ProcessoAIConfissaoDividaParcelaID { get; set; }
        public int ProcessoAIConfissaoDividaID { get; set; }
        public int? ParcelaSubstitutaID { get; set; }
        public int Numero { get; set; }
        public decimal Valor { get; set; }
        public DateTime DataVencimento { get; set; }
        public decimal? ValorPago { get; set; }
        public DateTime? DataPagamento { get; set; }
        public string NossoNumero { get; set; }
        public int? BoletoID { get; set; }
        public ESituacaoProcessoAIConfissaoDivida SituacaoValorID { get; set; }
        public int UsuarioCadastroID { get; set; }
        public DateTime DataCadastro { get; set; }
        public int? UsuarioAtualizacaoID { get; set; }
        public DateTime? DataAtualizacao { get; set; }

        public bool ParcelaEstaPaga { get; set; }
        public bool PagouValorMenorQueValorDoBoleto { get; set; }
        public bool ParcelaEstaAtrasada { get; set; }

        //boleto
        public int PagadorPessoaID { get; set; }
        public string SituacaoBoleto { get; set; }

        //public ProcessoAIConfissaoDividaParcelaViewModel ParcelaSubstituta { get; set; }

        public List<ProcessoAIConfissaoDividaParcelaViewModel> ParcelasSubstituidas { get; set; }

        public bool PodeAlterarNossoNumeroOuInformarQuitacao { get; protected set; }
        public bool PodeGerarSegundaViaBoleto { get; protected set; }
        public bool PodeImprimirBoleto { get; protected set; }
    }
}