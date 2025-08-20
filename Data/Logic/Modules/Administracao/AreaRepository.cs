namespace Data.Logic.Modules.Administracao
{
    using Architecture;
    using Context;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.Entities.Administracao;
    using Domain.Logic.Entities.Cadastro.PF;
    using Domain.Logic.Interfaces.Repository.Modules.Administracao;
    using System.Linq;
    public class AreaRepository : BaseRepositorio<Area, ECreaContext>, IAreaRepository
    {
        public IQueryable<Area> ObterAreasAtivas()
        {
            return ObterSomente(a => a.SituacaoValorID == ESituacaoArea.ATIVA).OrderBy(a => a.Descricao);
        }

        public IQueryable<Area> ObterAreasAtivasPorDescricaoOuSigla(string descricaoOuSigla)
        {
            return ObterAreasAtivas().Where(x => x.Descricao.Contains(descricaoOuSigla) || x.Sigla.Contains(descricaoOuSigla)).OrderBy(a => a.Descricao);
        }

        public IQueryable<Area> ObterAreasOrigemNoProcessoAdministrativo()
        {
            return ObterSomente(x => x.ProcessoAdministrativosOrigem.Any()).OrderBy(a => a.Descricao);
        }

        public IQueryable<Area> ObterAreasAtuaisNoProcessoAdministrativo()
        {
            return ObterSomente(x => x.ProcessoAdministrativosAtual.Any()).OrderBy(a => a.Descricao);
        }

        public IQueryable<Area> ObterAreasInteressadasNoProcessoAdministrativo()
        {
            return ObterSomente(x => x.ProcessoAdministrativosInteressada.Any()).OrderBy(a => a.Descricao);
        }

        public IQueryable<Area> ObterAreasVinculadasAControleDePostagemNoProcessoAdm()
        {
            return ObterSomente(x => x.ProcessoAdmPostagens.Any(t => t.SituacaoValorID == ESituacaoProcessoAdmPostagem.ATIVO && t.UltimoControlePostagemID.HasValue)).OrderBy(a => a.Descricao);
        }

        public IQueryable<Area> ObterAreasVinculadasARelatorioDePostagemNoProcessoAdm()
        {
            return ObterSomente(x => x.ProcessoAdmPostagens.Any(t => t.SituacaoValorID == ESituacaoProcessoAdmPostagem.ATIVO && t.UltimoControlePostagemID.HasValue && t.UltimoControlePostagem.RelatorioPostagemID.HasValue)).OrderBy(a => a.Descricao);
        }

        public IQueryable<Area> ObterAreasAtivasVinculadasAPessoaID(int pessoaID)
        {
            return ObterAreasAtivas().Where(a => a.PessoasAreas.Any(x => x.PessoaID == pessoaID && !x.DataFinal.HasValue)).OrderBy(a => a.Descricao);
        }

        public IQueryable<Area> ObterAreasAtivasDiferenteDaAreaID(int areaID)
        {
            return ObterAreasAtivas().Where(x => x.AreaID != areaID).OrderBy(a => a.Descricao);
        }

        public IQueryable<Area> ObterAreasUtilizadasNoGeDoc()
        {
            return ObterSomente(x => x.GeDocs.Any()).OrderBy(x => x.Descricao);
        }

        public bool AreaEstaAtiva(int areaID)
        {
            return Existe(x => x.AreaID == areaID && x.SituacaoValorID == ESituacaoArea.ATIVA);
        }

        public IQueryable<Area> ObterAreasAtivasQueContenhamPessoaAreaValidaComUsuarioAtivo()
        {
            return ObterAreasAtivas().Where(x => x.PessoasAreas.Any(pa => !pa.DataFinal.HasValue && (pa.Pessoa as PessoaFisica).Usuarios.Any(u => u.SituacaoUsuarioID == ESituacao.ATIVO))).OrderBy(a => a.Descricao);
        }

        public IQueryable<Area> ObterCamarasAtivas()
        {
            return ObterAreasAtivas().Where(a => a.InstanciasJulgadoras.Any()).OrderBy(a => a.Descricao);
        }

        public IQueryable<Area> ObterAreasPaiAtivas()
        {
            return ObterSomente(a => a.SituacaoValorID == ESituacaoArea.ATIVA && a.AreasFilhas.Any(af => af.SituacaoValorID == ESituacaoArea.ATIVA)).OrderBy(a => a.Descricao);
        }

        public IQueryable<Area> ObterLotacoesColaboradores()
        {
            return ObterSomente(a => a.PessoasAreas.Any(pa => pa.Pessoa.Colaboradores.Any())).OrderBy(a => a.Descricao);
        }

        public bool ExisteAreaAtivaComRamalAtivo(int ramal)
        {
            return Existe(a => a.SituacaoValorID == ESituacaoArea.ATIVA && a.Ramais.Any(r => r.SituacaoValorID == ESituacaoAreaRamal.ATIVO && r.Ramal == ramal));
        }

        public IQueryable<Area> ObterAreasFilhasAtivas(int areaID)
        {
            return ObterSomente(x => x.SituacaoValorID == ESituacaoArea.ATIVA && x.AreaPaiID == areaID).OrderBy(a => a.Descricao);
        }

        public IQueryable<Area> ObterAreasFilhasQuePossuaTarefaDestino(int areaID)
        {
            return ObterSomente(x => x.AreaPaiID == areaID && x.TarefasDestino.Any()).OrderBy(a => a.Descricao);
        }

        public IQueryable<Area> ObterAreasFilhasQuePossuaTarefaOrigem(int areaID)
        {
            return ObterSomente(x => x.AreaPaiID == areaID && x.TarefasOrigem.Any()).OrderBy(a => a.Descricao);
        }

        public IQueryable<Area> ObterAreasUtilizadosNoGeDocPermitidoNaConsultaPublica()
        {
            return ObterSomente(x =>
                    x.SituacaoValorID == ESituacaoArea.ATIVA && x.GeDocs.Any(d => d.PermiteConsultaExterna))
                .OrderBy(x => x.Descricao);
        }

        public IQueryable<Area> ObterAreasOrigemTarefaPorDestino(string parametro, int areaDestinoID)
        {
            return ObterSomente(x => (x.Descricao.Contains(parametro) || x.Sigla.StartsWith(parametro)) && x.TarefasOrigem.Any(t => t.AreaDestinoID == areaDestinoID)).OrderBy(a => a.Descricao);
        }

        public IQueryable<Area> ObterAreasQuePossuamAlcadasDeAprovacoes()
        {
            return ObterSomente(a => a.AlcadasAprovacoes.Any()).OrderBy(a => a.Descricao);
        }

        public IQueryable<Area> ObterAreaESuasFilhasAtivas(int areaID)
        {
            return ObterSomente(x => x.SituacaoValorID == ESituacaoArea.ATIVA && x.AreaPaiID == areaID || x.AreaID == areaID).OrderBy(a => a.Descricao);
        }

        public IQueryable<Area> ObterAreasQuePessoaNaoEstaVinculada(int pessoaID)
        {
            return ObterSomente(x => x.SituacaoValorID == ESituacaoArea.ATIVA && !x.PessoasAreas.Any(y => y.PessoaID == pessoaID && !y.DataFinal.HasValue)).OrderBy(a => a.Descricao);
        }

        public IQueryable<Area> ObterAreasQueColaboradorNaoEstaVinculado(int colaboradorID)
        {
            return ObterSomente(x => x.SituacaoValorID == ESituacaoArea.ATIVA && !x.PessoasAreas.Any(y => y.Pessoa.Colaboradores.Any(c => c.ColaboradorID == colaboradorID) && !y.DataFinal.HasValue)).OrderBy(a => a.Descricao);
        }

        public IQueryable<Area> ObterAreaPorModalidade(int modalidadeCursoValorID)
        {
            return ObterSomente(x => x.SituacaoValorID == ESituacaoArea.ATIVA && x.ModalidadesCursoValor.Any(m => m.ValorID == modalidadeCursoValorID)).OrderBy(a => a.Descricao);
        }

        public IQueryable<Area> ObterPorFinalidadeReuniao(int finalidadeReuniaoValorID)
        {
            return ObterSomente(x => x.SituacaoValorID == ESituacaoArea.ATIVA && x.AgendaReunioes.Any(m => m.FinalidadeValorID == (EFinalidadeReuniao)finalidadeReuniaoValorID && m.Pautas.Any(p=>p.Reunioes.Any()))).OrderBy(a => a.Descricao);
        }

        public IQueryable<Area> ObterAreasQueEstaoVinculadasEstruturaBasica()
        {
            return ObterSomente(x => x.EstruturasBasicas.Any());
        }

        public IQueryable<Area> ObterAtivasQuePossuamCargosDaEstruturaBasica()
        {
            return ObterSomente(x => x.SituacaoValorID == ESituacaoArea.ATIVA && x.Cargos.Any(c => c.SituacaoValorID == ESituacaoCargo.ATIVO && c.Cargo.PertenceEstruturaBasica));
        }

       
    }
}