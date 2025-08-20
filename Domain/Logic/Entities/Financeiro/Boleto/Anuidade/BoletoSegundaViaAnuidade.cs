namespace Domain.Logic.Entities.Financeiro.Boleto
{
    using ConstantTypes;
    using FluentDateTime;
    using System;
    using System.Collections.Generic;
    using System.Linq;

    public partial class Boleto
    {
        internal List<Guia> CopiarGuiasParaGerar2ViaAnuidade2021(int usuarioID)
        {
            const int exercio21 = 2021;

            var guias = GuiasComSituacao(ESituacaoGuia.ATIVO)
                .Where(g => !g.EhINPC && (!g.AcrescimoDecrescimoID.HasValue || !g.AcrescimoDecrescimo.EhAcrescimo2Via()))
                .Select(g => g.Clonar(usuarioID)).ToList();

            if (!guias.Any(x => x.DataVencimento.Year == exercio21)) return guias;

            var dataVencimentoGuia = guias.First().DataVencimento;
            var novaDataVencimentoMarco = new DateTime(exercio21, (int)EMes.AGOSTO, 1).LastDayOfMonth();
            var novaDataVencimentoAbril = new DateTime(exercio21, (int)EMes.SETEMBRO, 1).LastDayOfMonth();
            var novaDataVencimentoMaio = new DateTime(exercio21, (int)EMes.OUTUBRO, 1).LastDayOfMonth();
            var novaDataVencimentoJunho = new DateTime(exercio21, (int)EMes.NOVEMBRO, 1).LastDayOfMonth();
            var novaDataVencimentoJulho = new DateTime(exercio21, (int)EMes.DEZEMBRO, 1).LastDayOfMonth();

            var novaDataVencimento = dataVencimentoGuia.Month == (int)EMes.MARÇO ? novaDataVencimentoMarco :
                dataVencimentoGuia.Month == (int)EMes.ABRIL ? novaDataVencimentoAbril :
                dataVencimentoGuia.Month == (int)EMes.MAIO ? novaDataVencimentoMaio :
                dataVencimentoGuia.Month == (int)EMes.JUNHO ? novaDataVencimentoJunho :
                dataVencimentoGuia.Month == (int)EMes.JULHO && guias.First().NumeroParcela > 1 ? novaDataVencimentoJulho : dataVencimentoGuia;

            guias.ForEach(guia => guia.DataVencimento = novaDataVencimento);

            return guias;
        }

        public bool PodeEmitirSegundaViaAnuidade()
        {
            if (!EhValido || !GuiasComSituacao(ESituacaoGuia.ATIVO).Any() || GuiasComSituacao(ESituacaoGuia.ATIVO).All(g => g.Titulo == null)) return false;

            CopiarMensagensEstadoDoObjeto();

            VerificaSePodeGerarSegundaVia();

            if (EhValido) return true;

            ReverterMensagensEstadoDoObjeto();

            return false;
        }

        public bool PodeEmitirSegundaViaParcelamentoDeAnuidade()
        {
            if (!EhValido) return false;

            CopiarMensagensEstadoDoObjeto();

            VerificaSePodeEmitirSegundaViaParcelamentoDeAnuidade();

            if (EhValido) return true;

            ReverterMensagensEstadoDoObjeto();

            return false;
        }

        public void VerificaSePodeEmitirSegundaViaParcelamentoDeAnuidade()
        {
            VerificaSePodeEmitirSegundaViaParcelamentoDeAnuidade(null);
        }

        public void VerificaSePodeEmitirSegundaViaParcelamentoDeAnuidade(DateTime? dataValidade)
        {
            if (!EhDeAnuidade())
            {
                EhValido = false;
                return;
            }

            var titulo = Guias.FirstOrDefault()?.Titulo;
            if (titulo == null)
            {
                EhValido = false;
                return;
            }

            titulo.CopiarMensagensEstadoDoObjeto();
            titulo.VerificaSeTituloEhDeAnuidadeEEstaParcelada();
            if (!titulo.EhValido)
            {
                AdicionarQuebrasDeRegra(titulo.ObterMensagens());
                titulo.ReverterMensagensEstadoDoObjeto();
                return;
            }

            VerificaSePodeGerar2ViaOuSegundaViaAnuidadeProporcional(dataValidade);
            if (!EhValido) return;

            VerificaSePossuiCobrancaDeAnuidadeComSituacaoEncaminharParaDividaAtivaOuDividaAtivaValida();
        }
    }
}