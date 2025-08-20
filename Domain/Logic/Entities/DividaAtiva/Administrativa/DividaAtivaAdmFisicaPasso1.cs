namespace Domain.Logic.Entities.DividaAtiva
{
    using ConstantTypes.DividaAtiva;
    using static System.DateTime;

    public partial class DividaAtiva
    {
        public void AlterarDadosCadastrais(DividaAtiva dividaAtiva, int usuarioID)
        {
            DataRecebimento = dividaAtiva.DataRecebimento;
            TipoProcessoValorID = dividaAtiva.TipoProcessoValorID;

            if (!EstadoValido()) return;

            AtualizarUltimoPasso(EPassoDividaAtiva.Passo_1________Dados_Cadastrais, usuarioID);
            UsuarioAtualizacaoID = usuarioID;
            DataAtualizacao = Now;
        }
    }
}