using System;
using System.Collections.Generic;
using System.Linq;
using Commons.Log;
using Domain.Logic.Entities.Administracao;
using Domain.Logic.Entities.Fiscalizacao.Comunicado;
using Repository.Architecture;
using Repository.Logic.Context;
using Repository.Logic.Modules.IFiscalizacao.Comunicado;

namespace Repository.Logic.Modules.Fiscalizacao.Comunicado
{
    public class ComunicadoFiscalizacaoRepository : RepositorioGenerico<ComunicadoFiscalizacao,FiscalizacaoContext>, IComunicadoFiscalizacaoRepository
    {
        public bool InserirComunidado(ComunicadoFiscalizacao entidade)
        {
            try
            {
              
                if (entidade.AreasModalidade.Any())
                {
                    var areas = entidade.AreasModalidade;
                    entidade.AreasModalidade = new List<Area>();
                    foreach (var area in areas)
                        entidade.AreasModalidade.Add(context.Area.First(x => x.AreaID == area.AreaID));
                }

                dbSet.Add(entidade);

                return SalvarAlteracoes();
            }
            catch (Exception ex)
            {
                new NLogLogger().Error(ex);
                return false;
            }
        }

    }
}
