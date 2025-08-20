using System.Linq;
using Data.Architecture;
using Data.Logic.Context;
using Domain.Logic.ConstantTypes;
using Domain.Logic.Entities.Fiscalizacao.Cadastro;
using Domain.Logic.Interfaces.Repository.Modules.Fiscalizacao.Cadastro;


namespace Data.Logic.Modules.Fiscalizacao.Cadastro
{
    public class AtividadeFiscalizadaRepository : BaseRepositorio<AtividadeFiscalizada, ECreaContext>, IAtividadeFiscalizadaRepository
    {
        public IQueryable<AtividadeFiscalizada> ObterAtivas()
        {
            return ObterSomente(x => x.SituacaoValorID == ESituacaoAtividadeFiscalizada.ATIVO);
        }
    }
}