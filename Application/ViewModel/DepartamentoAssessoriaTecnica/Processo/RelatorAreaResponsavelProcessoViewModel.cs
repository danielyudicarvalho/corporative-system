using System;
using Domain.Logic.ConstantTypes;
using Domain.Logic.Entities.Administracao;

namespace Application.ViewModel.DepartamentoAssessoriaTecnica.Processo
{
    public class RelatorAreaResponsavelProcessoViewModel
    {
        public int RelatorAreaResponsavelProcessoID { get; set; }
        public int PessoaAreaID { get; set; }
        public int AreaResponsavelProcessoID { get; set; }
        public ESituacao SituacaoValorID { get; set; }
        public DateTime DataCadastro { get; set; }
        public int UsuarioCadastroID { get; set; }
        public DateTime? DataAtualizacao { get; set; }
        public int? UsuarioAtualizacaoID { get; set; }

        public virtual PessoaArea PessoaArea { get; set; }
        public virtual AreaResponsavelProcessoViewModel AreaResponsavelProcesso { get; set; }
    }
}
