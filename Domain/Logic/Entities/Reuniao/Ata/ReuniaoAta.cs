namespace Domain.Logic.Entities.Reuniao.Ata
{
    using System;
    using Architecture;
    using ConstantTypes;
    using Autenticacao;
    using static System.DateTime;

    public class ReuniaoAta : BaseEntity
    {
        public ReuniaoAta() { }

        public ReuniaoAta(string titulo, string texto, int usuarioID)
        {
            Titulo = titulo;
            Texto = texto;
            UsuarioCadastroID = usuarioID;
            DataCadastro = DateTime.Now;
            SituacaoValorID = ESituacaoReuniaoAta.ATIVO;
        }

        public int ReuniaoAtaID { get; set; }
        public int ReuniaoID { get; set; }
        public string Titulo { get; set; }
        public string Texto { get; set; }
        public ESituacaoReuniaoAta SituacaoValorID { get; set; }
        public int UsuarioCadastroID { get; set; }
        public DateTime DataCadastro { get; set; }
        public int? UsuarioAtualizacaoID { get; set; }
        public DateTime? DataAtualizacao { get; set; }

        public virtual Votacao.Reuniao Reuniao { get; set; }
        public virtual Usuario UsuarioCadastro { get; set; }
        public virtual Usuario UsuarioAtualizacao { get; set; }

        public override bool EstadoValido()
        {
            if(string.IsNullOrEmpty(Titulo))
                AdicionarQuebraDeRegra("Informe o título da Ata!");

            if (string.IsNullOrEmpty(Texto))
                AdicionarQuebraDeRegra("Informe o texto da Ata!");

            if (SituacaoValorID <= 0)
                AdicionarQuebraDeRegra("Obrigatório informar a situação!");

            if (UsuarioCadastroID <= 0)
                AdicionarQuebraDeRegra("Obrigatório informar o usuário de cadastro!");

            if (DataCadastro == MinValue)
                AdicionarQuebraDeRegra("Obrigatório informar a data de cadastro!");

            return EhValido;
        }
    }
}
