namespace Repository.Logic.Modules.Cadastro
{
    using Architecture;
    using Commons.Log;
    using Context;
    using Domain.Logic.Entities.Cadastro.PJ.Empresa;
    using ICadastro;
    using System;

    public class EmpresaSistemaRepository : RepositorioGenerico<EmpresaSistema, CadastroContext>, IEmpresaSistemaRepository
    {
        public long ObterNovoNumeroRegistro()
        {
            try
            {
                var rawQuery = context.Database.SqlQuery<long>("SELECT NEXT VALUE FOR dbo.SequenciaNumeroRegistroEmpresa;");
                var task = rawQuery.SingleAsync();
                var nextVal = task.Result;

                return nextVal;
            }
            catch (Exception ex)
            {
                new NLogLogger().Error(ex);
                return 0;
            }
        }

        public long ObterNovoNumeroVisto()
        {
            try
            {
                var rawQuery = context.Database.SqlQuery<long>("SELECT NEXT VALUE FOR dbo.SequenciaNumeroVistoEmpresa;");
                var task = rawQuery.SingleAsync();
                var nextVal = task.Result;

                return nextVal;
            }
            catch (Exception ex)
            {
                new NLogLogger().Error(ex);
                return 0;
            }
        }

        public bool InserirEmpresa(EmpresaSistema empresa)
        {
            try
            {
                var sql = $@"INSERT INTO dbo.EmpresaSistema (PessoaID, NumeroRegistro, NumeroVisto, NumeroRegistroOrigem, UFRegistroOrigemID, Pontuacao, Restricao, DataEmissaoVisto, DataValidadeVisto, TipoEmpresaSistemaValorID, SituacaoEmpresaSistemaValorID, DataRegistro) 
                    VALUES ({empresa.PessoaID}, {FormataParametro(empresa.NumeroRegistro)}, {FormataParametro(empresa.NumeroVisto)}, {FormataParametro(empresa.NumeroRegistroOrigem)},{(empresa.UFRegistroOrigemID == null ? "NULL" : ((int)empresa.UFRegistroOrigemID).ToString())}, {(!empresa.Pontuacao.HasValue ? "NULL" : empresa.Pontuacao.Value.ToString())}, {FormataParametro(empresa.Restricao)}, {(!empresa.DataEmissaoVisto.HasValue ? "NULL" : $"DATEFROMPARTS({empresa.DataEmissaoVisto.Value.Year}, {empresa.DataEmissaoVisto.Value.Month}, {empresa.DataEmissaoVisto.Value.Day})")}, {(!empresa.DataValidadeVisto.HasValue ? "NULL" : $"DATEFROMPARTS({empresa.DataValidadeVisto.Value.Year}, {empresa.DataValidadeVisto.Value.Month}, {empresa.DataValidadeVisto.Value.Day})")}, {(int)empresa.TipoEmpresaSistemaValorID}, {(int)empresa.SituacaoEmpresaSistemaValorID}, GETDATE())";

                return context.Database.ExecuteSqlCommand(sql) == 1;
            }
            catch (Exception ex)
            {
                new NLogLogger().Error(ex);
                return false;
            }
        }

        private string FormataParametro(string parametro)
        {
            return !string.IsNullOrEmpty(parametro) ? $"'{parametro}'" : "NULL";
        }
    }
}