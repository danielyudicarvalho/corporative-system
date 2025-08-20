namespace Domain.Logic.Interfaces.Repository.Modules.Administracao
{
    using Architecture;
    using Entities.Administracao;
    using System.Linq;
    public interface IAreaRepository : IBaseRepositorio<Area>
    {
        IQueryable<Area> ObterAreasAtivas();
        IQueryable<Area> ObterAreasAtivasPorDescricaoOuSigla(string descricao);
        IQueryable<Area> ObterAreasOrigemNoProcessoAdministrativo();
        IQueryable<Area> ObterAreasAtuaisNoProcessoAdministrativo();
        IQueryable<Area> ObterAreasInteressadasNoProcessoAdministrativo();
        IQueryable<Area> ObterAreasVinculadasAControleDePostagemNoProcessoAdm();
        IQueryable<Area> ObterAreasVinculadasARelatorioDePostagemNoProcessoAdm();
        IQueryable<Area> ObterAreasAtivasVinculadasAPessoaID(int pessoaID);
        IQueryable<Area> ObterAreasAtivasDiferenteDaAreaID(int areaID);
        IQueryable<Area> ObterAreasUtilizadasNoGeDoc();
        bool AreaEstaAtiva(int areaID);
        IQueryable<Area> ObterAreasAtivasQueContenhamPessoaAreaValidaComUsuarioAtivo();
        IQueryable<Area> ObterCamarasAtivas();
        IQueryable<Area> ObterAreasPaiAtivas();
        IQueryable<Area> ObterLotacoesColaboradores();
        bool ExisteAreaAtivaComRamalAtivo(int ramal);
        IQueryable<Area> ObterAreasFilhasAtivas(int areaID);
        IQueryable<Area> ObterAreasQuePossuamAlcadasDeAprovacoes();
        IQueryable<Area> ObterAreaESuasFilhasAtivas(int areaID);
        IQueryable<Area> ObterAreasQuePessoaNaoEstaVinculada(int pessoaID);
        IQueryable<Area> ObterAreasQueColaboradorNaoEstaVinculado(int colaboradorID);
        IQueryable<Area> ObterAreasOrigemTarefaPorDestino(string parametro, int areaDestinoID);
        IQueryable<Area> ObterAreasFilhasQuePossuaTarefaDestino(int areaID);
        IQueryable<Area> ObterAreasFilhasQuePossuaTarefaOrigem(int areaID);
        IQueryable<Area> ObterAreasUtilizadosNoGeDocPermitidoNaConsultaPublica();
        IQueryable<Area> ObterAreaPorModalidade(int modalidadeCursoValorID);
        IQueryable<Area> ObterPorFinalidadeReuniao(int finalidadeReuniaoValorID);
        IQueryable<Area> ObterAreasQueEstaoVinculadasEstruturaBasica();
        IQueryable<Area> ObterAtivasQuePossuamCargosDaEstruturaBasica();
    }
}