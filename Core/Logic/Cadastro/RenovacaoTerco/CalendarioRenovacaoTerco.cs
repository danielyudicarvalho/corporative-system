using System;
using System.Collections.Generic;
using Core.Architecture;
using Core.Logic.Autenticacao;
using Core.Logic.ConstantTypes;

namespace Core.Logic.Cadastro.RenovacaoTerco
{
    public class CalendarioRenovacaoTerco : Auditor
    {
        public CalendarioRenovacaoTerco()
        {
            OpcoesProfissionalRenovacaoTerco = new List<OpcaoProfissionalRenovacaoTerco>();
        }

        public int CalendarioRenovacaoTercoID { get; set; }
        public DateTime DataInicio { get; set; }
        public DateTime DataFim { get; set; }
        public ETipoRenovacaoTerco TipoOpcaoValorID { get; set; }
        public ESituacao SituacaoValorID { get; set; }
        public int UsuarioCadastroID { get; set; }
        public DateTime DataCadastro { get; set; }
        public int? UsuarioAtualizacaoID { get; set; }
        public DateTime? DataAtualizacao { get; set; }

        public virtual Usuario UsuarioCadastro { get; set; }
        public virtual Usuario UsuarioAtualizacao { get; set; }

        public bool PodeEditar => DataFim >= DateTime.Today;

        //não mapeado
        public int? Ano { get; set; }

        public virtual ICollection<OpcaoProfissionalRenovacaoTerco> OpcoesProfissionalRenovacaoTerco { get; set; }
    }
}
