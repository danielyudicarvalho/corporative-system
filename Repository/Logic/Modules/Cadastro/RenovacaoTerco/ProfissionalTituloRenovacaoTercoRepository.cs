namespace Repository.Logic.Modules.Cadastro.RenovacaoTerco
{
    using Architecture;
    using Context;
    using Domain.Logic.Entities.Cadastro.RenovacaoTerco;
    using ICadastro.RenovacaoTerco;
    using System;
    using System.Linq;

    public class ProfissionalTituloRenovacaoTercoRepository : RepositorioGenerico<ProfissionalTituloRenovacaoTerco, CadastroContext>, IProfissionalTituloRenovacaoTercoRepository
    {
        public bool PodeRealizarOpcaoDoTitulo(int profissionalSistemaID, int exercicioQuitacaoAnuidade, DateTime dataLimiteQuitacaoAnuidade)
        {
            return ContarSomente(x => x.ProfissionalSistemaID == profissionalSistemaID && x.Exercicio == exercicioQuitacaoAnuidade && x.DataPagamentoAnuidade <= dataLimiteQuitacaoAnuidade) > 1;
        }

        public bool ExisteTituloParaOpcaoDaEntidadeClasse(int profissionalSistemaID, int exercicioQuitacaoAnuidade, DateTime dataLimiteQuitacaoAnuidade)
        {
            return Existe(x => x.ProfissionalSistemaID == profissionalSistemaID && x.Exercicio == exercicioQuitacaoAnuidade && x.DataPagamentoAnuidade <= dataLimiteQuitacaoAnuidade);
        }

        public IQueryable<ProfissionalTituloRenovacaoTerco> ObterTodosPorProfissionalPorExercicioQuitacaoAnuidade(int profissionalSistemaID, int exercicioQuitacaoAnuidade)
        {
            return ObterSomente(x => x.ProfissionalSistemaID == profissionalSistemaID && x.Exercicio == exercicioQuitacaoAnuidade).OrderBy(x => x.TituloProfissional.TituloMasculino);
        }

        public bool ExisteCargaPorExercicioQuitacaoAnuidade(int exercicioQuitacaoAnuidade)
        {
            return Existe(x => x.Exercicio == exercicioQuitacaoAnuidade);
        }

        public IQueryable<ProfissionalTituloRenovacaoTerco> ObterTodosPorExercicioQuitacaoAnuidade(int exercicioQuitacaoAnuidade)
        {
            return ObterSomente(x => x.Exercicio == exercicioQuitacaoAnuidade);
        }
    }
}