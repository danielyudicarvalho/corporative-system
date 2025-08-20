using Domain.Logic.Entities.Anuidade;

namespace Domain.Logic.Interfaces.Factories.Financeiro.Anuidade
{
    public interface IAnuidadeEmpresaFactory
    {
        AnuidadeEmpresa AnuidadeEmpresaEmAberto { get; }

        AnuidadeEmpresa AnuidadeEmpresaDoExercicioPaga { get; }

        AnuidadeEmpresa AnuidadeEmpresaPrimeiraAnuidadeEmAberto { get; }
        AnuidadeEmpresa AnuidadeEmpresaRenegociacaoEmAberto { get; }
        AnuidadeEmpresa AnuidadeEmpresaExercicioAnteriorEmAberto { get; }
        AnuidadeEmpresa AnuidadeEmpresaComParcelamentoEmAberto { get; }
        AnuidadeEmpresa AnuidadeEmpresaComParcelamentoEmDia { get; }

        AnuidadeEmpresa GeraAnuidadeEmAberto(int ano);
        
        AnuidadeEmpresa CriaAnuidade(int ano);

    }
}
