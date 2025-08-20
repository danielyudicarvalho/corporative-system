namespace Domain.Logic.Entities.Anuidade.Poco.Cobranca
{
    using Architecture;
    using Autenticacao;
    using ConstantTypes.Anuidade.Cobranca;
    using ConstantTypes.Processo.Administrativo;

    public class GerarDocumentoAnuidadeCobrancaPoco : BaseEntity
    {
        public int AnuidadeCobrancaID { get; set; }
        public int AreaCadastroID { get; set; }
        public int UsuarioAssinaturaID { get; set; }
        public ETipoAssinaturaDocumento TipoAssinaturaDocumentoValorID { get; set; }
        public string TextoDocumento { get; set; }
        public ETipoDocumentoAnuidadeCobranca TipoDocumentoValorID { get; set; }
        public Usuario UsuarioAssinatura { get; set; }

        public override bool EstadoValido()
        {
            if (TipoDocumentoValorID == ETipoDocumentoAnuidadeCobranca.Notificação_de_Lançamento_de_Cobrança_de_Anuidade)
            {
                if (string.IsNullOrWhiteSpace(TextoDocumento))
                    AdicionarQuebraDeRegra("Obrigatório informar a Notificação de Lançamento!");
                else if (!TextoDocumento.Contains("NumeroOficio"))
                    AdicionarQuebraDeRegra("O texto da Notificação de Lançamento deve conter o parâmetro NumeroOficio!");
                else if (!TextoDocumento.Contains("UsuarioAssinatura"))
                    AdicionarQuebraDeRegra("O texto da Notificação de Lançamento deve conter o parâmetro UsuarioAssinatura!");
            }
            else
            {
                if (string.IsNullOrWhiteSpace(TextoDocumento))
                    AdicionarQuebraDeRegra("Obrigatório informar o Despacho de Cancelamento!");
                else if (!TextoDocumento.Contains("UsuarioAssinatura"))
                    AdicionarQuebraDeRegra("O texto do Despacho de Cancelamento deve conter o parâmetro UsuarioAssinatura!");
            }

            return EhValido;
        }
    }
}