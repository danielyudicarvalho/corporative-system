namespace Domain.Logic.Interfaces.Service.Modules.Receiturario.Credenciamento
{
    using Architecture;
    using Entities.Autenticacao;
    using Entities.Receituario.Credenciamento;

    public interface IReceitaAgroCredenciamentoService : IBaseService<ReceitaAgroCredenciamento>
    {
        ReceitaAgroCredenciamento Novo(int pessoaID, UsuarioLogado usuarioLogado);
        ReceitaAgroCredenciamento Autorizar(int receitaAgroCredenciamentoID, string senha, bool autoriza, UsuarioLogado usuarioLogado);
        ReceitaAgroCredenciamento Cancelar(int receitaAgroCredenciamentoID, UsuarioLogado usuarioLogado);
        ReceitaAgroCredenciamento Ativar(int receitaAgroCredenciamentoID, UsuarioLogado usuarioLogado);
        ReceitaAgroCredenciamento ObterParaVisualizar(int receitaAgroCredenciamentoID, UsuarioLogado usuarioLogado);
        ReceitaAgroCredenciamento DesvincularProfissional(int receitaAgroCredenciamentoID, int receitaAgroCredenciamentoProfissionalID, UsuarioLogado usuarioLogado);
        ReceitaAgroCredenciamento VincularProfissional(ReceitaAgroCredenciamentoProfissional receitaAgroCredenciamentoProfissional, UsuarioLogado usuarioLogado);
        ReceitaAgroCredenciamento ObterParaVisualizarEmpresa(UsuarioLogado usuarioLogado);
    }
}