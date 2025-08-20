using System;
using System.Collections.Generic;
using Commons.Util;
using Domain.Architecture;
using Domain.Logic.Entities.Cadastro.PJ.Empresa;
using Domain.Logic.Entities.Galera;
using Domain.Logic.Entities.Galera.Financeiro;

namespace Domain.Logic.Entities.Anuidade.Poco
{
    public class AnuidadeAutomaticaEmpresa : BaseEntity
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
        public EmpresaSistemaLegado EmpresaGalera { get; set; }
        public List<AnuidadeEmpresaGaleraPoco> AnuidadesEmpresaGalera { get; set; }
        public List<BoletoGaleraPoco> Boletos { get; set; }
        public List<BoletoGaleraPoco> BoletosEmAberto { get; set; }
        public List<Mensagem> Mensagens { get; set; }
        public bool AnuidadeEmDia { get; set; }
        public bool EmpresaValida { get; set; }

        public override bool EstadoValido()
        {
            throw new NotImplementedException();
        }
    }
}
