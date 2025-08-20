namespace Application.Interfaces.Modules.Processo.Administrativo
{
    using System.Collections.Generic;
    using Application.ViewModel.Cadastro.Pessoa;
    using Architecture;
    using Domain.Logic.Entities.Processo.Administrativo;

    public interface IProcessoAdmInteressadoApplication : IBaseApplication<ProcessoAdmInteressado>
    {
        IEnumerable<PessoaViewModel> ObterInteressadosPorNome(string nome);
        IEnumerable<PessoaViewModel> ObterInteressadosPorEmail(string email);
        PessoaViewModel ObterInteressadoPorCpfCnpj(string cpfCnpj);
    }
}