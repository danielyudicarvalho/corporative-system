namespace Data.Logic.Modules.SistemaLegado.Cadastro
{
    using Architecture;
    using Context;
    using Domain.Logic.Entities.Galera;
    using Domain.Logic.Interfaces.Repository.Modules.SistemaLegado.Cadastro;

    public class ProfissionalSistemaLegadoRepository : BaseRepositorio<ProfissionalSistemaLegado, SistemaLegadoContext>, IProfissionalSistemaLegadoRepository
    {
        public ProfissionalSistemaLegado ObterPorCpf(string cpf)
        {
            return ObterUltimo(p => p.CPF == cpf);
        }
    }
}