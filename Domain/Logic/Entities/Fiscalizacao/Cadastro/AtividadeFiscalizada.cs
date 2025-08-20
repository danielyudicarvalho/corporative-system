using System;
using System.Collections.Generic;
using Domain.Architecture;
using Domain.Logic.Entities.Autenticacao;
using Domain.Logic.ConstantTypes;
using Domain.Logic.Entities.Fiscalizacao.FichaVisita;

namespace Domain.Logic.Entities.Fiscalizacao.Cadastro
{
    public class AtividadeFiscalizada : Auditor
    {
        public AtividadeFiscalizada()
        {
            AtividadesResponsavel = new List<AtividadeResponsavelFichaVisita>();
        }

        public int AtividadeFiscalizadaID { get; set; }
        public string Descricao { get; set; }
        public ESituacaoAtividadeFiscalizada SituacaoValorID { get; set; }
        public int UsuarioCadastroID { get; set; }
        public DateTime DataCadastro { get; set; }
        public int? UsuarioAtualizacaoID { get; set; }
        public DateTime? DataAtualizacao { get; set; }


        public virtual Usuario UsuarioCadastro { get; set; }
        public virtual Usuario UsuarioAtualizacao { get; set; }

        public virtual ICollection<AtividadeResponsavelFichaVisita> AtividadesResponsavel { get; set; }
    }
}
