namespace Domain.Architecture
{
    using System.Collections.Generic;
    using System;
    using Logic.ConstantTypes;
    using Microsoft.Reporting.WebForms.Internal.Soap.ReportingServices2005.Execution;

    [Serializable]
    public class Parametros
    {
        public string Chave { get; set; }
        public string Valor { get; set; }

        public Parametros(string chave, string valor)
        {
            Chave = chave;
            Valor = valor;
        }
    }

    [Serializable]
    public class EmissorDeRelatorio
    {
        private readonly List<Parametros> parametros = new List<Parametros>();
        private EFormatoImpressao formato;

        public string CodigoQrCode { get; set; }
        public string Arquivo { get; set; }
        public string VersaoRelatorio { get; set; }
        public EFormatoImpressao Formato
        {
            get => formato == 0 ? formato = EFormatoImpressao.PDF : formato;
            set => formato = value;
        }

        public EmissorDeRelatorio(string arquivo, EFormatoImpressao formato = EFormatoImpressao.PDF)
        {
            Arquivo = arquivo;
            Formato = formato;
        }

        public EmissorDeRelatorio() { }

        public void AdicionarParametro(string chave, string valor)
        {
            parametros.Add(new Parametros(chave, valor));
        }

        public ParameterValue[] FormatarParametros()
        {
            var parametrosFormatado = new ParameterValue[parametros.Count];

            for (var i = 0; i < parametros.Count; i++)
            {
                parametrosFormatado[i] = new ParameterValue { Name = parametros[i].Chave, Value = parametros[i].Valor };
            }

            return parametrosFormatado;
        }
    }
}