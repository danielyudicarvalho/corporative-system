namespace Wcf.DataContract.ProfissionalSistema
{
    using Architecture;
    using Domain.Logic.Entities.Cadastro.PF.Profissional.SincronizacaoMobile;
    using System.Collections.Generic;
    using System.Runtime.Serialization;

    public class RetornoProfissionalMobile : RetornoBase
    {
        [DataMember]
        public int TotalDeRegistros { get; set; }

        [DataMember]
        public List<ProfissionalSistemaMobile> Profissionais { get; set; } = new List<ProfissionalSistemaMobile>();
        public List<ProfissionalSistemaJsonSincronizacaoMobile> ProfissionaisV2 { get; set; } = new List<ProfissionalSistemaJsonSincronizacaoMobile>();
    }
}