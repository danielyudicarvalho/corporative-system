using Application.Architecture;
using Application.Interfaces.Modules.GestaoPessoal.Holerite;
using Application.ViewModel.GestaoPessoal.Holerite;
using AutoMapper;
using Domain.Architecture;
using Domain.Logic.ConstantTypes;
using Domain.Logic.Interfaces.Service.Modules.GestaoPessoal.Holerite;

namespace Application.Logic.GestaoPessoal.Holerite
{
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Entities.Poco.GestaoPessoal;

    public class HoleriteApplication : BaseApplication<Holerite>, IHoleriteApplication
    {
        const string UrlRelatorioHolerite = "GestaoDePessoal/Holerite/Holerite";

        private readonly IHoleriteService holeriteService;

        public HoleriteApplication(IHoleriteService holeriteService)
        {
            this.holeriteService = holeriteService;
        }

        public void ValidarImpressaoHolerite(HoleriteViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            Entidade = Mapper.Map<Holerite>(viewModel);
            Entidade.Cpf = usuarioLogado.CPF;

            Entidade = holeriteService.ValidarImpressaoHolerite(Entidade);
        }

        public EmissorDeRelatorio EmitirRelatorioHolerite(HoleriteViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            var relatorio = new EmissorDeRelatorio
            {
                Formato = EFormatoImpressao.PDF,
                Arquivo = UrlRelatorioHolerite
            };

            relatorio.AdicionarParametro("identificacaoFolha", viewModel.Codigo.ToString());
            relatorio.AdicionarParametro("cpf", usuarioLogado.CPF);

            return relatorio;
        }
    }
}
