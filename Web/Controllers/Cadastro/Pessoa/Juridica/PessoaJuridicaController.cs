namespace MVC.Controllers.Cadastro.Pessoa.Juridica
{
    using Application.ViewModel.Cadastro.Pessoa;
    using Application.ViewModel.Cadastro.Pessoa.Juridica.Visualizar;
    using Architecture;
    using AutoMapper;
    using Business.Logic.Autenticacao;
    using Business.Logic.Cadastro;
    using Commons.Util;
    using Domain.Logic.Entities;
    using Domain.Logic.Entities.Cadastro.PJ;
    using Sessao;
    using System.Collections.Generic;
    using System.Linq;
    using System.Web.Mvc;

    public class PessoaJuridicaController : BaseController
    {
        private const string controller = "PessoaJuridica";
        private readonly PessoaJuridicaBusiness business;
        private ConsultaPessoaJuridicaBusiness _consultaBusiness;
        private NaturezaJuridicaBusiness _naturezaJuridicaBusiness;
        private UsuarioBusiness _usuarioBusiness;
        private GrupoAcessoBusiness _grupoAcessoBusiness;

        private GrupoAcessoBusiness grupoAcessoBusiness { get { return _grupoAcessoBusiness ?? (_grupoAcessoBusiness = new GrupoAcessoBusiness()); } }
        private UsuarioBusiness usuarioBusiness { get { return _usuarioBusiness ?? (_usuarioBusiness = new UsuarioBusiness()); } }
        private NaturezaJuridicaBusiness naturezaJuridicaBusiness { get { return _naturezaJuridicaBusiness ?? (_naturezaJuridicaBusiness = new NaturezaJuridicaBusiness()); } }
        private ConsultaPessoaJuridicaBusiness consultaBusiness { get { return _consultaBusiness ?? (_consultaBusiness = new ConsultaPessoaJuridicaBusiness()); } }

        public PessoaJuridicaController()
        {
            business = new PessoaJuridicaBusiness();
        }

        [HttpGet, PermissaoAcesso("Index", controller)]
        public ActionResult Index()
        {
            return View("~/Views/Cadastro/Pessoa/PessoaJuridica/Index.cshtml", new PesquisaPessoaJuridicaViewModel { PermissoesPagina = ObtemLinkPermitidoNaPagina(controller) });
        }

        [HttpPost, PermissaoAcesso("Index", controller)]
        [LogAcesso]
        public ActionResult Index(PesquisaPessoaJuridicaViewModel viewModel, int paginaAtual = 1)
        {
            viewModel.PaginaAtual = paginaAtual;
            Consulta(viewModel);
            return PartialView("~/Views/Cadastro/Pessoa/PessoaJuridica/_ResultadoPesquisa.cshtml", viewModel);
        }

        [PermissaoAcesso("Inserir", controller)]
        public ActionResult Inserir()
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var viewModel = new PessoaJuridicaViewModel
            {
                HabilitaCampoCnpjEdicao = true,
                AtividadesConsulta = new List<AtividadeEconomicaPessoaJuridica>()
            };
            TelefoneSessao.Sessao.Telefones = null;
            return View("~/Views/Cadastro/Pessoa/PessoaJuridica/Inserir/Inserir.cshtml", viewModel);
        }

        [HttpPost, PermissaoAcesso("Inserir", controller)]
        public ActionResult Inserir(PessoaJuridicaViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            if (viewModel.PessoaID == 0)
                viewModel.HabilitaCampoCnpjEdicao = true;

            business.Entidade = Mapper.Map<PessoaJuridica>(viewModel);
            business.Entidade.Telefones = TelefoneSessao.Sessao.Telefones;
            business.UsuarioLogado = UsuarioLogado;
            business.SalvarPasso1();

            if (business.EhValido)
            {
                TelefoneSessao.Sessao.Dispose();
                return RedirectToAction("InserirPasso2", new { id = business.Entidade.PessoaID });
            }

            viewModel.TelefoneViewModel.Telefones = TelefoneSessao.Sessao.Telefones;
            viewModel.AtividadesConsulta = new List<AtividadeEconomicaPessoaJuridica>();
            TelefoneSessao.Sessao.Telefones = TelefoneSessao.Sessao.Telefones;
            EmiteMensagem(business.ObterMensagens());
            return View("~/Views/Cadastro/Pessoa/PessoaJuridica/Inserir/Inserir.cshtml", viewModel);
        }

        [PermissaoAcesso("Inserir", controller)]
        public ActionResult Editar(int id)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var pessoaJuridica = business.Obter(id);
            var viewModel = Mapper.Map<PessoaJuridicaViewModel>(pessoaJuridica);
            viewModel.EhMatriz = Funcoes.EhMatriz(viewModel.CpfCnpj);
            viewModel.HabilitaCampoCnpjEdicao = false;
            viewModel.AtividadesConsulta = new List<AtividadeEconomicaPessoaJuridica>();
            TelefoneSessao.Sessao.Telefones = pessoaJuridica.Telefones.ToList();
            return View("~/Views/Cadastro/Pessoa/PessoaJuridica/Inserir/Inserir.cshtml", viewModel);
        }

        [PermissaoAcesso("Inserir", controller)]
        public ActionResult InserirPasso2(int id)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var pessoaJuridica = business.Obter(id);
            var viewModel = Mapper.Map<PessoaJuridicaPasso2ViewModel>(pessoaJuridica);
            viewModel.ComponenteEmpresaViewModel.Componentes = pessoaJuridica.ComponentesAtivos.ToList();
            viewModel.ComponenteEmpresaViewModel.TipoEmpresaValorID = pessoaJuridica.TipoEmpresaValorID;
            return View("~/Views/Cadastro/Pessoa/PessoaJuridica/Inserir/InserirPasso2.cshtml", viewModel);
        }

        [HttpPost, PermissaoAcesso("Inserir", controller)]
        public ActionResult InserirPasso2(PessoaJuridicaPasso2ViewModel viewModel)
        {
            business.Entidade = Mapper.Map<PessoaJuridica>(viewModel);
            business.UsuarioLogado = UsuarioLogado;
            business.SalvarPasso2();
            EmiteMensagem(business.ObterMensagens());

            if (business.EhValido) return RedirectToAction("Index");

            viewModel.Naturezas = new List<SelectListItem>();
            if (viewModel.NaturezaJuridicaID != 0)
            {
                var n = naturezaJuridicaBusiness.Obter(viewModel.NaturezaJuridicaID);
                viewModel.Naturezas = naturezaJuridicaBusiness.ObterPorgrupoNaturezaJuridicaID(n.GrupoNaturezaValorID).ToList().Select(x => new SelectListItem
                {
                    Text = $"{x.Codigo} - {x.Nome}",
                    Value = x.NaturezaJuridicaID.ToString()
                }).ToList();

            }
            viewModel.ComponenteEmpresaViewModel.Componentes = new ComponenteEmpresaBusiness().ObterComponentesAtivos(viewModel.PessoaID);
            return View("~/Views/Cadastro/Pessoa/PessoaJuridica/Inserir/InserirPasso2.cshtml", viewModel);
        }

        [PermissaoAcesso("Visualizar", controller)]
        [LogAcesso]
        public ActionResult Visualizar(int id)
        {
            var pessoaJuridica = business.ObterParaVisualizar(id,UsuarioLogado);

            if (pessoaJuridica == null) 
            {
                EmiteMensagem(business.ObterMensagens());
                return RedirectToAction("Index", "Home");                
            }

            var vm = Mapper.Map<VisualizarPessoaJuridicaViewModel>(pessoaJuridica);
            vm.PermissoesPagina = ObtemLinkPermitidoNaPagina(controller);
            return View("~/Views/Cadastro/Pessoa/PessoaJuridica/Visualizar/Visualizar.cshtml", vm);
        }

        [PermissaoAcesso("Inserir", controller)]
        public JsonResult ExisteEmpresaMatrizCadastrada(string cnpj)
        {
            return Json(business.ExisteMatrizCadastrada(cnpj) ? new { Existe = "SIM" } : new { Existe = "NÃO" }, JsonRequestBehavior.AllowGet);
        }

        [PermissaoAcesso("DadosEmpresa", controller)]
        public ActionResult DadosEmpresa()
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var grupo = grupoAcessoBusiness.Obter(UsuarioLogado.GrupoAcessoID);
            var pessoaJuridica = business.Obter((int)grupo.PessoaJuridicaID);
            var vm = Mapper.Map<PessoaJuridicaViewModel>(pessoaJuridica);
            vm.HabilitaCampoCnpjEdicao = false;
            vm.AtividadesConsulta = new List<AtividadeEconomicaPessoaJuridica>();

            if (!pessoaJuridica.PodeSerEditadoPeloUsuarioExterno()) return RedirectToAction("Visualizar", new { id = vm.PessoaID });

            TelefoneSessao.Sessao.Telefones = pessoaJuridica.Telefones.ToList();
            return View("~/Views/Cadastro/Pessoa/PessoaJuridica/DadosEmpresa/DadosEmpresa.cshtml", vm);
        }

        [HttpPost, PermissaoAcesso("DadosEmpresa", controller)]
        public ActionResult DadosEmpresa(PessoaJuridicaViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var grupo = grupoAcessoBusiness.Obter(UsuarioLogado.GrupoAcessoID);
            var pessoaJuridica = business.Obter((int)grupo.PessoaJuridicaID);

            if (!pessoaJuridica.PodeSerEditadoPeloUsuarioExterno()) return RedirectToAction("AcessoNegado", "Autenticacao");

            viewModel.HabilitaCampoCnpjEdicao = false;
            business.Entidade = Mapper.Map<PessoaJuridica>(viewModel);
            business.Entidade.Telefones = TelefoneSessao.Sessao.Telefones;
            business.UsuarioLogado = UsuarioLogado;
            business.SalvarPasso1();

            if (business.EhValido)
            {
                TelefoneSessao.Sessao.Dispose();
                return RedirectToAction("DadosEmpresaPasso2");
            }

            viewModel.TelefoneViewModel.Telefones = TelefoneSessao.Sessao.Telefones;
            viewModel.AtividadesConsulta = new List<AtividadeEconomicaPessoaJuridica>();
            TelefoneSessao.Sessao.Telefones = TelefoneSessao.Sessao.Telefones;
            EmiteMensagem(business.ObterMensagens());
            return View("~/Views/Cadastro/Pessoa/PessoaJuridica/DadosEmpresa/DadosEmpresa.cshtml", viewModel);
        }

        [PermissaoAcesso("DadosEmpresa", controller)]
        public ActionResult DadosEmpresaPasso2()
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var pessoaJuridica = business.Obter(UsuarioLogado.PessoaJuridicaID ?? 0);
            if (!pessoaJuridica.PodeSerEditadoPeloUsuarioExterno()) return RedirectToAction("AcessoNegado", "Autenticacao");

            var viewModel = Mapper.Map<PessoaJuridicaPasso2ViewModel>(pessoaJuridica);
            viewModel.ComponenteEmpresaViewModel.Componentes = pessoaJuridica.ComponentesAtivos.ToList();
            return View("~/Views/Cadastro/Pessoa/PessoaJuridica/DadosEmpresa/DadosEmpresaPasso2.cshtml", viewModel);
        }

        [HttpPost, PermissaoAcesso("DadosEmpresa", controller)]
        public ActionResult DadosEmpresaPasso2(PessoaJuridicaPasso2ViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var pessoaJuridica = business.Obter(UsuarioLogado.PessoaJuridicaID ?? 0);

            if (!pessoaJuridica.PodeSerEditadoPeloUsuarioExterno()) return RedirectToAction("AcessoNegado", "Autenticacao");

            business.Entidade = new PessoaJuridica
            {
                PessoaID = pessoaJuridica.PessoaID,
                NaturezaJuridicaID = viewModel.NaturezaJuridicaID,
                ObjetoSocial = viewModel.ObjetoSocial,
                QuantidadeCotas = viewModel.QuantidadeTotalCotas,
                UnidadeFederativaCartorioJuntaID = viewModel.UnidadeFederativaCartorioJuntaID
            };
            business.UsuarioLogado = UsuarioLogado;
            business.SalvarPasso2();
            EmiteMensagem(business.ObterMensagens());
            if (business.EhValido) return RedirectToAction("Index", "Home");

            viewModel.Naturezas = new List<SelectListItem>();
            if (viewModel.NaturezaJuridicaID != 0)
            {
                var n = naturezaJuridicaBusiness.Obter(viewModel.NaturezaJuridicaID);
                viewModel.Naturezas = naturezaJuridicaBusiness.ObterPorgrupoNaturezaJuridicaID(n.GrupoNaturezaValorID).ToList().Select(x => new SelectListItem
                {
                    Text = $"{x.Codigo} - {x.Nome}",
                    Value = x.NaturezaJuridicaID.ToString()
                }).ToList();
            }

            viewModel.ComponenteEmpresaViewModel.Componentes = pessoaJuridica.ComponentesAtivos.ToList();
            return View("~/Views/Cadastro/Pessoa/PessoaJuridica/DadosEmpresa/DadosEmpresaPasso2.cshtml", viewModel);
        }

        [PermissaoAcesso("VincularUsuario", controller)]
        public ActionResult VincularUsuario(int id, string actionRetorno = "Index")
        {
            var pj = business.ObterParaVisualizar(id, UsuarioLogado);

            if(pj == null)
            {
                EmiteMensagem(business.ObterMensagens());
                return RedirectToAction("Index", "Home");                    
            }

            return View("~/Views/Cadastro/Pessoa/PessoaJuridica/VincularUsuario.cshtml", new UsuarioPessoaJuridicaViewModel { PessoaID = id, ActionRetorno = UsuarioLogado.EhFuncionarioDoCrea ? actionRetorno : "Visualizar", PessoaJuridica = pj });
        }

        [HttpPost, PermissaoAcesso("VincularUsuario", controller)]
        public ActionResult VincularUsuario(UsuarioPessoaJuridicaViewModel vm)
        {
            business.UsuarioLogado = UsuarioLogado;
            if (!UsuarioLogado.EhFuncionarioDoCrea)
            {
                if (UsuarioLogado.PessoaJuridicaID != null) vm.PessoaID = UsuarioLogado.PessoaJuridicaID.Value;
            }

            business.Entidade = business.Obter(vm.PessoaID);
            business.VincularUsuarios(vm.Usuarios);
            EmiteMensagem(business.ObterMensagens());

            if (business.EhValido) return vm.ActionRetorno == "Visualizar" ? RedirectToAction("Visualizar", new { id = business.Entidade.PessoaID }) : RedirectToAction("Index");

            vm.PessoaJuridica = business.Entidade;
            vm.ListaUsuarios = usuarioBusiness.ObterSomente(vm.Usuarios).AsEnumerable().Select(u => new SelectListItem { Text = $"{u.PessoaFisica.CpfCnpj.FormatarIeCpfCnpj()} - {u.PessoaFisica.Nome} / E-mail: {u.Email}", Value = u.UsuarioID.ToString(), Selected = true }).ToList();
            vm.ActionRetorno = UsuarioLogado.EhFuncionarioDoCrea ? "Index" : "Visualizar";
            return View("~/Views/Cadastro/Pessoa/PessoaJuridica/VincularUsuario.cshtml", vm);
        }

        [PermissaoAcesso("InativarUsuario", controller)]
        public ActionResult InativarUsuario(int id, int usuarioID)
        {
            business.UsuarioLogado = UsuarioLogado;
            business.Entidade = business.Obter(id);
            business.InativarUsuario(usuarioID);
            EmiteMensagem(business.ObterMensagens());
            return RedirectToAction("Visualizar", new { id = id });
        }

        [PermissaoAcesso("AtivarUsuario", controller)]
        public ActionResult AtivarUsuario(int id, int usuarioID)
        {
            business.UsuarioLogado = UsuarioLogado;
            business.Entidade = business.Obter(id);
            business.AtivarUsuario(usuarioID);
            EmiteMensagem(business.ObterMensagens());
            return RedirectToAction("Visualizar", new { id = id });
        }

        [PermissaoAcesso("VincularUsuario", controller)]
        public JsonResult Select2QueryUsuario(Select2Query param)
        {
            return Json(usuarioBusiness.Select2QueryUsuario(param), JsonRequestBehavior.AllowGet);
        }

        [PermissaoAcesso("ContasBancarias", controller)]
        public ActionResult ContasBancarias(int id)
        {
            return !UsuarioEstaLogado ? RedirectToAction("UsuarioNaoEstaLogado") : RedirectToAction("ContasBancarias", "ContaBancaria", new { id });
        }

        private void Consulta(PesquisaPessoaJuridicaViewModel vm)
        {
            consultaBusiness.PaginaAtual = vm.PaginaAtual;
            consultaBusiness.Entidade = Mapper.Map<PesquisaPessoaJuridicaViewModel, PessoaJuridica>(vm);
            consultaBusiness.ConsultarPaginacao();
            vm.QtdItens = consultaBusiness.QtdtItens;
            vm.QtdPaginas = consultaBusiness.QtdPaginas;
            vm.Pessoas = consultaBusiness.Pessoas;
            vm.PermissoesPagina = ObtemLinkPermitidoNaPagina(controller);
        }
    }
}