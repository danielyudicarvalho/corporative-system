using System.Linq;
using System.Threading.Tasks;
using System.Web.Mvc;
using MVC.Architecture;

namespace MVC.Controllers.Fiscalizacao.Comunicado
{
    public partial class ComunicadoFiscalizacaoController
    {
        [PermissaoAcesso("RegularizacaoAutomatica", controller)]
        public ActionResult RegularizacaoAutomatica()
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            return View("~/Views/Fiscalizacao/Comunicado/Regulariza/Automatica.cshtml");
        }

        [PermissaoAcesso("RegularizacaoAutomatica", controller)]
        public async Task<ActionResult> GeraRegularizacaoAutomatica()
        {
            regularizaComunicadoBusiness.UsuarioLogado = UsuarioLogado;
            regularizaComunicadoBusiness.EnviarEmailNotificador = EnviarEmailNotificador;

            await Task.Run(() => regularizaComunicadoBusiness.Regularizar(Configuracao.EnderecoDaAplicacao));

            var msg = string.Join(" ", regularizaComunicadoBusiness.ObterMensagens().Select(x => x.Texto));

            return Json(msg, JsonRequestBehavior.AllowGet);
        }

    }
}