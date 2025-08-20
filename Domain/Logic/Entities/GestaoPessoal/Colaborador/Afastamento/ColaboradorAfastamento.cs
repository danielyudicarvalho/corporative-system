namespace Domain.Logic.Entities.GestaoPessoal.Colaborador.Afastamento
{
    using Commons.Util;
    using Domain.Architecture;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.Entities.Autenticacao;    
    using System;
    using static System.DateTime;
    public class ColaboradorAfastamento : BaseEntity
    {
        public ColaboradorAfastamento()  { }

        public ColaboradorAfastamento(int tipoAfastamentoColaboradorID, DateTime dataInicio, DateTime? dataPrevisaoTermino, int usuarioID)
        {
            TipoAfastamentoColaboradorID = tipoAfastamentoColaboradorID;
            DataInicio = dataInicio;
            DataPrevisaoTermino = dataPrevisaoTermino;
            UsuarioCadastroID = usuarioID;
            DataCadastro = Now;
            SituacaoValorID = ESituacaoAfastamentoColaborador.ATIVO;
        }

        public int ColaboradorAfastamentoID { get; set; }
        public int ColaboradorID { get; set; }
        public int TipoAfastamentoColaboradorID { get; set; }
        public ESituacaoAfastamentoColaborador SituacaoValorID { get; set; }

        public DateTime DataInicio { get; set; }
        public DateTime? DataPrevisaoTermino { get; set; }
        public DateTime? DataTermino { get; set; }

        public int UsuarioCadastroID { get; set; }
        public DateTime DataCadastro { get; set; }
        public DateTime? DataAtualizacao { get; set; }
        public int? UsuarioAtualizacaoID { get; set; }

        public bool PodeFinalizar => DataInicio < Today;

        public bool PodeCancelar => DataInicio >= Today;


        public virtual TipoAfastamentoColaborador TipoAfastamento { get; set; }
        public virtual Colaborador Colaborador { get; set; }
        public virtual Usuario UsuarioCadastro { get; set; }
        public virtual Usuario UsuarioAtualizacao { get; set; }

        internal bool AfastamentoEstaValido() 
        {
            return SituacaoValorID == ESituacaoAfastamentoColaborador.ATIVO && DataInicio <= Today && !DataTermino.HasValue;
        }

        private void VerificaSeEstaComSituacao(ESituacaoAfastamentoColaborador situacaoValorID)
        {
            if (SituacaoValorID == situacaoValorID) return;

            AdicionarQuebraDeRegra($"O afastamento {TipoAfastamento} não está {situacaoValorID.Descricao()}!");
        }

        internal void Finalizar(int usuarioID)
        {
            VerificaSeEstaComSituacao(ESituacaoAfastamentoColaborador.ATIVO);

            if (!PodeFinalizar)
                AdicionarQuebraDeRegra($"O afastamento {TipoAfastamento} ainda não iniciou, portanto o mesmo deve ser CANCELADO!");

            if (!EhValido) return;

            DataTermino = Now;

            AtualizarSituacao(ESituacaoAfastamentoColaborador.FINALIZADO, usuarioID);
        }

        internal void Cancelar(int usuarioID) 
        {
            VerificaSeEstaComSituacao(ESituacaoAfastamentoColaborador.ATIVO);

            if (!PodeCancelar)
                AdicionarQuebraDeRegra($"O afastamento {TipoAfastamento} já está ativo, portanto o mesmo deve ser FINALIZADO!");

            if (!EhValido) return;

            AtualizarSituacao(ESituacaoAfastamentoColaborador.CANCELADO,usuarioID);
        }

        private void AtualizarSituacao(ESituacaoAfastamentoColaborador situacaoValorID, int usuarioID)
        {
            SituacaoValorID = situacaoValorID;
            UsuarioAtualizacaoID = usuarioID;
            DataAtualizacao = Now;
        }


        public override bool EstadoValido()
        {
            if (TipoAfastamentoColaboradorID <= 0)
                AdicionarQuebraDeRegra("Informe o Tipo do Afastamento!");

            if (DataInicio == MinValue)
                AdicionarQuebraDeRegra("Informe a Data de início!");

            if (DataInicio > DataPrevisaoTermino)
                AdicionarQuebraDeRegra("A Data de início não pode ser maior que Data de Previsão de Término!");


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
