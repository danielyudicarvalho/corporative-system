namespace MVC.Controllers.Receituario.Externa
{
    using Application.Interfaces.Modules.Receiturario.Externa;
    using Application.ViewModel.Receituario.Externa;
    using Architecture;
    using Commons.Util;
    using Newtonsoft.Json;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Net;
    using System.Net.Http;
    using System.Text;
    using System.Threading.Tasks;
    using System.Web.Mvc;
    using Application.ViewModel.Receituario.Externa.Manutencao;

    public partial class ReceitaAgroExternaController : BaseController
    {
        private const string controller = "ReceitaAgroExterna";
        private readonly IConsultaReceitaAgroExternaApplication _consultaReceitaAgroExternaApp;
        private readonly IReceitaAgroExternaApplication _receitaAgroExternaApp;

        public ReceitaAgroExternaController(IConsultaReceitaAgroExternaApplication consultaReceitaAgroExternaApp, IReceitaAgroExternaApplication receitaAgroExternaApp)
        {
            _consultaReceitaAgroExternaApp = consultaReceitaAgroExternaApp;
            _receitaAgroExternaApp = receitaAgroExternaApp;
        }

        [PermissaoAcesso("TransmitirReceitaFormulario", controller)]
        public ActionResult TransmitirReceitaFormulario()
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            Recomendacoes = null;
            return View("~/Views/Receituario/Externa/Transmitir/TransmitirReceitaFormulario.cshtml");
        }

        [HttpPost, PermissaoAcesso("TransmitirReceitaFormulario", controller)]
        public async Task<ActionResult> TransmitirReceitaFormulario(TransmitirReceitaFormularioViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            viewModel.Recomendacoes = Recomendacoes;
            var retornoReceitaAgroExterna = new RetornoReceitaAgroExternaViewModel();
            try
            {
                using (var client = new HttpClient())
                {
                    var configuracoes = new JsonSerializerSettings { DateFormatString = "dd/MM/yyyy" };
                    var jsonReceitaAgroExterna = JsonConvert.SerializeObject(viewModel, Formatting.Indented, configuracoes);
                    var stringContent = new StringContent(jsonReceitaAgroExterna, Encoding.UTF8, "application/json");

                    var url = new Uri($"{WebConfig.EnderecoWbs}/Receituario/Externa/ReceitaAgronomicaExternaService.svc/TransmitirReceitaAgronomica");
                    var response = await client.PostAsync(url, stringContent);

                    if (response.StatusCode == HttpStatusCode.OK)
                    {
                        var jsonString = response.Content.ReadAsStringAsync();
                        jsonString.Wait();
                        retornoReceitaAgroExterna = JsonConvert.DeserializeObject<RetornoReceitaAgroExternaViewModel>(jsonString.Result);
                    }
                    else
                        retornoReceitaAgroExterna.Status = response.StatusCode.Descricao();
                }
            }
            catch (Exception e)
            {
                retornoReceitaAgroExterna.Status = e.Message;
            }

            return PartialView("~/Views/Receituario/Externa/Transmitir/_ModalRespostaTransmissao.cshtml", retornoReceitaAgroExterna);
        }

        [HttpPost, PermissaoAcesso("TransmitirReceitaFormulario", controller)]
        public ActionResult AdicionarRecomendaoTransmitirReceitaFormulario(TransmitirReceitaRecomendacaoFormularioViewModel viewModel)
        {
            viewModel.TransmitirReceitaRecomendacaoFormularioID = (Recomendacoes.Any() ? Recomendacoes.Max(m => m.TransmitirReceitaRecomendacaoFormularioID) : 0) + 1;
            Recomendacoes.Add(viewModel);
            EmiteMensagem(new List<Mensagem> { new Mensagem("Recomendação adicionada com sucesso!", ETipoMensagem.SUCESSO) });
            return PartialView("~/Views/Receituario/Externa/Transmitir/_Recomendacoes.cshtml", Recomendacoes);
        }

        [HttpPost, PermissaoAcesso("TransmitirReceitaFormulario", controller)]
        public ActionResult ExcluirRecomendaoTransmitirReceitaFormulario(int id)
        {
            if (Recomendacoes.Any(r => r.TransmitirReceitaRecomendacaoFormularioID == id))
            {
                var recomendacao = Recomendacoes.First(r => r.TransmitirReceitaRecomendacaoFormularioID == id);
                Recomendacoes.Remove(recomendacao);
                EmiteMensagem(new List<Mensagem> { new Mensagem("Recomendação removida com sucesso!", ETipoMensagem.SUCESSO) });
            }

            return PartialView("~/Views/Receituario/Externa/Transmitir/_Recomendacoes.cshtml", Recomendacoes);
        }

        [PermissaoAcesso("Visualizar", controller)]
        public ActionResult Visualizar(int id)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var viewModel = _receitaAgroExternaApp.ObterParaVisualizar(id, UsuarioLogado);
            EmiteMensagem(viewModel.ObterMensagens());
            if (!viewModel.EhValido) return RedirectToAction("Index");

            return View("~/Views/Receituario/Externa/Visualizar/Visualizar.cshtml", viewModel);
        }

        [HttpPost, PermissaoAcesso("Reprocessar", controller)]
        public ActionResult Reprocessar(int id, ConsultaReceitaAgroExternaViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var retorno = _receitaAgroExternaApp.ReprocessarReceita(id, UsuarioLogado);
            EmiteMensagem(retorno.ObterMensagens(),true);
            Consulta(ref viewModel);
            return PartialView("~/Views/Receituario/Externa/Manutencao/_ResultadoPesquisa.cshtml", viewModel);
        }

        private List<TransmitirReceitaRecomendacaoFormularioViewModel> Recomendacoes
        {
            get
            {
                var lista = Session["RecomendacoesTransmitirReceitaFormulario"] as List<TransmitirReceitaRecomendacaoFormularioViewModel>;
                if (lista == null)
                {
                    lista = new List<TransmitirReceitaRecomendacaoFormularioViewModel>();
                    Session["RecomendacoesTransmitirReceitaFormulario"] = lista;
                }

                return lista;
            }
            set { Session["RecomendacoesTransmitirReceitaFormulario"] = value; }
        }
    }
}