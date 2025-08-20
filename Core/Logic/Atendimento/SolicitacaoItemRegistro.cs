namespace Core.Logic.Atendimento
{
    using Autenticacao;
    using Cadastro;
    using ConstantTypes;
    using System;
    using System.Collections.Generic;

    public class SolicitacaoItemRegistro
    {
        public SolicitacaoItemRegistro()
        {
            ItensAnexo = new List<SolicitacaoItem>();
        }

        public int SolicitacaoItemRegistroID { get; set; }
        public int SolicitacaoID { get; set; }
        public int TituloProfissionalID { get; set; }
        public ESituacao SituacaoValorID { get; set; }
        public DateTime DataColacaoConclusao { get; set; }
        public int? InstituicaoCampusID { get; set; }
        public string DescricaoInstituicao { get; set; }
        public int? CursoID { get; set; }
        public string DescricaoCurso { get; set; }
        public string Restricao { get; set; }
        public string Atribuicao { get; set; }
        public DateTime? DataFim { get; set; }
        public bool ComPermissaoGeorreferenciamento { get; set; }

        public int UsuarioCadastroID { get; set; }
        public DateTime DataCadastro { get; set; }
        public int? UsuarioAtualizacaoID { get; set; }
        public DateTime? DataAtualizacao { get; set; }

        public virtual Usuario UsuarioCadastro { get; set; }
        public virtual Usuario UsuarioAtualizacao { get; set; }
        public virtual Solicitacao Solicitacao { get; set; }
        public virtual TituloProfissional TituloProfissional { get; set; }
        public virtual Curso Curso { get; set; }
        public virtual InstituicaoCampus InstituicaoCampus { get; set; }

        public virtual ICollection<SolicitacaoItem> ItensAnexo { get; set; }
    }
}




