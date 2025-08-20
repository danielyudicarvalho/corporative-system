namespace MVC.Controllers.Reuniao.Convocacao
{
    using Application.ViewModel.Cadastro.Pessoa;
    using Application.ViewModel.Reuniao.Convocacao;
    using Architecture;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.Administracao;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Web.Mvc;

    public partial class ReuniaoConvocacaoController
    {
        [PermissaoAcesso("GerarConvocacao", _controller)]
        public ActionResult GerarConvocacao(int id)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var viewModel = _convocacaoApp.ObterPautaParaGerarConvocacao(id, WebConfig.EnderecoDaAplicacao);

            if (viewModel.EhValido) return View("~/Views/Reuniao/Convocacao/GerarOuAlterar/Gerar.cshtml", ConfigurarViewModelGerarOuAlterarConvocacao(viewModel));

            EmiteMensagem(viewModel.ObterMensagens());
            return RedirectToAction("Visualizar", "ReuniaoPauta", new { id });
        }

        [HttpPost, PermissaoAcesso("GerarConvocacao", _controller)]
        public ActionResult GerarConvocacao(GerarOuAlterarConvocacaoViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            viewModel.ConvocadosAdicionados = ConvocadosAdicionados;
            viewModel = _convocacaoApp.Gerar(viewModel, UsuarioLogado);
            EmiteMensagem(viewModel.ObterMensagens());

            if (!viewModel.EhValido) return View("~/Views/Reuniao/Convocacao/GerarOuAlterar/Gerar.cshtml", ConfigurarViewModelGerarOuAlterarConvocacao(viewModel));

            ConvocadosAdicionados = null;
            return RedirectToAction("Visualizar", "ReuniaoPauta", new { id = viewModel.ReuniaoPautaID });
        }

        [PermissaoAcesso("AlterarConvocacao", _controller)]
        public ActionResult AlterarConvocacao(int id)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var viewModel = _convocacaoApp.ObterParaAlterar(id);

            if (viewModel.EhValido) return View("~/Views/Reuniao/Convocacao/GerarOuAlterar/Alterar.cshtml", ConfigurarViewModelGerarOuAlterarConvocacao(viewModel));

            EmiteMensagem(viewModel.ObterMensagens());
            return RedirectToAction("Visualizar", "ReuniaoPauta", new { id });
        }

        [HttpPost, PermissaoAcesso("AlterarConvocacao", _controller)]
        public ActionResult AlterarConvocacao(GerarOuAlterarConvocacaoViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            viewModel.ConvocadosAdicionados = ConvocadosAdicionados;
            viewModel = _convocacaoApp.Alterar(viewModel, UsuarioLogado);
            EmiteMensagem(viewModel.ObterMensagens());

            if (!viewModel.EhValido) return View("~/Views/Reuniao/Convocacao/GerarOuAlterar/Alterar.cshtml", ConfigurarViewModelGerarOuAlterarConvocacao(viewModel));

            ConvocadosAdicionados = null;
            return RedirectToAction("Visualizar", "ReuniaoPauta", new { id = viewModel.ReuniaoPautaID });
        }

        [HttpPost, Authorize]
        public ActionResult AdicionarConvocado(AdicionarConvocadoViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var convocacaoViewModel = new GerarOuAlterarConvocacaoViewModel { ConvocadosAdicionados = ConvocadosAdicionados };
            convocacaoViewModel.AdicionarConvocado(viewModel);

            if (!convocacaoViewModel.EhValido) return AlertErro(convocacaoViewModel.ObterMensagens());

            ConvocadosAdicionados = convocacaoViewModel.ConvocadosAdicionados;
            EmiteMensagem(convocacaoViewModel.ObterMensagens());
            return PartialView("~/Views/Reuniao/Convocacao/GerarOuAlterar/_ConvocadosAdicionados.cshtml", convocacaoViewModel);
        }

        [HttpPost, Authorize]
        public ActionResult RemoverConvocado(Guid codigo)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var convocacaoViewModel = new GerarOuAlterarConvocacaoViewModel { ConvocadosAdicionados = ConvocadosAdicionados };
            convocacaoViewModel.RemoverConvocado(codigo);
            EmiteMensagem(convocacaoViewModel.ObterMensagens());
            ConvocadosAdicionados = convocacaoViewModel.ConvocadosAdicionados;
            return PartialView("~/Views/Reuniao/Convocacao/GerarOuAlterar/_ConvocadosAdicionados.cshtml", convocacaoViewModel);
        }

        [Authorize]
        public JsonResult PesquisarConvocadosPorNome(string nome)
        {
            if (!UsuarioEstaLogado) return Json(Enumerable.Empty<PessoaFisicaViewModel>(), JsonRequestBehavior.AllowGet);

            return Json(UnificarConvocadosNome(_pessoaFisicaApp.ObterPessoasPorNome(nome).ToList(), _convocadoApp.ObterConvocadosPorNome(nome)).Select(x => new { x.PessoaID, x.Nome, x.Email }), JsonRequestBehavior.AllowGet);
        }

        [Authorize]
        public JsonResult PesquisarConvocadosPorEmail(string email)
        {
            if (!UsuarioEstaLogado) return Json(Enumerable.Empty<PessoaViewModel>(), JsonRequestBehavior.AllowGet);

            return Json(UnificarConvocadosPorEmail(_pessoaFisicaApp.ObterPessoasPorEmail(email).ToList(), _convocadoApp.ObterConvocadosPorEmail(email)).Select(x => new { x.PessoaID, x.Nome, x.Email }), JsonRequestBehavior.AllowGet);
        }

        private List<PessoaFisicaViewModel> UnificarConvocadosNome(List<PessoaFisicaViewModel> pessoas, List<PessoaFisicaViewModel> convocados)
        {
            pessoas.AddRange(convocados.Where(i => pessoas.All(x => x.PessoaID != i.PessoaID && x.Nome != i.Nome)));
            return pessoas.OrderBy(x => x.Nome).ToList();
        }
        private List<PessoaFisicaViewModel> UnificarConvocadosPorEmail(List<PessoaFisicaViewModel> pessoas, List<PessoaFisicaViewModel> convocados)
        {
            pessoas.AddRange(convocados.Where(i => pessoas.All(x => x.PessoaID != i.PessoaID && x.Email != i.Email)));
            return pessoas.OrderBy(x => x.Email).ToList();
        }
        private GerarOuAlterarConvocacaoViewModel ConfigurarViewModelGerarOuAlterarConvocacao(GerarOuAlterarConvocacaoViewModel viewModel)
        {
            if (new[] { EFinalidadeReuniao.Plenária, EFinalidadeReuniao.Diretoria }.Contains(viewModel.Agenda.FinalidadeValorID) && viewModel.Presidente != null)
                viewModel.Presidente.IntegranteEstaEmDiaComAnuidade = _validaAnuidadeProfissionalApp.Validar(viewModel.Presidente.PessoaID).EhValido;

            if (new[] { EFinalidadeReuniao.Plenária, EFinalidadeReuniao.Câmara_especializada }.Contains(viewModel.Agenda.FinalidadeValorID))
            {
                var conselheiros = new List<AdicionarConvocadoConselheiroViewModel>(viewModel.Conselheiros);
                viewModel.Conselheiros = _conselheiroProfissionalSistemaApp.ObterConselheirosParaConvocacao(viewModel.Agenda.FinalidadeValorID == EFinalidadeReuniao.Plenária ? (int)EAreaInstancia.Plenário : viewModel.AreaID);

                foreach (var conselheiro in viewModel.Conselheiros)
                {
                    var conselheiroTela = conselheiros.FirstOrDefault(c => c.ProfissionalSistemaConselheiroID == conselheiro.ProfissionalSistemaConselheiroID || c.ProfissionalSistemaConselheiroSuplenteID == conselheiro.ProfissionalSistemaConselheiroSuplenteID);
                    if (conselheiroTela != null)
                    {
                        conselheiro.ConselheiroSelecionado = conselheiroTela.ConselheiroSelecionado;
                        conselheiro.ConselheiroSuplenteSelecionado = conselheiroTela.ConselheiroSuplenteSelecionado;
                    }

                    conselheiro.ConselheiroEstaEmDiaComAnuidade = _validaAnuidadeProfissionalApp.Validar(conselheiro.ConselheiroProfissionalSistemaID).EhValido;

                    if (!conselheiro.ConselheiroSuplenteProfissionalSistemaID.HasValue) continue;

                    conselheiro.ConselheiroSuplenteEstaEmDiaComAnuidade = _validaAnuidadeProfissionalApp.Validar(conselheiro.ConselheiroSuplenteProfissionalSistemaID.Value).EhValido;
                }
            }

            if (new[] { EFinalidadeReuniao.Diretoria, EFinalidadeReuniao.Comissão }.Contains(viewModel.Agenda.FinalidadeValorID))
            {
                var integrantes = new List<AdicionarConvocadoIntegranteViewModel>(viewModel.Integrantes);
                viewModel.Integrantes = _estruturaBasicaApp.ObterPessoasAreasParaConvocacao(viewModel.Agenda.FinalidadeValorID == EFinalidadeReuniao.Diretoria ? (int)EArea.DIRETORIA : viewModel.AreaID);
                viewModel.Integrantes.ForEach(pessoaArea => pessoaArea.Selecionado = integrantes.Any(pa => pa.PessoaID == pessoaArea.PessoaID && pa.Selecionado));
            }

            ConvocadosAdicionados = viewModel.ConvocadosAdicionados;
            viewModel.ConvocadosAdicionados = ConvocadosAdicionados;
            return viewModel;
        }
        private List<AdicionarConvocadoViewModel> ConvocadosAdicionados
        {
            get
            {
                var lista = Session["ConvocadosAdicionados"] as List<AdicionarConvocadoViewModel>;
                if (lista == null)
                {
                    lista = new List<AdicionarConvocadoViewModel>();
                    Session["ConvocadosAdicionados"] = lista;
                }

                return lista;
            }
            set { Session["ConvocadosAdicionados"] = value; }


            //get
            //{
            //    if (!(Session["ConvocadosAdicionados"] is List<AdicionarConvocadoViewModel> lista))
            //    {
            //        lista = new List<AdicionarConvocadoViewModel>();
            //        Session["ConvocadosAdicionados"] = lista;
            //    }

            //    return lista;
            //}
            //set { Session["ConvocadosAdicionados"] = value; }
        }
    }
}