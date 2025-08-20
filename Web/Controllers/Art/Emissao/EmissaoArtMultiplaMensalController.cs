namespace MVC.Controllers.Art
{
    using Application.Interfaces.Modules.Anuidade.Empresa;
    using Application.Interfaces.Modules.Anuidade.Profissional;
    using Application.Interfaces.Modules.Art;
    using Application.Interfaces.Modules.Art.ArtSubstituicao;
    using Application.Interfaces.Modules.Art.Atividade;
    using Application.Interfaces.Modules.Art.Cub;
    using Application.Interfaces.Modules.Art.Tos;
    using Application.Interfaces.Modules.Cadastro;
    using Application.Interfaces.Modules.Cadastro.PessoaFisica.ProfissionalSistema;
    using Application.Interfaces.Modules.Cadastro.PessoaJuridica;
    using Application.Interfaces.Modules.Cadastro.PessoaJuridica.EmpresaSistema;
    using Application.ViewModel.Art;
    using Application.ViewModel.Art.Multipla;
    using Architecture;
    using AutoMapper;
    using Cadastro.Componentes;
    using Domain.Logic.ConstantTypes.Art;
    using Domain.Logic.ConstantTypes.Cadastro;
    using Domain.Logic.Interfaces.Infra.Architecture;
    using System.Web.Mvc;
    using Application.ViewModel.Relatorios;

    public class ArtMultiplaMensalController : ArtController
    {
        private const string controller = "ArtMultiplaMensal";
        private readonly IPessoaApplication _pessoaApp;

        public ArtMultiplaMensalController(IValidaAnuidadeEmpresaApplication validaAnuidadeEmpresaApp, IValidaAnuidadeProfissionalApplication validaAnuidadeProfissionalApp,
            IArtApplication artApp, IArtSubstituicaoApplication artSubstituicaoApp, IConsultaArtApplication consultaArtApp, ITipoObraServicoArtApplication tipoObraServicoArtApp,
            ICubAtividadeTipoObraServicoArtApplication cubAtividadeTipoObraServicoArtApp, IEnviarEmail enviarEmail,
            IEmissaoArtApplication emissaoArtApp, IEmpresaSistemaApplication empresaSistemaApp, INivelOperacaoArtApplication nivelOperacaoArtApp,
            IConsultaAtividadeArtApplication consultaAtividadeArtApp, IUnidadeAtividadeArtApplication unidadeAtividadeArtApp, IContratanteArtApplication contratanteArtApp, IMunicipioApplication municipioApp,
            IProfissionalSistemaApplication profissionalSistemaApp, IEntidadeClasseApplication entidadeClasseApp, IConvenioApplication convenioApp, IPessoaApplication pessoaApp, IConsultaArtSolicitacaoApplication consultaArtSolicitacaoApp)
            : base(validaAnuidadeEmpresaApp, validaAnuidadeProfissionalApp, artApp, artSubstituicaoApp, consultaArtApp, tipoObraServicoArtApp, cubAtividadeTipoObraServicoArtApp,
                 enviarEmail, emissaoArtApp, empresaSistemaApp, nivelOperacaoArtApp, consultaAtividadeArtApp, unidadeAtividadeArtApp, contratanteArtApp, municipioApp,
                profissionalSistemaApp, entidadeClasseApp, convenioApp, consultaArtSolicitacaoApp)
        {
            _pessoaApp = pessoaApp;
        }

        [PermissaoAcesso("Emitir", controller)]
        public ActionResult Empresa(int id)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var viewModel = _emissaoArtApp.ObterParaInformarEmpresaContratada(id, UsuarioLogado);
            EmiteMensagem(viewModel.ObterMensagens());

            if (!viewModel.EhValido) return RedirectToAction("Index");

            return View("~/Views/Art/Emissao/MultiplaMensal/Empresa.cshtml", ConfigurarViewModelEmpresaContratada(viewModel));
        }

        [HttpPost, PermissaoAcesso("Emitir", controller)]
        public ActionResult Empresa(EmpresaContratadaArtViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            viewModel = _emissaoArtApp.InformarEmpresaContratada(viewModel, UsuarioLogado);
            EmiteMensagem(viewModel.ObterMensagens());

            if (viewModel.EhValido) return RedirectToAction("Atividade", new { id = viewModel.ArtID });

            return View("~/Views/Art/Emissao/MultiplaMensal/Empresa.cshtml", ConfigurarViewModelEmpresaContratada(viewModel));
        }

        [PermissaoAcesso("Emitir", controller)]
        public ActionResult Contratante(int id)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var viewModel = _emissaoArtApp.ObterParaInformarContratanteMultiplaMensal(id, UsuarioLogado);
            EmiteMensagem(viewModel.ObterMensagens());

            if (!viewModel.EhValido) return RedirectToAction("Index");

            return View("~/Views/Art/Emissao/MultiplaMensal/Contratante.cshtml", viewModel);
        }

        [HttpPost, PermissaoAcesso("Emitir", controller)]
        public ActionResult Contratante(ContratanteArtMultiplaViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            viewModel = _emissaoArtApp.InformarContratanteMultiplaMensal(viewModel.ArtID, UsuarioLogado);
            EmiteMensagem(viewModel.ObterMensagens());

            if (viewModel.EhValido) return RedirectToAction("Quantidade", new { id = viewModel.ArtID });

            return View("~/Views/Art/Emissao/MultiplaMensal/Contratante.cshtml", viewModel);
        }

        [PermissaoAcesso("Emitir", controller)]
        public ActionResult InserirContratante(ContratanteArtMultiplaViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            viewModel = _emissaoArtApp.AdicionarOuEditarContratanteMultiplaMensal(viewModel, UsuarioLogado);
            if (!viewModel.EhValido) return AlertErro(viewModel.ObterMensagens());

            EmiteMensagem(viewModel.ObterMensagens());
            return PartialView("~/Views/Art/Emissao/MultiplaMensal/_Contratantes.cshtml", viewModel);
        }

        [PermissaoAcesso("Emitir", controller)]
        public ActionResult RemoverContratante(int artID, int contratanteArtID)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var viewModel = _emissaoArtApp.RemoverContratanteMultiplaMensal(artID, contratanteArtID, UsuarioLogado);
            EmiteMensagem(viewModel.ObterMensagens());
            return PartialView("~/Views/Art/Emissao/MultiplaMensal/_Contratantes.cshtml", viewModel);
        }

        [PermissaoAcesso("Emitir", controller)]
        public ActionResult EditarContratante(int artID, int contratanteArtID)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var viewModel = _emissaoArtApp.ObterContratanteMultiplaMensalParaEditar(artID, contratanteArtID, UsuarioLogado);
            if (!viewModel.EhValido) return AlertErro(viewModel.ObterMensagens());

            return PartialView("~/Views/Art/Emissao/MultiplaMensal/_ContratanteModal.cshtml", viewModel);
        }

        [HttpGet, PermissaoAcesso("Emitir", controller)]
        public JsonResult ExisteContratante(string cpfCnpj)
        {
            return Json(_contratanteArtApp.ExisteContratantePorProfissional(cpfCnpj, UsuarioLogado), JsonRequestBehavior.AllowGet);
        }

        [HttpPost, PermissaoAcesso("Emitir", controller)]
        public ActionResult PesquisarEnderecoContratante(string cpfCnpj)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var viewModel = _contratanteArtApp.ObterUltimoContratantePorProfissional(cpfCnpj, UsuarioLogado);
            viewModel.TipoArtValorID = ETipoArt.MULTIPLA_MENSAL;
            return PartialView("~/Views/Art/Emissao/MultiplaMensal/_EnderecoNacional.cshtml", viewModel);
        }

        [PermissaoAcesso("Emitir", controller)]
        public ActionResult NovoContratante(int artId)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            return PartialView("~/Views/Art/Emissao/MultiplaMensal/_ContratanteModal.cshtml", new ContratanteArtMultiplaViewModel { ArtID = artId });
        }

        [PermissaoAcesso("Emitir", controller)]
        public ActionResult EnderecoInternacional(EPais paisID)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var viewModel = new ContratanteArtMultiplaViewModel { Endereco = new EnderecoArtMultiplaViewModel { PaisID = paisID } };
            return PartialView("~/Views/Art/Emissao/MultiplaMensal/_EnderecoInternacional.cshtml", viewModel);
        }

        [PermissaoAcesso("Emitir", controller)]
        public ActionResult ObterEnderecoNacional(string cep)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var endereco = Mapper.Map<EnderecoArtMultiplaViewModel>(new EnderecoController().ObterEnderecoViewModel(cep));
            return PartialView("~/Views/Art/Emissao/MultiplaMensal/_EnderecoNacional.cshtml", new ContratanteArtMultiplaViewModel { Endereco = endereco });
        }

        [PermissaoAcesso("Emitir", controller)]
        public ActionResult CopiarEndereco(int pessoaID)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            return PartialView("~/Views/Art/Emissao/MultiplaMensal/_EnderecoNacional.cshtml", new ContratanteArtMultiplaViewModel { Endereco = _emissaoArtApp.ObterEnderecoDaPessoaParaNaMultiplaMensal(pessoaID) });
        }

        [PermissaoAcesso("Emitir", controller)]
        public ActionResult Quantidade(int id)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var viewModel = _emissaoArtApp.ObterParaQuantidadeAtividadeMultiplaMensal(id, UsuarioLogado);
            EmiteMensagem(viewModel.ObterMensagens());

            if (!viewModel.EhValido) return RedirectToAction("Index");

            return View("~/Views/Art/Emissao/MultiplaMensal/Quantidade.cshtml", viewModel);
        }

        [HttpPost, PermissaoAcesso("Emitir", controller)]
        public ActionResult Quantidade(QuantidadeArtMultiplaViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            viewModel = _emissaoArtApp.InformarQuantidadeAtividadeMultiplaMensal(viewModel.ArtID, UsuarioLogado);
            EmiteMensagem(viewModel.ObterMensagens());

            if (viewModel.EhValido) return RedirectToAction("DeclaracoesEntidadeClasseLei", new { id = viewModel.ArtID });

            return View("~/Views/Art/Emissao/MultiplaMensal/Quantidade.cshtml", viewModel);
        }

        [PermissaoAcesso("Emitir", controller)]
        public ActionResult AdicionarQuantidade(int artID, int contratanteArtID)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var viewModel = _emissaoArtApp.ObterContratanteMultiplaMensalParaAdicionarQuantidadeAtividade(artID, contratanteArtID, UsuarioLogado);
            if (!viewModel.EhValido) return AlertErro(viewModel.ObterMensagens());

            return PartialView("~/Views/Art/Emissao/MultiplaMensal/_QuantidadeModal.cshtml", viewModel);
        }

        [HttpPost, PermissaoAcesso("Emitir", controller)]
        public ActionResult InserirQuantidade(QuantidadeArtMultiplaViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            viewModel = _emissaoArtApp.AdicionarQuantidadeAtividadeContratanteMultiplaMensal(viewModel, UsuarioLogado);
            if (!viewModel.EhValido) return AlertErro(viewModel.ObterMensagens());

            EmiteMensagem(viewModel.ObterMensagens());
            return PartialView("~/Views/Art/Emissao/MultiplaMensal/_QuantidadesContratantes.cshtml", viewModel);
        }

        [PermissaoAcesso("Imprimir", "Art")]
        public ActionResult ImprimirContratantes(int id)
        {
            return PartialView("_Imprimir", new ImpressaoViewModel(Configuracao.EnderecoDaAplicacao, Url.Action("ImprimirListaContratantes", new { id })));
        }

        [PermissaoAcesso("Imprimir", "Art")]
        public ActionResult ImprimirListaContratantes(int id)
        {
            return new EmitirRelatorio(ArtApp.EmitirRelatorioListaContratantesMultiplaMensal(id));
        }

        [PermissaoAcesso("Emitir", controller)]
        public JsonResult PesquisarPessoa(string cpfCnpj)
        {
            return Json(_pessoaApp.ObterPorCpfCnpj(cpfCnpj)?.Nome ?? string.Empty, JsonRequestBehavior.AllowGet);
        }
    }
}