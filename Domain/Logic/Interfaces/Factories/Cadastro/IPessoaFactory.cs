namespace Domain.Logic.Interfaces.Factories.Cadastro
{
    using Entities.Cadastro;

    public interface IPessoaFactory
    {
        Pessoa PessoaComEnderecoDeCorrespondecia { get; }
        Pessoa PessoaSemEnderecoDeCorrespondecia { get; }
    }
}