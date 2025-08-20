namespace Repository.Logic.Modules.Cadastro
{
    using Architecture;
    using Commons.Log;
    using Context;
    using Domain.Logic.Entities.Cadastro.PF.Profissional;
    using Domain.Logic.ConstantTypes.Administracao;
    using ICadastro;
    using System;
    using System.Linq;
    public class ProfissionalSistemaRepository : RepositorioGenerico<ProfissionalSistema, CadastroContext>, IProfissionalSistemaRepository
    {

        public ProfissionalSistema ObterCoordenadorOuCoordenadorAdjuntoEmExercicio(int areaID)
        {
            var coordenador = ObterUltimo(x => x.PessoasAreas.Any(pa => !pa.DataFinal.HasValue && pa.CargoID == (int)ECargo.COORDENADOR && pa.AreaID == areaID));
            if (coordenador != null) return coordenador;

            return ObterUltimo(x => x.PessoasAreas.Any(pa => !pa.DataFinal.HasValue && pa.CargoID == (int)ECargo.COORDENADOR_ADJUNTO && pa.AreaID == areaID));
        }

        public long ObterNovoNumeroRegistro()
        {
            try
            {
                var rawQuery = context.Database.SqlQuery<long>("SELECT NEXT VALUE FOR dbo.SequenciaNumeroRegistro;");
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
                var rawQuery = context.Database.SqlQuery<long>("SELECT NEXT VALUE FOR dbo.SequenciaNumeroVisto;");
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

        public bool InserirProfissional(ProfissionalSistema profissional)
        {
            try
            {
                var sql = $@"INSERT INTO [dbo].[ProfissionalSistema] (PessoaID, NumeroRegistro, NumeroVisto, Pontuacao, RegistroNacionalProfissional, UFRegistroID, SituacaoProfissionalValorID, DataRegistro, TeveDescontoPrimeiroRegistro)
                    VALUES ({profissional.PessoaID}, '{profissional.NumeroRegistro}', {FormataParametro(profissional.NumeroVisto)}, '{profissional.Pontuacao}', {FormataParametro(profissional.RegistroNacionalProfissional)}, {(int)profissional.UFRegistroID}, {(int)profissional.SituacaoProfissionalValorID}, GETDATE(), {(profissional.TeveDescontoPrimeiroRegistro ? 1 : 0)})";
                var rawQuery = context.Database.ExecuteSqlCommandAsync(sql);
                var task = rawQuery.Result;

                return task == 1;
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