using System.Collections.Generic;
using Domain.Logic.Entities.Administracao;
using Domain.Logic.Entities.Fiscalizacao.FichaVisita;
using Domain.Logic.Interfaces.Repository.Architecture;

namespace Repository.Logic.Modules.IFiscalizacao.FichaVisita
{
    public interface IAtividadeResponsavelFichaVisitaRepository : IBaseRepositorio<AtividadeResponsavelFichaVisita>
    {
        bool InserirAtividade(AtividadeResponsavelFichaVisita entidade);

        bool AtualizarAtividade(AtividadeResponsavelFichaVisita entidade, List<Area> areas);
    }
}