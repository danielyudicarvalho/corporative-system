namespace Domain.Logic.Services.DividaAtiva.Administrativa
{
    using Entities.Autenticacao;
    using Entities.DividaAtiva;
    using Entities.DividaAtiva.TermoConfissao;
    using Interfaces.Repository.Modules.DividaAtiva;
    using Interfaces.Repository.Modules.Financeiro;
    using Interfaces.Service.Modules.DividaAtiva.Administrativo;
    using Interfaces.Service.Modules.Financeiro;
    using Interfaces.Service.Modules.Processo.Administrativo;
    using System.Collections.Generic;
    using System.Transactions; 
    public class GerarProcessoDividaAtivaTermoConfissaoService : BaseGerarProcessoDividaAtivaTermoConfissaoService, IGerarProcessoDividaAtivaTermoConfissaoService
    {
        
        private readonly IDividaAtivaTermoConfissaoRepository termoConfissaoRepository;

        public GerarProcessoDividaAtivaTermoConfissaoService(IDividaAtivaRepository repository, IReceberProcessoAdministrativoService receberProcessoAdmService, IINPCService inpcService, ICriterioCobrancaRepository criterioCobrancaRepository, IDividaAtivaTermoConfissaoRepository termoConfissaoRepository) : base(repository, receberProcessoAdmService, inpcService, criterioCobrancaRepository)
        {
            this.termoConfissaoRepository = termoConfissaoRepository;
        }

        public DividaAtiva Gerar(int dividaAtivaTermoConfissaoID, UsuarioLogado usuarioLogado) {

            DividaAtiva dividaAtiva;

            var termoConfissao = ObterPorIDParaGerarProcessoDaDivida(dividaAtivaTermoConfissaoID, usuarioLogado);
            if (!termoConfissao.EhValido)
            {
                dividaAtiva = new DividaAtiva();
                dividaAtiva.AdicionarQuebrasDeRegra(termoConfissao.ObterMensagens());
                return dividaAtiva;
            }

            dividaAtiva = new DividaAtiva(termoConfissao, usuarioLogado.UsuarioID);
            dividaAtiva.EstadoValidoGerarDividaTermoRescindido();

            if (!dividaAtiva.EhValido) return dividaAtiva;

            using (var transacao = new TransactionScope())
            {
                dividaAtiva.EhValido = repository.Inserir(dividaAtiva);
                if (dividaAtiva.EhValido) ReceberProcessoAdm(dividaAtiva, usuarioLogado);

                if (dividaAtiva.EhValido)
                {
                    dividaAtiva.AdicionarMensagemDeSucesso("Dívida cadastrada com sucesso!");
                    transacao.Complete();
                }
                else
                    dividaAtiva.AdicionarQuebraDeRegra("Não foi possível cadastrar a dívida!");
            }

            return dividaAtiva;
        }

        public IList<DividaAtivaTermoConfissao> ObterTodosTermosDeConfissaoComSituacaoRescindidoNaFaseAdministrativa()
        {
            return termoConfissaoRepository.ObterTodosComSituacaoRescindidoNaFaseAdministrativa();
        }

        public DividaAtivaTermoConfissao ObterPorIDParaGerarProcessoDaDivida(int dividaAtivaTermoConfissaoID, UsuarioLogado usuarioLogado)
        {
            var termoConfissao = termoConfissaoRepository.ObterPorID(dividaAtivaTermoConfissaoID);
            if (termoConfissao == null)
            {
                termoConfissao = new DividaAtivaTermoConfissao();
                termoConfissao.AdicionarQuebraDeRegra("Termo de confissão não encontrado!");
                return termoConfissao;
            }

            termoConfissao.VerificaSePodeGerarProcessoDaDividaAtiva(usuarioLogado);
            return termoConfissao;
        }
    }
}