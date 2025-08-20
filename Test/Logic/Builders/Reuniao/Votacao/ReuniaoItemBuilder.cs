namespace Test.Logic.Builders.Reuniao.Votacao
{
    using System;
    using System.Collections.Generic;
    using Domain.Logic.Entities.Processo.AutoInfracao.Julgamento;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.Reuniao;
    using Domain.Logic.Entities.Reuniao.Votacao;
    using Domain.Logic.Entities.Atendimento;
    using Domain.Logic.Entities.Processo.Administrativo;
    using Domain.Logic.Entities.Processo.Administrativo.Documento;
    internal class ReuniaoItemBuilder
    {
        private int reuniaoItemID;
        private int reuniaoID;
        private int? reuniaoItemPaiID;
        private int? reuniaoPautaItemID;
        private int ordem;
        private string ordemCompleta;
        private int nivel;
        private string resumo;
        private EAcaoReuniaoPautaItem? acaoValorID;
        private ETipoProcessoReuniaoConfiguradorPauta? tipoProcessoValorID;
        private int? processoAIJulgamentoID;
        private int? processoAtendimentoID;
        private int? processoAdministrativoID;
        private int? processoAdmDocumentoID;
        private string observacao;
        private int? reuniaoParticipantePedidoVistasID;
        private ESituacaoReuniaoItem situacaoValorID;
        private int usuarioCadastroID;
        private DateTime dataCadastro;
        private int? usuarioAtualizacaoID;
        private DateTime? _dataAtualizacao;
        private ReuniaoParticipante participantePedidoVistas;
        private ReuniaoItem itemPai;
        private ProcessoAIJulgamento julgamento;
        private Processo processo;
        private ProcessoAdministrativo processoAdministrativo;
        private ProcessoAdmDocumento documento;

        private readonly IList<ReuniaoItemHistorico> historicos = new List<ReuniaoItemHistorico>();
        private readonly IList<ReuniaoItem> filhos = new List<ReuniaoItem>();

        public static ReuniaoItemBuilder CriarUmNovoItem()
        {
            return new ReuniaoItemBuilder();
        }

        public ReuniaoItemBuilder ComReuniaoItemID(int reuniaoItemID)
        {
            this.reuniaoItemID = reuniaoItemID;
            return this;
        }

        public ReuniaoItemBuilder ComOrdem(int ordem)
        {
            this.ordem = ordem;
            return this;
        }

        public ReuniaoItemBuilder ComOrdemCompleta(string ordemCompleta)
        {
            this.ordemCompleta = ordemCompleta;
            return this;
        }

        public ReuniaoItemBuilder ComNivel(int nivel)
        {
            this.nivel = nivel;
            return this;
        }

        public ReuniaoItemBuilder ComTipoProcessoValorID(ETipoProcessoReuniaoConfiguradorPauta tipoProcessoValorID)
        {
            this.tipoProcessoValorID = tipoProcessoValorID;
            return this;
        }

        public ReuniaoItemBuilder ComProcessoAdministrativoID(int processoAdministrativoID)
        {
            this.processoAdministrativoID = processoAdministrativoID;
            return this;
        }


        public ReuniaoItemBuilder ComProcessoAdministrativo(ProcessoAdministrativo processoAdm)
        {
            processoAdministrativo = processoAdm;
            processoAdministrativoID = processoAdm.ProcessoAdministrativoID;
            return this;
        }

        public ReuniaoItemBuilder ComProcessoAdmDocumentoID(int processoAdmDocumentoID)
        {
            this.processoAdmDocumentoID = processoAdmDocumentoID;
            return this;
        }

        public ReuniaoItemBuilder ComProcessoAdmDocumento(ProcessoAdmDocumento processoAdmDocumento)
        {
            documento = processoAdmDocumento;
            processoAdmDocumentoID = processoAdmDocumento.ProcessoAdmDocumentoID;
            return this;
        }

        public ReuniaoItemBuilder ComResumo(string resumo)
        {
            this.resumo = resumo;
            return this;
        }

        public ReuniaoItemBuilder ComSituacaoValorID(ESituacaoReuniaoItem situacaoValorID)
        {
            this.situacaoValorID = situacaoValorID;
            return this;
        }

        public ReuniaoItemBuilder ComUsuarioCadastroID(int usuarioCadastroID)
        {
            this.usuarioCadastroID = usuarioCadastroID;
            return this;
        }

        public ReuniaoItemBuilder ComDataCadastro()
        {
            return ComDataCadastro(DateTime.Now);
        }

        public ReuniaoItemBuilder ComDataCadastro(DateTime dataCadastro)
        {
            this.dataCadastro = dataCadastro;
            return this;
        }

        public ReuniaoItemBuilder ComHistorico()
        {
            historicos.Add(new ReuniaoItemHistorico(resumo, usuarioCadastroID));
            return this;
        }

        public ReuniaoItemBuilder AdicionarHistorico(ReuniaoItemHistorico historico)
        {
            historicos.Add(historico);
            return this;
        }

        public ReuniaoItemBuilder ComReuniaoParticipantePedidoVistasID(int reuniaoParticipantePedidoVistasID)
        {
            this.reuniaoParticipantePedidoVistasID = reuniaoParticipantePedidoVistasID;
            return this;
        }

        public ReuniaoItemBuilder ComParticipantePedidoVistas(ReuniaoParticipante participantePedidoVistas)
        {
            this.participantePedidoVistas = participantePedidoVistas;
            reuniaoParticipantePedidoVistasID = participantePedidoVistas.ReuniaoParticipanteID;
            return this;
        }

        public ReuniaoItemBuilder ComReuniaoItemPaiID(int reuniaoItemPaiID)
        {
            this.reuniaoItemPaiID = reuniaoItemPaiID;
            return this;
        }

        public ReuniaoItemBuilder ComItemPai(ReuniaoItem itemPai)
        {
            this.itemPai = itemPai;
            reuniaoItemPaiID = itemPai.ReuniaoItemID;
            return this;
        }

        public ReuniaoItemBuilder AdicionarItemFilho(ReuniaoItem itemFilho)
        {
            filhos.Add(itemFilho);
            return this;
        }

        public ReuniaoItemBuilder ComAcao(EAcaoReuniaoPautaItem acaoValorID)
        {
            this.acaoValorID = acaoValorID;
            return this;
        }

        public ReuniaoItemBuilder ComProcessoAIJulgamentoID(int processoAIJulgamentoID)
        {
            this.processoAIJulgamentoID = processoAIJulgamentoID;
            return this;
        }

        public ReuniaoItemBuilder ComJulgamento(ProcessoAIJulgamento julgamento)
        {
            processoAIJulgamentoID = julgamento.ProcessoAIJulgamentoID;
            this.julgamento = julgamento;
            return this;
        }

        public ReuniaoItemBuilder ComProcessoProcessoAdministrativoID(int processoAdministrativoID)
        {
            this.processoAdministrativoID = processoAdministrativoID;
            return this;
        }

        public ReuniaoItemBuilder ComProcessoAtendimento(Processo processo)
        {
            processoAtendimentoID =processo.ProcessoID;
            this.processo = processo;
            return this;
        }

        public ReuniaoItemBuilder ComProcessoAtendimentoID(int processoAtendimentoID)
        {
            this.processoAtendimentoID = processoAtendimentoID;
            return this;
        }


        public ReuniaoItem Criar()
        {
            return new ReuniaoItem
            {
                ReuniaoItemID = reuniaoItemID,
                ReuniaoID = reuniaoID,
                ReuniaoItemPaiID = reuniaoItemPaiID,
                ItemPai = itemPai,
                ReuniaoPautaItemID = reuniaoPautaItemID,
                Ordem = ordem,
                OrdemCompleta = ordemCompleta,
                Nivel = nivel,
                Observacao = observacao,
                Resumo = resumo,
                AcaoValorID = acaoValorID,
                TipoProcessoValorID = tipoProcessoValorID,
                ProcessoAIJulgamentoID = processoAIJulgamentoID,
                ProcessoAtendimentoID = processoAtendimentoID,
                ProcessoAdministrativoID = processoAdministrativoID,
                ProcessoAdmDocumentoID = processoAdmDocumentoID,
                ReuniaoParticipantePedidoVistasID = reuniaoParticipantePedidoVistasID,
                ParticipantePedidoVistas = participantePedidoVistas,
                SituacaoValorID = situacaoValorID,
                UsuarioCadastroID = usuarioCadastroID,
                DataCadastro = dataCadastro,
                UsuarioAtualizacaoID = usuarioAtualizacaoID,
                DataAtualizacao = _dataAtualizacao,
                Historicos = historicos,
                Filhos = filhos,
                Julgamento = julgamento,
                ProcessoAtendimento = processo,
                Documento = documento,
                ProcessoAdministrativo = processoAdministrativo
            };
        }
    }
}