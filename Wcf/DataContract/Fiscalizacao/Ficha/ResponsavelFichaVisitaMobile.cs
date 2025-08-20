namespace Wcf.DataContract.Fiscalizacao.Ficha
{
    using Domain.Logic.ConstantTypes.Cadastro;
    using Domain.Logic.ConstantTypes.Fiscalizacao;
    using System.Collections.Generic;
    using System.Runtime.Serialization;

    [DataContract]
    public class ResponsavelFichaVisitaMobile
    {
        [DataMember]
        public ETipoResponsavelFiscalizacao? TipoResponsavelValorID { get; set; }

        [DataMember]
        public string CpfCnpj { get; set; }

        [DataMember]
        public string Nome { get; set; }

        [DataMember]
        public string Email { get; set; }

        [DataMember]
        public string NumeroRegistro { get; set; }

        [DataMember]
        public EUF? UFRegistroID { get; set; }

        [DataMember]
        public string NumeroVisto { get; set; }

        [DataMember]
        public bool EhDoSistema { get; set; }

        [DataMember]
        public bool FoiAdicionadoComoNovo { get; set; }

        [DataMember]
        public int? PessoaID { get; set; }

        [DataMember]
        public string ObservacaoEndereco { get; set; }

        [DataMember]
        public bool EhContratante { get; set; }

        [DataMember]
        public List<AtividadeResponsavelFichaVisitaMobile> Atividades { get; set; } = new List<AtividadeResponsavelFichaVisitaMobile>();
    }
}