namespace Domain.Logic.Entities.Eleicao
{
    using System;
    using System.Collections.Generic;
    using Architecture;
    using ConstantTypes;
    using Autenticacao;
    using Cadastro;
    public class LocalVotacao : BaseEntity
    {
        public int LocalVotacaoID { get; set; }
        public int CalendarioEleitoralID { get; set; }
        public int MunicipioID { get; set; }
        public ESituacaoLocalVotacao SituacaoValorID { get; set; }
        public int UsuarioCadastroID { get; set; }
        public DateTime DataCadastro { get; set; }
        public int? UsuarioAtualizacaoID { get; set; }
        public DateTime? DataAtualizacao { get; set; }

        public virtual CalendarioEleitoral Calendario { get; set; }
        public virtual Municipio Municipio { get; set; }
        public virtual Usuario UsuarioCadastro { get; set; }
        public virtual Usuario UsuarioAtualizacao { get; set; }
        public virtual ICollection<Municipio> Municipios{ get; set; } = new List<Municipio>();
        public virtual ICollection<OpcaoLocalVotacao> Opcoes { get; set; } = new List<OpcaoLocalVotacao>();

        public override bool EstadoValido()
        {

            if(MunicipioID <=0)
                AdicionarQuebraDeRegra("Informe o Município do Local de Votação!");

            if (SituacaoValorID <= 0)
                AdicionarQuebraDeRegra("Informe a Situação!");

            if (UsuarioCadastroID <= 0)
                AdicionarQuebraDeRegra("Informe o Usuário de Cadastro!");

            if (DataCadastro == DateTime.MinValue)
                AdicionarQuebraDeRegra("Informe a Data de Cadastro!");

            return EhValido;
        }
    }
}
