namespace MVC.Controllers.Processo.Administrativo
{
    using Application.ViewModel.Cadastro.Pessoa;
    using Application.ViewModel.Processo.Administrativo.NovoAlterar;
    using Architecture;
    using Commons.Util;
    using Domain.Logic.Entities;
    using System.Collections.Generic;
    using System.Linq;
    using System.Web.Mvc;

    public partial class ProcessoAdministrativoController
    {
        [HttpPost, PermissaoAcesso("Inserir", controller)]
        public ActionResult InserirInteressado(NovoProcessoAdmInteressadoViewModel viewModel, List<NovoProcessoAdmInteressadoViewModel> interessados)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            interessados = interessados ?? new List<NovoProcessoAdmInteressadoViewModel>();
            interessados.ForEach(interessado =>
            {
                interessado.EstadoValido();
                if (!interessado.EhValido)
                {
                    viewModel.EhValido = false;
                    viewModel.AdicionarMensagens(interessado.ObterMensagens());
                }
            });

            viewModel.EstadoValido();
            if (!viewModel.EhValido) return AlertErro(viewModel.ObterMensagens());

            viewModel.VerificaSeInteressadoJaFoiInformado(interessados);
            if (!viewModel.EhValido) return AlertErro(viewModel.ObterMensagens());

            interessados.Add(viewModel);
            AdicionarMensagem("Interessado inserido com sucesso!", ETipoMensagem.SUCESSO);
            EmiteMensagem();
            return PartialView("~/Views/Processo/Administrativo/AlterarOuNovo/_Interessados.cshtml", interessados);
        }

        [HttpPost, PermissaoAcesso("Inserir", controller)]
        public ActionResult ExcluirInteressado(string cpfCnpj, List<NovoProcessoAdmInteressadoViewModel> interessados)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            if (!string.IsNullOrWhiteSpace(cpfCnpj))
            {
                interessados = interessados ?? new List<NovoProcessoAdmInteressadoViewModel>();
                var interessado = interessados.FirstOrDefault(x => x.CpfCnpj == cpfCnpj.RemoveMascara());
                if (interessado != null)
                {
                    interessados.Remove(interessado);
                    AdicionarMensagem($"O interessado <strong>{interessado.CpfCnpj.FormatarIeCpfCnpj()} - {interessado.Nome}</strong> foi removido com sucesso!", ETipoMensagem.SUCESSO);
                    EmiteMensagem();
                }
            }

            return PartialView("~/Views/Processo/Administrativo/AlterarOuNovo/_Interessados.cshtml", interessados);
        }

        [PermissaoAcesso("AlterarInserirPesquisa", controller)]
        public JsonResult PesquisarInteressadoPorNome(string nome)
        {
            var pessoas = _pessoaApp.ObterPessoasPorNome(nome).ToList();
            var interessadosProcesso = _processoAdmInteressadoApp.ObterInteressadosPorNome(nome);

            pessoas = JuntarInteressados(pessoas, interessadosProcesso.ToList());

            return Json(pessoas, JsonRequestBehavior.AllowGet);
        }

        [PermissaoAcesso("AlterarInserirPesquisa", controller)]
        public JsonResult PesquisarInteressadoPorEmail(string email)
        {
            var pessoas = _pessoaApp.ObterPessoasPorEmail(email).ToList();
            var interessadosProcesso = _processoAdmInteressadoApp.ObterInteressadosPorEmail(email);

            pessoas = JuntarInteressados(pessoas, interessadosProcesso.ToList());

            return Json(pessoas, JsonRequestBehavior.AllowGet);
        }

        [PermissaoAcesso("AlterarInserirPesquisa", controller)]
        public JsonResult PesquisarInteressadoPorCpfCnpj(string cpfCnpj)
        {
            var pessoa = new PessoaViewModel { CpfCnpj = cpfCnpj };
            pessoa.ValidarCpfCnpj();

            if (pessoa.EhValido)
            {
                var pessoaBD = _pessoaApp.ObterPorCpfCnpj(cpfCnpj) ?? _processoAdmInteressadoApp.ObterInteressadoPorCpfCnpj(cpfCnpj);
                if (pessoaBD != null)
                    pessoa = pessoaBD;
            }

            return Json(new { pessoa.EhValido, pessoa.CpfCnpj, pessoa.Nome, pessoa.Email, pessoa.PessoaID, Mensagem = pessoa.ObterMensagensPorExtenso() }, JsonRequestBehavior.AllowGet);
        }

        [PermissaoAcesso("AlterarInserirPesquisa", controller)]
        public JsonResult ObterServicosAreaInteressada(int areaID)
        {
            return Json(_servicoApp.ObterServicosAtivosDeProcessoAdministrativoPorAreaSelect2(areaID, UsuarioLogado), JsonRequestBehavior.AllowGet);
        }

        [PermissaoAcesso("AlterarInserirPesquisa", controller)]
        public JsonResult Select2QueryAreaInteressada(Select2Query param)
        {
            return Json(_areaApp.ObterAreasAtivasSelect2Query(param, UsuarioLogado?.UsuarioID ?? 0), JsonRequestBehavior.AllowGet);
        }

        private List<PessoaViewModel> JuntarInteressados(List<PessoaViewModel> interessadosPessoa, List<PessoaViewModel> interessadosProcesso)
        {
            var interessados = interessadosPessoa;
            interessados.AddRange(interessadosProcesso.Where(i => interessados.All(x => x.CpfCnpj != i.CpfCnpj)));

            return interessados.OrderBy(x => x.Nome).ToList();
        }
    }
}