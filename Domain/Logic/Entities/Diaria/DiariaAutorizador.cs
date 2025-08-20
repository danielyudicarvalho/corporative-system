namespace Domain.Logic.Entities.Diaria
{
    using Administracao;
    using Architecture;
    using Autenticacao;
    using Commons.Util;
    using ConstantTypes;
    using System;
    using static System.DateTime;

    public class DiariaAutorizador : BaseEntity
    {
        public int DiariaAutorizadorID { get; set; }
        public int CargoID { get; set; }
        public ESituacaoDiariaAutorizador SituacaoValorID { get; set; }
        public int UsuarioCadastroID { get; set; }
        public DateTime DataCadastro { get; set; }
        public int? UsuarioAtualizacaoID { get; set; }
        public DateTime? DataAtualizacao { get; set; }

        public virtual Cargo Cargo { get; set; }
        public virtual Usuario UsuarioCadastro { get; set; }
        public virtual Usuario UsuarioAtualizacao { get; set; }

        public override bool EstadoValido()
        {
            if (CargoID <= 0 || Cargo == null)
                AdicionarQuebraDeRegra("Obrigatório informar o cargo!");
            else
            {
                Cargo.VerificaSeEstaComSituacao(ESituacaoCargo.ATIVO);
                if (!Cargo.EhValido)
                {
                    EhValido = false;
                    AdicionarMensagens(Cargo.ObterMensagens());
                }
            }

            if (SituacaoValorID <= 0)
                AdicionarQuebraDeRegra("Obrigatório informar a situação!");

            if (UsuarioCadastroID <= 0)
                AdicionarQuebraDeRegra("Obrigatório informar o usuário de cadastro!");

            if (DataCadastro == MinValue)
                AdicionarQuebraDeRegra("Obrigatório informar a data de cadastro!");

            return EhValido;
        }

        internal void ConfigurarCamposInsercao(int usuarioID)
        {
            DataCadastro = Now;
            UsuarioCadastroID = usuarioID;
            SituacaoValorID = ESituacaoDiariaAutorizador.ATIVO;
        }

        public override string ToString()
        {
            return Cargo?.Nome;
        }

        public void Cancelar(int usuarioID)
        {
            VerificaSePodeSerCancelado();
            if (!EhValido) return;

            SituacaoValorID = ESituacaoDiariaAutorizador.CANCELADO;
            DataAtualizacao = Now;
            UsuarioAtualizacaoID = usuarioID;
        }

        private void VerificaSePodeSerCancelado()
        {
            if (SituacaoValorID == ESituacaoDiariaAutorizador.ATIVO) return;

            AdicionarQuebraDeRegra($"Não é permitido cancelar autorizador com a situação {SituacaoValorID.Descricao()}!");
        }
    }
}