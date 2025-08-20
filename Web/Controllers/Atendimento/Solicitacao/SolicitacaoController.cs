namespace MVC.Controllers.Atendimento.Solicitacao
{
    using Application.ViewModel.Relatorios;
    using Application.Interfaces.Modules.Administracao.Notificacao;
    using Application.Interfaces.Modules.Cadastro;
    using Application.ViewModel.Atendimento.Solicitacao;
    using Application.ViewModel.Cadastro.Pessoa.Fisica.Visualizar;
    using Application.ViewModel.Cadastro.Pessoa.Juridica.Visualizar;
    using Architecture;
    using AutoMapper;
    using Business.Logic.Atendimento;
    using Business.Logic.Cadastro;
    using Commons.Util;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.Administracao;
    using Domain.Logic.Entities;
    using Domain.Logic.Entities.Atendimento;
    using Domain.Logic.Interfaces.Infra.Architecture;
    using System.Collections.Generic;
    using System.IO;
    using System.Linq;
    using System.Web.Helpers;
    using System.Web.Mvc;
    public class SolicitacaoController : SolicitacaoBaseController
    {
        private const string Controller = "Solicitacao";

        private SolicitacaoBusiness _business;
        private SolicitacaoBusiness Business => _business ?? (_business = new SolicitacaoBusiness());

        private PessoaFisicaBusiness _pessoaFisicaBusiness;
        private PessoaFisicaBusiness PessoaFisicaBusiness => _pessoaFisicaBusiness ?? (_pessoaFisicaBusiness = new PessoaFisicaBusiness());

        public SolicitacaoController(IEnviarEmail enviarEmail, IMensagemPadraoApplication mensagemPadraoApp, INotificacaoApplication notificacaoApp)
            : base(enviarEmail, mensagemPadraoApp, notificacaoApp)
        {
        }

        [PermissaoAcesso("ReceberDocumento", Controller)]
        public ActionResult ReceberDocumento(int? id)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            SolicitacaoViewModel vm = null;
            if (id.HasValue)
            {
                Business.Obter(id.Value);
                if (Business.Entidade == null)
                {
                    EmiteMensagem(Business.ObterMensagens());
                    return RedirectSolicitacao();
                }

                Business.DocumentacaoJaRecebida();
                EmiteMensagem(Business.ObterMensagens());
                if (!Business.EhValido) return RedirectSolicitacao();

                vm = new SolicitacaoViewModel
                {
                    SolicitacaoID = id.Value,
                    NumeroProtocolo = Business.Entidade.Protocolo.NumeroProtocolo,
                    Solicitacao = Business.Entidade
                };
            }

            vm = vm ?? new SolicitacaoViewModel();
            return View("~/Views/Atendimento/Solicitacao/ReceberDocumento.cshtml", vm);
        }

        [HttpPost, PermissaoAcesso("ReceberDocumento", Controller)]
        public ActionResult ReceberDocumento(SolicitacaoViewModel solicitacao)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            Business.Obter(solicitacao.SolicitacaoID);
            if (Business.Entidade == null)
            {
                EmiteMensagem(Business.ObterMensagens());
                return RedirectSolicitacao();
            }

            Business.DocumentacaoJaRecebida();
            EmiteMensagem(Business.ObterMensagens());
            if (!Business.EhValido) return RedirectSolicitacao();

            Business.UsuarioLogado = UsuarioLogado;
            Business.Entidade = Mapper.Map<Solicitacao>(solicitacao);
            Business.ReceberDocumentacao(_enviarEmail, _mensagemPadraoApp, _notificacaoApp, WebConfig.EnderecoDaAplicacao);
            EmiteMensagem(Business.ObterMensagens());
            if (Business.EhValido) solicitacao = new SolicitacaoViewModel();

            solicitacao.Solicitacao = Business.Entidade;
            return View("~/Views/Atendimento/Solicitacao/ReceberDocumento.cshtml", solicitacao);
        }

        [PermissaoAcesso("ReceberDocumento", Controller)]
        public ViewResult InformacaoSolicitacao(string numeroProtocolo)
        {
            numeroProtocolo = numeroProtocolo.RemoveMascara();
            Business.ObterPorProtocolo(numeroProtocolo);
            Business.DocumentacaoJaRecebida();
            EmiteMensagem(Business.ObterMensagens());
            if (!Business.EhValido) Business.Entidade = new Solicitacao();

            return View("~/Views/Atendimento/Solicitacao/InformacaoSolicitacao.cshtml", Business.Entidade);
        }

        [PermissaoAcesso("ConferenciaDocumento", Controller)]
        public ActionResult ConferenciaDocumento(int? id)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            SolicitacaoViewModel vm = null;
            if (id.HasValue)
            {
                Business.Obter(id.Value);
                if (Business.Entidade == null)
                {
                    EmiteMensagem(Business.ObterMensagens());
                    return RedirectSolicitacao();
                }

                Business.DocumentacaoJaConferida();
                EmiteMensagem(Business.ObterMensagens());
                if (!Business.EhValido) return RedirectSolicitacao();

                vm = new SolicitacaoViewModel { SolicitacaoID = id.Value, Solicitacao = Business.Entidade };
                if (vm.Solicitacao.Pessoa.CpfCnpj.ValidarCPF())
                    vm.SolicitantePF = Mapper.Map<VisualizarPessoaFisicaViewModel>(PessoaFisicaBusiness.Obter(vm.Solicitacao.Pessoa.CpfCnpj));
                else
                    vm.SolicitantePJ = Mapper.Map<VisualizarPessoaJuridicaViewModel>(pessoaJuridicaBusiness.Obter(vm.Solicitacao.PessoaID));

                var s = new List<SelectListItem>
                {
                    new SelectListItem
                    {
                        Value = vm.SolicitacaoID.ToString(),
                        Selected = true,
                        Text = $"Solicitante: {Business.Entidade.Pessoa.CpfCnpj.FormatarIeCpfCnpj()} - {Business.Entidade.Pessoa.Nome} / N° Protocolo: {Business.Entidade.Protocolo.NumeroProtocolo} / Situação: {Business.Entidade.SituacaoValorID.Descricao()}"
                    }
                };
                vm.Solicitacoes = s;
            }

            vm = vm ?? new SolicitacaoViewModel();
            return View("~/Views/Atendimento/Solicitacao/ConferenciaDocumento.cshtml", vm);
        }

        [PermissaoAcesso("ConferenciaDocumento", Controller)]
        public ActionResult ResumoConferencia(int id)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            Business.Obter(id);
            if (Business.Entidade == null)
            {
                EmiteMensagem(Business.ObterMensagens());
                return RedirectSolicitacao();
            }

            Business.DocumentacaoJaConferida();
            EmiteMensagem(Business.ObterMensagens());
            if (!Business.EhValido) return RedirectSolicitacao();

            CarregarConferenciaResumo();
            return View("~/Views/Atendimento/Solicitacao/ResumoConferencia.cshtml", Business.Entidade);
        }

        [HttpPost, PermissaoAcesso("ConferenciaDocumento", Controller)]
        public ActionResult ResumoConferencia(SolicitacaoViewModel vm)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            Business.Obter(vm.SolicitacaoID);
            if (Business.Entidade == null)
            {
                EmiteMensagem(Business.ObterMensagens());
                return RedirectSolicitacao();
            }

            Business.DocumentacaoJaConferida();
            EmiteMensagem(Business.ObterMensagens());
            if (!Business.EhValido) return RedirectSolicitacao();

            Business.UsuarioLogado = UsuarioLogado;
            Business.Entidade = Mapper.Map<Solicitacao>(vm);
            Business.ConfirmarConferencia(_enviarEmail, _mensagemPadraoApp, _notificacaoApp, WebConfig.EnderecoDaAplicacao);
            EmiteMensagem(Business.ObterMensagens());

            if (Business.EhValido)
            {
                Session.Remove("ImagensValida");
                return RedirectSolicitacao();
            }

            CarregarConferenciaResumo();
            return View("~/Views/Atendimento/Solicitacao/ResumoConferencia.cshtml", Business.Entidade);
        }

        [PermissaoAcesso("ConferenciaDocumento", Controller)]
        public ActionResult ImagemOuPdf(int id)
        {
            if (id == 0) return ObterImagemInexistente();

            var anexo = Business.ObterAnexo(id);
            if (anexo?.Arquivo == null) return ObterImagemInexistente();

            var ms = new MemoryStream(anexo.Arquivo);
            if (anexo.EhPdf) return File(ms.ToArray(), "application/pdf");

            var wi = new WebImage(anexo.Arquivo);
            return File(wi.GetBytes(), wi.ImageFormat);
        }

        [PermissaoAcesso("ConferenciaDocumento", Controller)]
        public ActionResult ImagemOuPdfOriginal(int id)
        {
            return PartialView("_Imprimir", new ImpressaoViewModel(Configuracao.EnderecoDaAplicacao, Url.Action("ImprimirImagemOuPdfOriginal", new { id })));
        }

        [PermissaoAcesso("ConferenciaDocumento", Controller)]
        public ActionResult ImprimirImagemOuPdfOriginal(int id)
        {
            var anexo = Business.ObterAnexo(id);

            if (!UsuarioEstaLogado || id == 0 || anexo?.Arquivo == null)
                return ObterImagemInexistente();

            if (anexo.EhPdf)
            {
                var ms = new MemoryStream(anexo.Arquivo);
                return File(ms.ToArray(), "application/pdf");
            }

            var wi = new WebImage(anexo.Arquivo);
            return File(wi.GetBytes(), wi.ImageFormat);
        }

        [PermissaoAcesso("Reenviar", Controller)]
        public ActionResult ImagemMiniatura(int id)
        {
            var anexo = Business.ObterAnexo(id);
            if (anexo?.Arquivo == null) return ObterImagemInexistente();

            var ms = new WebImage(anexo.Miniatura ?? anexo.Arquivo);
            return File(ms.GetBytes(), ms.ImageFormat);
        }

        [PermissaoAcesso("ConferenciaDocumento", Controller)]
        public ActionResult Anexo(int solicitacaoID, string acao, int situacaoID, int? solicitacaoItemID, int? tipoAnexoID)
        {
            SolicitacaoItem si;

            if (solicitacaoItemID.HasValue)
                si = Business.ObterSolicitacaoItem(solicitacaoItemID.Value);
            else
            {
                Business.Obter(solicitacaoID);
                si = Business.Entidade.ItensConferencia.OrderBy(i => i.TipoAnexoValorID).ThenBy(i => i.SolicitacaoItemID).FirstOrDefault();
            }

            var vm = new ConferenciaViewModel();
            if (si != null) vm = MontarAnexoConferencia(acao, si, situacaoID, tipoAnexoID);

            return View("~/Views/Atendimento/Solicitacao/_Anexo.cshtml", vm);
        }

        [PermissaoAcesso("ConferenciaDocumento", Controller)]
        public JsonResult Select2QuerySolicitacao(Select2Query param)
        {
            var retorno = Enumerable.Empty<Select2>();
            if (string.IsNullOrWhiteSpace(param.q)) return Json(retorno, JsonRequestBehavior.AllowGet);

            param.q = param.q.RemoveMascara();
            retorno = Business.ObterTodosConferencia(param.q).ToList().Select(s => new Select2
            {
                id = s.SolicitacaoID,
                text = $"Solicitante: {s.Pessoa.CpfCnpj.FormatarIeCpfCnpj()} - {s.Pessoa.Nome} / N° Protocolo: {s.Protocolo.NumeroProtocolo.FormatarProtocolo()} / Situação: {s.SituacaoValorID.Descricao()}"
            });
            return Json(retorno, JsonRequestBehavior.AllowGet);
        }

        [PermissaoAcesso("ConferenciaDocumento", Controller)]
        public ViewResult VisualizarDadosSolicitante(int id)
        {
            Business.Obter(id);
            if (Business.Entidade != null && Business.Entidade.Pessoa.CpfCnpj.ValidarCPF())
            {
                var pfvm = Mapper.Map<VisualizarPessoaFisicaViewModel>(PessoaFisicaBusiness.Obter(Business.Entidade.Pessoa.CpfCnpj));
                return View("~/Views/Cadastro/Pessoa/PessoaFisica/Visualizar/_Visualizar.cshtml", pfvm);
            }

            var pjvm = Mapper.Map<VisualizarPessoaJuridicaViewModel>(pessoaJuridicaBusiness.Obter(Business.Entidade.PessoaID));
            return View("~/Views/Cadastro/Pessoa/PessoaJuridica/Visualizar/_Visualizar.cshtml", pjvm);
        }

        [PermissaoAcesso("ConferenciaDocumento", Controller)]
        public ActionResult CarregarModalConferenciaAnexo(ConferenciaViewModel vm)
        {
            return View("~/Views/Atendimento/Solicitacao/_ModalSalvarConferencia.cshtml", vm);
        }

        [HttpPost, PermissaoAcesso("ConferenciaDocumento", Controller)]
        public ActionResult SalvarConferenciaAnexo(ConferenciaViewModel vm)
        {
            Business.UsuarioLogado = UsuarioLogado;
            Business.SolicitacaoItem = Mapper.Map<SolicitacaoItem>(vm);
            Business.SalvarConferenciaAnexo();

            if (!Business.EhValido) return AlertErro(Business.ObterMensagens());

            var si = Business.ObterSolicitacaoItem(vm.SolicitacaoItemID);
            if (si != null) vm = MontarAnexoConferencia("m", si, vm.SituacaoID ?? 0, vm.TipoAnexoID);

            EmiteMensagem(Business.ObterMensagens());
            return View("~/Views/Atendimento/Solicitacao/_Anexo.cshtml", vm);
        }

        [PermissaoAcesso("ConferenciaDocumento", Controller)]
        public JsonResult ObterAnexosConferenciaSolicitacao(int id, int situacaoID)
        {
            var retorno = Enumerable.Empty<Select2>();
            Business.Obter(id);
            if (!Business.EhValido) return Json(retorno, JsonRequestBehavior.AllowGet);

            if (situacaoID != 0)
                retorno = Business.Entidade.ItensConferencia.Where(ic => ic.SituacaoValorID == (ESituacao)situacaoID).Select(ic => ic.TipoAnexoValorID).Distinct().AsEnumerable().Select(s => new Select2
                {
                    id = (int)s,
                    text = s.Descricao()
                });
            else
                retorno = Business.Entidade.ItensConferencia.Select(ic => ic.TipoAnexoValorID).Distinct().AsEnumerable().Select(s => new Select2
                {
                    id = (int)s,
                    text = s.Descricao()
                });

            return Json(retorno, JsonRequestBehavior.AllowGet);
        }

        [PermissaoAcesso("ConferenciaDocumento", Controller)]
        public ViewResult ObterCabecalhoSolicitacao(int id)
        {
            Business.Obter(id);
            return View("~/Views/Atendimento/MontagemProcesso/Inserir/_CabecalhoSolicitacao.cshtml", Business.Entidade);
        }

        /// <summary>
        /// Método para numerar os anexos por ordem do campo SolicitacaoItemID
        /// </summary>
        /// <param name="itens"></param>
        private void NumerarAnexos(ref List<ConferenciaViewModel> itens)
        {
            for (var i = 0; i < itens.Count; i++)
            {
                var si = Mapper.Map<ConferenciaViewModel>(itens.ToList()[i]);
                si.NumeroAnexo = i + 1;
                si.QtdAnexos = itens.Count;
            }
        }
        private void CarregarConferenciaResumo()
        {
            foreach (var item in Business.Entidade.ItensConferencia)
                item.AnexoValido = item.SituacaoValorID == ESituacao.DOCUMENTO_CONFIRMADO;

            CarregarAnexos(Business.Entidade);
        }
        private RedirectToRouteResult RedirectSolicitacao()
        {
            return Business.Entidade?.Pessoa == null ?
                RedirectToAction("Index", "Home") :
                RedirectToAction("Index", Business.Entidade.Pessoa.CpfCnpj.Length == 11 ? "SolicitacaoPF" : "SolicitacaoPJ");
        }
        private ConferenciaViewModel MontarAnexoConferencia(string acao, SolicitacaoItem si, int situacaoID, int? tipoAnexoID)
        {
            var itens = situacaoID != 0
                ? si.Solicitacao.ItensConferencia.Where(ic => ic.SituacaoValorID == (ESituacao)situacaoID).OrderBy(i => i.TipoAnexoValorID).ThenBy(i => i.SolicitacaoItemID).Select(Mapper.Map<ConferenciaViewModel>).ToList()
                : si.Solicitacao.ItensConferencia.OrderBy(i => i.TipoAnexoValorID).ThenBy(i => i.SolicitacaoItemID).Select(Mapper.Map<ConferenciaViewModel>).ToList();

            itens = itens.Where(i => !tipoAnexoID.HasValue || i.TipoAnexoValorID == (ETipoAnexoServico)tipoAnexoID).ToList();
            NumerarAnexos(ref itens);

            ConferenciaViewModel vm = null;
            if (!itens.Any()) return vm;

            vm = itens.FirstOrDefault(i => i.SolicitacaoItemID == si.SolicitacaoItemID) ?? itens.First();
            var numPrimeira = itens.Select(i => i.NumeroAnexo).First();
            var numUltima = itens.Select(i => i.NumeroAnexo).Last();

            if (acao == "n" && vm.NumeroAnexo < numUltima)
                vm = itens.First(i => i.NumeroAnexo == vm.NumeroAnexo + 1);
            else if (acao == "p" && numPrimeira < vm.NumeroAnexo)
                vm = itens.First(i => i.NumeroAnexo == vm.NumeroAnexo - 1);
            else if (string.IsNullOrWhiteSpace(acao))
                vm = itens.First(i => i.NumeroAnexo == 1);

            si = Business.ObterSolicitacaoItem(vm.SolicitacaoItemID);
            vm.Valida = si.SituacaoValorID == ESituacao.DOCUMENTO_CONFIRMADO;
            vm.SolicitacaoItem = si;
            vm.Primeira = itens.First().SolicitacaoItemID == vm.SolicitacaoItemID;
            vm.Ultima = itens.Last().SolicitacaoItemID == vm.SolicitacaoItemID;

            CarregarSumarioAnexos(si.Solicitacao);
            vm.SumarioAnexo = si.SumarioAnexo;
            return vm;
        }
    }
}