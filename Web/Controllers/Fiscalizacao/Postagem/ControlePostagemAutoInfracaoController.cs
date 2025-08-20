namespace MVC.Controllers.Fiscalizacao.Postagem
{
    using Application.ViewModel.Cadastro.Arquivo.Anexo;
    using Application.ViewModel.Cadastro.Componentes.Endereco;
    using Application.ViewModel.Fiscalizacao.Postagem;
    using Architecture;
    using AutoMapper;
    using Controllers.Cadastro.Componentes;
    using Domain.Logic.Entities.Fiscalizacao.Postagem;
    using System;
    using System.IO;
    using System.Linq;
    using System.Threading.Tasks;
    using System.Web.Mvc;

    public partial class ControlePostagemAutoInfracaoController
    {
        [PermissaoAcesso("RelatorioPostagem", _controller)]
        public ActionResult RelatorioPostagem()
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            if (!_business.ExisteAutosParaGerarRelatorioPostagem())
            {
                EmiteMensagem(_business.ObterMensagens());
                return RedirectToAction("Index");
            }

            return View("~/Views/Fiscalizacao/Postagem/Relatorio/Gerar.cshtml");
        }

        [PermissaoAcesso("RelatorioPostagem", _controller), HttpPost]
        public async Task<ActionResult> GeraRelatorioPostagem(DateTime dataPostagem)
        {
            _business.UsuarioLogado = UsuarioLogado;

            await Task.Run(() => _business.GerarRelatorioPostagem(dataPostagem));

            var msg = string.Join(",", _business.ObterMensagens().Select(x => x.Texto));
            return Json(new { mensagem = msg, id = _business.RelatorioPostagemID }, JsonRequestBehavior.AllowGet);
        }

        [PermissaoAcesso("InformarNumeroAR", _controller)]
        public ActionResult InformarNumeroAR(int id)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("AcessoNegado", "Autenticacao");

            if (!_business.PodeInformarNumeroAR(id))
            {
                AdicionarMensagens(_business.ObterMensagens());
                EmiteMensagem();
                return RedirectToAction("Index");
            }

            return View("~/Views/Fiscalizacao/Postagem/InformarNumeroAR/InformarNumeroAR.cshtml", new InformarNumeroARViewModel
            {
                AutoInfracao = _business.Entidade,
                AutoInfracaoID = _business.Entidade.AutoInfracaoID,
                Endereco = Mapper.Map<EnderecoViewModel>(_business.Entidade.EnderecoAutuado)
            });
        }

        [HttpPost, ValidateInput(false), PermissaoAcesso("InformarNumeroAR", _controller)]
        public ActionResult InformarNumeroAR(InformarNumeroARViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("AcessoNegado", "Autenticacao");

            _business.UsuarioLogado = UsuarioLogado;
            _business.InformarNumeroAR(viewModel, _controlePostagemApp);
            AdicionarMensagens(_business.ObterMensagens());
            EmiteMensagem();

            if (_business.EhValido) return RedirectToAction("Index");

            viewModel.AutoInfracao = _business.Obter(viewModel.AutoInfracaoID ?? 0);
            return View("~/Views/Fiscalizacao/Postagem/InformarNumeroAR/InformarNumeroAR.cshtml", viewModel);
        }

        [PermissaoAcesso("InformarNumeroAR", _controller)]
        public ActionResult ObterEndereco(string cep)
        {
            return PartialView("~/Views/Fiscalizacao/Postagem/InformarNumeroAR/_Endereco.cshtml", new InformarNumeroARViewModel { Endereco = new EnderecoController().ObterEnderecoViewModel(cep) });
        }

        [HttpPost, PermissaoAcesso("CancelarNumeroAR", _controller)]
        public ActionResult CancelarNumeroAR(int id, ConsultaPostagemAutoInfracaoViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("AcessoNegado", "Autenticacao");

            viewModel = _autoInfracaoApp.CancelarNumeroAR(id, viewModel, UsuarioLogado);
            EmiteMensagem(viewModel.ObterMensagens());
            _business.Consulta = Mapper.Map<ConsultaPostagemAutoInfracao>(viewModel);
            return PartialView("~/Views/Fiscalizacao/Postagem/_Filtrar.cshtml", Pesquisar(viewModel));
        }

        [PermissaoAcesso("ReceberAR", _controller)]
        public ActionResult ReceberAR(int id)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("AcessoNegado", "Autenticacao");

            if (!_business.PodeReceberAR(id))
            {
                AdicionarMensagens(_business.ObterMensagens());
                EmiteMensagem();
                return RedirectToAction("Index");
            }

            Anexo = null;
            return View("~/Views/Fiscalizacao/Postagem/ReceberAR/ReceberAR.cshtml", new ReceberARViewModel
            {
                AutoInfracao = _business.Entidade,
                AutoInfracaoID = _business.Entidade.AutoInfracaoID,
                TodosMotivos = _motivoDevolucaoArApp.ObterMotivosSelectListItem()
            });
        }

        [HttpPost, ValidateInput(false), PermissaoAcesso("ReceberAR", _controller)]
        public ActionResult ReceberAR(ReceberARViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("AcessoNegado", "Autenticacao");

            _business.UsuarioLogado = UsuarioLogado;
            viewModel.Anexo = Anexo;
            _business.ReceberAR(viewModel, WebConfig.NomeDoBancoArquivoAtivo, _controlePostagemApp);
            EmiteMensagem(_business.ObterMensagens());

            if (_business.EhValido) return RedirectToAction("Index");

            viewModel.AutoInfracao = _business.Obter(viewModel.AutoInfracaoID);
            viewModel.TodosMotivos = _motivoDevolucaoArApp.ObterMotivosSelectListItem();
            return View("~/Views/Fiscalizacao/Postagem/ReceberAR/ReceberAR.cshtml", viewModel);
        }

        [PermissaoAcesso("InformarDevolucaoARRecebido", _controller)]
        public ActionResult InformarDevolucaoARRecebido(int id)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            Anexo = null;
            var viewModel = _autoInfracaoApp.ObterParaInformarDevolucaoARRecebido(id);
            EmiteMensagem(viewModel.ObterMensagens());
            if (!viewModel.EhValido) return RedirectToAction("Index");

            return View("~/Views/Fiscalizacao/Postagem/ReceberAR/InformarDevolucaoARRecebido.cshtml", viewModel);
        }

        [HttpPost, ValidateInput(false), PermissaoAcesso("InformarDevolucaoARRecebido", _controller)]
        public ActionResult InformarDevolucaoARRecebido(ReceberARViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            viewModel.Anexo = Anexo;
            viewModel = _autoInfracaoApp.InformarDevolucaoARRecebido(viewModel, WebConfig.NomeDoBancoArquivoAtivo, UsuarioLogado);
            EmiteMensagem(viewModel.ObterMensagens());
            if (!viewModel.EhValido) return View("~/Views/Fiscalizacao/Postagem/ReceberAR/InformarDevolucaoARRecebido.cshtml", viewModel);

            Anexo = null;
            return RedirectToAction("Index");
        }

        [HttpPost, PermissaoAcesso("ReceberAR", _controller)]
        public ActionResult UploadAnexoReceberAR()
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
                        Anexo = new NovoAnexoViewModel { NomeArquivo = nomes.Last(), Arquivo = memoryStream.ToArray() };
                    }
            }

            return Json(new { status = "OK" }, JsonRequestBehavior.AllowGet);
        }

        private NovoAnexoViewModel Anexo
        {
            get
            {
                var anexoSessao = Session["AnexosReceberAR"] as NovoAnexoViewModel;
                if (anexoSessao == null)
                {
                    anexoSessao = new NovoAnexoViewModel();
                    Session["AnexosReceberAR"] = anexoSessao;
                }

                return anexoSessao;
            }
            set { Session["AnexosReceberAR"] = value; }
        }
    }
}