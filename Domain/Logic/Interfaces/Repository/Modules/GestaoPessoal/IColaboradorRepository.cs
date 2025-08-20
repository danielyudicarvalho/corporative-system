namespace Domain.Logic.Interfaces.Repository.Modules.GestaoPessoal
{
    using Architecture;
    using Entities.GestaoPessoal.Colaborador;
    using System.Linq;

    public interface IColaboradorRepository : IBaseRepositorio<Colaborador>
    {
        bool ColaboradorJaFoiCadastrado(int pessoaFisicaID, int colaboradorID);
        bool MatriculaJaFoiUtilizada(int matricula, int colaboradorID);
        IQueryable<Colaborador> ObterColaboradoresAtivosQuePossuamUsuarioPorNomeCpfEmail(string nomeCpfEmail);
        bool ExisteColaboradorAtivoComLotacaoAtivaComRamalAtivo(int ramal);
        IQueryable<Colaborador> ObterColaboradoresAtivosParaGeracaoDePeticionamentoDividaAtivaExecutiva();
    }
}