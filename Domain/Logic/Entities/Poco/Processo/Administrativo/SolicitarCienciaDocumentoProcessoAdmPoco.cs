namespace Domain.Logic.Entities.Poco.Processo.Administrativo
{
    using System.Collections.Generic;
    using Architecture;
    using System.Linq;

    public class SolicitarCienciaDocumentoProcessoAdmPoco : BaseEntity
    {
        public SolicitarCienciaDocumentoProcessoAdmPoco()
        {
            UsuariosSolicitarCiencia = new List<int>();
            AreasSolicitarCiencia = new List<int>();
        }

        public int ProcessoAdmDocumentoID { get; set; }
        public bool TodasAsAreas { get; set; }
        public bool TodosOsUsuarios { get; set; }
        public List<int> UsuariosSolicitarCiencia { get; set; }
        public List<int> AreasSolicitarCiencia { get; set; }

        public override bool EstadoValido()
        {
            if (!UsuariosSolicitarCiencia.Any() && !AreasSolicitarCiencia.Any() && !TodasAsAreas && !TodosOsUsuarios)
            {
                AdicionarQuebraDeRegra("Informe ao menos um usuário ou área ou marque a opção todas as áreas ou todos os usuários!");
                return false;
            }

            return true;
        }
    }
}