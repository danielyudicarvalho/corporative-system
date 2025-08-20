namespace MVC.Controllers.Atendimento.Certidao.PJ
{
    using Application.ViewModel.Relatorios;
    using Architecture;
    using Commons.Util.PDF;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.Atendimento;
    using System;
    using System.Web.Mvc;
    public partial class CertidaoPJController
    {
        [PermissaoAcesso("Imprimir", controller)]
        public ActionResult Imprimir(Guid numero, ETipoCertidaoPJConsulta tipo)
        {
            return PartialView("_Imprimir", new ImpressaoViewModel(Configuracao.EnderecoDaAplicacao, Url.Action("ImprimirCertidaoPorNumeroETipo", new { numero = numero, tipo = tipo })));
        }

        [PermissaoAcesso("Imprimir", controller)]
        public ActionResult ImprimirCertidaoPorNumeroETipo(Guid numero, ETipoCertidaoPJConsulta tipo)
        {
            if (tipo == 0) return File("Não é possível imprimir certidão porque o tipo está inválido!".TextoParaPdf(), "application/pdf");

            var viewModel = _certidaoApp.ObterParaImprimir(numero, UsuarioLogado);
            if (!viewModel.EhValido || viewModel.SituacaoValorID == ESituacaoCertidaoPessoaJuridica.DESATUALIZADA) return File(viewModel.ObterMensagensPorExtenso().TextoParaPdf(), "application/pdf");

            return ImrpimirPorTipo(numero, tipo);

        }

        [PermissaoAcesso("ImprimirDesatualizadaOuVencida", controller)]
        public ActionResult ImprimirDesatualizadaOuVencida(Guid numero, ETipoCertidaoPJConsulta tipo)
        {
            return PartialView("_Imprimir", new ImpressaoViewModel(Configuracao.EnderecoDaAplicacao, Url.Action("ImprimirDesatualizadaOuVencidaPorNumeroETipo", new { numero = numero, tipo = tipo })));
        }

        [PermissaoAcesso("ImprimirDesatualizadaOuVencida", controller)]
        public ActionResult ImprimirDesatualizadaOuVencidaPorNumeroETipo(Guid numero, ETipoCertidaoPJConsulta tipo)
        {
            if (tipo == 0) return File("Não é possível imprimir certidão porque o tipo está inválido!".TextoParaPdf(), "application/pdf");

            var viewModel = _certidaoApp.ObterParaImprimirDesatualizadaOuVencida(numero, UsuarioLogado);
            if (!viewModel.EhValido) return File(viewModel.ObterMensagensPorExtenso().TextoParaPdf(), "application/pdf");

            return ImrpimirPorTipo(numero, tipo);
        }

        private ActionResult ImrpimirPorTipo(Guid numero, ETipoCertidaoPJConsulta tipo)
        {
            switch (tipo)
            {
                case ETipoCertidaoPJConsulta.Registro_de_Pessoa_Jurídica:
                    return new EmitirRelatorio(_certidaoApp.EmitirRelatorioRegistro(numero, WebConfig.EnderecoDaAplicacao));
                case ETipoCertidaoPJConsulta.Registro_Temporário_para_Participação_em_Licitações:
                    return new EmitirRelatorio(_certidaoApp.EmitirRelatorioRegistroTemporarioLicitacao(numero, WebConfig.EnderecoDaAplicacao));
                case ETipoCertidaoPJConsulta.Registro_Temporário_para_Execução_de_Obra__Serviço:
                    return new EmitirRelatorio(_certidaoApp.EmitirRelatorioRegistroTemporarioExecucaoObraServico(numero, WebConfig.EnderecoDaAplicacao));
                case ETipoCertidaoPJConsulta.Acervo_Operacional:
                    return new EmitirRelatorio(_certidaoApp.EmitirRelatorioAcervoOperacional(numero, WebConfig.EnderecoDaAplicacao));

                default:
                    return File("Não é possível imprimir certidão porque o tipo está inválido!".TextoParaPdf(), "application/pdf");
            }
        }
    }
}