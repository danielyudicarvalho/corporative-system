using Domain.Logic.ConstantTypes.Fiscalizacao;
using Domain.Logic.ConstantTypes;
using Domain.Logic.Entities.Fiscalizacao.Cadastro;

namespace Test.Logic.Builders.Fiscalizacao
{
    internal class MotivoFiscalizacaoBuilder
    {
        private int motivoFiscalizacaoID;
        private ETipoMotivoFiscalizacao tipoMotivoFiscalizacaoValorID;
        private string descricao;
        private ESituacaoMotivoFiscalizacao situacaoValorID;
        private bool permiteVisualizarMapa;

        internal static MotivoFiscalizacaoBuilder CriarUmNovoMotivo() 
        {
            return new MotivoFiscalizacaoBuilder();
        }

        internal MotivoFiscalizacaoBuilder ComMotivoFiscalizacaoID(int motivoFiscalizacaoID)
        {
            this.motivoFiscalizacaoID = motivoFiscalizacaoID;
            return this;
        }

        internal MotivoFiscalizacaoBuilder ComTipoMotivoFiscalizacaoValorID(ETipoMotivoFiscalizacao tipoMotivoFiscalizacaoValorID)
        {
            this.tipoMotivoFiscalizacaoValorID = tipoMotivoFiscalizacaoValorID;
            return this;
        }

        internal MotivoFiscalizacaoBuilder ComDescricao(string descricao)
        {
            this.descricao = descricao;
            return this;
        }

        internal MotivoFiscalizacaoBuilder ComSituacaoValorID(ESituacaoMotivoFiscalizacao situacaoValorID)
        {
            this.situacaoValorID = situacaoValorID;
            return this;
        }

        internal MotivoFiscalizacaoBuilder PermiteVisualizarMapa()
        {
            permiteVisualizarMapa = true;
            return this;
        }

        internal MotivoFiscalizacao Criar() 
        {
            return new MotivoFiscalizacao
            {
                MotivoFiscalizacaoID = motivoFiscalizacaoID,
                SituacaoValorID =situacaoValorID,
                Descricao = descricao,
                PermiteVisualizarMapa = permiteVisualizarMapa,
                TipoMotivoFiscalizacaoValorID  = tipoMotivoFiscalizacaoValorID
            };
        }
    }
}
