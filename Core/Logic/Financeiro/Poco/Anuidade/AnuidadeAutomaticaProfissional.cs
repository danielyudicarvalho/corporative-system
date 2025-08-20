using Core.Logic.Galera.Financeiro;

namespace Core.Logic.Financeiro.Poco.Anuidade
{
    using System.Collections.Generic;
    using Cadastro;
    using Galera;
    using Commons.Util;

    public class AnuidadeAutomaticaProfissional
    {
        public AnuidadeAutomaticaProfissional()
        {
            AnuidadesProfissionalGalera = new List<AnuidadeProfissionalGaleraPoco>();
            BoletosEmAberto = new List<BoletoGaleraPoco>();
            Boletos = new List<BoletoGaleraPoco>();
            Mensagens = new List<Mensagem>();
            ProfissionalValido = true;
        }

        public ProfissionalSistema ProfissionalSistema { get; set; }
        public ProfissionalGaleraPoco ProfissionalGalera { get; set; }
        public List<AnuidadeProfissionalGaleraPoco> AnuidadesProfissionalGalera { get; set; }
        public List<BoletoGaleraPoco> Boletos { get; set; }
        public List<BoletoGaleraPoco> BoletosEmAberto { get; set; }
        public List<Mensagem> Mensagens { get; set; }
        public bool AnuidaEmDia { get; set; }
        public bool ProfissionalValido { get; set; }
    }
}
