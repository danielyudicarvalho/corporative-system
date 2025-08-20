namespace Domain.Logic.Services.Financeiro.DividaAtiva.TermoConfissao
{
    using System.Linq;
    using Architecture;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Entities.DividaAtiva.TermoConfissao;
    using Domain.Logic.Interfaces.Repository.Modules.DividaAtiva;
    using Domain.Logic.Interfaces.Service.Modules.Financeiro.Boleto;
    using Domain.Logic.Interfaces.Service.Modules.Financeiro.DividaAtiva.TermoConfissao;
    using System.Transactions;
    public class GerarBoletoDividaAtivaTermoConfissaoService : BaseService<DividaAtivaTermoConfissao>, IGerarBoletoDividaAtivaTermoConfissaoService
    {
        private readonly IDividaAtivaTermoConfissaoRepository repository;
        private readonly IBoletoService boletoService;
        public GerarBoletoDividaAtivaTermoConfissaoService(IDividaAtivaTermoConfissaoRepository repository, IBoletoService boletoService) : base(repository)
        {
            this.repository = repository;
            this.boletoService = boletoService;
        }        

        public DividaAtivaTermoConfissao GerarIndependenteDaParcelaAnterior(int dividaAtivaTermoConfissaoID, int numeroParcela, UsuarioLogado usuarioLogado)
        {
            var termo = ObterValidarTermoConfissao(dividaAtivaTermoConfissaoID, numeroParcela);

            if (!termo.EhValido) return termo;

            termo.VerificaSePodeGerarBoletoIndependenteDaParcelaAnterior(numeroParcela);

            if (!termo.EhValido) return termo;

            return Gerar(termo, numeroParcela, usuarioLogado);
        }
        public DividaAtivaTermoConfissao Gerar(int dividaAtivaTermoConfissaoID, int numeroParcela, UsuarioLogado usuarioLogado)
        {
            var termo = ObterValidarTermoConfissao(dividaAtivaTermoConfissaoID, numeroParcela);

            if (!termo.EhValido) return termo;


            termo.VerificaSePodeGerarBoleto(numeroParcela);

            if (!termo.EhValido) return termo;


            return Gerar(termo, numeroParcela, usuarioLogado);
        }
        private DividaAtivaTermoConfissao Gerar(DividaAtivaTermoConfissao termo, int numeroParcela, UsuarioLogado usuarioLogado)
        {
            var parcela = termo.ObterParcelaAtivaPorNumero(numeroParcela);


            using (var transacao = new TransactionScope())
            {
                var boleto = boletoService.GerarBoletoBloqueandoSegundaViaManutencao(parcela.GuiasAtivas,
                    termo.PessoaInteressado, parcela.GuiasAtivas.First().DataVencimento,
                   $"TC. Nº{termo.Numero}", usuarioLogado);

                if (!boleto.EhValido)
                {
                    termo.AdicionarQuebrasDeRegra(boleto.ObterMensagens());
                    transacao.Dispose();
                    return termo;
                }

                termo.InformarBoletoParaParcela(boleto, usuarioLogado.UsuarioID);

                if (!termo.EhValido) return termo;

                if (repository.Atualizar(termo))
                {
                    termo.AdicionarMensagemDeSucesso($"Boleto da parcela {numeroParcela} gerado com sucesso!");
                    transacao.Complete();
                }
                else
                {
                    termo.AdicionarQuebraDeRegra($"Não foi possível gerar o boleto para parcela {numeroParcela}!");
                    transacao.Dispose();
                }
            }
            return termo;
        }
        private DividaAtivaTermoConfissao ObterValidarTermoConfissao(int dividaAtivaTermoConfissaoID, int numeroParcela)
        {
            var termo = _repository.ObterPorID(dividaAtivaTermoConfissaoID);

            if (termo == null)
            {
                termo = new DividaAtivaTermoConfissao();
                termo.AdicionarQuebraDeRegra("Não foi possível obter o Termo de confissão!");
            }

            return termo;
        }
    }
}
