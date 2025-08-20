using Domain.Logic.Entities.Fiscalizacao;
using Domain.Logic.Interfaces.Service.Architecture;

namespace Domain.Logic.Interfaces.Service.Modules.Fiscalizacao.Endereco
{
    public interface IEnderecoFiscalizacaoService : IBaseService<EnderecoFiscalizacao>
    {
        EnderecoFiscalizacao AtualizarCoordenadaMaps(int enderecoFiscalizacaoID, decimal latitude, decimal longitude);
        EnderecoFiscalizacao AtualizarEnderecoNaoEncontradoNoGoogleMaps(int enderecoFiscalizacaoID);
        EnderecoFiscalizacao AtualizarEndereco(EnderecoFiscalizacao enderecoFiscalizacao);
    }
}
