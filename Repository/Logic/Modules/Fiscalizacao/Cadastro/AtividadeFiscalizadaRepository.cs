using Domain.Logic.Entities.Fiscalizacao.Cadastro;
using Repository.Architecture;
using Repository.Logic.Context;
using Repository.Logic.Modules.IFiscalizacao.Cadastro;

namespace Repository.Logic.Modules.Fiscalizacao.Cadastro
{
    public class AtividadeFiscalizadaRepository : RepositorioGenerico<AtividadeFiscalizada, FiscalizacaoContext>, IAtividadeFiscalizadaRepository
    {
    }
}