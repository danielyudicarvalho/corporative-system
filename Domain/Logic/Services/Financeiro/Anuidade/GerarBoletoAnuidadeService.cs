namespace Domain.Logic.Services.Financeiro.Anuidade
{
    using System.Transactions;
    using Architecture;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Entities.Financeiro;
    using Domain.Logic.Interfaces.Service.Modules.Financeiro.Boleto;
    using Domain.Logic.Interfaces.Repository.Modules.Financeiro;
    using Domain.Logic.Interfaces.Service.Modules.Financeiro.Anuidade;

    public class GerarBoletoAnuidadeService : BaseService<Titulo>, IGerarBoletoAnuidadeService
    {
        private readonly ITituloFinanceiroRepository repository;
        private readonly IBoletoService boletoService;
        public GerarBoletoAnuidadeService(ITituloFinanceiroRepository repository, IBoletoService boletoService) : base(repository)
        {
            this.repository = repository;
            this.boletoService = boletoService;
        }

        public Titulo GerarBoletoPorParcela(int tituloID, int numeroParcela, UsuarioLogado usuarioLogado)
        {
            var titulo = ObterPorTituloID(tituloID);

            if (!titulo.EhValido) return titulo;

            titulo.VerificaSePodeGerarBoletoDeAnuidadePorParcela(numeroParcela);

            if (!titulo.EhValido) return titulo;

            using (var ts = new TransactionScope())
            {
                var boleto = boletoService.ObterOuGerarBoletoParaImpressao(tituloID, numeroParcela, usuarioLogado);

                if (!boleto.EhValido)
                {
                    titulo.AdicionarQuebrasDeRegra(boleto.ObterMensagens());
                    return titulo;
                }

                titulo.VincularBoletoNasParcelaDeAnuidade(numeroParcela,usuarioLogado.UsuarioID);

                if (!titulo.EhValido) return titulo;

                if (repository.Atualizar(titulo))
                {
                    titulo.AdicionarMensagemDeSucesso($"Boleto {numeroParcela}/{titulo.TotalParcelas} gerado com sucesso!");
                    ts.Complete();
                }
                else
                {
                    titulo.AdicionarQuebraDeRegra($"Não foi possível gerar o boleto da parcela nº {numeroParcela}!");
                    ts.Dispose();
                }
            }

            return titulo;
        }

        private Titulo ObterPorTituloID(int tituloID)
        {
            var titulo = repository.ObterPorID(tituloID);

            if (titulo != null) return titulo;

            titulo = new Titulo();
            titulo.AdicionarQuebraDeRegra("Título financeiro da anuidade não encontrado!");

            return titulo;
        }
    }
}
