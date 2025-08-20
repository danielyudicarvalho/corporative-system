namespace Repository.Logic.MySql.Repository
{
    using Commons.Log;
    using Domain.Logic.Entities.Galera;
    using System;
    using System.Collections.Generic;

    public class ProfissionalRepository
    {
        public List<ProfissionalSistemaLegado> ObterTodos()
        {
            var lista = new List<ProfissionalSistemaLegado>();
            try
            {
                ClienteMySql<ProfissionalSistemaLegado> t = new ClienteMySql<ProfissionalSistemaLegado>("galerainformatica", "10.100.100.250", "eCrea", "1dejulho");
                const string sql = @"SELECT dd.* FROM galerainformatica.ddono001 as dd limit 1000; ";

                t.CarregarDados(sql);
                lista = t.Lista;
            }
            catch (Exception ex)
            {
                new NLogLogger().Error(ex);
            }
            return lista;
        }
    }
}
