namespace Domain.Logic.Interfaces.Service.Modules.GestaoPessoal.Folha
{
    using Architecture;
    using ConstantTypes;
    using Entities.Autenticacao;
    using Entities.GestaoPessoal;

    public interface IFolhaPagamentoService : IBaseService<FolhaPagamento>
    {
        FolhaPagamento InserirFolha(FolhaPagamento folhaPagamento, UsuarioLogado usuarioLogado);
        FolhaPagamento AlterarSituacao(int id, ESituacaoFolhaPagamento situacao, UsuarioLogado usuarioLogado);
        FolhaPagamento EditarFolha(FolhaPagamento folhaPagamento, UsuarioLogado usuarioLogado);
    }
}