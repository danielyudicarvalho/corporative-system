namespace MVC.Controllers.Fiscalizacao.FichaVisita
{    
    using Application.ViewModel.Fiscalizacao.FichaVisita.Analise;
    using Application.ViewModel.Fiscalizacao.FichaVisita;
    using Architecture;
    using Commons.Util;
    using System.Linq;
    using System.Web.Mvc;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.Fiscalizacao;
    public partial class FichaVisitaController
    {
        [PermissaoAcesso("AnalisarConclusao", _controller)]
        public ActionResult CarregarMotivosAnalisaSituacao()
        {

            return PartialView("~/Views/Fiscalizacao/FichaVisita/Visualizar/_JustificativaAnalisarConclusao.cshtml", new AnalisarConclusaoFichaVisitaViewModel { Motivos = _motivoFiscalizacaoApp.ObterSelectListItemsAtivosPorTipo(ETipoMotivoFiscalizacao.Ficha_de_Visita________Aguardando_Correção).ToList() });

        }



        [HttpPost, PermissaoAcesso("AnalisarConclusao", _controller)]
        public ActionResult AnalisarConclusao(AnalisarConclusaoFichaVisitaViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            viewModel = _fichaVisitaApp.AnalisarConclusao(viewModel, UsuarioLogado);
            if (!viewModel.EhValido)                     
                return AlertErro(viewModel.ObterMensagens());            

            EmiteMensagem(viewModel.ObterMensagens());
            return PartialView("~/Views/Fiscalizacao/FichaVisita/Visualizar/_Visualizar.cshtml", ConfigurarViewModelParaVisualizacao(new FichaVisitaViewModel { FichaVisita = _business.Entidade?? _business.Obter(viewModel.FichaVisitaID) }));
        }       
    }
}