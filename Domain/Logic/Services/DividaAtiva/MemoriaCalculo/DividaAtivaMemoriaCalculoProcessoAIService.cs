namespace Domain.Logic.Services.DividaAtiva.MemoriaCalculo
{
    using ConstantTypes.Financeiro;
    using Entities.Autenticacao;
    using Entities.DividaAtiva;
    using Entities.DividaAtiva.MemoriaCalculo;
    using static System.DateTime;

    public partial class DividaAtivaMemoriaCalculoService
    {
        public DividaAtivaMemoriaCalculo GerarMemoriaCalculoProcessoAI(DividaAtiva dividaAtiva, UsuarioLogado usuarioLogado)
        {
            var memoriaCalculo = new DividaAtivaMemoriaCalculo();
            var criterioCobranca = ObterCriterioCobrancaPorTipo(dividaAtiva.ObterTipoCriterioCobranca(), memoriaCalculo);
            if (!memoriaCalculo.EhValido) return memoriaCalculo;

            var dataFinal = Today;

            memoriaCalculo.AdicionarDescricaoAoCalculo(ObterDescricaoInicial(dividaAtiva.DividaAtivaAI.DataTermoInicial, dataFinal, dividaAtiva.ObterDescricaoParaMemoriaCalculoParaCobranca()));
            ConfigurarValorETipoCriterioParaIniciarMemoriaDeCalculo(dividaAtiva.DividaAtivaAI.ValorDevido, memoriaCalculo, criterioCobranca);

            var acrescimoAtualizacaoMonetaria = criterioCobranca.ObterPrimeiroAcrescimoDecrescimo(EAcrescimoDecrescimo.Atualização_monetária);
            GerarMemoriaCalculoAtualizacaoMonetaria(dividaAtiva.DividaAtivaAI.DataTermoInicial, dataFinal, memoriaCalculo, acrescimoAtualizacaoMonetaria);
            GerarMemoriaCalculoJuros(dividaAtiva.DividaAtivaAI.DataInicioJuros, dataFinal, memoriaCalculo, criterioCobranca);

            memoriaCalculo.AdicionarDescricaoValorAtualizado();
            memoriaCalculo.InformarUsuarioDataCadastro(usuarioLogado.UsuarioID);
            memoriaCalculo.EstadoValido();
            return memoriaCalculo;
        }
    }
}