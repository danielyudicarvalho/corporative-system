namespace Core.Logic.Art
{
    using System;
    using System.Collections.Generic;

    public class ConsultaArtFiscalizacao
    {
        public ConsultaArtFiscalizacao()
        {
            ArtsExcecao = new List<string>();
        }

        public string NumeroART { get; set; }
        public DateTime? DataInicioEmissao { get; set; }
        public DateTime? DataFinalEmissao { get; set; }

        public string CpfProfissional { get; set; }
        public string NomeProfissional { get; set; }
        public string NumeroRegistroVisto { get; set; }

        public string LogradouroObraServico { get; set; }
        public string CEPObraServico { get; set; }
        public int? MunicipioObraServicoID { get; set; }

        public string CpfCnpjContratante { get; set; }
        public string NomeContratante { get; set; }

        public string CnpjEmpresaContratada { get; set; }
        public string NomeEmpresaContratada { get; set; }
        
        public List<string> ArtsExcecao { get; set; }
    }
}