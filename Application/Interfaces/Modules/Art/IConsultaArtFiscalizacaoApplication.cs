namespace Application.Interfaces.Modules.Art
{
    using Architecture;
    using Domain.Logic.Entities.Autenticacao;
    using ViewModel.Fiscalizacao.FichaVisita;

    public interface IConsultaArtFiscalizacaoApplication : IBasePaginacaoApplication<PesquisarModalArtViewModel>
    {
        PesquisarModalArtViewModel ConsultarPaginacaoModal(PesquisarModalArtViewModel viewModel, UsuarioLogado usuarioLogado);
        PesquisarModalArtViewModel ConsultarPaginacaoModalArtGaleraAtividade(PesquisarModalArtViewModel viewModel);
    }
}