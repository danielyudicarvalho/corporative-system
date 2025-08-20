namespace Application.Logic.Receiturario
{
    using global::AutoMapper;
    using Architecture;
    using Application.Interfaces.Modules.Receiturario;
    using ViewModel.Receituario;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Interfaces.Service.Modules.Receiturario;
    using Domain.Logic.Entities.Receituario;
    using ViewModel.Receituario.Visualizar;
    using Domain.Logic.Interfaces.Repository.Modules.Receiturario;
    public class EmissaoReceitaAgronomicaApplication : BaseApplication<ReceitaAgronomica>, IEmissaoReceitaAgronomicaApplication
    {
        private readonly IReceitaAgronomicaService receitaAgronomicaService;
        private readonly IReceitaAgronomicaRepository repository;

        public EmissaoReceitaAgronomicaApplication(IReceitaAgronomicaService receitaAgronomicaService, IReceitaAgronomicaRepository repository)
        {
            this.receitaAgronomicaService = receitaAgronomicaService;
            this.repository = repository;
        }
        public ProdutorReceitaAgronomicaViewModel ObterPorIePropriedadeEProfissionalID(string ie,int profissionalID)
        {
            return Mapper.Map<ProdutorReceitaAgronomicaViewModel>(repository.ObterPorIePropriedadeEProfissionalID(ie, profissionalID));
        }
        public ProdutorReceitaAgronomicaViewModel ObterPorCpfCnpJProdutorEProfissionalID(string cpfCnpj, int profissionalID)
        {
            return Mapper.Map<ProdutorReceitaAgronomicaViewModel>(repository.ObterPorCpfCnpJProdutorEProfissionalID(cpfCnpj, profissionalID));
        }
        public ProdutorReceitaAgronomicaViewModel ObterReceitaProdutorPendente(int id, UsuarioLogado usuarioLogado)
        {
            Entidade = receitaAgronomicaService.ObterParaEmissao(id, usuarioLogado);

            var viewModel = Mapper.Map<ProdutorReceitaAgronomicaViewModel>(Entidade);

            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            viewModel.EhValido = Entidade.EhValido;

            return viewModel;
        }

        public ProdutorReceitaAgronomicaViewModel ProdutorPasso1(ProdutorReceitaAgronomicaViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            Entidade = receitaAgronomicaService.Passo1Produtor(viewModel.ReceitaAgronomicaID,
                Mapper.Map<ReceitaAgronomicaProdutor>(viewModel), viewModel.CulturaIDIAGRO ?? 0, viewModel.CulturaDescricao,
                usuarioLogado);

            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            viewModel.EhValido = Entidade.EhValido;

            if (viewModel.ReceitaAgronomicaID == 0)
                viewModel.ReceitaAgronomicaID = Entidade.ReceitaAgronomicaID;

            return viewModel;
        }

        public RecomendacaoReceitaAgronomicaViewModel ObterParaInformaRecomendacaoTecnica(int receitaAgronomicaID, UsuarioLogado usuarioLogado)
        {
            Entidade = receitaAgronomicaService.ObterParaEmissao(receitaAgronomicaID, usuarioLogado);

            var viewModel = Mapper.Map<RecomendacaoReceitaAgronomicaViewModel>(Entidade);

            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            viewModel.EhValido = Entidade.EhValido;

            return viewModel;
        }

        public RecomendacaoTecnicaViewModel AdicionarRecomendacaoTecnica(RecomendacaoTecnicaViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            Entidade = receitaAgronomicaService.AdicionarRecomendacaoTecnica(Mapper.Map<ReceitaAgronomicaRecomendacaoTecnica>(viewModel), usuarioLogado);

            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            viewModel.EhValido = Entidade.EhValido;

            return viewModel;
        }

        public RecomendacaoReceitaAgronomicaViewModel RemoverRecomendacaoTecnica(int receitaAgronomicaID, int recomendacaoTecnicaID, UsuarioLogado usuarioLogado)
        {
            Entidade = receitaAgronomicaService.RemoverRecomendacaoTecnica(receitaAgronomicaID, recomendacaoTecnicaID, usuarioLogado);

            var viewModel = Mapper.Map<RecomendacaoReceitaAgronomicaViewModel>(Entidade);

            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            viewModel.EhValido = Entidade.EhValido;

            return viewModel;
        }

        public RecomendacaoReceitaAgronomicaViewModel Passo2RecomendacaoTecnica(RecomendacaoReceitaAgronomicaViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            Entidade = receitaAgronomicaService.Passo2RecomendacaoTecnica(viewModel.ReceitaAgronomicaID, viewModel.LocalDescarteEmbalagemID ?? 0, usuarioLogado);

            viewModel = Mapper.Map<RecomendacaoReceitaAgronomicaViewModel>(Entidade);

            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            viewModel.EhValido = Entidade.EhValido;

            return viewModel;
        }

        public VisualizarReceitaAgronomicaViewModel Finalizar(int receitaAgronomicaID, UsuarioLogado usuarioLogado)
        {
            Entidade = receitaAgronomicaService.Finalizar(receitaAgronomicaID, usuarioLogado);

             var viewModel = Mapper.Map<VisualizarReceitaAgronomicaViewModel>(Entidade);

            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            viewModel.EhValido = Entidade.EhValido;

            return viewModel;
        }

        public VisualizarReceitaAgronomicaViewModel Excluir(int receitaAgronomicaID, UsuarioLogado usuarioLogado)
        {
            Entidade = receitaAgronomicaService.Excluir(receitaAgronomicaID, usuarioLogado);

            var viewModel = Mapper.Map<VisualizarReceitaAgronomicaViewModel>(Entidade);

            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            viewModel.EhValido = Entidade.EhValido;

            return viewModel;
        }
    }
}
