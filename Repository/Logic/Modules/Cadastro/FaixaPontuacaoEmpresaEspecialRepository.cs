namespace Repository.Logic.Modules.Cadastro
{
    using Architecture;
    using Context;
    using Domain.Logic.Entities.Cadastro.PJ.Empresa;
    using ICadastro;

    public class FaixaPontuacaoEmpresaEspecialRepository : RepositorioGenerico<FaixaPontuacaoEmpresaEspecial, CadastroContext>, IFaixaPontuacaoEmpresaEspecialRepository
    {
        public FaixaPontuacaoEmpresaEspecial ObterPorID(int faixaPontuacaoEmpresaEspecialID)
        {
            return base.ObterPorID(faixaPontuacaoEmpresaEspecialID);
        }
    }
}