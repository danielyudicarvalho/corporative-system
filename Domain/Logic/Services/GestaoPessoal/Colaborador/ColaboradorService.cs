namespace Domain.Logic.Services.GestaoPessoal.Colaborador
{
    using Architecture;
    using Domain.Logic.Entities.Autenticacao;
    using Entities.GestaoPessoal.Colaborador;
    using Interfaces.Repository.Modules.Administracao;
    using Interfaces.Repository.Modules.Cadastro.PessoaFisica;
    using Interfaces.Repository.Modules.GestaoPessoal;
    using Interfaces.Service.Modules.GestaoPessoal.Colaborador;
    using System.Linq;

    public partial class ColaboradorService : BaseService<Colaborador>, IColaboradorService
    {
        private new readonly IColaboradorRepository _repository;
        private readonly IPessoaFisicaRepository _pessoaFisicaRepository;
        private readonly IAreaRepository _areaRepository;
        private readonly ICargoRepository _cargoRepository;

        public ColaboradorService(IColaboradorRepository repository, IPessoaFisicaRepository pessoaFisicaRepository, IAreaRepository areaRepository,
            ICargoRepository cargoRepository) : base(repository)
        {
            _repository = repository;
            _pessoaFisicaRepository = pessoaFisicaRepository;
            _areaRepository = areaRepository;
            _cargoRepository = cargoRepository;
        }

        private Colaborador ObterPessoaFisicaECargo(Colaborador colaborador)
        {
            colaborador.PessoaFisica = _pessoaFisicaRepository.ObterPorID(colaborador.PessoaFisicaID);
            return ObterCargo(colaborador);
        }
        private Colaborador ObterCargo(Colaborador colaborador)
        {
            foreach (var enquadramento in colaborador.Enquadramentos)
            {
                enquadramento.Cargo = _cargoRepository.ObterPorID(enquadramento.CargoID);
            }

            return colaborador;
        }
        private Colaborador VerificaSePessoaFisicaInformadaJaEhColaboradora(Colaborador colaborador)
        {
            if (!_repository.ColaboradorJaFoiCadastrado(colaborador.PessoaFisicaID, colaborador.ColaboradorID)) return colaborador;

            colaborador.AdicionarQuebraDeRegra($"O colaborador {colaborador.PessoaFisica.Nome} já foi cadastrado!");
            return colaborador;
        }
        private Colaborador VerificaSeMatriculaJaFoiUtilizada(Colaborador colaborador)
        {
            if (!colaborador.Matricula.HasValue || !_repository.MatriculaJaFoiUtilizada(colaborador.Matricula.Value, colaborador.ColaboradorID)) return colaborador;

            colaborador.AdicionarQuebraDeRegra($"A matrícula {colaborador.Matricula} já foi utilizada!");
            return colaborador;
        }
        private Colaborador VerificaSeRamaisJaEstaoEmUsoNasAreas(Colaborador colaborador)
        {
            foreach (var lotacao in colaborador.PessoaFisica.PessoasAreasValidas.Where(l => l.RamaisAtivos.Any()))
            {
                foreach (var ramal in lotacao.RamaisAtivos)
                {
                    if (!_areaRepository.ExisteAreaAtivaComRamalAtivo(ramal.Ramal)) continue;

                    colaborador.AdicionarQuebraDeRegra($"O ramal {ramal.Ramal} já está em uso em uma área!");
                }
            }

            return colaborador;
        }
        private Colaborador ObterPorID(int colaboradorID)
        {
            var colaborador = _repository.ObterPorID(colaboradorID);
            if (colaborador != null) return colaborador;

            colaborador = new Colaborador();
            colaborador.AdicionarQuebraDeRegra("Não foi possível obter o colaborador!");
            return colaborador;
        }

       
    }
}