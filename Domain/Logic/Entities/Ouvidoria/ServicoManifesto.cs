using Domain.Logic.Entities.Administracao;

namespace Domain.Logic.Entities.Ouvidoria
{
    public class ServicoManifesto 
    {
        public int ServicoID { get; set; }
        public virtual Servico Servico { get; set; }
    }
}