namespace BaixarParcelaPagaAnuidadeRetornoOnline
{
    using Commons.Log;
    using System;
    using System.Configuration;

    public class BaixarParcelaPagaAnuidadeRetornoOnlineService
    {
        private readonly string _chaveDeAcessoUsuarioWbsCrea;
        private readonly ILogger _logger;

        public BaixarParcelaPagaAnuidadeRetornoOnlineService()
        {
            _logger = new NLogLogger();
            _chaveDeAcessoUsuarioWbsCrea = ConfigurationManager.AppSettings["ChaveDeAcessoUsuarioWbsCrea"];
        }

        public void Baixar()
        {
            try
            {
                var client = new ServicoAnuidadeEmpresaProfissional.AnuidadeEmpresaProfissionalServiceClient();
                _logger.Info(client.AtualizarAnuidadesBaixadasPorRetornoOnline(_chaveDeAcessoUsuarioWbsCrea));
            }
            catch (Exception e)
            {
                _logger.Error($"Não foi possível conectar ao WCF. Erro: {e.Message}");
            }
        }
    }
}