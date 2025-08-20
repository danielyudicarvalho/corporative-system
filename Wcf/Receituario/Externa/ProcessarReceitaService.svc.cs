namespace Wcf.Receituario.Externa
{
    using System.Collections.Generic;
    using System.Configuration;
    using System.Linq;
    using System.Net;
    using System.Net.Http;
    using System.Net.Http.Headers;
    using System.Security.Cryptography.X509Certificates;
    using System.Threading.Tasks;
    using Application.Interfaces.Modules.Autenticacao;
    using Application.Interfaces.Modules.Receiturario.Externa;
    using Application.ViewModel.Autenticacao.Usuario;
    using Commons.Log;
    using Domain.Logic.ConstantTypes.Cadastro;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Entities.Poco.ESaniagro.AgrotoxicoCulturas;
    using Domain.Logic.Entities.Poco.ESaniagro.PragasDiagnosticos;
    using Domain.Logic.Entities.Poco.ESaniagro.Produtos;
    using Newtonsoft.Json;
    using Newtonsoft.Json.Linq;
    public class ProcessarReceitaService : IProcessarReceitaService
    {
        private readonly ILogger logger;
        private readonly IUsuarioWbsApplication usuarioWbsApp;
        private readonly UsuarioLogado usuarioLogado = new UsuarioLogado { UsuarioID = 1, Nome = "Sistema" };
        private readonly IReceitaAgroExternaApplication receitaAgroExternaApp;

        private string UrlWsESaniagroToken => ConfigurationManager.AppSettings["UrlWsESaniagroToken"];
        private string UrlWsIagroAgrotoxicoCULTURA => ConfigurationManager.AppSettings["UrlWsIagroAgrotoxicoCULTURA"];
        private string UrlWsESaniagroTokenChave => ConfigurationManager.AppSettings["UrlWsESaniagroTokenChave"];
        private string UrlWsIagroAgrotoxicoDIAGNOSTICO => ConfigurationManager.AppSettings["UrlWsIagroAgrotoxicoDIAGNOSTICO"];
        private string UrlWsIagroAgrotoxicoCulturasPRODUTOS => ConfigurationManager.AppSettings["UrlWsIagroAgrotoxicoCulturasPRODUTOS"];

        public ProcessarReceitaService(ILogger logger, IUsuarioWbsApplication usuarioWbsApp, IReceitaAgroExternaApplication receitaAgroExternaApp)
        {

            this.logger = logger;
            this.usuarioWbsApp = usuarioWbsApp;
            this.receitaAgroExternaApp = receitaAgroExternaApp;
        }

        public List<string>  Processar(int quantidade, string chaveAcesso)
        {
            List<string> retorno = new List<string>();

            var usuario = ValidarChaveAcessoEUrl(chaveAcesso, "ProcessarReceita");
            if (!usuario.EhValido)
            {
                retorno.Add(usuario.ObterMensagensPorExtenso());
                return retorno;
            }

            var viewModel = receitaAgroExternaApp.ProcessarReceitas(quantidade, usuarioLogado);

            retorno.AddRange(viewModel.ObterMensagens().Select(x => x.Texto));

            return retorno;

        }

        public async Task<List<string>> ProcessarReceitasValidandoWbsIagro(int quantidade, string chaveAcesso)
        {
            List<string> retorno = new List<string>();

            var usuario = ValidarChaveAcessoEUrl(chaveAcesso, "ProcessarReceita");
            if (!usuario.EhValido)
            {
                retorno.Add(usuario.ObterMensagensPorExtenso());
                return retorno;
            }

            var receitasAProcessar = receitaAgroExternaApp.ObterReceitasQueEstaoAguardandoProcessamentoParaValidarNoWbsIagro(quantidade);

            if(receitasAProcessar == null)
            {
                retorno.Add("Não foram encontradas receitas para validar no WBS IAGRO!");
                return retorno;
            }

            foreach (var receita in receitasAProcessar)
            {
                var cultura = await ObterCultura(receita.CulturaIDIAGRO);

                if (cultura == null)
                {
                    receita.AdicionarQuebraDeRegra(EMensagemValidacao.Cultura_não_encontrada_na_IAGRO__________);
                    continue;
                }

                receita.CulturaDescricao = cultura.Nome;

                foreach (var recomendacao in receita.Recomendacoes)
                {
                    var diagnostico = await ObterDiagnostico(recomendacao.DiagnosticoIDIAGRO);

                    if (diagnostico == null)
                    {
                        recomendacao.AdicionarQuebraDeRegra(EMensagemValidacao.Diagnóstico_não_encontrado_na_IAGRO__________);
                        continue;
                    }

                    recomendacao.DiagnosticoDescricao = diagnostico.NomeCientifico;

                    var produos = await ObterProdutos(receita.CulturaIDIAGRO, recomendacao.DiagnosticoIDIAGRO);

                    if (produos == null || !produos.Any())
                    {
                        recomendacao.AdicionarQuebraDeRegra(EMensagemValidacao.Produto_comercial_não_encontrado_na_IAGRO__________);
                        continue;
                    }

                    var produto = produos.FirstOrDefault(p => p.ProdutoID == recomendacao.ProdutoIDIAGRO);

                    if (produto == null)
                    {
                        recomendacao.AdicionarQuebraDeRegra(EMensagemValidacao.Produto_comercial_não_encontrado_na_IAGRO__________);
                        continue;
                    }

                    recomendacao.ClasseToxicologicaDescricao = produto.ClasseToxicologica.Nome;
                    recomendacao.ClasseToxicologicaIDIAGRO = produto.ClasseToxicologica.ClasseToxicologicaID;
                    recomendacao.ProdutoDescricao = produto.NomeComercialProduto;

                    if (!produto.ModalidadesAplicacao.Any(x => x.ModalidadeAplicacaoID == recomendacao.ModalidadeIDIAGRO))
                    {
                        recomendacao.AdicionarQuebraDeRegra(EMensagemValidacao.Modalidade_de_aplicação_não_encontrado_na_IAGRO__________);
                        continue;
                    }

                    recomendacao.ModalidadeDescricao =  produto.ModalidadesAplicacao.First(x => x.ModalidadeAplicacaoID == recomendacao.ModalidadeIDIAGRO).Descricao;

                    if (!produto.ClassesAgronomicas.Any(x => x.GrupoID == recomendacao.ClasseAgronomicaIDIAGRO))
                    {
                        recomendacao.AdicionarQuebraDeRegra(EMensagemValidacao.Classe_agronômica_comercial_não_encontrado_na_IAGRO__________);
                        continue;
                    }

                    recomendacao.ClasseAgronomicaDescricao = produto.ClassesAgronomicas.First(x => x.GrupoID == recomendacao.ClasseAgronomicaIDIAGRO).Descricao;

                }

            }

            var view = receitaAgroExternaApp.ProcessarReceitasQueForamValidadasNoWbsIagro(receitasAProcessar, usuarioLogado);
            retorno.AddRange(view.ObterMensagens().Select(t=>t.Texto));

            return retorno;
        }

        public List<string> Reprocessar(int quantidade, string chaveAcesso)
        {
            List<string> retorno = new List<string>();

            var usuario = ValidarChaveAcessoEUrl(chaveAcesso, "ReprocessarReceita");
            if (!usuario.EhValido)
            {
                retorno.Add(usuario.ObterMensagensPorExtenso());
                return retorno;
            }

            var viewModel = receitaAgroExternaApp.ReprocessarReceitas(quantidade, usuarioLogado);

            retorno.AddRange(viewModel.ObterMensagens().Select(x => x.Texto));

            return retorno;
        }

        private UsuarioWbsViewModel ValidarChaveAcessoEUrl(string chaveAcesso, string url)
        {
            var retorno = usuarioWbsApp.ValidarChaveAcessoEUrl(chaveAcesso, url);

            if (!retorno.EhValido)
                logger.Info(retorno.ObterMensagensPorExtenso());

            return retorno;
        }
        private async Task<Domain.Logic.Entities.Poco.Autenticacao.Token> ObterToken()
        {
            Domain.Logic.Entities.Poco.Autenticacao.Token token = null;
            using (var httpClient = new HttpClient())
            {
                List<KeyValuePair<string, string>> postData;
                postData = new List<KeyValuePair<string, string>>();
                postData.Add(new KeyValuePair<string, string>("pessoa", "15417520000171")); // cnpj do crea
                postData.Add(new KeyValuePair<string, string>("chave", UrlWsESaniagroTokenChave));
                postData.Add(new KeyValuePair<string, string>("grant_type", "password"));

                using (var content = new FormUrlEncodedContent(postData))
                {
                    content.Headers.Clear();
                    content.Headers.Add("Content-Type", "application/x-www-form-urlencoded");

                    HttpResponseMessage response = await httpClient.PostAsync(UrlWsESaniagroToken, content);

                    token = await response.Content.ReadAsAsync<Domain.Logic.Entities.Poco.Autenticacao.Token>();
                }
            }

            return token;
        }
        private async Task<Cultura> ObterCultura(int culturaID)
        {
            var model = new Cultura();

            using (var client = new HttpClient())
            {
                ServicePointManager.ServerCertificateValidationCallback += CustomValidation;
                var token = await ObterToken();
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token.access_token);
                client.DefaultRequestHeaders.Accept.Clear();
                client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

                HttpResponseMessage response = await client.GetAsync(string.Format(UrlWsIagroAgrotoxicoCULTURA, culturaID));

                if (response.IsSuccessStatusCode)
                {
                    var result = await response.Content.ReadAsAsync<object>();
                    if (result != null)
                    {
                        var objeto = JObject.Parse(result.ToString());
                        model = objeto["data"].ToObject<Cultura>();
                    }
                }
            }

            return model;
        }
        private async Task<PragaDiagnostico> ObterDiagnostico(int diagnosticoID)
        {
            var model = new PragaDiagnostico();

            using (var client = new HttpClient())
            {
                ServicePointManager.ServerCertificateValidationCallback += CustomValidation;
                var token = await ObterToken();
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token.access_token);
                client.DefaultRequestHeaders.Accept.Clear();
                client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

                HttpResponseMessage response = await client.GetAsync(string.Format(UrlWsIagroAgrotoxicoDIAGNOSTICO, diagnosticoID));

                if (response.IsSuccessStatusCode)
                {
                    var result = await response.Content.ReadAsAsync<object>();
                    if (result != null)
                    {
                        var objeto = JObject.Parse(result.ToString());
                        model = objeto["data"].ToObject<PragaDiagnostico>();
                        //var u = JsonConvert.DeserializeObject<PragaDiagnostico>(r.ToString()); //.Replace("data", "PragaDiagnostico"));
                        //model = r.PragasDiagnosticos;
                    }
                }
            }

            return model;
        }
        private async Task<List<Produtos>> ObterProdutos(int culturaID, int pragaID)
        {
            var model = new List<Produtos>();

            using (var client = new HttpClient())
            {
                ServicePointManager.ServerCertificateValidationCallback += CustomValidation;
                var token = await ObterToken();
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token.access_token);
                client.DefaultRequestHeaders.Accept.Clear();
                client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

                HttpResponseMessage response = await client.GetAsync(string.Format(UrlWsIagroAgrotoxicoCulturasPRODUTOS, culturaID, pragaID));

                if (response.IsSuccessStatusCode)
                {
                    var result = await response.Content.ReadAsAsync<object>();
                    if (result != null)
                    {
                        var r = JsonConvert.DeserializeObject<RetornoProdutos>(result.ToString().Replace("data", "Produtos"));
                        model = r.Produtos;
                    }
                }
            }

            return model;
        }

        private static bool CustomValidation(object sender, X509Certificate cert, X509Chain chain, System.Net.Security.SslPolicyErrors error)
        {
            return true;
        }

    }
}
