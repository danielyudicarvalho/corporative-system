namespace Application.ViewModel.Cadastro.Feriado.Manutencao
{
    using Domain.Logic.ConstantTypes;
    using System;

    public class ResultadoConsultaFeriadoAnoViewModel
    {
        public int FeriadoAnoID { get; set; }
        public int FeriadoID { get; set; }
        public string Feriado { get; set; }
        public int Ano { get; set; }
        public int Dia { get; set; }
        public int Mes { get; set; }
        public string Justificativa { get; set; }
        public ESituacaoFeriadoAno SituacaoValorID { get; set; }
        public DateTime DataCadastro { get; set; }
        public string UsuarioCadastro { get; set; }
        public DateTime? DataAtualizacao { get; set; }
        public string UsuarioAtualizacao { get; set; }
    }
}