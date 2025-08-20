namespace Domain.Logic.Entities.Fiscalizacao.Auto
{
    using Autenticacao;
    using System;
    using System.Collections.Generic;
    using Architecture;
    using ConstantTypes;
    using Domain.Logic.Entities.Cadastro.Arquivo;
    public class AutoInfracaoInstrucao : BaseEntity
    {
        public AutoInfracaoInstrucao() { }

        public AutoInfracaoInstrucao(string descricao, int usuarioID)
        {
            Descricao = descricao;
            UsuarioCadastroID = usuarioID;
            SituacaoValorID = ESituacaoInstrucaoAI.ATIVO;
            DataCadastro = DateTime.Now;
        }

        public int AutoInfracaoInstrucaoID { get; set; }
        public int AutoInfracaoID { get; set; }
        public string Descricao { get; set; }

        public int? AutoInfracaoComplementacaoID { get; set; }

        public ESituacaoInstrucaoAI SituacaoValorID { get; set; }
        public DateTime DataCadastro { get; set; }
        public int UsuarioCadastroID { get; set; }
        public int? UsuarioAtualizacaoID { get; set; }
        public DateTime? DataAtualizacao { get; set; }

        public virtual AutoInfracaoComplementacao Complementacao { get; set; }
        public virtual AutoInfracao AutoInfracao { get; set; }
        public virtual Usuario UsuarioCadastro { get; set; }
        public virtual Usuario UsuarioAtualizacao { get; set; }
        public virtual ICollection<SumarioAnexo> Anexos { get; set; } = new List<SumarioAnexo>();


        internal bool PossuiComplementeacaoAtiva()
        {
            return Complementacao?.SituacaoValorID == ESituacaoAIComplementacaoDefesaInstrucao.ATIVO;
        }


        public void Cancelar(int usuarioID)
        {
            if(SituacaoValorID == ESituacaoInstrucaoAI.CANCELADO) return;

            SituacaoValorID = ESituacaoInstrucaoAI.CANCELADO;
            UsuarioAtualizacaoID = usuarioID;
            DataAtualizacao = DateTime.Now;

            if(!PossuiComplementeacaoAtiva()) return;

            Complementacao.Cancelar(usuarioID);
        }

        public void Complementar(AutoInfracaoComplementacao complementacao)
        {
            Complementacao = complementacao;
        }

        public override bool EstadoValido()
        {
            if (string.IsNullOrEmpty(Descricao))
                AdicionarQuebraDeRegra("Informe a Descrição!");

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
