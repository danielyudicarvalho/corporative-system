using System.Collections.Generic;
using Application.Interfaces.Architecture;
using Application.ViewModel.Art.ArtSubstituicao;
using Domain.Logic.Entities.Art;

namespace Application.Interfaces.Modules.Art.ArtSubstituicao
{
    public interface IArtMotivoIndeferimentoSubstituicaoApplication : IBaseApplication<ArtMotivoIndeferimentoSubstituicao>
    {
        IEnumerable<ArtMotivoIndeferimentoSubstituicaoViewModel> ObterMotivosAtivos();
    }
}