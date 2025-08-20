namespace Domain.Logic.Interfaces.Repository.Modules.Processo.Administrativo
{
    using System;
    using Entities.Processo.Administrativo;
    using Architecture;
    using System.Collections.Generic;
    using Entities.Autenticacao;
    using System.Linq;

    public interface IProcessoAdministrativoRepository : IBaseRepositorio<ProcessoAdministrativo>
    {
        bool ExisteProcessoPorNumeroDeProtocolo(string numero, int processoAdministrativoID);
        ProcessoAdministrativo ObterProcessoParaVisualizacao(int processoAdministrativoID, UsuarioLogado usuarioLogado);
        ProcessoAdministrativo ObterProcessoParaVisualizacaoPorGuid(Guid id, UsuarioLogado usuarioLogado);
        ProcessoAdministrativo ObterPorGuid(Guid id);
        IEnumerable<ProcessoAdministrativo> ObterProcessoCujoUsuarioAtribuicaoEstejaPreenchido();
        IEnumerable<ProcessoAdministrativo> ObterProcessoCujoUsuarioAtribuicaoEstejaPreenchidoPorNomeOuCpf(string nomeOuCpf);
        ProcessoAdministrativo ObterProcessoPorNumeroDeProtocolo(string numeroProtocolo);
        IEnumerable<ProcessoAdministrativo> ObterPorNumeroProtocoloCpfNomeInteressado(string protocoloNomeOuCpf);
        IQueryable<ProcessoAdministrativo> ObterProcessosSemVolumePorQuantidadeMinimaDeDocumentosAtivos(int qtd);
    }
}