namespace Domain.Logic.Entities.Diaria.AlcadaAprovacao
{
    using Administracao;
    using Architecture;
    using Autenticacao;
    using ConstantTypes;
    using System;
    using static System.DateTime;

    public class DiariaAlcadaAprovacaoAprovador : BaseEntity
    {
        public int DiariaAlcadaAprovacaoAprovadorID { get; set; }
        public int DiariaAlcadaAprovacaoID { get; set; }
        public int AreaID { get; set; }
        public int CargoID { get; set; }
        public int Ordem { get; set; }
        public ESituacaoDiariaAlcadaAprovacaoAprovador SituacaoValorID { get; set; }
        public int UsuarioCadastroID { get; set; }
        public DateTime DataCadastro { get; set; }
        public int? UsuarioAtualizacaoID { get; set; }
        public DateTime? DataAtualizacao { get; set; }

        public virtual DiariaAlcadaAprovacao AlcadaAprovacao { get; set; }
        public virtual Area Area { get; set; }
        public virtual Cargo Cargo { get; set; }
        public virtual Usuario UsuarioCadastro { get; set; }
        public virtual Usuario UsuarioAtualizacao { get; set; }

        public override bool EstadoValido()
        {
            if (AreaID <= 0 || Area == null)
                AdicionarQuebraDeRegra("Obrigatório informar a área!");
            else
            {
                Area.VerificaSeEstaComSituacao(ESituacaoArea.ATIVA);
                if (!Area.EhValido)
                {
                    EhValido = false;
                    AdicionarMensagens(Area.ObterMensagens());
                }
            }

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

            if (Ordem < 0)
                AdicionarQuebraDeRegra("Obrigatório informar a ordem!");

            if (SituacaoValorID <= 0)
                AdicionarQuebraDeRegra("Obrigatório informar a situação!");

            if (UsuarioCadastroID <= 0)
                AdicionarQuebraDeRegra("Obrigatório informar o usuário de cadastro!");

            if (DataCadastro == MinValue)
                AdicionarQuebraDeRegra("Obrigatório informar a data de cadastro!");

            return EhValido;
        }

        public override string ToString()
        {
            return $"{Area} - {Cargo.Nome} - {Ordem}";
        }

        internal void ConfigurarCamposInsercao(int usuarioID)
        {
            DataCadastro = Now;
            UsuarioCadastroID = usuarioID;
            SituacaoValorID = ESituacaoDiariaAlcadaAprovacaoAprovador.ATIVO;
        }

        public void Cancelar(int usuarioID)
        {
            VerificaSePodeSerCancelado();
            if (!EhValido) return;

            SituacaoValorID = ESituacaoDiariaAlcadaAprovacaoAprovador.CANCELADO;
            DataAtualizacao = Now;
            UsuarioAtualizacaoID = usuarioID;
        }

        private void VerificaSePodeSerCancelado()
        {
            if (SituacaoValorID == ESituacaoDiariaAlcadaAprovacaoAprovador.ATIVO) return;

            AdicionarQuebraDeRegra($"O aprovador {this} já foi cancelado!");
        }
    }
}