namespace Application.Logic.Receiturario
{
    using Architecture;
    using Domain.Architecture;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Entities.Receituario;
    using Domain.Logic.Interfaces.Repository.Modules.Receiturario;
    using Domain.Logic.Interfaces.Service.Modules.Receiturario;
    using global::AutoMapper;
    using Interfaces.Modules.Receiturario;
    using ViewModel.Receituario;
    using ViewModel.Receituario.Visualizar;
    public class ReceitaAgronomicaApplication : BaseApplication<ReceitaAgronomica>, IReceitaAgronomicaApplication
    {
        private readonly IReceitaAgronomicaService _service;
        private readonly IReceitaAgronomicaRepository _repository;

        public ReceitaAgronomicaApplication(IReceitaAgronomicaService service, IReceitaAgronomicaRepository repository)
        {
            _service = service;
            _repository = repository;
        }

        public VisualizarReceitaAgronomicaViewModel ObterPorNumeroValidandoSeEstaAtiva(string numero)
        {
            Entidade = _service.ObterPorNumeroValidandoSeEstaAtiva(numero);

            var viewModel = Mapper.Map<VisualizarReceitaAgronomicaViewModel>(Entidade);
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            return viewModel;
        }

        public CancelarReceitaAgronomicaViewModel Cancelar(CancelarReceitaAgronomicaViewModel viewModel,UsuarioLogado usuarioLogado)
        {
            Entidade = _service.Cancelar(Mapper.Map<ReceitaAgronomica>(viewModel), usuarioLogado);
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            viewModel.EhValido = Entidade.EhValido;
            return viewModel;
        }

        public void Obter(int receitaAgronomicaID)
        {
            Entidade = _repository.ObterPorID(receitaAgronomicaID);
        }

        public VisualizarReceitaAgronomicaViewModel ObterParaVisualizar(int receitaAgronomicaID, UsuarioLogado usuarioLogado)
        {
            Entidade = _service.ObterParaVisualizar(receitaAgronomicaID, usuarioLogado);
            var viewModel = Mapper.Map<VisualizarReceitaAgronomicaViewModel>(Entidade);
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            viewModel.UsuarioLogado = usuarioLogado;
            return viewModel;
        }

        public EmissorDeRelatorio EmitirRelatorioArt(int receitaAgronomicaID)
        {
            var relatorio = new EmissorDeRelatorio();
            relatorio.AdicionarParametro("id", receitaAgronomicaID.ToString());
            relatorio.Formato = EFormatoImpressao.PDF; 
            relatorio.Arquivo = "Receituario/ReceitaAgronomica";
            return relatorio;
        }
    }
}