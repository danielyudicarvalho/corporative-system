namespace Repository.Logic.Modules.Cadastro
{
    using Architecture;
    using Context;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.Cadastro;
    using Domain.Logic.Entities.Cadastro;
    using ICadastro;
    using System.Linq;

    public class MunicipioRepository : RepositorioGenerico<Municipio, CadastroContext>, IMunicipioRepository
    {
        public Municipio ObterPorUFNomeMunicipioCorreio(string uf, string nomeMunicipio)
        {
            uf = uf ?? uf.ToUpper();
            if (nomeMunicipio.Contains("("))
            {
                var splitNome = nomeMunicipio.Split('(');
                nomeMunicipio = splitNome[1].Replace(")", string.Empty);
            }

            return ObterUltimo(x => x.UnidadeFederativa.UF == uf && x.Nome.ToLower().Trim() == nomeMunicipio.ToLower().Trim());
        }

        public IQueryable<Municipio> ObterMunicipiosComCurriculos()
        {
            return ObterSomente(x => x.UnidadeFederativaID == (int)EUF.MS && x.Enderecos.Any(e => e.SituacaoValorID == ESituacaoEndereco.ATIVO && e.Curriculos.Any(u => u.AutorizadoDivulgacao && u.ProfissionalSistema.SituacaoProfissionalValorID == ESituacaoProfissionalSistema.ATIVO)));
        }
    }
}