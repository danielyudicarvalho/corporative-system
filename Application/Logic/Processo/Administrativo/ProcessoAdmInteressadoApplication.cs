namespace Application.Logic.Processo.Administrativo
{
    using System.Collections.Generic;
    using ViewModel.Cadastro.Pessoa;
    using Architecture;
    using Interfaces.Modules.Processo.Administrativo;
    using Domain.Logic.Entities.Processo.Administrativo;
    using global::AutoMapper;
    using Domain.Logic.Interfaces.Repository.Modules.Processo.Administrativo;

    public class ProcessoAdmInteressadoApplication : BaseApplication<ProcessoAdmInteressado>, IProcessoAdmInteressadoApplication
    {
        private readonly IProcessoAdmInteressadoRepository _processoAdmInteressadoRepository;

        public ProcessoAdmInteressadoApplication(IProcessoAdmInteressadoRepository processoAdmInteressadoRepository)
        {
            _processoAdmInteressadoRepository = processoAdmInteressadoRepository;
        }

        public IEnumerable<PessoaViewModel> ObterInteressadosPorNome(string nome)
        {
            return Mapper.Map<IEnumerable<PessoaViewModel>>(_processoAdmInteressadoRepository.ObterInteressadosPorNome(nome));
        }

        public IEnumerable<PessoaViewModel> ObterInteressadosPorEmail(string email)
        {
            return Mapper.Map<IEnumerable<PessoaViewModel>>(_processoAdmInteressadoRepository.ObterInteressadosPorEmail(email));
        }

        public PessoaViewModel ObterInteressadoPorCpfCnpj(string cpfCnpj)
        {
            return Mapper.Map<PessoaViewModel>(_processoAdmInteressadoRepository.ObterInteressadoPorCpfCnpj(cpfCnpj));
        }
    }
}