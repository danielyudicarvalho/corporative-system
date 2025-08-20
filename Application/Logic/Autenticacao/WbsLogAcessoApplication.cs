namespace Application.Logic.Autenticacao
{
    using Architecture;
    using Application.Interfaces.Modules.Autenticacao;
    using Application.ViewModel.Autenticacao.Wbs;
    using global::AutoMapper;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Interfaces.Service.Modules.Autenticacao;

    public class WbsLogAcessoApplication : BaseApplication<WbsLogAcesso>, IWbsLogAcessoApplication
    {
        private readonly IWbsLogAcessoService service;

        public WbsLogAcessoApplication(IWbsLogAcessoService service)
        {
            this.service = service;
        }

        public WbsLogAcessoViewModel Inserir(WbsLogAcessoViewModel viewModel)
        {
            Entidade = service.Inserir(Mapper.Map<WbsLogAcesso>(viewModel));
            viewModel.EhValido = Entidade.EhValido;
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            return viewModel;
        }
    }
}
