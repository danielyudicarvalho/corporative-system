namespace Application.ViewModel.Tarefa.Manutencao
{
    using System;
    using Domain.Logic.ConstantTypes;
    public class ResultadoConsultaTarefaViewModel
    {
        public int TarefaID { get; set; }
        public string AreaOrigem { get; set; }
        public string AreaDestino { get; set; }
        public string Servico { get; set; }
        public bool PossuiAnexo { get; protected set; }
        public bool EncerradaLida { get; set; }
        public DateTime DataAbertura { get; set; }
        public ESituacaoTarefa SituacaoValorID { get; set; }
        public int UsuarioCadastroID { get; set; }

        public int TotalDeApntamentos  { get; protected set; }
    }
}