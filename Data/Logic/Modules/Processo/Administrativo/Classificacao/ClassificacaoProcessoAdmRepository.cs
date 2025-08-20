using System.Linq;
using Data.Architecture;
using Data.Logic.Context;
using Domain.Logic.ConstantTypes;
using Domain.Logic.Entities.Processo.Administrativo.Classificacao;
using Domain.Logic.Interfaces.Repository.Modules.Processo.Administrativo.Classificacao;

namespace Data.Logic.Modules.Processo.Administrativo.Classificacao
{
    public class ClassificacaoProcessoAdmRepository : BaseRepositorio<ClassificacaoProcessoAdm,ECreaContext>, IClassificacaoProcessoAdmRepository
    {
        public bool ExisteClassificacaoParaOServico(string descricao, int servicoID)
        {
            return Existe(x =>
                                x.ServicoID == servicoID && x.Descricao == descricao &&
                                        x.SituacaoValorID == ESituacaoClassificacaoProcessoAdm.ATIVO);
        }

        public IQueryable<ClassificacaoProcessoAdm> ObterClassificacoesPorServicoID(int servicoID)
        {
            return ObterSomente(x => x.ServicoID == servicoID);
        }
    }
}
