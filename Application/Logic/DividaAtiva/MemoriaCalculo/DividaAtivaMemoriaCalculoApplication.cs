namespace Application.Logic.DividaAtiva.MemoriaCalculo
{
    using Architecture;
    using Domain.Architecture;
    using Domain.Logic.Entities.DividaAtiva.MemoriaCalculo;
    using Interfaces.Modules.DividaAtiva.MemoriaCalculo;

    public class DividaAtivaMemoriaCalculoApplication : BaseApplication<DividaAtivaMemoriaCalculo>, IDividaAtivaMemoriaCalculoApplication
    {
        private string UrlRelatorio => "DividaAtiva/MemoriaCalculo";

        public EmissorDeRelatorio EmitirRelatorioCobranca(int dividaAtivaCobrancaID)
        {
            var relatorio = new EmissorDeRelatorio { Arquivo = UrlRelatorio };
            relatorio.AdicionarParametro("DividaAtivaCobrancaID", dividaAtivaCobrancaID.ToString());
            relatorio.AdicionarParametro("DividaAtivaMemoriaCalculoID", null);
            relatorio.AdicionarParametro("DividaAtivaCobrancaPagamentoID", null);
            return relatorio;
        }

        public EmissorDeRelatorio EmitirRelatorioPagamento(int dividaAtivaCobrancaPagamentoID)
        {
            var relatorio = new EmissorDeRelatorio { Arquivo = UrlRelatorio };
            relatorio.AdicionarParametro("DividaAtivaCobrancaPagamentoID", dividaAtivaCobrancaPagamentoID.ToString());
            relatorio.AdicionarParametro("DividaAtivaCobrancaID", null);
            relatorio.AdicionarParametro("DividaAtivaMemoriaCalculoID", null);
            return relatorio;
        }

        public EmissorDeRelatorio EmitirRelatorio(int dividaAtivaMemoriaCalculoID)
        {
            var relatorio = new EmissorDeRelatorio { Arquivo = UrlRelatorio };
            relatorio.AdicionarParametro("DividaAtivaCobrancaID", null);
            relatorio.AdicionarParametro("DividaAtivaCobrancaPagamentoID", null);
            relatorio.AdicionarParametro("DividaAtivaMemoriaCalculoID", dividaAtivaMemoriaCalculoID.ToString());
            return relatorio;
        }
    }
}