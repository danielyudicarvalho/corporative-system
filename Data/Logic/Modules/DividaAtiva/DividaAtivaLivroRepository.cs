namespace Data.Logic.Modules.DividaAtiva
{
    using Architecture;
    using Context;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.Entities.DividaAtiva;
    using Domain.Logic.Interfaces.Repository.Modules.DividaAtiva;
    using System.Linq;
    using System.Linq.Dynamic;
    using static System.DateTime;
    public class DividaAtivaLivroRepository : BaseRepositorio<DividaAtivaLivro, ECreaContext>, IDividaAtivaLivroRepository
    {
        public bool ExisteAtivoParaExercicio(int exercicio)
        {
            return Existe(x => x.SituacaoValorID == ESituacaoDividaAtivaLivro.ATIVO && x.Exercicio == exercicio);
        }

        public bool ExisteTermoAguardandoAssinatura(int dividaAtivaLivroID)
        {
            return Existe(x=>x.DividaAtivaLivroID == dividaAtivaLivroID && x.Termos.Any(t=>t.Cobranca.SituacaoValorID == ESituacaoDividaAtivaCobranca.ATIVA 
            && t.ProcessoAdmDocumento.SituacaoValorID == ESituacaoProcessoAdmDocumento.ATIVO 
            && t.ProcessoAdmDocumento.Assinaturas.Any(a=>a.SituacaoValorID == ESituacao.ATIVO && a.DataAssinatura  == null)));
        }

        public DividaAtivaLivro ObterUltimoAtivoDoExercicio()
        {
            return ObterUltimo(x => x.SituacaoValorID == ESituacaoDividaAtivaLivro.ATIVO && x.Exercicio == Today.Year);
        }
    }
}
