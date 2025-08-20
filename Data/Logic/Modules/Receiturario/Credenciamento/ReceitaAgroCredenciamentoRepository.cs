namespace Data.Logic.Modules.Receiturario.Credenciamento
{
    using Architecture;
    using Context;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.Entities.Receituario.Credenciamento;
    using Domain.Logic.Interfaces.Repository.Modules.Receiturario.Credenciamento;
    using System.Linq;

    public class ReceitaAgroCredenciamentoRepository : BaseRepositorio<ReceitaAgroCredenciamento, ECreaContext>, IReceitaAgroCredenciamentoRepository
    {
        public bool ExisteCredenciamentoAtivoParaPessoa(int pessoaID)
        {
            return Existe(x => x.UsuarioWbs.PessoaID == pessoaID && x.SituacaoValorID == ESituacaoReceitaAgroCredenciamento.ATIVO);
        }

        public IQueryable<ReceitaAgroCredenciamento> ObterCredenciamentosAtivosParaOProfissional(int profissionalID)
        {
            return ObterSomente(x => x.SituacaoValorID == ESituacaoReceitaAgroCredenciamento.ATIVO && x.Profissionais.Any(p => p.ProfissionalSistemaID == profissionalID));
        }

        public ReceitaAgroCredenciamento ObterUltimoAtivoPorPessoaID(int pessoaID)
        {
            return ObterUltimo(x => x.UsuarioWbs.PessoaID == pessoaID && x.SituacaoValorID == ESituacaoReceitaAgroCredenciamento.ATIVO);
        }

        public IQueryable<ReceitaAgroCredenciamento> ObterTodosCredenciamentosQueEmitiramReceitas(int? profissionalID)
        {
            return ObterSomente(x => x.Profissionais.Any(t => t.ReceitasExterna.Any(e => e.ReceitaCrea.Any())
                                                              && (!profissionalID.HasValue || t.ProfissionalSistemaID == profissionalID)));
        }
    }
}