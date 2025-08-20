namespace Core.Logic.Cadastro
{
    using System;
    using System.Collections.Generic;
    using Commons.Util;
    using ConstantTypes;
    using Fiscalizacao.Auto;
    using Fiscalizacao.Comunicado;

    public class Protocolo
    {
        public Protocolo()
        {
            DataCadastro = DateTime.Now;
            ProtocolosFilhos = new List<Protocolo>();
            Comunicados = new List<ComunicadoFiscalizacao>();
            AutosDeInfracao = new List<AutoInfracao>();
        }

        public long ProtocoloID { get; set; }
        public string NumeroProtocolo { get; set; }
        public string Tipo { get; set; }

        public string ProtocoloFormatado => $"{Tipo}{NumeroProtocolo.FormatarProtocolo()}";

        public DateTime DataCadastro { get; set; }

        public long? ProtocoloPaiID { get; set; }

        private ETipoProtocolo tipoProtocolo;
        public ETipoProtocolo TipoProtocolo
        {
            get { return tipoProtocolo; }
            set
            {
                tipoProtocolo = value;
                Tipo = Funcoes.DescricaoEnum(tipoProtocolo);
            }
        }

        public virtual Protocolo ProtocoloPai { get; set; }
        public virtual ICollection<Protocolo> ProtocolosFilhos { get; set; }
        public virtual ICollection<ComunicadoFiscalizacao> Comunicados { get; set; }
        public virtual ICollection<AutoInfracao> AutosDeInfracao { get; set; }
    }
}
