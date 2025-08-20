namespace Domain.Logic.Entities.Diaria.Solicitacao
{
    using AlcadaAprovacao;
    using Architecture;
    using Autenticacao;
    using Cadastro;
    using Cadastro.Arquivo;
    using Cadastro.PF;
    using Commons.Util;
    using ConstantTypes;
    using ConstantTypes.Diaria;
    using Cotacao;
    using Documento;
    using PrestacaoConta;
    using Processo.Administrativo;
    using Reembolso;
    using Reuniao.Agenda;
    using SolicitacaoDevolucao;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using static System.DateTime;

    public partial class DiariaSolicitacao : BaseEntity
    {
        public int DiariaSolicitacaoID { get; set; }
        public int? DiariaSolicitacaoPaiID { get; set; }
        public int? DiariaSolicitacaoOrigemCopiaID { get; set; }
        public int? ProcessoAdministrativoID { get; set; }
        public long? ProtocoloID { get; set; }
        public int PessoaFisicaID { get; set; }
        public string Nome { get; set; }
        public ETipoBeneficiario TipoBeneficiarioValorID { get; set; }
        public ETipoParticipacao TipoParticipacaoValorID { get; set; }
        public DateTime? DataInicioEvento { get; set; }
        public DateTime? DataFimEvento { get; set; }
        public bool ValorEventoPagoCrea { get; set; }
        public decimal? ValorEvento { get; set; }
        public int? AgendaReuniaoID { get; set; }
        public string Objetivo { get; set; }
        public string Justificativa { get; set; }
        public int? DiariaAlcadaAprovacaoID { get; set; }
        public int? OrdemAprovadorAtual { get; set; }
        public int? DiariaAutorizadorID { get; set; }
        public int? UsuarioAutorizadorID { get; set; }
        public DateTime? DataAutorizacao { get; set; }
        public int? DiariaMotivoID { get; set; }
        public int? DiariaMotivoBloqueioID { get; set; }
        public string JustificativaRejeicaoCorrecao { get; set; }
        public string JustificativaAutorizacao { get; set; }
        public int? DiariaSolicitacaoDisponibilidadeOrcamentariaValidaID { get; set; }
        public EAcaoDiariaSolicitacao UltimaAcaoValorID { get; set; }
        public int? DiariaPrestacaoContaValidaID { get; set; }
        public int? DiariaDevolucaoValorValidaID { get; set; }
        public DateTime? DataConclusao { get; set; }
        public Guid Id { get; set; }
        public int? DiariaCotacaoValidaID { get; set; }
        public DateTime? DataPagamento { get; set; }
        public string MemoriaCalculoEventoExterno { get; set; }
        public decimal? ValorTotalDiariaEventoExterno { get; set; }

        public ESituacaoDiariaSolicitacao SituacaoValorID { get; set; }
        public int UsuarioCadastroID { get; set; }
        public DateTime DataCadastro { get; set; }
        public int? UsuarioAtualizacaoID { get; set; }
        public DateTime? DataAtualizacao { get; set; }

        public virtual DiariaSolicitacao SolicitacaoPai { get; set; }
        public virtual DiariaSolicitacao SolicitacaoOrigemCopia { get; set; }
        public virtual Protocolo Protocolo { get; set; }
        public virtual ProcessoAdministrativo ProcessoAdministrativo { get; set; }
        public virtual PessoaFisica PessoaFisica { get; set; }
        public virtual AgendaReuniao AgendaReuniao { get; set; }
        public virtual DiariaAlcadaAprovacao AlcadaAprovacao { get; set; }
        public virtual DiariaAutorizador Autorizador { get; set; }
        public virtual DiariaMotivo Motivo { get; set; }
        public virtual DiariaMotivo MotivoBloqueio { get; set; }

        public virtual DiariaSolicitacaoDisponibilidadeOrcamentaria DisponibilidadeOrcamentariaValida { get; set; }
        public virtual DiariaPrestacaoConta PrestacaoContaValida { get; set; }
        public virtual DiariaDevolucaoValor DevolucaoValorValida { get; set; }
        public virtual DiariaCotacao DiariaCotacaoValida { get; set; }
        public virtual Usuario UsuarioCadastro { get; set; }
        public virtual Usuario UsuarioAtualizacao { get; set; }
        public virtual Usuario UsuarioAutorizador { get; set; }

        public virtual ICollection<DiariaSolicitacaoHistorico> Historicos { get; set; } = new List<DiariaSolicitacaoHistorico>();
        public virtual ICollection<DiariaSolicitacaoRoteiro> Roteiros { get; set; } = new List<DiariaSolicitacaoRoteiro>();
        public virtual ICollection<DiariaSolicitacaoAnexo> Anexos { get; set; } = new List<DiariaSolicitacaoAnexo>();
        public virtual ICollection<DiariaSolicitacaoAprovacao> Aprovacoes { get; set; } = new List<DiariaSolicitacaoAprovacao>();
        public virtual ICollection<DiariaSolicitacaoDisponibilidadeOrcamentaria> DisponibilidadesOrcamentarias { get; set; } = new List<DiariaSolicitacaoDisponibilidadeOrcamentaria>();
        public virtual ICollection<DiariaSolicitacao> SolicitacoesSubstitutas { get; set; } = new List<DiariaSolicitacao>();
        public virtual ICollection<DiariaSolicitacao> SolicitacoesCopiasFilhas { get; set; } = new List<DiariaSolicitacao>();
        public virtual ICollection<DiariaPrestacaoConta> PrestacoesDeConta { get; set; } = new List<DiariaPrestacaoConta>();
        public virtual ICollection<DiariaDevolucaoValor> DevolucaoDeValores { get; set; } = new List<DiariaDevolucaoValor>();
        public virtual ICollection<DiariaSolicitacaoBloqueio> Bloqueios { get; set; } = new List<DiariaSolicitacaoBloqueio>();
        public virtual ICollection<DiariaCotacao> Cotacoes { get; set; } = new List<DiariaCotacao>();
        public virtual ICollection<DiariaReembolso> Reembolsos { get; set; } = new List<DiariaReembolso>();
        public virtual ICollection<DiariaDocumento> Documentos { get; set; } = new List<DiariaDocumento>();

        public Anexo Anexo { get; set; }

        public IEnumerable<DiariaSolicitacaoRoteiro> RoteirosValidos => Roteiros.Where(r => !r.Cancelado && new[] { ESituacaoDiariaSolicitacaoRoteiro.ATIVO, ESituacaoDiariaSolicitacaoRoteiro.PENDENTE }.Contains(r.SituacaoValorID));
        public IEnumerable<DiariaSolicitacaoRoteiro> RoteirosAtivos => Roteiros.Where(r => r.SituacaoValorID == ESituacaoDiariaSolicitacaoRoteiro.ATIVO);
        public IEnumerable<DiariaSolicitacaoRoteiro> RoteirosPassagensAtivos => RoteirosAtivos.Where(r => new[] { EMeioTransporte.Ônibus, EMeioTransporte.Aéreo }.Contains(r.MeioTransporteValorID));
        public IEnumerable<DiariaSolicitacaoRoteiro> RoteirosCancelados => Roteiros.Where(r => r.SituacaoValorID == ESituacaoDiariaSolicitacaoRoteiro.CANCELADO);
        public IEnumerable<DiariaSolicitacaoAnexo> AnexosAtivos => Anexos.Where(x => x.SituacaoValorID == ESituacaoDiariaSolicitacaoSumarioAnexo.ATIVO);
        public IEnumerable<DiariaSolicitacaoDisponibilidadeOrcamentaria> DisponibilidadesOrcamentariasAtivas => DisponibilidadesOrcamentarias.Where(x => x.SituacaoValorID == ESituacaoDiariaSolicitacaoDisponibilidadeOrcamentaria.ATIVA);
        public IEnumerable<DiariaPrestacaoConta> PrestacoesDeContaAtivas => PrestacoesDeConta.Where(x => x.SituacaoValorID == ESituacaoDiariaPrestacaoConta.ATIVA);
        public IEnumerable<DiariaDevolucaoValor> DevolucaoDeValoresPendentes => DevolucaoDeValores.Where(x => x.SituacaoValorID == ESituacaoDiariaDevolucaoValor.PENDENTE);
        public IEnumerable<DiariaSolicitacaoBloqueio> BloqueiosAtivos => Bloqueios.Where(x => x.SituacaoValorID == ESituacaoDiariaSolicitacaoBloqueio.ATIVO);

        public override bool EstadoValido()
        {
            EstadoValidoDadosBeneficiario();
            EstadoValidoTipoParticipacao();
            EstadoValidoRoteiros();
            EstadoValidoComplemento();
            EstadoValidoAlcadaAprovacao();
            EstadoValidoDemonstrativoDespesa();
            return EhValido;
        }

        internal bool DeveAnexarDocumentosDoReembolsoDoProcessoAdm()
        {
            return Reembolsos.Any(r => new[] { ESituacaoDiariaReembolso.AUTORIZADO, ESituacaoDiariaReembolso.FINALIZADO }.Contains(r.SituacaoValorID) && ProcessoAdministrativo.DocumentosComSituacao(ESituacaoProcessoAdmDocumento.ATIVO).All(d => d.SumarioAnexoID != r.SumarioAnexoID));
        }

        public Guid? ObterDiariaSolicitacaoGuidPai()
        {
            return SolicitacaoPai?.Id;
        }

        public int? ObterDiariaSolicitacaoIDSubstituta()
        {
            return ObterUltimaSolicitacaoSubstituta()?.DiariaSolicitacaoID;
        }

        public Guid? ObterDiariaSolicitacaoGuidSubstituta()
        {
            return ObterUltimaSolicitacaoSubstituta()?.Id;
        }

        public DiariaSolicitacao ObterUltimaSolicitacaoSubstituta()
        {
            return SolicitacoesSubstitutas.LastOrDefault();
        }

        internal int ObterTotalDeDias()
        {
            var total = 0;

            foreach (var roteiro in RoteirosAtivos.Where(r => !r.Retorno).OrderBy(r => r.Numero))
            {
                total += roteiro.ObterTotalDiasEntrePeriodo(RoteirosAtivos.OrderBy(r => r.Numero).FirstOrDefault(r => r.Numero > roteiro.Numero));
            }

            return total;
        }

        internal void AdicionarHistorico(EAcaoDiariaSolicitacao acao, DiariaSolicitacao solicitacaoEdicao, int usuarioID)
        {
            var historico = new DiariaSolicitacaoHistorico(acao, this, solicitacaoEdicao, usuarioID);
            if (historico.EstadoValido())
                Historicos.Add(historico);
            else
            {
                AdicionarMensagens(historico.ObterMensagens());
                EhValido = false;
            }
        }

        internal void AdicionarAnexo(DiariaSolicitacaoAnexo anexo)
        {
            if (anexo.EstadoValido())
                Anexos.Add(anexo);
            else
            {
                AdicionarMensagens(anexo.ObterMensagens());
                EhValido = false;
            }
        }

        public bool PodeSerAlterada()
        {
            if (!EhValido) return false;

            var mensagensAnteriores = new List<Mensagem>(ObterMensagens());
            VerificaSeEstaComSituacao(ESituacaoDiariaSolicitacao.PENDENTE);
            if (EhValido) return true;

            LimparMensagem();
            AdicionarMensagens(mensagensAnteriores);
            EhValido = true;
            return false;
        }

        internal void VerificaSeEstaComSituacao(ESituacaoDiariaSolicitacao situacao)
        {
            if (SituacaoValorID == situacao) return;

            AdicionarQuebraDeRegra($"A situação da solicitação de diária{(Protocolo != null ? $" {Protocolo.ProtocoloFormatado}" : string.Empty)} não é {situacao.Descricao()}!");
        }

        internal void VerificaSeEstaComSituacao(ESituacaoDiariaSolicitacao[] situacoes)
        {
            if (situacoes.Contains(SituacaoValorID)) return;

            AdicionarQuebraDeRegra($"A situação da solicitação de diária{(Protocolo != null ? $" {Protocolo.ProtocoloFormatado}" : string.Empty)} não é {string.Join(", ", situacoes.Select(x => x.Descricao()).ToList())}!");
        }

        internal string ObterMensagemEnviarEmailNotificacao()
        {
            var mensagem = string.Empty;
            var aprovador = AlcadaAprovacao.AprovadoresAtivos.FirstOrDefault(a => a.Ordem == OrdemAprovadorAtual);

            switch (SituacaoValorID)
            {
                case ESituacaoDiariaSolicitacao.AGUARDANDO_APROVAÇÃO:
                    mensagem = $"A aprovação da solicitação de diária Nº <b>{Protocolo.ProtocoloFormatado}</b> foi solicitada para o cargo <b>{aprovador?.Cargo}</b> da área <b>{aprovador?.Area}</b>.";
                    break;
                case ESituacaoDiariaSolicitacao.AGUARDANDO_COTAÇÃO:
                case ESituacaoDiariaSolicitacao.AGUARDANDO_DISPONIBILIDADE_ORÇAMENTÁRIA:
                    mensagem = $"A solicitação de diária Nº <b>{Protocolo.ProtocoloFormatado}</b> foi atualizada para <b>{SituacaoValorID.Descricao().ToLower()}</b> pelo cargo <b>{aprovador?.Cargo}</b> da área <b>{aprovador?.Area}</b>.";
                    break;
                case ESituacaoDiariaSolicitacao.REJEITADA:
                    mensagem = $"A solicitação de diária Nº <b>{Protocolo.ProtocoloFormatado}</b> foi <b>{SituacaoValorID.Descricao().ToLower()}</b> pelo cargo <b>{aprovador?.Cargo}</b> da área <b>{aprovador?.Area}</b>.";
                    break;
                case ESituacaoDiariaSolicitacao.AGUARDANDO_CORREÇÃO:
                    mensagem = $"A correção da solicitação de diária Nº <b>{Protocolo.ProtocoloFormatado}</b> foi solicitada pelo cargo <b>{aprovador?.Cargo}</b> da área <b>{aprovador?.Area}</b>.";
                    break;

                case ESituacaoDiariaSolicitacao.AGUARDANDO_ANÁLISE_DA_PRESTAÇÃO_DE_CONTAS:
                    mensagem = $"A solicitação de diária Nº <b>{Protocolo.ProtocoloFormatado}</b> está <b>{SituacaoValorID.Descricao().ToLower()}</b>.<br>Referente a prestação de contas Nº <b>{PrestacoesDeContaAtivas?.LastOrDefault()?.Protocolo?.ProtocoloFormatado}</b>.";
                    break;
            }

            return mensagem;
        }

        internal bool DeveGerarProcessoAdministrativo()
        {
            return SituacaoValorID == ESituacaoDiariaSolicitacao.GERAR_PROCESSO && !ProcessoAdministrativoID.HasValue;
        }

        internal void InformarProcessoAdministrativo(ProcessoAdministrativo processoAdm, int usuarioID)
        {
            VerificaSeEstaComSituacao(ESituacaoDiariaSolicitacao.GERAR_PROCESSO);
            if (!EhValido) return;

            foreach (var anexo in AnexosAtivos)
            {
                anexo.VincularProcessoAdmDocumento(processoAdm.ObterDocumentoAtivoPorSumarioAnexoID(anexo.SumarioAnexoID));
                if (anexo.EhValido) continue;

                AdicionarQuebrasDeRegra(anexo.ObterMensagens());
                return;
            }

            ProcessoAdministrativoID = processoAdm.ProcessoAdministrativoID;
            AtualizarSituacaoGerandoHistorico(ESituacaoDiariaSolicitacao.AGUARDANDO_ASSINATURA, EAcaoDiariaSolicitacao.Atualizar_Situação, usuarioID);
        }

        private void InformarUltimaAcaoEUsuarioDataAtualizacao(EAcaoDiariaSolicitacao acao, int usuarioID)
        {
            UltimaAcaoValorID = acao;
            AtribuirDataAtualizacaoUsuarioAtualizacao(usuarioID);
        }
        private void AtualizarSituacaoEUsuarioDataAtualizacao(ESituacaoDiariaSolicitacao situacao, int usuarioID)
        {
            SituacaoValorID = situacao;
            AtribuirDataAtualizacaoUsuarioAtualizacao(usuarioID);
        }
        private void AtribuirDataAtualizacaoUsuarioAtualizacao(int usuarioID)
        {
            DataAtualizacao = Now;
            UsuarioAtualizacaoID = usuarioID;
        }
        private void AtualizarSituacaoGerandoHistorico(ESituacaoDiariaSolicitacao situacao, EAcaoDiariaSolicitacao acao, int usuarioID)
        {
            SituacaoValorID = situacao;
            AtribuirDataAtualizacaoUsuarioAtualizacao(usuarioID);
            AdicionarHistorico(acao, null, usuarioID);
        }
        private void GerarId()
        {
            if (Id != Guid.Empty) return;

            Id = Guid.NewGuid();
        }
    }
}