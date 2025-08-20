namespace Domain.Logic.Entities.DepartamentoAssessoriaTecnica
{
    using Cadastro.Arquivo;
    using System.Collections.Generic;

    public class DiligenciaRelato
    {
        public int DiligenciaRelatoID { get; set; }
        public string Motivo { get; set; }
        public int? AreaDiligenciaID { get; set; }
        public string Resposta { get; set; }

        public virtual AreaDiligencia AreaDiligencia { get; set; }

        public List<Anexo> Anexos { get; set; } = new List<Anexo>();
    }
}