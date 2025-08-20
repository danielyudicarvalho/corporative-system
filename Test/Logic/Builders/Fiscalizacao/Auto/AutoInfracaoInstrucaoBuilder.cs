namespace Test.Logic.Builders.Fiscalizacao.Auto
{
    using System;
    using System.Collections.Generic;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Entities.Fiscalizacao.Auto;
    using Domain.Logic.Entities.Cadastro.Arquivo;
    public class AutoInfracaoInstrucaoBuilder
    {

        private int autoInfracaoInstrucaoID;
        private int autoInfracaoID;
        private string descricao;

        private int? autoInfracaoComplementacaoID;

        private ESituacaoInstrucaoAI situacaoValorID;
        private DateTime dataCadastro;
        private int usuarioCadastroID;
        private int? usuarioAtualizacaoID;
        private DateTime? dataAtualizacao;

        private AutoInfracaoComplementacao complementacao;
        private AutoInfracao autoInfracao;
        private Usuario usuarioCadastro;
        private Usuario usuarioAtualizacao;

        private readonly IList<SumarioAnexo> anexos  = new List<SumarioAnexo>();


        public static AutoInfracaoInstrucaoBuilder CriarUmaNovaInstrucao()
        {
            return new AutoInfracaoInstrucaoBuilder();
        }

        public AutoInfracaoInstrucaoBuilder ComAutoInfracaoInstrucaoID(int autoInfracaoInstrucaoID)
        {
            this.autoInfracaoInstrucaoID = autoInfracaoInstrucaoID;
            return this;
        }

        public AutoInfracaoInstrucaoBuilder ComAutoInfracaoID(int autoInfracaoID)
        {
            this.autoInfracaoID = autoInfracaoID;
            return this;
        }

        public AutoInfracaoInstrucaoBuilder ComDescricao(string descricao)
        {
            this.descricao = descricao;
            return this;
        }


        public AutoInfracaoInstrucaoBuilder ComAutoInfracaoComplementacaoID(int autoInfracaoComplementacaoID)
        {
            this.autoInfracaoComplementacaoID = autoInfracaoComplementacaoID;
            return this;
        }

        public AutoInfracaoInstrucaoBuilder ComSituacaoValorID(ESituacaoInstrucaoAI situacaoValorID)
        {
            this.situacaoValorID = situacaoValorID;
            return this;
        }

        public AutoInfracaoInstrucaoBuilder ComUsuarioCadastroID(int usuarioCadastroID)
        {
            this.usuarioCadastroID = usuarioCadastroID;
            return this;
        }

        internal AutoInfracaoInstrucaoBuilder ComDataCadastro(DateTime dataCadastro)
        {
            this.dataCadastro = dataCadastro;
            return this;
        }

        internal AutoInfracaoInstrucaoBuilder AdicionarAnexo(SumarioAnexo anexo)
        {
            anexos.Add(anexo);
            return this;
        }

        public AutoInfracaoInstrucao Criar()
        {
            return new AutoInfracaoInstrucao
            {

                AutoInfracaoInstrucaoID = autoInfracaoInstrucaoID,
                AutoInfracaoID = autoInfracaoID,
                Descricao = descricao,
                AutoInfracaoComplementacaoID = autoInfracaoComplementacaoID,
                SituacaoValorID = situacaoValorID,
                DataCadastro = dataCadastro,
                UsuarioCadastroID = usuarioCadastroID,
                UsuarioAtualizacaoID = usuarioAtualizacaoID,
                DataAtualizacao = dataAtualizacao,
                Complementacao = complementacao,
                AutoInfracao = autoInfracao,
                UsuarioCadastro = usuarioCadastro,
                UsuarioAtualizacao = usuarioAtualizacao,
                Anexos = anexos

            };
        }
    }
}
