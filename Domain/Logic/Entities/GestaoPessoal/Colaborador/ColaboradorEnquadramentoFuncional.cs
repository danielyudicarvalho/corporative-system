namespace Domain.Logic.Entities.GestaoPessoal.Colaborador
{
    using Administracao;
    using Architecture;
    using Autenticacao;
    using Commons.Util;
    using ConstantTypes;
    using System;
    using static System.DateTime;
    public class ColaboradorEnquadramentoFuncional : BaseEntity
    {

        public ColaboradorEnquadramentoFuncional() { }

        public ColaboradorEnquadramentoFuncional(int cargoID, DateTime dataInicio)
        {
            CargoID = cargoID;
            DataInicio = dataInicio;
        }

        public int ColaboradorEnquadramentoFuncionalID { get; set; }
        public int ColaboradorID { get; set; }
        public int CargoID { get; set; }
        public DateTime DataInicio { get; set; }
        public DateTime? DataFinal { get; set; }
        public ESituacaoColaboradorEnquadramentoFuncional SituacaoValorID { get; set; }
        public int UsuarioCadastroID { get; set; }
        public int? UsuarioAtualizacaoID { get; set; }

        public virtual Colaborador Colaborador { get; set; }
        public virtual Cargo Cargo { get; set; }
        public virtual Usuario UsuarioCadastro { get; set; }
        public virtual Usuario UsuarioAtualizacao { get; set; }

        public override bool EstadoValido()
        {
            ValidarCargo();

            if (SituacaoValorID <= 0)
                AdicionarQuebraDeRegra("Obrigatório informar a Situação!");

            if (DataInicio == MinValue)
                AdicionarQuebraDeRegra("Obrigatório informar a Data de Início!");
            else if (DataInicio > Today)
                AdicionarQuebraDeRegra($"A Data de Início não pode ser maior que {Today.ToShortDateString()}!");

            if (UsuarioCadastroID <= 0)
                AdicionarQuebraDeRegra("Obrigatório informar o Usuário de Cadastro!");

            return EhValido;
        }

        private void ValidarCargo()
        {
            if (CargoID <= 0 || Cargo == null)
            {
                AdicionarQuebraDeRegra("Obrigatório informar o Cargo!");
                return;
            }

            Cargo.VerificaSeEstaComSituacao(ESituacaoCargo.ATIVO);

            if (!Cargo.EhValido)
                AdicionarQuebrasDeRegra(Cargo.ObterMensagens());
        }

        internal void ConfigurarCamposInsercao(int usuarioID)
        {
            UsuarioCadastroID = usuarioID;
            SituacaoValorID = ESituacaoColaboradorEnquadramentoFuncional.ATIVO;
        }

        internal void Cancelar(int usuarioID)
        {
            if (SituacaoValorID != ESituacaoColaboradorEnquadramentoFuncional.ATIVO)
            {
                AdicionarQuebraDeRegra($"Não é possível cancelar o enquadramento {Cargo?.Nome} porque ele está {SituacaoValorID.Descricao()}!");
                return;
            }

            SituacaoValorID = ESituacaoColaboradorEnquadramentoFuncional.CANCELADO;
            UsuarioAtualizacaoID = usuarioID;
        }

        internal void Finalizar(int usuarioID)
        {
            if (SituacaoValorID != ESituacaoColaboradorEnquadramentoFuncional.ATIVO)
            {
                AdicionarQuebraDeRegra($"Não é possível finalizar o enquadramento {Cargo?.Nome} porque ele está {SituacaoValorID.Descricao()}!");
                return;
            }

            SituacaoValorID = ESituacaoColaboradorEnquadramentoFuncional.FINALIZADO;
            DataFinal = Now;
            UsuarioAtualizacaoID = usuarioID;
        }
    }
}