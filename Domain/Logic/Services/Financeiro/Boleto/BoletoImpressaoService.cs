namespace Domain.Logic.Services.Financeiro.Boleto
{
    using Entities.Autenticacao;
    using Entities.Financeiro.Boleto;

    public partial class BoletoService
    {
        public Boleto ObterParaGerarBoletoNet(int boletoID, UsuarioLogado usuarioLogado)
        {
            var boleto = ObterPorID(boletoID);
            if (!boleto.EhValido) return boleto;

            boleto.VerificaSeUsuarioPodeImprimirOuGerarSegundaViaBoleto(usuarioLogado);
            return boleto;
        }
    }
}