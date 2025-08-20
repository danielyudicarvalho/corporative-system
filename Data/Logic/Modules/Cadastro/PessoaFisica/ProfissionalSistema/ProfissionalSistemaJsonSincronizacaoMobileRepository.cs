namespace Data.Logic.Modules.Cadastro.PessoaFisica.ProfissionalSistema
{
    using Architecture;
    using Commons.Log;
    using Context;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.Entities.Cadastro.PF.Profissional.SincronizacaoMobile;
    using Domain.Logic.Interfaces.Repository.Modules.Cadastro.PessoaFisica.ProfissionalSistema;
    using System;
    using System.Collections.Generic;
    using System.Linq;

    public class ProfissionalSistemaJsonSincronizacaoMobileRepository : BaseRepositorio<ProfissionalSistemaJsonSincronizacaoMobile, ECreaJsonContext>, IProfissionalSistemaJsonSincronizacaoMobileRepository
    {
        public int ObterTotalProfissionaisSincronizacaoMobile()
        {
            return ContarSomente(x => x.SituacaoValorID == ESituacaoProfissionalSistemaJsonSincronizacaoMobile.ATIVO);
        }

        public List<ProfissionalSistemaJsonSincronizacaoMobile> ObterProfissionaisSincronizacaoMobile(int quantidadeMaximaRegistros, int profissionalSistemaJsonSincronizacaoMobileID)
        {
            var profissionais = ObterSomentePaginando(x => x.ProfissionalSistemaJsonSincronizacaoMobileID > profissionalSistemaJsonSincronizacaoMobileID && x.SituacaoValorID == ESituacaoProfissionalSistemaJsonSincronizacaoMobile.ATIVO, x => x.ProfissionalSistemaJsonSincronizacaoMobileID, 0, quantidadeMaximaRegistros).ToList();

            return profissionais;
        }

        public List<ProfissionalSistemaJsonSincronizacaoMobile> ObterProfissionaisParaCancelarJson()
        {
            try
            {
                return context.ProfissionalSistemaJsonSincronizacaoMobile.SqlQuery($@"SELECT json.*
                    FROM dbo.ProfissionalSistemaJsonSincronizacaoMobile json 
	                    JOIN eCreaPRD.dbo.ProfissionalSistema profissional ON profissional.PessoaID = json.ProfissionalSistemaID
                    WHERE profissional.SituacaoProfissionalValorID <> 21 AND json.SituacaoValorID = 21").ToList();
            }
            catch (Exception ex)
            {
                new NLogLogger().Error(ex);
                return new List<ProfissionalSistemaJsonSincronizacaoMobile>();
            }
        }
    }
}