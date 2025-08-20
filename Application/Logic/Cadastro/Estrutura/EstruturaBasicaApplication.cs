namespace Application.Logic.Cadastro.Estrutura
{
    using Architecture;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Entities.Cadastro.Estrutura;
    using Domain.Logic.Interfaces.Repository.Modules.Cadastro.Estrutura;
    using Domain.Logic.Interfaces.Service.Modules.Cadastro.Estrutura;
    using global::AutoMapper;
    using Interfaces.Modules.Cadastro.Estrutura;
    using System.Collections.Generic;
    using ViewModel.Cadastro.Estrutura;
    using ViewModel.Cadastro.Estrutura.Visualizar;
    using ViewModel.Reuniao.Convocacao;
    public class EstruturaBasicaApplication : BaseApplication<EstruturaBasica>, IEstruturaBasicaApplication
    {
        private IEstruturaBasicaService service;
        private IEstruturaBasicaRepository repository;

        public EstruturaBasicaApplication(IEstruturaBasicaService service, IEstruturaBasicaRepository repository)
        {
            this.service = service;
            this.repository = repository;
        }

        public VisualizarEstruturaBasicaViewModel ObterParaVisualizar(int id)
        {
            var estrutura = repository.ObterPorID(id);

            return Mapper.Map<VisualizarEstruturaBasicaViewModel>(estrutura);
        }

        public EstruturaBasicaViewModel Inserir(EstruturaBasicaViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            Entidade = service.Inserir(Mapper.Map<EstruturaBasica>(viewModel), usuarioLogado);

            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            viewModel.EhValido = Entidade.EhValido;
            viewModel.EstruturaBasicaID = Entidade.EstruturaBasicaID;
            return viewModel;
        }

        public VisualizarEstruturaBasicaViewModel Cancelar(int estruturaBasicaID, UsuarioLogado usuarioLogado)
        {
            Entidade = service.Cancelar(estruturaBasicaID, usuarioLogado);

            var viewModel = Mapper.Map<VisualizarEstruturaBasicaViewModel>(Entidade);
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            return viewModel;
        }

        public IntegranteEstruturaBasicaViewModel InserirIntegrante(IntegranteEstruturaBasicaViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            Entidade = service.InserirIntegrante(viewModel.EstruturaBasicaID, viewModel.PessoaID ?? 0, viewModel.CargoID ?? 0, viewModel.NumeroDecisao, usuarioLogado);

            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            viewModel.EhValido = Entidade.EhValido;
            return viewModel;
        }

        public IntegranteEstruturaBasicaViewModel InserirIntegranteSuplente(IntegranteEstruturaBasicaViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            Entidade = service.InserirIntegranteSuplente(viewModel.EstruturaBasicaID, viewModel.PessoaID ?? 0, viewModel.EstruturaBasicaPessoaEfetivaID, viewModel.NumeroDecisao, usuarioLogado);

            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            viewModel.EhValido = Entidade.EhValido;
            return viewModel;
        }

        public VisualizarEstruturaBasicaViewModel FinalizarIntegrante(int estruturaBasicaID, int pessoaAreaID, UsuarioLogado usuarioLogado)
        {
            Entidade = service.FinalizarIntegrante(estruturaBasicaID, pessoaAreaID, usuarioLogado);

            var viewModel = Mapper.Map<VisualizarEstruturaBasicaViewModel>(Entidade);
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            return viewModel;

        }

        public List<AdicionarConvocadoIntegranteViewModel> ObterPessoasAreasParaConvocacao(int areaID)
        {
            return Mapper.Map<List<AdicionarConvocadoIntegranteViewModel>>(repository.ObterPessoasAreasParaConvocacao(areaID));
        }
    }
}