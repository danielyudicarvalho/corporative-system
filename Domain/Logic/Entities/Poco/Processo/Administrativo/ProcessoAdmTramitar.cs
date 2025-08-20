namespace Domain.Logic.Entities.Poco.Processo.Administrativo
{
    using Domain.Logic.Entities.Autenticacao;
    using System.Collections.Generic;
    using Domain.Logic.ConstantTypes.Administracao;
    public class ProcessoAdmTramitar
    {
        public ProcessoAdmTramitar() { }

        public ProcessoAdmTramitar(EArea areaDestino, int processoAdministrativoID)
        {
            ProcessoAdministrativoID = processoAdministrativoID;
            AreaDestinoID = (int) areaDestino;
        }

        public int ProcessoAdministrativoID { get; set; }
        public int UsuarioID { get; set; }
        public int AreaDestinoID { get; set; }
        public bool DesejaAcompanharOProcesso { get; set; }
        public bool EnviarEmail { get; set; }
        public List<ProcessoAdmEmail> Emails { get; set; } = new List<ProcessoAdmEmail>();
        public Usuario Usuario { get; set; }
    }
}
