namespace Application.ViewModel.Cadastro.ProfissionalSistema.Conselheiro.Manutencao
{
    using Domain.Logic.ConstantTypes;
    using System;

    public class ResultadoConsultaConselheiroViewModel
    {
        public int ProfissionalSistemaConselheiroID { get; set; }
        public string CpfProfissional { get; set; }
        public string NomeProfissional { get; set; }
        public string CpfProfissionalSuplente { get; set; }
        public string NomeProfissionalSuplente { get; set; }
        public string Area { get; set; }
        public ESituacaoProfissionalSistemaConselheiro SituacaoValorID { get; set; }
        public DateTime DataInicioMandato { get; set; }
        public DateTime DataFinalMandato { get; set; }
    }
}