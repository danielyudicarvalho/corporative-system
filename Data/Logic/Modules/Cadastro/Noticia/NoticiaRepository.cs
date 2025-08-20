using System.Linq;
using Data.Architecture;
using Data.Logic.Context;
using Domain.Logic.ConstantTypes;
using Domain.Logic.Interfaces.Repository.Modules.Cadastro.Noticia;

namespace Data.Logic.Modules.Cadastro.Noticia
{
    public class NoticiaRepository : BaseRepositorio<Domain.Logic.Entities.Cadastro.Noticia.Noticia,ECreaContext>, INoticiaRepository
    {
        public Domain.Logic.Entities.Cadastro.Noticia.Noticia ObterNoticiaPendente(int id)
        {
            return Obter(x => x.SituacaoValorID == ESituacaoNoticia.PENDENTE);
        }

        public IQueryable<Domain.Logic.Entities.Cadastro.Noticia.Noticia> ObterNoticiasParaApresentacaoPorPerfilID(int perfilId)
        {
            return ObterSomente(x =>
                                    x.SituacaoValorID == ESituacaoNoticia.ATIVO 
                                            && x.Perfis.Any(p => p.PerfilID == perfilId));
        }
    }
}
