namespace Data.Logic.Modules.SistemaLegado.Portal
{
    using System.Threading.Tasks;
    using Commons.Log;
    using Commons.Util;
    using System;
    using Architecture;
    using Context;
    using Domain.Logic.Entities.Legado.Portal;
    using Domain.Logic.Interfaces.Repository.Modules.SistemaLegado.Portal;
    public class UsuarioPortalLegadoRepository : BaseRepositorio<UsuarioPortalLegado,SistemaLegadoPortalContext>, IUsuarioPortalLegadoRepository
    {
        public bool Existe(string cpfCnpj)
        {
            cpfCnpj = cpfCnpj.RemoveMascara();

            return Existe(x => x.CpfCnpj == cpfCnpj);
        }

        public bool ResetSenhaPadrao(string cpfCnpj)
        {
            cpfCnpj = cpfCnpj.RemoveMascara();

            string sql = $" update wt_users set password = '81dc9bdb52d04dc20036dbd8313ed055' where question2 = '{cpfCnpj}' ";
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

        public UsuarioPortalLegado ObterPorCpfCnpj(string cpfCnpj)
        {
            cpfCnpj = cpfCnpj.RemoveMascara();

            return Obter(x => x.CpfCnpj == cpfCnpj);
        }
    }
}
