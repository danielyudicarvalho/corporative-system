namespace Domain.Logic.Interfaces.Service.Modules.Cadastro.PessoaFisica
{
    using Domain.Logic.Entities.Autenticacao;
    using Architecture;
    using Entities.Cadastro.PF;
    public interface IPessoaFisicaService : IBaseService<PessoaFisica>
    {
        PessoaFisica AtualizarCadastro(PessoaFisica pessoaFisica,string senha, UsuarioLogado usuarioLogado);
        PessoaFisica ObterPorID(int pessoaID);
        PessoaFisica Editar(PessoaFisica pessoaFisica, UsuarioLogado usuarioLogado);
    }
}
