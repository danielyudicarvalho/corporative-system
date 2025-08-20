namespace Domain.Logic.Interfaces.Service.Modules.Cadastro.RenovacaoTerco
{
    using Architecture;
    using Entities.Cadastro.RenovacaoTerco;
    using System;

    public interface IProfissionalTituloRenovacaoTercoService : IBaseService<ProfissionalTituloRenovacaoTerco>
    {
        ProfissionalTituloRenovacaoTerco Inserir(int exercicio, DateTime dataLimitePagamento);
    }
}