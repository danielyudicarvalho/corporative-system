namespace Domain.Logic.Interfaces.Repository.Modules.Cadastro.RenovacaoTitulo
{
    using Architecture;
    using Entities.Cadastro.RenovacaoTerco;
    using System.Collections.Generic;

    public interface IOpcaoProfissionalRenovacaoTercoRepository : IBaseRepositorio<OpcaoProfissionalRenovacaoTerco>
    {
        List<OpcaoProfissionalRenovacaoTerco> ObterOpcoesAtivasPorProfissionalPorExercicioQuitacaoAnuidade(int profissionalSistemaID, int exercicioQuitacaoAnuidade);
    }
}