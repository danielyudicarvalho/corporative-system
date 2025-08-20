namespace Domain.Logic.Entities.Cadastro
{
    using Architecture;
    using Commons.Util;
    using ConstantTypes;
    using ConstantTypes.Cadastro;
    using Entities.Autenticacao;
    using System;
    using static System.DateTime;

    public class Motivo : BaseEntity
    {
        public int MotivoID { get; set; }
        public ETipoMotivo TipoMotivoValorID { get; set; }
        public string Descricao { get; set; }
        public int? ValorID { get; set; }
        public ESituacaoMotivo SituacaoValorID { get; set; }
        public int UsuarioCadastroID { get; set; }
        public DateTime DataCadastro { get; set; }
        public int? UsuarioAtualizacaoID { get; set; }
        public DateTime? DataAtualizacao { get; set; }

        public virtual Valor Valor { get; set; }
        public virtual Usuario UsuarioCadastro { get; set; }
        public virtual Usuario UsuarioAtualizacao { get; set; }

        public override bool EstadoValido()
        {
            if (string.IsNullOrWhiteSpace(Descricao))
                AdicionarQuebraDeRegra("Obrigatório informar a descrição!");

            if (TipoMotivoValorID <= 0)
                AdicionarQuebraDeRegra("Obrigatório informar o tipo do motivo!");

            if (SituacaoValorID <= 0)
                AdicionarQuebraDeRegra("Obrigatório informar a situação!");

            if (UsuarioCadastroID <= 0)
                AdicionarQuebraDeRegra("Obrigatório informar o usuário de cadastro!");

            if (DataCadastro == MinValue)
                AdicionarQuebraDeRegra("Obrigatório informar a data de cadastro!");

            return EhValido;
        }

        internal void VerificaSeEstaComSituacao(ESituacaoMotivo situacaoValorID)
        {
            if (SituacaoValorID == situacaoValorID) return;

            AdicionarQuebraDeRegra($"O motivo não está com a situação {situacaoValorID.Descricao()}!");
        }

        internal void VerificaSePodeSerUtilizado(ETipoMotivo tipo)
        {
            VerificaSeEstaComSituacao(ESituacaoMotivo.ATIVO);
            if (!EhValido) return;

            if (tipo == TipoMotivoValorID) return;

            AdicionarQuebraDeRegra($"O motivo {Descricao} não é do tipo {tipo.Descricao().ToLower()}!");
        }

        internal void VerificaSePodeSerUtilizado(ETipoMotivo tipo, int valorID)
        {
            VerificaSePodeSerUtilizado(tipo);
            if (!EhValido) return;

            if (ValorID == valorID) return;

            AdicionarQuebraDeRegra($"O motivo {Descricao} não é para o valor informado!");
        }

        public override string ToString()
        {
            return Descricao;
        }
    }
}