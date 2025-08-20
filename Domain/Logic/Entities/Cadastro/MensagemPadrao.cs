namespace Domain.Logic.Entities.Cadastro
{
    using Architecture;
    using Autenticacao;
    using Commons.Util;
    using ConstantTypes;
    using ConstantTypes.Cadastro;
    using System;
    using System.Linq;

    public class MensagemPadrao : BaseEntity
    {
        public int MensagemPadraoID { get; set; }
        public string Mensagem { get; set; }
        public int QuantidadeDeArgumentos { get; set; }
        public ETipoMensagemPadrao TipoMensagemPadraoValorID { get; set; }
        public bool EhHtml { get; set; }
        public ESituacao SituacaoValorID { get; set; }
        public DateTime DataCadastro { get; set; }
        public int UsuarioCadastroID { get; set; }
        public DateTime? DataAtualizacao { get; set; }
        public int? UsuarioAtualizacaoID { get; set; }
        public string Titulo { get; set; }

        public virtual Usuario UsuarioCadastro { get; set; }
        public virtual Usuario UsuarioAtualizacao { get; set; }

        public string MensagemFormatada { get; set; }

        public override bool EstadoValido()
        {
            throw new NotImplementedException();
        }

        internal void FormatarMensagem(object[] parametros)
        {
            MensagemFormatada = Mensagem;

            if (!(parametros?.Any() ?? false)) return;

            try
            {
                MensagemFormatada = string.Format(Mensagem, parametros);
            }
            catch
            {
                AdicionarQuebraDeRegra($"Não foi possível formatar a mensagem do tipo {TipoMensagemPadraoValorID.Descricao()}, verifique o corpo da mensagem e a quantidade de parametros necessários!");
            }
        }
    }
}