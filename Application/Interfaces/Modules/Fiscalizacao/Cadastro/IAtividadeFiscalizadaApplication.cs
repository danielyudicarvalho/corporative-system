using System.Collections.Generic;
using Application.Interfaces.Architecture;
using Application.ViewModel.Fiscalizacao.Cadastro.Atividade;
using Domain.Logic.Entities.Fiscalizacao.Cadastro;

namespace Application.Interfaces.Modules.Fiscalizacao.Cadastro
{
    public interface IAtividadeFiscalizadaApplication : IBaseApplication<AtividadeFiscalizada>
    {
        IEnumerable<AtividadeFiscalizadaViewModel> ObterAtivas();
    }
}
