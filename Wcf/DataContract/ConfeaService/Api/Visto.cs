using System;
using System.Collections.Generic;

namespace Wcf.DataContract.ConfeaService.Api
{

    public class Visto
    {
        public List<Mensagem> mensagens { get; set; }
        public string creCadCod { get; set; }
        public string prfCadCodRnp { get; set; }
        public DateTime dtaIni { get; set; }
        public string tpoLog { get; set; }
        public string dscLog { get; set; }
        public string comLog { get; set; }
        public string nroLog { get; set; }
        public string baiLog { get; set; }
        public string locLog { get; set; }
        public string ufLog { get; set; }
        public string cepLog { get; set; }
        public int ddd { get; set; }
        public string tel { get; set; }
        public string nroVisCre { get; set; }
        public DateTime dtaAlt { get; set; }
        public string sisUsuLgn { get; set; }
        public int controleLog { get; set; }
        public string tpoEntrada { get; set; }
    }

    public class Mensagem
    {
        public string descricao { get; set; }
        public int tipo { get; set; }
    }
}