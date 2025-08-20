namespace MVC.Controllers.Reuniao.Convocacao.Convocado
{
    using System.IO;
    using System.Linq;
    using Application.ViewModel.Cadastro.Arquivo.Anexo;
    using System;
    using System.Web.Mvc;
    using Application.ViewModel.Reuniao.Convocacao.Convocado.Manutencao;
    using Application.Interfaces.Modules.Reuniao.Convocacao.Convocado;
    using Application.ViewModel.Reuniao.Convocacao.Convocado;
    using Architecture;
    public partial class ReuniaoConvocadoController : BaseController
    {
        private const string controller = "ReuniaoConvocado";
        private readonly IConsultaConvocacoesConvocadoReuniaoApplication consultaApp;
        private readonly IReuniaoConvocadoApplication reuniaoConvocadoApp;

        public ReuniaoConvocadoController(IConsultaConvocacoesConvocadoReuniaoApplication consultaApp, IReuniaoConvocadoApplication reuniaoConvocadoApp)
        {
            this.consultaApp = consultaApp;
            this.reuniaoConvocadoApp = reuniaoConvocadoApp;
        }

        [PermissaoAcesso("Index", controller)]
        public ActionResult Index()
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var viewModel = new ConsultaConvocacoesConvocadoReuniaoViewModel();
            Consulta(ref viewModel);
            return View("~/Views/Reuniao/Convocacao/Convocado/Manutencao/Index.cshtml", viewModel);
        }

        [HttpPost]
        [PermissaoAcesso("Index", controller)]
        public ActionResult ConsultaPaginacao(ConsultaConvocacoesConvocadoReuniaoViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            Consulta(ref viewModel);
            return PartialView("~/Views/Reuniao/Convocacao/Convocado/Manutencao/_ResultadoPaginacao.cshtml", viewModel);
        }

        [PermissaoAcesso("Visualizar", controller)]
        public ActionResult Visualizar(Guid id)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var viewModel = reuniaoConvocadoApp.ObterPorID(id);

            if (viewModel == null) return RedirectToAction("Index");

            if (viewModel.DataLeitura == null)
                viewModel = reuniaoConvocadoApp.RegistrarLeitura(id, UsuarioLogado);

            return View("~/Views/Reuniao/Convocacao/Convocado/Visualizar/Visualizar.cshtml", ConfigurarPermissoes(viewModel));
        }


        [HttpPost]
        [PermissaoAcesso("ConfirmarPresenca", controller)]
        public ActionResult JustificarAusencia(JustificarAusenciaReuniaoConvocacaoViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            viewModel.Anexo = anexo;
            reuniaoConvocadoApp.RegistrarAusencia(viewModel, WebConfig.NomeDoBancoArquivoAtivo, UsuarioLogado);

            if (!viewModel.EhValido) return AlertErro(viewModel.ObterMensagens());

            EmiteMensagem(viewModel.ObterMensagens(),true);

            var viewModelVisualizar = reuniaoConvocadoApp.ObterPorID(viewModel.Id);

            return PartialView("~/Views/Reuniao/Convocacao/Convocado/Visualizar/_Visualizar.cshtml", ConfigurarPermissoes(viewModelVisualizar));
        }


        [HttpGet]
        [PermissaoAcesso("ConfirmarPresenca", controller)]
        public ActionResult ConfirmarPresenca(Guid id)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var  viewModel =  reuniaoConvocadoApp.RegistrarPresensa(id, UsuarioLogado);

            EmiteMensagem(viewModel.ObterMensagens(),true);

            return PartialView("~/Views/Reuniao/Convocacao/Convocado/Visualizar/_Visualizar.cshtml", ConfigurarPermissoes(viewModel));
        }


        [HttpPost]
        [PermissaoAcesso("ConfirmarPresenca", controller)]
        public virtual JsonResult Upload()
        {
            var arquivos = Request.Files;
            if (arquivos != null && arquivos.Count > 0)
            {
                var arquivo = arquivos[0];
                if (arquivo != null)
                    using (var inputStream = arquivo.InputStream)
                    {
                        var memoryStream = inputStream as MemoryStream;
                        if (memoryStream == null)
                        {
                            memoryStream = new MemoryStream();
                            inputStream.CopyTo(memoryStream);
                        }
                        var nomes = arquivo.FileName.Split('\\');
                        anexo = new NovoAnexoViewModel { NomeArquivo = nomes.Last(), Arquivo = memoryStream.ToArray() };
                    }
            }

            return Json(new { status = "OK" }, JsonRequestBehavior.AllowGet);
        }

        private NovoAnexoViewModel anexo
        {
            get
            {
                var anx = TempData["AnexoJustificativaAusencia"];
                return (anx != null ? (NovoAnexoViewModel)TempData["AnexoJustificativaAusencia"] : null);
            }
            set { TempData["AnexoJustificativaAusencia"] = value; }
        }


        private void Consulta(ref ConsultaConvocacoesConvocadoReuniaoViewModel viewModel)
        {
            viewModel.UsuarioLogado = UsuarioLogado;
            viewModel = consultaApp.ConsultarPaginacao(viewModel, UsuarioLogado);
            viewModel.PermissoesPagina = ObtemLinkPermitidoNaPagina(controller);
        }

        private VisualizarConvocacaoConvocadoReuniaoViewModel ConfigurarPermissoes(VisualizarConvocacaoConvocadoReuniaoViewModel viewModel)
        {
            viewModel.PermissoesPagina = ObtemLinkPermitidoNaPagina(controller);
            viewModel.PermissoesPagina.AddRange(ObtemLinkPermitidoNaPagina("ReuniaoPauta"));
            return viewModel;
        }

    }
}