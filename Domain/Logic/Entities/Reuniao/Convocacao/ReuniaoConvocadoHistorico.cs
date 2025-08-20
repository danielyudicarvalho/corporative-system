namespace Domain.Logic.Entities.Reuniao.Convocacao
{
    using Architecture;
    using Autenticacao;
    using Cadastro.Arquivo;
    using ConstantTypes.Reuniao;
    using System;
    using static System.DateTime;

    public class ReuniaoConvocadoHistorico : BaseEntity
    {
        public ReuniaoConvocadoHistorico() { }

        internal ReuniaoConvocadoHistorico(DateTime dataLeitura, int usuarioID)
        {
            DataLeitura = dataLeitura;
            InformarUsuarioDataCadastroAcao(usuarioID,EAcaoReuniaoConvocado.Convocação_Visualizada);
        }

        internal ReuniaoConvocadoHistorico(ETipoConfirmacaoPresenca tipo, int usuarioID)
        {
            
            TipoConfirmacaoValorID = tipo;
            InformarUsuarioDataCadastroAcao(usuarioID, EAcaoReuniaoConvocado.Presença__Ausência);
        }

        internal ReuniaoConvocadoHistorico(string justificativa, SumarioAnexo sumarioAnexo, int usuarioID)
        {

            Justificativa = justificativa;
            TipoConfirmacaoValorID = ETipoConfirmacaoPresenca.Justificativa_de_Ausência_Informada;
            SumarioAnexo = sumarioAnexo;
            SumarioAnexoID = sumarioAnexo?.SumarioAnexoID;
            InformarUsuarioDataCadastroAcao(usuarioID, EAcaoReuniaoConvocado.Presença__Ausência);
        }

        internal ReuniaoConvocadoHistorico(Usuario usuario, string email, int usuarioID)
        {
            Email = email;
            Usuario = usuario;
            UsuarioID = usuario?.UsuarioID;
            InformarUsuarioDataCadastroAcao(usuarioID,EAcaoReuniaoConvocado.Novo);
        }

        internal ReuniaoConvocadoHistorico(EAcaoReuniaoConvocado acao, DateTime dataEnvio, string email, string texto, Usuario usuario, int usuarioID)
        {
            DataEnvio = dataEnvio;
            UsuarioEnvioID = usuarioID;
            Email = email;
            Texto = texto;
            AcaoValorID = acao;
            Usuario = usuario;
            UsuarioID = usuario?.UsuarioID;
            InformarUsuarioDataCadastroAcao(usuarioID, acao);
        }

        internal ReuniaoConvocadoHistorico(int usuarioID)
        {
            InformarUsuarioDataCadastroAcao(usuarioID, EAcaoReuniaoConvocado.Cancelar);
        }

        public int ReuniaoConvocadoHistoricoID { get; set; }
        public int ReuniaoConvocadoID { get; set; }
        public DateTime? DataEnvio { get; set; }
        public DateTime? DataLeitura { get; set; }
        public string Justificativa { get; set; }
        public int? SumarioAnexoID { get; set; }
        public string Email { get; set; }
        public string Texto { get; set; }
        public int? UsuarioID { get; set; }
        public ETipoConfirmacaoPresenca? TipoConfirmacaoValorID { get; set; }
        public EAcaoReuniaoConvocado AcaoValorID { get; set; }
        public int? UsuarioEnvioID { get; set; }
        public int UsuarioCadastroID { get; set; }
        public DateTime DataCadastro { get; set; }

        public virtual ReuniaoConvocado Convocado { get; set; }
        public virtual SumarioAnexo SumarioAnexo { get; set; }
        public virtual Usuario UsuarioEnvio { get; set; }
        public virtual Usuario UsuarioCadastro { get; set; }
        public virtual Usuario Usuario { get; set; }

        public override bool EstadoValido()
        {
            if (AcaoValorID <= 0)
                AdicionarQuebraDeRegra("Ação não foi informada!");

            if (DataCadastro == MinValue)
                AdicionarQuebraDeRegra("Obrigatório informar a data de cadastro!");

            if (UsuarioCadastroID <= 0)
                AdicionarQuebraDeRegra("Obrigatório informar o usuário de cadastro!");

            if(AcaoValorID == EAcaoReuniaoConvocado.Reenvio && string.IsNullOrEmpty(Texto))
                AdicionarQuebraDeRegra("Obrigatório informar o Texto do reenvio da convocação!");

            return EhValido;
        }

        private void InformarUsuarioDataCadastroAcao(int usuarioID,EAcaoReuniaoConvocado acao)
        {
            AcaoValorID = acao;
            UsuarioCadastroID = usuarioID;
            DataCadastro = Now;
        }
    }
}