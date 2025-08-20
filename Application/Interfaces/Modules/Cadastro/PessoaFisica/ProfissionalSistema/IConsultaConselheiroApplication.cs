namespace Application.Interfaces.Modules.Cadastro.PessoaFisica.ProfissionalSistema
{
    using Architecture;
    using System.Collections.Generic;
    using System.Web.Mvc;
    using ViewModel.Cadastro.ProfissionalSistema.Conselheiro.Manutencao;

    public interface IConsultaConselheiroApplication : IBasePaginacaoApplication<ConsultaConselheiroViewModel>
    {
        List<SelectListItem> ObterAreasParaConsultaSelectListItem();
    }
}