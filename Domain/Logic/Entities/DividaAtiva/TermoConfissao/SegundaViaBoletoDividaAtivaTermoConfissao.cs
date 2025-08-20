namespace Domain.Logic.Entities.DividaAtiva.TermoConfissao
{
    using ConstantTypes;
    using Financeiro.Boleto;
    using MemoriaCalculo;
    using System.Linq;

    public partial class DividaAtivaTermoConfissao
    {
        internal void VerificaSePodeGerarSegundaViaBoleto(int numeroParcela)
        {
            VerificaSeEstaComSituacao(ESituacaoDividaAtivaTermoConfissao.ATIVO);

            var parcela = ObterParcelaAtivaPorNumero(numeroParcela);
            if (parcela == null)
            {
                AdicionarQuebraDeRegra($"Não existe parcela com número {numeroParcela} para o termo {Numero}");
                return;
            }

            parcela.VerificaSePodeSubstituir();
            
            if (!parcela.EhValido)
            {
                AdicionarQuebrasDeRegra(parcela.ObterMensagens());
                return;
            }

            if (numeroParcela == 1 || ParcelaEstaPaga(parcela.ObtemParcelaAnterior())) return;

            AdicionarQuebraDeRegra($"Não é permitido gerar 2ª via da parcela {numeroParcela} pois a parcela {parcela.ObtemParcelaAnterior()} ainda não foi paga!");

            
        }

        internal void InformarMemoriaCalculoE2ViaBoleto(DividaAtivaMemoriaCalculo memoriaCalculo,int numeroParcela, Boleto boleto, int usuarioID)
        {
            VerificaSePodeGerarSegundaViaBoleto(numeroParcela);
            if (!EhValido) return;

            PagamentosAtivos.First().InformarMemoriaCalculo2Via(memoriaCalculo, boleto, usuarioID);
            if (!PagamentosAtivos.First().EhValido)
            {
                AdicionarQuebrasDeRegra(PagamentosAtivos.First().ObterMensagens());
                return;
            }

            var parcela = ObterParcelaAtivaPorNumero(numeroParcela);
            parcela.Substituir(boleto, usuarioID);
            if (parcela.EhValido) return;

            AdicionarQuebrasDeRegra(parcela.ObterMensagens());
        }
    }
}