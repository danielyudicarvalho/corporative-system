namespace Domain.Logic.Services.DividaAtiva.TermoConfissao
{
    using ConstantTypes.DividaAtiva;
    using Entities.DividaAtiva.TermoConfissao;
    using Entities.DividaAtiva;
    using Entities.Poco.DividaAtiva;
    using System.Collections.Generic;
    using System.Linq;

    public partial class DividaAtivaTermoConfissaoService
    {
        private DividaAtivaTermoConfissao GerarTermoFisicoSistemaLegado(DividaAtivaTermoConfissao termoConfissao, GerarDividaAtivaTermoConfissaoPoco gerarTermoConfissaoPoco, List<DividaAtiva> dividas, int usuarioID)
        {
            termoConfissao = VerificaSeExisteTermoAtivoPorNumeroProtocolo(termoConfissao, gerarTermoConfissaoPoco.NumeroProtocolo);
            if (!termoConfissao.EhValido) return termoConfissao;

            termoConfissao.ConfigurarCamposInsercaoTermoFisicoSistemaLegado(gerarTermoConfissaoPoco, dividas, usuarioID);
            if (!termoConfissao.EhValido) return termoConfissao;

            var pagamento = new DividaAtivaCobrancaPagamento(termoConfissao, usuarioID);
            if (dividas.Any(d => d.FaseValorID == EFaseDividaAtiva.Executiva))
            {
                termoConfissao.AdicionarPagamentoVinculandoNaUltimaCobrancaDaDividaAtiva(pagamento, dividas.First().DividaAtivaCobrancaValida.ExecucaoFiscal, usuarioID);
                if (!termoConfissao.EhValido) return termoConfissao;
            }
            else
            {
                termoConfissao.AdicionarPagamentoVinculandoNaUltimaCobrancaDaDividaAtiva(pagamento, dividas, usuarioID);
                if (!termoConfissao.EhValido) return termoConfissao;
            }

            termoConfissao.AdicionarHistoricoTermoConfissaoGeradoNasDividas(dividas, usuarioID);
            if (!termoConfissao.EhValido) return termoConfissao;

            termoConfissao.EstadoValido();
            return termoConfissao;
        }
    }
}