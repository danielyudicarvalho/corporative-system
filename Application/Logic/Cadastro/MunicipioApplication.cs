namespace Application.Logic.Cadastro
{
    using Architecture;
    using Domain.Logic.ConstantTypes.Cadastro;
    using Domain.Logic.Entities;
    using Domain.Logic.Entities.Cadastro;
    using Domain.Logic.Interfaces.Repository.Modules.Cadastro.Municipio;
    using global::AutoMapper;
    using Interfaces.Modules.Cadastro;
    using System.Collections.Generic;
    using System.Linq;
    using System.Web.Mvc;
    using ViewModel.Cadastro.Municipio;

    public class MunicipioApplication : BaseApplication<Municipio>, IMunicipioApplication
    {
        private readonly IMunicipioRepository _repository;

        public MunicipioApplication(IMunicipioRepository repository)
        {
            _repository = repository;
        }

        public IEnumerable<SelectListItem> ObterMunicipiosDoMatoGrossoDoSul()
        {
            return _repository.ObterPorUF(EUF.MS).Select(x => new SelectListItem { Value = x.MunicipioID.ToString(), Text = x.Nome });
        }

        public IEnumerable<MunicipioViewModel> ObterPorUnidadeFederativaID(int unidadeFederativaID)
        {
            return Mapper.Map<IEnumerable<MunicipioViewModel>>(_repository.ObterPorUnidadeFederativaID(unidadeFederativaID));
        }

        public IEnumerable<MunicipioViewModel> ObterPorUF(string uf)
        {
            return Mapper.Map<IEnumerable<MunicipioViewModel>>(_repository.ObterPorUF(uf));
        }

        public IEnumerable<MunicipioViewModel> ObterPorUF(EUF uf)
        {
            return Mapper.Map<IEnumerable<MunicipioViewModel>>(_repository.ObterPorUF(uf));
        }

        public IList<SelectListItem> ObterPorUFSelectListItens(EUF uf)
        {
            return _repository.ObterPorUF(uf).ToList().Select(x => new SelectListItem { Text = x.Descricao, Value = x.MunicipioID.ToString() }).ToList();
        }

        public List<Select2> ObterPorUFSelect2(EUF uf)
        {
            return ObterPorUF(uf).Select(m => new Select2(m.MunicipioID, m.Nome)).ToList();
        }

        public List<MunicipioViewModel> ObterMunicipiosOrigemDeslocamentoTerrestre()
        {
            return Mapper.Map<List<MunicipioViewModel>>(_repository.ObterMunicipiosOrigemDeslocamentoTerrestre());
        }

        public List<MunicipioViewModel> ObterMunicipiosDestinoDeslocamentoTerrestre()
        {
            return Mapper.Map<List<MunicipioViewModel>>(_repository.ObterMunicipiosDestinoDeslocamentoTerrestre());
        }

        public IEnumerable<MunicipioViewModel> ObterPorAreaPai(int areaPaiID)
        {
            return Mapper.Map<IEnumerable<MunicipioViewModel>>(_repository.ObterPorAreaPai(areaPaiID));
        }

        public MunicipioViewModel ObterPorCodigoGalera(int id)
        {
            return Mapper.Map<MunicipioViewModel>(_repository.ObterPorCodigoGalera(id));
        }

        public MunicipioViewModel ObterPorID(int id)
        {
            return Mapper.Map<MunicipioViewModel>(_repository.ObterPorID(id));
        }

        public bool PertenceAoMatoGrossoDoSul(int id)
        {
            return _repository.PertenceAoMatoGrossoDoSul(id);
        }

        public IEnumerable<MunicipioViewModel> ObterMunicipiosUtilizadosNaArea()
        {
            return Mapper.Map<IEnumerable<MunicipioViewModel>>(_repository.ObterMunicipiosUtilizadosNaArea());
        }

        public int TotalMunicipiosSincronizacaoMobile()
        {
            return _repository.TotalMunicipiosSincronizacaoMobile();
        }

        public List<MunicipioViewModel> ObterMunicipiosSincronizacaoMobileComIdMaiorQue(int municipioID, int quantidadeMaximaRegistros)
        {
            return Mapper.Map<List<MunicipioViewModel>>(_repository.ObterMunicipiosSincronizacaoMobileComIdMaiorQue(municipioID, quantidadeMaximaRegistros));
        }
    }
}