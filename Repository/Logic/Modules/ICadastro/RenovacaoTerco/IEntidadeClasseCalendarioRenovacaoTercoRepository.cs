namespace Repository.Logic.Modules.ICadastro.RenovacaoTerco
{
    using Domain.Logic.Entities.Cadastro.RenovacaoTerco;
    using Domain.Logic.Interfaces.Repository.Architecture;
    using System.Collections.Generic;
    using System.Linq;

    public interface IEntidadeClasseCalendarioRenovacaoTercoRepository : IBaseRepositorio<EntidadeClasseCalendarioRenovacaoTerco>
    {
        IQueryable<EntidadeClasseCalendarioRenovacaoTerco> ObterEntidadesClassePorCalendarioPorModalidadeTitulo(int calendarioRenovacaoTercoID, List<int> modalidades);
        bool ExisteEntidadesClassePorCalendarioPorModalidadeTitulo(int calendarioRenovacaoTercoID, List<int> modalidades);
    }
}