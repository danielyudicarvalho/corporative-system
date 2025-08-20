namespace Application.Interfaces.Modules.Administracao
{
    using Architecture;
    using Domain.Logic.Entities.Administracao;
    using System.Collections.Generic;
    using ViewModel.Administracao;

    public interface IPainelControleWbsApplication : IBaseApplication<PainelControleWbs>
    {
        List<PainelControleWbsViewModel> ObterAtivos();
    }
}