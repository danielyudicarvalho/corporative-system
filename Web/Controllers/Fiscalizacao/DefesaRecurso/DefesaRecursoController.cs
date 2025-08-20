namespace MVC.Controllers.Fiscalizacao.DefesaRecurso
{
    using Application.Interfaces.Modules.Art;
    using Application.Interfaces.Modules.Cadastro;
    using Application.Interfaces.Modules.Cadastro.PessoaFisica.ProfissionalSistema;
    using Application.Interfaces.Modules.Cadastro.PessoaJuridica.EmpresaSistema;
    using Application.Interfaces.Modules.Fiscalizacao.DefesaRecurso;
    using Application.Interfaces.Modules.SistemaLegado.Art;
    using Application.ViewModel.Fiscalizacao.DefesaRecurso;
    using Application.ViewModel.Relatorios;
    using Architecture;
    using AutoMapper;
    using Commons.Util;
    using Commons.Util.ConstantTypes;
    using Commons.Util.PDF;
    using Domain.Architecture;
    using Domain.Logic.Entities.Cadastro.Arquivo;
    using Domain.Logic.Entities.Cadastro.PF.Profissional;
    using Domain.Logic.Entities.Cadastro.PJ.Empresa;
    using Domain.Logic.Entities.Fiscalizacao.DefesaRecurso;
    using System;
    using System.Collections.Generic;
    using System.IO;
    using System.Linq;
    using System.Web.Mvc;
    using static System.DateTime;

    public partial class DefesaRecursoController : BaseController
    {
        private readonly IDefesaRecursoApplication _defesaRecursoApp;
        private readonly IProtocoloApplication _protocoloApp;

        public DefesaRecursoController(IDefesaRecursoApplication defesaRecursoApp, IProtocoloApplication protocoloApp, IArtApplication artApp, IProfissionalSistemaApplication profissionalSistemaApp,
            IArtSistemaLegadoApplication artSistemaLegadoApp, IEmpresaSistemaApplication empresaSistemaApp)
        {
            _defesaRecursoApp = defesaRecursoApp;
            _protocoloApp = protocoloApp;
            _artApp = artApp;
            _profissionalSistemaApp = profissionalSistemaApp;
            _artSistemaLegadoApp = artSistemaLegadoApp;
            _empresaSistemaApp = empresaSistemaApp;
        }

        [AllowAnonymous]
        public ActionResult InformarNumero()
        {
            return View("~/Views/Fiscalizacao/DefesaRecurso/InformarNumero.cshtml", new InformarNumeroProtocoloDefesaRecursoViewModel { UsuarioLogado = UsuarioLogado });
        }

        [HttpPost, AllowAnonymous]
        public ActionResult InformarNumero(InformarNumeroProtocoloDefesaRecursoViewModel vm)
        {
            if (UsuarioEstaLogado) return RedirectToAction("Apresentar", new { id = vm.NumeroProtocolo.RemoveMascara(), vm.Numero, vm.CpfCnpj });

            return RedirectToAction("Apresentar", new { id = vm.NumeroProtocolo.RemoveMascara(), vm.Numero, vm.CpfCnpj });
        }

        [AllowAnonymous]
        public ActionResult Apresentar(string id, InformarNumeroProtocoloDefesaRecursoViewModel defesaRecursoViewModel)
        {
            _protocoloApp.ObterPorNumeroParaApresentarDefesaRecurso(id.RemoveMascara(), defesaRecursoViewModel?.CpfCnpj);
            if (!_protocoloApp.Entidade.EhValido)
            {
                EmiteMensagem(_protocoloApp.Entidade.ObterMensagens());
                return RedirectToAction("RedirecionarApresentarDefesa", new { id, defesaRecursoViewModel?.Numero, defesaRecursoViewModel?.CpfCnpj });
            }

            if (!_defesaRecursoApp.PodeApresentarDefesa(_protocoloApp.Entidade, defesaRecursoViewModel?.Numero))
            {
                EmiteMensagem(_protocoloApp.Entidade.ObterMensagens());
                return RedirectToAction("RedirecionarApresentarDefesa", new { id, defesaRecursoViewModel?.Numero, defesaRecursoViewModel?.CpfCnpj });
            }

            LimparDadosSessao();
            var vm = CarregarViewModel(new ApresentarDefesaRecursoViewModel { CpfCnpjNotificadoAutuado = defesaRecursoViewModel?.CpfCnpj }, id);
            return View("~/Views/Fiscalizacao/DefesaRecurso/Apresentar/Apresentar.cshtml", vm);
        }

        [HttpPost, ValidateInput(false), AllowAnonymous]
        public ActionResult Apresentar(ApresentarDefesaRecursoViewModel vm)
        {
            _protocoloApp.ObterPorNumeroParaApresentarDefesaRecurso(vm.NumeroProtocolo.RemoveMascara(), vm.CpfCnpjNotificadoAutuado);
            if (!_protocoloApp.Entidade.EhValido)
            {
                EmiteMensagem(_protocoloApp.Entidade.ObterMensagens());
                return RedirectToAction("RedirecionarApresentarDefesa", new { id = vm.NumeroProtocolo.RemoveMascara(), vm.Numero, vm.CpfCnpj });
            }

            if (!_defesaRecursoApp.PodeApresentarDefesa(_protocoloApp.Entidade, vm.Numero.RemoveMascara()))
            {
                EmiteMensagem(_protocoloApp.Entidade.ObterMensagens());
                return RedirectToAction("RedirecionarApresentarDefesa", new { id = vm.NumeroProtocolo.RemoveMascara(), vm.Numero, vm.CpfCnpj });
            }

            _defesaRecursoApp.Entidade = Mapper.Map<DefesaRecurso>(vm);
            _defesaRecursoApp.Entidade.ValorCaptchaSessao = ValorCaptcha;
            _defesaRecursoApp.Entidade.UsuarioLogado = UsuarioLogado;
            _defesaRecursoApp.Entidade.ArtsRrts = ArtsRrts.Select(x => new ArtRrtDefesaRecurso { Numero = x.Numero, TipoArtValorID = x.TipoArtValorID }).ToList();
            _defesaRecursoApp.Entidade.Anexos = Anexos;
            _defesaRecursoApp.ApresentarDefesaRecurso(_protocoloApp.Entidade, WebConfig.NomeDoBancoArquivoAtivo, Configuracao.EnderecoDaAplicacao, UsuarioLogado);
            EmiteMensagem(_defesaRecursoApp.Entidade.ObterMensagens());

            if (_defesaRecursoApp.Entidade.EhValido)
            {
                if(UsuarioEstaLogado) return RedirectToAction("RedirecionarApresentarDefesa", new {id = vm.NumeroProtocolo.RemoveMascara(), vm.Numero, vm.CpfCnpj});

                return RedirectToAction("InformarNumero");
            }

            vm = CarregarViewModel(vm, vm.NumeroProtocolo);
            return View("~/Views/Fiscalizacao/DefesaRecurso/Apresentar/Apresentar.cshtml", vm);
        }

        [AllowAnonymous]
        public ActionResult PesquisarProtocolo(InformarNumeroProtocoloDefesaRecursoViewModel vm)
        {
            if (UsuarioEstaLogado)
                _protocoloApp.ObterPorNumeroParaApresentarDefesaRecurso(vm.NumeroProtocolo, vm.CpfCnpj);
            else
                _protocoloApp.ObterPorNumeroParaApresentarDefesaRecurso(vm.NumeroProtocolo, vm.CpfCnpj, ValorCaptcha, vm.ValorCaptcha);

            EmiteMensagem(_protocoloApp.Entidade.ObterMensagens());
            return PartialView("~/Views/Fiscalizacao/DefesaRecurso/_ResultadoPesquisaProtocolo.cshtml", _protocoloApp.Entidade);
        }

        [HttpPost, AllowAnonymous]
        public ActionResult UploadAnexo()
        {
            Anexos = Anexos ?? new List<Anexo>();

            if (Request.Files?.Count > 0)
            {
                for (var i = 0; i < Request.Files.Count; i++)
                {
                    var arquivo = Request.Files[i];
                    if (arquivo == null || arquivo.ContentLength <= 0) continue;

                    using (var inputStream = arquivo.InputStream)
                    {
                        var memoryStream = inputStream as MemoryStream;
                        if (memoryStream == null)
                        {
                            memoryStream = new MemoryStream();
                            inputStream.CopyTo(memoryStream);
                        }
                        var nomes = arquivo.FileName.Split('\\');
                        Anexos.Add(new Anexo { AnexoID = (Anexos.LastOrDefault()?.AnexoID ?? 0) + 1, NomeArquivo = nomes.Last(), Arquivo = memoryStream.ToArray() });
                        AdicionarMensagem($"Anexo <strong>{nomes.Last()}</strong> adicionado com sucesso!", ETipoMensagem.SUCESSO);
                    }
                }
            }

            EmiteMensagem();
            return View("~/Views/Fiscalizacao/DefesaRecurso/Apresentar/_Anexos.cshtml", Anexos);
        }

        [HttpPost, AllowAnonymous]
        public ActionResult RemoverAnexo(int id)
        {
            var anexo = Anexos.FirstOrDefault(x => x.AnexoID == id);
            if (anexo == null) return View("~/Views/Fiscalizacao/DefesaRecurso/Apresentar/_Anexos.cshtml", Anexos);

            Anexos.Remove(anexo);
            AdicionarMensagem($"Anexo <strong>{anexo.NomeAnexo}</strong> removido com sucesso!", ETipoMensagem.SUCESSO);
            EmiteMensagem();
            return View("~/Views/Fiscalizacao/DefesaRecurso/Apresentar/_Anexos.cshtml", Anexos);
        }

        [AllowAnonymous]
        public ActionResult RedirecionarApresentarDefesa(string id, InformarNumeroProtocoloDefesaRecursoViewModel vm)
        {
            _protocoloApp.ObterPorNumeroParaApresentarDefesaRecurso(id, vm?.CpfCnpj);
            if (_protocoloApp.Entidade.Comunicados.Any())
            {
                var comunicado = _protocoloApp.Entidade.Comunicados.Last();
                return !UsuarioEstaLogado ?
                    RedirectToAction("VisualizarPorLink", "ComunicadoFiscalizacao", new { id = comunicado.Numero }) :
                    RedirectToAction(UsuarioLogado.EhFuncionarioDoCrea ? "Visualizar" : "VisualizarResponsavel", "ComunicadoFiscalizacao", new { id = comunicado.Numero });
            }

            if (!_protocoloApp.Entidade.AutosDeInfracao.Any()) return RedirectToAction("InformarNumero");

            var autoInfracao = _protocoloApp.Entidade.AutosDeInfracao.Last();


           // @Html.RawActionLink(texto, "Apresentar", "DefesaRecurso", new { id = Model.AutoInfracao.Protocolo.NumeroProtocolo, Model.AutoInfracao.Numero, Model.AutoInfracao.CpfCnpj }, new { @class = "btn btn-info btn-lg btn-block", title = "Apresentar Defesa", data_toggle = "tooltip", data_placement = "top" })

           if (!UsuarioEstaLogado && autoInfracao.PodeApresentarDefesa)
               return RedirectToAction("Apresentar",
                   new {id = autoInfracao.Protocolo.NumeroProtocolo, autoInfracao.Numero, autoInfracao.CpfCnpj}); 
                //return RedirectToAction("ConsultaDetalhadaAutoInfracao", "ConsultaPublica");
            //ConsultaDetalhadaAutoInfracao

            if (UsuarioEstaLogado && UsuarioLogado.EhFuncionarioDoCrea)
                return RedirectToAction("Visualizar", "AutoInfracao", new { id = autoInfracao.Numero });

            return UsuarioEstaLogado ? RedirectToAction("VisualizarAutuacao", "AutoInfracao", new { id = autoInfracao.Numero }) : RedirectToAction("InformarNumero");
        }

        [AllowAnonymous]
        public ActionResult Imprimir(int id)
        {
            return PartialView("_Imprimir", new ImpressaoViewModel(Configuracao.EnderecoDaAplicacao, Url.Action("ImprimirPdf", new { id })));
        }

        [AllowAnonymous]
        public ActionResult ImprimirPdf(int id)
        {
            _defesaRecursoApp.EntidadeRelatorio = new Relatorio { ID = id };
            var relatorio = _defesaRecursoApp.EmitirRelatorio();

            if (!_defesaRecursoApp.EntidadeRelatorio.EhValido) return AlertErro(_defesaRecursoApp.EntidadeRelatorio.ObterMensagens());

            AdicionarPDFNaSessao(File(GerarPdfParaImpressao(id, new EmitirRelatorio(relatorio)), "application/pdf"));
            return PdfDaSessao;
        }

        private byte[] GerarPdfParaImpressao(int defesaRecursoID, EmitirRelatorio relatorio)
        {
            try
            {
                var bytes = relatorio.ObtemRelatorioBinario();
                var anexos = _defesaRecursoApp.ObterAnexosPorDefesaRecurso(defesaRecursoID);
                if (!anexos.Any()) return bytes;

                var documentos = new List<DocumentoPdf> { new DocumentoPdf { Arquivo = bytes, TipoExtensaoDocumento = ETipoExtensaoDocumentoMergePdf.PDF, Data = Today } };
                anexos.ForEach(anexo => documentos.Add(new DocumentoPdf { Arquivo = anexo.Arquivo, TipoExtensaoDocumento = (ETipoExtensaoDocumentoMergePdf)anexo.ObterTipoExtensaoDocumento(), Data = Today }));
                var pdf =  PdfHelper.MergePdfs(documentos);

                return pdf ?? "Não foi possível gerar o relatório".TextoParaPdf();
            }
            catch (Exception)
            {
                return "Não foi possível gerar o relatório".TextoParaPdf();
            }
        }
        private ApresentarDefesaRecursoViewModel CarregarViewModel(ApresentarDefesaRecursoViewModel vm, string id)
        {
            _protocoloApp.ObterPorNumeroParaApresentarDefesaRecurso(id, vm?.CpfCnpjNotificadoAutuado);
            var novaViewModel = Mapper.Map<ApresentarDefesaRecursoViewModel>(_protocoloApp.Entidade);

            //Se for inválido a pessoa notificada é uma pj
            if (!novaViewModel.CpfCnpj.ValidarCPF())
            {
                novaViewModel.CpfCnpj = string.Empty;
                novaViewModel.Nome = string.Empty;
            }

            if (UsuarioEstaLogado)
            {
                novaViewModel.Nome = vm?.Nome ?? UsuarioLogado.Nome;
                novaViewModel.CpfCnpj = vm?.CpfCnpj ?? UsuarioLogado.CPF;
                novaViewModel.Email = vm?.Email ?? UsuarioLogado.Email;
            }

            if (vm != null)
            {
                novaViewModel.CpfCnpjNotificadoAutuado = vm.CpfCnpjNotificadoAutuado;
                novaViewModel.Justificativa = vm.Justificativa;
                novaViewModel.TipoRegistroValorID = vm.TipoRegistroValorID;
                novaViewModel.NumeroRegistro = vm.NumeroRegistro;
                novaViewModel.UFRegistroID = vm.UFRegistroID;

                novaViewModel.ProfissionalPessoaID = vm.ProfissionalPessoaID;
                if (novaViewModel.ProfissionalPessoaID.HasValue)
                {
                    _profissionalSistemaApp.Obter(novaViewModel.ProfissionalPessoaID.Value);
                    novaViewModel.Profissionais = new List<ProfissionalSistema> { _profissionalSistemaApp.Entidade };
                }

                novaViewModel.EmpresaPessoaID = vm.EmpresaPessoaID;
                if (novaViewModel.EmpresaPessoaID.HasValue)
                {
                    _empresaSistemaApp.Obter(novaViewModel.EmpresaPessoaID.Value);
                    novaViewModel.Empresas = new List<EmpresaSistema> { _empresaSistemaApp.Entidade };
                }
            }

            novaViewModel.Anexos = Anexos;
            novaViewModel.ArtsRrts = ArtsRrts;
            novaViewModel.UsuarioLogado = UsuarioLogado;
            return novaViewModel;
        }
        private void LimparDadosSessao()
        {
            Anexos = null;
            ArtsRrts = null;
        }
        private List<Anexo> Anexos
        {
            get
            {
                var lista = Session["AnexosApresentarDefesa"] as List<Anexo>;
                if (lista == null)
                {
                    lista = new List<Anexo>();
                    Session["AnexosApresentarDefesa"] = lista;
                }

                return lista;
            }
            set { Session["AnexosApresentarDefesa"] = value; }
        }
    }
}