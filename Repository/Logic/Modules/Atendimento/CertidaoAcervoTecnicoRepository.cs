using Domain.Logic.Entities.Atendimento.Certidao.PF;
using Repository.Architecture;
using Repository.Logic.Context;
using Repository.Logic.Modules.IAtendimento;

namespace Repository.Logic.Modules.Atendimento
{
    public class CertidaoAcervoTecnicoRepository : RepositorioGenerico<CertidaoAcervoTecnico,AtendimentoContext>, ICertidaoAcervoTecnicoRepository
    {
    }
}
