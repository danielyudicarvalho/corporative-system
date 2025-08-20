namespace MVC.Controllers.Fiscalizacao
{
    using Application.Interfaces.Modules.Cadastro;
    using Application.Interfaces.Modules.Fiscalizacao.Cadastro;
    using Application.Interfaces.Modules.Fiscalizacao.Endereco;
    using Application.ViewModel.Fiscalizacao.Endereco;
    using Application.ViewModel.Google;
    using Architecture;
    using Commons.Util;
    using Newtonsoft.Json;
    using System.Linq;
    using System.Net;
    using System.Net.Http;
    using System.Net.Http.Headers;
    using System.Security.Cryptography.X509Certificates;
    using System.Threading.Tasks;
    using System.Web.Mvc;
    public class MapaFiscalizacaoController : BaseController
    {
        private const string controller = "MapaFiscalizacao";

        private readonly IEnderecoFiscalizacaoApplication _enderecoApp;
        private readonly IConsultaEnderecoFiscalizacaoApplication _consultaEnderecoApp;
        private readonly IMunicipioApplication _municipioApp;
        private readonly IMotivoFiscalizacaoApplication _motivoFiscalizacaoApp;

        public MapaFiscalizacaoController(IEnderecoFiscalizacaoApplication enderecoApp, IConsultaEnderecoFiscalizacaoApplication consultaEnderecoApp, IMunicipioApplication municipioApp, IMotivoFiscalizacaoApplication motivoFiscalizacaoApp)
        {
            _enderecoApp = enderecoApp;
            _consultaEnderecoApp = consultaEnderecoApp;
            _municipioApp = municipioApp;
            _motivoFiscalizacaoApp = motivoFiscalizacaoApp;
        }

        [AllowAnonymous]
        public ActionResult Index()
        {
            var viewModel = new ConsultaEnderecoMapsViewModel
            {
                UsuarioLogado = UsuarioLogado,
                Municipios = _municipioApp.ObterMunicipiosDoMatoGrossoDoSul(),
                Locais = _motivoFiscalizacaoApp.ObterSelectListItemsAtivosMapaFiscalizacao()
            };

            return View("~/Views/Fiscalizacao/MapaFiscalizacao/Index.cshtml", viewModel);
        }

        [HttpPost, AllowAnonymous]
        public JsonResult Filtrar(ConsultaEnderecoMapsViewModel viewModel)
        {
            viewModel = _consultaEnderecoApp.ObterEnderecoObraServicoFichaVisitaParaApresentarNoMapa(viewModel, ValorCaptcha);
            if (viewModel.Enderecos.Any())
                foreach (var ret in viewModel.Enderecos)
                    ret.ConfigurarModalMaps(Configuracao.EnderecoDaAplicacao, UsuarioEstaLogado && UsuarioLogado.EhFuncionarioDoCrea);

            var msg = string.Join(" ", viewModel.ObterMensagens().Select(x => x.Texto));

            return Json(new { status = viewModel.EhValido, msg = msg, enderecos = viewModel.Enderecos });
        }

        [PermissaoAcesso("Atualizar", controller)]
        public ActionResult Atualizar()
        {
            return View("~/Views/Fiscalizacao/MapaFiscalizacao/Atualizar.cshtml");
        }

        [PermissaoAcesso("Atualizar", controller)]
        public async Task<ActionResult> AtualizarCoordenadeAsync()
        {
            var endercos = _enderecoApp.ObterEndereObraServicoFichaVisitaParaAtualizarCoordenadaDoGoogleMaps();
            var cont = 0;
            AdicionarMensagem($"Foram encontrados {endercos.Count()} endereços para atualizar.<br/>", ETipoMensagem.AVISO);

            foreach (var end in endercos)
            {
                var atualizar = true;

                var retorno = await ConsultaGoogleMaps(end.EnderecoPesquisa);

                if (retorno == null || !retorno.status.Equals("OK"))
                {
                    retorno = await ConsultaGoogleMaps(end.Cep);
                    atualizar = retorno != null && retorno.status.Equals("OK");
                    if (retorno?.status == "OVER_QUERY_LIMIT")
                    {
                        AdicionarMensagem("A cota diária de consultas no google foi atingida!.<br/>", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                        break;
                    }
                }

                if (atualizar)
                {
                    var geo = retorno.results.First().geometry;
                    _enderecoApp.AtualizarCoordenadaMaps(end.EnderecoFiscalizacaoID, geo.location.lat, geo.location.lng);
                    if (!_enderecoApp.Entidade.EhValido)
                        AdicionarMensagens(_enderecoApp.Entidade.ObterMensagens());
                }
                else
                {
                    _enderecoApp.AtualizarEnderecoNaoEncontradoNoGoogleMaps(end.EnderecoFiscalizacaoID);
                    if (!_enderecoApp.Entidade.EhValido)
                        AdicionarMensagens(_enderecoApp.Entidade.ObterMensagens());
                }

                cont++;
            }

            AdicionarMensagem($"Foram processados {cont} endereços.", ETipoMensagem.INFORMATIVO);

            var msg = string.Join(" ", ObterMensagens().Select(x => x.Texto));

            return Json(msg, JsonRequestBehavior.AllowGet);

        }

        private async Task<RetornoMaps> ConsultaGoogleMaps(string endereco)
        {
            using (var client = new HttpClient())
            {
                ServicePointManager.ServerCertificateValidationCallback += CustomValidation;
                client.DefaultRequestHeaders.Accept.Clear();
                client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

                var str = $"https://maps.googleapis.com/maps/api/geocode/json?address={endereco}&key=AIzaSyCaAoPM_xrwTLpQ2BNyrh_EuH1o6Y86lFA";

                var response = await client.GetAsync(str);

                if (response.IsSuccessStatusCode)
                {
                    var result = await response.Content.ReadAsAsync<object>();
                    var retorno = JsonConvert.DeserializeObject<RetornoMaps>(result.ToString());
                    return retorno;
                }
            }

            return null;
        }
        private static bool CustomValidation(object sender, X509Certificate cert, X509Chain chain, System.Net.Security.SslPolicyErrors error)
        {
            return true;
        }
    }
}