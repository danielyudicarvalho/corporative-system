namespace Domain.Logic.Entities.Reuniao.Pauta
{
    using Architecture;
    using Atendimento;
    using Autenticacao;
    using Commons.Util;
    using ConstantTypes;
    using ConstantTypes.Reuniao;
    using Processo.Administrativo;
    using Processo.Administrativo.Documento;
    using Processo.AutoInfracao.Julgamento;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using Votacao;
    using static System.DateTime;

    public class ReuniaoPautaItem : BaseEntity
    {
        public ReuniaoPautaItem() { }

        internal ReuniaoPautaItem(string resumo, ReuniaoPautaItem itemPai, int ordem, int usuarioID)
        {
            Resumo = resumo;
            ItemPai = itemPai;
            InformarOrdemNivelSituacaoUsuarioDataCadastro(ordem, ObtemNovoNivel(), usuarioID);
        }

        internal ReuniaoPautaItem(ReuniaoConfiguradorPauta configurador, int usuarioID)
        {
            Configurador = configurador;
            ReuniaoConfiguradorPautaID = configurador.ReuniaoConfiguradorPautaID;
            Resumo = configurador.Descricao;
            InformarOrdemNivelSituacaoUsuarioDataCadastro(configurador.Sequencia, ObtemNovoNivel(), usuarioID);
        }

        internal ReuniaoPautaItem(ReuniaoConfiguradorPauta configurador, ReuniaoPautaItem itemPai, int usuarioID)
        {
            Configurador = configurador;
            ReuniaoConfiguradorPautaID = configurador.ReuniaoConfiguradorPautaID;
            ItemPai = itemPai;
            Resumo = configurador.Descricao;
            InformarOrdemNivelSituacaoUsuarioDataCadastro(configurador.Sequencia, ObtemNovoNivel(), usuarioID);
        }

        internal ReuniaoPautaItem(ProcessoAIJulgamento julgamento, ReuniaoPautaItem itemPai, int ordem, int usuarioID)
        {
            JulgamentoProcessoAutoInfracao = julgamento;
            ProcessoAIJulgamentoID = julgamento.ProcessoAIJulgamentoID;
            Resumo = $"{julgamento.ProcessoAIJulgamentoRelator.ObterTextoRelatoPautaReuniao()}";
            ItemPai = itemPai;
            InformarOrdemNivelSituacaoUsuarioDataCadastro(ordem, ObtemNovoNivel(), usuarioID);
        }

        internal ReuniaoPautaItem(Processo processo, ReuniaoPautaItem itemPai, string resumo, int ordem, int usuarioID)
        {
            ProcessoAtendimento = processo;
            ProcessoAtendimentoID = processo.ProcessoID;
            ItemPai = itemPai;
            Resumo = resumo;
            InformarOrdemNivelSituacaoUsuarioDataCadastro(ordem, ObtemNovoNivel(), usuarioID);
        }

        public int ReuniaoPautaItemID { get; set; }
        public int ReuniaoPautaID { get; set; }
        public int? ReuniaoConfiguradorPautaID { get; set; }
        public int? ReuniaoPautaItemPaiID { get; set; }
        public int? ProcessoAIJulgamentoID { get; set; }
        public int? ProcessoAtendimentoID { get; set; }
        public int? ProcessoAdministrativoID { get; set; }
        public int? ProcessoAdmDocumentoID { get; set; }
        public ETipoProcessoReuniaoConfiguradorPauta? TipoProcessoValorID { get; set; }
        public int Nivel { get; set; }
        public string Resumo { get; set; }
        public EAcaoReuniaoPautaItem? AcaoValorID { get; set; }
        public int Ordem { get; set; }
        public string OrdemCompleta { get; set; }
        public ESituacaoReuniaoPautaItem SituacaoValorID { get; set; }
        public int UsuarioCadastroID { get; set; }
        public DateTime DataCadastro { get; set; }
        public int? UsuarioAtualizacaoID { get; set; }
        public DateTime? DataAtualizacao { get; set; }

        public virtual ReuniaoPauta Pauta { get; set; }
        public virtual ReuniaoConfiguradorPauta Configurador { get; set; }
        public virtual ReuniaoPautaItem ItemPai { get; set; }
        public virtual ProcessoAIJulgamento JulgamentoProcessoAutoInfracao { get; set; }
        public virtual Processo ProcessoAtendimento { get; set; }
        public virtual ProcessoAdministrativo ProcessoAdministrativo { get; set; }
        public virtual ProcessoAdmDocumento ProcessoAdmDocumento { get; set; }
        public virtual Usuario UsuarioCadastro { get; set; }
        public virtual Usuario UsuarioAtualizacao { get; set; }

        public virtual ICollection<ReuniaoPautaItem> ItensFilhos { get; set; } = new List<ReuniaoPautaItem>();
        public virtual ICollection<ReuniaoItem> ItensReuniao { get; set; } = new List<ReuniaoItem>();

        public IEnumerable<ReuniaoPautaItem> ItensFilhosAtivos => ItensFilhos.Where(x => x.SituacaoValorID == ESituacaoReuniaoPautaItem.ATIVO);

        public string ObterNomeInteressado()
        {
            if (ProcessoAtendimentoID.HasValue)
                return ProcessoAtendimento.Solicitacao.Pessoa.Nome;
            if (ProcessoAIJulgamentoID.HasValue)
                return JulgamentoProcessoAutoInfracao.ProcessoAutoInfracao.AutoInfracao.NomeAutuado;
            return null;
        }

        public bool PossuiProcessosAutoInfracaoOuAtendimentoVinculados()
        {
            if (!ItensFilhosAtivos.Any()) return false;

            if (ItensFilhosAtivos.Any(i => i.EhProcessoAIOuAtendimento())) return true;

            foreach (var item in ItensFilhosAtivos)
            {
                if (!item.ItensFilhosAtivos.Any()) continue;

                if (item.PossuiProcessosAutoInfracaoOuAtendimentoVinculados()) return true;
            }

            return false;
        }

        public bool EhProcessoAIOuAtendimento()
        {
            return ProcessoAtendimentoID.HasValue && TipoProcessoValorID != ETipoProcessoReuniaoConfiguradorPauta.Processo_do_Atendimento_Para_Análise || ProcessoAIJulgamentoID.HasValue;
        }

        internal int ObtemNovoNivel()
        {
            return ItemPai?.Nivel + 1 ?? 1;
        }

        public bool PodeGerarCargaProcessoAtendimento()
        {
            return TipoProcessoValorID == ETipoProcessoReuniaoConfiguradorPauta.Processo_do_Atendimento && !ItensFilhosAtivos.Any();
        }

        public bool PodeGerarCargaProcessoAI()
        {
            return TipoProcessoValorID == ETipoProcessoReuniaoConfiguradorPauta.Auto_Infração && !ItensFilhosAtivos.Any();
        }

        public override bool EstadoValido()
        {
            if (Ordem < 1)
                AdicionarQuebraDeRegra("Informe a ordem!");
            else if (string.IsNullOrEmpty(OrdemCompleta))
                AdicionarQuebraDeRegra("Informe a ordem completa!");

            if (Nivel < 1)
                AdicionarQuebraDeRegra("Informe o nível!");

            if (string.IsNullOrEmpty(Resumo))
                AdicionarQuebraDeRegra("Informe o resumo!");

            if (JulgamentoProcessoAutoInfracao != null)
            {
                JulgamentoProcessoAutoInfracao.ProcessoAutoInfracao.ProcessoAdministrativo.VerificaSeEstaComSituacao(ESituacaoProcessoAdministrativo.ATIVO);
                if (!JulgamentoProcessoAutoInfracao.ProcessoAutoInfracao.ProcessoAdministrativo.EhValido)
                    AdicionarQuebrasDeRegra(JulgamentoProcessoAutoInfracao.ProcessoAutoInfracao.ProcessoAdministrativo.ObterMensagens());

                JulgamentoProcessoAutoInfracao.ProcessoAutoInfracao.VerificaSeEstaComSituacao(ESituacaoProcessoAutoInfracao.AGUARDANDO_DECISÃO);
                if (!JulgamentoProcessoAutoInfracao.ProcessoAutoInfracao.EhValido)
                    AdicionarQuebrasDeRegra(JulgamentoProcessoAutoInfracao.ProcessoAutoInfracao.ObterMensagens());

                if (JulgamentoProcessoAutoInfracao.ProcessoAIInstanciaJulgadora.AreaID != Pauta.ObterAreaID())
                    AdicionarQuebraDeRegra($"O processo nº {JulgamentoProcessoAutoInfracao.ProcessoAutoInfracao.ObterNumeroProtocoloFormatado()} não está aguardando decisão da {Pauta.Agenda?.Area?.DescricaoComSigla}!");
            }

            if (ProcessoAtendimento != null && TipoProcessoValorID != ETipoProcessoReuniaoConfiguradorPauta.Processo_do_Atendimento_Para_Análise)
            {
                ProcessoAtendimento.VerificaSeEstaComSituacao(ESituacaoProcessoAtendimento.DISTRIBUÍDO);
                ProcessoAtendimento.VerificaSePodeSerAdicionadoNaPauataDeReuniao(Pauta.ObterAreaID());

                if (!ProcessoAtendimento.EhValido)
                    AdicionarQuebrasDeRegra(ProcessoAtendimento.ObterMensagens());
            }

            if (ReuniaoPautaItemPaiID.HasValue && ItemPai == null)
                AdicionarQuebraDeRegra("Informe o item para um sub item!");

            if (ProcessoAdministrativoID.HasValue && ProcessoAdmDocumentoID.HasValue)
                AdicionarQuebraDeRegra("Não é permitido informar o documento e o processo administrativo em um único item/subitem!");

            if (SituacaoValorID <= 0)
                AdicionarQuebraDeRegra("Informe a Situação!");

            if (UsuarioCadastroID <= 0)
                AdicionarQuebraDeRegra("Informe o Usuário de Cadastro!");

            if (DataCadastro == MinValue)
                AdicionarQuebraDeRegra("Informe a Data de Cadastro!");

            return EhValido;
        }

        internal void Editar(ReuniaoPautaItem item, int usuarioID)
        {
            VerificaSeEstaComSituacao(ESituacaoReuniaoPautaItem.ATIVO);
            if (!EhValido) return;

            Resumo = item.Resumo;
            AcaoValorID = item.TipoProcessoValorID.HasValue ? item.AcaoValorID : null;

            if (!PossuiProcessosAutoInfracaoOuAtendimentoVinculados() && !EhProcessoAIOuAtendimento())
            {
                TipoProcessoValorID = item.TipoProcessoValorID;
                ProcessoAdmDocumentoID = item.ProcessoAdmDocumentoID;
                ProcessoAdministrativoID = item.ProcessoAdministrativoID;
                ProcessoAtendimentoID = item.ProcessoAtendimentoID;
            }

            EstadoValido();
            if (!EhValido) return;

            InformarUsuarioDataAtualizacao(usuarioID);
        }

        internal void Cancelar(int usuarioID)
        {
            VerificaSeEstaComSituacao(ESituacaoReuniaoPautaItem.ATIVO);
            if (!EhValido) return;

            SituacaoValorID = ESituacaoReuniaoPautaItem.CANCELADO;
            ItensFilhosAtivos.ToList().ForEach(item => item.Cancelar(usuarioID));

            InformarUsuarioDataAtualizacao(usuarioID);
        }

        internal void VerificaSeEstaComSituacao(ESituacaoReuniaoPautaItem situacaoValorID)
        {
            if (SituacaoValorID == situacaoValorID) return;

            AdicionarQuebraDeRegra($"A situação do {(ReuniaoConfiguradorPautaID.HasValue ? "item" : "subitem")} {Resumo} não é {situacaoValorID.Descricao()}!");
        }

        internal void AtualizarOrdem(ReuniaoPautaItem itemOuSubitemAnteriorOuPosterior, int usuarioID)
        {
            var ordemItemOuSubitem = Ordem;
            var ordemCompletaItemOuSubitem = OrdemCompleta;

            Ordem = itemOuSubitemAnteriorOuPosterior.Ordem;
            OrdemCompleta = itemOuSubitemAnteriorOuPosterior.OrdemCompleta;
            AtualizarOrdemCompletaFilhos();
            InformarUsuarioDataAtualizacao(usuarioID);

            itemOuSubitemAnteriorOuPosterior.Ordem = ordemItemOuSubitem;
            itemOuSubitemAnteriorOuPosterior.OrdemCompleta = ordemCompletaItemOuSubitem;
            itemOuSubitemAnteriorOuPosterior.AtualizarOrdemCompletaFilhos();
            itemOuSubitemAnteriorOuPosterior.InformarUsuarioDataAtualizacao(usuarioID);
        }

        internal void InformarOrdemNivelSituacaoUsuarioDataCadastro(int ordem, int nivel, int usuarioID)
        {
            if (ReuniaoPautaItemID > 0) return;

            Ordem = ordem;
            OrdemCompleta = ObterOrdemCompleta();
            Nivel = nivel;
            InformarSituacaoUsuarioDataCadastro(usuarioID);
        }

        internal string ObterOrdemCompleta()
        {
            var ordem = $"{Ordem}";

            if (ItemPai == null) return ordem;

            var itemPai = ItemPai;

            while (itemPai != null)
            {
                ordem = $"{itemPai.Ordem}.{ordem}";

                itemPai = itemPai.ItemPai;
            }

            return ordem;
        }

        internal void AtualizarOrdemCompletaFilhos()
        {
            foreach (var item in ItensFilhosAtivos.OrderBy(x => x.Ordem))
            {
                item.OrdemCompleta = item.ObterOrdemCompleta();
                if (item.ItensFilhosAtivos.Any()) item.AtualizarOrdemCompletaFilhos();
            }
        }

        private void InformarUsuarioDataAtualizacao(int usuarioID)
        {
            UsuarioAtualizacaoID = usuarioID;
            DataAtualizacao = Now;
        }
        private void InformarSituacaoUsuarioDataCadastro(int usuarioID)
        {
            UsuarioCadastroID = usuarioID;
            SituacaoValorID = ESituacaoReuniaoPautaItem.ATIVO;
            DataCadastro = Now;
        }
    }
}