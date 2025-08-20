namespace Domain.Logic.Interfaces.Service.Modules.GestaoPessoal.Colaborador
{
    using Domain.Logic.Entities.Administracao;
    using Architecture;
    using Entities.Autenticacao;
    using Entities.GestaoPessoal.Colaborador;
    using Domain.Logic.Entities.GestaoPessoal.Colaborador.Afastamento;
    using Domain.Logic.Entities.GestaoPessoal.Colaborador.Acesso;

    public interface IColaboradorService : IBaseService<Colaborador>
    {
        Colaborador Inserir(Colaborador colaborador, UsuarioLogado usuarioLogado);
        Colaborador ObterParaEditar(int colaboradorID);
        Colaborador Editar(Colaborador colaboradorEdicao, UsuarioLogado usuarioLogado);
        Colaborador Ativar(int colaboradorID, UsuarioLogado usuarioLogado);
        Colaborador Inativar(int colaboradorID, UsuarioLogado usuarioLogado);
        Colaborador AtualizarInserirLotacao(int colaboradorID, PessoaArea pessoaArea, UsuarioLogado usuarioLogado);
        Colaborador FinalizarLotacao(int colaboradorID, int pessoaAreaID, UsuarioLogado usuarioLogado);
        Colaborador InserirRamal(int colaboradorID, ColaboradorAreaLotacaoRamal ramal, UsuarioLogado usuarioLogado);
        Colaborador CancelarRamal(int colaboradorID, ColaboradorAreaLotacaoRamal ramal, UsuarioLogado usuarioLogado);
        Colaborador InserirAfastamento(ColaboradorAfastamento afastamento, UsuarioLogado usuarioLogado);
        Colaborador FinalizarAfastamento(int colaboradorID,int colaboradorAfastamentoID, UsuarioLogado usuarioLogado);
        Colaborador CancelarAfastamento(int colaboradorID, int colaboradorAfastamentoID, UsuarioLogado usuarioLogado);
        Colaborador ConcederAcesso(ColaboradorAcessoForaExpediente acesso, UsuarioLogado usuarioLogado);
        Colaborador CancelarAcesso(int colaboradorID, int colaboradorAcessoForaExpedienteID, UsuarioLogado usuarioLogado);

    }
}