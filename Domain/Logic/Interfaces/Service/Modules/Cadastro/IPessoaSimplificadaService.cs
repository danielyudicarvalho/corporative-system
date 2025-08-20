namespace Domain.Logic.Interfaces.Service.Modules.Cadastro
{
    using Architecture;
    using Entities.Autenticacao;
    using Entities.Cadastro;

    public interface IPessoaSimplificadaService : IBaseService<Pessoa>
    {
        bool ExistePessoa(string cpfCnpj);
        Entities.Cadastro.PF.PessoaFisica NovaPF(Entities.Cadastro.PF.PessoaFisica pessoaFisica, bool novoUsuario, UsuarioLogado usuarioLogado);
        Entities.Cadastro.PF.PessoaFisica NovaPF(Entities.Cadastro.PF.PessoaFisica pessoaFisica, string senhaUsuarioGovBr, UsuarioLogado usuarioLogado);
        Entities.Cadastro.PF.PessoaFisica EditarPF(Entities.Cadastro.PF.PessoaFisica pessoaFisica, bool novoUsuario, UsuarioLogado usuarioLogado);
        Entities.Cadastro.PF.PessoaFisica ValidarCpfParaCadastro(string cpf);
        Entities.Cadastro.PF.PessoaFisica ObterPFParaEdicao(int pessoaID);
        Entities.Cadastro.PJ.PessoaJuridica VerificaSeCnpjEstaValidoOuSeExistePessoaComCnpj(string cnpj);
        Entities.Cadastro.PJ.PessoaJuridica NovaPJ(Entities.Cadastro.PJ.PessoaJuridica pessoaJuridica, UsuarioLogado usuarioLogado);
        Entities.Cadastro.PJ.PessoaJuridica ObterPJParaEditar(int pessoaID);
        Entities.Cadastro.PJ.PessoaJuridica EditarPJ(Entities.Cadastro.PJ.PessoaJuridica pessoaJuridica, UsuarioLogado usuarioLogado);
    }
}