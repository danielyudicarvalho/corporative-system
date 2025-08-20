namespace Domain.Logic.Interfaces.Repository.Modules.Anuidade.Empresa
{
    using Architecture;
    using Entities.Anuidade;
    using System;
    using System.Collections.Generic;
    using System.Linq;

    public interface IAnuidadeEmpresaRepository : IBaseRepositorio<AnuidadeEmpresa>
    {
        AnuidadeEmpresa ObterAnuidadePorParcelaID(int anuidadeEmpresaParcelaID);
        IQueryable<AnuidadeEmpresa> ObterAnuidadesAtivaPorEmpresaID(int empresaSistemaID);
        IQueryable<AnuidadeEmpresa> ObterAnuidadesAtivaPorTituloID(int tituloID);
        List<AnuidadeEmpresa> ObterAnuidadesComTituloRenegociacaoParaCancelamento(DateTime dataLimite);
        List<int> ObterExerciciosEmAbertoParaGerarCobrancaAnuidade();
        IQueryable<AnuidadeEmpresa> ObterParaGerarBoletoAutomaticoPorExercicio(int exercicio);

    }
}