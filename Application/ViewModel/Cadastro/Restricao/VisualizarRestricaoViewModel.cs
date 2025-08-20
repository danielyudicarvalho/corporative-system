namespace Application.ViewModel.Cadastro.Restricao
{
    using Base;
    using System;
    using Domain.Logic.ConstantTypes;
    using System.Collections.Generic;
    public class VisualizarRestricaoViewModel : BaseViewModel
    {
        public int RestricaoID { get; set; }
        public int? PessoaID { get; set; }
        public string NumeroDocumento { get; set; }
        public DateTime DataInicio { get; set; }
        public DateTime? DataFinal { get; set; }
        public string Observacao { get; set; }
        public int? TituloProfissionalID { get; set; }
        public int UsuarioCadastroID { get; set; }
        public DateTime DataCadastro { get; set; }
        public int? UsuarioAtualizacaoID { get; set; }
        public DateTime? DataAtualizacao { get; set; }
        public  string  Pessoa { get; set; }
        public  string  TituloProfissional { get; set; }
        public ESituacaoRestricao SituacaoValorID { get; set; }
        public  string  UsuarioCadastro { get; set; }
        public  string  UsuarioAtualizacao { get; set; }
        public List<string>  Tipos { get; set; } = new List<string>();
}
}
