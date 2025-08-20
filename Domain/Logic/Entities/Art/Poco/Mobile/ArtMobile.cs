using System;
using System.Collections.Generic;
using Domain.Logic.ConstantTypes.Art;
using Domain.Logic.ConstantTypes.Cadastro;

namespace Domain.Logic.Entities.Art.Poco.Mobile
{
    public class ArtMobile
    {
        public int ArtID { get; set; }
        public int ProfissionalID { get; set; }
        public string CpfProfissional { get; set; }
        public string NomeProfissional { get; set; }
        public string NumeroRegistroProfissional { get; set; }
        public string NumeroVistoProfissional { get; set; }
        public EUF? UfRegistroID { get; set; }
        public ETipoArt TipoArtValorID { get; set; }
        public string Numero { get; set; }
        public int? EmpresaContratadaID { get; set; }
        public string NomeContratada { get; set; }
        public string CnpjContratada { get; set; }
        public DateTime? DataConclusao { get; set; }
        public string Atividades { get; set; }
        public IEnumerable<ContratanteArtMobile> Contratantes { get; set; }
    }
}
