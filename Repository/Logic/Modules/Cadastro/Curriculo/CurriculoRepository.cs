namespace Repository.Logic.Modules.Cadastro.Curriculo
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using Domain.Logic.ConstantTypes;
    using Architecture;
    using Context;
    using Repository.Logic.Modules.ICadastro.Curriculo;
    using Domain.Logic.Entities.Cadastro.Curriculo;
    public class CurriculoRepository : RepositorioGenerico<Curriculo, CadastroContext>, ICurriculoRepository
    {
        public IEnumerable<Curriculo> ObterCurriculosValidosParaDivulgacao(int municipioID, int tituloProfissionalID)
        {
            return ObterSomente(x => x.AutorizadoDivulgacao &&
                                     x.ProfissionalSistema.SituacaoProfissionalValorID == ESituacaoProfissionalSistema.ATIVO &&
                                     x.Enderecos.Any(e => e.MunicipioID == municipioID) &&
                                     x.ProfissionalSistema
                                         .Titulos // existe válidos
                                         .Any(t => 
                                             t.TituloProfissionalID == tituloProfissionalID &&
                                             t.SituacaoValorID == ESituacaoProfissionalTitulo.ATIVO &&
                                                   (t.DataFim == null || t.DataFim >= DateTime.Today))); 
        }

    }
}
