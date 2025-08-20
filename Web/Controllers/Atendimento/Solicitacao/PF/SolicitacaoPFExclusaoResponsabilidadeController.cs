namespace MVC.Controllers.Atendimento.Solicitacao.PF
{
    using Application.ViewModel.Art;
    using Application.ViewModel.Atendimento.Solicitacao.PF;
    using Architecture;
    using AutoMapper;
    using Commons.Util;
    using Domain.Logic.ConstantTypes.Administracao;
    using Domain.Logic.ConstantTypes.Art;
    using Domain.Logic.Entities.Atendimento;
    using Domain.Logic.Entities.Cadastro.Arquivo;
    using Domain.Logic.Entities.Cadastro.PF;
    using System.IO;
    using System.Linq;
    using System.Web.Mvc;

    public partial class SolicitacaoPFController
    {
        [PermissaoAcesso("Inserir", controller)]
        public ActionResult ExclusaoResponsabilidadeTecnica(int id)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            business.UsuarioLogado = UsuarioLogado;
            business.ObterSolicitacaoPendente(id);
            if (business.EhValido) return View("~/Views/Atendimento/Solicitacao/PF/ExclusaoResponsabilidadeTecnica/ExclusaoResponsabilidadeTecnica.cshtml", Mapper.Map<ExclusaoResponsabilidadeTecnicaPFViewModel>(business.Entidade));

            EmiteMensagem(business.ObterMensagens());
            return RedirectToAction("Index");
        }

        [HttpPost, PermissaoAcesso("Inserir", controller)]
        public ActionResult ExclusaoResponsabilidadeTecnica(ExclusaoResponsabilidadeTecnicaPFViewModel vm)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            vm = business.ExclusaoResponsabilidadeTecnica(vm, UsuarioLogado);
            EmiteMensagem(vm.ObterMensagens());
            if (vm.EhValido) return RedirectToAction("AnexoExclusaoResponsabilidadeTecnica", new { id = vm.SolicitacaoID });

            business.Obter(vm.SolicitacaoID);
            var viewModel = Mapper.Map<ExclusaoResponsabilidadeTecnicaPFViewModel>(business.Entidade);
            viewModel.ResponsabilidadeTecnicasExclusao = vm.ResponsabilidadeTecnicasExclusao;
            return View("~/Views/Atendimento/Solicitacao/PF/ExclusaoResponsabilidadeTecnica/ExclusaoResponsabilidadeTecnica.cshtml", viewModel);
        }

        [PermissaoAcesso("Inserir", controller)]
        public ActionResult AnexoExclusaoResponsabilidadeTecnica(int id)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            business.UsuarioLogado = UsuarioLogado;
            business.ObterSolicitacaoPendente(id);
            if (!business.EhValido)
            {
                EmiteMensagem(business.ObterMensagens());
                return RedirectToAction("Index");
            }

            var vm = Mapper.Map<AnexoSolicitacaoViewModel>((PessoaFisica)business.Entidade.Pessoa);
            vm.Solicitacao = business.Entidade;
            CarregarAnexos(vm.Solicitacao);
            return View("~/Views/Atendimento/Solicitacao/PF/ExclusaoResponsabilidadeTecnica/Anexo.cshtml", vm);
        }

        [PermissaoAcesso("Inserir", controller)]
        public virtual JsonResult UploadAnexoExclusaoResponsabilidadeTecnica(int id, string tipoAnexo)
        {
            var idnovo = 0;
            if (Request.Files?.Count == 0) return Json(new { status = "Erro", error = "Nenhum arquivo informado!" }, JsonRequestBehavior.AllowGet);

            var arquivo = Request.Files[0];
            if (!string.IsNullOrWhiteSpace(tipoAnexo) && arquivo != null && arquivo.ContentLength > 0)
            {
                var argumentos = tipoAnexo.Split('-');
                tipoAnexo = argumentos[1];

                using (var inputStream = arquivo.InputStream)
                {
                    var memoryStream = inputStream as MemoryStream;
                    if (memoryStream == null)
                    {
                        memoryStream = new MemoryStream();
                        inputStream.CopyTo(memoryStream);
                    }

                    var nomes = arquivo.FileName.Split('\\');
                    var item = new SolicitacaoItem
                    {
                        SolicitacaoID = id,
                        TipoAnexoValorID = (ETipoAnexoServico)Funcoes.InterpretarNomeEnum(typeof(ETipoAnexoServico), tipoAnexo, false),
                        SolicitacaoPFExclusaoResponsabilidadeID = int.Parse(argumentos[2]),
                        Anexo = new Anexo { NomeArquivo = nomes.Last(), Arquivo = memoryStream.ToArray() }
                    };

                    business.UsuarioLogado = UsuarioLogado;
                    business.AdicionarItem(item, WebConfig.NomeDoBancoArquivoAtivo);
                    idnovo = item.SolicitacaoItemID;
                }

                if (!business.EhValido) return Json(new { status = "Erro", error = string.Join("<br/>", business.ObterMensagens().Select(x => x.Texto)) }, JsonRequestBehavior.AllowGet);
            }

            return Json(new { id = idnovo, status = "OK" }, JsonRequestBehavior.AllowGet);
        }

        [PermissaoAcesso("Inserir", controller)]
        public virtual JsonResult RemoverAnexoExclusaoResponsabilidadeTecnica(int id, string tipoAnexo)
        {
            if (!string.IsNullOrWhiteSpace(tipoAnexo))
            {
                var argumentos = tipoAnexo.Split('-');
                tipoAnexo = argumentos[1];

                var item = new SolicitacaoItem
                {
                    SolicitacaoItemID = id,
                    TipoAnexoValorID = (ETipoAnexoServico)Funcoes.InterpretarNomeEnum(typeof(ETipoAnexoServico), tipoAnexo, false),
                    SolicitacaoPFExclusaoResponsabilidadeID = int.Parse(argumentos[2])
                };
                business.UsuarioLogado = UsuarioLogado;
                business.CancelarItem(item);

                if (!business.EhValido) return Json(new { status = "Erro", error = string.Join("<br/>", business.ObterMensagens().Select(x => x.Texto)) }, JsonRequestBehavior.AllowGet);
            }

            return Json(new { status = "OK" }, JsonRequestBehavior.AllowGet);
        }

        [PermissaoAcesso("Inserir", controller)]
        public ActionResult PesquisarArtsAtivasExclusaoResponsabilidadeTecnica(int id, PesquisaArtViewModel vm)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            business.Obter(id);
            vm.CpfProfissional = business.Entidade?.Pessoa?.CpfCnpj;
            vm.TipoArtValorID = ETipoArt.CARGO__FUNÇÃO;
            vm = consultaArtSolicitacaoApp.ObterArtsAtivasComSistemaLegadoParaEfetuarSolicitacao(vm, UsuarioLogado);
            EmiteMensagem(vm.ObterMensagens());
            return PartialView("~/Views/Atendimento/Solicitacao/PF/ExclusaoResponsabilidadeTecnica/_ResultadoPesquisaArt.cshtml", vm);
        }
    }
}