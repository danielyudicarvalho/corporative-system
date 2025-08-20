namespace Domain.Logic.Services.Financeiro
{
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Entities.Financeiro;
    using System;
    using System.Linq;
    using ConstantTypes.Financeiro;
    using FluentDateTime;
    using static System.DateTime;
    public partial class TituloFinanceiroService
    {
        public Titulo MontarTituloManual(int pessoaID, int tipoCriterioCobrancaID, int quantidaParcela, DateTime dataVencimento, decimal? valor, int? faixaCriterioCobranID, string mensagem, UsuarioLogado usuarioLogado)
        {
            Titulo titulo;

            var criterio = criterioCobrancaRepository.ObterCriterioAtivoPorTipoCriterioIDEExercicio(tipoCriterioCobrancaID, Today.Year);

            if (criterio == null)
            {
                titulo = new Titulo();
                titulo.AdicionarQuebraDeRegra("Informe o tipo critário cobrnça!");
                return titulo;
            }

            criterio.VerificaSePermiteParcelamentoEm(quantidaParcela);
            if (!criterio.EhValido)
            {
                titulo = new Titulo();
                titulo.AdicionarQuebrasDeRegra(criterio.ObterMensagens());
                return titulo;
            }

            var faixa = criterio.Faixas.FirstOrDefault(fx => fx.FaixaCriterioCobrancaID == faixaCriterioCobranID);

            valor = valor > 0 ? valor.Value : faixaCriterioCobranID.HasValue ? faixa?.Valor : criterio.Valor;

            if (valor == null)
            {
                titulo = new Titulo();
                titulo.AdicionarQuebraDeRegra("Informe o valor!");
                return titulo;
            }

            var natureza = criterio.NaturezaFinanceiraID.HasValue ? criterio.NaturezaFinanceira : faixa.NaturezaFinanceira;

            titulo = new Titulo(ETipoTitulo.À_Receber, (ETipoCriterioCobranca)criterio.TipoCriterioCobrancaID, pessoaID, valor.Value, dataVencimento, natureza.NaturezaFinanceiraID, usuarioLogado.UsuarioID);
            titulo.GeradoManual = true;
            titulo.TotalParcelas = quantidaParcela;
            titulo.GerarParcelas(criterio,natureza,mensagem,usuarioLogado.UsuarioID);                 

            return titulo;
        }

        public Titulo Inserir(int pessoaID, int tipoCriterioCobrancaID, int quantidaParcela, DateTime dataVencimento, decimal? valor, int? faixaCriterioCobranID, string mensagem, UsuarioLogado usuarioLogado)
        {
           var titulo = MontarTituloManual(pessoaID,tipoCriterioCobrancaID,quantidaParcela,dataVencimento, valor, faixaCriterioCobranID, mensagem, usuarioLogado);

            if(!titulo.EhValido) return titulo;

            if(!titulo.EstadoValido())
                return titulo;

            if (repository.Inserir(titulo))
                titulo.AdicionarMensagemDeSucesso("Título cadastrado com sucesso!");
            else
                titulo.AdicionarQuebraDeRegra("Não foi possível cadastrar o títul!");


            return titulo;
        }
    }
}
