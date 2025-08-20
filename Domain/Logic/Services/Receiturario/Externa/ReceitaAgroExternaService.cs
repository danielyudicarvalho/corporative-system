namespace Domain.Logic.Services.Receiturario.Externa
{
    using Architecture;
    using ConstantTypes;
    using ConstantTypes.Cadastro;
    using Entities.Autenticacao;
    using Entities.Receituario.Externa;
    using Interfaces.Repository.Modules.Receiturario.Externa;
    using Interfaces.Service.Modules.Autenticacao;
    using Interfaces.Service.Modules.Receiturario.Externa;
    using System.Linq;

    public partial class ReceitaAgroExternaService : BaseService<ReceitaAgroExterna>, IReceitaAgroExternaService
    {
        private new readonly IReceitaAgroExternaRepository _repository;
        private readonly IUsuarioWbsService _usuarioWbsService;

        public ReceitaAgroExternaService(IReceitaAgroExternaRepository repository, IUsuarioWbsService usuarioWbsService) : base(repository)
        {
            _repository = repository;
            _usuarioWbsService = usuarioWbsService;
        }

        public ReceitaAgroExterna ObterPorCpfNumeroReceitaExternaParaConsultaWbs(string chaveAcesso, string url, string cpf, string numeroReceitaExterna)
        {
            var usuarioWbs = _usuarioWbsService.ValidarChaveAcessoEUrl(chaveAcesso, url);
            var receitaAgroExterna = new ReceitaAgroExterna();
            if (!usuarioWbs.EhValido)
            {
                receitaAgroExterna.EhValido = false;
                receitaAgroExterna.AdicionarMensagens(usuarioWbs.ObterMensagens());
                return receitaAgroExterna;
            }

            receitaAgroExterna = _repository.ObterPorCpfNumeroReceitaExterna(cpf, numeroReceitaExterna);
            if (receitaAgroExterna != null)
            {
                if (receitaAgroExterna.SituacaoValorID != ESituacaoReceitaAgroExterna.ERRO_DE_VALIDAÇÃO) return receitaAgroExterna;

                receitaAgroExterna.EhValido = false;
                foreach (var mensagem in receitaAgroExterna.SituacoesReceita.Last().Mensagens)
                {
                    var mensagemValidacao = (EMensagemValidacao) mensagem.MensagemValidacaoID;
                    receitaAgroExterna.AdicionarQuebraDeRegra(mensagemValidacao);
                }
                return receitaAgroExterna;
            }

            receitaAgroExterna = new ReceitaAgroExterna();
            receitaAgroExterna.AdicionarQuebraDeRegra("Não foi possível localizar a receita!");
            return receitaAgroExterna;
        }

        public ReceitaAgroExterna ObterParaVisualizar(int receitaAgroExternaID, UsuarioLogado usuarioLogado)
        {
            var receitaAgroExterna = _repository.ObterPorID(receitaAgroExternaID);
            if (receitaAgroExterna == null)
            {
                receitaAgroExterna = new ReceitaAgroExterna();
                receitaAgroExterna.AdicionarQuebraDeRegra("Não foi possível localizar a receita!");
                return receitaAgroExterna;
            }

            receitaAgroExterna.VerificaSeUsuarioPodeVisualizar(usuarioLogado);
            return receitaAgroExterna;
        }
    }
}