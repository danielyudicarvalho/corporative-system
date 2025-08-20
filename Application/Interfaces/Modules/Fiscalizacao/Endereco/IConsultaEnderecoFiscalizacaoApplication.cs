using Application.Interfaces.Architecture;
using Application.ViewModel.Fiscalizacao.Endereco;
using Domain.Logic.Entities.Fiscalizacao;

namespace Application.Interfaces.Modules.Fiscalizacao.Endereco
{
    public interface IConsultaEnderecoFiscalizacaoApplication : IBaseApplication<EnderecoFiscalizacao>
    {
        ConsultaEnderecoMapsViewModel ObterEnderecoObraServicoFichaVisitaParaApresentarNoMapa(ConsultaEnderecoMapsViewModel viewModel, string valorCaptchaSessao);
    }
}
