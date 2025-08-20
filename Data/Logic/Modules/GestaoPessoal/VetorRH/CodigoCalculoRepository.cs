namespace Data.Logic.Modules.GestaoPessoal.VetorRH
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using Commons.Log;
    using Architecture;
    using Context;
    using Domain.Logic.Entities.GestaoPessoal.VetorRH;
    using Domain.Logic.Interfaces.Repository.Modules.GestaoPessoal.VetorRH;
    public class CodigoCalculoRepository : BaseRepositorio<CodigoCalculo,VetorRHContext>, ICodigoCalculoRepository
    {
        public IEnumerable<CodigoCalculo> ObterCodigoCalculo(string cpf)
        {

            try
            {

                var str = " SELECT periodoPag.codcal, periodoPag.tipcal, periodoPag.datpag, periodoPag.numemp, periodoPag.perref "
                          + " FROM[vetorh].[r034fun] funcionario "
                          + " INNER JOIN[vetorh].[r046ver] contraCheque ON contraCheque.numemp = funcionario.numemp "
                          + " AND contraCheque.tipcol = funcionario.tipcol "
                          + " AND contraCheque.numcad = funcionario.numcad "
                          + " INNER JOIN[vetorh].[r044cal] periodoPag ON periodoPag.numemp = contraCheque.numemp "
                          + " AND periodoPag.codcal = contraCheque.codcal "
                          + $" WHERE funcionario.numcpf = {cpf} "
                          + " AND contraCheque.codeve NOT IN(720, 729) "
                          + " AND periodoPag.tipcal <> 12 "
                          + " GROUP BY periodoPag.codcal, "
                          + " periodoPag.tipcal, "
                          + " periodoPag.datpag, "
                          + " periodoPag.numemp, "
                          + " periodoPag.perref ";

                return context.CodigoCalculo.SqlQuery(str).ToList();

            }
            catch (Exception e)
            {
                new NLogLogger().Error(e);
                return null;
            }
        }
    }
}
