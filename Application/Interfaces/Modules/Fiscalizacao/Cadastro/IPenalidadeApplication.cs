namespace Application.Interfaces.Modules.Fiscalizacao.Cadastro
{
    using Architecture;
    using Domain.Logic.Entities.Fiscalizacao;
    using System.Collections.Generic;
    using ViewModel.Fiscalizacao.FichaVisita;

    public interface IPenalidadeApplication : IBaseApplication<Penalidade>
    {
        IEnumerable<PenalidadeViewModel> ObterAtivas();
    }
}