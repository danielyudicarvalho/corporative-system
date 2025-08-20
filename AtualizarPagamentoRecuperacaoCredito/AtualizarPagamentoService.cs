namespace AtualizarPagamentoRecuperacaoCredito
{
    using Commons.Log;
    using System;

    public class AtualizarPagamentoService
    {
        private readonly ILogger _logger;
        private readonly string _chaveAcesso;

        public AtualizarPagamentoService(ILogger logger, string chaveAcesso)
        {
            _logger = logger;
            _chaveAcesso = chaveAcesso;
        }

        public void ProcessarPagamento()
        {
            try
            {
                var client = new WCFAtualizarPagamento.RecuperacaoCreditoServiceClient();
                client.InnerChannel.OperationTimeout = new TimeSpan(0, 0, 5, 10);
                var strRetorno = client.AtualizarPagamentoPorRetornoBancario(_chaveAcesso);
                _logger.Info(strRetorno);
            }
            catch (Exception ex)
            {
                _logger.Error("Não foi possível conectar ao WCF para atualizar pagamento da Recuperação de Crédito!");
                _logger.Error(ex);
            }
        }

        public void InserirAnuidadeAposQuitacao()
        {
            try
            {
                var client = new WCFAtualizarPagamento.RecuperacaoCreditoServiceClient();
                client.InnerChannel.OperationTimeout = new TimeSpan(0, 0, 5, 10);
                var strRetorno = client.InserirAnuidadeProfissionalEmpresaAposQuitacao(_chaveAcesso);
                _logger.Info(strRetorno);
            }
            catch (Exception ex)
            {
                _logger.Error("Não foi possível conectar ao WCF para inserir anuidades após quitação da Recuperação de Crédito!");
                _logger.Error(ex);
            }
        }
    }
}