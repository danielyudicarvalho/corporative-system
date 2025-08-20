namespace Domain.Logic.Services.DividaAtiva.Administrativa
{
    using Entities.Autenticacao;
    using Entities.DividaAtiva;
    using Commons.Util;
    public partial class GerarProcessoDividaAtivaAutoInfracaoService
    {

        public DividaAtiva RevisaoDecisao(int dividaAtivaID, UsuarioLogado usuarioLogado)
        {
            var divida = ObterPorID(dividaAtivaID);

            if (!divida.EhValido) return divida;

            divida.VerificaSePodeDarAndamentoNaReanaliseRealizada();

            if (!divida.EhValido) return divida;


            if (divida.PodeAtualizaraPenalidade())
            {
                var valorMulta = ObterValorMulta(divida);
                if (!divida.EhValido) return divida;
                divida.AtualizarPenalidade(valorMulta,CalcularValorAtualizadoMultaAI(divida.DividaAtivaAI.DataTermoInicial,divida.ProcessoAutoInfracao.DataAutuacao,valorMulta),usuarioLogado.UsuarioID);
            }
            else
                divida.AtualizarParaUltimaSituacaoAposReanaliseRealizada(usuarioLogado.UsuarioID);

            if (!divida.EhValido) return divida;

            if(_repository.Atualizar(divida))
                divida.AdicionarMensagemDeSucesso($"A situação da dívida foi atualizada para ({divida.SituacaoValorID.Descricao()})!");
            else
                divida.AdicionarQuebraDeRegra("Não foi possível atulizar a siutação da dívida!");


            return divida;

        }


    }
}