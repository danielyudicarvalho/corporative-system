namespace MVC.Controllers.Fiscalizacao.FichaVisita
{
    using Application.ViewModel.Fiscalizacao.FichaVisita;
    using Architecture;
    using AutoMapper;
    using Domain.Logic.Entities.Fiscalizacao.FichaVisita;
    using System.Linq;
    using System.Web.Mvc;

    public partial class FichaVisitaController
    {
        [PermissaoAcesso("Inserir", _controller)]
        public ActionResult SalvarAtividade(int responsavelFichaVisitaID, int atividadeResponsavelFichaVisitaID)
        {
            var responsavel = _responsavelFichaVisitaBusiness.Obter(responsavelFichaVisitaID);
            if (responsavel == null) return new ErrorResult("Sessão expirou! Efetue o login novamente!");

            var viewModel = new AtividadeResponsavelViewModel
            {
                TipoResponsavelFichaVisitaID = responsavel.TipoResponsavelValorID,
                CpfCnpj = responsavel.CpfCnpj,
                Nome = responsavel.Nome,
                FichaVisitaID = responsavel.FichaVisitaID,
                ResponsavelFichaVisitaID = responsavel.ResponsavelFichaVisitaID
            };

            viewModel = atividadeResponsavelFichaVisitaID != 0 ? Mapper.Map(_atividadeResponsavelFichaVisitaBusiness.Obter(atividadeResponsavelFichaVisitaID), viewModel) : viewModel;
            viewModel.Areas = _areaBusiness.ObterCamarasAtivas();
            viewModel.UnidadesMedidas = _unidadeAtividadeArtApp.ObterUnidadesAtivas().Select(u => new SelectListItem { Text = u.Descricao, Value = u.UnidadeAtividadeArtID.ToString() }).ToList();
            viewModel.AtividadesFiscalizadas = _atividadeFiscalizadaBusiness.ObterAtividadesAtivas().OrderBy(x => x.Descricao).Select(x => new SelectListItem { Text = x.Descricao, Value = x.AtividadeFiscalizadaID.ToString() }).ToList();
            viewModel.FasesExecucao = _faseExecucaoFiscalizacaoBusiness.ObterFasesExecucaoAtivas().ToList();
            return PartialView("~/Views/Fiscalizacao/FichaVisita/Responsavel/_ModalAtividade.cshtml", viewModel);
        }

        [HttpPost, PermissaoAcesso("Inserir", _controller)]
        public ActionResult SalvarAtividade(AtividadeResponsavelViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return new ErrorResult("Sessão expirou! Efetue o login novamente!");

            _atividadeResponsavelFichaVisitaBusiness.UsuarioLogado = UsuarioLogado;
            _atividadeResponsavelFichaVisitaBusiness.Entidade = Mapper.Map<AtividadeResponsavelFichaVisita>(viewModel);
            _atividadeResponsavelFichaVisitaBusiness.Salvar();
            if (!_atividadeResponsavelFichaVisitaBusiness.EhValido) return AlertErro(_atividadeResponsavelFichaVisitaBusiness.ObterMensagens());

            EmiteMensagem(_atividadeResponsavelFichaVisitaBusiness.ObterMensagens());
            var viewModelResponsavel = CarregaResponsavelViewModel(viewModel.FichaVisitaID);
            if (viewModelResponsavel.Responsaveis.Count > 1) return PartialView("~/Views/Fiscalizacao/FichaVisita/Responsavel/_Responsaveis.cshtml", viewModelResponsavel);

            return PartialView("~/Views/Fiscalizacao/FichaVisita/Responsavel/_Responsavel.cshtml", viewModelResponsavel);
        }

        [PermissaoAcesso("Inserir", _controller)]
        public ActionResult ExcluirAtividade(int fichaVisitaID, int atividadeResponsavelFichaVisitaID)
        {
            if (!UsuarioEstaLogado) return new ErrorResult("Sessão expirou! Efetue o login novamente!");

            _atividadeResponsavelFichaVisitaBusiness.Excluir(fichaVisitaID, atividadeResponsavelFichaVisitaID);
            if (!_atividadeResponsavelFichaVisitaBusiness.EhValido) return AlertErro(_atividadeResponsavelFichaVisitaBusiness.ObterMensagens());

            EmiteMensagem(_atividadeResponsavelFichaVisitaBusiness.ObterMensagens());
            var viewModel = CarregaResponsavelViewModel(fichaVisitaID);
            if (viewModel.Responsaveis.Count > 1) return PartialView("~/Views/Fiscalizacao/FichaVisita/Responsavel/_Responsaveis.cshtml", viewModel);

            return PartialView("~/Views/Fiscalizacao/FichaVisita/Responsavel/_Responsavel.cshtml", viewModel);
        }
    }
}