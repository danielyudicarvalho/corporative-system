namespace MVC.Controllers.Art.Emissao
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
    using Application.ViewModel.Art.ObraServico;
    using Application.ViewModel.Cadastro.Componentes;
    using Architecture;
    using AutoMapper;
    using Cadastro.Componentes;
    using Commons.Util;
    using Domain.Logic.ConstantTypes.Cadastro;
    using Domain.Logic.Entities;
    using Domain.Logic.Interfaces.Infra.Architecture;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Web.Mvc;

    public partial class ArtObraServicoController : ArtController
    {
        private const string controller = "ArtObraServico";
        private readonly IFinalidadeArtApplication _finalidadeArtApp;
        private readonly IPessoaApplication _pessoaApp;
        private string NomeSessionAtividadesComplementarSubstituicao => $"AtividadeComplementarSubstituicaoObraServicoProfissional{UsuarioLogado.PessoaID}";

        public ArtObraServicoController(IValidaAnuidadeEmpresaApplication validaAnuidadeEmpresaApp,
            IValidaAnuidadeProfissionalApplication validaAnuidadeProfissionalApp,
            IArtApplication artApp, IArtSubstituicaoApplication artSubstituicaoApp,
            IConsultaArtApplication consultaArtApp, ITipoObraServicoArtApplication tipoObraServicoArtApp,
            ICubAtividadeTipoObraServicoArtApplication cubAtividadeTipoObraServicoArtApp,
            IEnviarEmail enviarEmail,
            IEmissaoArtApplication emissaoArtApp, IEmpresaSistemaApplication empresaSistemaApp, IFinalidadeArtApplication finalidadeArtApp,
            INivelOperacaoArtApplication nivelOperacaoArtApp, IConsultaAtividadeArtApplication consultaAtividadeArtApp, IUnidadeAtividadeArtApplication unidadeAtividadeArtApp, IContratanteArtApplication contratanteArtApp,
            IMunicipioApplication municipioApp, IPessoaApplication pessoaApp, IProfissionalSistemaApplication profissionalSistemaApp, IEntidadeClasseApplication entidadeClasseApp, IConvenioApplication convenioApp, IConsultaArtSolicitacaoApplication consultaArtSolicitacaoApp)
            : base(validaAnuidadeEmpresaApp, validaAnuidadeProfissionalApp, artApp, artSubstituicaoApp, consultaArtApp, tipoObraServicoArtApp, cubAtividadeTipoObraServicoArtApp, enviarEmail,
                emissaoArtApp, empresaSistemaApp, nivelOperacaoArtApp, consultaAtividadeArtApp, unidadeAtividadeArtApp, contratanteArtApp, municipioApp, profissionalSistemaApp, entidadeClasseApp, convenioApp, consultaArtSolicitacaoApp)
        {
            _finalidadeArtApp = finalidadeArtApp;
            _pessoaApp = pessoaApp;
        }

        private List<EnderecoArtViewModel> Enderecos
        {
            get
            {
                return Session["EnderecosObraServico"] as List<EnderecoArtViewModel> ??
                       new List<EnderecoArtViewModel>();
            }
            set { Session["EnderecosObraServico"] = value; }
        }

        [PermissaoAcesso("Emitir", controller)]
        public ActionResult TipoParticipacaoTecnica(int id)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var viewModel = _emissaoArtApp.ObterParaInformarTipoParticipacaoTecnicaObraServico(id, UsuarioLogado);
            EmiteMensagem(viewModel.ObterMensagens());

            if (!viewModel.EhValido) return RedirectToAction("Index");

            return View("~/Views/Art/Emissao/ObraServico/TipoParticipacaoTecnica.cshtml", viewModel);
        }

        [HttpPost, PermissaoAcesso("Emitir", controller)]
        public ActionResult TipoParticipacaoTecnica(ArtObraServicoTipoParticipacaoTecnicaViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            viewModel = _emissaoArtApp.InformarTipoParticipacaoTecnicaObraServico(viewModel, UsuarioLogado);
            EmiteMensagem(viewModel.ObterMensagens());

            if (viewModel.EhValido) return RedirectToAction("EmpresaContratada", new { id = viewModel.ArtID });

            return View("~/Views/Art/Emissao/ObraServico/TipoParticipacaoTecnica.cshtml", viewModel);
        }

        [PermissaoAcesso("Emitir", controller)]
        public ActionResult EmpresaContratada(int id)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var viewModel = _emissaoArtApp.ObterParaInformarEmpresaContratada(id, UsuarioLogado);
            EmiteMensagem(viewModel.ObterMensagens());
            if (!viewModel.EhValido) return RedirectToAction("Index");

            return View("~/Views/Art/Emissao/ObraServico/EmpresaContratada.cshtml", ConfigurarViewModelEmpresaContratada(viewModel));
        }

        [HttpPost, PermissaoAcesso("Emitir", controller)]
        public ActionResult EmpresaContratada(EmpresaContratadaArtViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            viewModel = _emissaoArtApp.InformarEmpresaContratada(viewModel, UsuarioLogado);
            EmiteMensagem(viewModel.ObterMensagens());

            if (viewModel.EhValido) return RedirectToAction("DadosContratante", new { id = viewModel.ArtID });

            return View("~/Views/Art/Emissao/ObraServico/EmpresaContratada.cshtml", ConfigurarViewModelEmpresaContratada(viewModel));
        }

        [PermissaoAcesso("Emitir", controller)]
        public ActionResult DadosObraServico(int id)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var viewModel = _emissaoArtApp.ObterParaInformarDadosDaObraServico(id, UsuarioLogado);
            EmiteMensagem(viewModel.ObterMensagens());

            if (!viewModel.EhValido) return RedirectToAction("Index");

            Enderecos = viewModel.Enderecos.ToList();
            return View("~/Views/Art/Emissao/ObraServico/DadosObraServico.cshtml", ConfigurarViewModelDadosObraServico(viewModel));
        }

        [HttpPost, PermissaoAcesso("Emitir", controller)]
        public ActionResult DadosObraServico(ArtObraServicoDadosViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            viewModel.Enderecos = Enderecos;
            viewModel = _emissaoArtApp.InformarDadosObraServico(viewModel, UsuarioLogado);
            EmiteMensagem(viewModel.ObterMensagens());

            if (viewModel.EhValido)
            {
                Enderecos = null;
                return RedirectToAction("Atividade", new { id = viewModel.ArtID });
            }

            viewModel.Enderecos = Enderecos;
            return View("~/Views/Art/Emissao/ObraServico/DadosObraServico.cshtml", ConfigurarViewModelDadosObraServico(viewModel));
        }

        [PermissaoAcesso("Emitir", controller)]
        public ActionResult DeclaracaoSubEmpreitada(int id)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var viewModel = _emissaoArtApp.ObterParaInformarDeclaracaoSubEmpreitada(id, UsuarioLogado);
            EmiteMensagem(viewModel.ObterMensagens());

            if (!viewModel.EhValido) return RedirectToAction("Index");

            return View("~/Views/Art/Emissao/ObraServico/DeclaracaoSubEmpreitada.cshtml", viewModel);
        }

        [HttpPost, PermissaoAcesso("Emitir", controller)]
        public ActionResult DeclaracaoSubEmpreitada(ArtObraServicoDeclaracaoSubempreitadaViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            viewModel = _emissaoArtApp.InformarDeclaracaoSubEmpreitada(viewModel, UsuarioLogado);
            EmiteMensagem(viewModel.ObterMensagens());

            if (viewModel.EhValido) return RedirectToAction("ConfirmacaoEmissao", new { id = viewModel.ArtID });

            return View("~/Views/Art/Emissao/ObraServico/DeclaracaoSubEmpreitada.cshtml", viewModel);
        }

        [PermissaoAcesso("Emitir", controller)]
        public JsonResult Select2QueryPessoa(Select2Query param)
        {
            return Json(_pessoaApp.ObterPessoasPorNomeCpfCnpjSelect2(param), JsonRequestBehavior.AllowGet);
        }

        [PermissaoAcesso("Emitir", controller)]
        public JsonResult VerificaEnderecoProfissional(int artID)
        {
            var viewModel = _emissaoArtApp.ObterEnderecoComercialProfissionalOuEmpresaContratada(artID, UsuarioLogado);
            if (viewModel == null)
            {
                viewModel = new EnderecoArtViewModel();
                viewModel.AdicionarQuebraDeRegra("Profissional não possui endereço comercial cadastrado no e-crea!");
            }

            return Json(new { EhValido = viewModel.EhValido, Mensagem = viewModel.ObterMensagensPorExtenso(), Endereco = viewModel }, JsonRequestBehavior.AllowGet);
        }

        [HttpPost, PermissaoAcesso("Emitir", controller)]
        public ViewResult IncluirEnderecoProfissional(EnderecoArtViewModel endereco)
        {
            var enderecosID = Enderecos.Select(e => e.EnderecoArtID ?? 0).ToList();
            enderecosID.ForEach(e => { Enderecos.Remove(Enderecos.First(x => x.EnderecoArtID == e)); });
            var enderecos = Enderecos;
            endereco.EnderecoArtID = new Random().Next();
            endereco.EnderecoEscritorioProfissional = true;
            enderecos.Add(endereco);
            AdicionarMensagem("Endereço adicionado com sucesso!", ETipoMensagem.SUCESSO);
            EmiteMensagem();
            Enderecos = enderecos;
            return View("~/Views/Art/Emissao/ObraServico/_Enderecos.cshtml", Enderecos);
        }

        [PermissaoAcesso("Emitir", controller)]
        public ActionResult ObterEnderecoObraServico(string cep)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var endereco = Mapper.Map<EnderecoArtViewModel>(new EnderecoController().ObterEnderecoViewModel(cep));
            endereco.Coordenada = new CoordenadaViewModel();
            return PartialView("~/Views/Art/Emissao/ObraServico/_Endereco.cshtml", endereco);
        }

        [PermissaoAcesso("Emitir", controller)]
        public ActionResult CopiarEnderecoContratante(int artID)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var endereco = _emissaoArtApp.ObterEConfigurarEnderecoArtContratante(artID,UsuarioLogado);
            endereco.Coordenada = new CoordenadaViewModel();

            return PartialView("~/Views/Art/Emissao/ObraServico/_Endereco.cshtml", endereco);
        }

        [PermissaoAcesso("Emitir", controller)]
        public JsonResult CopiarDadosContratante(int artID)
        {
            var contratante = _contratanteArtApp.ObterContratantePorArt(artID);
            return Json(contratante != null ? new { cpfCnpj = contratante.CpfCnpjContratante, nome = contratante.NomeContratante, tipoProprietarioID = contratante.TipoContratanteValorID } : new object(), JsonRequestBehavior.AllowGet);
        }

        [PermissaoAcesso("Emitir", controller)]
        public ActionResult ObterEnderecoObraServicoInternacional(EPais pais)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var viewModel = new EnderecoArtViewModel { PaisID = pais };
            return PartialView("~/Views/Art/Emissao/ObraServico/_Endereco.cshtml", viewModel);
        }

        [HttpPost, PermissaoAcesso("Emitir", controller)]
        public ActionResult SalvarEndereco(EnderecoArtViewModel endereco)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            endereco = _emissaoArtApp.ValidarEnderecoArt(endereco);
            if (!endereco.EhValido) return AlertErro(endereco.ObterMensagens());

            var enderecosID = Enderecos.Where(e => e.EnderecoEscritorioProfissional).Select(e => e.EnderecoArtID ?? 0).ToList();
            enderecosID.ForEach(e => { Enderecos.Remove(Enderecos.First(x => x.EnderecoArtID == e)); });
            endereco.Cep = endereco.Cep.RemoveMascara();
            endereco.EnderecoArtID = new Random().Next();

            if (endereco.MunicipioID.HasValue)
            {
                var municipio = _municipioApp.ObterPorID(endereco.MunicipioID.Value);
                endereco.MunicipioNome = municipio.Nome;
                endereco.Cidade = municipio.Nome;
                endereco.UnidadeFederativaNome = ((EUF)municipio.UnidadeFederativaID).Descricao();
                endereco.Estado = endereco.UnidadeFederativaNome;
            }
            else
            {
                endereco.MunicipioNome = endereco.Cidade;
                endereco.UnidadeFederativaNome = endereco.Estado;
            }

            var viewModel = new ArtObraServicoDadosViewModel { Enderecos = Enderecos };
            viewModel.AdicionarEndereco(endereco);
            if (!viewModel.EhValido) return AlertErro(viewModel.ObterMensagens());

            EmiteMensagem(viewModel.ObterMensagens());
            Enderecos = viewModel.Enderecos;
            return PartialView("~/Views/Art/Emissao/ObraServico/_Enderecos.cshtml", viewModel.Enderecos);
        }

        [HttpPost, PermissaoAcesso("Emitir", controller)]
        public ActionResult RemoverEndereco(int enderecoArtID)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var viewModel = new ArtObraServicoDadosViewModel { Enderecos = Enderecos };
            viewModel.RemoverEndereco(enderecoArtID);
            EmiteMensagem(viewModel.ObterMensagens());
            return PartialView("~/Views/Art/Emissao/ObraServico/_Enderecos.cshtml", viewModel.Enderecos);
        }

        private ArtObraServicoDadosViewModel ConfigurarViewModelDadosObraServico(ArtObraServicoDadosViewModel viewModel)
        {
            if (viewModel.AtividadeRealizadaEscritorioProfissional && viewModel.Enderecos.Any()) viewModel.Enderecos.First().EnderecoEscritorioProfissional = true;

            MontaDropMunicipio(viewModel);
            viewModel.Finalidades = _finalidadeArtApp.ObterFinalidadesAtivasSelectList();
            return viewModel;
        }
    }
}