namespace Domain.Logic.Entities.Financeiro
{
    using ConstantTypes;
    using System;

    public class PlanoContasContabil
    {
        public int PlanoContasContabilID { get; set; }
        public string Codigo { get; set; }
        public string CodigoResumido { get; set; }
        public string NomeConta { get; set; }
        public ESituacao SituacaoValorID { get; set; }
        public DateTime DataCadastro { get; set; }
        public int UsuarioCadastroID { get; set; }
        public DateTime? DataAtualizacao { get; set; }
        public int? UsuarioAtualizacaoID { get; set; }

        public override string ToString()
        {
            return $"{Codigo} - {NomeConta}";
        }
    }
}