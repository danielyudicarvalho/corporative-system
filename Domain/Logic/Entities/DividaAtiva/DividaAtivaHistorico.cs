namespace Domain.Logic.Entities.DividaAtiva
{
    using Architecture;
    using Autenticacao;
    using ConstantTypes;
    using ConstantTypes.DividaAtiva;
    using Processo;
    using System;
    using System.Linq;
    using Domain.Logic.ConstantTypes.Processo.AutoInfracao;
    using static System.DateTime;
    public class DividaAtivaHistorico : BaseEntity
    {
        public DividaAtivaHistorico() { }

        public DividaAtivaHistorico(int usuarioID, EAcaoDividaAtiva acaoValorID)
        {
            AcaoValorID = acaoValorID;
            UsuarioCadastroID = usuarioID;
            DataCadastro = Now;
        }

        public int DividaAtivaHistoricoID { get; set; }
        public int DividaAtivaID { get; set; }
        public EAcaoDividaAtiva AcaoValorID { get; set; }
        public EFaseDividaAtiva? FaseValorID { get; set; }
        public ESituacaoDividaAtiva? SituacaoValorID { get; set; }
        public ESituacaoPagamentoDividaAtivaCobranca? SituacaoPagamentoValorID { get; set; }
        public int? DividaAtivaCobrancaControlePagamentoID { get; set; }
        public int? ProcessoMotivoID { get; set; }
        public string Descricao { get; set; }
        public DateTime? DataAnteriorTermoInicial { get; set; }
        public DateTime? DataTermoInicial { get; set; }

        public decimal? ValorAnteriorOriginal { get; set; }
        public decimal? ValorAnteriorDevido { get; set; }
        public ESituacaoPenalidadeDividaAtiva? SituacaoAnteriorPenalidadeValorID { get; set; }
        public decimal? ValorOriginal { get; set; }
        public decimal? ValorDevido { get; set; }
        public ESituacaoPenalidadeDividaAtiva? SituacaoPenalidadeValorID { get; set; }

        public int UsuarioCadastroID { get; set; }
        public DateTime DataCadastro { get; set; }

        public virtual DividaAtiva DividaAtiva { get; set; }
        public virtual DividaAtivaCobrancaControlePagamento ControlePagamento { get; set; }
        public virtual ProcessoMotivo ProcessoMotivo { get; set; }
        public virtual Usuario UsuarioCadastro { get; set; }

        public override bool EstadoValido()
        {
            if (DividaAtiva == null)
                AdicionarQuebraDeRegra("Obrigatório informar a Dívida Ativa!");

            if (UsuarioCadastroID <= 0)
                AdicionarQuebraDeRegra("Informe o Usuário de cadastro!");

            if (DataCadastro == MinValue)
                AdicionarQuebraDeRegra("Informe a Data de cadastro!");

            switch (AcaoValorID)
            {
                case EAcaoDividaAtiva.Termo_de_Confissão_de_Dívida_Gerado:
                    EstadoValidoHistoricoTermoConfissaoGerado();
                    break;
                case EAcaoDividaAtiva.Execução_Fiscal:
                    EstadoValidoHistoricoExecucaoFiscal();
                    break;
                case EAcaoDividaAtiva.Carta_de_Cobrança_Cancelada:
                case EAcaoDividaAtiva.CDA_Cancelada:
                case EAcaoDividaAtiva.Gerado:
                case EAcaoDividaAtiva.Enviado_Para_Protesto:
                case EAcaoDividaAtiva.Pagamento_Informado_Em_Cartório:
                case EAcaoDividaAtiva.Retirado_do_CADIN:
                case EAcaoDividaAtiva.Notificação_de_Inscrição_Cancelada:
                case EAcaoDividaAtiva.Termo_de_Inscrição_Cancelado:
                case EAcaoDividaAtiva.Protesto_Cancelado:
                    EstadoValidoSomenteComSituacaoDaDivida();
                    break;
                case EAcaoDividaAtiva.Carta_de_Cobrança_Gerada:
                case EAcaoDividaAtiva.CDA_Gerada:
                case EAcaoDividaAtiva.CADIN:
                case EAcaoDividaAtiva.Protestado:
                case EAcaoDividaAtiva.Notificação_de_Inscrição_Gerada:
                case EAcaoDividaAtiva.Termo_de_Inscrição_Gerado:
                    EstadoValidoCartaCobrancaGeradaOuCDAGeradaOuCADINOuProtestadoOuNotificacaoGeradaTermoGerado();
                    break;
                case EAcaoDividaAtiva.Atualizar_o_Andamento:
                    EstadoValidoHistoricoAtualizarAndamento();
                    break;
                case EAcaoDividaAtiva.Atualizar_Situação:
                    EstadoValidoHistoricoAtualizarSituacao();
                    break;
                case EAcaoDividaAtiva.Atualizar_Situação_Pagamento:
                    EstadoValidoHistoricoAtualizarSituacaoPagamento();
                    break;
                case EAcaoDividaAtiva.Atualizar_Data_Vencimento_Carta_Cobrança:
                    break;
                case EAcaoDividaAtiva.Alterar_Data_do_Termo_Inicial:
                    EstadoValidoHistoricoAtualizarDataTermoInicial();
                    break;
                case EAcaoDividaAtiva.Revisão_da_decisão________Alteração_da_penalidade:
                    EstadoValidoHistoricoRevisaoDaDecisaoAlteracaoDaPenalidade();
                    break;
                default:
                    throw new ArgumentOutOfRangeException(nameof(AcaoValorID), AcaoValorID, null);
            }

            return EhValido;
        }

        public void CriarHistorico(DividaAtiva dividaAtiva)
        {
            DividaAtiva = dividaAtiva;
            FaseValorID = dividaAtiva.FaseValorID;

            switch (AcaoValorID)
            {
                case EAcaoDividaAtiva.Atualizar_o_Andamento:
                    CriarHistoricoAtualizarAndamento();
                    break;
                case EAcaoDividaAtiva.Termo_de_Confissão_de_Dívida_Gerado:
                    CriarHistoricoTermoConfissaoGerado();
                    break;
                case EAcaoDividaAtiva.Execução_Fiscal:
                    CriarHistoricoExecucaoFiscal();
                    break;
                case EAcaoDividaAtiva.Gerado:
                case EAcaoDividaAtiva.Carta_de_Cobrança_Cancelada:
                case EAcaoDividaAtiva.CDA_Cancelada:
                case EAcaoDividaAtiva.Enviado_Para_Protesto:
                case EAcaoDividaAtiva.Pagamento_Informado_Em_Cartório:
                case EAcaoDividaAtiva.Retirado_do_CADIN:
                case EAcaoDividaAtiva.Notificação_de_Inscrição_Cancelada:
                case EAcaoDividaAtiva.Termo_de_Inscrição_Cancelado:
                case EAcaoDividaAtiva.Protesto_Cancelado:
                    CriarHistoricoSomenteComSituacaoDaDivida();
                    break;
                case EAcaoDividaAtiva.Carta_de_Cobrança_Gerada:
                case EAcaoDividaAtiva.CDA_Gerada:
                case EAcaoDividaAtiva.CADIN:
                case EAcaoDividaAtiva.Protestado:
                case EAcaoDividaAtiva.Notificação_de_Inscrição_Gerada:
                case EAcaoDividaAtiva.Termo_de_Inscrição_Gerado:
                    CriarHistoricoComSituacaoControleDePagamento();
                    break;
                case EAcaoDividaAtiva.Atualizar_Situação:
                    CriarHistoricoAtualizarSituacao();
                    break;
                case EAcaoDividaAtiva.Atualizar_Situação_Pagamento:
                    CriarHistoricoAtualizarSituacaoPagamento();
                    break;
                case EAcaoDividaAtiva.Atualizar_Data_Vencimento_Carta_Cobrança:
                    break;
                case EAcaoDividaAtiva.Alterar_Data_do_Termo_Inicial:
                    CriarHistoricoAtualizarDataTermoInicial();
                    break;
                case EAcaoDividaAtiva.Revisão_da_decisão________Alteração_da_penalidade:
                    CriarHistoricoRevisaoDaDecisaoAlteracaoDaPenalidade();
                    break;
                default:
                    throw new ArgumentOutOfRangeException(nameof(AcaoValorID), AcaoValorID, null);
            }
        }

        public bool HistoricoPodeSerDetalhado()
        {
            return AcaoValorID == EAcaoDividaAtiva.Execução_Fiscal
            || AcaoValorID == EAcaoDividaAtiva.Atualizar_o_Andamento
            || AcaoValorID == EAcaoDividaAtiva.Revisão_da_decisão________Alteração_da_penalidade
            || AcaoValorID == EAcaoDividaAtiva.Atualizar_Situação && (ProcessoMotivoID.HasValue || !string.IsNullOrWhiteSpace(Descricao))
            || new[]
            {
                EAcaoDividaAtiva.Carta_de_Cobrança_Gerada,
                EAcaoDividaAtiva.CDA_Gerada,
                EAcaoDividaAtiva.CADIN,
                EAcaoDividaAtiva.Protestado,
                EAcaoDividaAtiva.Termo_de_Confissão_de_Dívida_Gerado,
                EAcaoDividaAtiva.Notificação_de_Inscrição_Gerada
            }.Contains(AcaoValorID) && ControlePagamento != null;
        }

        private void CriarHistoricoAtualizarSituacaoPagamento()
        {
            SituacaoPagamentoValorID = DividaAtiva?.DividaAtivaCobrancaValida?.SituacaoPagamentoValorID;
        }
        private void CriarHistoricoAtualizarSituacao()
        {
            SituacaoValorID = DividaAtiva?.SituacaoValorID;

            if (!SituacaoValorID.HasValue || DividaAtiva == null || !DividaAtiva.SituacoesPermitidasParaAtualizarSituacao().Contains(SituacaoValorID.Value)) return;

            ProcessoMotivoID = DividaAtiva.ProcessoMotivoID;
            Descricao = DividaAtiva.Descricao;
        }
        private void CriarHistoricoAtualizarAndamento()
        {
            Descricao = DividaAtiva?.Descricao;
        }

        private void CriarHistoricoAtualizarDataTermoInicial()
        {
            Descricao = DividaAtiva?.Descricao;
            DataTermoInicial = DividaAtiva?.DividaAtivaAI?.DataTermoInicial;
            DataAnteriorTermoInicial = DividaAtiva?.DividaAtivaAI?.DataAnteriorTermoInicial;
        }

        private void CriarHistoricoRevisaoDaDecisaoAlteracaoDaPenalidade()
        {
            ValorAnteriorDevido = DividaAtiva.DividaAtivaAI.ValorAnteriorDevido;
            ValorDevido = DividaAtiva.DividaAtivaAI.ValorDevido;
            ValorAnteriorOriginal = DividaAtiva.DividaAtivaAI.ValorAnteriorOriginal;
            ValorOriginal = DividaAtiva.DividaAtivaAI.ValorOriginal;
            SituacaoAnteriorPenalidadeValorID =  DividaAtiva.DividaAtivaAI.SituacaoAnteriorPenalidadeValorID;
            SituacaoPenalidadeValorID = DividaAtiva.DividaAtivaAI.SituacaoPenalidadeValorID;
            SituacaoValorID = DividaAtiva?.SituacaoValorID;
        }

        private void CriarHistoricoTermoConfissaoGerado()
        {
            ControlePagamento = DividaAtiva?.DividaAtivaCobrancaValida?.ControlePagamentoValido;
        }
        private void CriarHistoricoExecucaoFiscal()
        {
            SituacaoValorID = DividaAtiva?.SituacaoValorID;
        }
        private void CriarHistoricoSomenteComSituacaoDaDivida()
        {
            SituacaoValorID = DividaAtiva?.SituacaoValorID;
        }
        private void CriarHistoricoComSituacaoControleDePagamento()
        {
            SituacaoValorID = DividaAtiva?.SituacaoValorID;

            if (DividaAtiva?.DividaAtivaCobrancaValida?.PossuiPagamentoAtivo() ?? false)
                ControlePagamento = DividaAtiva.DividaAtivaCobrancaValida?.ControlePagamentoValido;
        }
        private void EstadoValidoHistoricoExecucaoFiscal()
        {
            EstadoValidoSomenteComSituacaoDaDivida();
            if (!EhValido) return;

            if (!new[] { ESituacaoDividaAtiva.EXECUÇÃO_FISCAL, ESituacaoDividaAtiva.AGUARDANDO_INFORMAÇÕES_DA_EXECUÇÃO_FISCAL }.Contains(SituacaoValorID ?? 0))
                AdicionarQuebraDeRegra("Situação inválida!");

            if (!FaseValorID.HasValue)
                AdicionarQuebraDeRegra("Obrigatório informar a Fase!");
            else if (FaseValorID != EFaseDividaAtiva.Executiva)
                AdicionarQuebraDeRegra("Fase inválida!");
        }
        private void EstadoValidoSomenteComSituacaoDaDivida()
        {
            if (!SituacaoValorID.HasValue)
                AdicionarQuebraDeRegra("Obrigatório informar a Situação!");
        }
        private void EstadoValidoCartaCobrancaGeradaOuCDAGeradaOuCADINOuProtestadoOuNotificacaoGeradaTermoGerado()
        {
            EstadoValidoSomenteComSituacaoDaDivida();

            if ((DividaAtiva?.DividaAtivaCobrancaValida?.PossuiPagamentoAtivo() ?? false) && ControlePagamento == null)
                AdicionarQuebraDeRegra("Obrigatório informar o Pagamento!");
        }
        private void EstadoValidoHistoricoTermoConfissaoGerado()
        {
            if (ControlePagamento?.Pagamento?.DividaAtivaTermoConfissao == null)
                AdicionarQuebraDeRegra("Obrigatório informar o Termo de Confissão!");
        }
        private void EstadoValidoHistoricoAtualizarAndamento()
        {
            if (string.IsNullOrEmpty(Descricao))
                AdicionarQuebraDeRegra("Informe o texto!");
        }

        private void EstadoValidoHistoricoAtualizarDataTermoInicial()
        {
            if (string.IsNullOrEmpty(Descricao))
                AdicionarQuebraDeRegra("Informe o texto da justificativa!");

            if(!DataAnteriorTermoInicial.HasValue || DataAnteriorTermoInicial <= MinValue)
                AdicionarQuebraDeRegra("Informe a data do termo inicial anterior!");

            if (!DataTermoInicial.HasValue || DataTermoInicial <= MinValue)
                AdicionarQuebraDeRegra("Informe a data do termo inicial!");

            if(DataAnteriorTermoInicial == DataTermoInicial)
                AdicionarQuebraDeRegra("A nova data do termo inicial deve ser diferente da data anterior!");
        }


        private void EstadoValidoHistoricoRevisaoDaDecisaoAlteracaoDaPenalidade()
        {
            EstadoValidoSomenteComSituacaoDaDivida();

            if(!ValorAnteriorDevido.HasValue || ValorAnteriorDevido <=0)
                AdicionarQuebraDeRegra("Informe o valor devido anterior!");

            if (!ValorDevido.HasValue || ValorDevido <= 0)
                AdicionarQuebraDeRegra("Informe o novo valor devido!");

            if (!ValorAnteriorOriginal.HasValue || ValorAnteriorOriginal <= 0)
                AdicionarQuebraDeRegra("Informe o valor original anterior!");

            if (!ValorOriginal.HasValue || ValorOriginal <= 0)
                AdicionarQuebraDeRegra("Informe o novo valor original!");

            if(!SituacaoAnteriorPenalidadeValorID.HasValue)
                AdicionarQuebraDeRegra("Informe a penalidade anterior!");

            if (!SituacaoPenalidadeValorID.HasValue)
                AdicionarQuebraDeRegra("Informe a nova penalidade!");

            if(SituacaoAnteriorPenalidadeValorID == SituacaoPenalidadeValorID)
                AdicionarQuebraDeRegra("Não houve mudança na penalidade!");
        }

        private void EstadoValidoHistoricoAtualizarSituacao()
        {
            EstadoValidoSomenteComSituacaoDaDivida();
            if (!EhValido) return;

            if (DividaAtiva == null || !DividaAtiva.SituacoesPermitidasParaAtualizarSituacao().Contains(SituacaoValorID.Value)) return;

            if (!ProcessoMotivoID.HasValue)
                AdicionarQuebraDeRegra("Obrigatório informar o Motivo!");

            if (string.IsNullOrWhiteSpace(Descricao))
                AdicionarQuebraDeRegra("Obrigatório informar a Justificativa!");
        }
        private void EstadoValidoHistoricoAtualizarSituacaoPagamento()
        {
            if (!SituacaoPagamentoValorID.HasValue)
                AdicionarQuebraDeRegra("Obrigatório informar a Situação do Pagamento!");
        }
    }
}