namespace MVC.Controllers.Fiscalizacao.Comunicado
{
    using Application.ViewModel.Fiscalizacao.Comunicado;
    using Architecture;
    using AutoMapper;
    using Commons.Util;
    using Domain.Logic.ConstantTypes.Fiscalizacao;
    using Domain.Logic.Entities.Cadastro.Arquivo;
    using Domain.Logic.Entities.Fiscalizacao.Comunicado;
    using System.Collections.Generic;
    using System.IO;
    using System.Linq;
    using System.Web;
    using System.Web.Mvc;

    public partial class ComunicadoFiscalizacaoController
    {
        [PermissaoAcesso("AnalisarDefesa", controller)]
        public ActionResult AnalisarDefesa(string id, int defesaRecursoComunicadoFiscalizacaoID)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("AcessoNegado", "Autenticacao");

            defesaComunicadoFiscalizacaoApp.ObterPorID(defesaRecursoComunicadoFiscalizacaoID);
            if (!defesaComunicadoFiscalizacaoApp.Entidade.EhValido)
            {
                AdicionarMensagens(defesaComunicadoFiscalizacaoApp.Entidade.ObterMensagens());
                EmiteMensagem();
                return RedirectToAction("Visualizar", new { id });
            }

            if (!defesaComunicadoFiscalizacaoApp.PodeAnalisarDefesa(defesaComunicadoFiscalizacaoApp.Entidade))
            {
                AdicionarMensagens(defesaComunicadoFiscalizacaoApp.Entidade.ObterMensagens());
                EmiteMensagem();
                return RedirectToAction("Visualizar", new { id });
            }

            RemoverAnexosDaSessao();
            AnalisarDefesaComunicadoFiscalizacaoViewModel vm = new AnalisarDefesaComunicadoFiscalizacaoViewModel
            {
                DefesaComunicadoFiscalizacaoID = defesaRecursoComunicadoFiscalizacaoID,
                NumeroComunicado = id,
                DefesaComunicadoFiscalizacao = defesaComunicadoFiscalizacaoApp.Entidade,
                Motivos = motivoFiscalizacaoBusiness.ObterAtivos(ETipoMotivoFiscalizacao.Comunicado________Análise_Defesa_Indeferimento)
            };

            return View("~/Views/Fiscalizacao/Comunicado/AnalisarDefesa/AnalisarDefesa.cshtml", vm);
        }

        [HttpPost, ValidateInput(false), PermissaoAcesso("AnalisarDefesa", controller)]
        public ActionResult AnalisarDefesa(AnalisarDefesaComunicadoFiscalizacaoViewModel vm)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("AcessoNegado", "Autenticacao");

            defesaComunicadoFiscalizacaoApp.ObterPorID(vm.DefesaComunicadoFiscalizacaoID);
            if (!defesaComunicadoFiscalizacaoApp.Entidade.EhValido)
            {
                AdicionarMensagens(defesaComunicadoFiscalizacaoApp.Entidade.ObterMensagens());
                EmiteMensagem();
                return RedirectToAction("Visualizar", new { id = vm.NumeroComunicado });
            }

            if (!defesaComunicadoFiscalizacaoApp.PodeAnalisarDefesa(defesaComunicadoFiscalizacaoApp.Entidade))
            {
                AdicionarMensagens(defesaComunicadoFiscalizacaoApp.Entidade.ObterMensagens());
                EmiteMensagem();
                return RedirectToAction("Visualizar", new { id = vm.NumeroComunicado });
            }

            //defesaComunicadoFiscalizacaoBusiness.EnviarEmailNotificador = EnviarEmailNotificador;
            var analisarDefesa = Mapper.Map<AnalisarDefesaComunicadoFiscalizacao>(vm);
            analisarDefesa.UsuarioLogado = UsuarioLogado;
            analisarDefesa.DefesaComunicadoFiscalizacao = defesaComunicadoFiscalizacaoApp.Entidade;
            analisarDefesa.Anexos = Anexos;
            defesaComunicadoFiscalizacaoApp.AnalisarDefesa(analisarDefesa, Configuracao.EnderecoDaAplicacao, WebConfig.NomeDoBancoArquivoAtivo, UsuarioLogado);
            AdicionarMensagens(analisarDefesa.ObterMensagens());
            EmiteMensagem();

            if (analisarDefesa.EhValido)
            {
                RemoverAnexosDaSessao();
                return RedirectToAction("Visualizar", new { id = vm.NumeroComunicado });
            }

            vm.DefesaComunicadoFiscalizacao = defesaComunicadoFiscalizacaoApp.Entidade;
            vm.Motivos = motivoFiscalizacaoBusiness.ObterAtivos(ETipoMotivoFiscalizacao.Comunicado________Análise_Defesa_Indeferimento);
            vm.Anexos = Anexos;
            return View("~/Views/Fiscalizacao/Comunicado/AnalisarDefesa/AnalisarDefesa.cshtml", vm);
        }

        [HttpPost, AllowAnonymous]
        public ActionResult UploadAnexoAnalisarDefesa()
        {
            if (Request.Files?.Count > 0)
            {
                for (int i = 0; i < Request.Files.Count; i++)
                {
                    HttpPostedFileBase arquivo = Request.Files[i];
                    if (arquivo != null && arquivo.ContentLength > 0)
                    {
                        using (Stream inputStream = arquivo.InputStream)
                        {
                            MemoryStream memoryStream = inputStream as MemoryStream;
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
            }

            EmiteMensagem();
            return View("~/Views/Fiscalizacao/Comunicado/AnalisarDefesa/_Anexos.cshtml", Anexos);
        }

        [HttpPost, AllowAnonymous]
        public ActionResult RemoverAnexoAnalisarDefesa(int id)
        {
            Anexo anexo = Anexos.FirstOrDefault(x => x.AnexoID == id);
            if (anexo != null)
            {
                Anexos.Remove(anexo);
                AdicionarMensagem($"Anexo <strong>{anexo.NomeAnexo}</strong> removido com sucesso!", ETipoMensagem.SUCESSO);
                EmiteMensagem();
            }

            return View("~/Views/Fiscalizacao/Comunicado/AnalisarDefesa/_Anexos.cshtml", Anexos);
        }

        [HttpPost, AllowAnonymous]
        public void RemoverAnexosAnalisarDefesa()
        {
            RemoverAnexosDaSessao();
        }

        private List<Anexo> Anexos
        {
            get
            {
                var lista = Session["AnexosAnalisarDefesa"] as List<Anexo>;
                if (lista == null)
                {
                    lista = new List<Anexo>();
                    Session["AnexosAnalisarDefesa"] = lista;
                }

                return lista;
            }
            set { Session["AnexosAnalisarDefesa"] = value; }
        }
        private void RemoverAnexosDaSessao()
        {
            Anexos = null;
        }
    }
}
