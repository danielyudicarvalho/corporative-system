namespace AtualizarInserirAnuidadeServico
{
    using Commons.Log;
    using ServicoAnuidadeEmpresaProfissional;
    using System;
    using System.Configuration;

    public class AnuidadeEmpresaProfissionalService
    {
        private readonly ILogger _logger;
        private readonly string _chaveDeAcessoUsuarioWbsCrea;

        public AnuidadeEmpresaProfissionalService(ILogger logger)
        {
            _logger = logger;
            _chaveDeAcessoUsuarioWbsCrea = ConfigurationManager.AppSettings["ChaveDeAcessoUsuarioWbsCrea"];
        }

        public void AtualizarParcelasAnuidade()
        {
            try
            {
                var client = new AnuidadeEmpresaProfissionalServiceClient();
                client.AtualizarParcelasAnuidade(_chaveDeAcessoUsuarioWbsCrea);
            }
            catch (Exception e)
            {
                _logger.Error(e);
            }
        }

        public void InserirAnuidades()
        {
            try
            {
                var client = new AnuidadeEmpresaProfissionalServiceClient();
                client.InserirAnuidades(_chaveDeAcessoUsuarioWbsCrea);
            }
            catch (Exception e)
            {
                _logger.Error(e);
            }
        }
    }
}