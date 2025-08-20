namespace Application.Logic.Cadastro.PessoaFisica.ProfissionalSistema
{
    using Architecture;
    using Domain.Logic.Entities.Cadastro.PF.Profissional.SincronizacaoMobile;
    using Domain.Logic.Interfaces.Repository.Modules.Cadastro.PessoaFisica.ProfissionalSistema;
    using Domain.Logic.Interfaces.Service.Modules.Cadastro.PessoaFisica.ProfissionalSistema;
    using Interfaces.Modules.Cadastro.PessoaFisica.ProfissionalSistema;
    using System.Collections.Generic;

    public class ProfissionalSistemaJsonSincronizacaoMobileApplication : BaseApplication<ProfissionalSistemaJsonSincronizacaoMobile>, IProfissionalSistemaJsonSincronizacaoMobileApplication
    {
        private readonly IProfissionalSistemaJsonSincronizacaoMobileRepository _repository;
        private readonly IProfissionalSistemaJsonSincronizacaoMobileService _service;

        public ProfissionalSistemaJsonSincronizacaoMobileApplication(IProfissionalSistemaJsonSincronizacaoMobileRepository repository, IProfissionalSistemaJsonSincronizacaoMobileService service)
        {
            _repository = repository;
            _service = service;
        }

        public void CancelarJsonDeProfissionaisNaoAtivos()
        {
            _service.CancelarJsonDeProfisisonaisNaoAtivos();
        }

        public void InserirAtualizarProfissionais(List<ProfissionalSistemaJsonSincronizacaoMobile> profissionais)
        {
            _service.InserirAtualizarProfissionais(profissionais);
        }

        public List<ProfissionalSistemaJsonSincronizacaoMobile> ObterProfissionaisSincronizacaoMobile(int quantidadeMaximaRegistros, int profissionalSistemaJsonSincronizacaoMobileID)
        {
            return _repository.ObterProfissionaisSincronizacaoMobile(quantidadeMaximaRegistros, profissionalSistemaJsonSincronizacaoMobileID);
        }

        public int ObterTotalProfissionaisSincronizacaoMobile()
        {
            return _repository.ObterTotalProfissionaisSincronizacaoMobile();
        }
    }
}