namespace Domain.Logic.Entities.RecuperacaoCredito
{
    using ConstantTypes;
    public partial class RecuperacaoCredito
    {
        public bool ValidarPasso5()
        {
            if (!ProcessoAdmDocumentoID.HasValue || ProcessoAdmDocumentoID <= 0)
                AdicionarQuebraDeRegra("O Processo Administrativo não foi gerado!");

            return EhValido;
        }

        public void SalvarDadosPasso5(int processoAdmDocumentoID, int usuarioID)
        {
            ProcessoAdmDocumentoID = processoAdmDocumentoID;
            AtribuirSituacao(ESituacaoRecuperacaoCredito.AGUARDANDO_ASSINATURA,usuarioID);
            AtribuirDataEUsuarioDeAtualizacao(usuarioID);
        }
    }
}