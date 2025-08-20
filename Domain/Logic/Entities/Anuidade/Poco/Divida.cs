namespace Domain.Logic.Entities.Anuidade.Poco
{
    using ConstantTypes.Financeiro;

    public class Divida
    {
        public Divida() { }

        public Divida(AnuidadeEmpresa anuidadeEmpresa, decimal valor, decimal valorCorrigido)
        {
            Exercicio = anuidadeEmpresa.Ano;
            AnuidadeEmpresa = anuidadeEmpresa;
            TituloID = anuidadeEmpresa.TituloID;
            Valor = valor;
            ValorCorrigido = valorCorrigido;
            TipoAnuidade = anuidadeEmpresa.TipoAnuidadeValorID;
            ParcelamentoNaoPodeUltrapassarExercicio = anuidadeEmpresa.NaoPermiteQueParcelamentoUltrapasseOExercicio();
        }

        public Divida(AnuidadeProfissional anuidadeProfissional, decimal valor, decimal valorCorrigido)
        {
            Exercicio = anuidadeProfissional.Ano;
            AnuidadeProfissional = anuidadeProfissional;
            TituloID = anuidadeProfissional.TituloID;
            Valor = valor;
            ValorCorrigido = valorCorrigido;
            TipoCriterioCobranca = (ETipoCriterioCobranca)anuidadeProfissional.TipoCriterioCobrancaID;
            TipoAnuidade = anuidadeProfissional.TipoAnuidadeValorID;
            ParcelamentoNaoPodeUltrapassarExercicio = anuidadeProfissional.NaoPermiteQueParcelamentoUltrapasseOExercicio();
        }

        public int Exercicio { get; set; }
        public decimal Valor { get; set; }
        public decimal ValorCorrigido { get; set; }
        public decimal ValorAtualizado { get; set; }
        public decimal ValorDesconto { get; set; }
        public decimal? ValorMora { get; set; }
        public bool ParcelamentoNaoPodeUltrapassarExercicio { get; private set; }
        public ETipoCriterioCobranca TipoCriterioCobranca { get; set; }
        public int CriterioCobrancaID { get; set; }
        public int QuantidadeParcelas { get; set; }
        public int? TituloID { get; set; }
        public ETipoAnuidade TipoAnuidade { get; set; }
        public AnuidadeProfissional AnuidadeProfissional { get; set; }
        public AnuidadeEmpresa AnuidadeEmpresa { get; set; }
        public bool EhMulta { get; set; }
        public string NossoNumero { get; set; }
        public bool GeraTitulo { get; set; }
    }
}