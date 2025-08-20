namespace MVC.Controllers.Fiscalizacao.FichaVisita
{
    using Application.ViewModel.Cadastro.Componentes;
    using Application.ViewModel.Fiscalizacao.FichaVisita.Responsavel;
    using Architecture;
    using AutoMapper;
    using Domain.Logic.Entities.Fiscalizacao;
    using MVC.Controllers.Cadastro.Componentes;
    using System.Web.Mvc;

    public partial class FichaVisitaController
    {

        [PermissaoAcesso("Inserir", _controller)]
        public ActionResult SalvarEnderecoResponsavel(EnderecoResponsavelFichaViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            if (!_business.PodeEditar(viewModel.FichaVisitaID))
            {
                EmiteMensagem(_business.ObterMensagens());
                return RedirectToAction("Index");
            }

            _responsavelFichaVisitaBusiness.UsuarioLogado = UsuarioLogado;
            _responsavelFichaVisitaBusiness.SalvarEndereco(viewModel.ResponsavelFichaVisitaID, Mapper.Map<EnderecoFiscalizacao>(viewModel));

            if (!_responsavelFichaVisitaBusiness.EhValido) return AlertErro(_responsavelFichaVisitaBusiness.ObterMensagens());

            EmiteMensagem(_responsavelFichaVisitaBusiness.ObterMensagens());
            var viewModelResponsavel = CarregaResponsavelViewModel(viewModel.FichaVisitaID);

            if (viewModelResponsavel.Responsaveis.Count > 1) return PartialView("~/Views/Fiscalizacao/FichaVisita/Responsavel/_Responsaveis.cshtml", viewModelResponsavel);

            return PartialView("~/Views/Fiscalizacao/FichaVisita/Responsavel/_Responsavel.cshtml", viewModelResponsavel);
        }


        [PermissaoAcesso("Inserir", _controller)]
        public PartialViewResult ObterEnderecoResponsavel(EnderecoResponsavelFichaViewModel vm)
        {
            var endereco = Mapper.Map<EnderecoResponsavelFichaViewModel>(new EnderecoController().ObterEnderecoViewModel(vm.Cep));
            endereco.Coordenada = new CoordenadaViewModel();
            endereco.FichaVisitaID = vm.FichaVisitaID;
            endereco.ResponsavelFichaVisitaID = vm.ResponsavelFichaVisitaID;
            endereco.EhCaixaPostal = vm.EhCaixaPostal;

            return PartialView("~/Views/Fiscalizacao/FichaVisita/Responsavel/Endereco/_Endereco.cshtml", endereco);
        }

        [PermissaoAcesso("Inserir", _controller)]
        public ActionResult CarregarModalEnderecoResponsavel(int id, int fichaID)
        {
            var viewModel = new EnderecoResponsavelFichaViewModel();
            _responsavelFichaVisitaBusiness.UsuarioLogado = UsuarioLogado;
            var responsavel = _responsavelFichaVisitaBusiness.Obter(id);

            if (responsavel == null) return new ErrorResult("Responsável não encontrado!");

            if (responsavel.Endereco != null) viewModel = Mapper.Map<EnderecoResponsavelFichaViewModel>(responsavel.Endereco);

            viewModel.FichaVisitaID = fichaID;
            viewModel.ResponsavelFichaVisitaID = id;

            return PartialView("~/Views/Fiscalizacao/FichaVisita/Responsavel/Endereco/_ModalEndereco.cshtml", viewModel);
        }
    }
}