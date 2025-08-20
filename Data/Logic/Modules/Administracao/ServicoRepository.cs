namespace Data.Logic.Modules.Administracao
{
    using Architecture;
    using Context;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.Entities.Administracao;
    using Domain.Logic.Interfaces.Repository.Modules.Administracao;
    using System.Collections.Generic;
    using System.Linq;

    public class ServicoRepository : BaseRepositorio<Servico, ECreaContext>, IServicoRepository
    {
        public Servico ObterPorDescricaoEAreaDeProcessoAdministrativo(string descricao, int areaID)
        {
            return ObterUltimo(x =>
                x.SituacaoValorID == ESituacao.ATIVO && x.AreaID == areaID && x.Descricao.Contains(descricao));
        }

        public IEnumerable<Servico> ObterServicosNoProcessoAdministrativo()
        {
            return ObterSomente(x => x.ProcessoAdministrativosServicos.Any()).GroupBy(s => s.ServicoID).AsEnumerable().Select(s => s.First()).OrderBy(s => s.Descricao);
        }

        public IEnumerable<Servico> ObterServicosNoDocumento()
        {
            return ObterSomente(x => x.Documentos.Any()).GroupBy(s => s.ServicoID).AsEnumerable().Select(s => s.First()).OrderBy(s => s.Descricao);
        }

        public IEnumerable<Servico> ObterServicosUtilizadosNoGeDoc()
        {
            return ObterSomente(x => x.GeDocs.Any()).OrderBy(x => x.Descricao);
        }

        public IQueryable<Servico> ObterServicosUtilizadosNoGeDocPermitidoNaConsultaPublica()
        {
            return ObterSomente(x => x.GeDocs.Any(d => d.PermiteConsultaExterna)).OrderBy(x => x.Descricao);
        }

        public IQueryable<Servico> ObterServicosAtivosPFPJ()
        {
            return ObterSomente(x => x.SituacaoValorID == ESituacao.ATIVO && x.TipoPessoaValorID.HasValue);
        }

        public IQueryable<Servico> ObterServicosAtivosPorArea(int areaID)
        {
            return ObterSomente(x => x.AreaID == areaID && x.SituacaoValorID == ESituacao.ATIVO).OrderBy(s => s.Descricao);
        }

        public IQueryable<Servico> ObterServicosAtivosDeProcessoAdministrativoPorArea(int areaID)
        {
            return ObterSomente(x => x.AreaID == areaID && x.EhProcessoAdministrativo && x.SituacaoValorID == ESituacao.ATIVO).OrderBy(s => s.Descricao);
        }

        public IQueryable<Servico> ObterServicosNoProcessoAtendimentoPorSolicitante(int pessoaID)
        {
            return ObterSomente(x => x.Solicitacoes.Any(s => s.PessoaID == pessoaID && s.Processo != null && s.Processo.SituacaoValorID != ESituacaoProcessoAtendimento.PRÉ_CADASTRO)).OrderBy(s => s.Descricao);
        }

        public IQueryable<Servico> ObterServicosNoProcessoAtendimento()
        {
            return ObterSomente(x => x.Solicitacoes.Any(s => s.Processo != null && s.Processo.SituacaoValorID != ESituacaoProcessoAtendimento.PRÉ_CADASTRO)).OrderBy(s => s.Descricao);
        }

        public IQueryable<Servico> ObterServicosPorAreaTarefa(int areaID, bool ehServicoExterno, int areaOrigemID, int usuarioID)
        {
            return ObterSomente(x => x.AreaID == areaID
                && (ehServicoExterno && x.EhServicoExterno || !ehServicoExterno && x.EhServicoInterno)
                && x.SituacaoValorID == ESituacao.ATIVO && x.EhAutomatico == false && x.EhTarefa
                && (!x.AreasPermitidas.Any() && !x.UsuariosPermitidos.Any() || x.AreasPermitidas.Any(_ => _.AreaID == areaOrigemID) || x.UsuariosPermitidos.Any(_ => _.UsuarioID == usuarioID))).OrderBy(u => u.Descricao);
        }

        public IQueryable<Servico> ObterServicosQueGeraramBoleto()
        {
            return ObterSomente(s => s.TitulosFinanceiro.Any(t => t.Guias.Any(g => g.BoletoID.HasValue)));
        }

        public IQueryable<Servico> ObterServicosQueGeraramBoletoPorInteressado(int pessoaID)
        {
            return ObterSomente(s => s.TitulosFinanceiro.Any(t => t.Guias.Any(g => g.BoletoID.HasValue && (g.Boleto.PagadorPessoaID == pessoaID || g.Boleto.PessoaCorresponsavelID == pessoaID))));
        }
    }
}