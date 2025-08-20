namespace Application.ViewModel.Cadastro.Calendario.Manutencao
{
    using System;
    using Domain.Logic.ConstantTypes;
    public class ResultadoConsultaCalendarioViewModel 
    {
        public bool PodeEditar { get; protected set; }
        public int CalendarioID { get; set; }
        public string Descricao { get; set; }
        public DateTime DataInicio { get; set; }
        public DateTime DataFim { get; set; }
        public ETipoCalendario TipoCalendarioValorID { get; set; }
        public ESituacaoCalendario SituacaoValorID { get; set; }
        public int UsuarioCadastroID { get; set; }
        public DateTime DataCadastro { get; set; }
        public int? UsuarioAtualizacaoID { get; set; }
        public DateTime? DataAtualizacao { get; set; }
        public string UsuarioCadastro { get; set; }
        public string UsuarioAtualizacao { get; set; }
    }
}
