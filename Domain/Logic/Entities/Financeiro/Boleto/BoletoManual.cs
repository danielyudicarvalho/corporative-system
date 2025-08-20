namespace Domain.Logic.Entities.Financeiro.Boleto
{
    using System.Linq;
    using Commons.Util;
    using ConstantTypes;
    using Autenticacao;
    public partial class Boleto
    {
        private void PodeCancelarBoletoManual(UsuarioLogado usuarioLogado)
        {
            if (usuarioLogado == null)
            {
                AdicionarQuebraDeRegra("Informe o usuário logado!");
                return;
            }
            if (!usuarioLogado.EhFuncionarioDoCrea) // ser for remover essa validação futuramente, validar se o usuario pode cancelar esse boleto especifico
            {
                AdicionarQuebraDeRegra("Somente funcionário do CREA-MS pode cancelar boleto manual!");
                return;
            }

            if (!GeradoManual)
                AdicionarQuebraDeRegra("Esse boleto não pode ser cancelado, pois não foi gerado manualmente!");

            if (!PermiteCancelar)
                AdicionarQuebraDeRegra("Esse boleto não pode ser cancelado, pois não foi gerado manualmente!");

            VerificaSeEstaComSituacao(ESituacaoBoleto.PENDENTE);

            if (Guias.Any(g => new[] { ESituacaoGuia.CANCELADO, ESituacaoGuia.SUBSTITUIDO }.Contains(g.SituacaoValorID)))
                AdicionarMensagem("Esse boleto não pode ser cancelado, pois possui guia cancelada/substituida!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
        }

        public void CancelarBoletoManual(UsuarioLogado usuarioLogado)
        {
            PodeCancelarBoletoManual(usuarioLogado);

            if (!EhValido) return;

            foreach (var guia in Guias)
            {
                guia.Cancelar(usuarioLogado.UsuarioID);

                if(guia.EhValido) continue;

                AdicionarQuebrasDeRegra(guia.ObterMensagens());
            }

            var titulo = Guias.First().Titulo;

            if (titulo.Guias.Any(b => b.Boleto.SituacaoValorID != ESituacaoBoleto.CANCELADO)) return;

            titulo.Cancelar(usuarioLogado.UsuarioID);

            if (!titulo.EhValido)
                AdicionarQuebrasDeRegra(titulo.ObterMensagens());

        }

    }
}
