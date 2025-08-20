using System;
using Domain.Logic.ConstantTypes;

namespace Application.ViewModel.Cadastro.ProfissionalSistema.Confea
{
    public class SituacaoConfeaLogTransmissaoViewModel
    {
        public int ProfissionalSistemaSituacaoConfeaLogTransmissaoID { get; set; }
        public int ProfissionalPessoaID { get; set; }
        public ESituacaoProfissionalSistemaCONFEA SituacaoProfissionalConfeaID { get; set; }
        public string MensagemRetorno { get; set; }
        public DateTime Data { get; set; }
        public int UsuarioID { get; set; }
    }
}
