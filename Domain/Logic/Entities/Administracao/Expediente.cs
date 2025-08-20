namespace Domain.Logic.Entities.Administracao
{
    using Domain.Architecture;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.Entities.Autenticacao;
    using System;
    using static System.DateTime;
    public class Expediente : BaseEntity
    {
        public int ExpedienteID { get; set; }             
        public int? PerfilID { get; set; }
        public TimeSpan Inicio { get; set; }
        public TimeSpan Fim {  get; set; }
        public DateTime? Data {  get; set; }
        public ESituacaoExpediente SituacaoValorID { get; set; }
        public int UsuarioCadastroID { get; set; }
        public DateTime DataCadastro { get; set; }
        public int? UsuarioAtualizacaoID { get; set; }
        public DateTime? DataAtualizacao { get; set; }

        
        public virtual Perfil Perfil { get; set; }
        public virtual Usuario UsuarioCadastro { get; set; }
        public virtual Usuario UsuarioAtualizacao { get; set; }


        public void VerificaSeHorarioEstaDentroDoExpediente() 
        { 
            var horaAtual = new TimeSpan(Now.Hour,Now.Minute,0);

            if (horaAtual < Inicio || horaAtual > Fim)
                AdicionarQuebraDeRegra($"O horário {horaAtual} não está dentro do expediente {Inicio} - {Fim}!");
        }


        public override bool EstadoValido()
        {
            if (UsuarioCadastroID <= 0)
                AdicionarQuebraDeRegra("Informe o usuário de cadastro!");

            if (DataCadastro == MinValue)
                AdicionarQuebraDeRegra("Informe a data de cadastro!");


            return EhValido;
        }
    }
}
