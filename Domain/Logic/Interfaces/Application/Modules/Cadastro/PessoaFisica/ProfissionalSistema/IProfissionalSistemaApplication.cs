namespace Domain.Logic.Interfaces.Application.Modules.Cadastro.PessoaFisica.ProfissionalSistema
{
    using Entities.Cadastro;
    using Architecture;

    public interface IProfissionalSistemaApplication : IBaseApplication<ProfissionalSistema>
    {
        string ObterCpf(int profissionalSistemaID);
        ProfissionalSistema Obter(int profissionalSistemaID);
    }
}