using Core.Logic.Administracao;

namespace Core.Logic.Cadastro
{
    public class Cnae
    {
        public int CnaeID { get; set; }
        public int VersaoID { get; set; }
        public string Classe { get; set; }
        public string Denominacao { get; set; }

        public  virtual Versao Versao { get; set; }
    }
}
