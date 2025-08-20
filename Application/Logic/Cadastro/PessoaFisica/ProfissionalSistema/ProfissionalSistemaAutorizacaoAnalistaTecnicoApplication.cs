namespace Application.Logic.Cadastro.PessoaFisica.ProfissionalSistema
{
    using global::AutoMapper;
    using Architecture;
    using Application.Interfaces.Modules.Cadastro.PessoaFisica.ProfissionalSistema;
    using Application.ViewModel.Cadastro.ProfissionalSistema.AnalistaTecnico;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Entities.Cadastro.PF.Profissional;
    using Domain.Logic.Interfaces.Service.Modules.Cadastro.PessoaFisica.ProfissionalSistema;
    public class ProfissionalSistemaAutorizacaoAnalistaTecnicoApplication : BaseApplication<ProfissionalSistema>, IProfissionalSistemaAutorizacaoAnalistaTecnicoApplication
    {
        private readonly IProfissionalSistemaService service;

        public ProfissionalSistemaAutorizacaoAnalistaTecnicoApplication(IProfissionalSistemaService service)
        {
            this.service = service;
        }
        public VisualizarAutorizacaoAnalistaTecnicoViewModel ObterParaVisualizar(int profissionalID)
        {
            return Mapper.Map<VisualizarAutorizacaoAnalistaTecnicoViewModel>(service.ObterPorID(profissionalID));
        }
        public InserirAutorizacaoAnalistaTecnicoViewModel InserirAutorizacao(InserirAutorizacaoAnalistaTecnicoViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            Entidade = service.InserirAutorizacaoAnalistaTecnico(viewModel.PessoaID,viewModel.TipoAutorizacaoValorID ?? 0, usuarioLogado);
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            viewModel.EhValido = Entidade.EhValido;

            return viewModel;
        }

        public InserirAutorizacaoAnalistaTecnicoViewModel FinalizarAutorizacao(int profissionalID, int profissionalSistemaAnalistaTecnicoID, UsuarioLogado usuarioLogado)
        {
            Entidade = service.FinalizarAutorizacaoAnalistaTecnico(profissionalID,profissionalSistemaAnalistaTecnicoID, usuarioLogado);
            var viewModel = new InserirAutorizacaoAnalistaTecnicoViewModel();
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            viewModel.EhValido = Entidade.EhValido;

            return viewModel;
        }
    }
}
