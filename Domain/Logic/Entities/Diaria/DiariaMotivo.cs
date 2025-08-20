namespace Domain.Logic.Entities.Diaria
{
    using Cadastro;
    using Administracao;
    using Architecture;
    using Autenticacao;
    using Commons.Util;
    using ConstantTypes;
    using ConstantTypes.Diaria;
    using System;
    using System.Collections.Generic;
    using static System.DateTime;

    public class DiariaMotivo : BaseEntity
    {
        public int DiariaMotivoID { get; set; }
        public string Descricao { get; set; }
        public ETipoDiariaMotivo TipoMotivoValorID { get; set; }
        public ESituacaoDiariaMotivo SituacaoValorID { get; set; }
        public int UsuarioCadastroID { get; set; }
        public DateTime DataCadastro { get; set; }
        public int? UsuarioAtualizacaoID { get; set; }
        public DateTime? DataAtualizacao { get; set; }

        public int? ValorID { get; set; }

        public virtual Valor Valor { get; set; }
        public virtual Usuario UsuarioCadastro { get; set; }
        public virtual Usuario UsuarioAtualizacao { get; set; }
        public virtual ICollection<ConfiguracaoModulo> Configuracoes { get; set; }

        public EDiariaMotivo EDiariaMotivo => (EDiariaMotivo)DiariaMotivoID;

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

        internal void VerificaSeEstaComSituacao(ESituacaoDiariaMotivo situacaoValorID)
        {
            if (SituacaoValorID == situacaoValorID) return;

            AdicionarQuebraDeRegra($"O motivo não está com a situação {situacaoValorID.Descricao()}!");
        }

        internal void VerificaSePodeSerUtilizado(ETipoDiariaMotivo tipo)
        {
            VerificaSeEstaComSituacao(ESituacaoDiariaMotivo.ATIVO);
            if (!EhValido) return;

            if (tipo == TipoMotivoValorID) return;

            AdicionarQuebraDeRegra($"O motivo {Descricao} não é do tipo {tipo.Descricao().ToLower()}!");
        }

        public override string ToString()
        {
            return Descricao;
        }
    }
}