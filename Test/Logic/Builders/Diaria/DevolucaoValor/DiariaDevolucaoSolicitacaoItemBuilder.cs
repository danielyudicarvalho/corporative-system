namespace Test.Logic.Builders.Diaria.DevolucaoValor
{
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.Entities.Cadastro.Arquivo;
    using Domain.Logic.Entities.Diaria;
    using Domain.Logic.Entities.Diaria.SolicitacaoDevolucao;

    internal class DiariaDevolucaoValorItemBuilder
    {
        private int _diariaDevolucaoValorItemID;
        private int _diariaDevolucaoValorID;
        private int? _sumarioAnexoID;
        private string _observacao;
        private int? _diariaMotivoRejeicaoID;
        private string _justificativaRejeicao;
        private string _observacaoRejeicao;
        private ESituacaoDiariaDevolucaoValorItem _situacaoValorID;
        private DiariaDevolucaoValor _solicitacao;
        private SumarioAnexo _sumarioAnexo;
        private Anexo _comprovantePagamento;
        private DiariaMotivo _motivoRejeicao;

        internal static DiariaDevolucaoValorItemBuilder CriarUmaNovaDiariaDevolucaoSolicitacaoItem()
        {
            return new DiariaDevolucaoValorItemBuilder();
        }

        internal DiariaDevolucaoValorItemBuilder ComDiariaDevolucaoSolicitacaoItemID(int diariaDevolucaoSolicitacaoItemID)
        {
            _diariaDevolucaoValorItemID = diariaDevolucaoSolicitacaoItemID;
            return this;
        }

        internal DiariaDevolucaoValorItemBuilder ComDiariaDevolucaoSolicitacaoID(int diariaDevolucaoSolicitacaoID)
        {
            _diariaDevolucaoValorID = diariaDevolucaoSolicitacaoID;
            return this;
        }

        internal DiariaDevolucaoValorItemBuilder ComSolicitacao(DiariaDevolucaoValor solicitacao)
        {
            _solicitacao = solicitacao;
            _diariaDevolucaoValorID = solicitacao.DiariaDevolucaoValorID;
            return this;
        }

        internal DiariaDevolucaoValorItemBuilder ComSumarioAnexoID(int sumarioAnexoID)
        {
            _sumarioAnexoID = sumarioAnexoID;
            return this;
        }

        internal DiariaDevolucaoValorItemBuilder ComSumarioAnexo(SumarioAnexo sumarioAnexo)
        {
            _sumarioAnexo = sumarioAnexo;
            _sumarioAnexoID = sumarioAnexo.SumarioAnexoID;
            return this;
        }

        internal DiariaDevolucaoValorItemBuilder ComComprovantePagamento(Anexo comprovantePagamento)
        {
            _comprovantePagamento = comprovantePagamento;
            return this;
        }

        internal DiariaDevolucaoValorItemBuilder ComObservacao(string observacao)
        {
            _observacao = observacao;
            return this;
        }

        internal DiariaDevolucaoValorItemBuilder ComDiariaMotivoRejeicaoID(int diariaMotivoRejeicaoID)
        {
            _diariaMotivoRejeicaoID = diariaMotivoRejeicaoID;
            return this;
        }

        internal DiariaDevolucaoValorItemBuilder ComMotivoRejeicao(DiariaMotivo motivoRejeicao)
        {
            _motivoRejeicao = motivoRejeicao;
            _diariaMotivoRejeicaoID = motivoRejeicao.DiariaMotivoID;
            return this;
        }

        internal DiariaDevolucaoValorItemBuilder ComJustificativaRejeicao(string justificativaRejeicao)
        {
            _justificativaRejeicao = justificativaRejeicao;
            return this;
        }

        internal DiariaDevolucaoValorItemBuilder ComObservacaoRejeicao(string observacaoRejeicao)
        {
            _observacaoRejeicao = observacaoRejeicao;
            return this;
        }

        internal DiariaDevolucaoValorItemBuilder ComSituacao(ESituacaoDiariaDevolucaoValorItem situacaoValorID)
        {
            _situacaoValorID = situacaoValorID;
            return this;
        }

        internal DiariaDevolucaoValorItem Criar()
        {
            return new DiariaDevolucaoValorItem
            {
                DiariaDevolucaoValorID = _diariaDevolucaoValorID,
                DiariaDevolucaoValorItemID = _diariaDevolucaoValorItemID,
                DiariaMotivoRejeicaoID = _diariaMotivoRejeicaoID,
                JustificativaRejeicao = _justificativaRejeicao,
                MotivoRejeicao = _motivoRejeicao,
                Observacao = _observacao,
                ObservacaoRejeicao = _observacaoRejeicao,
                SituacaoValorID = _situacaoValorID,
                DevolucaoValor = _solicitacao,
                SumarioAnexo = _sumarioAnexo,
                SumarioAnexoID = _sumarioAnexoID,
                ComprovantePagamento = _comprovantePagamento
            };
        }
    }
}