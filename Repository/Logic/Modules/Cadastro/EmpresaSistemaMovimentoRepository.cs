using Domain.Logic.Entities.Cadastro.PJ.Empresa;

namespace Repository.Logic.Modules.Cadastro
{
    using Architecture;
    using Context;
    using ICadastro;

    public class EmpresaSistemaMovimentoRepository : RepositorioGenerico<EmpresaSistemaMovimento, CadastroContext>, IEmpresaSistemaMovimentoRepository
    {
    }
}
