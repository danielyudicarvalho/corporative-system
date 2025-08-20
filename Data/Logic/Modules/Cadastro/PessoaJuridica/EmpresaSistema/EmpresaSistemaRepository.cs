namespace Data.Logic.Modules.Cadastro.PessoaJuridica.EmpresaSistema
{
    using Architecture;
    using Commons.Log;
    using Commons.Util;
    using Context;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.Cadastro;
    using Domain.Logic.ConstantTypes.Financeiro;
    using Domain.Logic.Entities.Cadastro.PJ.Empresa;
    using Domain.Logic.Interfaces.Repository.Modules.Cadastro.PessoaJuridica.EmpresaSistema;
    using LinqKit;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Linq.Expressions;

    public class EmpresaSistemaRepository : BaseRepositorio<EmpresaSistema, ECreaContext>, IEmpresaSistemaRepository
    {
        public bool ExisteEmpresaComID(int empresaID)
        {
            return Existe(x => x.PessoaID == empresaID);
        }

        public EmpresaSistema ObterEmpresaPorID(int empresaID)
        {
            return Obter(x => x.PessoaID == empresaID);
        }

        public EmpresaSistema ObterAtivaPorCnpj(string cnpj)
        {
            cnpj = cnpj.RemoveMascara();

            return ObterUltimo(x => x.SituacaoEmpresaSistemaValorID == ESituacaoEmpresaSistema.ATIVA && x.CpfCnpj == cnpj);
        }

        public EmpresaSistema ObterPorCnpj(string cnpj)
        {
            cnpj = cnpj.RemoveMascara();

            return Obter(x => x.CpfCnpj == cnpj);
        }

        public IQueryable<EmpresaSistema> ObterTodasGeracaoAnuidade(int exercicio, int empresaSistemaID, int quantidadeMaximaRegistros)
        {
            var tipo = ETipoRestricao.Decisão_Judicial________Impede_cobrança_Anuidade.ToInt32();

            Expression<Func<EmpresaSistema, bool>> predicado = c => true;
            predicado = predicado.And(x => new[] { ETipoEmpresa.Empresa_Especial_no_Sistema_CREA__CONFEA, ETipoEmpresa.Empresa_Privada___Empresa_do_Sistema_CREA__CONFEA }.Contains(x.TipoEmpresaValorID));
            predicado = predicado.And(x => new[] { ETipoEmpresaSistema.REGISTRO_NORMAL, ETipoEmpresaSistema.REGISTRO_ESPECIAL }.Contains(x.TipoEmpresaSistemaValorID));
            predicado = predicado.And(x => !x.Restricoes.Any(r => r.Tipos.Any(rt => rt.ValorID == tipo) && r.SituacaoValorID == ESituacaoRestricao.ATIVO));
            predicado = predicado.And(x => x.Enderecos.Any(e => e.SituacaoValorID == ESituacaoEndereco.ATIVO && e.TipoEnderecoValorID == ETipoEndereco.CORRESPONDÊNCIA));
            predicado = predicado.And(x => x.SituacaoEmpresaSistemaValorID == ESituacaoEmpresaSistema.ATIVA);
            predicado = predicado.And(x => !x.AnuidadesEmpresa.Any(a => a.Ano == exercicio && a.SituacaoValorID == ESituacaoAnuidade.ATIVA));
            predicado = predicado.And(x => (x.AnuidadesEmpresa.Any(a => a.Ano == exercicio - 1 && a.SituacaoValorID == ESituacaoAnuidade.ATIVA && a.TotalParcelas == a.TotalParcelasPagas && a.TotalParcelasPagas > 0 && a.Parcelas.Where(p => p.SituacaoValorID == ESituacaoAnuidade.ATIVA).All(p => p.DataPagamento.HasValue && p.ValorPago > 0)))
            
            || (x.AnuidadesEmpresa.Any(a => a.Ano == exercicio - 1 && a.SituacaoValorID == ESituacaoAnuidade.ATIVA && a.TotalParcelasPagas == 0 ) && x.AnuidadesEmpresa.Any(a => a.Ano == exercicio - 2 && a.SituacaoValorID == ESituacaoAnuidade.ATIVA && a.TotalParcelasPagas == a.TotalParcelas))

            || (x.AnuidadesEmpresa.Any(a => a.Ano == exercicio - 1 && a.SituacaoValorID == ESituacaoAnuidade.ATIVA
                                                    && a.TotalParcelasPagas < a.TotalParcelas && a.TotalParcelasPagas > 0 && !a.Parcelas.Any(p => p.SituacaoValorID == ESituacaoAnuidade.ATIVA && !p.DataPagamento.HasValue && p.DataVencimento < DateTime.Today))));
            predicado = predicado.And(x => x.PessoaID > empresaSistemaID);

            return ObterUtlilizandoPredicadoPaginandoCrescente(predicado, x => x.PessoaID, 0, quantidadeMaximaRegistros);
        }

        public IQueryable<EmpresaSistema> ObterEmpresasParaGerarDividaAutomatica(int exercicio)
        {
            var tipo = ETipoRestricao.Decisão_Judicial________Impede_cobrança_Anuidade.ToInt32();

            return ObterSomente(x =>
                (x.SituacaoEmpresaSistemaValorID == ESituacaoEmpresaSistema.ATIVA || x.AnuidadesEmpresa.Any(a => a.SituacaoValorID == ESituacaoAnuidade.ATIVA && a.TipoAnuidadeValorID == ETipoAnuidade.Primeira_Anuidade && a.TotalParcelas != a.TotalParcelasPagas))
                && !x.Restricoes.Any(r => r.Tipos.Any(rt => rt.ValorID == tipo) && r.SituacaoValorID == ESituacaoRestricao.ATIVO)
                && (!x.DataValidadeVisto.HasValue || x.DataValidadeVisto.Value.Year >= exercicio)
                && new[] { ETipoEmpresaSistema.REGISTRO_NORMAL, ETipoEmpresaSistema.REGISTRO_ESPECIAL }.Contains(x.TipoEmpresaSistemaValorID)
                && new[] { ETipoEmpresa.Empresa_Especial_no_Sistema_CREA__CONFEA, ETipoEmpresa.Empresa_Privada___Empresa_do_Sistema_CREA__CONFEA }.Contains(x.TipoEmpresaValorID)
                && !x.AnuidadesEmpresa.Any(a => a.SituacaoValorID == ESituacaoAnuidade.ATIVA && a.Ano == exercicio));

        }

        public IEnumerable<EmpresaSistema> ObterEmpresasSincronizacaoMobileComIdMaiorQue(int empresaID, int quantidadeMaximaRegistros)
        {
            return ObterSomentePaginando(x => x.SituacaoEmpresaSistemaValorID == ESituacaoEmpresaSistema.ATIVA && x.PessoaID > empresaID, x => x.PessoaID, 0, quantidadeMaximaRegistros);
        }

        public int TotalEmpresasSincronizacaoMobile()
        {
            return ContarSomente(x => x.SituacaoEmpresaSistemaValorID == ESituacaoEmpresaSistema.ATIVA);
        }

        public IQueryable<EmpresaSistema> ObterPorIds(List<int> ids)
        {
            return ObterSomente(x => ids.Any(id => id == x.PessoaID));
        }

        public bool ExistePorEmpresaSistemaID(int empresaSistemaID)
        {
            return Existe(x => x.PessoaID == empresaSistemaID);
        }

        public bool ExistePorCnpj(string cnpj)
        {
            cnpj = cnpj.RemoveMascara();
            return Existe(x => x.CpfCnpj == cnpj);
        }

        public IQueryable<EmpresaSistema> ObterTodosPorNomeOuCnpjOuNumeroRegistroOuNumeroVisto(string parametro)
        {
            parametro = parametro.RemoveMascara();
            return ObterSomente(ps => ps.CpfCnpj.StartsWith(parametro) || ps.Nome.ToLower().Contains(parametro.ToLower()) || ps.RazaoSocial.ToLower().Contains(parametro.ToLower()) || ps.NumeroRegistro.Contains(parametro) || ps.NumeroVisto.Contains(parametro));
        }

        public IQueryable<EmpresaSistema> ObterEmpresasEmQueProfissionalEhQuadroTecnico(int profissionalID)
        {
            return ObterSomente(x => x.SituacaoEmpresaSistemaValorID == ESituacaoEmpresaSistema.ATIVA
                                     && x.ProfissionaisQuadroTecnico.Any(q =>
                                            q.SituacaoValorID == ESituacao.ATIVO && q.DataFinal == null &&
                                                 q.ProfissionalPessoaID == profissionalID));
        }

        public IQueryable<EmpresaSistema> ObterTodasEmpresasQueProfissionalEhOuJaFoiQuadroTecnico(int profissionalID)
        {
            return ObterSomente(x =>
                                      x.ProfissionaisQuadroTecnico.Any(q =>
                                         q.SituacaoValorID != ESituacao.CANCELADO &&
                                         q.ProfissionalPessoaID == profissionalID));
        }

        public List<EmpresaSistema> ObterPaginacaoComSql(string sql, string ordenacao, int inicioPesquisa, int quantidadeRegistros)
        {
            try
            {
                return context.EmpresaSistema.SqlQuery(PaginacaoSqlQuery(sql, ordenacao, inicioPesquisa, quantidadeRegistros)).ToList();
            }
            catch (Exception ex)
            {
                new NLogLogger().Error(ex);
                return new List<EmpresaSistema>();
            }
        }
    }
}