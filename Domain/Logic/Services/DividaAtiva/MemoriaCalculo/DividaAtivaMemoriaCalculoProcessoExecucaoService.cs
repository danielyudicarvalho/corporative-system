namespace Domain.Logic.Services.DividaAtiva.MemoriaCalculo
{
    using ConstantTypes.DividaAtiva;
    using ConstantTypes.Financeiro;
    using Entities.Autenticacao;
    using Entities.DividaAtiva;
    using Entities.DividaAtiva.Executiva;
    using Domain.Logic.Entities.Financeiro;
    using Entities.DividaAtiva.MemoriaCalculo;
    using System.Collections.Generic;
    using System.Linq;
    using static System.DateTime;
    public partial class DividaAtivaMemoriaCalculoService
    {
        public DividaAtivaCobrancaExecucaoFiscal GerarMemoriaCalculoParaEnviarProcessoParaExecucaoFiscal(DividaAtivaCobrancaExecucaoFiscal execucaoFiscal, List<DividaAtiva> dividasAtivas, UsuarioLogado usuarioLogado)
        {
            foreach (var dividaAtiva in dividasAtivas)
            {
                var memoriaCalculo = new DividaAtivaMemoriaCalculo();

                var criterioCobranca = ObterCriterioCobrancaPorTipo(dividaAtiva.ObterTipoCriterioCobranca(), memoriaCalculo);
                if (!memoriaCalculo.EhValido)
                {
                    execucaoFiscal.AdicionarQuebrasDeRegra(memoriaCalculo.ObterMensagens());
                    return execucaoFiscal;
                }

                memoriaCalculo.AdicionarDescricaoAoCalculo(ObterDescricaoInicial(dividaAtiva.DividaAtivaCobrancaValida.CertidaoDividaAtiva.DataEmissao, Today, dividaAtiva.DividaAtivaCobrancaValida.ObterDescricaoParaMemoriaCalculo()));
                ConfigurarValorETipoCriterioParaIniciarMemoriaDeCalculo(dividaAtiva.DividaAtivaCobrancaValida.CertidaoDividaAtiva.ObterValor(), memoriaCalculo, criterioCobranca);

                var acrescimoAtualizacaoMonetaria = criterioCobranca.ObterPrimeiroAcrescimoDecrescimo(EAcrescimoDecrescimo.Atualização_monetária);
                GerarMemoriaCalculoAtualizacaoMonetaria(dividaAtiva.DividaAtivaCobrancaValida.CertidaoDividaAtiva.DataEmissao, Today, memoriaCalculo, acrescimoAtualizacaoMonetaria);
                GerarMemoriaCalculoJuros(dividaAtiva.DividaAtivaCobrancaValida.CertidaoDividaAtiva.DataEmissao, Today, memoriaCalculo, criterioCobranca);

                memoriaCalculo.AdicionarDescricaoValorAtualizado();
                memoriaCalculo.InformarUsuarioDataCadastro(usuarioLogado.UsuarioID);
                var dividaAtivaCobrancaExecucaoFiscalMemoriaCalculo = new DividaAtivaCobrancaExecucaoFiscalMemoriaCalculo(dividaAtiva.DividaAtivaCobrancaValida.CertidaoDividaAtiva, memoriaCalculo, usuarioLogado.UsuarioID);

                execucaoFiscal.AdicionarMemoriaCalculo(dividaAtivaCobrancaExecucaoFiscalMemoriaCalculo);
                if (!execucaoFiscal.EhValido) return execucaoFiscal;
            }

            var valorOriginal = execucaoFiscal.MemoriasDeCalculo.Sum(m => m.MemoriaCalculo.ValorOriginal);
            var calculo = string.Join("<br>", execucaoFiscal.MemoriasDeCalculo.Select(m => m.MemoriaCalculo.Calculo));

            var acrescimos = new List<DividaAtivaMemoriaCalculoAcrescimo>();
            foreach (var memoriaCalculo in execucaoFiscal.MemoriasDeCalculo)
            {
                acrescimos.AddRange(memoriaCalculo.MemoriaCalculo.Acrescimos);
            }

            execucaoFiscal.MemoriaCalculo = new DividaAtivaMemoriaCalculo(valorOriginal, valorOriginal, usuarioLogado.UsuarioID, calculo, acrescimos);
            execucaoFiscal.MemoriaCalculo.AdicionarDescricaoSomaValorAtualizado();

            if (!execucaoFiscal.MemoriaCalculo.EstadoValido())
                execucaoFiscal.AdicionarQuebrasDeRegra(execucaoFiscal.MemoriaCalculo.ObterMensagens());

            return execucaoFiscal;
        }

        public DividaAtivaCobrancaExecFiscMemoriaPag GerarMemoriaCalculoParaPagamentoExecucaoFiscal(DividaAtivaCobrancaExecucaoFiscal execucaoFiscal, DividaAtivaCobrancaExecFiscMemoriaPag dividaAtivaCobrancaExecFiscMemoriaPag, UsuarioLogado usuarioLogado)
        {
            if (execucaoFiscal.PossuiTermoDeConfissaoRescindido()) 
                return GerarMemoriaCalculoParaPagamentoExecucaoFiscalComTermoDeConfissoRescindido(execucaoFiscal,dividaAtivaCobrancaExecFiscMemoriaPag,usuarioLogado);

            dividaAtivaCobrancaExecFiscMemoriaPag = dividaAtivaCobrancaExecFiscMemoriaPag ?? new DividaAtivaCobrancaExecFiscMemoriaPag();
            dividaAtivaCobrancaExecFiscMemoriaPag.ConfigurarCamposInsercao(usuarioLogado.UsuarioID);
            dividaAtivaCobrancaExecFiscMemoriaPag.MemoriaCalculoAcao = new DividaAtivaMemoriaCalculo();

            var criterioCobranca = ObterCriterioCobrancaPorTipo(execucaoFiscal.DividaAtivaCobranca.Dividas.First().ObterTipoCriterioCobranca(), dividaAtivaCobrancaExecFiscMemoriaPag.MemoriaCalculoAcao);
            if (!dividaAtivaCobrancaExecFiscMemoriaPag.MemoriaCalculoAcao.EhValido)
            {
                dividaAtivaCobrancaExecFiscMemoriaPag.AdicionarQuebrasDeRegra(dividaAtivaCobrancaExecFiscMemoriaPag.MemoriaCalculoAcao.ObterMensagens());
                return dividaAtivaCobrancaExecFiscMemoriaPag;
            }

            var acrescimoAtualizacaoMonetaria = criterioCobranca.ObterPrimeiroAcrescimoDecrescimo(EAcrescimoDecrescimo.Atualização_monetária);

            var memorias = new List<DividaAtivaMemoriaCalculo>();

            foreach (var divia in execucaoFiscal.DividaAtivaCobranca.Dividas)
            {
                var memoria = GerarMemoriaCalculoParaRecuperacaoDeCredito(divia, usuarioLogado);

                if (memoria.EhValido)
                    memorias.Add(memoria);
                else
                {
                    dividaAtivaCobrancaExecFiscMemoriaPag.AdicionarQuebrasDeRegra(memoria.ObterMensagens());
                    return dividaAtivaCobrancaExecFiscMemoriaPag;
                }
            }

            var acrescimosAcoes = new List<DividaAtivaMemoriaCalculoAcrescimo>();
            foreach (var memoriaCalculo in memorias)
            {
                acrescimosAcoes.AddRange(memoriaCalculo.Acrescimos);
            }

            var strCalculo = memorias.Count > 1 ? string.Join("<br>", memorias.Select(m => $"<p>Valor Original: <b>{m.ValorOriginal:C}</b></p>{m.Calculo}")) : string.Join("<br>", memorias.Select(m => m.Calculo));

            dividaAtivaCobrancaExecFiscMemoriaPag.MemoriaCalculoAcao = new DividaAtivaMemoriaCalculo(memorias.Sum(m => m.ValorOriginal), memorias.Sum(m => m.ValorOriginal), usuarioLogado.UsuarioID, strCalculo, acrescimosAcoes) ;
            dividaAtivaCobrancaExecFiscMemoriaPag.MemoriaCalculoAcao.AdicionarDescricaoSomaValorAtualizado();

            return GerarMemoriaCalculoFinalParaPagamentoExecucaoFiscal(execucaoFiscal, dividaAtivaCobrancaExecFiscMemoriaPag, criterioCobranca, acrescimoAtualizacaoMonetaria, usuarioLogado);
        }

        private DividaAtivaCobrancaExecFiscMemoriaPag GerarMemoriaCalculoParaPagamentoExecucaoFiscalComTermoDeConfissoRescindido(DividaAtivaCobrancaExecucaoFiscal execucaoFiscal, DividaAtivaCobrancaExecFiscMemoriaPag dividaAtivaCobrancaExecFiscMemoriaPag, UsuarioLogado usuarioLogado)
        {
            dividaAtivaCobrancaExecFiscMemoriaPag = dividaAtivaCobrancaExecFiscMemoriaPag ?? new DividaAtivaCobrancaExecFiscMemoriaPag();
            dividaAtivaCobrancaExecFiscMemoriaPag.ConfigurarCamposInsercao(usuarioLogado.UsuarioID);

            var dataPeticaoInicial = execucaoFiscal.ObterDataPeticaoInicialParaCalculo();
            if (dataPeticaoInicial == MinValue)
            {
                dividaAtivaCobrancaExecFiscMemoriaPag.AdicionarQuebraDeRegra("A data da petição não foi informada!");
                return dividaAtivaCobrancaExecFiscMemoriaPag;
            }

            dividaAtivaCobrancaExecFiscMemoriaPag.MemoriaCalculoAcao = new DividaAtivaMemoriaCalculo();
            var criterioCobranca = ObterCriterioCobrancaPorTipo(execucaoFiscal.DividaAtivaCobranca.Dividas.First().ObterTipoCriterioCobranca(), dividaAtivaCobrancaExecFiscMemoriaPag.MemoriaCalculoAcao);
            if (!dividaAtivaCobrancaExecFiscMemoriaPag.MemoriaCalculoAcao.EhValido)
            {
                dividaAtivaCobrancaExecFiscMemoriaPag.AdicionarQuebrasDeRegra(dividaAtivaCobrancaExecFiscMemoriaPag.MemoriaCalculoAcao.ObterMensagens());
                return dividaAtivaCobrancaExecFiscMemoriaPag;
            }

            var acrescimoAtualizacaoMonetaria = criterioCobranca.ObterPrimeiroAcrescimoDecrescimo(EAcrescimoDecrescimo.Atualização_monetária);

            dividaAtivaCobrancaExecFiscMemoriaPag.MemoriaCalculoAcao.AdicionarDescricaoAoCalculo(ObterDescricaoInicial(dataPeticaoInicial, Today, execucaoFiscal.ObterDescricaoParaMemoriaCalculo()));
            ConfigurarValorETipoCriterioParaIniciarMemoriaDeCalculo(execucaoFiscal.ObterValorInicialParaCalculo(), dividaAtivaCobrancaExecFiscMemoriaPag.MemoriaCalculoAcao, criterioCobranca);

            GerarMemoriaCalculoAtualizacaoMonetaria(dataPeticaoInicial, Today, dividaAtivaCobrancaExecFiscMemoriaPag.MemoriaCalculoAcao, acrescimoAtualizacaoMonetaria);
            if (!dividaAtivaCobrancaExecFiscMemoriaPag.MemoriaCalculoAcao.EhValido)
            {
                dividaAtivaCobrancaExecFiscMemoriaPag.AdicionarQuebrasDeRegra(dividaAtivaCobrancaExecFiscMemoriaPag.MemoriaCalculoAcao.ObterMensagens());
                return dividaAtivaCobrancaExecFiscMemoriaPag;
            }

            GerarMemoriaCalculoJuros(dataPeticaoInicial, Today, dividaAtivaCobrancaExecFiscMemoriaPag.MemoriaCalculoAcao, criterioCobranca);

            if (!dividaAtivaCobrancaExecFiscMemoriaPag.MemoriaCalculoAcao.EhValido)
            {
                dividaAtivaCobrancaExecFiscMemoriaPag.AdicionarQuebrasDeRegra(dividaAtivaCobrancaExecFiscMemoriaPag.MemoriaCalculoAcao.ObterMensagens());
                return dividaAtivaCobrancaExecFiscMemoriaPag;
            }

            if (execucaoFiscal.PossuiTermoDeConfissaoRescindido())
            {
                var criterioCobrancaMulta = ObterCriterioCobrancaPorTipo(execucaoFiscal.ObterTipoCriterioTermoRescindido(), dividaAtivaCobrancaExecFiscMemoriaPag.MemoriaCalculoAcao);
                if (!dividaAtivaCobrancaExecFiscMemoriaPag.MemoriaCalculoAcao.EhValido)
                {
                    dividaAtivaCobrancaExecFiscMemoriaPag.AdicionarQuebrasDeRegra(dividaAtivaCobrancaExecFiscMemoriaPag.MemoriaCalculoAcao.ObterMensagens());
                    return dividaAtivaCobrancaExecFiscMemoriaPag;
                }
                GerarMemoriaCalculoMulta(dividaAtivaCobrancaExecFiscMemoriaPag.MemoriaCalculoAcao, criterioCobrancaMulta);
                if (!dividaAtivaCobrancaExecFiscMemoriaPag.MemoriaCalculoAcao.EhValido)
                {
                    dividaAtivaCobrancaExecFiscMemoriaPag.AdicionarQuebrasDeRegra(dividaAtivaCobrancaExecFiscMemoriaPag.MemoriaCalculoAcao.ObterMensagens());
                    return dividaAtivaCobrancaExecFiscMemoriaPag;
                }
            }

            dividaAtivaCobrancaExecFiscMemoriaPag.MemoriaCalculoAcao.AdicionarDescricaoValorAtualizado();
            dividaAtivaCobrancaExecFiscMemoriaPag.MemoriaCalculoAcao.InformarUsuarioDataCadastro(usuarioLogado.UsuarioID);

            return GerarMemoriaCalculoFinalParaPagamentoExecucaoFiscal(execucaoFiscal, dividaAtivaCobrancaExecFiscMemoriaPag, criterioCobranca, acrescimoAtualizacaoMonetaria, usuarioLogado);
        }

        private DividaAtivaCobrancaExecFiscMemoriaPag GerarMemoriaCalculoFinalParaPagamentoExecucaoFiscal(DividaAtivaCobrancaExecucaoFiscal execucaoFiscal, DividaAtivaCobrancaExecFiscMemoriaPag dividaAtivaCobrancaExecFiscMemoriaPag, CriterioCobranca criterioCobranca, AcrescimoDecrescimo acrescimoAtualizacaoMonetaria, UsuarioLogado usuarioLogado)
        {
            foreach (var acompanhamento in execucaoFiscal.AcompanhamentosQueFazemParteDoCalculoDaGeracaoDeMemoriaParaPagamento)
            {
                foreach (var item in acompanhamento.ItensQueFazemParteDoCalculoDaGeracaoDeMemoriaParaPagamento)
                {
                    var memoriaCalculoAcompanhamento = new DividaAtivaMemoriaCalculo();

                    var data = acompanhamento.Itens.FirstOrDefault(x => x.Data.HasValue)?.Data ?? item.DataCadastro;

                    memoriaCalculoAcompanhamento.AdicionarDescricaoAoCalculo(ObterDescricaoInicial(data, Today,
                        item.ObterDescricaoParaMemoriaCalculo(data)));
                    ConfigurarValorETipoCriterioParaIniciarMemoriaDeCalculo(item.Decimal ?? 0, memoriaCalculoAcompanhamento,
                        criterioCobranca);

                    GerarMemoriaCalculoAtualizacaoMonetaria(data, Today, memoriaCalculoAcompanhamento,
                        acrescimoAtualizacaoMonetaria);

                    memoriaCalculoAcompanhamento.AdicionarDescricaoValorAtualizado();
                    memoriaCalculoAcompanhamento.InformarUsuarioDataCadastro(usuarioLogado.UsuarioID);

                    var dividaAtivaCobrancaExecFiscMemoriaPagItem = new DividaAtivaCobrancaExecFiscMemoriaPagItem(
                        ETipoDividaAtivaCobrancaExecFiscMemoriaPagItem.Acompanhamento, item, memoriaCalculoAcompanhamento,
                        usuarioLogado.UsuarioID);

                    dividaAtivaCobrancaExecFiscMemoriaPag.AdicionarItem(dividaAtivaCobrancaExecFiscMemoriaPagItem);
                    if (!dividaAtivaCobrancaExecFiscMemoriaPag.EhValido) return dividaAtivaCobrancaExecFiscMemoriaPag;
                }
            }

            var valorOriginal = dividaAtivaCobrancaExecFiscMemoriaPag.MemoriaCalculoAcao.ValorOriginal;
            var valorOriginalAcompanhamento = dividaAtivaCobrancaExecFiscMemoriaPag.ItensAcompanhamento.Sum(i =>
                                          i.MemoriaCalculoAcompanhamento.ValorOriginal);

            var valorAtualizado = decimal.Round(valorOriginal + valorOriginalAcompanhamento, 2);
            decimal.Round(
                dividaAtivaCobrancaExecFiscMemoriaPag.MemoriaCalculoAcao.ValorOriginal +
                dividaAtivaCobrancaExecFiscMemoriaPag.ItensAcompanhamento.Sum(i =>
                    i.MemoriaCalculoAcompanhamento.ValorOriginal), 2);
            var calculo =
                $"{dividaAtivaCobrancaExecFiscMemoriaPag.MemoriaCalculoAcao.Calculo} <br> {string.Join("<br>", dividaAtivaCobrancaExecFiscMemoriaPag.ItensAcompanhamento.Select(m => m.MemoriaCalculoAcompanhamento.Calculo))}";

            var acrescimos = dividaAtivaCobrancaExecFiscMemoriaPag.MemoriaCalculoAcao.Acrescimos.ToList();
            foreach (var execucaoFiscalMemoriaPagamentoItem in
                dividaAtivaCobrancaExecFiscMemoriaPag.ItensAcompanhamento.ToList())
            {
                acrescimos.AddRange(execucaoFiscalMemoriaPagamentoItem.MemoriaCalculoAcompanhamento.Acrescimos);
            }

            dividaAtivaCobrancaExecFiscMemoriaPag.MemoriaCalculoFinal = new DividaAtivaMemoriaCalculo(valorOriginal,valorAtualizado, usuarioLogado.UsuarioID, calculo, acrescimos);

            if (dividaAtivaCobrancaExecFiscMemoriaPag.ItensAcompanhamento.Any())
            {
                dividaAtivaCobrancaExecFiscMemoriaPag.MemoriaCalculoFinal.AdicionarValorAcompanhamentoOriginal(valorOriginalAcompanhamento);
                dividaAtivaCobrancaExecFiscMemoriaPag.MemoriaCalculoFinal.AdicionarDescricaoSomaValorAtualizado();
            }

            if (dividaAtivaCobrancaExecFiscMemoriaPag.ItensDeDesconto.Any())
            {
                var acrescimoDesconto = criterioCobranca.ObterPrimeiroAcrescimoDecrescimo(EAcrescimoDecrescimo.Desconto);

                foreach (var desconto in dividaAtivaCobrancaExecFiscMemoriaPag.ItensDeDesconto.ToList())
                {
                    desconto.ConfigurarCamposInsercao(usuarioLogado.UsuarioID);

                    if (!desconto.EstadoValido())
                    {
                        dividaAtivaCobrancaExecFiscMemoriaPag.AdicionarQuebrasDeRegra(desconto.ObterMensagens());
                        return dividaAtivaCobrancaExecFiscMemoriaPag;
                    }

                    dividaAtivaCobrancaExecFiscMemoriaPag.MemoriaCalculoFinal.AdicionarDescricaoAoCalculo(
                        desconto.ObterDescricaoParaMemoriaCalculo());
                    dividaAtivaCobrancaExecFiscMemoriaPag.MemoriaCalculoFinal.AdicionarAcrescimo(acrescimoDesconto,
                        desconto.ValorDesconto ?? 0);
                    if (dividaAtivaCobrancaExecFiscMemoriaPag.MemoriaCalculoFinal.EhValido) continue;


                    dividaAtivaCobrancaExecFiscMemoriaPag.AdicionarQuebrasDeRegra(dividaAtivaCobrancaExecFiscMemoriaPag
                        .MemoriaCalculoFinal.ObterMensagens());
                    return dividaAtivaCobrancaExecFiscMemoriaPag;
                }

                dividaAtivaCobrancaExecFiscMemoriaPag.MemoriaCalculoFinal.AdicionarDescricaoAoCalculo(
                    $"<br>Valor atualizado menos os descontos: <b>{dividaAtivaCobrancaExecFiscMemoriaPag.MemoriaCalculoFinal.ValorAtualizado:C}</b>");
            }

            if (!dividaAtivaCobrancaExecFiscMemoriaPag.MemoriaCalculoFinal.EstadoValido())
                dividaAtivaCobrancaExecFiscMemoriaPag.AdicionarQuebrasDeRegra(dividaAtivaCobrancaExecFiscMemoriaPag
                    .MemoriaCalculoFinal.ObterMensagens());

            return dividaAtivaCobrancaExecFiscMemoriaPag;
        }
    }
}