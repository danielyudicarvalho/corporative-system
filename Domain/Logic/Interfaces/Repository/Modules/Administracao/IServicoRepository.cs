namespace Domain.Logic.Interfaces.Repository.Modules.Administracao
{
    using Architecture;
    using Entities.Administracao;
    using System.Collections.Generic;
    using System.Linq;

    public interface IServicoRepository : IBaseRepositorio<Servico>
    {
        Servico ObterPorDescricaoEAreaDeProcessoAdministrativo(string descricao, int areaID);
        IEnumerable<Servico> ObterServicosNoProcessoAdministrativo();
        IEnumerable<Servico> ObterServicosNoDocumento();
        IEnumerable<Servico> ObterServicosUtilizadosNoGeDoc();
        IQueryable<Servico> ObterServicosUtilizadosNoGeDocPermitidoNaConsultaPublica();
        IQueryable<Servico> ObterServicosAtivosPFPJ();
        IQueryable<Servico> ObterServicosAtivosPorArea(int areaID);
        IQueryable<Servico> ObterServicosAtivosDeProcessoAdministrativoPorArea(int areaID);
        IQueryable<Servico> ObterServicosNoProcessoAtendimentoPorSolicitante(int pessoaID);
        IQueryable<Servico> ObterServicosNoProcessoAtendimento();
        IQueryable<Servico> ObterServicosPorAreaTarefa(int areaID, bool ehServicoExterno, int areaOrigemID, int usuarioID);
        IQueryable<Servico> ObterServicosQueGeraramBoleto();
        IQueryable<Servico> ObterServicosQueGeraramBoletoPorInteressado(int pessoaID);
    }
}