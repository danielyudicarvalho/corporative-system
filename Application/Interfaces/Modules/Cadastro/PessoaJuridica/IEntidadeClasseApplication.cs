namespace Application.Interfaces.Modules.Cadastro.PessoaJuridica
{
    using System.Collections.Generic;
    using System.Web.Mvc;
    using Architecture;
    using Domain.Logic.Entities.Cadastro;
    public interface IEntidadeClasseApplication :IBaseApplication<EntidadeClasse>
    {
        IList<SelectListItem> ObterTodasAtivas();
    }
}
