namespace Application.ViewModel.Cadastro.Estrutura.Manutencao
{
    using System;
    using System.Collections.Generic;
    using Domain.Logic.ConstantTypes;
    public class ResultadoConsultaEstruturaBasicaViewModel
    {
        public int EstruturaBasicaID { get; set; }
        public int AreaID { get; set; }
        public int CalendarioID { get; set; }
        public ESituacaoEstruturaBasica SituacaoValorID { get; set; }
        public int UsuarioCadastroID { get; set; }
        public DateTime DataCadastro { get; set; }
        public int? UsuarioAtualizacaoID { get; set; }
        public DateTime? DataAtualizacao { get; set; }
        public IList<string> Integrantes { get; set; } = new List<string>();
        public string Area { get; set; }
        public string Calendario { get; set; }
        public string UsuarioCadastro { get; set; }
        public string UsuarioAtualizacao { get; set; }
    }
}
