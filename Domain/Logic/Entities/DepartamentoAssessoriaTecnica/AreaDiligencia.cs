namespace Domain.Logic.Entities.DepartamentoAssessoriaTecnica
{
    using Administracao;
    using Autenticacao;
    using ConstantTypes;
    using System;
    using System.Collections.Generic;

    public class AreaDiligencia
    {
        public AreaDiligencia()
        {
            Diligencias = new List<DiligenciaRelato>();
        }

        public int AreaDiligenciaID { get; set; }
        public int AreaID { get; set; }
        public ESituacao SituacaoValorID { get; set; }
        public DateTime DataCadastro { get; set; }
        public int UsuarioCadastroID { get; set; }
        public DateTime? DataAtualizacao { get; set; }
        public int? UsuarioAtualizacaoID { get; set; }

        public virtual Area Area { get; set; }
        public virtual Usuario UsuarioCadastro { get; set; }
        public virtual Usuario UsuarioAtualizacao { get; set; }

        public virtual ICollection<DiligenciaRelato> Diligencias { get; set; }
    }
}
