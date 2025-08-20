namespace Domain.Logic.Interfaces.Service.Modules.Administracao
{
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Entities.Administracao;
    using Architecture;
    public interface IServicoService : IBaseService<Servico>
    {
        Servico Inserir(Servico servico, UsuarioLogado usuarioLogado);
        Servico Editar(Servico servico, UsuarioLogado usuarioLogado);
        Servico Cancelar(int servicoID, UsuarioLogado usuarioLogado);
        Servico AdicionarAprovador(ServicoAprovador aprovador, UsuarioLogado usuarioLogado);
        Servico CancelarAprovador(int servicoID, int servicoAprovadorID, UsuarioLogado usuarioLogado);

    }
}
