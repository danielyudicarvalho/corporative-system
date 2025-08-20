namespace Data.Logic.Modules.Autenticacao
{
    using System;
    using Architecture;
    using Commons.Util;
    using Context;
    using Domain.Architecture;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.Administracao;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Interfaces.Repository.Modules.Autenticacao;
    using System.Collections.Generic;
    using System.Linq;

    public class UsuarioRepository : BaseRepositorio<Usuario, ECreaContext>, IUsuarioRepository
    {
        public IQueryable<Usuario> ObterUsuariosPorIds(List<int> ids)
        {
            return ObterSomente(x => ids.Contains(x.UsuarioID));
        }

        public IQueryable<Usuario> ObterUsuariosLotadosNaArea(int areaID)
        {
            return ObterUsuariosAtivos().Where(x => x.PessoaFisica.PessoasAreas.Any(a => a.Area.SituacaoValorID == ESituacaoArea.ATIVA && !a.DataFinal.HasValue && a.AreaID == areaID));
        }

        public IQueryable<Usuario> ObterUsuariosLotadosNaAreaPorCargo(EArea area, ECargo cargo)
        {
            return ObterUsuariosLotadosNaAreaPorCargo(area.ToInt32(), cargo);
        }

        public IQueryable<Usuario> ObterUsuariosLotadosNaAreaPorCargo(int areaID, ECargo cargo)
        {
            return ObterUsuariosAtivos().Where(x => x.PessoaFisica.PessoasAreas.Any(a => a.Area.SituacaoValorID == ESituacaoArea.ATIVA && !a.DataFinal.HasValue && a.AreaID == areaID && a.CargoID == (int)cargo));
        }

        public IQueryable<Usuario> ObterUsuariosLotadosNaAreaOuNaAreaPaiPorCargo(int areaID, ECargo cargo)
        {
            return ObterUsuariosLotadosNaAreaOuNaAreaPaiPorCargoID(areaID, cargo.ToInt32());
        }

        public IQueryable<Usuario> ObterUsuariosLotadosNaAreaOuNaAreaPaiPorCargoID(int areaID, int cargoID)
        {
            return ObterSomente(x => x.SituacaoUsuarioID == ESituacao.ATIVO && x.PessoaFisica.PessoasAreas.Any(pa => pa.Area.SituacaoValorID == ESituacaoArea.ATIVA && pa.DataFinal == null && pa.CargoID == cargoID && (pa.AreaID == areaID || pa.Area.AreasFilhas.Any(f => f.AreaID == areaID))));
        }

        public IEnumerable<Usuario> ObterUsuariosAtivosPorNomeCpfEmail(string nomeCpfEmail)
        {
            nomeCpfEmail = nomeCpfEmail.RemoveMascara();
            return ObterUsuariosAtivos().Where(x => x.PessoaFisica.Nome.ToLower().Contains(nomeCpfEmail.ToLower()) || x.Email.ToLower().Contains(nomeCpfEmail.ToLower()) || x.PessoaFisica.CpfCnpj == nomeCpfEmail).Take(10);
        }

        public IQueryable<Usuario> ObtemUsuariosAtivosPorNome(string nome)
        {
            return ObterSomente(x => x.PessoaFisica.Nome.Contains(nome) && x.UsuarioID != BaseEntity.UsuarioSistemaID && x.SituacaoUsuarioID == ESituacao.ATIVO);
        }

        private IQueryable<Usuario> ObterUsuariosAtivos()
        {
            return ObterSomente(x => x.SituacaoUsuarioID == ESituacao.ATIVO && x.UsuarioID != BaseEntity.UsuarioSistemaID);
        }

        public IQueryable<Usuario> ObterUsuariosLotadosEmAreasAtivas()
        {
            return ObterUsuariosAtivos().Where(x => x.PessoaFisica.PessoasAreas.Any(a => a.Area.SituacaoValorID == ESituacaoArea.ATIVA && !a.DataFinal.HasValue));
        }

        public IQueryable<Usuario> ObterUsuariosColaboradoresAtivos()
        {
            return ObterUsuariosAtivos().Where(x => x.PessoaFisica.Colaboradores.Any(c => c.SituacaoValorID == ESituacaoColaborador.ATIVO));
        }

        public IQueryable<Usuario> ObterUsuariosAtivosDaEmpresaGrupoAcesso(int pessoaJuridicaID)
        {
            return ObterSomente(x => x.SituacaoUsuarioID == ESituacao.ATIVO && x.UsuarioGrupoAcessoPerfils.Any(t => t.SituacaoID == ESituacao.ATIVO && t.GrupoAcessoPerfil.GrupoAcesso.PessoaJuridicaID == pessoaJuridicaID));
        }

        public IQueryable<Usuario> ObterUsuariosComDocumentoPendenteDeAssinaturaNoProcessoAI()
        {
            return ObterSomente(x => x.ControleDeAssinaturas.Any(c => c.SituacaoValorID == ESituacao.ATIVO && c.DataAssinatura == null && c.Documento.SituacaoValorID == ESituacaoProcessoAdmDocumento.ATIVO && c.Documento.Processo.ProcessosAutoInfracao.Any()));
        }

        public IQueryable<Usuario> ObterUsuariosQueClassificaramTarefa()
        {
            return ObterSomente(x => x.TerefaClassificacoes.Any());
        }

        public IQueryable<Usuario> ObterUsuariosQueAnotaramTarefa()
        {
            return ObterSomente(x => x.TerefaAnotacoes.Any());
        }

        public Usuario ObterUsuarioPresidenteAtivo()
        {
            return Obter(x => x.SituacaoUsuarioID == ESituacao.ATIVO && x.PessoaFisica.PessoasAreas.Any(a => a.CargoID == (int)ECargo.PRESIDENTE && a.DataFinal == null && a.AreaID == (int)EArea.PRESIDÊNCIA));
        }

        public Usuario ObterUsuarioPorPessoaID(int pessoaID)
        {
            return Obter(x => x.PessoaID == pessoaID && x.SituacaoUsuarioID == ESituacao.ATIVO);
        }

        public Usuario ObterPorCpf(string cpf)
        {
            cpf = cpf.RemoveMascara();

            return Obter(x => x.PessoaFisica.CpfCnpj == cpf);
        }

        public Usuario ObterPorCodigoDaSolicitacaoRedefinicaoDeSenha(Guid codigo)
        {
            return Obter(x => x.UltimaSolicitacaoRedefinicaoDeSenha.Codigo == codigo);
        }

        public bool ExisteUsuarioPorPessoaID(int pessoaID)
        {
            return Existe(x => x.PessoaID == pessoaID);
        }

        public bool ExisteUsuarioNoGrupoAcesso(int pessoaJuridicaID)
        {
            return Existe(x => x.SituacaoUsuarioID == ESituacao.ATIVO && x.UsuarioGrupoAcessoPerfils.Any(t => t.SituacaoID == ESituacao.ATIVO && t.GrupoAcessoPerfil.GrupoAcesso.PessoaJuridicaID == pessoaJuridicaID));
        }

        public bool ExisteUsuarioComEmailInformado(string email)
        {
            return Existe(x => x.Email == email);
        }

        public IEnumerable<Usuario> ObterUsuariosLotadosEmAreasAtivasPorNomeCpfEmail(string nomeCpfEmail)
        {
            nomeCpfEmail = nomeCpfEmail.RemoveMascara();
            return ObterUsuariosLotadosEmAreasAtivas().Where(x => x.PessoaFisica.Nome.ToLower().Contains(nomeCpfEmail.ToLower()) || x.Email.ToLower().Contains(nomeCpfEmail.ToLower()) || x.PessoaFisica.CpfCnpj.StartsWith(nomeCpfEmail)).Take(10);
        }

        public Usuario ObterUsuarioPorEmail(string email)
        {
            return ObterUltimo(x => x.Email == email);
        }

        public List<Usuario> ObterUsuariosAssinadoresDeOficiosProcessoAI()
        {
            return ObterSomente(x => x.ControleDeAssinaturas.Any(c => c.SituacaoValorID == ESituacao.ATIVO && c.Documento.SituacaoValorID == ESituacaoProcessoAdmDocumento.ATIVO && c.Documento.OficiosProcessoAI.Any(o => o.ProcessoAIJulgamento.SituacaoValorID == ESituacaoProcessoAIJulgamento.ATIVO))).ToList();
        }

        public List<Usuario> ObterUsuariosAssinadoresDeDecisoesProcessoAI()
        {
            return ObterSomente(x => x.ControleDeAssinaturas.Any(c => c.SituacaoValorID == ESituacao.ATIVO && c.Documento.SituacaoValorID == ESituacaoProcessoAdmDocumento.ATIVO && c.Documento.DecisoesInstanciasProcessoAI.Any(d => d.SituacaoValorID == ESituacaoProcessoAIJulgamento.ATIVO))).ToList();
        }

        public List<Usuario> ObterUsuariosAssinadoresDeInstrucoesTecnicasProcessoAI()
        {
            return ObterSomente(x => x.ControleDeAssinaturas.Any(c => c.SituacaoValorID == ESituacao.ATIVO && c.Documento.SituacaoValorID == ESituacaoProcessoAdmDocumento.ATIVO && c.Documento.InstrucoesTecnicasProcessoAI.Any())).ToList();
        }

        public IQueryable<Usuario> ObterUsuariosQueCadastraramDocumentoDoProcessoAdmQueEstaoNoControleDePostagem()
        {
            return ObterSomente(x => x.SituacaoUsuarioID == ESituacao.ATIVO && x.DocumentosProcessoAdm.Any(p => p.SituacaoValorID == ESituacaoProcessoAdmDocumento.ATIVO && p.PostagensProcessoAdm.Any()));
        }

        public IQueryable<Usuario> ObterParaGerarRelatorioPostagemPorArea(int areaCadastroID)
        {
            return ObterSomente(x => x.SituacaoUsuarioID == ESituacao.ATIVO && x.DocumentosProcessoAdm.Any(p => p.SituacaoValorID == ESituacaoProcessoAdmDocumento.ATIVO && p.PostagensProcessoAdm.Any(o => o.SituacaoValorID == ESituacaoProcessoAdmPostagem.ATIVO
                && o.SituacaoPostagemValorID == ESituacaoPostagem.INFORMADO_IDENTIFICAÇÃO_AR
                && o.AreaCadastroID == areaCadastroID
                && o.ProcessoAdministrativo.SituacaoValorID == ESituacaoProcessoAdministrativo.ATIVO
                && o.ProcessoAdministrativo.AreaAtualID == areaCadastroID)));
        }
    }
}