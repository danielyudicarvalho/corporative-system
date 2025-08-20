namespace Domain.Logic.Interfaces.Repository.Modules.Anuidade.Profissional
{
    using Architecture;
    using Entities.Anuidade;
    using System;
    using System.Collections.Generic;
    using System.Linq;

    public interface IAnuidadeProfissionalRepository : IBaseRepositorio<AnuidadeProfissional>
    {
        IEnumerable<AnuidadeProfissional> ObterAnuidadesNaoEnviadasAoConfeaComLimiteDeRegistros(int totalDeRegistros);
        IEnumerable<AnuidadeProfissional> ObterAnuidadesEnviadasAoConfeaQueEstejamEmAbertoComPagamentoIniciadoComLimiteDeRegistros(int totalDeRegistros);
        IEnumerable<AnuidadeProfissional> ObterAnuidadesAtivaPorProfissionalID(int profissionalID);
        IEnumerable<AnuidadeProfissional> ObterAnuidadesAtivaPorTituloID(int tituloID);
        AnuidadeProfissional ObterAnuidadePorParcelaID(int anuidadeProfissionalParcelaID);
        AnuidadeProfissional ObterAnuidadeGeradaNoEcreaParaCancelamento(int profissionalID, int ano);
        List<AnuidadeProfissional> ObterAnuidadesCancelamentoComTituloRenegociacaoParaCancelamento(DateTime dataLimite);
        IEnumerable<AnuidadeProfissional> ObterAnuidadesNaoEnviadasAoConfeaPorProfissional(int profissionalSistemaID);
        IEnumerable<AnuidadeProfissional> ObterAnuidadesEnviadasAoConfeaQueEstejamEmAbertoComPagamentoIniciadoPorProfissional(int profissionalSistemaID);
        IEnumerable<AnuidadeProfissional> ObterAnuidadesAtivasNaoRecebidasPorProfissionalID(int profissionalSistemaID);
        List<int> ObterExerciciosEmAbertoParaGerarCobrancaAnuidade();
        IQueryable<AnuidadeProfissional> ObterParaGerarBoletoAutomaticoPorExercicio(int exercicio);
        List<int> ObterTitulosIDsParaGerarBoletoAutomaticoPorExercicio(int exercicio);
    }
}