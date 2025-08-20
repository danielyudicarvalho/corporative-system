namespace Application.Logic.Receiturario
{
    using System;
    using System.Collections.Generic;
    using System.Web.Mvc;
    using Architecture;
    using Application.Interfaces.Modules.Receiturario;
    using Domain.Logic.Entities.Receituario;
    public class ModalidadeAplicacaoApplication : BaseApplication<ModalidadeAplicacao>, IModalidadeAplicacaoApplication
    {
        public List<SelectListItem> ObterTodasAtivas()
        {
            throw new NotImplementedException();
        }
    }
}
