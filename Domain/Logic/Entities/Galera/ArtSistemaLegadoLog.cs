namespace Domain.Logic.Entities.Galera
{
    using Architecture;
    using Autenticacao;
    using System;
    using static System.DateTime;

    public class ArtSistemaLegadoLog : BaseEntity
    {
        public const string AcaoIncluir = "Incluir";
        public const string AcaoAlterar = "Alterar";

        public ArtSistemaLegadoLog() { }

        public ArtSistemaLegadoLog(long artID, string cpfProfissional, string numeroART, string jsonOriginal, int usuarioID)
        {
            ArtID = artID;
            CpfProfissional = cpfProfissional;
            NumeroART = numeroART;
            Acao = AcaoIncluir;
            JsonOriginal = jsonOriginal;
            DataCadastro = Now;
            UsuarioCadastroID = usuarioID;
        }

        public ArtSistemaLegadoLog(long artID, string cpfProfissional, string numeroART, string jsonOriginal, string jsonAtualizado, int usuarioID)
        {
            ArtID = artID;
            CpfProfissional = cpfProfissional;
            NumeroART = numeroART;
            Acao = AcaoAlterar;
            JsonOriginal = jsonOriginal;
            JsonAtualizado = jsonAtualizado;
            DataCadastro = Now;
            UsuarioCadastroID = usuarioID;
        }

        public int ArtSistemaLegadoLogID { get; set; }
        public long ArtID { get; set; }
        public string CpfProfissional { get; set; }
        public string NumeroART { get; set; }
        public string Acao { get; set; }
        public string JsonOriginal { get; set; }
        public string JsonAtualizado { get; set; }
        public int UsuarioCadastroID { get; set; }
        public DateTime DataCadastro { get; set; }

        public virtual Usuario UsuarioCadastro { get; set; }

        public override bool EstadoValido()
        {
            if (ArtID <= 0)
                AdicionarQuebraDeRegra("Obrigatório informar a ART!");

            if (string.IsNullOrWhiteSpace(Acao))
                AdicionarQuebraDeRegra("Obrigatório informar a ação!");

            if (string.IsNullOrWhiteSpace(NumeroART))
                AdicionarQuebraDeRegra("Obrigatório informar o número da ART!");

            if (string.IsNullOrWhiteSpace(CpfProfissional))
                AdicionarQuebraDeRegra("Obrigatório informar o cpf do profissional!");

            if (string.IsNullOrWhiteSpace(JsonOriginal))
                AdicionarQuebraDeRegra("Obrigatório informar o json original!");

            if (string.IsNullOrWhiteSpace(JsonAtualizado) && Acao == AcaoAlterar)
                AdicionarQuebraDeRegra("Obrigatório informar o json atualizado!");

            if (UsuarioCadastroID <= 0)
                AdicionarQuebraDeRegra("Obrigatório informar o usuário de cadastro!");

            if (DataCadastro == MinValue)
                AdicionarQuebraDeRegra("Obrigatório informar a data de cadastro!");

            return EhValido;
        }
    }
}