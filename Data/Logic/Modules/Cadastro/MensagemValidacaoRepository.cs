using Data.Architecture;
using Data.Logic.Context;
using Domain.Logic.Entities.Cadastro;
using Domain.Logic.Interfaces.Repository.Modules.Cadastro;

namespace Data.Logic.Modules.Cadastro
{
    public class MensagemValidacaoRepository : BaseRepositorio<MensagemValidacao,ECreaContext>, IMensagemValidacaoRepository
    {
    }
}
