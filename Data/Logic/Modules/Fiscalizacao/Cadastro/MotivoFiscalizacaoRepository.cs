using System.Linq;
using Data.Architecture;
using Data.Logic.Context;
using Domain.Logic.ConstantTypes;
using Domain.Logic.ConstantTypes.Fiscalizacao;
using Domain.Logic.Entities.Fiscalizacao.Cadastro;
using Domain.Logic.Interfaces.Repository.Modules.Fiscalizacao.Cadastro;

namespace Data.Logic.Modules.Fiscalizacao.Cadastro
{
    public class MotivoFiscalizacaoRepository : BaseRepositorio<MotivoFiscalizacao,ECreaContext>, IMotivoFiscalizacaoRepository
    {
        public MotivoFiscalizacao ObterPendente(int id)
        {
            return Obter(x => x.MotivoFiscalizacaoID == id &&
                                         x.SituacaoValorID == ESituacaoMotivoFiscalizacao.PENDENTE);
        }

        public IQueryable<MotivoFiscalizacao> ObterAtivos(ETipoMotivoFiscalizacao tipo)
        {
            return ObterSomente(x => x.TipoMotivoFiscalizacaoValorID == tipo &&
                                                x.SituacaoValorID == ESituacaoMotivoFiscalizacao.ATIVO).OrderBy(o=>o.Descricao);
        }

        public IQueryable<MotivoFiscalizacao> ObterOsMotivosQuePodeVisualizarNoMapa()
        {
            return ObterSomente(x => x.TipoMotivoFiscalizacaoValorID == ETipoMotivoFiscalizacao.Local_Obra_Serviço_Fiscalização &&
                                     x.PermiteVisualizarMapa && 
                                     x.SituacaoValorID == ESituacaoMotivoFiscalizacao.ATIVO).OrderBy(o => o.Descricao);
        }

        public bool ExisteMotivo(ETipoMotivoFiscalizacao tipo, string descricao)
        {
            return Existe(x => x.TipoMotivoFiscalizacaoValorID == tipo &&
                                          x.Descricao.Equals(descricao));
        }
    }
}
