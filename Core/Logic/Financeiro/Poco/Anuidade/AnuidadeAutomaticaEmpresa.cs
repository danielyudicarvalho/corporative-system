using Core.Logic.Galera.Financeiro;

namespace Core.Logic.Financeiro.Poco.Anuidade
{
    using System.Collections.Generic;
    using Cadastro;
    using Galera;
    using Commons.Util;

    public class AnuidadeAutomaticaEmpresa
    {
        public AnuidadeAutomaticaEmpresa()
        {
            AnuidadesEmpresaGalera = new List<AnuidadeEmpresaGaleraPoco>();
            BoletosEmAberto = new List<BoletoGaleraPoco>();
            Boletos = new List<BoletoGaleraPoco>();
            Mensagens = new List<Mensagem>();
            EmpresaValida = true;
        }

        public EmpresaSistema EmpresaSistema { get; set; }
        public EmpresaGaleraPoco EmpresaGalera { get; set; }
        public List<AnuidadeEmpresaGaleraPoco> AnuidadesEmpresaGalera { get; set; }
        public List<BoletoGaleraPoco> Boletos { get; set; }
        public List<BoletoGaleraPoco> BoletosEmAberto { get; set; }
        public List<Mensagem> Mensagens { get; set; }
        public bool AnuidaEmDia { get; set; }
        public bool EmpresaValida { get; set; }
    }
}
