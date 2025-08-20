namespace EnviarAnuidadeConfeaServico
{
    using Application.Interfaces.Modules.Cadastro.PessoaFisica.ProfissionalSistema;
    using Commons.Log;
    using EnviarAnuidadeProfConfeaService;
    using SimpleInjector;
    using SimpleInjector.Lifestyles;
    using System;
    using System.Configuration;
    using System.Net.Http;
    using System.Net.Http.Headers;
    using System.Web.Script.Serialization;


    public class EnviarAnuidadeConfeaService
    {
        private readonly Container _container;
        private readonly string _chaveAcesso;
        private readonly int _totalRegistros;
        private readonly ILogger _logger;

        public EnviarAnuidadeConfeaService(Container container, ILogger logger, string chaveAcesso, int totalRegistros)
        {
            _container = container;
            _chaveAcesso = chaveAcesso;
            _totalRegistros = totalRegistros;
            _logger = logger;
        }

        public async void Enviar()
        {

            var retorno = new RetornoBase();
            try
            {
                string UrlEnviarAnuidades = ConfigurationManager.AppSettings["EnderecoWbs"] + $"/Confea/Api/EnviarAnuidadeProfissionalParcelaConfeaService.svc/EnviarParcelasNaoEnviadasAoConfeaPorProfissionais?chaveAcesso={_chaveAcesso}&totalDeRegistros={_totalRegistros}";
                using (var client = new HttpClient())
                {
                    HttpRequestMessage request = new HttpRequestMessage();
                    request.RequestUri = new Uri(UrlEnviarAnuidades);
                    request.Method = HttpMethod.Get;
                    client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                    HttpResponseMessage response = client.GetAsync(UrlEnviarAnuidades).Result;

                    if (response.IsSuccessStatusCode)
                    {
                        var ret = await response.Content.ReadAsStringAsync();
                        JavaScriptSerializer JSserializer = new JavaScriptSerializer();
                        retorno = JSserializer.Deserialize<RetornoBase>(ret.ToString());
                        _logger.Info(retorno.Mensagem);
                    }
                    else
                    {
                        retorno.Mensagem = "ERRO API Enviar Anuidades: Não foi possível obter resposta.";
                        _logger.Error(retorno.Mensagem);
                    }
                }
            }
            catch (Exception e)
            {
                _logger.Error(e);
            }
        }

        //public void Enviar()
        //{
        //    try
        //    {
        //        using (ThreadScopedLifestyle.BeginScope(_container))
        //        {
        //            var profissionais = _container.GetInstance<IProfissionalSistemaApplication>().ObterIdDosProfissionaisQueDevemTerSuasAnuidadeEnviadasAoConfea(_totalRegistros);
        //            var client = new EnviarAnuidadeProfissionalParcelaConfeaClient();

        //            foreach (var profissionalSistemaID in profissionais)
        //            {
        //                try
        //                {
        //                    client.EnviarParcelasNaoEnviadasAoConfeaPorProfissionalAsync(_chaveAcesso, profissionalSistemaID);
        //                }
        //                catch (Exception ex)
        //                {
        //                    _logger.Error($"Não foi possível enviar a anuidade com pagamento iniciado do profissional com o id {profissionalSistemaID}. Erro: {ex.InnerException?.Message ?? ex.Message}!");
        //                }
        //            }
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        _logger.Error($"Não foi possível enviar as anuidades. Erro: {ex.InnerException?.Message ?? ex.Message}!");
        //    }
        //}
    }
}
