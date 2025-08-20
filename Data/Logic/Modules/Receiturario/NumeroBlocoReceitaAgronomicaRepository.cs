namespace Data.Logic.Modules.Receiturario
{
    using System;
    using System.Linq;
    using Architecture;
    using Context;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.Entities.Receituario;
    using Domain.Logic.Interfaces.Repository.Modules.Receiturario;

    public class NumeroBlocoReceitaAgronomicaRepository : BaseRepositorio<NumeroBlocoReceitaAgronomica, ECreaContext>, INumeroBlocoReceitaAgronomicaRepository
    {
        public int ObterTotalDeNumerosJaGeradosPorBlocoAtivoPorProfissional(int profissionalSistemaID)
        {
            return ContarSomente(n => n.BlocoReceitaAgronomica.SituacaoValorID == ESituacaoBlocoReceitaAgronomica.ATIVO && n.BlocoReceitaAgronomica.ProfissionalID == profissionalSistemaID);
        }

        public string ObterMaiorNumeroGeradoNoExercicioPorProfissional(int profissionalSistemaID)
        {
            return ObterSomente(n =>
                n.BlocoReceitaAgronomica.SituacaoValorID == ESituacaoBlocoReceitaAgronomica.ATIVO &&
                n.BlocoReceitaAgronomica.DataCadastro.Year == DateTime.Today.Year &&
                n.BlocoReceitaAgronomica.ProfissionalID == profissionalSistemaID).Max(c => c.NumeroReceita);
        }

        public string ObterMenorNumeroGeradoNoExercicioPorProfissional(int profissionalSistemaID)
        {
            return ObterSomente(n =>
                n.BlocoReceitaAgronomica.SituacaoValorID == ESituacaoBlocoReceitaAgronomica.ATIVO &&
                n.BlocoReceitaAgronomica.DataCadastro.Year == DateTime.Today.Year &&
                n.BlocoReceitaAgronomica.ProfissionalID == profissionalSistemaID).Min(c => c.NumeroReceita);
        }
    }
}