using Domain.Architecture;
using Domain.Logic.Entities.GestaoPessoal;
using Domain.Logic.Interfaces.Repository.Modules.GestaoPessoal;
using Domain.Logic.Interfaces.Service.Modules.Autenticacao;
using Domain.Logic.Interfaces.Service.Modules.GestaoPessoal.Holerite;

namespace Domain.Logic.Services.GestaoPessoal.Holerite
{
    using Entities.Poco.GestaoPessoal;
    public class HoleriteService : BaseService<FolhaPagamento>, IHoleriteService
    {

        private readonly IFolhaPagamentoRepository repository;
        private readonly IUsuarioService usuarioService;

        public HoleriteService(IFolhaPagamentoRepository repository, IUsuarioService usuarioService) : base(repository)
        {
            this.repository = repository;
            this.usuarioService = usuarioService;
        }
        public Holerite ValidarImpressaoHolerite(Holerite holerite)
        {
            var usuario = usuarioService.Autenticar(holerite.Cpf, holerite.Senha);
            if (!usuario.EhValido)
            {
                holerite.AdicionarMensagens(usuario.ObterMensagens());
                holerite.EhValido = false;
                return holerite;
            }

            if (!repository.ExisteFolhaPagamentoAtivaComCodigo(holerite.Codigo))
                holerite.AdicionarQuebraDeRegra("Este Holerite não está disponível para impressão!");

            return holerite;
        }
    }
}
