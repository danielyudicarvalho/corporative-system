namespace MVC.Controllers.Reuniao.Convocacao
{
    using Application.Interfaces.Modules.Anuidade.Profissional;
    using Application.Interfaces.Modules.Cadastro.Estrutura;
    using Application.Interfaces.Modules.Cadastro.PessoaFisica;
    using Application.Interfaces.Modules.Cadastro.PessoaFisica.ProfissionalSistema;
    using Application.Interfaces.Modules.Reuniao.Convocacao;
    using Application.Interfaces.Modules.Reuniao.Convocacao.Convocado;
    using Application.ViewModel.Reuniao.Convocacao;
    using Application.ViewModel.Reuniao.Convocacao.Convocado;
    using Application.ViewModel.Reuniao.Pauta.Visualizar;
    using Architecture;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.Administracao;
    using Domain.Logic.Entities.Reuniao.Convocacao;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Web.Mvc;

    public partial class ReuniaoConvocacaoController : BaseController
    {
        private const string _controller = "ReuniaoConvocacao";
        private readonly IReuniaoConvocacaoApplication _convocacaoApp;
        private readonly IReuniaoConvocadoApplication _convocadoApp;
        private readonly IPessoaFisicaApplication _pessoaFisicaApp;
        private readonly IConselheiroProfissionalSistemaApplication _conselheiroProfissionalSistemaApp;
        private readonly IValidaAnuidadeProfissionalApplication _validaAnuidadeProfissionalApp;
        private readonly IEstruturaBasicaApplication _estruturaBasicaApp;

        public ReuniaoConvocacaoController(IReuniaoConvocacaoApplication convocacaoApp, IReuniaoConvocadoApplication convocadoApp, IPessoaFisicaApplication pessoaFisicaApp,
            IConselheiroProfissionalSistemaApplication conselheiroProfissionalSistemaApp, IValidaAnuidadeProfissionalApplication validaAnuidadeProfissionalApp, IEstruturaBasicaApplication estruturaBasicaApp)
        {
            _convocacaoApp = convocacaoApp;
            _convocadoApp = convocadoApp;
            _pessoaFisicaApp = pessoaFisicaApp;
            _conselheiroProfissionalSistemaApp = conselheiroProfissionalSistemaApp;
            _validaAnuidadeProfissionalApp = validaAnuidadeProfissionalApp;
            _estruturaBasicaApp = estruturaBasicaApp;
        }

        [PermissaoAcesso("AdicionarConvocado", _controller)]
        public ActionResult AdicionarConvocadoNaConvocacaoGerada(int id, int reuniaoPautaID)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var viewModel = _convocacaoApp.ObterParaAdicionarConvocado(id);
            if (!viewModel.EhValido)
            {
                EmiteMensagem(_convocacaoApp.Entidade.ObterMensagens());
                return RedirectToAction("Visualizar", "ReuniaoPauta", new { id = reuniaoPautaID });
            }

            return View("~/Views/Reuniao/Pauta/Visualizar/Convocacao/AdicionarConvocado.cshtml", ConfigurarViewModelAdicionarConvocadoNaConvocacaoGerada(_convocacaoApp.Entidade, viewModel));
        }

        [HttpPost, PermissaoAcesso("AdicionarConvocado", _controller)]
        public ActionResult AdicionarConvocadoNaConvocacaoGerada(AdicionarConvocadoConvocacaoGeradaViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            _convocacaoApp.AdicionarConvocado(viewModel, UsuarioLogado);
            EmiteMensagem(_convocacaoApp.Entidade.ObterMensagens());

            if (_convocacaoApp.Entidade.EhValido) return RedirectToAction("Visualizar", "ReuniaoPauta", new { id = _convocacaoApp.Entidade.ReuniaoPautaID });

            return View("~/Views/Reuniao/Pauta/Visualizar/Convocacao/AdicionarConvocado.cshtml", ConfigurarViewModelAdicionarConvocadoNaConvocacaoGerada(_convocacaoApp.Entidade, viewModel));
        }

        [HttpPost, PermissaoAcesso("CancelarConvocado", _controller)]
        public ActionResult CancelarConvocado(int reuniaoConvocacaoID, Guid id)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var viewModelVisualizarPauta = _convocacaoApp.CancelarConvocado(reuniaoConvocacaoID, id, UsuarioLogado);
            EmiteMensagem(viewModelVisualizarPauta.ObterMensagens());
            return PartialView("~/Views/Reuniao/Pauta/Visualizar/_Visualizar.cshtml", ConfigurarViewModelVisualizarPauta(viewModelVisualizarPauta));
        }

        [HttpPost, PermissaoAcesso("EnviarConvocacao", _controller)]
        public ActionResult EnviarConvocacao(int reuniaoConvocacaoID)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var viewModelVisualizarPauta = _convocacaoApp.Enviar(reuniaoConvocacaoID, WebConfig.EnderecoDaAplicacao, UsuarioLogado);
            EmiteMensagem(viewModelVisualizarPauta.ObterMensagens());
            return PartialView("~/Views/Reuniao/Pauta/Visualizar/_Visualizar.cshtml", ConfigurarViewModelVisualizarPauta(viewModelVisualizarPauta));
        }

        [PermissaoAcesso("ReenviarConvocacao", _controller)]
        public ActionResult CarregarModalReenviarConvocacao(int reuniaoConvocacaoID, Guid id)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var viewModel = _convocacaoApp.ObterConvocadoParaReenviarConvocacao(reuniaoConvocacaoID, id, UsuarioLogado);

            if (!viewModel.EhValido) return AlertErro(viewModel.ObterMensagens());

            return PartialView("~/Views/Reuniao/Pauta/Visualizar/Convocacao/_ModalReenviarConvocacao.cshtml", viewModel);
        }

        [HttpPost, PermissaoAcesso("ReenviarConvocacao", _controller)]
        public ActionResult ReenviarConvocacao(ReenviarConvocacaoConvocadoViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var viewModelVisualizarPauta = _convocacaoApp.Reenviar(viewModel, WebConfig.EnderecoDaAplicacao, UsuarioLogado);

            if (!viewModelVisualizarPauta.EhValido) return AlertErro(viewModelVisualizarPauta.ObterMensagens());

            EmiteMensagem(viewModelVisualizarPauta.ObterMensagens());
            return PartialView("~/Views/Reuniao/Pauta/Visualizar/_Visualizar.cshtml", ConfigurarViewModelVisualizarPauta(viewModelVisualizarPauta));
        }

        [HttpPost, PermissaoAcesso("SolicitarConvocacaoSuplente", _controller)]
        public ActionResult SolicitarConvocacaoSuplente(int reuniaoConvocacaoID, Guid id)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var viewModelVisualizarPauta = _convocacaoApp.SolicitarConvocacaoSuplente(reuniaoConvocacaoID, id, WebConfig.EnderecoDaAplicacao, UsuarioLogado);

            if (!viewModelVisualizarPauta.EhValido) return AlertErro(viewModelVisualizarPauta.ObterMensagens());

            EmiteMensagem(viewModelVisualizarPauta.ObterMensagens());
            return PartialView("~/Views/Reuniao/Pauta/Visualizar/_Visualizar.cshtml", ConfigurarViewModelVisualizarPauta(viewModelVisualizarPauta));
        }

        private VisualizarReuniaoPautaViewModel ConfigurarViewModelVisualizarPauta(VisualizarReuniaoPautaViewModel viewModel)
        {
            viewModel.PermissoesPagina = ObtemLinkPermitidoNaPagina("ReuniaoPauta");
            viewModel.PermissoesPagina.AddRange(ObtemLinkPermitidoNaPagina("ReuniaoConvocado"));
            viewModel.PermissoesPagina.AddRange(ObtemLinkPermitidoNaPagina(_controller));
            return viewModel;
        }
        private AdicionarConvocadoConvocacaoGeradaViewModel ConfigurarViewModelAdicionarConvocadoNaConvocacaoGerada(ReuniaoConvocacao convocacao, AdicionarConvocadoConvocacaoGeradaViewModel viewModel)
        {
            if (new[] { EFinalidadeReuniao.Plenária, EFinalidadeReuniao.Diretoria }.Contains(viewModel.FinalidadeValorID) && viewModel.Presidente != null)
                viewModel.Presidente.IntegranteEstaEmDiaComAnuidade = _validaAnuidadeProfissionalApp.Validar(viewModel.Presidente.PessoaID).EhValido;

            if (new[] { EFinalidadeReuniao.Plenária, EFinalidadeReuniao.Câmara_especializada }.Contains(viewModel.FinalidadeValorID))
            {
                var conselheiros = new List<AdicionarConvocadoConselheiroViewModel>(viewModel.Conselheiros);
                viewModel.Conselheiros = _conselheiroProfissionalSistemaApp.ObterConselheirosParaConvocacao(viewModel.FinalidadeValorID == EFinalidadeReuniao.Plenária ? (int)EAreaInstancia.Plenário : viewModel.AreaID);
                viewModel.Conselheiros = viewModel.Conselheiros.Where(c => !convocacao.ConvocadosAtivos.Any(con => con.PessoaFisicaID == (c.ConselheiroSuplenteProfissionalSistemaID ?? c.ConselheiroProfissionalSistemaID))).ToList();

                foreach (var conselheiro in viewModel.Conselheiros)
                {
                    conselheiro.ConselheiroEstaEmDiaComAnuidade = _validaAnuidadeProfissionalApp.Validar(conselheiro.ConselheiroProfissionalSistemaID).EhValido;

                    if (!conselheiro.ConselheiroSuplenteProfissionalSistemaID.HasValue) continue;

                    conselheiro.ConselheiroSuplenteEstaEmDiaComAnuidade = _validaAnuidadeProfissionalApp.Validar(conselheiro.ConselheiroSuplenteProfissionalSistemaID.Value).EhValido;
                }
            }

            if (new[] { EFinalidadeReuniao.Diretoria, EFinalidadeReuniao.Comissão }.Contains(viewModel.FinalidadeValorID))
            {
                viewModel.Integrantes = _estruturaBasicaApp.ObterPessoasAreasParaConvocacao(viewModel.FinalidadeValorID == EFinalidadeReuniao.Diretoria ? (int)EArea.DIRETORIA : viewModel.AreaID);
                viewModel.Integrantes = viewModel.Integrantes.Where(i => !convocacao.ConvocadosAtivos.Any(con => con.PessoaFisicaID == i.PessoaID)).ToList();
            }

            return viewModel;
        }
    }
}