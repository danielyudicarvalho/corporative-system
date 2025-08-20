namespace Domain.Logic.Entities.Administracao
{
    using Architecture;
    using Autenticacao;
    using Commons.Util;
    using ConstantTypes;
    using System;
    using static System.DateTime;

    public class AreaRamal : BaseEntity
    {
        public int AreaRamalID { get; set; }
        public int AreaID { get; set; }
        public int Ramal { get; set; }
        public ESituacaoAreaRamal SituacaoValorID { get; set; }
        public DateTime DataCadastro { get; set; }
        public DateTime? DataAtualizacao { get; set; }
        public int UsuarioCadastroID { get; set; }
        public int? UsuarioAtualizacaoID { get; set; }

        public virtual Area Area { get; set; }
        public virtual Usuario UsuarioCadastro { get; set; }
        public virtual Usuario UsuarioAtualizacao { get; set; }

        public override bool EstadoValido()
        {
            if (Ramal <= 0)
                AdicionarQuebraDeRegra("Obrigatório informar o Ramal!");

            if (SituacaoValorID <= 0)
                AdicionarQuebraDeRegra("Obrigatório informar a Situação!");

            if (DataCadastro == MinValue)
                AdicionarQuebraDeRegra("Obrigatório informar a Data de Cadastro!");

            if (UsuarioCadastroID <= 0)
                AdicionarQuebraDeRegra("Obrigatório informar o Usuário de Cadastro!");

            return EhValido;
        }

        internal void ConfigurarCamposInsercao(int usuarioID)
        {
            DataCadastro = Now;
            UsuarioCadastroID = usuarioID;
            SituacaoValorID = ESituacaoAreaRamal.ATIVO;
        }

        internal void Cancelar(int usuarioID)
        {
            VerificaSeEstaComsituacao(ESituacaoAreaRamal.ATIVO);
            if(!EhValido) return;

            SituacaoValorID = ESituacaoAreaRamal.CANCELADO;
            DataAtualizacao = Now;
            UsuarioAtualizacaoID = usuarioID;
        }

        private void VerificaSeEstaComsituacao(ESituacaoAreaRamal situacaoValorID)
        {
            if (SituacaoValorID == situacaoValorID) return;

            AdicionarQuebraDeRegra($"O ramal {Ramal} não está {situacaoValorID.Descricao()}!");
        }
    }
}