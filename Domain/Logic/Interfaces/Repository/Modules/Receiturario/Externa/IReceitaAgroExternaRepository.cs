namespace Domain.Logic.Interfaces.Repository.Modules.Receiturario.Externa
{
    using Architecture;
    using Entities.Receituario.Externa;
    using System.Linq;

    public interface IReceitaAgroExternaRepository : IBaseRepositorio<ReceitaAgroExterna>
    {
        IQueryable<ReceitaAgroExterna> ObterReceitasQueEstaoAguardandoProcessamento(int quantidade);
        IQueryable<ReceitaAgroExterna> ObterReceitasQueEstaoAguardandoProcessamentoParaValidarNoWbsIagro(int quantidade);
        IQueryable<ReceitaAgroExterna> ObterReceitasQueEstaoPendentes(int quantidade);
        bool ReceitaJaFoiRecebidaComSituacaoDiferenteDeErroDeValidacao(string numeroReceita, string cpfCnpj, string cpf);
        ReceitaAgroExterna ObterPorCpfNumeroReceitaExterna(string cpf, string numeroReceitaExterna);
    }
}