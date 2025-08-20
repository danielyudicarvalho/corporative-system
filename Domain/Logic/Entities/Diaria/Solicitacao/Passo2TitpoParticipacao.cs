namespace Domain.Logic.Entities.Diaria.Solicitacao
{
    using Cadastro.PF.Profissional;
    using ConstantTypes;
    using ConstantTypes.Diaria;
    using static System.DateTime;

    public partial class DiariaSolicitacao
    {
        internal void InformarTipoParticipacaoPasso2(DiariaSolicitacao diariaSolicitacao, int usuarioID)
        {
            VerificaSeEstaComSituacao(ESituacaoDiariaSolicitacao.PENDENTE);
            if (!EhValido) return;

            AdicionarHistorico(EAcaoDiariaSolicitacao.Passo_2________Tipo_da_Participação, diariaSolicitacao, usuarioID);
            if (!EhValido) return;

            DataInicioEvento = diariaSolicitacao.DataInicioEvento;
            DataFimEvento = diariaSolicitacao.DataFimEvento;
            ValorEventoPagoCrea = diariaSolicitacao.ValorEventoPagoCrea;
            ValorEvento = diariaSolicitacao.ValorEvento;
            AgendaReuniao = diariaSolicitacao.AgendaReuniao;
            AgendaReuniaoID = diariaSolicitacao.AgendaReuniaoID;

            EstadoValidoTipoParticipacao();
            if (!EhValido) return;

            InformarUltimaAcaoEUsuarioDataAtualizacao(EAcaoDiariaSolicitacao.Passo_2________Tipo_da_Participação, usuarioID);
        }

        private void EstadoValidoTipoParticipacao()
        {
            VerificarSeConselheiroEstaEmDiaComAnuidade();
            if (!EhValido) return;

            switch (TipoParticipacaoValorID)
            {
                case ETipoParticipacao.Evento:
                    ValidarEvento();
                    break;
                case ETipoParticipacao.Serviços_de_interesse_do_Sistema_CONFEA__CREA:
                    break;
                case ETipoParticipacao.Sessão_plenária:
                case ETipoParticipacao.Câmara_especializada:
                case ETipoParticipacao.Comissões:
                case ETipoParticipacao.Diretoria:
                    ValidarAgenda();
                    break;
            }
        }
        private void ValidarAgenda()
        {
            if (!AgendaReuniaoID.HasValue || AgendaReuniaoID <= 0)
                AdicionarQuebraDeRegra("Informe a agenda da Reunião!");
            else
            {
                AgendaReuniao.VerificaSeEstaComSituacao(ESituacaoAgendaReuniao.ATIVO);
                if (AgendaReuniao.EhValido) return;

                AdicionarQuebrasDeRegra(AgendaReuniao.ObterMensagens());
            }
        }
        private void ValidarEvento()
        {
            if (!DataInicioEvento.HasValue || DataInicioEvento == MinValue)
                AdicionarQuebraDeRegra("Informe a data de Início do evento!");

            if (!DataFimEvento.HasValue || DataFimEvento == MinValue)
                AdicionarQuebraDeRegra("Informe a data de Final do evento!");

            if (DataInicioEvento > DataFimEvento)
                AdicionarQuebraDeRegra("A data de início não pode ser maior que a data final do evento!");

            if (!ValorEvento.HasValue)
                AdicionarQuebraDeRegra("Informe o valor do Evento (custo, taxa de inscrição)!");

            if (!(PessoaFisica is ProfissionalSistema profissional) || TipoBeneficiarioValorID != ETipoBeneficiario.Conselheiro) return;

            //profissional.EstaEmDiaComAnuidade();
            profissional.VerificaSeConselheiroPossuiProcessoAIAguardandoRelatoComMaisDe60Dias();

            if (profissional.EhValido) return;

            AdicionarQuebrasDeRegra(profissional.ObterMensagens());
        }

        private void VerificarSeConselheiroEstaEmDiaComAnuidade()
        {
            if (!(PessoaFisica is ProfissionalSistema profissional && TipoBeneficiarioValorID == ETipoBeneficiario.Conselheiro)) return;

            profissional.EstaEmDiaComAnuidade();

            if (profissional.EhValido) return;

            AdicionarQuebrasDeRegra(profissional.ObterMensagens());
        }
    }
}