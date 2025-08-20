namespace MVC.Controllers.Administracao
{
    using Application.ViewModel.Administracao.Area;
    using Domain.Logic.ConstantTypes.Cadastro;
    using System.Collections.Generic;
    using System.Web.Mvc;

    public partial class AreaController
    {
        [HttpPost]
        public ActionResult InserirRamal(InserirAreaRamalViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            Ramais = viewModel.AdicionarRamal(Ramais);
            EmiteMensagem(viewModel.ObterMensagens());
            return PartialView("~/Views/Administracao/Area/EditarOuInserir/_Ramais.cshtml", Ramais);
        }

        public ActionResult RemoverRamal(int ramal)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var viewModel = new InserirAreaRamalViewModel { Ramal = ramal };
            Ramais = viewModel.RemoverRamal(Ramais);
            EmiteMensagem(viewModel.ObterMensagens());
            return PartialView("~/Views/Administracao/Area/EditarOuInserir/_Ramais.cshtml", Ramais);
        }

        private List<InserirAreaRamalViewModel> Ramais
        {
            get
            {
                var lista = Session["RamaisArea"] as List<InserirAreaRamalViewModel>;
                if (lista != null) return lista;

                lista = new List<InserirAreaRamalViewModel>();
                Session["RamaisArea"] = lista;
                return lista;
            }
            set { Session["RamaisArea"] = value; }
        }
        private EditarOuInserirAreaViewModel ConfigurarViewModel(EditarOuInserirAreaViewModel viewModel)
        {
            viewModel.AreasAtivas = areaApp.ObterAreasAtivasDiferenteDaAreaID(viewModel.AreaID);
            viewModel.MunicipiosMS = municipioApp.ObterPorUF(EUF.MS);
            foreach (var ramal in viewModel.Ramais) ramal.EhEdicaoArea = viewModel.EhEdicao;
            return viewModel;
        }
    }
}