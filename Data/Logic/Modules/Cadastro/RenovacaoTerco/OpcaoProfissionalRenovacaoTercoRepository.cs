namespace Data.Logic.Modules.Cadastro.RenovacaoTerco
{
    using Architecture;
    using Context;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.Entities.Cadastro.RenovacaoTerco;
    using Domain.Logic.Interfaces.Repository.Modules.Cadastro.RenovacaoTitulo;
    using System.Collections.Generic;
    using System.Linq;

    public class OpcaoProfissionalRenovacaoTercoRepository : BaseRepositorio<OpcaoProfissionalRenovacaoTerco, ECreaContext>, IOpcaoProfissionalRenovacaoTercoRepository
    {
        public List<OpcaoProfissionalRenovacaoTerco> ObterOpcoesAtivasPorProfissionalPorExercicioQuitacaoAnuidade(int profissionalSistemaID, int exercicioQuitacaoAnuidade)
        {
            return ObterSomente(x => x.ProfissionalSistemaID == profissionalSistemaID && x.SituacaoValorID == ESituacaoOpcaoRenovacaoTerco.ATIVO && x.Calendario.ExercicioQuitacaoAnuidade == exercicioQuitacaoAnuidade).ToList();
        }
    }
}