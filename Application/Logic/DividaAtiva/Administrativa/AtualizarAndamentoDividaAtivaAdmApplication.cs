namespace Application.Logic.DividaAtiva.Administrativa
{
    using Architecture;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Entities.DividaAtiva;
    using Domain.Logic.Interfaces.Service.Modules.DividaAtiva.Administrativo;
    using Interfaces.Modules.DividaAtiva.Administrativa;
    using ViewModel.DividaAtiva;

    public class AtualizarAndamentoDividaAtivaAdmApplication : BaseApplication<DividaAtiva>, IAtualizarAndamentoDividaAtivaAdmApplication
    {
        private readonly IAtualizarAndamentoDividaAtivaAdmService _service;

        public AtualizarAndamentoDividaAtivaAdmApplication(IAtualizarAndamentoDividaAtivaAdmService service)
        {
            _service = service;
        }

        public AndamentoDividaAtivaViewModel AtualizarAndamento(AndamentoDividaAtivaViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            Entidade = _service.AtualizarAndamento(viewModel.DividaAtivaID, viewModel.Descricao, usuarioLogado);

            viewModel.EhValido = Entidade.EhValido;
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            return viewModel;
        }
    }
}