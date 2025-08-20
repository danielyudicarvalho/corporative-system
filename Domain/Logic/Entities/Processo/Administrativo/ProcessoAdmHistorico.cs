namespace Domain.Logic.Entities.Processo.Administrativo
{
    using System.Linq;
    using System;
    using Architecture;
    using ConstantTypes;
    using ConstantTypes.Processo.Administrativo;
    using Administracao;
    using Autenticacao;
    using System.Collections.Generic;
    using static System.DateTime;
    using Classificacao;
    public class ProcessoAdmHistorico : BaseEntity
    {
        public ProcessoAdmHistorico() { }

        public ProcessoAdmHistorico(EAcaoProcessoAdministrativo acaoProcessoAdministrativo, int usuarioID)
        {
            DataAcao = Now;
            UsuarioAcaoID = usuarioID;
            AcaoValorID = acaoProcessoAdministrativo;
        }
        public int ProcessoAdmHistoricoID { get; set; }
        public int ProcessoAdministrativoID { get; set; }
        public EAcaoProcessoAdministrativo AcaoValorID { get; set; }
        public int UsuarioAcaoID { get; set; }
        public DateTime DataAcao { get; set; }
        public string AreaInteressadaDescricao { get; set; }
        public int? AreaInteressadaID { get; set; }
        public string NumeroProtocolo { get; set; }
        public DateTime? DataGeracaoProtocolo { get; set; }
        public int? AreaAtualID { get; set; }
        public int? AreaOrigemID { get; set; }
        public ESituacaoProcessoAdministrativo? SituacaoValorID { get; set; }
        public string Assunto { get; set; }
        public int? ServicoID { get; set; }
        public int? UsuarioRecebimentoAtualID { get; set; }
        public int? UsuarioAtribuicaoID { get; set; }
        public ENivelAcessoProcessoAdministrativo? NivelAcessoValorID { get; set; }
        public string Descricao { get; set; }
        public int? ProcessoMotivoID { get; set; }
        public int? ClassificacaoProcessoAdmID { get; set; }
        public int? ProcessoAdministrativoAnexadoID { get; set; }

        public virtual ProcessoAdministrativo ProcessoAdministrativo { get; set; }
        public virtual ProcessoAdministrativo ProcessoAdministrativoAnexado { get; set; }
        public virtual Usuario UsuarioAcao { get; set; }
        public virtual Usuario UsuarioRecebimentoAtual { get; set; }
        public virtual Usuario UsuarioAtribuicao { get; set; }
        public virtual Area AreaInteressada { get; set; }
        public virtual Area AreaAtual { get; set; }
        public virtual Area AreaOrigem { get; set; }
        public virtual Servico Servico { get; set; }
        public virtual ProcessoMotivo ProcessoMotivo { get; set; }
        public virtual ClassificacaoProcessoAdm Classificacao { get; set; }
        public virtual ICollection<ProcessoAdmHistoricoEmail> HistoricoEmails { get; set; } = new List<ProcessoAdmHistoricoEmail>();
        public virtual ICollection<ProcessoAdmHistoricoDocumento> HistoricoDocumentos { get; set; } = new List<ProcessoAdmHistoricoDocumento>();

        public void CriarHistorico(ProcessoAdministrativo processo)
        {
            ProcessoAdministrativo = processo;

            switch (AcaoValorID)
            {
                case EAcaoProcessoAdministrativo.Novo:
                    CriarHistoricoNovoProcesso(processo);
                    break;
                case EAcaoProcessoAdministrativo.Alterar:
                    CriarHistoricoAlterarProcesso(processo);
                    break;
                case EAcaoProcessoAdministrativo.Tramitar:
                    CriarHistoricoTramitar(processo);
                    break;
                case EAcaoProcessoAdministrativo.Atribuir:
                    CriarHistoricoAtribuir(processo);
                    break;
                case EAcaoProcessoAdministrativo.Receber:
                    CriarHistoricoReceber(processo);
                    break;
                case EAcaoProcessoAdministrativo.Atualizar_o_Andamento:
                    CriarHistoricoAtualizarAndamento(processo);
                    break;
                case EAcaoProcessoAdministrativo.Interromper:
                case EAcaoProcessoAdministrativo.Remover_Impedimento:
                    CriarHistoricoInterromperRemoverImpedimento(processo);
                    break;
                case EAcaoProcessoAdministrativo.Arquivar:
                case EAcaoProcessoAdministrativo.Desarquivar:
                    CriarHistoricoArquivarDesarquivar(processo);
                    break;
                case EAcaoProcessoAdministrativo.Anexado:
                case EAcaoProcessoAdministrativo.Anexo_Removido:
                    CriarHistoricoAnexado(processo);
                    break;
                case EAcaoProcessoAdministrativo.Classificar:
                    CriarHistoricoClassificar(processo);
                    break;
                default:
                    throw new ArgumentOutOfRangeException(nameof(AcaoValorID), AcaoValorID, null);
            }
        }

        private void CriarHistoricoNovoProcesso(ProcessoAdministrativo processo)
        {
            Assunto = processo.Assunto;
            AreaOrigemID = processo.AreaOrigemID;
            AreaAtualID = processo.AreaAtualID;
            AreaInteressadaID = processo.AreaInteressadaID;
            ServicoID = processo.ServicoID;
            AreaInteressadaDescricao = processo.AreaInteressadaDescricao;
            SituacaoValorID = processo.SituacaoValorID;
            NivelAcessoValorID = processo.NivelAcessoValorID;
            NumeroProtocolo = processo.NumeroProtocolo;
            DataGeracaoProtocolo = processo.DataGeracaoProtocolo;
            UsuarioRecebimentoAtualID = processo.UsuarioRecebimentoAtualID;
        }

        private void CriarHistoricoAlterarProcesso(ProcessoAdministrativo processo)
        {
            Assunto = processo.Assunto;
            AreaInteressadaID = processo.AreaInteressadaID;
            ServicoID = processo.ServicoID;
            AreaInteressadaDescricao = processo.AreaInteressadaDescricao;
            NivelAcessoValorID = processo.NivelAcessoValorID;
            NumeroProtocolo = processo.NumeroProtocolo;
            DataGeracaoProtocolo = processo.DataGeracaoProtocolo;
        }

        private void CriarHistoricoTramitar(ProcessoAdministrativo processo)
        {
            AreaAtualID = processo.AreaAtualID;
            if (processo.EnviarEmail)
                AdicionarEmailAoHistorico(processo);
        }

        private void CriarHistoricoAtribuir(ProcessoAdministrativo processo)
        {
            UsuarioAtribuicaoID = processo.UsuarioAtribuicaoID;
        }

        private void CriarHistoricoAtualizarAndamento(ProcessoAdministrativo processo)
        {
            Descricao = processo.Descricao;
        }

        private void CriarHistoricoInterromperRemoverImpedimento(ProcessoAdministrativo processo)
        {
            Descricao = processo.Descricao;
            ProcessoMotivoID = processo.ProcessoMotivoID;
            ProcessoMotivo = processo.ProcessoMotivo;
            SituacaoValorID = processo.SituacaoValorID;
        }

        private void CriarHistoricoArquivarDesarquivar(ProcessoAdministrativo processo)
        {
            Descricao = processo.Descricao;
            ProcessoMotivoID = processo.ProcessoMotivoID;
            ProcessoMotivo = processo.ProcessoMotivo;
            SituacaoValorID = processo.SituacaoValorID;
        }

        private void CriarHistoricoReceber(ProcessoAdministrativo processo)
        {
            UsuarioRecebimentoAtualID = processo.UsuarioRecebimentoAtualID;
        }

        private void CriarHistoricoAnexado(ProcessoAdministrativo processo)
        {
            Descricao = processo.Descricao;
            SituacaoValorID = processo.SituacaoValorID;
            ProcessoAdministrativoAnexadoID = processo.ProcessoAdministrativoAnexadoID;
            ProcessoAdministrativoAnexado = processo.ProcessoAdministrativoAnexado;
            ProcessoAdministrativoAnexado.DocumentosComSituacao(ESituacaoProcessoAdmDocumento.ATIVO).Where(t=> t.ProcessoAdministrativoOrigemID == processo.ProcessoAdministrativoID).Select(doc => new ProcessoAdmHistoricoDocumento(doc.ProcessoAdmDocumentoOrigemID ?? 0,doc)).ToList().ForEach(h=> HistoricoDocumentos.Add(h));
        }

        private void CriarHistoricoClassificar(ProcessoAdministrativo processo)
        {
            ClassificacaoProcessoAdmID = processo.ClassificacaoProcessoAdmID;
        }

        private void AdicionarEmailAoHistorico(ProcessoAdministrativo processo)
        {
            if (processo.Emails == null || !processo.Emails.Any())
            {
                AdicionarQuebraDeRegra("E-mail não informado!");
                return;
            }

            foreach (var email in processo.Emails)
            {
                var processoHistoricoEmail = new ProcessoAdmHistoricoEmail(email.Email, email.Nome);

                if (processoHistoricoEmail.EstadoValido())
                    HistoricoEmails.Add(processoHistoricoEmail);
                else
                {
                    AdicionarMensagens(processoHistoricoEmail.ObterMensagens());
                    EhValido = false;
                }
            }
        }

        private void VerificaSeJustificativaFoiInformada()
        {
            if (string.IsNullOrEmpty(Descricao))
                AdicionarQuebraDeRegra("Justificativa não informada!");
        }

        private void VerificaSeProcessoaAnexadoFoiInformado()
        {
            if (!ProcessoAdministrativoAnexadoID.HasValue || ProcessoAdministrativoAnexadoID <= 0)
                AdicionarQuebraDeRegra("Processo administrativo Anexado não foi informado!");
        }

        public override bool EstadoValido()
        {
            if (UsuarioAcaoID == 0)
                AdicionarQuebraDeRegra("Usuário da ação do histórico não informado!");

            if (DataAcao == MinValue)
                AdicionarQuebraDeRegra("Data da ação do histórico não informada!");

            switch (AcaoValorID)
            {
                case EAcaoProcessoAdministrativo.Novo:
                    ValidarHistoricoNovoProcesso();
                    break;
                case EAcaoProcessoAdministrativo.Alterar:
                    ValidarHistoricoAlterarProcesso();
                    break;
                case EAcaoProcessoAdministrativo.Tramitar:
                    ValidarHistoricoTramitar();
                    break;
                case EAcaoProcessoAdministrativo.Receber:
                    ValidarHistoricoReceber();
                    break;
                case EAcaoProcessoAdministrativo.Atribuir:
                    ValidarHistoricoAtribuir();
                    break;
                case EAcaoProcessoAdministrativo.Atualizar_o_Andamento:
                    ValidarHistoricoAtualizarAndamento();
                    break;
                case EAcaoProcessoAdministrativo.Interromper:
                case EAcaoProcessoAdministrativo.Remover_Impedimento:
                    ValidarHistoricoInterromperRemoverImpedimento();
                    break;
                case EAcaoProcessoAdministrativo.Arquivar:
                case EAcaoProcessoAdministrativo.Desarquivar:
                    ValidarHistoricoArquivarDesarquivar();
                    break;
                case EAcaoProcessoAdministrativo.Anexado:
                    ValidarHistoricoAnexado();
                    break;
                case EAcaoProcessoAdministrativo.Anexo_Removido:
                    ValidarHistoricoAnexoRemovido();
                    break;
                case EAcaoProcessoAdministrativo.Classificar:
                    ValidarHistoricoClassificar();
                    break;
                default:
                    AdicionarQuebraDeRegra("Ação do histórico não informada!");
                    break;
            }

            return EhValido;
        }

        private void ValidarHistoricoAnexado()
        {
            if (SituacaoValorID == 0 || SituacaoValorID != ESituacaoProcessoAdministrativo.ANEXADO)
                AdicionarQuebraDeRegra("Situação informada incorretamente!");

            if (!HistoricoDocumentos.Any())
                AdicionarQuebraDeRegra("Documento não foi informado!");

            VerificaSeJustificativaFoiInformada();
            VerificaSeProcessoaAnexadoFoiInformado();
        }

        private void ValidarHistoricoAnexoRemovido()
        {
            if (SituacaoValorID == 0 || SituacaoValorID != ESituacaoProcessoAdministrativo.ATIVO)
                AdicionarQuebraDeRegra("Situação informada incorretamente!");

            VerificaSeJustificativaFoiInformada();
            VerificaSeProcessoaAnexadoFoiInformado();
        }


        private void ValidarHistoricoNovoProcesso()
        {
            if (AreaOrigemID == 0)
                AdicionarQuebraDeRegra("Área de origem não informada!");

            if (AreaAtualID == 0)
                AdicionarQuebraDeRegra("Área atual não informada!");

            if (AreaInteressadaID == 0)
                AdicionarQuebraDeRegra("Área interessada não informada!");

            if (ServicoID == 0)
                AdicionarQuebraDeRegra("Serviço não informado!");

            if (string.IsNullOrEmpty(AreaInteressadaDescricao))
                AdicionarQuebraDeRegra("Area interessada descrição não informada!");

            if (SituacaoValorID == 0 || SituacaoValorID != ESituacaoProcessoAdministrativo.ATIVO)
                AdicionarQuebraDeRegra("Situação informada incorretamente!");

            if (NivelAcessoValorID == 0)
                AdicionarQuebraDeRegra("Nível de acesso não informado!");

            if (string.IsNullOrEmpty(NumeroProtocolo))
                AdicionarQuebraDeRegra("Nº do protocolo não informado!");

            if (string.IsNullOrEmpty(Assunto))
                AdicionarQuebraDeRegra("Assunto não informado!");

            if (!UsuarioRecebimentoAtualID.HasValue)
                AdicionarQuebraDeRegra("Usuário de recebimento não informado!");
        }

        private void ValidarHistoricoAlterarProcesso()
        {
            if (AreaInteressadaID == 0)
                AdicionarQuebraDeRegra("Área interessada não informada!");

            if (ServicoID == 0)
                AdicionarQuebraDeRegra("Serviço não informado!");

            if (string.IsNullOrEmpty(AreaInteressadaDescricao))
                AdicionarQuebraDeRegra("Area interessada descrição não informada!");

            if (NivelAcessoValorID == 0)
                AdicionarQuebraDeRegra("Nível de acesso não informado!");

            if (string.IsNullOrEmpty(NumeroProtocolo))
                AdicionarQuebraDeRegra("Nº do protocolo não informado!");

            if (string.IsNullOrEmpty(Assunto))
                AdicionarQuebraDeRegra("Assunto não informado!");
        }

        private void ValidarHistoricoAtribuir()
        {
            if (UsuarioAtribuicaoID == 0)
                AdicionarQuebraDeRegra("Usuário artibuição não informado!");
        }

        private void ValidarHistoricoTramitar()
        {
            if (AreaAtualID == 0)
                AdicionarQuebraDeRegra("Área atual (destino) não informada!");
        }

        private void ValidarHistoricoClassificar()
        {
            if(ClassificacaoProcessoAdmID != ProcessoAdministrativo.ClassificacaoProcessoAdmID)
                AdicionarQuebraDeRegra("Classificação incorreta!");
        }

        private void ValidarHistoricoAtualizarAndamento()
        {
            if (string.IsNullOrEmpty(Descricao))
                AdicionarQuebraDeRegra("Texto da atualização do andamento do processo não informado!");
        }

        private void ValidarHistoricoReceber()
        {
            if (!UsuarioRecebimentoAtualID.HasValue || UsuarioRecebimentoAtualID == 0)
                AdicionarQuebraDeRegra("Usuário de Recebimento não informado!");
        }

        private void ValidarHistoricoInterromperRemoverImpedimento()
        {
           VerificaSeJustificativaFoiInformada();

            if (!ProcessoMotivoID.HasValue)
                AdicionarQuebraDeRegra("Motivo não informado!");

            if (!SituacaoValorID.HasValue)
                AdicionarQuebraDeRegra("Situação não informada!");
        }

        private void ValidarHistoricoArquivarDesarquivar()
        {
            if (SituacaoValorID == ESituacaoProcessoAdministrativo.ARQUIVADO)
                VerificaSeJustificativaFoiInformada();

            if (SituacaoValorID == ESituacaoProcessoAdministrativo.ARQUIVADO && !ProcessoMotivoID.HasValue)
                AdicionarQuebraDeRegra("Motivo não informado!");

            if (!SituacaoValorID.HasValue)
                AdicionarQuebraDeRegra("Situação não informada!");
        }

        public override string ToString()
        {
            switch (AcaoValorID)
            {
                case EAcaoProcessoAdministrativo.Novo:
                    return "Foi <b>gerado</b>!";
                case EAcaoProcessoAdministrativo.Tramitar:
                    return $"Foi <b>tramitado</b> para <b>{ProcessoAdministrativo?.AreaAtual?.Descricao}</b>.";
                case EAcaoProcessoAdministrativo.Atribuir:
                    return $"Foi <b>atribuído</b> para <b>{ProcessoAdministrativo.UsuarioAtribuicao.Nome}</b>.";
                case EAcaoProcessoAdministrativo.Receber:
                    return "Foi <b>recebido</b>!";
                case EAcaoProcessoAdministrativo.Alterar:
                    return "Foi <b>alterado</b>!";
                case EAcaoProcessoAdministrativo.Atualizar_o_Andamento:
                    return "O andamento do processo foi atualizado";
                case EAcaoProcessoAdministrativo.Interromper:
                    return "Foi <b>interrompido</b>!";
                case EAcaoProcessoAdministrativo.Remover_Impedimento:
                    return "Foi <b>removido o impedimento</b>!";
                case EAcaoProcessoAdministrativo.Arquivar:
                    return "Foi <b>arquivado</b>!";
                case EAcaoProcessoAdministrativo.Desarquivar:
                    return "Foi <b>desarquivado</b>!";
                case EAcaoProcessoAdministrativo.Anexado:
                    return "Foi <b>anexado</b>!";
                case EAcaoProcessoAdministrativo.Anexo_Removido:
                    return "Foi removido o <b>anexo</b>!";
                case EAcaoProcessoAdministrativo.Classificar:
                    return ClassificacaoProcessoAdmID.HasValue ? "Foi <b>classificado</b>!" : "Foi removida a <b>classificação</b>!";
                default:
                    throw new ArgumentOutOfRangeException(nameof(AcaoValorID), AcaoValorID, null);
            }
        }
    }
}