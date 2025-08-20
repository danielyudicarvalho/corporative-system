namespace Domain.Logic.Entities.Processo.AutoInfracao.Distribuicao
{
    using System;
    using System.Collections.Generic;
    using Architecture;
    using ConstantTypes;
    using Autenticacao;
    using Cadastro.PF.Profissional;
    using static System.DateTime;
    public class ProcessoAIDistribuicaoLoteProfissional : BaseEntity
    {
        public ProcessoAIDistribuicaoLoteProfissional() { }
        internal ProcessoAIDistribuicaoLoteProfissional(ProfissionalSistema profissionalSistema,int processoAIInstanciaJulgadoraID, int usuarioID)
        {
            Conselheiro = profissionalSistema;
            ConselheiroPessoaID = profissionalSistema.PessoaID;
            DataPrevisaoTerminoMandato = profissionalSistema.ObterDataPrevisaoTerminoPorInstanciaJulgadora(processoAIInstanciaJulgadoraID);
            UsuarioCadastroID = usuarioID;
            SituacaoValorID = ESituacaoProcessoAIDistribuicaoLoteConselheiro.ATIVO;
            DataCadastro = Now;
        }

        public int ProcessoAIDistribuicaoLoteProfissionalID { get; set; }
        public int ProcessoAIDistribuicaoLoteID { get; set; }
        public int ConselheiroPessoaID { get; set; }
        public ESituacaoProcessoAIDistribuicaoLoteConselheiro SituacaoValorID { get; set; }
        public DateTime? DataPrevisaoTerminoMandato { get; set; }
        public int UsuarioCadastroID { get; set; }
        public DateTime DataCadastro { get; set; }
        public int? UsuarioAtualizacaoID { get; set; }
        public DateTime? DataAtualizacao { get; set; }
        public virtual ProcessoAIDistribuicaoLote DistribuicaoEmLote { get; set; }
        public virtual ProfissionalSistema Conselheiro { get; set; }
        public virtual Usuario UsuarioCadastro { get; set; }
        public virtual Usuario UsuarioAtualizacao { get; set; }
        public virtual ICollection<ProcessoAIDistribuicaoLoteProcesso> ProcessosDistribuicao { get; set; } = new List<ProcessoAIDistribuicaoLoteProcesso>();

        public int TotalProcessos => ProcessosDistribuicao.Count;

        public void AtribuirProcesso(ProcessoAIDistribuicaoLoteProcesso processo)
        {
            processo.VerificaSePodeRealizarAtribuicao(Conselheiro);

            if (processo.EhValido)
            {
                ProcessosDistribuicao.Add(processo);
                processo.ProfissionalDistribuicao = this;
            }
            else
            {
                AdicionarQuebrasDeRegra(processo.ObterMensagens());
            }
        }

        public override bool EstadoValido()
        {
            if (ConselheiroPessoaID <= 0)
                AdicionarQuebraDeRegra("Informe o Conselheiro!");

            if (SituacaoValorID <= 0)
                AdicionarQuebraDeRegra("Situação não foi informada!");

            if (UsuarioCadastroID <= 0)
                AdicionarQuebraDeRegra("Usuário de cadastro não foi informado!");

            if (DataCadastro == MinValue)
                AdicionarQuebraDeRegra("Data de cadastro não foi informada!");

            return EhValido;

        }

        public override string ToString()
        {
            return Conselheiro != null ? Conselheiro.ToString() : string.Empty;
        }
    }
}
