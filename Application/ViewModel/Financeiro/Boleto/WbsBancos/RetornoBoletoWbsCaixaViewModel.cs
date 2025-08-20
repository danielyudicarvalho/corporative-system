namespace Application.ViewModel.Financeiro.Boleto.WbsBancos
{

    // NOTE: Generated code may require at least .NET Framework 4.5 or .NET Core/Standard 2.0.
    /// <remarks/>
    [System.SerializableAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true, Namespace = "http://schemas.xmlsoap.org/soap/envelope/")]
    [System.Xml.Serialization.XmlRootAttribute(Namespace = "http://schemas.xmlsoap.org/soap/envelope/", IsNullable = false)]
    public partial class Envelope
    {

        private EnvelopeBody bodyField;

        /// <remarks/>
        public EnvelopeBody Body
        {
            get
            {
                return this.bodyField;
            }
            set
            {
                this.bodyField = value;
            }
        }
    }

    /// <remarks/>
    [System.SerializableAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true, Namespace = "http://schemas.xmlsoap.org/soap/envelope/")]
    public partial class EnvelopeBody
    {

        private SERVICO_SAIDA sERVICO_SAIDAField;

        /// <remarks/>
        [System.Xml.Serialization.XmlElementAttribute(Namespace = "http://caixa.gov.br/sibar/manutencao_cobranca_bancaria/boleto/externo")]
        public SERVICO_SAIDA SERVICO_SAIDA
        {
            get
            {
                return this.sERVICO_SAIDAField;
            }
            set
            {
                this.sERVICO_SAIDAField = value;
            }
        }
    }

    /// <remarks/>
    [System.SerializableAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true, Namespace = "http://caixa.gov.br/sibar/manutencao_cobranca_bancaria/boleto/externo")]
    [System.Xml.Serialization.XmlRootAttribute(Namespace = "http://caixa.gov.br/sibar/manutencao_cobranca_bancaria/boleto/externo", IsNullable = false)]
    public partial class SERVICO_SAIDA
    {

        private HEADER hEADERField;

        private byte cOD_RETORNOField;

        private string oRIGEM_RETORNOField;

        private object mSG_RETORNOField;

        private DADOS dADOSField;

        /// <remarks/>
        [System.Xml.Serialization.XmlElementAttribute(Namespace = "http://caixa.gov.br/sibar")]
        public HEADER HEADER
        {
            get
            {
                return this.hEADERField;
            }
            set
            {
                this.hEADERField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlElementAttribute(Namespace = "")]
        public byte COD_RETORNO
        {
            get
            {
                return this.cOD_RETORNOField;
            }
            set
            {
                this.cOD_RETORNOField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlElementAttribute(Namespace = "")]
        public string ORIGEM_RETORNO
        {
            get
            {
                return this.oRIGEM_RETORNOField;
            }
            set
            {
                this.oRIGEM_RETORNOField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlElementAttribute(Namespace = "")]
        public object MSG_RETORNO
        {
            get
            {
                return this.mSG_RETORNOField;
            }
            set
            {
                this.mSG_RETORNOField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlElementAttribute(Namespace = "")]
        public DADOS DADOS
        {
            get
            {
                return this.dADOSField;
            }
            set
            {
                this.dADOSField = value;
            }
        }
    }

    /// <remarks/>
    [System.SerializableAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true, Namespace = "http://caixa.gov.br/sibar")]
    [System.Xml.Serialization.XmlRootAttribute(Namespace = "http://caixa.gov.br/sibar", IsNullable = false)]
    public partial class HEADER
    {
        private decimal vERSAOField;

        private string aUTENTICACAOField;

        private string uSUARIO_SERVICOField;

        private string oPERACAOField;

        private string sISTEMA_ORIGEMField;

        private ulong dATA_HORAField;
        private ushort uNIDADEField;

        /// <remarks/>
        [System.Xml.Serialization.XmlElementAttribute(Namespace = "")]
        public ushort UNIDADE
        {
            get
            {
                return this.uNIDADEField;
            }
            set
            {
                this.uNIDADEField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlElementAttribute(Namespace = "")]
        public decimal VERSAO
        {
            get
            {
                return this.vERSAOField;
            }
            set
            {
                this.vERSAOField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlElementAttribute(Namespace = "")]
        public string AUTENTICACAO
        {
            get
            {
                return this.aUTENTICACAOField;
            }
            set
            {
                this.aUTENTICACAOField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlElementAttribute(Namespace = "")]
        public string USUARIO_SERVICO
        {
            get
            {
                return this.uSUARIO_SERVICOField;
            }
            set
            {
                this.uSUARIO_SERVICOField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlElementAttribute(Namespace = "")]
        public string OPERACAO
        {
            get
            {
                return this.oPERACAOField;
            }
            set
            {
                this.oPERACAOField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlElementAttribute(Namespace = "")]
        public string SISTEMA_ORIGEM
        {
            get
            {
                return this.sISTEMA_ORIGEMField;
            }
            set
            {
                this.sISTEMA_ORIGEMField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlElementAttribute(Namespace = "")]
        public ulong DATA_HORA
        {
            get
            {
                return this.dATA_HORAField;
            }
            set
            {
                this.dATA_HORAField = value;
            }
        }
    }

    /// <remarks/>
    [System.SerializableAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
    [System.Xml.Serialization.XmlRootAttribute(Namespace = "", IsNullable = false)]
    public partial class DADOS
    {

        private DADOSCONTROLE_NEGOCIAL cONTROLE_NEGOCIALField;

        private DADOSCOMPROVANTE cOMPROVANTEField;

        private DADOSINCLUI_BOLETO iNCLUI_BOLETOField;

        /// <remarks/>
        public DADOSCONTROLE_NEGOCIAL CONTROLE_NEGOCIAL
        {
            get
            {
                return this.cONTROLE_NEGOCIALField;
            }
            set
            {
                this.cONTROLE_NEGOCIALField = value;
            }
        }

        /// <remarks/>
        public DADOSCOMPROVANTE COMPROVANTE
        {
            get
            {
                return this.cOMPROVANTEField;
            }
            set
            {
                this.cOMPROVANTEField = value;
            }
        }

        /// <remarks/>
        public DADOSINCLUI_BOLETO INCLUI_BOLETO
        {
            get
            {
                return this.iNCLUI_BOLETOField;
            }
            set
            {
                this.iNCLUI_BOLETOField = value;
            }
        }
    }

    /// <remarks/>
    [System.SerializableAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
    public partial class DADOSCONTROLE_NEGOCIAL
    {

        private string oRIGEM_RETORNOField;

        private byte cOD_RETORNOField;
        private string mSG_RETORNOField;
        private DADOSCONTROLE_NEGOCIALMENSAGENS mENSAGENSField;

        /// <remarks/>
        public string ORIGEM_RETORNO
        {
            get
            {
                return this.oRIGEM_RETORNOField;
            }
            set
            {
                this.oRIGEM_RETORNOField = value;
            }
        }

        /// <remarks/>
        public byte COD_RETORNO
        {
            get
            {
                return this.cOD_RETORNOField;
            }
            set
            {
                this.cOD_RETORNOField = value;
            }
        }

        /// <remarks/>
        public string MSG_RETORNO
        {
            get
            {
                return this.mSG_RETORNOField;
            }
            set
            {
                this.mSG_RETORNOField = value;
            }
        }

        /// <remarks/>
        public DADOSCONTROLE_NEGOCIALMENSAGENS MENSAGENS
        {
            get
            {
                return this.mENSAGENSField;
            }
            set
            {
                this.mENSAGENSField = value;
            }
        }
    }

    /// <remarks/>
    [System.SerializableAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
    public partial class DADOSCONTROLE_NEGOCIALMENSAGENS
    {

        private string rETORNOField;

        /// <remarks/>
        public string RETORNO
        {
            get
            {
                return this.rETORNOField;
            }
            set
            {
                this.rETORNOField = value;
            }
        }
    }


    /// <remarks/>
    [System.SerializableAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
    public partial class DADOSCOMPROVANTE
    {

        private System.DateTime dATAField;

        private System.DateTime hORAField;

        /// <remarks/>
        [System.Xml.Serialization.XmlElementAttribute(DataType = "date")]
        public System.DateTime DATA
        {
            get
            {
                return this.dATAField;
            }
            set
            {
                this.dATAField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlElementAttribute(DataType = "time")]
        public System.DateTime HORA
        {
            get
            {
                return this.hORAField;
            }
            set
            {
                this.hORAField = value;
            }
        }
    }

    /// <remarks/>
    [System.SerializableAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
    public partial class DADOSINCLUI_BOLETO
    {

        private string cODIGO_BARRASField;

        private string lINHA_DIGITAVELField;

        private ulong nOSSO_NUMEROField;

        /// <remarks/>
        [System.Xml.Serialization.XmlElementAttribute(DataType = "integer")]
        public string CODIGO_BARRAS
        {
            get
            {
                return this.cODIGO_BARRASField;
            }
            set
            {
                this.cODIGO_BARRASField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlElementAttribute(DataType = "integer")]
        public string LINHA_DIGITAVEL
        {
            get
            {
                return this.lINHA_DIGITAVELField;
            }
            set
            {
                this.lINHA_DIGITAVELField = value;
            }
        }

        /// <remarks/>
        public ulong NOSSO_NUMERO
        {
            get
            {
                return this.nOSSO_NUMEROField;
            }
            set
            {
                this.nOSSO_NUMEROField = value;
            }
        }
    }
}