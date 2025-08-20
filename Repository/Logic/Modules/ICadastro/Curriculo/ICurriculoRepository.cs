namespace Repository.Logic.Modules.ICadastro.Curriculo
{
    using System.Collections.Generic;
    using Domain.Logic.Interfaces.Repository.Architecture;
    using Domain.Logic.Entities.Cadastro.Curriculo;
    public interface ICurriculoRepository : IBaseRepositorio<Curriculo>
    {
        IEnumerable<Curriculo> ObterCurriculosValidosParaDivulgacao(int municipioID, int tituloProfissionalID);
    }
}