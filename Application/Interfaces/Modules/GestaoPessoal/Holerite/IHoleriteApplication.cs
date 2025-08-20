using Application.Interfaces.Architecture;
using Application.ViewModel.GestaoPessoal.Holerite;
using Domain.Architecture;
using Domain.Logic.Entities.Autenticacao;

namespace Application.Interfaces.Modules.GestaoPessoal.Holerite
{
    public interface IHoleriteApplication : IBaseApplication<Domain.Logic.Entities.Poco.GestaoPessoal.Holerite>
    {
        void ValidarImpressaoHolerite(HoleriteViewModel viewModel, UsuarioLogado usuarioLogado);
        EmissorDeRelatorio EmitirRelatorioHolerite(HoleriteViewModel viewModel, UsuarioLogado usuarioLogado);
    }
}
