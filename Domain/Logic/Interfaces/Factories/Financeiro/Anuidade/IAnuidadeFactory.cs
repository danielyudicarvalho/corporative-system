namespace Domain.Logic.Interfaces.Factories.Financeiro.Anuidade
{
    using Entities.Financeiro;

    public interface IAnuidadeFactory
    {
        Titulo AnuidadeCancelada { get; }
        Titulo AnuidadeComSaldoZerado { get; }
        Titulo AnuidadeComMovimento { get; }
        Titulo AnuidadeGeradaPorSolicitacaoAposJaneiro { get; }
        Titulo AnuidadeRenegociacaoSemExercicioCorrente { get; }
        Titulo AnuidadeComVencimentoAteMarco { get; }
        Titulo Anuidade { get; }
        Titulo Anuidade90PorCentoNivelTecnico { get; }
        Titulo AnuidadeJaParcelada { get; }
        Titulo AnuidadeGeradaPorSolicitacaoDeInterrupcao { get; }
    }
}