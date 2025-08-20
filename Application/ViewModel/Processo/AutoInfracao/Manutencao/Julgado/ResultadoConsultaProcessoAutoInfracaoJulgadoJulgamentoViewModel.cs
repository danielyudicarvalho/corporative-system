namespace Application.ViewModel.Processo.AutoInfracao.Manutencao.Julgado
{
    using Domain.Logic.ConstantTypes.Processo.AutoInfracao;
    using System;

    public class ResultadoConsultaProcessoAutoInfracaoJulgadoJulgamentoViewModel
    {
        public string NivelInstanciaDescricao { get; set; }
        public string SiglaArea { get; set; }
        public ESituacaoPenalidade? SituacaoPenalidadeValorID { get; set; }
        public string Motivo { get; set; }
        public DateTime? DataDecisao { get; set; }
        public DateTime DataCadastro { get; set; }
        public string UsuarioCadastro { get; set; }
    }
}