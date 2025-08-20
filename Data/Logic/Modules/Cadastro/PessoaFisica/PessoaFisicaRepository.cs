namespace Data.Logic.Modules.Cadastro.PessoaFisica
{
    using Architecture;
    using Commons.Log;
    using Commons.Util;
    using Context;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.Administracao;
    using Domain.Logic.Entities.Cadastro.PF;
    using Domain.Logic.Interfaces.Repository.Modules.Cadastro.PessoaFisica;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using static System.DateTime;
    public class PessoaFisicaRepository : BaseRepositorio<PessoaFisica, ECreaContext>, IPessoaFisicaRepository
    {
        public bool ExisteEmailCadastradoParaPessoaDiferente(string email, int pessoaID)
        {
            return Existe(x => x.Email.Equals(email) && x.PessoaID != pessoaID);
        }

        public PessoaFisica ObterPorEmail(string email, int pessoaID)
        {
            return ObterUltimo(x => x.Email.Equals(email) && x.PessoaID != pessoaID);
        }

        public IQueryable<PessoaFisica> ObterPorCpfOuNome(string cpfOuNome)
        {
            cpfOuNome = cpfOuNome.RemoveMascara();
            return ObterSomente(x => x.CpfCnpj.StartsWith(cpfOuNome) || x.Nome.Contains(cpfOuNome));
        }

        public IEnumerable<PessoaFisica> ObterPessoasAgentesFiscaisAtivos()
        {
            return ObterSomente(x => x.SituacaoValorID == ESituacaoPessoa.ATIVO && x.PessoasAreas.Any(a => a.CargoID == (int)ECargo.AGENTE_FISCAL && a.Cargo.SituacaoValorID == ESituacaoCargo.ATIVO && a.DataInicio <= Today && a.DataFinal == null));
        }

        public IQueryable<PessoaFisica> ObterFiscaisQuePreencheramFichaDeVisita()
        {
            return ObterSomente(x => x.FichasDeVisitasFiscalizadas.Any()).OrderBy(u => u.Nome);
        }

        public PessoaFisica ObterPorAreaECargoValido(int areaID, int cargoID)
        {
            return ObterUltimo(x =>
                x.PessoasAreas.Any(pa => pa.CargoID == cargoID && pa.AreaID == areaID && pa.DataFinal == null));
        }

        public List<PessoaFisica> ObterPaginacaoComSql(string sql, string ordenacao, int inicioPesquisa, int quantidadeRegistros)
        {
            try
            {
                return context.PessoaFisica.SqlQuery(PaginacaoSqlQuery(sql, ordenacao, inicioPesquisa, quantidadeRegistros)).ToList();
            }
            catch (Exception ex)
            {
                new NLogLogger().Error(ex);
                return new List<PessoaFisica>();
            }
        }

        public IQueryable<PessoaFisica> ObterAvaliadores()
        {
            return ObterSomente(x => x.Avaliadores.Any()).OrderBy(x => x.Nome);
        }

        public IQueryable<PessoaFisica> ObterAvaliados()
        {
            return ObterSomente(x => x.Avaliados.Any()).OrderBy(x => x.Nome);
        }

        public IQueryable<PessoaFisica> ObterAniverssariantesDoMes()
        {
            return ObterSomente(x => x.PessoasAreas.Any(u => u.DataFinal == null && u.CargoID != null) && x.DataNascimento.HasValue && x.DataNascimento.Value.Month == Today.Month && x.SituacaoValorID == ESituacaoPessoa.ATIVO).OrderBy(x => x.DataNascimento.Value.Day);
        }

        public IQueryable<PessoaFisica> ObterPessoaPorNome(string nome, int qtdRegistros)
        {
            return ObterSomente(x => x.SituacaoValorID == ESituacaoPessoa.ATIVO && x.Nome.StartsWith(nome))
                .Take(qtdRegistros);
        }

        public IQueryable<PessoaFisica> ObterPessoasPorNome(string nome)
        {
            return ObterSomente(x => x.Nome.Contains(nome)).Take(10).OrderBy(p => p.Nome);
        }

        public IQueryable<PessoaFisica> ObterPessoasPorEmail(string email)
        {
            return ObterSomente(x => x.Email.StartsWith(email)).Take(10).OrderBy(p => p.Email);
        }
    }
}