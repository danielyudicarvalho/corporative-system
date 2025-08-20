namespace Wcf.DataContract.Fiscalizacao.Ficha
{
    using Domain.Logic.ConstantTypes.Cadastro;
    using System;
    using System.Collections.Generic;
    using System.Runtime.Serialization;

    [DataContract]
    public class FichaVisitaMobile
    {
        [DataMember]
        public string SysKey { get; set; }

        [DataMember]
        public string IdentificacaoFichaVisita { get; set; }

        [DataMember]
        public int UsuarioID { get; set; }

        [DataMember]
        public int UsuarioTransmissaoID { get; set; }

        [DataMember]
        public int FiscalPessoaID { get; set; }

        [DataMember(EmitDefaultValue = false)]
        public DateTime? DataCadastro { get; set; }

        [DataMember]
        public List<ResponsavelFichaVisitaMobile> Responsaveis { get; set; } = new List<ResponsavelFichaVisitaMobile>();

        //Contratante
        [DataMember]
        public int? ContratantePessoaID { get; set; }

        [DataMember]
        public string ContratanteNome { get; set; }

        [DataMember]
        public string ContratanteCpfCnpj { get; set; }

        [DataMember]
        public string ContratanteEmail { get; set; }

        [DataMember]
        public string ContratanteCEPCxPostal { get; set; }

        [DataMember]
        public string ContratanteNCxPostal { get; set; }

        [DataMember]
        public ETipoTelefone? ContratanteTipoTelefoneValorID { get; set; }

        [DataMember]
        public ECodigoDDD? ContratanteDDD { get; set; }

        [DataMember]
        public string ContratanteTelefoneNumero { get; set; }

        [DataMember]
        public string ContratanteContatoTelefone { get; set; }

        //Endereco Contratante
        [DataMember]
        public string ContratanteEnderecoLogradouro { get; set; }

        [DataMember]
        public string ContratanteEnderecoNumero { get; set; }

        [DataMember]
        public string ContratanteEnderecoCep { get; set; }

        [DataMember]
        public string ContratanteEnderecoBairro { get; set; }

        [DataMember]
        public string ContratanteEnderecoComplemento { get; set; }

        [DataMember]
        public int? ContratanteEnderecoMunicipioID { get; set; }

        //Proprietario
        [DataMember]
        public int? ProprietarioPessoaID { get; set; }

        [DataMember]
        public string ProprietarioNome { get; set; }

        [DataMember]
        public string ProprietarioCpfCnpj { get; set; }

        [DataMember]
        public string ProprietarioEmail { get; set; }

        [DataMember]
        public string ProprietarioCEPCxPostal { get; set; }

        [DataMember]
        public string ProprietarioNCxPostal { get; set; }

        //Telefone Proprietario
        [DataMember]
        public ETipoTelefone? ProprietarioTipoTelefoneValorID { get; set; }

        [DataMember]
        public ECodigoDDD? ProprietarioDDD { get; set; }

        [DataMember]
        public string ProprietarioTelefoneNumero { get; set; }

        [DataMember]
        public string ProprietarioContatoTelefone { get; set; }

        //Endereco Proprietario
        [DataMember]
        public string ProprietarioEnderecoLogradouro { get; set; }

        [DataMember]
        public string ProprietarioEnderecoNumero { get; set; }

        [DataMember]
        public string ProprietarioEnderecoCep { get; set; }

        [DataMember]
        public string ProprietarioEnderecoBairro { get; set; }

        [DataMember]
        public string ProprietarioEnderecoComplemento { get; set; }

        [DataMember]
        public int? ProprietarioEnderecoMunicipioID { get; set; }

        //Obra serviço
        [DataMember]
        public int? MotivoFiscalizacaoIDObraServico { get; set; }

        [DataMember]
        public DateTime? DataVisita { get; set; }

        [DataMember]
        public bool EhPropriedadeRural { get; set; }

        [DataMember]
        public string NomePropriedadeRural { get; set; }

        [DataMember]
        public string EnderecoPropriedadeRural { get; set; }

        [DataMember]
        public string Observacao { get; set; }

        //ObraServiço
        [DataMember]
        public decimal LatitudeObraServico { get; set; }

        [DataMember]
        public decimal LongitudeObraServico { get; set; }

        [DataMember]
        public string NumeroEnderecoObraServico { get; set; }

        [DataMember]
        public int? MunicipioIDObraServico { get; set; }

        [DataMember]
        public string LogradouroObraServico { get; set; }

        [DataMember]
        public string CepObraServico { get; set; }

        [DataMember]
        public string BairroObraServico { get; set; }

        [DataMember]
        public int? ArtID { get; set; }
    }
}