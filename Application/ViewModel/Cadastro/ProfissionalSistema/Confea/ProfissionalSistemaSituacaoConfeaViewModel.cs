using System;
using Domain.Logic.ConstantTypes;

namespace Application.ViewModel.Cadastro.ProfissionalSistema.Confea
{
    public class ProfissionalSistemaSituacaoConfeaViewModel
    {
        public int ProfissionalSistemaSituacaoConfeaID { get; set; }
        public int ProfissionalPessoaID { get; set; }
        public ESituacaoProfissionalSistemaCONFEA SituacaoProfissionalConfeaID { get; set; }
        public DateTime DataInicio { get; set; }
        public DateTime? DataFinal { get; set; }
        public string Usuario { get; set; }
        public int UsuarioCadastroID { get; set; }
        public DateTime DataCadastro { get; set; }

    }
}
