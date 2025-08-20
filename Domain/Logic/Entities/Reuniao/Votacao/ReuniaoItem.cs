namespace Domain.Logic.Entities.Reuniao.Votacao
{
    using Architecture;
    using Atendimento;
    using Autenticacao;
    using Commons.Util;
    using ConstantTypes;
    using ConstantTypes.Reuniao;
    using Pauta;
    using Processo.Administrativo;
    using Processo.Administrativo.Documento;
    using Processo.AutoInfracao.Julgamento;
    using System;
    using System.Collections.Generic;
    using System.Globalization;
    using System.Linq;
    using static System.DateTime;
    public class ReuniaoItem : BaseEntity
    {
        public ReuniaoItem() { }

        public ReuniaoItem(ReuniaoItem itemPai, ReuniaoPautaItem itemPauta, int usuarioID)
        {
            ItemPai = itemPai;
            ItemPauta = itemPauta;
            ReuniaoPautaItemID = itemPauta.ReuniaoPautaItemID;
            Ordem = itemPauta.Ordem;
            OrdemCompleta = itemPauta.OrdemCompleta;
            Nivel = itemPauta.Nivel;
            Resumo = itemPauta.Resumo;
            AcaoValorID = itemPauta.AcaoValorID;
            TipoProcessoValorID = itemPauta.TipoProcessoValorID;
            ProcessoAIJulgamentoID = itemPauta.ProcessoAIJulgamentoID;
            ProcessoAtendimentoID = itemPauta.ProcessoAtendimentoID;
            ProcessoAdministrativoID = itemPauta.ProcessoAdministrativoID;
            ProcessoAdmDocumentoID = itemPauta.ProcessoAdmDocumentoID;
            Historicos.Add(new ReuniaoItemHistorico(Ordem, Resumo, AcaoValorID, usuarioID));

            SituacaoValorID = ESituacaoReuniaoItem.ATIVO;
            UsuarioCadastroID = usuarioID;
            DataCadastro = Now;

            ValidarItemDePauta();
        }

        public ReuniaoItem(ReuniaoItem itemPai, int ordem, int nivel, EAcaoReuniaoPautaItem acaoValorID, string resumo, int usuarioID)
        {
            ItemPai = itemPai;
            ReuniaoItemPaiID = itemPai?.ReuniaoItemID;
            Nivel = nivel;
            Resumo = resumo;
            AcaoValorID = acaoValorID;
            Ordem = ordem;
            OrdemCompleta = ObterOrdemCompleta();
            Historicos.Add(new ReuniaoItemHistorico(Ordem, Resumo, AcaoValorID, usuarioID));

            TipoProcessoValorID = ETipoProcessoReuniaoConfiguradorPauta.Não_Se_Aplica;
            SituacaoValorID = ESituacaoReuniaoItem.ATIVO;
            UsuarioCadastroID = usuarioID;
            DataCadastro = Now;
        }

        public int ReuniaoItemID { get; set; }
        public int ReuniaoID { get; set; }
        public int? ReuniaoItemPaiID { get; set; }
        public int? ReuniaoPautaItemID { get; set; }
        public int Ordem { get; set; }
        public string OrdemCompleta { get; set; }
        public int Nivel { get; set; }
        public string Resumo { get; set; }
        public EAcaoReuniaoPautaItem? AcaoValorID { get; set; }
        public ETipoProcessoReuniaoConfiguradorPauta? TipoProcessoValorID { get; set; }
        public int? ProcessoAIJulgamentoID { get; set; }
        public int? ProcessoAtendimentoID { get; set; }
        public int? ProcessoAdministrativoID { get; set; }
        public int? ProcessoAdmDocumentoID { get; set; }
        public string Observacao { get; set; }
        public int? ReuniaoParticipantePedidoVistasID { get; set; }
        public ESituacaoReuniaoItem SituacaoValorID { get; set; }
        public int UsuarioCadastroID { get; set; }
        public DateTime DataCadastro { get; set; }
        public int? UsuarioAtualizacaoID { get; set; }
        public DateTime? DataAtualizacao { get; set; }

        public virtual Reuniao Reuniao { get; set; }
        public virtual ReuniaoItem ItemPai { get; set; }
        public virtual ReuniaoPautaItem ItemPauta { get; set; }
        public virtual ProcessoAIJulgamento Julgamento { get; set; }
        public virtual Processo ProcessoAtendimento { get; set; }
        public virtual ProcessoAdministrativo ProcessoAdministrativo { get; set; }
        public virtual ProcessoAdmDocumento Documento { get; set; }
        public virtual ReuniaoParticipante ParticipantePedidoVistas { get; set; }
        public virtual Usuario UsuarioCadastro { get; set; }
        public virtual Usuario UsuarioAtualizacao { get; set; }

        public virtual ICollection<ReuniaoItem> Filhos { get; set; } = new List<ReuniaoItem>();
        public virtual ICollection<ReuniaoItemHistorico> Historicos { get; set; } = new List<ReuniaoItemHistorico>();
        public virtual ICollection<ReuniaoVotacaoItem> Votacoes { get; set; } = new List<ReuniaoVotacaoItem>();

        public bool ItemEhProcessoAutoInfracaoOuProcessoAtendimento => ProcessoAIJulgamentoID.HasValue || ProcessoAtendimentoID.HasValue;
        

        internal string ObterOrdemComResumoRemovendoHtml()
        {
            return $"{OrdemCompleta} - {ObterResumoCompleto().RemoveTagHtml()}";
        }

        internal string ObterNummeroProcessoNomeInteressadoParaAta() 
        {
            //if (ProcessoAdmDocumentoID.HasValue)
            //    return $"Processo n. {Documento?.Processo?.NumeroProtocoloFormatado} Interessado: {Documento?.Processo?.ObterNomeInteressados()}.";

            //if (ProcessoAdministrativoID.HasValue)
            //    return $"Processo n. {ProcessoAdministrativo?.NumeroProtocoloFormatado} Interessado: {ProcessoAdministrativo?.ObterNomeInteressados()}.";

            if (ProcessoAtendimentoID.HasValue)
                return $"Processo n. {ProcessoAtendimento?.ObterNumeroProtocoloFormatado()} Interessado: {ProcessoAtendimento.ObterNomeSolicitante()}.";

            if (ProcessoAIJulgamentoID.HasValue)
                return $"Processo n. {Julgamento?.ProcessoAutoInfracao?.ProcessoAdministrativo?.NumeroProtocoloFormatado} Interessado: {Julgamento?.ProcessoAutoInfracao?.ProcessoAdministrativo?.ObterNomeInteressados()}.";


            return null;
        }

        public bool EhProcessoAdm()
        {
            return ProcessoAdministrativoID.HasValue || ProcessoAdmDocumentoID.HasValue;
        }

        public bool EhItemGenerico()
        {
            return ProcessoAdministrativoID == null && ProcessoAtendimentoID == null &&
                   ProcessoAIJulgamentoID == null && ProcessoAdmDocumentoID == null;
        }

        public string ObterResumoCompleto()
        {
            var resumo = Resumo;

            if (ReuniaoItemPaiID == null || ItemPai == null) return resumo;

            var itemPai = ItemPai;

            while (itemPai != null)
            {
                resumo = $"{itemPai.Resumo} => {resumo}";

                itemPai = itemPai.ItemPai;
            }

            return resumo;
        }

        public string ObterResumoParaAta()
        {
            var resumo = $"<b>{OrdemCompleta})</b> {Resumo}";

            if (!resumo.StartsWith("<b>") && (!Filhos.Any() || !Votacoes.Any(x => x.SituacaoValorID == ESituacaoReuniaoVotacaoItem.ATIVO)))
                resumo = $"<b>{resumo}</b>";

            if (!ReuniaoPautaItemID.HasValue)
                resumo += " <b>(Extra pauta)</b>";

            switch (SituacaoValorID)
            {
                case ESituacaoReuniaoItem.ATIVO:
                    if (resumo.ToLower().Contains("verificação do quórum") || resumo.ToLower().Contains("verificação de quórum"))
                        resumo += $" Presentes os(as) Senhores(as) Conselheiros(as) Regionais: {string.Join("; ", Reuniao.ObterParticipantesPresentesNaVerificacaoDoQuorum().Select(x => x.ObterNome()))}.";

                    if (resumo.ToLower().Contains("comunicados") && Nivel == 1)
                    {
                        if (Reuniao.ObterConvocadosAusenciaJustificada().Any())
                            resumo += $" a) De Conselheiros.Ausências Justificadas dos Senhores(as) Conselheiros(as): {string.Join(", ", Reuniao.ObterConvocadosAusenciaJustificada().Select(x => x.ObterNome()))}.";
                        if (Reuniao.ObterConvocadosAusenciaNaoJustificada().Any())
                            resumo += $" Ausências Injustificadas dos Senhores(as) Conselheiros(as): {string.Join(", ", Reuniao.ObterConvocadosAusenciaNaoJustificada().Select(x => x.ObterNome()))}.";
                    }

                    break;
                case ESituacaoReuniaoItem.PEDIDO_VISTAS:
                    resumo += $" <b>(Pedido de vistas)</b> - {ParticipantePedidoVistas.ObterParticipanteComCargoETitulo()}";
                    break;
                case ESituacaoReuniaoItem.ENCERRADO:
                    resumo = $" <b>{OrdemCompleta})</b> {ObterNummeroProcessoNomeInteressadoParaAta()} {Votacoes.LastOrDefault()?.ObterTextoVotacaoAta()}";
                    break;
                case ESituacaoReuniaoItem.EXCLUÍDO:
                    resumo += " <b>(Removido da reunião)</b>";
                    break;
            }

            return resumo.RemoveStyleHtml();
        }


        internal void VerificaSeEstaComSituacao(ESituacaoReuniaoItem situacaoValorID)
        {
            if (SituacaoValorID == situacaoValorID) return;

            AdicionarQuebraDeRegra($"A situação do {(ReuniaoItemPaiID.HasValue ? "subitem" : "item")} {OrdemCompleta} - {Resumo} não é {situacaoValorID.Descricao()}!");
        }

        internal void AdicionarHistorico(ReuniaoItemHistorico historico)
        {
            if (historico.EstadoValido())
                Historicos.Add(historico);
            else
                AdicionarQuebrasDeRegra(historico.ObterMensagens());
        }

        internal void Editar(string resumo, EAcaoReuniaoPautaItem? acaoValorID, int usuarioID)
        {
            VerificaSeEstaComSituacao(ESituacaoReuniaoItem.ATIVO);
            if (!EhValido) return;

            AcaoValorID = acaoValorID;
            Resumo = resumo;
            DataAtualizacao = Now;
            UsuarioAtualizacaoID = usuarioID;

            EstadoValidoEditarItemSubItem();
            if (!EhValido) return;

            AdicionarHistorico(new ReuniaoItemHistorico(Ordem, Resumo, AcaoValorID, usuarioID));
        }

        internal void PedirVistas(ReuniaoParticipante participante, int usuarioID)
        {
            VerificaSeEstaComSituacao(ESituacaoReuniaoItem.ATIVO);
            if (!EhValido) return;

            if (participante == null)
            {
                AdicionarQuebraDeRegra("Participante não encontrado!");
                return;
            }

            if (participante.AcaoValorID != EAcaoParticipanteReuniao.Vota)
            {
                AdicionarQuebraDeRegra($"O participante {participante.Usuario?.Nome} não pode solicitar vistas do {(ReuniaoItemPaiID.HasValue ? "subitem" : "item")} {OrdemCompleta} - {Resumo} porque o mesmo não participa da votação na reunião!");
                return;
            }

            if (Filhos.Any())
            {
                AdicionarQuebraDeRegra($"O participante {participante.Usuario?.Nome} não pode solicitar vistas do {(ReuniaoItemPaiID.HasValue ? "subitem" : "item")} {OrdemCompleta} - {Resumo} porque o mesmo possui filhos!");
                return;
            }

            ParticipantePedidoVistas = participante;
            ReuniaoParticipantePedidoVistasID = participante?.ReuniaoParticipanteID;
            SituacaoValorID = ESituacaoReuniaoItem.PEDIDO_VISTAS;

            AdicionarHistorico(new ReuniaoItemHistorico(participante, usuarioID));
            if (!EhValido) return;

            InformarUsuarioDataAtualizacao(usuarioID);
        }

        internal void RemoverPedidoVistas(int usuarioID)
        {
            VerificaSeEstaComSituacao(ESituacaoReuniaoItem.PEDIDO_VISTAS);
            if (!EhValido) return;

            ParticipantePedidoVistas = null;
            ReuniaoParticipantePedidoVistasID = null;
            AtualizarSituacao(ESituacaoReuniaoItem.ATIVO, usuarioID);
        }

        internal void Remover(int usuarioID)
        {
            VerificaSeEstaComSituacao(ESituacaoReuniaoItem.ATIVO);
            if (!EhValido) return;

            if (Filhos.Any())
            {
                AdicionarQuebraDeRegra($"O {(ReuniaoItemPaiID.HasValue ? "subitem" : "item")} {OrdemCompleta} - {Resumo} não pode ter vistas solicitada porque o mesmo possui itens filhos!");
                return;
            }

            AtualizarSituacao(ESituacaoReuniaoItem.EXCLUÍDO, usuarioID);
        }

        internal void Reativar(int usuarioID)
        {
            VerificaSeEstaComSituacao(ESituacaoReuniaoItem.EXCLUÍDO);
            if (!EhValido) return;

            AtualizarSituacao(ESituacaoReuniaoItem.ATIVO, usuarioID);
        }

        internal void AtualizarOrdem(ReuniaoItem itemOuSubitemAnteriorOuPosterior, int usuarioID)
        {
            VerificaSeEstaComSituacao(ESituacaoReuniaoItem.ATIVO);
            if (!EhValido) return;

            itemOuSubitemAnteriorOuPosterior.VerificaSeEstaComSituacao(ESituacaoReuniaoItem.ATIVO);
            if (!itemOuSubitemAnteriorOuPosterior.EhValido)
            {
                AdicionarQuebrasDeRegra(itemOuSubitemAnteriorOuPosterior.ObterMensagens());
                return;
            }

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

        public override bool EstadoValido()
        {
            if (Ordem < 1)
                AdicionarQuebraDeRegra("Informe a ordem!");

            if (Nivel < 1)
                AdicionarQuebraDeRegra("Informe o nível!");

            if (string.IsNullOrEmpty(Resumo))
                AdicionarQuebraDeRegra("Informe o resumo!");

            if (SituacaoValorID <= 0)
                AdicionarQuebraDeRegra("Obrigatório informar a situação!");

            if (UsuarioCadastroID <= 0)
                AdicionarQuebraDeRegra("Obrigatório informar o usuário de cadastro!");

            if (DataCadastro == MinValue)
                AdicionarQuebraDeRegra("Obrigatório informar a data de cadastro!");

            if (!Historicos.Any())
                AdicionarQuebraDeRegra("Obrigatório informar o histórico!");
            else
                Historicos.ToList().Where(h => !h.EstadoValido()).ToList().ForEach(historico => AdicionarQuebrasDeRegra(historico.ObterMensagens()));

            return EhValido;
        }

        internal void AtualizarOrdemCompletaFilhos()
        {
            foreach (var item in Filhos.OrderBy(x => x.Ordem))
            {
                item.OrdemCompleta = item.ObterOrdemCompleta();
                if (item.Filhos.Any()) item.AtualizarOrdemCompletaFilhos();
            }
        }

        public void EstadoValidoInserirItemSubItem()
        {
            EstadoValido();
            if (!EhValido) return;

            if (!AcaoValorID.HasValue)
                AdicionarQuebraDeRegra("Obrigatório informar a ação!");

            if (!TipoProcessoValorID.HasValue)
                AdicionarQuebraDeRegra("Obrigatório informar o tipo do processo!");
        }

        internal void AtualizarSituacao(ESituacaoReuniaoItem situacaoValorID, int usuarioID)
        {
            SituacaoValorID = situacaoValorID;

            AdicionarHistorico(new ReuniaoItemHistorico(situacaoValorID, usuarioID));
            if (!EhValido) return;

            InformarUsuarioDataAtualizacao(usuarioID);
        }
        private void ValidarItemDePauta()
        {
            if (ItemPauta.Ordem != Ordem)
                AdicionarQuebraDeRegra("A ordem deve ser a ordem do item da pauta!");

            if (ItemPauta.Nivel != Nivel)
                AdicionarQuebraDeRegra("O nível deve ser o nível do item da pauta!");

            if (ItemPauta.Resumo != Resumo)
                AdicionarQuebraDeRegra("O resumo deve ser o resumo do item da pauta!");

            if (ItemPauta.AcaoValorID != AcaoValorID)
                AdicionarQuebraDeRegra("A ação deve ser a ação do item da pauta!");

            if (ItemPauta.TipoProcessoValorID != TipoProcessoValorID)
                AdicionarQuebraDeRegra("O tipo do processo deve ser o tipo do processo do item da pauta!");

            if (ItemPauta.ProcessoAIJulgamentoID != ProcessoAIJulgamentoID)
                AdicionarQuebraDeRegra("O julgamento deve ser o julgamento do item da pauta!");

            if (ItemPauta.ProcessoAtendimentoID != ProcessoAtendimentoID)
                AdicionarQuebraDeRegra(
                    "O processo do atendimento deve ser o processo do atendimento do item da pauta!");

            if (ItemPauta.ProcessoAdministrativoID != ProcessoAdministrativoID)
                AdicionarQuebraDeRegra("O processo adm deve ser o processo adm do item da pauta!");

            if (ItemPauta.ProcessoAdmDocumentoID != ProcessoAdmDocumentoID)
                AdicionarQuebraDeRegra("O documento deve ser o documento do item da pauta!");

            if (ItemPauta.ReuniaoPautaItemPaiID.HasValue && ItemPai == null)
                AdicionarQuebraDeRegra($"O item {Resumo} deve possuir pai!");
        }
        private void InformarUsuarioDataAtualizacao(int usuarioID)
        {
            UsuarioAtualizacaoID = usuarioID;
            DataAtualizacao = Now;
        }
        private string ObterOrdemCompleta()
        {
            var ordem = $"{Ordem}";

            if (ReuniaoItemPaiID == null || ItemPai == null) return ordem;

            var itemPai = ItemPai;

            while (itemPai != null)
            {
                ordem = $"{itemPai.Ordem}.{ordem}";

                itemPai = itemPai.ItemPai;
            }

            return ordem;
        }
        private void EstadoValidoEditarItemSubItem()
        {
            EstadoValido();
            if (!EhValido) return;

            if (!AcaoValorID.HasValue && (ItemEhProcessoAutoInfracaoOuProcessoAtendimento || ProcessoAdministrativoID.HasValue || ProcessoAdmDocumentoID.HasValue))
                AdicionarQuebraDeRegra("Obrigatório informar a ação!");
        }
    }
}