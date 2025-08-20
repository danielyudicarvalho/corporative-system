namespace Domain.Logic.Entities.Cadastro.PJ.Empresa
{
    using Architecture;
    using Autenticacao;
    using ConstantTypes;
    using ConstantTypes.Atendimento;
    using ConstantTypes.Cadastro;
    using System;

    public class FaixaPontuacaoEmpresaEspecial : BaseEntity
    {
        public int FaixaPontuacaoEmpresaEspecialID { get; set; }
        public ETipoFaixaPontuacaoEmpresaEspecial TipoPontuacaoValorID { get; set; }
        public EGrauRisco? NivelPontuacaoValorID { get; set; }
        public decimal? Inicio { get; set; }
        public decimal? Fim { get; set; }
        public int Ponto { get; set; }
        public ESituacaoFaixaPontuacaoEmpresaEspecial SituacaoValorID { get; set; }
        public DateTime DataCadastro { get; set; }
        public int UsuarioCadastroID { get; set; }
        public DateTime? DataAtualizacao { get; set; }
        public int? UsuarioAtualizacaoID { get; set; }

        public virtual Usuario UsuarioCadastro { get; set; }
        public virtual Usuario UsuarioAtualizacao { get; set; }

        public override bool EstadoValido()
        {
            return EhValido;
        }
    }
}