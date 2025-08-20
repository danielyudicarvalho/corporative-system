namespace Application.ViewModel.DividaAtiva.Visualizar
{
    using Base;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.DividaAtiva;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.Linq;
    public class VisualizarDividaAtivaCobrancaViewModel : BaseViewModel
    {
        public int DividaAtivaCobrancaID { get; set; }
        public int? CertidaoDividaAtivaID { get; set; }
        public int? DividaAtivaCartaCobrancaID { get; set; }
        public int? DividaAtivaCADINID { get; set; }
        public EFaseDividaAtiva FaseValorID { get; set; }
        public decimal Valor { get; set; }
        public int? DividaAtivaCobrancaControlePagamentoValidoID { get; set; }
        public ETipoCobrancaDividaAtiva TipoCobrancaValorID { get; set; }
        public ESituacaoDividaAtivaCobranca SituacaoValorID { get; set; }
        public string UsuarioAtualizacao { get; set; }
        public DateTime? DataAtualizacao { get; set; }

        [Display(Name = "Situação do Pagamento:")]
        public ESituacaoPagamentoDividaAtivaCobranca? SituacaoPagamentoValorID { get; set; }

        public VisualizarDividaAtivaCobrancaExecucaoFiscalViewModel ExecucaoFiscal { get; set; }
        public VisualizarDividaAtivaCertidaoViewModel CertidaoDividaAtiva { get; set; }
        public VisualizarDividaAtivaCartaCobrancaViewModel CartaCobranca { get; set; }
        public VisualizarDividaAtivaNotificacaoInscricaoViewModel NotificacaoInscricao { get; set; }
        public VisualizarDividaAtivaTermoInscricaoViewModel TermoInscricao { get; set; }
        public VisualizarDividaAtivaCADINViewModel CADIN { get; set; }
        public VisualizarDividaAtivaCobrancaControlePagamentoViewModel ControlePagamentoValido { get; set; }

        public List<int> DividasAtivas { get; set; } = new List<int>();
        public List<VisualizarDividaAtivaCobrancaMemoriaCalculoViewModel> MemoriasDeCalculos { get; set; } = new List<VisualizarDividaAtivaCobrancaMemoriaCalculoViewModel>();
        public List<VisualizarDividaAtivaCobrancaControlePagamentoViewModel> ControlesDePagamentosCancelados { get; set; } = new List<VisualizarDividaAtivaCobrancaControlePagamentoViewModel>();
        public List<VisualizarDividaAtivaCobrancaControlePagamentoViewModel> ControlesDePagamentosAtivos { get; set; } = new List<VisualizarDividaAtivaCobrancaControlePagamentoViewModel>();

        public List<VisualizarDividaAtivaCobrancaControlePagamentoViewModel> ObterRescindidos()
        {
            if (ControlesDePagamentosAtivos.Any() && ControlesDePagamentosAtivos.Any(x =>
                    x.DividaAtivaCobrancaControlePagamentoID != DividaAtivaCobrancaControlePagamentoValidoID))
                return ControlesDePagamentosAtivos.Where(x =>
                    x.DividaAtivaCobrancaControlePagamentoID != DividaAtivaCobrancaControlePagamentoValidoID).ToList();

            return new List<VisualizarDividaAtivaCobrancaControlePagamentoViewModel>();
        }

        public string IdModalVisualizarMemoriaCalculo => $"modalVisualizarMemoriaCalculoCobranca{DividaAtivaCobrancaID}";
    }
}