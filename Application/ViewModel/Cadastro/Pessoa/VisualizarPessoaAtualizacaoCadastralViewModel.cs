namespace Application.ViewModel.Cadastro.Pessoa
{
    using System;
    using System.Collections.Generic;
    using Domain.Logic.ConstantTypes;
    public class VisualizarPessoaAtualizacaoCadastralViewModel
    {
        public int PessoaAtualizacaoCadastralID { get; set; }
        public int CalendarioID { get; set; }
        public int PessoaID { get; set; }
        public ESituacaoAtualizacaoCadastral SituacaoValorID { get; set; }
        public int UsuarioCadastroID { get; set; }
        public DateTime DataCadastro { get; set; }
        public int? UsuarioAtualizacaoID { get; set; }
        public DateTime? DataAtualizacao { get; set; }
        public string Descricao { get; set; }
        public DateTime DataInicio { get; set; }
        public DateTime DataFim { get; set; }
        public string UsuarioCadastro { get; set; }
        public string UsuarioAtualizacao { get; set; }

        public List<string> Telefones { get; set; } = new List<string>();
        public List<string> Enderecos { get; set; } = new List<string>();
    }
}
