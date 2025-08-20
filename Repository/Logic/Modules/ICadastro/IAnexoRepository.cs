namespace Repository.Logic.Modules.ICadastro
{
    using Domain.Logic.Interfaces.Repository.Architecture;
    using System.Collections.Generic;
    using Domain.Logic.Entities.Cadastro.Arquivo;

    public interface IAnexoRepository: IBaseRepositorio<Anexo>
    {
        List<Anexo> ObterAnexosPorChavePrimaria(int id, string nomeClass);

        bool InserirComConexao(Anexo anexo);
    }
}
