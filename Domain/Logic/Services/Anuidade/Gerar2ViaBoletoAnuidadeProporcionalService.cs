using Domain.Logic.ConstantTypes;

namespace Domain.Logic.Services.Anuidade
{
    using Commons.Util;
    using ConstantTypes.Financeiro;
    using Entities.Autenticacao;
    using Entities.Financeiro;
    using System.Linq;
    using static System.DateTime;
    public partial class ParcelarAnuidadeService
    {
        public Titulo Gerar2ViaAnuidadeProporcional(int tituloID, UsuarioLogado usuarioLogado)
        {
            var titulo = ObterEValidarParaEmitir2ViaAnuidadeProporcional(tituloID);

            if (!titulo.EhValido) return titulo;

            var novasGuias = titulo.CopiarGuiasParaGerar2Via(_parcelaUnica, usuarioLogado.UsuarioID);
            var acrescimoDecrescimo = novasGuias.FirstOrDefault(g => g.CriterioCobranca.AcrescimosDecrescimos.Any(ac => ac.AcrescimoDecrescimoValorID == EAcrescimoDecrescimo.Recalculo_INPC))?.CriterioCobranca.AcrescimosDecrescimos.FirstOrDefault(ac => ac.AcrescimoDecrescimoValorID == EAcrescimoDecrescimo.Recalculo_INPC);

            if (acrescimoDecrescimo == null)
            {
                titulo.AdicionarQuebraDeRegra($"O acréscimo do tipo {EAcrescimoDecrescimo.Recalculo_INPC.Descricao()} não está configurado no critério cobrança!");
                return titulo;
            }

            if (novasGuias.Any(x => x.DataVencimento.Month == EMes.JANEIRO.ToInt16() && x.ValorDesconto != null) && Today.Month > EMes.JANEIRO.ToInt16())
                novasGuias.Where(x => x.DataVencimento.Month == EMes.JANEIRO.ToInt16() && x.ValorDesconto != null).ToList().ForEach(guia => guia.ValorDesconto = null);

            var valorInpc = _inpcService.CalcularINPC(novasGuias.First().DataVencimento, Today, novasGuias.Sum(guia => guia.Valor));
            if (valorInpc > 0)
            {
                var novaGuiaInpc = GerarNovaGuiaAcrescimo2Via(novasGuias, acrescimoDecrescimo, valorInpc, Today.Year, usuarioLogado.UsuarioID);
                if (!AdicionarNovaGuiaNaColecao2Via(titulo, novasGuias, novaGuiaInpc)) return titulo;
            }


            var novoBoleto = _boletoService.GerarBoleto(novasGuias, titulo.Pessoa, ObterDataVencimentoBoleto(novasGuias), $"Ref. {titulo.TipoCriterioCobranca.Descricao} - Exercício(s) {string.Join(",", titulo.ObterExerciciosAnuidade())}", $"Segunda Via - da parcela {_parcelaUnica}/{titulo.TotalParcelas}", usuarioLogado);
            if (!novoBoleto.EhValido)
            {
                titulo.AdicionarQuebrasDeRegra(novoBoleto.ObterMensagens());
                return titulo;
            }

            titulo.AdicionarGuiasESubstituirAsAnterioresParaBoletoDeSegundaVia(novoBoleto, usuarioLogado.UsuarioID);
            if (!titulo.EhValido) return titulo;

            titulo.VincularBoletoSegundaViaNasParcelaDeAnuidade(novoBoleto, _parcelaUnica, usuarioLogado.UsuarioID);
            if (!titulo.EhValido) return titulo;

            titulo.VerificaSeValoresDasGuiasOriginaisEstaoPresentesNasNovasGuias(_parcelaUnica);
            if (!titulo.EhValido) return titulo;

            if (_repository.Atualizar(titulo))
                titulo.AdicionarMensagemDeSucesso($"2ª via da parcela nº {_parcelaUnica} gerada com sucesso!");
            else
                titulo.AdicionarQuebraDeRegra($"Não foi possível gerar a 2ª via da parcela {_parcelaUnica}!");

            return titulo;
        }

        private Titulo ObterEValidarParaEmitir2ViaAnuidadeProporcional(int tituloID)
        {
            var titulo = ObterTituloPorID(tituloID);
            if (!titulo.EhValido) return titulo;

            titulo.VerificaSePodeGerar2ViaAnuidadeProporcional();
            return titulo;
        }
    }
}