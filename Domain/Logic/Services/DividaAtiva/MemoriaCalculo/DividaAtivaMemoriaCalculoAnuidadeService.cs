namespace Domain.Logic.Services.DividaAtiva.MemoriaCalculo
{
    using ConstantTypes.Financeiro;
    using Entities.Autenticacao;
    using Entities.DividaAtiva;
    using Entities.DividaAtiva.MemoriaCalculo;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using static System.DateTime;

    public partial class DividaAtivaMemoriaCalculoService
    {
        public DividaAtivaMemoriaCalculo GerarMemoriaCalculoProcessoAnuidade(DividaAtiva dividaAtiva, DividaAtivaAnuidade anuidade, UsuarioLogado usuarioLogado)
        {
            return anuidade.ParcelasAtivas.Any() ?
                GerarMemoriaCalculoProcessoAnuidadePorParcelas(dividaAtiva.ObterTipoCriterioCobranca(), anuidade, Today, usuarioLogado.UsuarioID) :
                GerarMemoriaCalculoProcessoAnuidade(dividaAtiva.ObterTipoCriterioCobranca(), anuidade, Today, usuarioLogado.UsuarioID);
        }

        private DividaAtivaMemoriaCalculo GerarMemoriaCalculoProcessoAnuidade(DividaAtiva dividaAtiva, UsuarioLogado usuarioLogado)
        {
            var memoriasAnuidadeExercicio = new List<DividaAtivaMemoriaCalculo>();
            foreach (var anuidade in dividaAtiva.AnuidadesAtivas)
            {
                var memoriaCalculoParcela = GerarMemoriaCalculoProcessoAnuidade(dividaAtiva, anuidade, usuarioLogado);

                if (!memoriaCalculoParcela.EstadoValido()) return memoriaCalculoParcela;
                memoriasAnuidadeExercicio.Add(memoriaCalculoParcela);
            }

            var valorOriginal = decimal.Round(memoriasAnuidadeExercicio.Sum(m => m.ValorOriginal), 2);
            var calculo = $"{string.Join("<br>", memoriasAnuidadeExercicio.Select(m => m.Calculo))}";
            var tipoCriterioID = memoriasAnuidadeExercicio.First().TipoCriterioCobrancaID;

            var acrescimos = new List<DividaAtivaMemoriaCalculoAcrescimo>();
            foreach (var memoria in memoriasAnuidadeExercicio)
                acrescimos.AddRange(memoria.Acrescimos);

            var memoriaCalculo = new DividaAtivaMemoriaCalculo(valorOriginal, valorOriginal, usuarioLogado.UsuarioID, calculo, acrescimos) { TipoCriterioCobrancaID = tipoCriterioID };

            memoriaCalculo.EstadoValido();
            return memoriaCalculo;
        }
        private DividaAtivaMemoriaCalculo GerarMemoriaCalculoProcessoAnuidadePorParcelas(ETipoCriterioCobranca tipoCriterioCobranca, DividaAtivaAnuidade anuidade, DateTime dataFinal, int usuarioID)
        {
            var memoriaCalculo = new DividaAtivaMemoriaCalculo();
            var criterioCobranca = ObterCriterioCobrancaPorTipo(tipoCriterioCobranca, memoriaCalculo);
            if (!memoriaCalculo.EhValido) return memoriaCalculo;

            var memoriasParcelas = new List<DividaAtivaMemoriaCalculo>();
            foreach (var parcela in anuidade.ParcelasAtivas)
            {
                var memoriaCalculoParcela = GerarMemoriaCalculoParcela(parcela.ObterDescricaoParaMemoriaCalculo(anuidade.AnuidadeProfissional?.TotalParcelas ?? anuidade.AnuidadeEmpresa.TotalParcelas), parcela.Valor, parcela.DataVencimento, dataFinal, criterioCobranca, usuarioID);
                if (memoriaCalculoParcela.EstadoValido())
                {
                    memoriasParcelas.Add(memoriaCalculoParcela);
                    continue;
                }

                memoriaCalculo.AdicionarMensagens(memoriaCalculoParcela.ObterMensagens());
                memoriaCalculo.EhValido = false;
                return memoriaCalculo;
            }

            var valorOriginal = decimal.Round(memoriasParcelas.Sum(m => m.ValorOriginal), 2);
            var calculo = $"{anuidade.ObterDescricaoParaMemoriaCalculo()}<br><br> {string.Join("<br>", memoriasParcelas.Select(m => m.Calculo))}";

            var acrescimos = new List<DividaAtivaMemoriaCalculoAcrescimo>();
            foreach (var memoria in memoriasParcelas)
            {
                acrescimos.AddRange(memoria.Acrescimos);
            }

            memoriaCalculo = new DividaAtivaMemoriaCalculo(valorOriginal, valorOriginal, usuarioID, calculo, acrescimos);
            memoriaCalculo.EstadoValido();
            return memoriaCalculo;
        }
        private DividaAtivaMemoriaCalculo GerarMemoriaCalculoProcessoAnuidade(ETipoCriterioCobranca tipoCriterioCobranca, DividaAtivaAnuidade anuidade, DateTime dataFinal, int usuarioID)
        {
            var memoriaCalculo = new DividaAtivaMemoriaCalculo();
            var criterioCobranca = ObterCriterioCobrancaPorTipo(tipoCriterioCobranca, memoriaCalculo);
            if (!memoriaCalculo.EhValido) return memoriaCalculo;

            memoriaCalculo.AdicionarDescricaoAoCalculo(anuidade.ObterDescricaoParaMemoriaCalculo());
            ConfigurarValorETipoCriterioParaIniciarMemoriaDeCalculo(anuidade.ValorDevido, memoriaCalculo, criterioCobranca);

            var acrescimoAtualizacaoMonetaria = criterioCobranca.ObterPrimeiroAcrescimoDecrescimo(EAcrescimoDecrescimo.Atualização_monetária);
            GerarMemoriaCalculoAtualizacaoMonetaria(anuidade.DataTermoInicial, dataFinal, memoriaCalculo, acrescimoAtualizacaoMonetaria);
            GerarMemoriaCalculoJuros(anuidade.DataTermoInicial, dataFinal, memoriaCalculo, criterioCobranca);
            GerarMemoriaCalculoMulta(memoriaCalculo, criterioCobranca);

            memoriaCalculo.AdicionarDescricaoValorAtualizado();
            memoriaCalculo.InformarUsuarioDataCadastro(usuarioID);
            memoriaCalculo.EstadoValido();
            return memoriaCalculo;
        }
    }
}