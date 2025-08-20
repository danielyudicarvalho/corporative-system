namespace Domain.Logic.Interfaces.Repository.Modules.Cadastro.RenovacaoTitulo
{
    using Architecture;
    using Entities.Cadastro.RenovacaoTerco;
    using System.Collections.Generic;

    public interface IProfissionalTituloRenovacaoTercoRepository : IBaseRepositorio<ProfissionalTituloRenovacaoTerco>
    {
        bool ExisteCargaDeProfissionaisParaOExercicio(int exercicio);
        bool InserirLista(IList<ProfissionalTituloRenovacaoTerco> profissionaisTitulos);
    }
}