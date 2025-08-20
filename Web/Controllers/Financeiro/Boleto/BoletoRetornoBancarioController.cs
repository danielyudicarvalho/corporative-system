namespace MVC.Controllers.Financeiro.Boleto
{
    using Application.ViewModel.Financeiro;
    using Application.ViewModel.Financeiro.Boleto;
    using Application.ViewModel.Financeiro.TitulosReceber;
    using Architecture;
    using AutoMapper;
    using BoletoNet;
    using Commons.Log;
    using Commons.Util;
    using Domain.Logic.ConstantTypes;
    using Hubs;
    using IntegracaoBancoDoBrasilService;
    using System;
    using System.Collections.Generic;
    using System.IO;
    using System.Linq;
    using System.Web.Mvc;
    using System.Web.UI;

    public partial class BoletoController
    {
        [PermissaoAcesso("BaixaComAqruivoRetorno", controller)]
        public ActionResult BaixaComAqruivoRetorno()
        {
            if (!UsuarioEstaLogado) return RedirectToAction("SessaoExpirada", "Autenticacao");

            return View("~/Views/Financeiro/Boleto/BaixaComArquivoRetorno/BaixaComArquivoRetorno.cshtml");
        }

        [HttpPost, PermissaoAcesso("BaixaComAqruivoRetorno", controller)]
        public ViewResult ResumoArquivoRetorno()
        {
            var resumo = new ResumoArquivoRetornoViewModel { Arquivos = ProcessarArquivoRetorno() };
            if (!resumo.Arquivos.Any()) resumo = null;

            return View("~/Views/Financeiro/Boleto/BaixaComArquivoRetorno/_ResumoArquivoRetorno.cshtml", resumo);
        }

        [HttpPost, PermissaoAcesso("BaixaComAqruivoRetorno", controller)]
        public void BaixaComAqruivoRetorno(FormCollection form)
        {
            if (!UsuarioEstaLogado) return;

            var resumo = new ResumoArquivoRetornoViewModel { Arquivos = ProcessarArquivoRetorno() };
            var hub = new BaixaAutomaticaHub();
            var arquivosRetorno = new List<ArquivoRetornoCaixaViewModel>();

            hub.InicioProcessamentoArquivos();
            foreach (var arquivo in resumo.Arquivos)
            {
                foreach (var arquivoRetorno in arquivo.Value.ListaDetalhes.Select(Mapper.Map<ArquivoRetornoCaixaViewModel>))
                {
                    arquivoRetorno.AtribuirNomeArquivoTipoArquivo(arquivo.Key);
                    arquivosRetorno.Add(arquivoRetorno);
                }
            }
            hub.FimProcessamentoArquivos();

            if (arquivosRetorno.Any()) _boletoApp.BaixarBoletoPorArquivoRetorno(hub.AtualizacaoProcessamentoBaixaArquivo, arquivosRetorno, UsuarioLogado);
        }

        [PermissaoAcesso("BaixaComAqruivoRetorno", controller)]
        public JsonResult AtualizarSituacaoAposProcessamentoArquivoRetorno()
        {
            return Json(MontaMensagem(_processamentoAposRecebimentoDeRetornoBancarioApp.Processar(UsuarioLogado)), JsonRequestBehavior.AllowGet);
        }

        [PermissaoAcesso("RelatorioRetorno", controller)]
        public ActionResult RelatorioRetorno()
        {
            if (!UsuarioEstaLogado) return RedirectToAction("SessaoExpirada", "Autenticacao");

            return View("~/Views/Financeiro/Boleto/RelatorioRetorno.cshtml", new GerarRelatorioRetornoBoletoViewModel());
        }

        [HttpPost, PermissaoAcesso("RelatorioRetorno", controller)]
        public ActionResult RelatorioRetorno(GerarRelatorioRetornoBoletoViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("SessaoExpirada", "Autenticacao");

            viewModel = viewModel.TipoRelatorioRetornoBoleto == ETipoRelatorioRetornoBoleto.PERÍODO ? _boletoApp.GerarRelatorioRetornoPorPeriodo(viewModel) : _boletoApp.GerarRelatorioRetornoPorNossoNumero(viewModel);
            if (!viewModel.EhValido)
            {
                if (viewModel.FormatoImpressao == EFormatoImpressaoPdfExcel.PDF) return AlertErro(viewModel.ObterMensagens());

                EmiteMensagem(viewModel.ObterMensagens());
                return View("~/Views/Financeiro/Boleto/RelatorioRetorno.cshtml", viewModel);
            }

            if (viewModel.FormatoImpressao != EFormatoImpressaoPdfExcel.PDF) return new EmitirRelatorio(viewModel.EmissorDeRelatorio);

            AdicionarRelatorioNaSessao(viewModel.EmissorDeRelatorio);
            return PartialView("_ImprimirRelatorio");
        }

        [PermissaoAcesso("LiquidarPorRetornoBancarioBancoBrasil", controller)]
        public ActionResult LiquidarPorRetornoBancarioBancoBrasil(string id, ConsultaBoletoViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var mensagemRetorno = new IntegracaoBancoDoBrasilServiceClient().LiquidarBoletoAgendadoOuLiquidado(WebConfig.ChaveDeAcessoUsuarioWbsCrea, id, UsuarioLogado.UsuarioID);
            AdicionarMensagem(mensagemRetorno, ETipoMensagem.INFORMATIVO);
            EmiteMensagem();
            return PartialView("~/Views/Financeiro/Boleto/Manutencao/_ResultadoPesquisa.cshtml", Consulta(viewModel));
        }

        private Dictionary<string, ArquivoRetornoCNAB240> ProcessarArquivoRetorno()
        {
            var arquivos = new Dictionary<string, ArquivoRetornoCNAB240>();

            if (Request.Files.Count > 0)
            {
                for (var i = 0; i < Request.Files.Count; i++)
                {
                    var file = Request.Files[i];

                    if (file != null && file.ContentLength > 0)
                    {
                        try
                        {
                            var arquivoRetorno = new ArquivoRetornoCNAB240(file.InputStream);
                            arquivoRetorno.LerArquivoRetorno(new Banco(104));
                            arquivos.Add(file.FileName, arquivoRetorno);
                        }
                        catch (Exception ex)
                        {
                            AdicionarMensagem(ex.InnerException?.Message ?? ex.Message, ETipoMensagem.ERRO);
                        }
                    }
                    else
                        AdicionarMensagem("Informe o Arquivo de Retorno!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                }
            }
            else
                AdicionarMensagem("Informe o Arquivo de Retorno!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);

            return arquivos;
        }
        private string MontaMensagem(List<Mensagem> mensagens)
        {
            var str = new StringWriter();
            using (var txt = new HtmlTextWriter(str))
            {
                try
                {
                    foreach (var mensagem in mensagens)
                    {
                        txt.AddAttribute(HtmlTextWriterAttribute.Class, new[] { ETipoMensagem.AVISO, ETipoMensagem.INFORMATIVO }.Contains(mensagem.Tipo) ? "label label-info col-md-12" : "label label-danger col-md-12");
                        txt.RenderBeginTag(HtmlTextWriterTag.Span);
                        {
                            txt.Write(mensagem.Texto);
                        }
                        txt.RenderEndTag();
                        txt.RenderBeginTag(HtmlTextWriterTag.Br);
                    }
                }
                catch (Exception ex)
                {
                    new NLogLogger().Error(ex);
                }
            }

            return str.ToString();
        }
    }
}