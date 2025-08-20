namespace Domain.Logic.Entities.Autenticacao
{
    using Architecture;
    using Commons.Util;
    using ConstantTypes;
    using ConstantTypes.Administracao;
    using System;
    using static System.DateTime;

    public class UsuarioConfiguracaoNotificacao : BaseEntity
    {
        public int UsuarioConfiguracaoNotificacaoID { get; set; }
        public int UsuarioID { get; set; }
        public ETipoConfiguracaoNotificacao TipoValorID { get; set; }
        public bool ReceberNotificacaoEmail { get; set; }
        public bool ReceberNotificacaoSistema { get; set; }
        public DateTime DataCadastro { get; set; }
        public DateTime? DataAtualizacao { get; set; }
        public ESituacaoUsuarioConfiguracaoNotificacao SituacaoValorID { get; set; }

        public virtual Usuario Usuario { get; set; }

        public override bool EstadoValido()
        {
            if (TipoValorID <= 0)
                AdicionarQuebraDeRegra("Obrigatório informar o tipo!");

            if (SituacaoValorID <= 0)
                AdicionarQuebraDeRegra("Obrigatório informar a situação!");

            if (DataCadastro == MinValue)
                AdicionarQuebraDeRegra("Obrigatório informar a data de cadastro!");

            return EhValido;
        }

        public override string ToString()
        {
            return $"{TipoValorID.Descricao()} - receber notificações por e-mail: {ReceberNotificacaoEmail.SimNao()} e por e-CREa: {ReceberNotificacaoSistema.SimNao()}!";
        }

        internal void ConfigurarCamposInsercao()
        {
            DataCadastro = Now;
            SituacaoValorID = ESituacaoUsuarioConfiguracaoNotificacao.ATIVA;
        }

        internal void Cancelar()
        {
            if (SituacaoValorID == ESituacaoUsuarioConfiguracaoNotificacao.CANCELADA)
            {
                AdicionarQuebraDeRegra($"Não é permitido cancelar configuração/notificação com a situação {SituacaoValorID.Descricao()}!");
                return;
            }

            SituacaoValorID = ESituacaoUsuarioConfiguracaoNotificacao.CANCELADA;
            DataAtualizacao = Now;
        }
    }
}