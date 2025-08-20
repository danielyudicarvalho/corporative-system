namespace Domain.Logic.Entities.DividaAtiva.Executiva
{
    using Architecture;
    using Autenticacao;
    using Cadastro.Judicial;
    using ConstantTypes;
    using ConstantTypes.DividaAtiva;
    using Processo.Administrativo.Documento;
    using System;
    using static System.DateTime;

    public class DividaAtivaCobrancaExecucaoFiscalMovimento : BaseEntity
    {
        public DividaAtivaCobrancaExecucaoFiscalMovimento() { }

        public DividaAtivaCobrancaExecucaoFiscalMovimento(EAcaoDividaAtivaCobrancaExecucaoFiscal acaoValorID, int usuarioID)
        {
            AcaoValorID = acaoValorID;
            InformarUsuarioDataCadastro(usuarioID);
        }

        public int DividaAtivaCobrancaExecucaoFiscalMovimentoID { get; set; }
        public int DividaAtivaCobrancaExecucaoFiscalID { get; set; }
        public EAcaoDividaAtivaCobrancaExecucaoFiscal AcaoValorID { get; set; }
        public string NumeroProcessoJudicial { get; set; }
        public int? ProcessoAdmDocumentoPeticaoID { get; set; }
        public ESituacaoDividaAtivaExecutiva? SituacaoValorID { get; set; }
        public ESituacaoPagamentoDividaAtivaCobranca? SituacaoPagamentoValorID { get; set; }
        public DateTime? DataPagamento { get; set; }
        public decimal? ValorPago { get; set; }
        public DateTime? DataDistribuicao { get; set; }
        public DateTime? DataPeticao { get; set; }
        public int? OrgaoJulgadorID { get; set; }
        public string Justificativa { get; set; }
        public int UsuarioID { get; set; }
        public DateTime DataCadastro { get; set; }

        public virtual DividaAtivaCobrancaExecucaoFiscal ExecucaoFiscal { get; set; }
        public virtual Usuario Usuario { get; set; }
        public virtual OrgaoJulgador OrgaoJulgador { get; set; }
        public virtual ProcessoAdmDocumento DocumentoPeticao { get; set; }

        public override bool EstadoValido()
        {

            switch (AcaoValorID)
            {
                case EAcaoDividaAtivaCobrancaExecucaoFiscal.Gerada:
                    if (ExecucaoFiscal == null)
                        AdicionarQuebraDeRegra("Obrigatório informar a execução fiscal!");
                    break;
                case EAcaoDividaAtivaCobrancaExecucaoFiscal.Dados_da_execução_fiscal_informados:
                    break;
                case EAcaoDividaAtivaCobrancaExecucaoFiscal.Informada_quitação_da_ação:
                    if (!DataPagamento.HasValue)
                        AdicionarQuebraDeRegra("Informe a Data do pagamento!");

                    if (!ValorPago.HasValue)
                        AdicionarQuebraDeRegra("Informe o Valor pago!");

                    if (!SituacaoPagamentoValorID.HasValue)
                        AdicionarQuebraDeRegra("Informe a situação do pagamento!");
                    break;
                case EAcaoDividaAtivaCobrancaExecucaoFiscal.Petição_gerada:
                    if (!ProcessoAdmDocumentoPeticaoID.HasValue)
                        AdicionarQuebraDeRegra("Obrigatório informar o Documento da Petição!");
                    break;
                case EAcaoDividaAtivaCobrancaExecucaoFiscal.Alterar_Situação:
                    if (!SituacaoValorID.HasValue)
                        AdicionarQuebraDeRegra("Informe a situação!");
                    if (string.IsNullOrEmpty(Justificativa))
                        AdicionarQuebraDeRegra("Informe a justificativa!");
                    break;
                default:
                    AdicionarQuebraDeRegra("Obrigatório informar a Ação!");
                    break;
            }

            if (DataCadastro == MinValue)
                AdicionarQuebraDeRegra("Obrigatório informar a Data de Cadastro!");

            if (UsuarioID <= 0)
                AdicionarQuebraDeRegra("Obrigatório informar o Usuário de Cadastro!");

            return EhValido;
        }

        public bool PodeSerDetalhado()
        {
            return AcaoValorID != EAcaoDividaAtivaCobrancaExecucaoFiscal.Petição_gerada;
        }

        internal void CriarMovimento(DividaAtivaCobrancaExecucaoFiscal dividaAtivaCobrancaExecucaoFiscal)
        {
            ConfigurarMovimento(dividaAtivaCobrancaExecucaoFiscal, null);
        }

        internal void CriarMovimento(DividaAtivaCobrancaExecucaoFiscal dividaAtivaCobrancaExecucaoFiscal, DividaAtivaCobrancaExecucaoFiscal dividaAtivaCobrancaExecucaoFiscalNova)
        {
            ConfigurarMovimento(dividaAtivaCobrancaExecucaoFiscal, dividaAtivaCobrancaExecucaoFiscalNova);
        }

        private void ConfigurarMovimento(DividaAtivaCobrancaExecucaoFiscal dividaAtivaCobrancaExecucaoFiscal, DividaAtivaCobrancaExecucaoFiscal dividaAtivaCobrancaExecucaoFiscalNova)
        {
            switch (AcaoValorID)
            {
                case EAcaoDividaAtivaCobrancaExecucaoFiscal.Gerada:
                    CriarMovimentoGerada(dividaAtivaCobrancaExecucaoFiscal);
                    break;
                case EAcaoDividaAtivaCobrancaExecucaoFiscal.Dados_da_execução_fiscal_informados:
                    CriarMovimentoDadosDaExecucaoFiscalInformados(dividaAtivaCobrancaExecucaoFiscal, dividaAtivaCobrancaExecucaoFiscalNova);
                    break;
                case EAcaoDividaAtivaCobrancaExecucaoFiscal.Informada_quitação_da_ação:
                    CriarMovimentoInformadaQuitacaoDaAcao(dividaAtivaCobrancaExecucaoFiscal);
                    break;
                case EAcaoDividaAtivaCobrancaExecucaoFiscal.Petição_gerada:
                    CriarMovimentoPeticaoGerada(dividaAtivaCobrancaExecucaoFiscal);
                    break;
                case EAcaoDividaAtivaCobrancaExecucaoFiscal.Memória_de_cálculo_para_pagamento_gerada:
                    break;
                case EAcaoDividaAtivaCobrancaExecucaoFiscal.Alterar_Situação:
                    CriarMovimentoAlterarSituacao(dividaAtivaCobrancaExecucaoFiscal);
                    break;
                default:
                    throw new ArgumentOutOfRangeException(nameof(AcaoValorID), AcaoValorID, null);
            }
        }
        private void InformarUsuarioDataCadastro(int usuarioID)
        {
            UsuarioID = usuarioID;
            DataCadastro = Now;
        }
        private void CriarMovimentoGerada(DividaAtivaCobrancaExecucaoFiscal execucaoFiscal)
        {
            NumeroProcessoJudicial = execucaoFiscal.NumeroProcessoJudicial;
            DataDistribuicao = execucaoFiscal.DataDistribuicao;
            DataPeticao = execucaoFiscal.DataPeticao;
            OrgaoJulgadorID = execucaoFiscal.OrgaoJulgadorID;
            SituacaoValorID = execucaoFiscal.SituacaoValorID;
            ExecucaoFiscal = execucaoFiscal;
        }
        private void CriarMovimentoDadosDaExecucaoFiscalInformados(DividaAtivaCobrancaExecucaoFiscal execucaoFiscal, DividaAtivaCobrancaExecucaoFiscal execucaoFiscalNova)
        {
            if (execucaoFiscal.NumeroProcessoJudicial != execucaoFiscalNova.NumeroProcessoJudicial)
                NumeroProcessoJudicial = execucaoFiscalNova.NumeroProcessoJudicial;

            if (execucaoFiscal.DataDistribuicao != execucaoFiscalNova.DataDistribuicao)
                DataDistribuicao = execucaoFiscalNova.DataDistribuicao;

            if (execucaoFiscal.DataPeticao != execucaoFiscalNova.DataPeticao)
                DataPeticao = execucaoFiscalNova.DataPeticao;

            if (execucaoFiscal.OrgaoJulgadorID != execucaoFiscalNova.OrgaoJulgadorID)
                OrgaoJulgadorID = execucaoFiscalNova.OrgaoJulgadorID;

            if (execucaoFiscal.SituacaoValorID != execucaoFiscalNova.SituacaoValorID)
                SituacaoValorID = execucaoFiscalNova.SituacaoValorID;
        }
        private void CriarMovimentoInformadaQuitacaoDaAcao(DividaAtivaCobrancaExecucaoFiscal execucaoFiscal)
        {
            DataPagamento = execucaoFiscal.DataPagamento;
            SituacaoPagamentoValorID = execucaoFiscal.DividaAtivaCobranca.SituacaoPagamentoValorID;
            ValorPago = execucaoFiscal.ValorPago;

        }
        private void CriarMovimentoPeticaoGerada(DividaAtivaCobrancaExecucaoFiscal execucaoFiscal)
        {
            DocumentoPeticao = execucaoFiscal.DocumentoPeticao;
            ProcessoAdmDocumentoPeticaoID = execucaoFiscal.DocumentoPeticao.ProcessoAdmDocumentoID;
            DataPeticao = execucaoFiscal.DocumentoPeticao.DataCadastro;
        }

        private void CriarMovimentoAlterarSituacao(DividaAtivaCobrancaExecucaoFiscal execucaoFiscal)
        {
            SituacaoValorID = execucaoFiscal.SituacaoValorID;
            Justificativa = execucaoFiscal.Justificativa;
        }
    }
}