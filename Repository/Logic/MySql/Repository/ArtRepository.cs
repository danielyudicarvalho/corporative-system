namespace Repository.Logic.MySql.Repository
{
    using Commons.Log;
    using Domain.Logic.Entities.Galera;
    using System;
    using System.Collections.Generic;

    public class ArtRepository
    {
        public List<ArtWebGaleraPoco> ObterTodos()
        {
            var lista = new List<ArtWebGaleraPoco>();
            try
            {
                var t = new ClienteMySql<ArtWebGaleraPoco>("galerainformatica", "10.100.100.250", "eCrea", "1dejulho");
                const string sql = @"SELECT a.* FROM galerainformatica.art as a limit 1000; ";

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
