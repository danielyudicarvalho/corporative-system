namespace MVC.Controllers.Anuidade
{
    using Application.Interfaces.Modules.Anuidade.BaixaAnuidadeOutroCrea;
    using Application.Interfaces.Modules.Cadastro.Arquivo;
    using Application.Interfaces.Modules.Cadastro.PessoaFisica.ProfissionalSistema;
    using Application.ViewModel.Anuidade.BaixaAnuidadeOutroCrea;
    using Architecture;
    using AutoMapper;
    using Commons.Util;
    using Domain.Logic.Entities.Anuidade.BaixaAnuidadeOutroCrea;
    using Domain.Logic.Entities.Anuidade.Poco;
    using Domain.Logic.Entities.Cadastro.Arquivo;
    using System.Collections.Generic;
    using System.IO;
    using System.Linq;
    using System.Web.Mvc;

    public class SolicitacaoBaixaAnuidadeController : BaseController
    {
        private const string Controller = "SolicitacaoBaixaAnuidade";
        private readonly IProfissionalSistemaApplication _profissionalSistemaApp;
        private readonly ISolicitacaoBaixaAnuidadeApplication _solicitacaoBaixaAnuidadeApp;
        private readonly IAnexoApplication _anexoApp;
        private readonly IConsultaSolicitacaoBaixaAnuidadeApplication _consultaSolicitacaoBaixaAnuidadeApp;

        public SolicitacaoBaixaAnuidadeController(IProfissionalSistemaApplication profissionalSistemaApp, ISolicitacaoBaixaAnuidadeApplication solicitacaoBaixaAnuidadeApp, IAnexoApplication anexoApp,
            IConsultaSolicitacaoBaixaAnuidadeApplication consultaSolicitacaoBaixaAnuidadeApp)
        {
            _profissionalSistemaApp = profissionalSistemaApp;
            _solicitacaoBaixaAnuidadeApp = solicitacaoBaixaAnuidadeApp;
            _anexoApp = anexoApp;
            _consultaSolicitacaoBaixaAnuidadeApp = consultaSolicitacaoBaixaAnuidadeApp;
        }

        [PermissaoAcesso("Index", Controller)]
        public ActionResult Index()
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var vm = new ConsultaSolicitacaoBaixaAnuidadeViewModel
            {
                UsuarioLogado = UsuarioLogado,
                PermissoesPagina = ObtemLinkPermitidoNaPagina(Controller)
            };

            EmiteMensagem(true);
            return View("~/Views/Anuidade/SolicitacaoBaixaAnuidade/Index.cshtml", vm);
        }

        [HttpPost, PermissaoAcesso("Index", Controller)]
        public ActionResult Filtrar(ConsultaSolicitacaoBaixaAnuidadeViewModel vm)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            _consultaSolicitacaoBaixaAnuidadeApp.UsuarioLogado = UsuarioLogado;
            _consultaSolicitacaoBaixaAnuidadeApp.ConsultaSolicitacaoBaixaAnuidade = Mapper.Map<ConsultaSolicitacaoBaixaAnuidadePoco>(vm);
            Pesquisar(ref vm);

            return PartialView("~/Views/Anuidade/SolicitacaoBaixaAnuidade/_Filtrar.cshtml", vm);
        }

        [PermissaoAcesso("Inserir", Controller)]
        public ActionResult InformarProfissionalSistema()
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            if (!UsuarioLogado.EhFuncionarioDoCrea) return RedirectToAction("Inserir", new { profissionalSistemaID = UsuarioLogado.PessoaID });

            EmiteMensagem(true);
            return View("~/Views/Anuidade/SolicitacaoBaixaAnuidade/Inserir/InformarProfissionalSistema.cshtml");
        }

        [PermissaoAcesso("Inserir", Controller)]
        public ActionResult Inserir(int profissionalSistemaID)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            _profissionalSistemaApp.Obter(profissionalSistemaID);
            _solicitacaoBaixaAnuidadeApp.PodeRealizarSolicitacao(_profissionalSistemaApp.Entidade, UsuarioLogado);
            if (!_solicitacaoBaixaAnuidadeApp.Entidade.EhValido)
            {
                EmiteMensagem(_solicitacaoBaixaAnuidadeApp.Entidade.ObterMensagens());

                if (UsuarioLogado.EhFuncionarioDoCrea) return RedirectToAction("InformarProfissionalSistema");

                return RedirectToAction("Index");
            }

            AnexosInserirSolicitacao = null;
            var vm = new InserirSolicitacaoBaixaAnuidadeViewModel { ProfissionalSistemaID = profissionalSistemaID };
            MontarViewModel(vm);
            return View("~/Views/Anuidade/SolicitacaoBaixaAnuidade/Inserir/Inserir.cshtml", vm);
        }

        [HttpPost, PermissaoAcesso("Inserir", Controller)]
        public ActionResult Inserir(InserirSolicitacaoBaixaAnuidadeViewModel vm)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            vm.Anexos = AnexosInserirSolicitacao;
            _solicitacaoBaixaAnuidadeApp.Inserir(vm, WebConfig.NomeDoBancoArquivoAtivo, UsuarioLogado);
            EmiteMensagem(_solicitacaoBaixaAnuidadeApp.Entidade.ObterMensagens());
            if (_solicitacaoBaixaAnuidadeApp.Entidade.EhValido)
            {
                AnexosInserirSolicitacao = null;
                return RedirectToAction("Index");
            }

            MontarViewModel(vm);
            return View("~/Views/Anuidade/SolicitacaoBaixaAnuidade/Inserir/Inserir.cshtml", vm);
        }

        [PermissaoAcesso("InformarPagamentoParcela", Controller)]
        public ActionResult InformarPagamentoParcela(int id)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            _solicitacaoBaixaAnuidadeApp.Obter(id);
            _solicitacaoBaixaAnuidadeApp.PodeInformarPagamentoParcela(UsuarioLogado);
            if (!_solicitacaoBaixaAnuidadeApp.Entidade.EhValido)
            {
                EmiteMensagem(_solicitacaoBaixaAnuidadeApp.Entidade.ObterMensagens());
                return RedirectToAction("Index");
            }

            AnexosInformarPagamentoParcela = null;
            _solicitacaoBaixaAnuidadeApp.Obter(id);
            var vm = new InformarPagamentoParcelaViewModel
            {
                SolicitacaoBaixaAnuidade = Mapper.Map<SolicitacaoBaixaAnuidadeViewModel>(_solicitacaoBaixaAnuidadeApp.Entidade)
            };
            return View("~/Views/Anuidade/SolicitacaoBaixaAnuidade/InformarPagamentoParcela/InformarPagamentoParcela.cshtml", vm);
        }

        [HttpPost, PermissaoAcesso("InformarPagamentoParcela", Controller)]
        public ActionResult InformarPagamentoParcela(InformarPagamentoParcelaViewModel vm)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            vm.Anexos = AnexosInformarPagamentoParcela;
            _solicitacaoBaixaAnuidadeApp.InformarPagamentoParcela(vm, WebConfig.NomeDoBancoArquivoAtivo, UsuarioLogado);
            EmiteMensagem(_solicitacaoBaixaAnuidadeApp.Entidade.ObterMensagens());
            if (_solicitacaoBaixaAnuidadeApp.Entidade.EhValido)
            {
                AnexosInformarPagamentoParcela = null;
                return RedirectToAction("Index");
            }

            vm.SolicitacaoBaixaAnuidade = Mapper.Map<SolicitacaoBaixaAnuidadeViewModel>(_solicitacaoBaixaAnuidadeApp.Entidade);
            return View("~/Views/Anuidade/SolicitacaoBaixaAnuidade/InformarPagamentoParcela/InformarPagamentoParcela.cshtml", vm);
        }

        [PermissaoAcesso("Aprovar", Controller)]
        public ActionResult Aprovar(int id)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            _solicitacaoBaixaAnuidadeApp.Obter(id);
            _solicitacaoBaixaAnuidadeApp.PodeDeferirOuIndeferirParcelasDaSolicitacao(UsuarioLogado);
            if (!_solicitacaoBaixaAnuidadeApp.Entidade.EhValido)
            {
                EmiteMensagem(_solicitacaoBaixaAnuidadeApp.Entidade.ObterMensagens());
                return RedirectToAction("Index");
            }

            _solicitacaoBaixaAnuidadeApp.Entidade.Anexos = _anexoApp.ObterAtivosPorChaveENomeTabela(_solicitacaoBaixaAnuidadeApp.Entidade.SolicitacaoBaixaAnuidadeID, typeof(SolicitacaoBaixaAnuidade).FullName).ToList();
            var vm = new AprovarSolicitacaoBaixaAnuidadeViewModel
            {
                SolicitacaoBaixaAnuidade = Mapper.Map<SolicitacaoBaixaAnuidadeViewModel>(_solicitacaoBaixaAnuidadeApp.Entidade)
            };
            return View("~/Views/Anuidade/SolicitacaoBaixaAnuidade/Aprovar.cshtml", vm);
        }

        [HttpPost, PermissaoAcesso("Aprovar", Controller)]
        public ActionResult Aprovar(AprovarSolicitacaoBaixaAnuidadeViewModel vm)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            _solicitacaoBaixaAnuidadeApp.DeferirOuIndeferirParcelasDaSolicitacao(vm, UsuarioLogado);
            EmiteMensagem(_solicitacaoBaixaAnuidadeApp.Entidade.ObterMensagens());
            if (_solicitacaoBaixaAnuidadeApp.Entidade.EhValido) return RedirectToAction("Index");

            _solicitacaoBaixaAnuidadeApp.Entidade.Anexos = _anexoApp.ObterAtivosPorChaveENomeTabela(_solicitacaoBaixaAnuidadeApp.Entidade.SolicitacaoBaixaAnuidadeID, typeof(SolicitacaoBaixaAnuidade).FullName).ToList();
            vm.SolicitacaoBaixaAnuidade = Mapper.Map<SolicitacaoBaixaAnuidadeViewModel>(_solicitacaoBaixaAnuidadeApp.Entidade);
            return View("~/Views/Anuidade/SolicitacaoBaixaAnuidade/Aprovar.cshtml", vm);
        }

        [PermissaoAcesso("Visualizar", Controller)]
        public ActionResult Visualizar(int id)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            _solicitacaoBaixaAnuidadeApp.Obter(id);
            if (_solicitacaoBaixaAnuidadeApp.Entidade == null)
            {
                AdicionarMensagem("Solicitação não encontrada!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                EmiteMensagem();
                return RedirectToAction("Index");
            }

            _solicitacaoBaixaAnuidadeApp.Entidade.UsuarioLogado = UsuarioLogado;
            _solicitacaoBaixaAnuidadeApp.Entidade.Anexos = _anexoApp.ObterAtivosPorChaveENomeTabela(_solicitacaoBaixaAnuidadeApp.Entidade.SolicitacaoBaixaAnuidadeID, typeof(SolicitacaoBaixaAnuidade).FullName).ToList();
            return View("~/Views/Anuidade/SolicitacaoBaixaAnuidade/Visualizar.cshtml", Mapper.Map<SolicitacaoBaixaAnuidadeViewModel>(_solicitacaoBaixaAnuidadeApp.Entidade));
        }

        public ActionResult MontarParcelas(InserirSolicitacaoBaixaAnuidadeViewModel vm)
        {
            vm.Parcelas = _solicitacaoBaixaAnuidadeApp.MontarParcelas(vm.TotalParcelas.Value, vm.DataDoPrimeiroVencimento.Value, UsuarioLogado);
            return PartialView("~/Views/Anuidade/SolicitacaoBaixaAnuidade/Inserir/_Parcelas.cshtml", vm);
        }

        [HttpPost]
        public ActionResult UploadAnexo()
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            ObterAnexos(AnexosInserirSolicitacao);
            EmiteMensagem();
            return View("~/Views/Anuidade/SolicitacaoBaixaAnuidade/Inserir/_Anexos.cshtml", AnexosInserirSolicitacao);
        }

        [HttpPost]
        public ActionResult UploadAnexoInformarPagamentoParcela()
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            ObterAnexos(AnexosInformarPagamentoParcela);
            EmiteMensagem();
            return View("~/Views/Anuidade/SolicitacaoBaixaAnuidade/InformarPagamentoParcela/_Anexos.cshtml", AnexosInformarPagamentoParcela);
        }

        [HttpPost]
        public ActionResult RemoverAnexo(int id)
        {
            var anexo = AnexosInserirSolicitacao.FirstOrDefault(x => x.AnexoID == id);
            if (anexo != null)
            {
                AnexosInserirSolicitacao.Remove(anexo);
                AdicionarMensagem($"Anexo <strong>{anexo.NomeAnexo}</strong> removido com sucesso!", ETipoMensagem.SUCESSO);
                EmiteMensagem();
            }

            return View("~/Views/Anuidade/SolicitacaoBaixaAnuidade/Inserir/_Anexos.cshtml", AnexosInserirSolicitacao);
        }

        [HttpPost]
        public ActionResult RemoverAnexoInformarPagamentoParcela(int id)
        {
            var anexo = AnexosInformarPagamentoParcela.FirstOrDefault(x => x.AnexoID == id);
            if (anexo != null)
            {
                AnexosInformarPagamentoParcela.Remove(anexo);
                AdicionarMensagem($"Anexo <strong>{anexo.NomeAnexo}</strong> removido com sucesso!", ETipoMensagem.SUCESSO);
                EmiteMensagem();
            }

            return View("~/Views/Anuidade/SolicitacaoBaixaAnuidade/InformarPagamentoParcela/_Anexos.cshtml", AnexosInformarPagamentoParcela);
        }

        private List<Anexo> AnexosInserirSolicitacao
        {
            get
            {
                var lista = Session["AnexosInserirSolicitacaoBaixaAnuidade"] as List<Anexo>;
                if (lista == null)
                {
                    lista = new List<Anexo>();
                    Session["AnexosInserirSolicitacaoBaixaAnuidade"] = lista;
                }

                return lista;
            }
            set { Session["AnexosInserirSolicitacaoBaixaAnuidade"] = value; }
        }
        private List<Anexo> AnexosInformarPagamentoParcela
        {
            get
            {
                var lista = Session["AnexosInformarPagamentoParcela"] as List<Anexo>;
                if (lista == null)
                {
                    lista = new List<Anexo>();
                    Session["AnexosInformarPagamentoParcela"] = lista;
                }

                return lista;
            }
            set { Session["AnexosInformarPagamentoParcela"] = value; }
        }
        private void ObterAnexos(List<Anexo> anexos)
        {
            if (Request.Files?.Count > 0)
            {
                for (var i = 0; i < Request.Files.Count; i++)
                {
                    var arquivo = Request.Files[i];
                    if (arquivo != null && arquivo.ContentLength > 0)
                    {
                        using (var inputStream = arquivo.InputStream)
                        {
                            var memoryStream = inputStream as MemoryStream;
                            if (memoryStream == null)
                            {
                                memoryStream = new MemoryStream();
                                inputStream.CopyTo(memoryStream);
                            }
                            var nomes = arquivo.FileName.Split('\\');
                            anexos.Add(new Anexo
                            {
                                AnexoID = (anexos.LastOrDefault()?.AnexoID ?? 0) + 1,
                                NomeArquivo = nomes.Last(),
                                Arquivo = memoryStream.ToArray()
                            });
                            AdicionarMensagem($"Anexo <strong>{nomes.Last()}</strong> adicionado com sucesso!", ETipoMensagem.SUCESSO);
                        }
                    }
                }
            }
        }
        private void MontarViewModel(InserirSolicitacaoBaixaAnuidadeViewModel vm)
        {
            if (!UsuarioLogado.EhFuncionarioDoCrea) vm.ProfissionalSistemaID = UsuarioLogado.PessoaID;

            _profissionalSistemaApp.Obter(vm.ProfissionalSistemaID);
            vm.UsuarioLogado = UsuarioLogado;
            vm.Anexos = AnexosInserirSolicitacao;
            vm.ProfissionalSistema = _profissionalSistemaApp.ObterConvertendoEmViewModel(vm.ProfissionalSistemaID);
            if (vm.ProfissionalSistema != null)
                vm.QuantidadeMaximaParcelas =
                    _solicitacaoBaixaAnuidadeApp.ObterQuantidadeMaximaDeParcelas(vm.ProfissionalSistema
                        .TipoCriterioCobrancaAnuidade);

            vm.AnosExibicao = _profissionalSistemaApp.Entidade.ObterExerciciosParaBaixaDeAnuidadePagaEmOutroCrea();
        }
        private void Pesquisar(ref ConsultaSolicitacaoBaixaAnuidadeViewModel vm)
        {
            _consultaSolicitacaoBaixaAnuidadeApp.PaginaAtual = vm.PaginaAtual;
            _consultaSolicitacaoBaixaAnuidadeApp.ConsultarPaginacao();
            vm.QtdItens = _consultaSolicitacaoBaixaAnuidadeApp.QtdtItens;
            vm.QtdPaginas = _consultaSolicitacaoBaixaAnuidadeApp.QtdPaginas;
            if (_consultaSolicitacaoBaixaAnuidadeApp.Entidades != null) vm.Solicitacoes = _consultaSolicitacaoBaixaAnuidadeApp.Entidades.AsEnumerable().Select(Mapper.Map<SolicitacaoBaixaAnuidadeViewModel>).ToList();
            vm.PermissoesPagina = ObtemLinkPermitidoNaPagina(Controller);
        }
    }
}
