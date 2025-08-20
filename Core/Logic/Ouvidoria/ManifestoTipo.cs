using Core.Architecture;
using Core.Logic.Administracao;
using Core.Logic.Autenticacao;
using Core.Logic.ConstantTypes;
using System;

namespace Core.Logic.Ouvidoria
{
    public class ManifestoTipo : Auditor
    {
        public int ManifestoTipoID { get; set; }
        
        public int ServicoIDAssunto { get; set; }
        public virtual Servico ServicoAssunto { get; set; }

        public string Descricao { get; set; }
        public ESituacaoManifestoTipo SituacaoValorID { get; set; }

        public DateTime DataCadastro { get; set; }

        public int UsuarioCadastroID { get; set; }
        public virtual Usuario UsuarioCadastro { get; set; }

        public DateTime? DataAtualizacao { get; set; }

        public int? UsuarioAtualizacaoID { get; set; }
        public virtual Usuario UsuarioAtualizacao { get; set; }
    }
}