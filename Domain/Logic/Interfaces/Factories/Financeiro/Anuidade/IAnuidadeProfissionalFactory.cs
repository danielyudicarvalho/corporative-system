using Domain.Logic.Entities.Anuidade;

namespace Domain.Logic.Interfaces.Factories.Financeiro.Anuidade
{
    public interface IAnuidadeProfissionalFactory
    {
        AnuidadeProfissional AnuidadeProfissionalEmAberto { get; }
        AnuidadeProfissional AnuidadeProfissionalPrimeiraAnuidadeEmAberto { get; }
        AnuidadeProfissional AnuidadeProfissionalRenegociacaoEmAberto { get; }
        AnuidadeProfissional AnuidadeProfissionalExercicioAnteriorEmAberto { get; }
        AnuidadeProfissional AnuidadeProfissionalExercicioAnteriorEmAbertoCancelado { get; }
        AnuidadeProfissional AnuidadeProfissionalComMaisDeUmaParcelaEComAprimeiraParcelaPaga { get; }
        AnuidadeProfissional AnuidadeProfissionalComParcelamentoEmDia { get; }
        AnuidadeProfissional AnuidadeProfissionalExercicioAnteriorQuite { get; }
        AnuidadeProfissional AnuidadeProfissionalRecebidaDoConfeaEmAberto { get; }
    }
}