namespace Test.Logic.Builders.Reuniao.Pauta
{
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.Reuniao;
    using Domain.Logic.Entities.Atendimento;
    using Domain.Logic.Entities.Processo.Administrativo;
    using Domain.Logic.Entities.Processo.Administrativo.Documento;
    using Domain.Logic.Entities.Processo.AutoInfracao.Julgamento;
    using Domain.Logic.Entities.Reuniao.Pauta;
    using System.Collections.Generic;
    using static System.DateTime;

    internal class ReuniaoPautaItemBuilder
    {
        private int _reuniaoPautaItemID;
        private int _reuniaoPautaID;
        private int? _reuniaoConfiguradorPautaID;
        private int? _reuniaoPautaItemPaiID;
        private int? _processoAIJulgamentoID;
        private int? _processoAtendimentoID;
        private int? _processoAdministrativoID;
        private int? _processoAdmDocumentoID;
        private int _nivel;
        private string _resumo;
        private EAcaoReuniaoPautaItem? _acaoValorID;
        private int _ordem;
        private string _ordemCompleta;
        private ESituacaoReuniaoPautaItem _situacaoValorID;
        private ETipoProcessoReuniaoConfiguradorPauta tipoProcessoValorID;
        private ReuniaoPauta _pauta;
        private ReuniaoPautaItem _itemPai;
        private ReuniaoConfiguradorPauta _configuradorPauta;
        private ProcessoAIJulgamento _processoAIJulgamento;
        private Processo processoAtendimento;
        private ProcessoAdministrativo _processoAdministrativo;
        private ProcessoAdmDocumento _processoAdmDocumento;
        private readonly List<ReuniaoPautaItem> _itensFilhos = new List<ReuniaoPautaItem>();

        internal static ReuniaoPautaItemBuilder CriarUmNovoItemDePauta()
        {
            return new ReuniaoPautaItemBuilder();
        }

        internal ReuniaoPautaItemBuilder ComReuniaoPautaItemID(int reuniaoPautaItemID)
        {
            _reuniaoPautaItemID = reuniaoPautaItemID;
            return this;
        }

        internal ReuniaoPautaItemBuilder ComReuniaoPautaID(int reuniaoPautaID)
        {
            _reuniaoPautaID = reuniaoPautaID;
            return this;
        }

        internal ReuniaoPautaItemBuilder ComReuniaoPauta(ReuniaoPauta reuniaoPauta)
        {
            _pauta = reuniaoPauta;
            _reuniaoPautaID = reuniaoPauta.ReuniaoPautaID;
            return this;
        }

        internal ReuniaoPautaItemBuilder ComReuniaoPautaItemPaiID(int reuniaoPautaItemPaiID)
        {
            _reuniaoPautaItemPaiID = reuniaoPautaItemPaiID;
            return this;
        }

        internal ReuniaoPautaItemBuilder ComReuniaoPautaItemPai(ReuniaoPautaItem reuniaoPautaItemPai)
        {
            _itemPai = reuniaoPautaItemPai;
            _reuniaoPautaItemPaiID = reuniaoPautaItemPai.ReuniaoPautaItemID;
            return this;
        }

        internal ReuniaoPautaItemBuilder ComReuniaoConfiguradorPautaID(int reuniaoConfiguradorPautaID)
        {
            _reuniaoConfiguradorPautaID = reuniaoConfiguradorPautaID;
            return this;
        }

        internal ReuniaoPautaItemBuilder ComProcessoAutoInfracaoID(int processoAutoInfracaoID)
        {
            _processoAIJulgamentoID = processoAutoInfracaoID;
            return this;
        }

        internal ReuniaoPautaItemBuilder ComProcessoAdministrativoID(int processoAdministrativoID)
        {
            _processoAdministrativoID = processoAdministrativoID;
            return this;
        }

        internal ReuniaoPautaItemBuilder ComProcessoAdmDocumentoID(int processoAdmDocumentoID)
        {
            _processoAdmDocumentoID = processoAdmDocumentoID;
            return this;
        }

        internal ReuniaoPautaItemBuilder ComResumo(string resumo)
        {
            _resumo = resumo;
            return this;
        }

        internal ReuniaoPautaItemBuilder ComNivel(int nivel)
        {
            _nivel = nivel;
            return this;
        }

        internal ReuniaoPautaItemBuilder ComAcao(EAcaoReuniaoPautaItem acaoValorID)
        {
            _acaoValorID = acaoValorID;
            return this;
        }

        internal ReuniaoPautaItemBuilder ComTipoProcessoValorID(ETipoProcessoReuniaoConfiguradorPauta tipoProcessoValorID)
        {
            this.tipoProcessoValorID = tipoProcessoValorID;
            return this;
        }

        internal ReuniaoPautaItemBuilder ComOrdem(int ordem)
        {
            _ordem = ordem;
            return this;
        }

        internal ReuniaoPautaItemBuilder ComOrdemCompleta(string ordemCompleta)
        {
            _ordemCompleta = ordemCompleta;
            return this;
        }

        internal ReuniaoPautaItemBuilder ComSituacao(ESituacaoReuniaoPautaItem situacaoValorID)
        {
            _situacaoValorID = situacaoValorID;
            return this;
        }

        internal ReuniaoPautaItemBuilder ComConfigurador(ReuniaoConfiguradorPauta configuradorPauta)
        {
            _configuradorPauta = configuradorPauta;
            _reuniaoConfiguradorPautaID = configuradorPauta.ReuniaoConfiguradorPautaID;
            return this;
        }

        internal ReuniaoPautaItemBuilder ComProcessoAIJulgamento(ProcessoAIJulgamento processoAIJulgamento)
        {
            _processoAIJulgamento = processoAIJulgamento;
            _processoAIJulgamentoID = processoAIJulgamento.ProcessoAIJulgamentoID;
            return this;
        }

        internal ReuniaoPautaItemBuilder ComProcessoAtendimentoID(int processoAtendimentoID)
        {
            _processoAtendimentoID = processoAtendimentoID;
            return this;
        }

        internal ReuniaoPautaItemBuilder ComProcessoAtendimento(Processo processoAtendimento)
        {
            this.processoAtendimento = processoAtendimento;
            _processoAtendimentoID = processoAtendimento.ProcessoID;
            return this;
        }

        internal ReuniaoPautaItemBuilder ComProcessoAdministrativo(ProcessoAdministrativo processoAdministrativo)
        {
            _processoAdministrativo = processoAdministrativo;
            _processoAdministrativoID = processoAdministrativo.ProcessoAdministrativoID;
            return this;
        }

        internal ReuniaoPautaItemBuilder ComProcessoAdmDocumento(ProcessoAdmDocumento processoAdmDocumento)
        {
            _processoAdmDocumento = processoAdmDocumento;
            _processoAdmDocumentoID = processoAdmDocumento.ProcessoAdmDocumentoID;
            return this;
        }

        internal ReuniaoPautaItemBuilder AdicionarItemFilho(ReuniaoPautaItem item)
        {
            _itensFilhos.Add(item);
            return this;
        }

        internal ReuniaoPautaItem Criar()
        {
            return new ReuniaoPautaItem
            {
                AcaoValorID = _acaoValorID,
                Configurador = _configuradorPauta,
                ProcessoAdmDocumento = _processoAdmDocumento,
                ProcessoAdmDocumentoID = _processoAdmDocumentoID,
                Ordem = _ordem,
                OrdemCompleta = _ordemCompleta,
                ProcessoAdministrativo = _processoAdministrativo,
                ProcessoAdministrativoID = _processoAdministrativoID,
                JulgamentoProcessoAutoInfracao = _processoAIJulgamento,
                ProcessoAIJulgamentoID = _processoAIJulgamentoID,
                ProcessoAtendimentoID = _processoAtendimentoID,
                ProcessoAtendimento = processoAtendimento,
                Resumo = _resumo,
                ReuniaoConfiguradorPautaID = _reuniaoConfiguradorPautaID,
                ReuniaoPautaItemID = _reuniaoPautaItemID,
                SituacaoValorID = _situacaoValorID,
                ItemPai = _itemPai,
                ItensFilhos = _itensFilhos,
                Nivel = _nivel,
                Pauta = _pauta,
                ReuniaoPautaID = _reuniaoPautaID,
                ReuniaoPautaItemPaiID = _reuniaoPautaItemPaiID,
                TipoProcessoValorID = tipoProcessoValorID,
                DataCadastro = Now,
                UsuarioCadastroID = 1
            };
        }
    }
}