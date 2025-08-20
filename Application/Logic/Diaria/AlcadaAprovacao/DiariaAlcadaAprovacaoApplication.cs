namespace Application.Logic.Diaria.AlcadaAprovacao
{
    using System.Web.Mvc;
    using System.Linq;
    using Architecture;
    using global::AutoMapper;
    using System.Collections.Generic;
    using Domain.Logic.ConstantTypes.Diaria;
    using Domain.Logic.Interfaces.Repository.Modules.Diaria;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Entities.Diaria.AlcadaAprovacao;
    using Domain.Logic.Interfaces.Service.Modules.Diaria;
    using Interfaces.Modules.Diaria.AlcadaAprovacao;
    using ViewModel.Diaria.AlcadaAprovacao.EditarInserir;
    using ViewModel.Diaria.AlcadaAprovacao.Visualizar;

    public class DiariaAlcadaAprovacaoApplication : BaseApplication<DiariaAlcadaAprovacao>, IDiariaAlcadaAprovacaoApplication
    {
        private readonly IDiariaAlcadaAprovacaoService _service;
        private readonly IDiariaAlcadaAprovacaoRepository repository;

        public DiariaAlcadaAprovacaoApplication(IDiariaAlcadaAprovacaoService service, IDiariaAlcadaAprovacaoRepository repository)
        {
            _service = service;
            this.repository = repository;
        }

        public EditarInserirDiariaAlcadaAprovacaoViewModel Inserir(EditarInserirDiariaAlcadaAprovacaoViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            Entidade = _service.Inserir(Mapper.Map<DiariaAlcadaAprovacao>(viewModel), usuarioLogado);

            viewModel.EhValido = Entidade.EhValido;
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            return viewModel;
        }

        public EditarInserirDiariaAlcadaAprovacaoViewModel ObterParaEditar(int diariaAlcadaAprovacaoID)
        {
            Entidade = _service.ObterParaEditar(diariaAlcadaAprovacaoID);

            var viewModel = Mapper.Map<EditarInserirDiariaAlcadaAprovacaoViewModel>(Entidade);
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            return viewModel;
        }

        public EditarInserirDiariaAlcadaAprovacaoViewModel Editar(EditarInserirDiariaAlcadaAprovacaoViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            Entidade = _service.Editar(Mapper.Map<DiariaAlcadaAprovacao>(viewModel), usuarioLogado);

            viewModel.EhValido = Entidade.EhValido;
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            return viewModel;
        }

        public VisualizarDiariaAlcadaAprovacaoViewModel ObterParaVisualizar(int diariaAlcadaAprovacaoID)
        {
            Entidade = _service.ObterPorID(diariaAlcadaAprovacaoID);

            var viewModel = Mapper.Map<VisualizarDiariaAlcadaAprovacaoViewModel>(Entidade);
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            return viewModel;
        }

        public VisualizarDiariaAlcadaAprovacaoViewModel Ativar(int diariaAlcadaAprovacaoID, UsuarioLogado usuarioLogado)
        {
            Entidade = _service.Ativar(diariaAlcadaAprovacaoID, usuarioLogado);

            var viewModel = Mapper.Map<VisualizarDiariaAlcadaAprovacaoViewModel>(Entidade);
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            return viewModel;
        }

        public VisualizarDiariaAlcadaAprovacaoViewModel Cancelar(int diariaAlcadaAprovacaoID, UsuarioLogado usuarioLogado)
        {
            Entidade = _service.Cancelar(diariaAlcadaAprovacaoID, usuarioLogado);

            var viewModel = Mapper.Map<VisualizarDiariaAlcadaAprovacaoViewModel>(Entidade);
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            return viewModel;
        }

        public IList<SelectListItem> ObterAtivasPorTipoParcipacaoEPessoaID(ETipoParticipacao tipoParticipacao, int pessoaID)
        {
            return repository.ObterAtivasPorTipoParcipacaoEPessoaID(tipoParticipacao, pessoaID).ToList().Select(x =>
                new SelectListItem {Text = x.Area.ToString(), Value = x.DiariaAlcadaAprovacaoID.ToString()}).ToList();
        }
    }
}