using Application.Interfaces.Architecture;
using Application.ViewModel.GestaoPessoal.Folha;

namespace Application.Interfaces.Modules.GestaoPessoal.Folha
{
    public interface IConsultaFolhaPagamentoApplication : IBasePaginacaoApplication<ConsultaFolhaPagamentoViewModel>
    {
        FolhaPagamentoViewModel ObterPorID(int folhaPagamentoID);
    }
}
