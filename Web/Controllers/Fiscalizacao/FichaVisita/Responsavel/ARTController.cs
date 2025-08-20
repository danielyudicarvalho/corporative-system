namespace MVC.Controllers.Fiscalizacao.FichaVisita
{
    using Application.ViewModel.Fiscalizacao.FichaVisita;
    using Architecture;
    using AutoMapper;
    using Business.Logic.Galera;
    using Domain.Logic.ConstantTypes.Cadastro;
    using Domain.Logic.Entities.Art;
    using Domain.Logic.Entities.Fiscalizacao.FichaVisita;
    using System.Linq;
    using System.Web.Mvc;

    public partial class FichaVisitaController
    {
        [PermissaoAcesso("Inserir", _controller)]
        public ActionResult PesquisarModalART(int fichaVisitaID)
        {
            return PartialView("~/Views/Fiscalizacao/FichaVisita/Responsavel/_ModalPesquisarART.cshtml", new PesquisarModalArtViewModel { FichaVisitaID = fichaVisitaID, MunicipiosMS = _municipioBusiness.ObterPorUF(EUF.MS.ToString()).ToList() });
        }

        [HttpPost, PermissaoAcesso("Inserir", _controller)]
        public ActionResult PesquisarModalART(PesquisarModalArtViewModel viewModel)
        {
            if (!viewModel.FiltroPesquisaArt.HasValue) return new ErrorResult("Informe o filtro de pesquisa.");

            if (viewModel.FiltroPesquisaArt == EFiltroPesquisaART.eCrea)
            {
                viewModel = _consultaArtFiscalizacaoApp.ConsultarPaginacaoModal(viewModel, UsuarioLogado);
                return PartialView("~/Views/Fiscalizacao/FichaVisita/Responsavel/_ModalPesquisarARTeCreaResultado.cshtml", viewModel);
            }

            var artGaleraBusiness = new ConsultaArtGaleraFiscalizacaoBusiness { Entidade = Mapper.Map<ConsultaArtFiscalizacao>(viewModel), PaginaAtual = viewModel.PaginaAtual };
            artGaleraBusiness.ConsultarPaginacaoModal();
            viewModel.QtdItens = artGaleraBusiness.QtdtItens;
            viewModel.QtdPaginas = artGaleraBusiness.QtdPaginas;
            viewModel.ARTs = artGaleraBusiness.Arts.ToList();
            return PartialView("~/Views/Fiscalizacao/FichaVisita/Responsavel/_ModalPesquisarARTGaleraResultado.cshtml", viewModel);
        }

        [PermissaoAcesso("Inserir", _controller)]
        public ActionResult AdicionarARTeCrea(int fichaVisitaID, int artID)
        {
            if (!UsuarioEstaLogado) return new ErrorResult("Sessão expirou! Efetue o login novamente!");

            _responsavelFichaVisitaBusiness.UsuarioLogado = UsuarioLogado;
            _responsavelFichaVisitaBusiness.AdicionarARTeCrea(fichaVisitaID, artID);

            if (!_responsavelFichaVisitaBusiness.EhValido) return AlertErro(_responsavelFichaVisitaBusiness.ObterMensagens());

            EmiteMensagem(_responsavelFichaVisitaBusiness.ObterMensagens());
            var viewModel = CarregaResponsavelViewModel(fichaVisitaID);

            if (viewModel.Responsaveis.Count > 1) return PartialView("~/Views/Fiscalizacao/FichaVisita/Responsavel/_Responsaveis.cshtml", viewModel);

            return PartialView("~/Views/Fiscalizacao/FichaVisita/Responsavel/_Responsavel.cshtml", viewModel);
        }

        [PermissaoAcesso("Inserir", _controller)]
        public ActionResult AdicionarARTGalera(int fichaVisitaID, int artID)
        {
            if (!UsuarioEstaLogado) return new ErrorResult("Sessão expirou! Efetue o login novamente!");

            _responsavelFichaVisitaBusiness.UsuarioLogado = UsuarioLogado;
            _responsavelFichaVisitaBusiness.AdicionarARTGalera(fichaVisitaID, artID);

            if (!_responsavelFichaVisitaBusiness.EhValido) return AlertErro(_responsavelFichaVisitaBusiness.ObterMensagens());

            EmiteMensagem(_responsavelFichaVisitaBusiness.ObterMensagens());
            var viewModel = CarregaResponsavelViewModel(fichaVisitaID);

            if (viewModel.Responsaveis.Count > 1) return PartialView("~/Views/Fiscalizacao/FichaVisita/Responsavel/_Responsaveis.cshtml", viewModel);

            return PartialView("~/Views/Fiscalizacao/FichaVisita/Responsavel/_Responsavel.cshtml", viewModel);
        }

        [PermissaoAcesso("Inserir", _controller)]
        public ActionResult CarregarModalArtAtividade(int id)
        {
            var atividadeResponsavelFichaVisita = _atividadeResponsavelFichaVisitaBusiness.Obter(id);
            var viewModel = new PesquisarModalArtViewModel();

            switch (atividadeResponsavelFichaVisita.ResponsavelFichaVisita.TipoResponsavelValorID)
            {
                case Domain.Logic.ConstantTypes.Fiscalizacao.ETipoResponsavelFiscalizacao.PROFISSIONAL:
                    viewModel = new PesquisarModalArtViewModel
                    {
                        AtividadeResponsavelFichaVisitaID = id,
                        CpfProfissional = atividadeResponsavelFichaVisita.ResponsavelFichaVisita.CpfCnpj,
                        NomeProfissional = atividadeResponsavelFichaVisita.ResponsavelFichaVisita.Nome,
                        NumeroRegistroVisto = atividadeResponsavelFichaVisita.ResponsavelFichaVisita.NumeroRegistro ?? atividadeResponsavelFichaVisita.ResponsavelFichaVisita.NumeroVisto,
                        MunicipiosMS = _municipioBusiness.ObterPorUF(EUF.MS.ToString()).ToList()
                    };
                    break;

                case Domain.Logic.ConstantTypes.Fiscalizacao.ETipoResponsavelFiscalizacao.EMPRESA:
                    viewModel = new PesquisarModalArtViewModel
                    {
                        AtividadeResponsavelFichaVisitaID = id,
                        CnpjEmpresaContratada = atividadeResponsavelFichaVisita.ResponsavelFichaVisita.CpfCnpj,
                        NomeEmpresaContratada = atividadeResponsavelFichaVisita.ResponsavelFichaVisita.Nome,
                        MunicipiosMS = _municipioBusiness.ObterPorUF(EUF.MS.ToString()).ToList()
                    };
                    break;
            }

            return View("~/Views/Fiscalizacao/FichaVisita/Responsavel/_ModalArtAtividade.cshtml", viewModel);
        }

        [PermissaoAcesso("Inserir", _controller)]
        public ActionResult CarregarModalRrtAtividade(int id)
        {
            return View("~/Views/Fiscalizacao/FichaVisita/Responsavel/_ModalRrtAtividade.cshtml", new ArtRrtAtividadeResponsavelViewModel { AtividadeResponsavelFichaVisitaID = id });
        }

        [HttpPost, PermissaoAcesso("Inserir", _controller)]
        public ActionResult IncluirArtRrtAtividade(ArtRrtAtividadeResponsavelViewModel viewModel)
        {
            _atividadeResponsavelFichaVisitaBusiness.UsuarioLogado = UsuarioLogado;
            _atividadeResponsavelFichaVisitaBusiness.InserirArtRrt(viewModel.AtividadeResponsavelFichaVisitaID, viewModel.NumerosArtRrt);

            if (!_atividadeResponsavelFichaVisitaBusiness.EhValido) return AlertErro(_atividadeResponsavelFichaVisitaBusiness.ObterMensagens());

            return View("~/Views/Fiscalizacao/FichaVisita/Responsavel/_ArtsRrtsAtividade.cshtml", _atividadeResponsavelFichaVisitaBusiness.Entidade);
        }

        [PermissaoAcesso("Inserir", _controller)]
        public ActionResult CarregarModalExcluirArtRrtAtividade(int id)
        {
            return View("~/Views/Fiscalizacao/FichaVisita/Responsavel/_ModalExcluirArtRrtAtividade.cshtml", MontarVisualizarExcluirArtsRrtsAtividade(_atividadeResponsavelFichaVisitaBusiness.Obter(id)));
        }

        [HttpPost, PermissaoAcesso("Inserir", _controller)]
        public ActionResult ExcluirArtRrtAtividade(ArtRrtAtividadeResponsavelViewModel vm)
        {
            _atividadeResponsavelFichaVisitaBusiness.UsuarioLogado = UsuarioLogado;
            _atividadeResponsavelFichaVisitaBusiness.ExcluirArtRrt(vm.AtividadeResponsavelFichaVisitaID, vm.ArtRrtAtividadesResponsavelFichaVisitaID);

            if (!_atividadeResponsavelFichaVisitaBusiness.EhValido) return AlertErro(_atividadeResponsavelFichaVisitaBusiness.ObterMensagens());

            EmiteMensagem(_atividadeResponsavelFichaVisitaBusiness.ObterMensagens());
            return View("~/Views/Fiscalizacao/FichaVisita/Responsavel/_ArtsRrtsAtividade.cshtml", _atividadeResponsavelFichaVisitaBusiness.Entidade);
        }

        [PermissaoAcesso("Inserir", _controller)]
        public ActionResult CarregarModalVisualizarArtRrtAtividade(int id)
        {
            return View("~/Views/Fiscalizacao/FichaVisita/Responsavel/_ModalVisualizarArtRrtAtividade.cshtml", MontarVisualizarExcluirArtsRrtsAtividade(_atividadeResponsavelFichaVisitaBusiness.Obter(id)));
        }

        [HttpPost, PermissaoAcesso("Inserir", _controller)]
        public ActionResult PesquisarModalARTAtividade(PesquisarModalArtViewModel viewModel)
        {
            viewModel.ArtsExcecao = _atividadeResponsavelFichaVisitaBusiness.Obter(viewModel.AtividadeResponsavelFichaVisitaID).ArtsRrtsAtividadeResponsavelFichaVisita.Select(x => x.NumeroArtRrt).ToList();
            viewModel = viewModel.FiltroPesquisaArt == EFiltroPesquisaART.eCrea ? _consultaArtFiscalizacaoApp.ConsultarPaginacaoModal(viewModel, UsuarioLogado) : _consultaArtFiscalizacaoApp.ConsultarPaginacaoModalArtGaleraAtividade(viewModel);
            if (!viewModel.EhValido) return AlertErro(viewModel.ObterMensagens());

            return PartialView("~/Views/Fiscalizacao/FichaVisita/Responsavel/_ModalArtAtividadeResultado.cshtml", viewModel);
        }

        private AtividadeResponsavelFichaVisita MontarVisualizarExcluirArtsRrtsAtividade(AtividadeResponsavelFichaVisita model)
        {
            foreach (var art in model.ArtsRrtsAtividadeResponsavelFichaVisita)
            {
                if (art.ArtID.HasValue || model.ResponsavelFichaVisita.EhArquiteto) continue;

                var artGalera = model.ResponsavelFichaVisita.CpfCnpj.Length == 11 ? _artGaleraBusiness.ObterPorNumero(art.NumeroArtRrt, model.ResponsavelFichaVisita.CpfCnpj) : _artGaleraBusiness.ObterPorNumeroCnpjContratada(art.NumeroArtRrt, model.ResponsavelFichaVisita.CpfCnpj);
                if (artGalera == null) continue;

                art.Art = artGalera.CopiarArt();
                if (art.Art != null) art.Art.ArtID = 0;
            }

            return model;
        }
    }
}