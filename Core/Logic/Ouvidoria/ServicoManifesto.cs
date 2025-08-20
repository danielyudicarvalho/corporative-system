using Core.Logic.Administracao;

namespace Core.Logic.Ouvidoria
{
    public class ServicoManifesto 
    {
        public int ServicoID { get; set; }
        public virtual Servico Servico { get; set; }
    }
}