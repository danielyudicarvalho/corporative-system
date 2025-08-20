namespace Application.Interfaces.Modules.Reuniao.Votacao
{
    using Architecture;
    using Application.ViewModel.Reuniao.Votacao.Manutencao;
    using Domain.Logic.Entities.Autenticacao;
    public interface IConsultaReuniaoApplication : IBasePaginacaoApplication<ConsultaReuniaoViewModel>
    {
        ReuniaoEmAndamentoViewModel ObterReuniaoEmAndamentoParaUsuarioLogado(UsuarioLogado usuarioLogado);
    }
}
