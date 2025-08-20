using System.Linq;
using Domain.Logic.ConstantTypes.Fiscalizacao;
using Domain.Logic.Entities.Fiscalizacao.Cadastro;
using Domain.Logic.Interfaces.Repository.Architecture;

namespace Domain.Logic.Interfaces.Repository.Modules.Fiscalizacao.Cadastro
{
    public interface IMotivoFiscalizacaoRepository : IBaseRepositorio<MotivoFiscalizacao>
    {
        MotivoFiscalizacao ObterPendente(int id);
        IQueryable<MotivoFiscalizacao> ObterAtivos(ETipoMotivoFiscalizacao tipo);

        IQueryable<MotivoFiscalizacao> ObterOsMotivosQuePodeVisualizarNoMapa();
        bool ExisteMotivo(ETipoMotivoFiscalizacao tipo, string descricao);
    }
}
