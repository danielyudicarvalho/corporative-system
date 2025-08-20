namespace Domain.Logic.Services.DividaAtiva.MemoriaCalculo
{
    using ConstantTypes.Financeiro;
    using Entities.Autenticacao;
    using Entities.DividaAtiva;
    using Entities.DividaAtiva.MemoriaCalculo;
    using Entities.DividaAtiva.TermoConfissao;
    using Entities.Financeiro;
    using System;
    using static System.DateTime;

    public partial class DividaAtivaMemoriaCalculoService
    {
        public DividaAtivaMemoriaCalculo GerarMemoriaCalculoTermoRescindido(DividaAtiva dividaAtiva, UsuarioLogado usuarioLogado)
        {
            return GerarMemoriaTermoRescindido(dividaAtiva.ObterTipoCriterioCobranca(), dividaAtiva.TermoConfissaoRescindido, Today, usuarioLogado);
        }

        private DividaAtivaMemoriaCalculo GerarMemoriaTermoRescindido(ETipoCriterioCobranca tipoCriterioCobranca, DividaAtivaTCRescindido termoRescindido, DateTime dataFinal, UsuarioLogado usuarioLogado)
        {
            var memoriaCalculo = new DividaAtivaMemoriaCalculo();
            var criterioCobranca = ObterCriterioCobrancaPorTipo(tipoCriterioCobranca, memoriaCalculo);
            if (!memoriaCalculo.EhValido) return memoriaCalculo;


            memoriaCalculo.AdicionarDescricaoAoCalculo(ObterDescricaoInicial(termoRescindido.DataTermoInicial, dataFinal, termoRescindido.DividaAtiva.ObterDescricaoParaMemoriaCalculoParaCobranca()));
            ConfigurarValorETipoCriterioParaIniciarMemoriaDeCalculo(termoRescindido.ValorDevido, memoriaCalculo, criterioCobranca);

            var acrescimoAtualizacaoMonetaria = criterioCobranca.ObterPrimeiroAcrescimoDecrescimo(EAcrescimoDecrescimo.Atualização_monetária);
            GerarMemoriaCalculoAtualizacaoMonetaria(termoRescindido.DataTermoInicial, dataFinal, memoriaCalculo, acrescimoAtualizacaoMonetaria);
            GerarMemoriaCalculoJuros(termoRescindido.DataTermoInicial, dataFinal, memoriaCalculo, criterioCobranca);
            GerarMemoriaCalculoMulta(memoriaCalculo,criterioCobranca);

            memoriaCalculo.AdicionarDescricaoValorAtualizado();
            memoriaCalculo.InformarUsuarioDataCadastro(usuarioLogado.UsuarioID);
            memoriaCalculo.EstadoValido();
            return memoriaCalculo;
        }


        //private DividaAtivaMemoriaCalculo GerarMemoriaTermoRescindido(ETipoCriterioCobranca tipoCriterioCobranca, DividaAtivaTCRescindido termoRescindido, DateTime dataFinal, UsuarioLogado usuarioLogado)
        //{
        //    var memoriaCalculo = new DividaAtivaMemoriaCalculo();
        //    var criterioCobranca = ObterCriterioCobrancaPorTipo(tipoCriterioCobranca, memoriaCalculo);
        //    if (!memoriaCalculo.EhValido) return memoriaCalculo;

        //    var memoriasParcelas = new List<DividaAtivaMemoriaCalculo>();
        //    foreach (var parcela in termoRescindido.ParcelasAtivas)
        //    {
        //        var memoriaCalculoParcela = GerarMemoriaCalculoParcela(parcela.ObterDescricaoParaMemoriaCalculo(termoRescindido.TotalParcelasOrigem), parcela.Valor, parcela.DataVencimento, dataFinal, criterioCobranca, usuarioLogado.UsuarioID);
        //        if (memoriaCalculoParcela.EstadoValido())
        //        {
        //            memoriasParcelas.Add(memoriaCalculoParcela);
        //            continue;
        //        }

        //        memoriaCalculo.AdicionarMensagens(memoriaCalculoParcela.ObterMensagens());
        //        memoriaCalculo.EhValido = false;
        //        return memoriaCalculo;
        //    }

        //    var valorOriginal = decimal.Round(memoriasParcelas.Sum(m => m.ValorOriginal), 2);
        //    var calculo = $"{termoRescindido.DividaAtiva.ObterDescricaoParaMemoriaCalculoParaCobranca()}<br><br> {string.Join("<br>", memoriasParcelas.Select(m => m.Calculo))}";

        //    var acrescimos = new List<DividaAtivaMemoriaCalculoAcrescimo>();
        //    foreach (var memoria in memoriasParcelas)
        //        acrescimos.AddRange(memoria.Acrescimos);

        //    memoriaCalculo = new DividaAtivaMemoriaCalculo(valorOriginal, valorOriginal, usuarioLogado.UsuarioID, calculo, acrescimos) { TipoCriterioCobrancaID = criterioCobranca.TipoCriterioCobrancaID };
        //    memoriaCalculo.EstadoValido();
        //    return memoriaCalculo;
        //}
        private DividaAtivaMemoriaCalculo GerarMemoriaCalculoParcela(string descricaoMemoriaParcela, decimal valorParcela, DateTime dataVencimentoParcela, DateTime dataFinal, CriterioCobranca criterioCobranca, int usuarioID)
        {
            var memoriaCalculoParcela = new DividaAtivaMemoriaCalculo();

            memoriaCalculoParcela.AdicionarDescricaoAoCalculo(descricaoMemoriaParcela);
            ConfigurarValorETipoCriterioParaIniciarMemoriaDeCalculo(valorParcela, memoriaCalculoParcela, criterioCobranca);

            if (dataVencimentoParcela <= dataFinal)
            {
                var acrescimoAtualizacaoMonetaria = criterioCobranca.ObterPrimeiroAcrescimoDecrescimo(EAcrescimoDecrescimo.Atualização_monetária);
                GerarMemoriaCalculoAtualizacaoMonetaria(dataVencimentoParcela, dataFinal, memoriaCalculoParcela, acrescimoAtualizacaoMonetaria);
                GerarMemoriaCalculoJuros(dataVencimentoParcela, dataFinal, memoriaCalculoParcela, criterioCobranca);
            }

            memoriaCalculoParcela.AdicionarDescricaoValorAtualizado();
            memoriaCalculoParcela.InformarUsuarioDataCadastro(usuarioID);
            return memoriaCalculoParcela;
        }
    }
}