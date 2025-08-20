namespace Application.ViewModel.Receituario.Externa
{
    using System.Collections.Generic;
    using System.Runtime.Serialization;

    [DataContract]
    public class ReceitaAgroExternaRecebimentoViewModel
    {
        public ReceitaAgroExternaRecebimentoViewModel()
        {
            Recomendacoes = new List<ReceitaAgroExternaRecomendacaoTecnicaRecebimentoViewModel>();
        }

        [DataMember]
        public string ChaveAcesso { get; set; }

        [DataMember]
        public string CpfProfissional { get; set; }

        [DataMember]
        public string NomeProfissional { get; set; }

        [DataMember]
        public string NumeroReceita { get; set; }

        [DataMember]
        public string DataEmissao { get; set; }

        [DataMember]
        public int LocalDescarteEmbalagemID { get; set; }

        [DataMember]
        public int CulturaIDIAGRO { get; set; }

        [DataMember]
        public string NomeProdutor { get; set; }

        [DataMember]
        public string CpfCnpjProdutor { get; set; }

        [DataMember]
        public string LocalizacaoPropriedadeRural { get; set; }

        [DataMember]
        public int CodigoIBGE { get; set; }

        [DataMember]
        public string InscricaoEstadual { get; set; }

        [DataMember]
        public string NomePropriedade { get; set; }

        [DataMember]
        public List<ReceitaAgroExternaRecomendacaoTecnicaRecebimentoViewModel> Recomendacoes { get; set; }
    }
}