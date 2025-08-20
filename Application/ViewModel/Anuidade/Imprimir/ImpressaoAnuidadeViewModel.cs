namespace Application.ViewModel.Anuidade.Imprimir
{
    using Base;
    using Domain.Logic.ConstantTypes.Financeiro;
    using System.Collections.Generic;
    public class ImpressaoAnuidadeViewModel : BaseViewModel
    {
        public int NumeroParcelaParaGeracao { get; protected set; }
        public int MenorParcelaSemPagamento { get; protected set; }
        public bool PermiteGerarBoletoPorGuias { get; protected set; }
        public bool PodeEmitirSegundaViaParcelamento { get; protected set; }
        public bool PodeGerar2ViaAnuidadeProporcional { get; protected set; }
        public bool PodeGerarBoletoResidualDeAnuidadeParcelada { get; protected set; }        

        public ETipoAnuidade TipoAnuidadeValorID { get; set; }
        public int TituloID { get; set; }
        public int PessoaID { get; set; }
        public int TotalParcelas { get; set; }
        public bool PermiteAtualizarAnuidade { get; set; }
        public int BoletoImpressaoID { get; set; }
        public string Pessoa { get; set; }
        public List<int> Exercicios { get; set; }  = new List<int>();
        public List<BoletoImpressaoAnuidadeViewModel> Boletos { get; set; } = new List<BoletoImpressaoAnuidadeViewModel>();
        public IList<ImpressaoAnuidadeParcelaViewModel> Parcelas { get; set; } =new List<ImpressaoAnuidadeParcelaViewModel>();
    }
}