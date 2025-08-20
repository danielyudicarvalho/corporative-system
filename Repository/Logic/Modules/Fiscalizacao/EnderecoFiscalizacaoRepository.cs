namespace Repository.Logic.Modules.Fiscalizacao
{
    using Domain.Logic.Entities.Fiscalizacao;
    using Architecture;
    using Context;
    using IFiscalizacao;

    public class EnderecoFiscalizacaoRepository : RepositorioGenerico<EnderecoFiscalizacao, FiscalizacaoContext>, IEnderecoFiscalizacaoRepository
    {
    }
}
