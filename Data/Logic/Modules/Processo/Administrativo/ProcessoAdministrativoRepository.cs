namespace Data.Logic.Modules.Processo.Administrativo
{
    using System;
    using Architecture;
    using System.Linq;
    using Context;
    using Domain.Logic.Entities.Processo.Administrativo;
    using Domain.Logic.Interfaces.Repository.Modules.Processo.Administrativo;
    using Commons.Util;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.Processo.Administrativo;
    using System.Collections.Generic;
    using Domain.Logic.Entities.Autenticacao;
    public class ProcessoAdministrativoRepository : BaseRepositorio<ProcessoAdministrativo, ECreaContext>, IProcessoAdministrativoRepository
    {
        public bool ExisteProcessoPorNumeroDeProtocolo(string numeroProtocolo, int processoAdministrativoID)
        {
            numeroProtocolo = numeroProtocolo.RemoveMascara();
            var soNumeros = numeroProtocolo.SoNumeros();

            return Existe(x => (!x.ProtocoloID.HasValue ? x.NumeroProtocolo == numeroProtocolo : x.NumeroProtocolo == soNumeros) && x.ProcessoAdministrativoID != processoAdministrativoID);
        }

        public IEnumerable<ProcessoAdministrativo> ObterProcessoCujoUsuarioAtribuicaoEstejaPreenchido()
        {
            return ObterSomente(x => x.UsuarioAtribuicaoID.HasValue);
        }

        public IEnumerable<ProcessoAdministrativo> ObterProcessoCujoUsuarioAtribuicaoEstejaPreenchidoPorNomeOuCpf(string nomeOuCpf)
        {
            nomeOuCpf = nomeOuCpf.RemoveMascara();

            return ObterSomente(x => x.UsuarioAtribuicaoID.HasValue && (x.UsuarioAtribuicao.PessoaFisica.Nome.ToLower().Contains(nomeOuCpf.ToLower()) || x.UsuarioAtribuicao.PessoaFisica.CpfCnpj == nomeOuCpf));
        }

        public ProcessoAdministrativo ObterProcessoPorNumeroDeProtocolo(string numeroProtocolo)
        {
            numeroProtocolo = numeroProtocolo.RemoveMascara();
            var soNumeros = numeroProtocolo.SoNumeros();
            return Obter(x => !x.ProtocoloID.HasValue ? x.NumeroProtocolo == numeroProtocolo : x.NumeroProtocolo == soNumeros);
        }

        public IEnumerable<ProcessoAdministrativo> ObterPorNumeroProtocoloCpfNomeInteressado(string protocoloNomeOuCpf)
        {
            protocoloNomeOuCpf = protocoloNomeOuCpf.RemoveMascara();
            var soNumeros = protocoloNomeOuCpf.SoNumeros();
            return ObterSomente( x =>  x.SituacaoValorID == ESituacaoProcessoAdministrativo.ATIVO &&
                                        x.Protocolo.NumeroProtocolo == soNumeros 
                                     || x.NumeroProtocolo.Contains(protocoloNomeOuCpf) 
                                     || x.Interessados.Any(i=>i.Nome.Contains(protocoloNomeOuCpf) || i.CpfCnpj.Contains(soNumeros)));
        }

        public IQueryable<ProcessoAdministrativo> ObterProcessosSemVolumePorQuantidadeMinimaDeDocumentosAtivos(int qtd)
        {
            return ObterSomente(x =>
                !x.Volumes.Any() &&
                x.Documentos.Count(d => d.SituacaoValorID == ESituacaoProcessoAdmDocumento.ATIVO) >= qtd);
        }

        public ProcessoAdministrativo ObterPorGuid(Guid id)
        {
            return Obter(x => x.Id == id);
        }

        public ProcessoAdministrativo ObterProcessoParaVisualizacaoPorGuid(Guid id, UsuarioLogado usuarioLogado)
        {
            return Obter(x => x.Id == id
                              && (x.NivelAcessoValorID == ENivelAcessoProcessoAdministrativo.Público________Externo
                                  || (x.NivelAcessoValorID == ENivelAcessoProcessoAdministrativo.Público________Interno && (usuarioLogado.EhFuncionarioDoCrea || x.Interessados.Any(i=>i.SituacaoValorID == ESituacao.ATIVO && i.CpfCnpj == usuarioLogado.CPF || i.CpfCnpj == usuarioLogado.CNPJ)))
                                  || (x.NivelAcessoValorID == ENivelAcessoProcessoAdministrativo.Restrito && x.NivelAcessos.Any(a => a.UsuarioID == usuarioLogado.UsuarioID && a.SituacaoValorID == ESituacao.ATIVO))));
        }

        public ProcessoAdministrativo ObterProcessoParaVisualizacao(int processoAdministrativoID, UsuarioLogado usuarioLogado)
        {
            return Obter(x => x.ProcessoAdministrativoID == processoAdministrativoID
                && (x.NivelAcessoValorID == ENivelAcessoProcessoAdministrativo.Público________Externo
                || (x.NivelAcessoValorID == ENivelAcessoProcessoAdministrativo.Público________Interno && usuarioLogado.EhFuncionarioDoCrea)
                || (x.NivelAcessoValorID == ENivelAcessoProcessoAdministrativo.Restrito && x.NivelAcessos.Any(a => a.UsuarioID == usuarioLogado.UsuarioID && a.SituacaoValorID == ESituacao.ATIVO))));
        }
    }
}