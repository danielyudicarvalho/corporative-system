namespace Repository.Logic.Modules.ICadastro.RenovacaoTerco
{
    using Domain.Logic.Entities.Cadastro.RenovacaoTerco;
    using Domain.Logic.Interfaces.Repository.Architecture;
    using System;
    using System.Linq;

    public interface IProfissionalTituloRenovacaoTercoRepository : IBaseRepositorio<ProfissionalTituloRenovacaoTerco>
    {
        bool PodeRealizarOpcaoDoTitulo(int profissionalSistemaID, int exercicioQuitacaoAnuidade, DateTime dataLimiteQuitacaoAnuidade);
        bool ExisteTituloParaOpcaoDaEntidadeClasse(int profissionalSistemaID, int exercicioQuitacaoAnuidade, DateTime dataLimiteQuitacaoAnuidade);
        IQueryable<ProfissionalTituloRenovacaoTerco> ObterTodosPorProfissionalPorExercicioQuitacaoAnuidade(int profissionalSistemaID, int exercicio);
        bool ExisteCargaPorExercicioQuitacaoAnuidade(int exercicioQuitacaoAnuidade);
        IQueryable<ProfissionalTituloRenovacaoTerco> ObterTodosPorExercicioQuitacaoAnuidade(int exercicioQuitacaoAnuidade);
    }
}