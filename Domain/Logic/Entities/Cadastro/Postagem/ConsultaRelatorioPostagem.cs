using Domain.Logic.ConstantTypes.Cadastro;
using System;

namespace Domain.Logic.Entities.Cadastro.Postagem
{
    public class ConsultaRelatorioPostagem
    {
        public EConsultaRelatorioPostagemOrigem ConsultaRelatorioPostagemOrigem { get; set; }

        public DateTime? DataInicialPostagem { get; set; }
        public DateTime? DataFinalPostagem { get; set; }

        public DateTime? DataInicialCadastro { get; set; }
        public DateTime? DataFinalCadastro { get; set; }

        public int? RelatorioPostagemID { get; set; }
        public string NumeroProtocolo { get; set; }
        public string NumeroAR { get; set; }
    }
}