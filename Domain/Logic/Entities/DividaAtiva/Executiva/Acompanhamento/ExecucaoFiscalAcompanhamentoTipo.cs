namespace Domain.Logic.Entities.DividaAtiva.Executiva.Acompanhamento
{
    using Architecture;
    using Autenticacao;
    using ConstantTypes;
    using ConstantTypes.Cadastro.Arquivo;
    using ConstantTypes.DividaAtiva;
    using System;
    using System.Collections.Generic;

    public class ExecucaoFiscalAcompanhamentoTipo : BaseEntity
    {
        public int ExecucaoFiscalAcompanhamentoTipoID { get; set; }
        public ETipoMetadado TipoMetadadoValorID { get; set; }
        public ETipoAcompanhamentoAcaoExecucaoFiscal TipoAcompanhamentoValorID { get; set; }
        public bool EhObrigatorio { get; set; }
        public bool EntraNaGeracaoDaMemoriaCalculo { get; set; }
        public ESituacaoExecucaoFiscalAcompanhamento SituacaoValorID { get; set; }
        public int UsuarioCadastroID { get; set; }
        public DateTime DataCadastro { get; set; }
        public int? UsuarioAtualizacaoID { get; set; }
        public DateTime? DataAtualizacao { get; set; }

        public virtual Usuario UsuarioCadastro { get; set; }
        public virtual Usuario UsuarioAtualizacao { get; set; }

        public virtual ICollection<DividaAtivaExecucaoFiscalAcompanhamentoItem> Itens { get; set; }

        public override bool EstadoValido()
        {
            if (TipoMetadadoValorID < 0)
                AdicionarQuebraDeRegra("Informe o Metadado!");

            if (TipoAcompanhamentoValorID < 0)
                AdicionarQuebraDeRegra("Informe o Acompanhamento!");

            if (SituacaoValorID <= 0)
                AdicionarQuebraDeRegra("Informe  a Situação!");

            if (UsuarioAtualizacaoID < 0)
                AdicionarQuebraDeRegra("Informe o Usuário de cadastro!");

            if (DataCadastro == DateTime.MinValue)
                AdicionarQuebraDeRegra("Informe a Data de cadastro!");

            return EhValido;
        }
    }
}