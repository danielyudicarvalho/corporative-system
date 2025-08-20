namespace Domain.Logic.Interfaces.Repository.Modules.Receiturario
{
    using Entities.Receituario;
    using Architecture;
    public interface IReceitaAgronomicaRepository : IBaseRepositorio<ReceitaAgronomica>
    {
        string ObterMaiorNumeroReceitaAtivaDoAno(int profissionalID);
        ReceitaAgronomica ObterReceitaAgronomicaPorNumero(string numero);
        ReceitaAgronomica ObterReceitaAgronomicaAtivaOuCanceladaPorNumero(string numero);
        ReceitaAgronomica ObterPorCulturaIDIAGRO(int culturaIDIAGRO);
        ReceitaAgronomica ObterPorCpfCnpJProdutorEProfissionalID(string cpfCnpj, int pessoaID);
        ReceitaAgronomica ObterPorIePropriedadeEProfissionalID(string ie, int pessoaID);
        bool ExisteParaCulturaIDIAGRO(int culturaIDIAGRO);
        bool AtualizarComExclusao(ReceitaAgronomica receita);
    }
}