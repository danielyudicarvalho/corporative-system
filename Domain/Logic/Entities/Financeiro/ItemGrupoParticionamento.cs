using Domain.Logic.ConstantTypes;
using System;
using Domain.Logic.Entities.Cadastro.PJ;

namespace Domain.Logic.Entities.Financeiro
{
    public class ItemGrupoParticionamento
    {
        public int ItemGrupoParticionamentoID { get; set; }

        public int GrupoParticionamentoID { get; set; }
        public virtual GrupoParticionamento GrupoParticionamento { get; set; }

        public int PessoaJuridicaID { get; set; }
        public virtual PessoaJuridica PessoaJuridica { get; set; }
        
        public decimal Porcentagem { get; set; }

        public ESituacao SituacaoValorID { get; set; }
        public DateTime DataCadastro { get; set; }
        public int UsuarioCadastroID { get; set; }
        public DateTime? DataAtualizacao { get; set; }
        public int? UsuarioAtualizacaoID { get; set; }
    }
}