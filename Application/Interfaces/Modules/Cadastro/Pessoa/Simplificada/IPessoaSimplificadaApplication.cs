namespace Application.Interfaces.Modules.Cadastro.Pessoa.Simplificada
{
    using Architecture;
    using Domain.Logic.ConstantTypes.Cadastro;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Entities.Cadastro;
    using ViewModel.Cadastro.Pessoa.Simplificada;
    using ViewModel.Cadastro.Pessoa.Simplificada.PF;

    public interface IPessoaSimplificadaApplication : IBaseApplication<Pessoa>
    {        

        PessoaSimplificadaPJViewModel VerificaSeCnpjEstaValidoOuSeExistePessoaComCnpj(string cnpj);
        PessoaSimplificadaPJViewModel NovaPJ(PessoaSimplificadaPJViewModel viewModel, UsuarioLogado usuarioLogado);
        PessoaSimplificadaPJViewModel ObterPJParaEditar(int pessoaID);
        PessoaSimplificadaPJViewModel EditarPJ(PessoaSimplificadaPJViewModel viewModel, UsuarioLogado usuarioLogado);
        PessoaFisicaSimplificadaViewModel ValidarCpfParaCadastro(string cpf);
        PessoaFisicaSimplificadaViewModel ObterPFParaEdicao(int pessoaID);
        PessoaFisicaSimplificadaViewModel NovaPF(PessoaFisicaSimplificadaViewModel viewModel, UsuarioLogado usuarioLogado);
        PessoaFisicaSimplificadaGovBrViewModel NovaPFGovBr(PessoaFisicaSimplificadaGovBrViewModel viewModel, UsuarioLogado usuarioLogado);
        PessoaFisicaSimplificadaViewModel EditarPF(PessoaFisicaSimplificadaViewModel viewModel, UsuarioLogado usuarioLogado);
        ViewModel.Cadastro.Componentes.PessoaSimplificadaViewModel Inserir(ViewModel.Cadastro.Componentes.PessoaSimplificadaViewModel viewModel, UsuarioLogado usuarioLogado);
        ViewModel.Cadastro.Componentes.PessoaSimplificadaViewModel ValidarCadastro(string cpfCnpj);        
        ETipoPessoa ObterTipoPessoa(int pessoaID);

    }
}