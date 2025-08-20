namespace Repository.Logic.Modules.Galera
{
    using System;
    using System.Threading.Tasks;
    using Commons.Log;
    using Architecture;
    using Context;
    using Domain.Logic.Entities.Galera;
    using IGalera;
    public class ProfissionalGaleraRepository : RepositorioGenerico<ProfissionalSistemaLegado, GaleraInformaticaaContext>, IProfissionalGaleraRepository
    {
        public bool GerarAcesso(ProfissionalSistemaLegado profissional)
        {
            string sql = "UPDATE ddono001 SET senha = '" + profissional.Senha + "', dte1 = '" + profissional.DataValidadeAnuidade.ToString("yyyy-MM-dd") + "'"+" where cpf = '" + profissional.CPF + "'";
            try
            {
                Task<int> rawQuery = context.Database.ExecuteSqlCommandAsync(sql);
                int task = rawQuery.Result;
                return task > 0;
            }
            catch (Exception ex)
            {
                new NLogLogger().Error(ex);
                return false;
            }
        }

    }
}