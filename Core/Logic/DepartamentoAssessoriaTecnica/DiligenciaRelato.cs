namespace Core.Logic.DepartamentoAssessoriaTecnica
{
    using Cadastro;
    using System.Collections.Generic;

    public class DiligenciaRelato
    {
        public DiligenciaRelato()
        {
            Anexos = new List<Anexo>();
        }

        public int DiligenciaRelatoID { get; set; }
        public string Motivo { get; set; }
        public int? AreaDiligenciaID { get; set; }
        public string Resposta { get; set; }

        public virtual AreaDiligencia AreaDiligencia { get; set; }
        public List<Anexo> Anexos { get; set; }
    }
}
