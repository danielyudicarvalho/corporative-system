using Core.Logic.Fiscalizacao.FichaVisita;

namespace Core.Logic.Fiscalizacao
{
    using ConstantTypes;
    using System;
    using System.Collections.Generic;

    public class IrregularidadeFiscalizada
    {
        public IrregularidadeFiscalizada()
        {
            IrregularidadesFiscalizadas = new List<IrregularidadeAtividadeResponsavelFichaVisita>();
        }

        public int IrregularidadeFiscalizadaID { get; set; }
        public string Nome { get; set; }
        public string Descricao { get; set; }
        public int InfracaoID { get; set; }
        public int PenalidadeID { get; set; }
        public ESituacaoIrregularidadeFiscalizada SituacaoValorID { get; set; }
        public int UsuarioCadastroID { get; set; }
        public DateTime DataCadastro { get; set; }
        public int? UsuarioAtualizacaoID { get; set; }
        public DateTime? DataAtualizacao { get; set; }

        public virtual Penalidade Penalidade { get; set; }
        public virtual Infracao Infracao { get; set; }

        public virtual ICollection<IrregularidadeAtividadeResponsavelFichaVisita> IrregularidadesFiscalizadas { get; set; }
    }
}