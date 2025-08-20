using Commons.Util;
using Domain.Architecture;

namespace Domain.Logic.Entities.Processo.Administrativo
{
    public class ProcessoAdmHistoricoEmail : BaseEntity
    {

        public ProcessoAdmHistoricoEmail()
        {
            
        }

        public ProcessoAdmHistoricoEmail(string email, string nome)
        {
            Email = email;
            Nome = nome;
        }

        public int ProcessoAdmHistoricoEmailID { get; set; }
        public int ProcessoAdmHistoricoID { get; set; }
        public string Nome { get; set; }
        public string Email { get; set; }
        public virtual  ProcessoAdmHistorico Historico { get; set; }

        public override bool EstadoValido()
        {
            if(string.IsNullOrEmpty(Nome))
                AdicionarQuebraDeRegra("Informe o Nome!");
            if(string.IsNullOrEmpty(Email))
                AdicionarQuebraDeRegra("Informe o Email!");
            else if(!Email.ValidaEmail())
                AdicionarQuebraDeRegra("Email inválido!");

            return EhValido;
        }
    }
}
