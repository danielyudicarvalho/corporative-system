namespace Application.Interfaces.Modules.Cadastro.Feriado
{
    using Architecture;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Entities.Cadastro;
    using System;
    using System.Collections.Generic;
    using System.Web.Mvc;
    using ViewModel.Cadastro.Feriado;

    public interface IFeriadoApplication : IBaseApplication<Feriado>
    {
        DateTime ObterDiaUtilMaisProximo(DateTime data);
        List<SelectListItem> ObterFeriadosAtivosSemMesDiaSelectListItem();
        List<SelectListItem> ObterAnosUtilizadosSelectListItem();
        List<SelectListItem> ObterMesesUtilizadosSelectListItem();
        List<SelectListItem> ObterDiasUtilizadosSelectListItem();
        void CancelarFeriadoAno(int feriadoID, int feriadoAnoID, UsuarioLogado usuarioLogado);
        InserirFeriadoAnoViewModel InserirFeriadoAno(InserirFeriadoAnoViewModel viewModel, UsuarioLogado usuarioLogado);
    }
}