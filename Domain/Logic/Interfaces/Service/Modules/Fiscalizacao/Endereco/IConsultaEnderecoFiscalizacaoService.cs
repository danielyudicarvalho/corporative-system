using Domain.Logic.Entities.Fiscalizacao;
using Domain.Logic.Entities.Poco.Fiscalizacao;
using Domain.Logic.Interfaces.Service.Architecture;

namespace Domain.Logic.Interfaces.Service.Modules.Fiscalizacao.Endereco
{
    public interface IConsultaEnderecoFiscalizacaoService : IBaseService<EnderecoFiscalizacao>
    {
        ConsultaEnderecoMaps ObterEnderecoObraServicoFichaVisitaParaApresentarNoMapa(ConsultaEnderecoMaps consultaEnderecoMaps);
    }
}
