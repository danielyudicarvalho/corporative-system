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
    using Application.ViewModel.Art.CargoFuncao;
    using Architecture;
    using AutoMapper;
    using Cadastro.Componentes;
    using Commons.Log;
    using Commons.Util;
    using Domain.Logic.ConstantTypes.Cadastro;
    using Domain.Logic.Interfaces.Infra.Architecture;
    using System;
    using System.Web.Mvc;

    public class ArtCargoFuncaoController : ArtController
    {
        private const string controller = "ArtCargoFuncao";
        private readonly IUnidadeAdministrativaApplication unidadeAdministrativaApp;


        public ArtCargoFuncaoController(IValidaAnuidadeEmpresaApplication validaAnuidadeEmpresaApp, IValidaAnuidadeProfissionalApplication validaAnuidadeProfissionalApp,
            IArtApplication artApp, IArtSubstituicaoApplication artSubstituicaoApp, IConsultaArtApplication consultaArtApp, ITipoObraServicoArtApplication tipoObraServicoArtApp,
            ICubAtividadeTipoObraServicoArtApplication cubAtividadeTipoObraServicoArtApp, IEnviarEmail enviarEmail, IEmissaoArtApplication emissaoArtApp,
            IEmpresaSistemaApplication empresaSistemaApp, INivelOperacaoArtApplication nivelOperacaoArtApp, IConsultaAtividadeArtApplication consultaAtividadeArtApp, IUnidadeAtividadeArtApplication unidadeAtividadeArtApp,
            IUnidadeAdministrativaApplication unidadeAdministrativaApp, IMunicipioApplication municipioApp, IContratanteArtApplication contratanteArtApp, IProfissionalSistemaApplication profissionalSistemaApplication, 
            IEntidadeClasseApplication entidadeClasseApp, IConvenioApplication convenioApp, IConsultaArtSolicitacaoApplication consultaArtSolicitacaoApp)
            : base(validaAnuidadeEmpresaApp, validaAnuidadeProfissionalApp, artApp, artSubstituicaoApp, consultaArtApp, tipoObraServicoArtApp, cubAtividadeTipoObraServicoArtApp, enviarEmail,
                emissaoArtApp, empresaSistemaApp, nivelOperacaoArtApp, consultaAtividadeArtApp, unidadeAtividadeArtApp, contratanteArtApp
                , municipioApp,profissionalSistemaApplication,entidadeClasseApp, convenioApp, consultaArtSolicitacaoApp)
        {
            this.unidadeAdministrativaApp = unidadeAdministrativaApp;
        }

        [PermissaoAcesso("Emitir", controller)]
        public ActionResult ObterUnidadesAdministrativasPorTipoAdministracao(int tipoAdministracaoValorID)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            try
            {
                var unidades = unidadeAdministrativaApp.ObterPorTipoAdministracao(tipoAdministracaoValorID);
                return Json(unidades, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                AdicionarMensagem("Não foi possível carregar as Unidades Administrativas!", ETipoMensagem.ERRO);
                new NLogLogger().Error(ex);
            }

            return RedirectToAction("AcessoNegado", "Autenticacao");
        }

        [PermissaoAcesso("Emitir", controller)]
        public ActionResult EmitirVinculoContratual(int id)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var viewModel = _emissaoArtApp.ObterParaInformarVinculoContratualCargoFuncao(id, UsuarioLogado);
            EmiteMensagem(viewModel.ObterMensagens());

            if (!viewModel.EhValido) return RedirectToAction("Index");

            return View("~/Views/Art/Emissao/CargoFuncao/EmitirVinculoContratual.cshtml", MontaVinculoContratual(viewModel));
        }

        [HttpPost, PermissaoAcesso("Emitir", controller)]
        public ActionResult EmitirVinculoContratual(VinculoContratualViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            viewModel = _emissaoArtApp.InformarVinculoContratualCargoFuncao(viewModel, UsuarioLogado);
            EmiteMensagem(viewModel.ObterMensagens());

            if (viewModel.EhValido) return RedirectToAction("Atividade", new { id = viewModel.ArtID });

            return View("~/Views/Art/Emissao/CargoFuncao/EmitirVinculoContratual.cshtml", MontaVinculoContratual(viewModel));
        }

        [PermissaoAcesso("Emitir", controller)]
        public PartialViewResult CopiarEnderecoContratante(int id)
        {
            try
            {
                var endereco = Mapper.Map<VinculoContratualViewModel>(_emissaoArtApp.ObterEnderecoArtContratante(id));
                endereco.CopiaCep = endereco.Cep.FormatarCep();
                return PartialView("~/Views/Art/Emissao/CargoFuncao/_EnderecoVinculoContratual.cshtml", MontaDropMunicipio(endereco));
            }
            catch (Exception ex)
            {
                new NLogLogger().Error(ex);
                AdicionarMensagem("Erro ao copiar o Endereço do Contratante!", ETipoMensagem.ERRO);
                return PartialView("~/Views/Art/Emissao/CargoFuncao/_EnderecoVinculoContratual.cshtml", new VinculoContratualViewModel());
            }
        }

        [PermissaoAcesso("Emitir", controller)]
        public PartialViewResult ObterEnderecoVinculoContratual(string cep)
        {
            var endereco = Mapper.Map<VinculoContratualViewModel>(new EnderecoController().ObterEnderecoViewModel(cep));
            return PartialView("~/Views/Art/Emissao/CargoFuncao/_EnderecoVinculoContratual.cshtml", endereco);
        }

        private VinculoContratualViewModel MontaDropMunicipio(VinculoContratualViewModel viewModel)
        {
            viewModel.UnidadeFederativaID = viewModel.UnidadeFederativaID ?? EUF.MS;
            viewModel.Municipios = _municipioApp.ObterPorUFSelectListItens(viewModel.UnidadeFederativaID.Value);
            return viewModel;
        }
        private VinculoContratualViewModel MontaVinculoContratual(VinculoContratualViewModel viewModel)
        {
            if (viewModel.TipoAdministracaoValorID.HasValue)
                viewModel.UnidadesAdministrativas = unidadeAdministrativaApp.ObterPorTipoAdministracaoSelectListItem(viewModel.TipoAdministracaoValorID.Value);
            return MontaDropMunicipio(viewModel);
        }
    }
}