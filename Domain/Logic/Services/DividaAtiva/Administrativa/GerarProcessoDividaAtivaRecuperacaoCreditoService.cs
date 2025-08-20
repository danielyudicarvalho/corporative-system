namespace Domain.Logic.Services.DividaAtiva.Administrativa
{
    using Entities.Autenticacao;
    using Entities.DividaAtiva;
    using Interfaces.Repository.Modules.DividaAtiva;
    using Interfaces.Repository.Modules.Financeiro;
    using Interfaces.Repository.Modules.RecuperacaoCredito;
    using Interfaces.Service.Modules.DividaAtiva.Administrativo;
    using Interfaces.Service.Modules.Financeiro;
    using Interfaces.Service.Modules.Processo.Administrativo;
    using System.Transactions;

    public class GerarProcessoDividaAtivaRecuperacaoCreditoService : BaseGerarProcessoDividaAtivaTermoConfissaoService, IGerarProcessoDividaAtivaRecuperacaoCreditoService
    {
        private readonly IRecuperacaoCreditoRepository recuperacaoCreditoRepository;
        public GerarProcessoDividaAtivaRecuperacaoCreditoService(IRecuperacaoCreditoRepository recuperacaoCreditoRepository, IDividaAtivaRepository repository, IReceberProcessoAdministrativoService receberProcessoAdmService, IINPCService inpcService, ICriterioCobrancaRepository criterioCobrancaRepository): base(repository,receberProcessoAdmService, inpcService, criterioCobrancaRepository)
        {
            this.recuperacaoCreditoRepository = recuperacaoCreditoRepository;
        }

        public DividaAtiva Gerar(int recuperacaoCreditoID, UsuarioLogado usuarioLogado)
        {
            DividaAtiva dividaAtiva;

            var recuperacaoCredito =  recuperacaoCreditoRepository.ObterPorID(recuperacaoCreditoID);
            if (recuperacaoCredito == null)
            {
                dividaAtiva = new DividaAtiva();
                dividaAtiva.AdicionarQuebraDeRegra("Recuperação de crédito não encontrada!");
                return dividaAtiva;
            }

            recuperacaoCredito.VerificaSePodeGerarProcessoDaDividaAtiva(usuarioLogado);
            if (!recuperacaoCredito.EhValido)
            {
                dividaAtiva = new DividaAtiva();
                dividaAtiva.AdicionarQuebrasDeRegra(recuperacaoCredito.ObterMensagens());
                return dividaAtiva;
            }

            dividaAtiva = new DividaAtiva(recuperacaoCredito, usuarioLogado.UsuarioID);
            dividaAtiva.EstadoValidoGerarDividaRecuperacaoCredito();
            if (!dividaAtiva.EhValido) return dividaAtiva;

            using (var transacao = new TransactionScope())
            {
                dividaAtiva.EhValido = _repository.Inserir(dividaAtiva);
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
        } }
}