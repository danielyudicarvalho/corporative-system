namespace Domain.Logic.Services.Administracao.Area
{
    using Architecture;
    using Entities.Administracao;
    using Entities.Autenticacao;
    using Interfaces.Repository.Modules.Administracao;
    using Interfaces.Repository.Modules.GestaoPessoal;
    using Interfaces.Service.Modules.Administracao;
    using Domain.Logic.Interfaces.Repository.Modules.Cadastro.Municipio;
    public partial class AreaService : BaseService<Area>, IAreaService
    {
        private readonly IMunicipioRepository municipioRepository;
        private readonly IColaboradorRepository colaboradorRepository;
        private readonly IAreaRepository repository;
        public AreaService(IAreaRepository repository, IMunicipioRepository municipioRepository, IColaboradorRepository colaboradorRepository) : base(repository)
        {
            this.repository = repository;
            this.municipioRepository = municipioRepository;
            this.colaboradorRepository = colaboradorRepository;
        }

        public Area Cancelar(int areaID, UsuarioLogado usuarioLogado)
        {
            var area = ObterPorID(areaID);
            if (!area.EhValido) return area;

            area.Cancelar(usuarioLogado.UsuarioID);
            if (!area.EhValido) return area;

            if (repository.Atualizar(area))
                area.AdicionarMensagemDeSucesso($"Cancelamento da área {area.Descricao} realizado com sucesso!");
            else
                area.AdicionarQuebraDeRegra($"Não foi possível cancelar a área {area.Descricao}!");

            return area;
        }

        public Area InserirCargo(AreaCargo cargo, UsuarioLogado usuarioLogado)
        {
            var area = ObterPorID(cargo.AreaID);
            if (!area.EhValido) return area;

            area.AdicionarCargo(cargo.CargoID, cargo.QtdMaximaCargo,cargo.CargoPaiID, usuarioLogado.UsuarioID);

            if (!area.EhValido) return area;

            if (repository.Atualizar(area))
                area.AdicionarMensagemDeSucesso("Cargo adicionado com sucesso!");
            else
                area.AdicionarQuebraDeRegra("Não foi possível adicionar o cargo!");

            return area;

        }

        public Area CancelarCargo(int areaID, int cargoID, UsuarioLogado usuarioLogado)
        {
            var area = ObterPorID(areaID);
            if (!area.EhValido) return area;

            area.CancelarCargo(cargoID, usuarioLogado.UsuarioID);

            if (!area.EhValido) return area;

            if (repository.Atualizar(area))
                area.AdicionarMensagemDeSucesso("Cargo cancelado com sucesso!");
            else
                area.AdicionarQuebraDeRegra("Não foi possível cancelar o cargo!");

            return area;
        }

        private Area ObterPorID(int areaID)
        {
            var area = _repository.ObterPorID(areaID);
            if (area != null) return area;

            area = new Area();
            area.AdicionarQuebraDeRegra("Não foi possível obter a área!");
            return area;
        }
        private Area ObterAreaPaiEMunicipio(Area area)
        {
            area.AreaPai = area.AreaPaiID.HasValue ? _repository.ObterPorID(area.AreaPaiID.Value) : null;
            area.Municipio = municipioRepository.ObterPorID(area.MunicipioID);
            return area;
        }
    }
}