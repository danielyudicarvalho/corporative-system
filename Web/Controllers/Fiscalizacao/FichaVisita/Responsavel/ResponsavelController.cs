namespace MVC.Controllers.Fiscalizacao.FichaVisita
{
    using Application.ViewModel.Fiscalizacao.FichaVisita;
    using Architecture;
    using AutoMapper;
    using Commons.Util;
    using Domain.Logic.Entities.Cadastro.PJ.Empresa;
    using Domain.Logic.Entities.Fiscalizacao.FichaVisita;
    using System.Collections.Generic;
    using System.Linq;
    using System.Web.Mvc;

    public partial class FichaVisitaController
    {
        private ResponsavelViewModel CarregaResponsavelViewModel(int fichaVisitaID)
        {
            var viewModel = new ResponsavelViewModel() { FichaVisitaID = fichaVisitaID };
            var fichaVisita = _business.Obter(fichaVisitaID);
            viewModel.Responsaveis = fichaVisita.Responsaveis.ToList();

            foreach (var item in viewModel.Responsaveis.Where(x => x.PessoaID.HasValue && x.Pessoa == null))
                item.Pessoa = _pessoaBusiness.Obter(item.PessoaID ?? 0);

            viewModel.FichaVisitaID = fichaVisitaID;
            return viewModel;
        }

        [PermissaoAcesso("Inserir", _controller)]
        public ActionResult Responsavel(int id)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            if (!_business.PodeEditar(id))
            {
                EmiteMensagem(_business.ObterMensagens());
                return RedirectToAction("Index");
            }

            var viewModel = CarregaResponsavelViewModel(id);
            return View("~/Views/Fiscalizacao/FichaVisita/Responsavel/Responsavel.cshtml", viewModel);
        }

        [PermissaoAcesso("Inserir", _controller)]
        public ActionResult SalvarResponsavel(int fichaVisitaID, int responsavelFichaVisitaID)
        {
            if (fichaVisitaID == 0) return new ErrorResult("Informe a Ficha de Visita!");

            var viewModel = new NovoResponsavelViewModel() { FichaVisitaID = fichaVisitaID };
            if (responsavelFichaVisitaID != 0)
            {
                var fichaVisita = _business.Obter(fichaVisitaID);
                if (fichaVisita == null) return new ErrorResult("Erro ao carregar a Ficha de Visita!");

                var responsavel = fichaVisita.Responsaveis.FirstOrDefault(x => x.ResponsavelFichaVisitaID == responsavelFichaVisitaID);
                if (responsavel == null) return new ErrorResult("Erro ao carregar o Responsável!");

                viewModel = Mapper.Map<NovoResponsavelViewModel>(responsavel);
            }

            return PartialView("~/Views/Fiscalizacao/FichaVisita/Responsavel/_ModalResponsavel.cshtml", viewModel);
        }

        [HttpPost, PermissaoAcesso("Inserir", _controller)]
        public ActionResult SalvarResponsavel(NovoResponsavelViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return new ErrorResult("Sessão expirou! Efetue o login novamente!");

            _responsavelFichaVisitaBusiness.UsuarioLogado = UsuarioLogado;
            _responsavelFichaVisitaBusiness.Entidade = Mapper.Map<ResponsavelFichaVisita>(viewModel);
            _responsavelFichaVisitaBusiness.UsuarioLogado = UsuarioLogado;
            _responsavelFichaVisitaBusiness.SalvarNovoResponsavel();

            if (!_responsavelFichaVisitaBusiness.EhValido) return AlertErro(_responsavelFichaVisitaBusiness.ObterMensagens());

            EmiteMensagem(_responsavelFichaVisitaBusiness.ObterMensagens());
            var viewModelResponsavel = CarregaResponsavelViewModel(viewModel.FichaVisitaID);
            if (viewModelResponsavel.Responsaveis.Count > 1) return PartialView("~/Views/Fiscalizacao/FichaVisita/Responsavel/_Responsaveis.cshtml", viewModelResponsavel);

            return PartialView("~/Views/Fiscalizacao/FichaVisita/Responsavel/_Responsavel.cshtml", viewModelResponsavel);
        }

        [PermissaoAcesso("Inserir", _controller)]
        public ActionResult ExcluirResponsavel(int fichaVisitaID, int responsavelFichaVisitaID)
        {
            _responsavelFichaVisitaBusiness.Excluir(fichaVisitaID, responsavelFichaVisitaID);

            if (!_responsavelFichaVisitaBusiness.EhValido) return AlertErro(_responsavelFichaVisitaBusiness.ObterMensagens());

            EmiteMensagem(_responsavelFichaVisitaBusiness.ObterMensagens());
            var viewModel = CarregaResponsavelViewModel(fichaVisitaID);

            if (viewModel.Responsaveis.Count > 1) return PartialView("~/Views/Fiscalizacao/FichaVisita/Responsavel/_Responsaveis.cshtml", viewModel);

            return PartialView("~/Views/Fiscalizacao/FichaVisita/Responsavel/_Responsavel.cshtml", viewModel);
        }

        [PermissaoAcesso("Inserir", _controller)]
        public ActionResult PesquisarModalProfissionalSistema(int fichaVisitaID)
        {
            return PartialView("~/Views/Fiscalizacao/FichaVisita/Responsavel/_ModalPesquisarProfissional.cshtml", new PesquisarModalProfissionalSistemaViewModel { FichaVisitaID = fichaVisitaID });
        }

        [HttpPost, PermissaoAcesso("Inserir", _controller)]
        public ActionResult PesquisarModalProfissionalSistema(PesquisarModalProfissionalSistemaViewModel viewModel)
        {
            viewModel.UsuarioLogado = UsuarioLogado;
            _consultaProfissionalSistemaApp.ConsultarPaginacaoModal(viewModel, UsuarioLogado);
            viewModel.PermissoesPagina = ObtemLinkPermitidoNaPagina(_controller);
            return PartialView("~/Views/Fiscalizacao/FichaVisita/Responsavel/_ModalPesquisarProfissionalResultado.cshtml", viewModel);
        }

        [PermissaoAcesso("Inserir", _controller)]
        public ActionResult PesquisarModalEmpresaSistema(int fichaVisitaID)
        {
            return PartialView("~/Views/Fiscalizacao/FichaVisita/Responsavel/_ModalPesquisarEmpresa.cshtml", new PesquisarModalEmpresaSistemaViewModel { FichaVisitaID = fichaVisitaID });
        }

        [HttpPost, PermissaoAcesso("Inserir", _controller)]
        public ActionResult PesquisarModalEmpresaSistema(PesquisarModalEmpresaSistemaViewModel viewModel)
        {
            _empresaSistemaBusiness.Entidade = new EmpresaSistema { CpfCnpj = viewModel.CpfCnpj, Nome = viewModel.Nome, RazaoSocial =  viewModel.Nome, NumeroRegistro = viewModel.NumeroRegistroVisto };
            _empresaSistemaBusiness.PaginaAtual = viewModel.PaginaAtual;
            _empresaSistemaBusiness.ConsultarPaginacaoModal();
            viewModel.QtdItens = _empresaSistemaBusiness.QtdtItens;
            viewModel.QtdPaginas = _empresaSistemaBusiness.QtdPaginas;
            viewModel.Empresas = _empresaSistemaBusiness.Empresas;
            return PartialView("~/Views/Fiscalizacao/FichaVisita/Responsavel/_ModalPesquisarEmpresaResultado.cshtml", viewModel);
        }

        [PermissaoAcesso("Inserir", _controller)]
        public ActionResult AdicionarResponsavelSistema(int fichaVisitaID, int pessoaID)
        {
            if (!UsuarioEstaLogado) return AlertErro(new List<Mensagem>() { new Mensagem("Sessão expirou! Efetue o login novamente!", ETipoMensagem.ERRO) });

            _responsavelFichaVisitaBusiness.UsuarioLogado = UsuarioLogado;
            _responsavelFichaVisitaBusiness.AdicionarResponsavelSistema(fichaVisitaID, pessoaID);

            if (!_responsavelFichaVisitaBusiness.EhValido) return AlertErro(_responsavelFichaVisitaBusiness.ObterMensagens());

            EmiteMensagem(_responsavelFichaVisitaBusiness.ObterMensagens());
            var viewModel = CarregaResponsavelViewModel(fichaVisitaID);

            if (viewModel.Responsaveis.Count > 1) return PartialView("~/Views/Fiscalizacao/FichaVisita/Responsavel/_Responsaveis.cshtml", viewModel);

            return PartialView("~/Views/Fiscalizacao/FichaVisita/Responsavel/_Responsavel.cshtml", viewModel);
        }

        [PermissaoAcesso("Inserir", _controller)]
        public ActionResult AdicionarContratanteComoResponsavel(int fichaVisitaID)
        {
            _responsavelFichaVisitaBusiness.UsuarioLogado = UsuarioLogado;
            _responsavelFichaVisitaBusiness.AdicionarContratanteComoResponsavel(fichaVisitaID);

            if (!_responsavelFichaVisitaBusiness.EhValido) return AlertErro(_responsavelFichaVisitaBusiness.ObterMensagens());

            EmiteMensagem(_responsavelFichaVisitaBusiness.ObterMensagens());
            var viewModel = CarregaResponsavelViewModel(fichaVisitaID);

            if (viewModel.Responsaveis.Count > 1) return PartialView("~/Views/Fiscalizacao/FichaVisita/Responsavel/_Responsaveis.cshtml", viewModel);

            return PartialView("~/Views/Fiscalizacao/FichaVisita/Responsavel/_Responsavel.cshtml", viewModel);
        }

        [PermissaoAcesso("Inserir", _controller)]
        public ActionResult CarregarModalObservacaoEndereco(int id)
        {
            var responsavel = _responsavelFichaVisitaBusiness.Obter(id);
            return View("~/Views/Fiscalizacao/FichaVisita/Responsavel/_ModalObservacaoEndereco.cshtml", new ResponsavelFichaVisitaViewModel { Responsavel = responsavel, ObservacaoEndereco = responsavel.ObservacaoEndereco });
        }

        [HttpPost, PermissaoAcesso("Inserir", _controller)]
        public ActionResult SalvarObservacaoEndereco(ResponsavelFichaVisitaViewModel viewModel)
        {
            _responsavelFichaVisitaBusiness.UsuarioLogado = UsuarioLogado;
            _responsavelFichaVisitaBusiness.SalvarObservacaoEndereco(viewModel.ResponsavelFichaVisitaID, viewModel.ObservacaoEndereco);

            if (!_responsavelFichaVisitaBusiness.EhValido) return AlertErro(_responsavelFichaVisitaBusiness.ObterMensagens());

            return View("~/Views/Fiscalizacao/FichaVisita/Responsavel/_InformacaoResponsavel.cshtml", _responsavelFichaVisitaBusiness.Entidade);
        }
    }
}