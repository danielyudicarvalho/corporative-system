using System.Collections.Generic;
using Commons.Util;
using Domain.Architecture;
using Domain.Logic.Entities.Cadastro.PF.Profissional;
using Domain.Logic.Entities.Galera;
using Domain.Logic.Entities.Galera.Financeiro;

namespace Domain.Logic.Entities.Anuidade.Poco
{
    public class AnuidadeAutomaticaProfissional : BaseEntity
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
        public ProfissionalSistemaLegado ProfissionalGalera { get; set; }
        public List<AnuidadeProfissionalGaleraPoco> AnuidadesProfissionalGalera { get; set; }
        public List<BoletoGaleraPoco> Boletos { get; set; }
        public List<BoletoGaleraPoco> BoletosEmAberto { get; set; }
        public List<Mensagem> Mensagens { get; set; }
        public bool AnuidadeEmDia { get; set; }
        public bool ProfissionalValido { get; set; }

        public override bool EstadoValido()
        {
            throw new System.NotImplementedException();
        }
    }
}
