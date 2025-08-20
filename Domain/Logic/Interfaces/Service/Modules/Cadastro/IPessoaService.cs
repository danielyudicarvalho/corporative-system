namespace Domain.Logic.Interfaces.Service.Modules.Cadastro
{
    using Architecture;
    using Entities.Autenticacao;
    using Entities.Cadastro;
    using Entities.Financeiro;

    public interface IPessoaService : IBaseService<Pessoa>
    {
        Pessoa GerarLogEmail(Pessoa pessoa, string novoEmail, UsuarioLogado usuarioLogado);
        PessoaLogEmail ConfirmarTrocaEmail(string chave);
        Pessoa ObterPorID(int pessoaID);
        Pessoa CancelarContaBancaria(int pessoaID, int contaBancariaID, UsuarioLogado usuarioLogado);
        Pessoa AdicionarContaBancaria(ContaBancaria contaBancaria, UsuarioLogado usuarioLogado);
        Pessoa CancelarChavePix(int pessoaID, string chave, UsuarioLogado usuarioLogado);
        Pessoa AdicionarChavePix(ChavePix chavePixTela, UsuarioLogado usuarioLogado);
    }
}