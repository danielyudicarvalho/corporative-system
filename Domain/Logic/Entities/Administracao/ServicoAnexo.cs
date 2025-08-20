namespace Domain.Logic.Entities.Administracao
{
    using Autenticacao;
    using ConstantTypes;
    using ConstantTypes.Administracao;
    using ConstantTypes.Cadastro;
    using System;

    public class ServicoAnexo
    {
        public int ServicoID { get; set; }
        public ETipoAnexoServico TipoAnexoValorID { get; set; }
        public ETipoSexo? TipoSexoValorID { get; set; }
        public bool EhMultiplo { get; set; }
        public bool TemData { get; set; }
        public string LabelData { get; set; }
        public bool Opcional { get; set; }
        public bool AnexoItem { get; set; }
        public ESituacaoServicoAnexo SituacaoValorID { get; set; }
        public DateTime DataCadastro { get; set; }
        public DateTime? DataAtualizacao { get; set; }
        public int UsuarioCadastroID { get; set; }
        public int? UsuarioAtualizacaoID { get; set; }

        public virtual Servico Servico { get; set; }
        public virtual Usuario UsuarioCadastro { get; set; }
        public virtual Usuario UsuarioAtualizacao { get; set; }
    }
}