namespace Application.Interfaces.Modules.Cadastro
{
    using Architecture;
    using Domain.Logic.ConstantTypes.Cadastro;
    using Domain.Logic.Entities;
    using Domain.Logic.Entities.Cadastro;
    using System.Collections.Generic;
    using System.Web.Mvc;
    using ViewModel.Cadastro.Municipio;

    public interface IMunicipioApplication : IBaseApplication<Municipio>
    {
        IEnumerable<SelectListItem> ObterMunicipiosDoMatoGrossoDoSul();
        IEnumerable<MunicipioViewModel> ObterPorUnidadeFederativaID(int unidadeFederativaID);
        IEnumerable<MunicipioViewModel> ObterPorUF(string uf);
        IEnumerable<MunicipioViewModel> ObterPorUF(EUF uf);
        IList<SelectListItem> ObterPorUFSelectListItens(EUF uf);
        IEnumerable<MunicipioViewModel> ObterPorAreaPai(int areaPaiID);
        MunicipioViewModel ObterPorCodigoGalera(int id);
        MunicipioViewModel ObterPorID(int id);
        bool PertenceAoMatoGrossoDoSul(int id);
        IEnumerable<MunicipioViewModel> ObterMunicipiosUtilizadosNaArea();
        List<Select2> ObterPorUFSelect2(EUF uf);
        List<MunicipioViewModel> ObterMunicipiosOrigemDeslocamentoTerrestre();
        List<MunicipioViewModel> ObterMunicipiosDestinoDeslocamentoTerrestre();
        int TotalMunicipiosSincronizacaoMobile();
        List<MunicipioViewModel> ObterMunicipiosSincronizacaoMobileComIdMaiorQue(int municipioID, int quantidadeMaximaRegistros);
    }
}