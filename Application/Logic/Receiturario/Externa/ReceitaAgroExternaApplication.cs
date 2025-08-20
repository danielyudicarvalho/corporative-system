namespace Application.Logic.Receiturario.Externa
{
    using Architecture;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Entities.Receituario.Externa;
    using Domain.Logic.Interfaces.Repository.Modules.Receiturario.Externa;
    using Domain.Logic.Interfaces.Service.Modules.Receiturario.Externa;
    using global::AutoMapper;
    using Interfaces.Modules.Receiturario.Externa;
    using System.Collections.Generic;
    using System.Linq;
    using ViewModel.Receituario.Externa;
    using ViewModel.Receituario.Externa.Visualizar;

    public class ReceitaAgroExternaApplication : BaseApplication<ReceitaAgroExterna>, IReceitaAgroExternaApplication
    {
        private readonly IReceitaAgroExternaRepository _repository;
        private readonly IReceitaAgroExternaService _service;
        private readonly IProcessarReceitaAgroExternaService _processarReceitaAgroExternaService;

        public ReceitaAgroExternaApplication(IReceitaAgroExternaService service, IProcessarReceitaAgroExternaService processarReceitaAgroExternaService, IReceitaAgroExternaRepository repository)
        {
            _service = service;
            _processarReceitaAgroExternaService = processarReceitaAgroExternaService;
            _repository = repository;
        }

        public RetornoReceitaAgroExternaViewModel Inserir(ReceitaAgroExternaRecebimentoViewModel receitaAgroExternaViewModel)
        {
            var receitaAgroExterna = _service.Inserir(receitaAgroExternaViewModel.ChaveAcesso, "TransmitirReceitaAgronomica", Mapper.Map<ReceitaAgroExterna>(receitaAgroExternaViewModel));

            var retorno = Mapper.Map<RetornoReceitaAgroExternaViewModel>(receitaAgroExterna);
            return retorno;
        }

        public RetornoConsultaReceitaAgroExternaViewModel ObterPorCpfNumeroReceitaExterna(ConsultaReceitaAgroExternaWbsViewModel consultaReceitaAgroExterna)
        {
            var receitaAgroExterna = _service.ObterPorCpfNumeroReceitaExternaParaConsultaWbs(consultaReceitaAgroExterna.ChaveAcesso, "ConsultarReceitaAgronomica", consultaReceitaAgroExterna.CpfProfissional, consultaReceitaAgroExterna.NumeroReceitaExterna);

            return Mapper.Map<RetornoConsultaReceitaAgroExternaViewModel>(receitaAgroExterna);
        }

        public VisualizarReceitaAgroExternaViewModel ObterParaVisualizar(int receitaAgroExternaID, UsuarioLogado usuarioLogado)
        {
            var receitaAgroExterna = _service.ObterParaVisualizar(receitaAgroExternaID, usuarioLogado);

            var viewModel = Mapper.Map<VisualizarReceitaAgroExternaViewModel>(receitaAgroExterna);
            viewModel.AdicionarMensagens(receitaAgroExterna.ObterMensagens());
            return viewModel;
        }

        public ProcessarReceitaAgroExternaViewModel ProcessarReceitas(int quantidadeRegistros, UsuarioLogado usuarioLogado)
        {
            var viewModel = new ProcessarReceitaAgroExternaViewModel { QtdItens = quantidadeRegistros };
            viewModel.AdicionarMensagens(_processarReceitaAgroExternaService.ProcessarReceitas(quantidadeRegistros, usuarioLogado));

            return viewModel;
        }

        public ProcessarReceitaAgroExternaViewModel ReprocessarReceitas(int quantidadeRegistros, UsuarioLogado usuarioLogado)
        {
            var viewModel = new ProcessarReceitaAgroExternaViewModel { QtdItens = quantidadeRegistros };
            viewModel.AdicionarMensagens(_processarReceitaAgroExternaService.ReprocessarReceitas(quantidadeRegistros, usuarioLogado));

            return viewModel;
        }

        public ProcessarReceitaAgroExternaViewModel ReprocessarReceita(int receitaAgroExternaID, UsuarioLogado usuarioLogado)
        {
            var viewModel = new ProcessarReceitaAgroExternaViewModel();
            Entidade = _processarReceitaAgroExternaService.ReprocessarReceita(receitaAgroExternaID, usuarioLogado);
            viewModel.EhValido = Entidade.EhValido;
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            return viewModel;
        }

        public List<VisualizarReceitaAgroExternaViewModel> ObterReceitasQueEstaoAguardandoProcessamentoParaValidarNoWbsIagro(int quantidade)
        {
            var lista = _repository.ObterReceitasQueEstaoAguardandoProcessamentoParaValidarNoWbsIagro(quantidade)
                .ToList();

            if (lista.Any())
                return Mapper.Map<List<VisualizarReceitaAgroExternaViewModel>>(lista);

            return null;
        }

        public ProcessarReceitaAgroExternaViewModel ProcessarReceitasQueForamValidadasNoWbsIagro(List<VisualizarReceitaAgroExternaViewModel> receitas, UsuarioLogado usuarioLogado)
        {
            var viewModel = new ProcessarReceitaAgroExternaViewModel();
            var lista = new List<ReceitaAgroExterna>();
            foreach (var r in receitas)
            {
                var receita = Mapper.Map<ReceitaAgroExterna>(r);
                receita.AdicionarMensagens(r.ObterMensagens());

                foreach (var recomendacao in receita.Recomendacoes)
                {
                    recomendacao.AdicionarMensagens(r.Recomendacoes.First(x => x.ReceitaAgroExternaRecomendacaoTecnicaID == recomendacao.ReceitaAgroExternaRecomendacaoTecnicaID).ObterMensagens());
                }

                lista.Add(receita);
            }

            var mensagens = _processarReceitaAgroExternaService.ProcessarReceitasQueForamValidadasNoWbsIagro(lista, usuarioLogado);

            viewModel.AdicionarMensagens(mensagens);

            return viewModel;
        }
    }
}