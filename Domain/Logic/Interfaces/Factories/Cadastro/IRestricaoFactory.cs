namespace Domain.Logic.Interfaces.Factories.Cadastro
{
    using Entities.Cadastro;

    public interface IRestricaoFactory
    {
        Restricao RestricaoAtivaDeAnuidade { get; }
    }
}