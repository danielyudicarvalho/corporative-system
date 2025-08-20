namespace Domain.Logic.Entities.GestaoPessoal.Colaborador.Acesso
{
    using Commons.Util;
    using Domain.Architecture;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.Entities.Autenticacao;
    using System;
    using static System.DateTime;
    public class ColaboradorAcessoForaExpediente : BaseEntity
    {
        public ColaboradorAcessoForaExpediente() {}

        public ColaboradorAcessoForaExpediente(DateTime dataInicio, DateTime dataFinal, int usuarioID)
        {
            DataInicio = dataInicio;
            DataFinal = dataFinal;
            DataCadastro = Now;
            UsuarioCadastroID = usuarioID;
            SituacaoValorID = ESituacaoColaboradorAcesso.ATIVO;
        }

        public int ColaboradorAcessoForaExpedienteID { get; set; }
        public int ColaboradorID { get; set; }
        public DateTime DataInicio { get; set; }
        public DateTime DataFinal { get; set; }
        public ESituacaoColaboradorAcesso SituacaoValorID { get; set; }
        public int UsuarioCadastroID { get; set; }
        public DateTime DataCadastro { get; set; }
        public DateTime? DataAtualizacao { get; set; }
        public int? UsuarioAtualizacaoID { get; set; }

        public virtual Colaborador Colaborador { get; set; }
        public virtual Usuario UsuarioCadastro { get; set; }
        public virtual Usuario UsuarioAtualizacao { get; set; }

        public bool PodeCancelar => DataFinal > Now;

        internal bool AcessoEstaValido()
        {
            return SituacaoValorID == ESituacaoColaboradorAcesso.ATIVO && DataInicio <= Now && DataFinal >= Now;
        }

        private void VerificaSeEstaComSituacao(ESituacaoColaboradorAcesso situacaoValorID)
        {
            if (SituacaoValorID == situacaoValorID) return;

            AdicionarQuebraDeRegra($"O acesso não está {situacaoValorID.Descricao()}!");
        }

        internal void Cancelar(int usuarioID)
        {
            VerificaSeEstaComSituacao(ESituacaoColaboradorAcesso.ATIVO);

            if (!PodeCancelar)
                AdicionarQuebraDeRegra($"O acesso já está ativo!");

            if (!EhValido) return;

            AtualizarSituacao(ESituacaoColaboradorAcesso.CANCELADO, usuarioID);
        }

        private void AtualizarSituacao(ESituacaoColaboradorAcesso situacaoValorID, int usuarioID)
        {
            SituacaoValorID = situacaoValorID;
            UsuarioAtualizacaoID = usuarioID;
            DataAtualizacao = Now;
        }

        public override bool EstadoValido()
        {
            if (DataInicio == MinValue)
                AdicionarQuebraDeRegra("Informe a Data de início!");

            if (DataInicio > DataFinal)
                AdicionarQuebraDeRegra("A hora de início não pode ser maior que hora Final!");

            if (DataInicio.Date != DataFinal.Date)
                AdicionarQuebraDeRegra("O período  de acesso não pode extrapolar um dia!");

            if (DataInicio.Date < Today)
                AdicionarQuebraDeRegra("A data de início não deve ser retroativa!");

            if(DataFinal < Now)
                AdicionarQuebraDeRegra("O acesso não deve ser retroativa!");

            if (SituacaoValorID <= 0)
                AdicionarQuebraDeRegra("Obrigatório informar a Situação!");

            if (DataCadastro == MinValue)
                AdicionarQuebraDeRegra("Obrigatório informar a Data de Cadastro!");

            if (UsuarioCadastroID <= 0)
                AdicionarQuebraDeRegra("Obrigatório informar o Usuário de Cadastro!");

            return EhValido;    
        }
    }
}
