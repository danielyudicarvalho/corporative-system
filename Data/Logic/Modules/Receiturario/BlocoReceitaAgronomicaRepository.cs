namespace Data.Logic.Modules.Receiturario
{
    using Architecture;
    using Context;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Entities.Receituario;
    using Domain.Logic.Interfaces.Repository.Modules.Receiturario;

    public class BlocoReceitaAgronomicaRepository : BaseRepositorio<BlocoReceitaAgronomica, ECreaContext>, IBlocoReceitaAgronomicaRepository
    {
        public bool EstaAtivoParaImpressao(int blocoReceitaAgronomicaID, UsuarioLogado usuarioLogado)
        {
            return usuarioLogado.EhFuncionarioDoCrea ?
                Existe(b => b.BlocoReceitaAgronomicaID == blocoReceitaAgronomicaID && b.SituacaoValorID == ESituacaoBlocoReceitaAgronomica.ATIVO) :
                Existe(b => b.ProfissionalID == usuarioLogado.PessoaID && b.BlocoReceitaAgronomicaID == blocoReceitaAgronomicaID && b.SituacaoValorID == ESituacaoBlocoReceitaAgronomica.ATIVO);
        }

        public int TotalDeBlocosAtivosComArtAtivaPorProfissional(int profissionalSistemaID)
        {
            return ContarSomente(b => b.ProfissionalID == profissionalSistemaID && b.SituacaoValorID == ESituacaoBlocoReceitaAgronomica.ATIVO && b.Art.SituacaoValorID == ESituacaoART.ATIVA);
        }
    }
}