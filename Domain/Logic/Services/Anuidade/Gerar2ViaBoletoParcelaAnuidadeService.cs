namespace Domain.Logic.Services.Anuidade
{
    using ConstantTypes.Financeiro;
    using Entities.Autenticacao;
    using Entities.Financeiro;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using static System.DateTime;
    public partial class ParcelarAnuidadeService
    {
        public Titulo GerarBoletoResidual(int tituloID, UsuarioLogado usuarioLogado)
        {
            var titulo = ObterTituloPorID(tituloID);

            if (!titulo.EhValido) return titulo;

            titulo.VerificaSePodeGerarBoletoResidualDeAnuidadeParcelada();

            if (!titulo.EhValido) return titulo;

            var parcelas = titulo.GuiasAtivas.Where(g=>g.SaldoGuia > 0);

            if (!parcelas.Any())
            {
                titulo.AdicionarQuebraDeRegra("Não existe parcela sem pagamento!");
                return titulo;
            }

            var numeros = parcelas.Select(p => p.NumeroParcela).Distinct();
            var guias = new List<Guia>();

            foreach (var item in numeros)
            {
                var novasGuias = titulo.CopiarGuiasParaGerar2Via(item, usuarioLogado.UsuarioID);

                if (parcelas.Any(p => p.NumeroParcela == item && p.EstaVencida()))
                {                    
                    if (!GerarGuias2Via(usuarioLogado, novasGuias, titulo)) return titulo;                 
                }

                guias.AddRange(novasGuias);
            }

            if(!titulo.EhValido) return titulo;

            var novoBoleto = _boletoService.GerarBoleto(guias, titulo.Pessoa, ObterDataVencimentoBoleto(guias), $"Ref. {titulo.TipoCriterioCobranca.Descricao} - Exercício(s) {string.Join(",", titulo.ObterExerciciosAnuidade())}", $"Segunda Via - das parcelas {string.Join(",", numeros)}", usuarioLogado);
            if (!novoBoleto.EhValido)
            {
                titulo.AdicionarQuebrasDeRegra(novoBoleto.ObterMensagens());
                return titulo;
            }

            titulo.AdicionarGuiasESubstituirAsAnterioresParaBoletoDeSegundaVia(novoBoleto, usuarioLogado.UsuarioID);
            numeros.ToList().ForEach(n=> titulo.VincularBoletoSegundaViaNasParcelaDeAnuidade(novoBoleto, n, usuarioLogado.UsuarioID));

            if (titulo.EhValido && _repository.Atualizar(titulo))
                titulo.AdicionarMensagemDeSucesso($"Segunda Via - das parcelas {string.Join(",", numeros)} geradas com sucesso!");
            else
                titulo.AdicionarQuebraDeRegra($"Não foi possível gerar a Segunda Via - das parcelas {string.Join(",", numeros)}!");


            return titulo;
        }


        public Titulo Gerar2ViaPorParcela(int tituloID, int numeroParcela, UsuarioLogado usuarioLogado)
        {
            var titulo = ObterTituloPorID(tituloID);
            if (!titulo.EhValido) return titulo;

            titulo.VerificaSePodeGerar2ViaBoletoAnuidadeParcelada();
            if (!titulo.EhValido) return titulo;

            titulo.VerificaSePodeGerarSegundaViaParcelaAnuidade(numeroParcela);
            if (!titulo.EhValido) return titulo;

            var novasGuias = titulo.CopiarGuiasParaGerar2Via(numeroParcela, usuarioLogado.UsuarioID);

            if (!GerarGuias2Via(usuarioLogado, novasGuias, titulo)) return titulo;

            var novoBoleto = _boletoService.GerarBoleto(novasGuias, titulo.Pessoa, ObterDataVencimentoBoleto(novasGuias), $"Ref. {titulo.TipoCriterioCobranca.Descricao} - Exercício(s) {string.Join(",", titulo.ObterExerciciosAnuidade())}", $"Segunda Via - da parcela {numeroParcela}/{titulo.TotalParcelas}", usuarioLogado);
            if (!novoBoleto.EhValido)
            {
                titulo.AdicionarQuebrasDeRegra(novoBoleto.ObterMensagens());
                return titulo;
            }

            titulo.AdicionarGuiasESubstituirAsAnterioresParaBoletoDeSegundaVia(novoBoleto, usuarioLogado.UsuarioID);
            titulo.VincularBoletoSegundaViaNasParcelaDeAnuidade(novoBoleto, numeroParcela, usuarioLogado.UsuarioID);

            //if(numeroParcela != _parcelaUnica)
            //    titulo.VerificaSeValoresDasGuiasOriginaisEstaoPresentesNasNovasGuias(numeroParcela);

            if (titulo.EhValido && _repository.Atualizar(titulo))
                titulo.AdicionarMensagemDeSucesso($"2ª via da parcela nº {numeroParcela} gerada com sucesso!");
            else
                titulo.AdicionarQuebraDeRegra($"Não foi possível gerar a 2ª via da parcela {numeroParcela}!");

            return titulo;
        }

        private DateTime ObterDataVencimentoBoleto(List<Guia> novasGuias)
        {
            return novasGuias.First().DataVencimento != novasGuias.First().GuiaSubstituida.DataVencimento ?
                novasGuias.First().DataVencimento :
                Today.AddDays(novasGuias.OrderBy(x => x.Exercicio).LastOrDefault(x => x.EhGuiaPrincipal)?.CriterioCobranca?.QuantidadeDiasAVencer ?? 1);
        }
        private bool GerarGuias2Via(UsuarioLogado usuarioLogado, List<Guia> novasGuias, Titulo titulo)
        {
            foreach (var exercicio in new List<int>(novasGuias.Select(x => x.Exercicio).Distinct()))
            {
                var criterioExercicio = novasGuias.First(x => x.EhGuiaPrincipal && x.Exercicio == exercicio).CriterioCobranca;
                if (!ValidarCriterio2Via(titulo, criterioExercicio)) return false;

                if (novasGuias.Any(x => x.GuiaSubstituida != null && x.DataVencimento.Month > x.GuiaSubstituida.DataVencimento.Month && x.DataVencimento >= Today)) continue;

                var novasGuiasExercicio = novasGuias.Where(x => x.Exercicio == exercicio).ToList();

                //Multa_Moratória_2ª_Via
                //if (exercicio < Today.Year || criterioExercicio.ExisteMultaNoPeriodo(Today))
                if (exercicio < Today.Year && novasGuiasExercicio.Any(x => x.DataVencimento.Year < Today.Year) || criterioExercicio.ExisteMultaMoratoriaNoPeriodo(Today) || criterioExercicio.AnoReferencia < Today.Year)
                {
                    var acrescimoMulta = criterioExercicio.ObterPrimeiroAcrescimoDecrescimo(EAcrescimoDecrescimo.Multa_Moratória_2ª_Via);
                    var multa = criterioExercicio.CalcularValorMultaMoratoria2Via(novasGuias.Where(x => x.Exercicio == exercicio).Sum(t => t.Valor));
                    var novaGuiaMulta = GerarNovaGuiaAcrescimo2Via(novasGuiasExercicio, acrescimoMulta, multa, exercicio, usuarioLogado.UsuarioID);

                    if (!AdicionarNovaGuiaNaColecao2Via(titulo, novasGuias, novaGuiaMulta)) return false;
                }


                //Guia de juros
                var acrescimoJuros = criterioExercicio.ObterPrimeiroAcrescimoDecrescimo(EAcrescimoDecrescimo.Juros_Mora_2ª_Via);
                var valorJuros = criterioExercicio.CalcularValorJurosMora2ViaProRataDie(novasGuiasExercicio.First().DataVencimento, Today, novasGuias.Where(x => x.Exercicio == exercicio).Sum(t => t.Valor));
                if (valorJuros > 0)
                {
                    var novaGuia = GerarNovaGuiaAcrescimo2Via(novasGuiasExercicio, acrescimoJuros, valorJuros, exercicio, usuarioLogado.UsuarioID);

                    if (!AdicionarNovaGuiaNaColecao2Via(titulo, novasGuias, novaGuia)) return false;
                }

                //Guia de Inpc

                var acrescimoInpc = criterioExercicio.ObterPrimeiroAcrescimoDecrescimo(EAcrescimoDecrescimo.Recalculo_INPC);
                var valorInpc = _inpcService.CalcularINPC(novasGuiasExercicio.First().DataVencimento, Today, novasGuias.Where(x => x.Exercicio == exercicio).Sum(t => t.Valor));
                if (valorInpc <= 0) continue;

                var novaGuiaInpc = GerarNovaGuiaAcrescimo2Via(novasGuiasExercicio, acrescimoInpc, valorInpc, exercicio, usuarioLogado.UsuarioID);
                if (!AdicionarNovaGuiaNaColecao2Via(titulo, novasGuias, novaGuiaInpc)) return false;
            }

            return true;
        }
        private bool ValidarCriterio2Via(Titulo titulo, CriterioCobranca criterioCobranca)
        {
            if (criterioCobranca == null)
            {
                titulo.AdicionarQuebraDeRegra("Critério não configurado para emissão de 2ª via da anuidade!");
                return titulo.EhValido;
            }

            criterioCobranca.VerificaSePossuiEValidaAcrescimoDecrescimo(EAcrescimoDecrescimo.Multa_Moratória_2ª_Via);
            criterioCobranca.VerificaSePossuiEValidaAcrescimoDecrescimo(EAcrescimoDecrescimo.Juros_Mora_2ª_Via);
            criterioCobranca.VerificaSePossuiEValidaAcrescimoDecrescimo(EAcrescimoDecrescimo.Recalculo_INPC);
            if (criterioCobranca.EhValido) return criterioCobranca.EhValido;

            titulo.AdicionarMensagens(criterioCobranca.ObterMensagens());
            titulo.EhValido = false;
            return titulo.EhValido;
        }
        private bool AdicionarNovaGuiaNaColecao2Via(Titulo titulo, List<Guia> novasGuias, Guia novaGuia)
        {
            if (novaGuia.EstadoValidoSegundaViaGuia())
                novasGuias.Add(novaGuia);
            else
            {
                titulo.AdicionarMensagens(novaGuia.ObterMensagens());
                titulo.EhValido = false;
            }
            return titulo.EhValido;
        }
        private Guia GerarNovaGuiaAcrescimo2Via(List<Guia> novasGuias, AcrescimoDecrescimo acrescimoDecrescimo, decimal valor, int exercicio, int usuarioID)
        {
            return new Guia(usuarioID, valor, exercicio, acrescimoDecrescimo.Criterio, acrescimoDecrescimo.NaturezaFinanceira, acrescimoDecrescimo, novasGuias.First().DataVencimento, novasGuias.First().NumeroParcela, EFormaPagamento.Boleto_Bancário)
            {
                CriterioCobranca = acrescimoDecrescimo.Criterio,
                TituloID = novasGuias.First().Titulo.TituloID,
                Titulo = novasGuias.First().Titulo
            };
        }
    }
}