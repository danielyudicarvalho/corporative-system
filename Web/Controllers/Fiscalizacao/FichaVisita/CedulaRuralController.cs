namespace MVC.Controllers.Fiscalizacao.FichaVisita
{
    using System.Linq;
    using System.Web.Mvc;
    using global::AutoMapper;
    using Architecture;
    using Domain.Logic.Entities.Fiscalizacao.FichaVisita;
    using System.Collections.Generic;
    using Business.Logic.Fiscalizacao;
    using Business.Logic.Fiscalizacao.FichaVisita;
    using Business.Logic.Receiturario;
    using Domain.Logic.Entities;
    using Domain.Logic.ConstantTypes.Fiscalizacao;
    using Application.ViewModel.Fiscalizacao.FichaVisita;
    public partial class FichaVisitaController
    {
        private readonly FichaVisitaCedulaRuralItemBusiness fichaVisitaCedulaRuralItemBusiness;
        private readonly CulturaBusiness culturaBusiness;
        private readonly TipoServicoFinalidadeBusiness tipoServicoFinalidadeBusiness;

        [HttpPost, PermissaoAcesso("Inserir", _controller)]
        public ActionResult SalvarCedulaRuralItem(FichaVisitaCedulaRuralItemViewModel itemCedulaRural)
        {
            fichaVisitaCedulaRuralItemBusiness.UsuarioLogado = UsuarioLogado;

            if (itemCedulaRural.TiposServicoFinalidadeID != null && itemCedulaRural.TiposServicoFinalidadeID.Any() && itemCedulaRural.TiposServicoFinalidadeID[0] == null)
                itemCedulaRural.TiposServicoFinalidadeID = null;

            if (itemCedulaRural.TiposServicoFinalidadeID != null)
                fichaVisitaCedulaRuralItemBusiness.AdicionarCedulaRuralItemBovinoCultura(itemCedulaRural.TiposServicoFinalidadeID.Select(x => new FichaVisitaCedulaRuralItem { TipoServicoFinalidadeID = x, TipoFinalidadeID = (int)itemCedulaRural.TipoFinalidadeID, FichaVisitaID = itemCedulaRural.FichaVisitaID }).ToList());
            else
            {
                fichaVisitaCedulaRuralItemBusiness.Entidade = Mapper.Map<FichaVisitaCedulaRuralItem>(itemCedulaRural);
                fichaVisitaCedulaRuralItemBusiness.AdicionarCedulaRuralItem();
            }

            if (!fichaVisitaCedulaRuralItemBusiness.EhValido)
                return AlertErro(fichaVisitaCedulaRuralItemBusiness.ObterMensagens());

            EmiteMensagem(fichaVisitaCedulaRuralItemBusiness.ObterMensagens());
            return View("~/Views/Fiscalizacao/FichaVisita/DadosObraServico/_ItensCedulaRural.cshtml", _business.Obter(itemCedulaRural.FichaVisitaID).ItensCedulaRural.Select(Mapper.Map<FichaVisitaCedulaRuralItemViewModel>).ToList());
        }

        [PermissaoAcesso("Inserir", _controller)]
        public ActionResult RemoverCedulaRuralItem(int id, int fichaVisitaCedulaRuralItemID)
        {
            fichaVisitaCedulaRuralItemBusiness.UsuarioLogado = UsuarioLogado;
            fichaVisitaCedulaRuralItemBusiness.Entidade = new FichaVisitaCedulaRuralItem { FichaVisitaID = id, FichaVisitaCedulaRuralItemID = fichaVisitaCedulaRuralItemID };
            fichaVisitaCedulaRuralItemBusiness.Remover();

            if (!fichaVisitaCedulaRuralItemBusiness.EhValido)
                return AlertErro(fichaVisitaCedulaRuralItemBusiness.ObterMensagens());

            EmiteMensagem(fichaVisitaCedulaRuralItemBusiness.ObterMensagens());
            return View("~/Views/Fiscalizacao/FichaVisita/DadosObraServico/_ItensCedulaRural.cshtml", _business.Obter(id).ItensCedulaRural.Select(Mapper.Map<FichaVisitaCedulaRuralItemViewModel>).ToList());
        }

        [PermissaoAcesso("Inserir", _controller)]
        public ViewResult CarregarModalItemCedulaRural(int id, ETipoFinalidade tipoFinalidadeID, int? fichaVisitaCedulaRuralItemID)
        {
            FichaVisitaCedulaRuralItemViewModel vm = new FichaVisitaCedulaRuralItemViewModel { FichaVisitaID = id };
            if (fichaVisitaCedulaRuralItemID.HasValue)
            {
                vm = Mapper.Map<FichaVisitaCedulaRuralItemViewModel>(_business.Obter(id).ItensCedulaRural.FirstOrDefault(x => x.FichaVisitaCedulaRuralItemID == fichaVisitaCedulaRuralItemID) ?? new FichaVisitaCedulaRuralItem());
                vm.FichaVisitaID = id;
            }
            vm.TipoFinalidadeID = tipoFinalidadeID;

            if (tipoFinalidadeID == ETipoFinalidade.Bovinocultura)
                vm.ServicosFinalidade = tipoServicoFinalidadeBusiness.ObterTodosAtivosPorTipoCedulaRural(vm.TipoFinalidadeID);
            else if (tipoFinalidadeID == ETipoFinalidade.Lavoura)
                vm.Culturas = culturaBusiness.ObterTodasAtivas();

            return View("~/Views/Fiscalizacao/FichaVisita/DadosObraServico/_ModalItemCedulaRural.cshtml", vm);
        }

        [PermissaoAcesso("Inserir", _controller)]
        public JsonResult ObterServicosPorTipoFinalidade(ETipoFinalidade tipoFinalidadeID)
        {
            IEnumerable<Select2> retorno = tipoServicoFinalidadeBusiness.ObterTodosAtivosPorTipoCedulaRural(tipoFinalidadeID).AsEnumerable().Select(x => new Select2 { id = x.TipoServicoFinalidadeID, text = x.Descricao });
            return Json(retorno, JsonRequestBehavior.AllowGet);
        }
    }
}