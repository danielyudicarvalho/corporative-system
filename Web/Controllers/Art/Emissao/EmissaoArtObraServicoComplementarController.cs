namespace MVC.Controllers.Art.Emissao
{
    using Application.ViewModel.Art;
    using Application.ViewModel.Art.Emissao.AtividadeTecnica;
    using Application.ViewModel.Art.ObraServico;
    using Architecture;
    using AutoMapper;
    using Domain.Logic.ConstantTypes;
    using System.Collections.Generic;
    using System.Linq;
    using System.Web.Mvc;

    public partial class ArtObraServicoController
    {
        [PermissaoAcesso("Complementar", controller)]
        public ActionResult Complementar(int id)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var viewModel = _emissaoArtApp.ObterParaComplementar(id, UsuarioLogado);
            EmiteMensagem(viewModel.ObterMensagens());

            if (!viewModel.EhValido) return RedirectToAction("Index");

            ConfigurarAtividadeTecnicaViewModel(viewModel.NovaAtividadeTecnicaArt);
            return View("~/Views/Art/Emissao/ObraServico/Complementar.cshtml", viewModel);
        }

        [HttpPost, PermissaoAcesso("Complementar", controller)]
        public ActionResult Complementar(ArtObraServicoComplementarSubstituicaoViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var lista = Session[NomeSessionAtividadesComplementarSubstituicao] as List<AtividadeTecnicaArtViewModel> ?? new List<AtividadeTecnicaArtViewModel>();
            viewModel.NovaAtividadeTecnicaArt.AtividadesTecnicas = lista;
            viewModel = _emissaoArtApp.Complementar(viewModel.ArtID, viewModel, UsuarioLogado);

            EmiteMensagem(viewModel.ObterMensagens());

            if (viewModel.EhValido) return RedirectToAction("ImpressaoDocumentacao", new { id = viewModel.ArtID });

            ConfigurarAtividadeTecnicaViewModel(viewModel.NovaAtividadeTecnicaArt);
            viewModel.CabecalhoArt = Mapper.Map<CabecalhoArtViewModel>(profissionalSistemaApp.ObterConvertendoEmViewModel(UsuarioLogado.PessoaID));
            return View("~/Views/Art/Emissao/ObraServico/Complementar.cshtml", viewModel);
        }

        [PermissaoAcesso("Substituir", "Art")]
        public ActionResult SubstituirComplementar(int id)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            Session.Remove(NomeSessionAtividadesComplementarSubstituicao);
            var viewModel = _emissaoArtApp.ObterParaSubstituirArtComplementar(id, UsuarioLogado);
            EmiteMensagem(viewModel.ObterMensagens());

            if (!viewModel.EhValido) return RedirectToAction("Index");

            ConfigurarAtividadeTecnicaViewModel(viewModel.NovaAtividadeTecnicaArt);
            return View("~/Views/Art/Emissao/ObraServico/Substituir.cshtml", viewModel);
        }

        [HttpPost, PermissaoAcesso("Substituir", "Art")]
        public ActionResult SubstituirComplementar(ArtObraServicoComplementarSubstituicaoViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            viewModel.NovaAtividadeTecnicaArt.AtividadesTecnicas = Session[NomeSessionAtividadesComplementarSubstituicao] as List<AtividadeTecnicaArtViewModel> ?? new List<AtividadeTecnicaArtViewModel>();
            viewModel = _emissaoArtApp.SubstituirArtComplementar(viewModel, UsuarioLogado);
            EmiteMensagem(viewModel.ObterMensagens());

            if (viewModel.EhValido)
            {
                Session.Remove(NomeSessionAtividadesComplementarSubstituicao);

                if (_emissaoArtApp.Entidade.SituacaoValorID != ESituacaoART.ATIVA && _emissaoArtApp.Entidade.PossuiArtSubstituicao)
                    return RedirectToAction("Visualizar", "ArtSubstituicao", new { id = _emissaoArtApp.Entidade.ArtID });

                return RedirectToAction("Index");
            }

            ConfigurarAtividadeTecnicaViewModel(viewModel.NovaAtividadeTecnicaArt);
            viewModel.CabecalhoArt = Mapper.Map<CabecalhoArtViewModel>(profissionalSistemaApp.ObterConvertendoEmViewModel(UsuarioLogado.PessoaID));
            return View("~/Views/Art/Emissao/ObraServico/Substituir.cshtml", viewModel);
        }

        [HttpPost, PermissaoAcesso("Complementar", controller)]
        public ActionResult InserirAtividadeComplementarSubstituicao(NovaAtividadeTecnicaArtViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var lista = Session[NomeSessionAtividadesComplementarSubstituicao] as List<AtividadeTecnicaArtViewModel> ?? new List<AtividadeTecnicaArtViewModel>();
            var viewModelAtividade = _emissaoArtApp.ValidarAtividadeComplementar(viewModel);

            if (viewModelAtividade.EhValido)
            {
                viewModelAtividade.AtividadeTecnicaArtID = lista.Any() ? lista.Max(a => a.AtividadeTecnicaArtID) + 1 : 1;
                lista.Add(viewModelAtividade);
            }
            else
                EmiteMensagem(viewModelAtividade.ObterMensagens());

            Session.Add(NomeSessionAtividadesComplementarSubstituicao, lista);
            viewModel.AtividadesTecnicas = lista;
            return PartialView("~/Views/Art/Emissao/ObraServico/_AtividadesComplementarSubstituicao.cshtml", viewModel);
        }

        [HttpPost, PermissaoAcesso("Complementar", controller)]
        public ActionResult RemoverAtividadeComplementarSubstituicao(int id)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var lista = Session[NomeSessionAtividadesComplementarSubstituicao] as List<AtividadeTecnicaArtViewModel> ?? new List<AtividadeTecnicaArtViewModel>();
            if (lista.Any()) lista.Remove(lista.FirstOrDefault(at => at.AtividadeTecnicaArtID == id));

            Session.Add(NomeSessionAtividadesComplementarSubstituicao, lista);
            return PartialView("~/Views/Art/Emissao/ObraServico/_AtividadesComplementarSubstituicao.cshtml", new NovaAtividadeTecnicaArtViewModel { AtividadesTecnicas = lista });
        }
    }
}