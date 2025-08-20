using Domain.Logic.Entities.Autenticacao;
using Domain.Logic.Entities.Fiscalizacao.Auto;
using Domain.Logic.Interfaces.Service.Architecture;

namespace Domain.Logic.Interfaces.Service.Modules.Fiscalizacao.Auto
{
    public interface IValidarEmissaoBoletoAutoInfracaoService : IBaseService<AutoInfracao>
    {
        AutoInfracao PodeEmitirSegundaViaBoletoAutoInfracao(int tituloID, UsuarioLogado usuarioLogado);
    }
}
