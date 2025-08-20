using System.Collections.Generic;
using Application.Interfaces.Architecture;
using Application.ViewModel.Fiscalizacao.Cadastro.Fase;
using Domain.Logic.Entities.Fiscalizacao.Cadastro;

namespace Application.Interfaces.Modules.Fiscalizacao.Cadastro
{
    public interface IFaseExecucaoFiscalizacaoApplication : IBaseApplication<FaseExecucaoFiscalizacao>
    {
        IEnumerable<FaseExecucaoFiscalizacaoViewModel> ObterAtivos();
    }
}
