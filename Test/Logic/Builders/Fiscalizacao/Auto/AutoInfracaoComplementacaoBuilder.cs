namespace Test.Logic.Builders.Fiscalizacao.Auto
{
    using System;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Entities.Cadastro.PF.Profissional;
    using Domain.Logic.Entities.Cadastro.PJ.Empresa;
    using Domain.Logic.Entities.Fiscalizacao.Auto;
    using Domain.Logic.Entities.Art;
    public class AutoInfracaoComplementacaoBuilder
    {

        private int autoInfracaoComplementacaoID;
        private int autoInfracaoID;
        private int? profissionalPessoaID;
        private int? empresaPessoaID;
        private int? artID;
        private string observacao;
        private ESituacaoAIComplementacaoDefesaInstrucao situacaoValorID;
        private DateTime DataCadastro;
        private int usuarioCadastroID;
        private DateTime? dataAtualizacao;
        private int? usuarioAtualizacaoID;
        private AutoInfracao auto;
        private Art art;
        private ProfissionalSistema profissional;
        private EmpresaSistema empresa;
        private Usuario usuarioCadastro;
        private Usuario usuarioAtualizacao;

        public static AutoInfracaoComplementacaoBuilder CriarNovaComplementacaoBuilder()
        {
            return new AutoInfracaoComplementacaoBuilder();
        }

        public AutoInfracaoComplementacaoBuilder ComAutoInfracaoComplementacaoID(int autoInfracaoComplementacaoID)
        {
            this.autoInfracaoComplementacaoID = autoInfracaoComplementacaoID;
            return this;
        }

        public AutoInfracaoComplementacaoBuilder ComAutoInfracaoID(int autoInfracaoID)
        {
            this.autoInfracaoID = autoInfracaoID;
            return this;
        }

        public AutoInfracaoComplementacaoBuilder ComAutoInfracao(AutoInfracao autoInfracao)
        {
            autoInfracaoID = autoInfracao.AutoInfracaoID;
            auto = autoInfracao;
            return this;
        }

        public AutoInfracaoComplementacaoBuilder ComProfissionalPessoaID(int profissionalPessoaID)
        {
            this.profissionalPessoaID = profissionalPessoaID;
            return this;
        }

        public AutoInfracaoComplementacaoBuilder ComProfissional(ProfissionalSistema profissional)
        {
            profissionalPessoaID = profissional.PessoaID;
            this.profissional = profissional;
            return this;
        }

        public AutoInfracaoComplementacaoBuilder ComEmpresaPessoaID(int empresaPessoaID)
        {
            this.empresaPessoaID = empresaPessoaID;
            return this;
        }

        public AutoInfracaoComplementacaoBuilder ComEmpresa(EmpresaSistema empresa)
        {
            this.empresa = empresa;
            empresaPessoaID = empresa.PessoaID;
            return this;
        }


        public AutoInfracaoComplementacaoBuilder ComArtID(int artID)
        {
            this.artID = artID;
            return this;
        }

        public AutoInfracaoComplementacaoBuilder ComArt(Art art)
        {
            artID = art.ArtID;
            this.art = art;
            return this;
        }

        public AutoInfracaoComplementacaoBuilder ComObservacao(string observacao)
        {
            this.observacao = observacao;
            return this;
        }

        public AutoInfracaoComplementacaoBuilder ComSituacaoValorID(ESituacaoAIComplementacaoDefesaInstrucao situacaoValorID)
        {
            this.situacaoValorID = situacaoValorID;
            return this;
        }


        public AutoInfracaoComplementacao Criar()
        {
            return new AutoInfracaoComplementacao
            {
                AutoInfracaoComplementacaoID = autoInfracaoComplementacaoID,
                AutoInfracaoID = autoInfracaoID,
                ProfissionalPessoaID = profissionalPessoaID,
                EmpresaPessoaID = empresaPessoaID,
                ArtID = artID,
                Observacao = observacao,
                SituacaoValorID = situacaoValorID,
                DataCadastro = DataCadastro,
                UsuarioCadastroID = usuarioCadastroID,
                DataAtualizacao = dataAtualizacao,
                UsuarioAtualizacaoID = usuarioAtualizacaoID,
                Auto = auto,
                Art = art,
                Profissional = profissional,
                Empresa = empresa,
                UsuarioCadastro = usuarioCadastro,
                UsuarioAtualizacao = usuarioAtualizacao
            };
        }
    }
}
