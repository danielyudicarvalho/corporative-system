namespace Test.Logic.Builders.Administracao
{
    using System;
    using Commons.Util;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.Entities.Administracao;

    internal class ConfiguracaoSistemaBuilder
    {
        private int _configuracaoSistemaID;
        private string _tipoPublicacao;
        private string _versaoPublicacao;
        private string _dataPublicacao;
        private string _enderecoDaAplicacao;
        private string _nomeDoSistema;
        private string _emailDeSuporte;
        private string _telefoneDeSuporte;
        private string _emailDoSistema;
        private string _senhaEmailDoSistema;
        private string _smtpHost;
        private string _smtpPorta;
        private string _gabaritoEmailNovoUsuario;
        private string _gabaritoEmailCadastroUsuario;
        private string _gabaritoEmailRelembrarSenha;
        private string _gabaritoEmailAlteracaoSenha;
        private string _gabaritoEmailArtVinculada;
        private string _gabaritoEmailContato;
        private string _gabaritoEmailManifesto;
        private ESituacao _situacaoValorID;
        private int _quantidadeDiasValidadeSenha;

        internal ConfiguracaoSistemaBuilder ComConfiguracaoSistemaID(int configuracaoSistemaID)
        {
            _configuracaoSistemaID = configuracaoSistemaID;
            return this;
        }

        internal ConfiguracaoSistemaBuilder ComTipoPublicacao(ETipoPublicacao tipoPublicacao)
        {
            _tipoPublicacao = tipoPublicacao.Descricao();
            return this;
        }

        internal ConfiguracaoSistemaBuilder ComVersaoPublicacao(string versaoPublicacao)
        {
            _versaoPublicacao = versaoPublicacao;
            return this;
        }

        internal ConfiguracaoSistemaBuilder ComDataPublicacao(DateTime dataPublicacao)
        {
            _dataPublicacao = dataPublicacao.ToShortDateString();
            return this;
        }

        internal ConfiguracaoSistemaBuilder ComEnderecoDaAplicacao(string enderecoAplicacao)
        {
            _enderecoDaAplicacao = enderecoAplicacao;
            return this;
        }

        internal ConfiguracaoSistemaBuilder ComNomeDoSistema(string nomeDoSistema)
        {
            _nomeDoSistema = nomeDoSistema;
            return this;
        }

        internal ConfiguracaoSistemaBuilder ComEmailDeSuporte(string emailDeSuporte)
        {
            _emailDeSuporte = emailDeSuporte;
            return this;
        }

        internal ConfiguracaoSistemaBuilder ComTelefoneDeSuporte(string telefoneDeSuporte)
        {
            _telefoneDeSuporte = telefoneDeSuporte;
            return this;
        }

        internal ConfiguracaoSistemaBuilder ComEmailDoSistema(string emailDoSistema)
        {
            _emailDoSistema = emailDoSistema;
            return this;
        }

        internal ConfiguracaoSistemaBuilder ComSenhaEmailDoSistema(string senhaEmailDoSistema)
        {
            _senhaEmailDoSistema = senhaEmailDoSistema;
            return this;
        }

        internal ConfiguracaoSistemaBuilder ComSmtpHost(string smtpHost)
        {
            _smtpHost = smtpHost;
            return this;
        }

        internal ConfiguracaoSistemaBuilder ComSmtpPorta(string smtpPorta)
        {
            _smtpPorta = smtpPorta;
            return this;
        }

        internal ConfiguracaoSistemaBuilder ComGabaritoEmailNovoUsuario(string gabaritoEmailNovoUsuario)
        {
            _gabaritoEmailNovoUsuario = gabaritoEmailNovoUsuario;
            return this;
        }

        internal ConfiguracaoSistemaBuilder ComGabaritoEmailCadastroUsuario(string gabaritoEmailCadastroUsuario)
        {
            _gabaritoEmailCadastroUsuario = gabaritoEmailCadastroUsuario;
            return this;
        }

        internal ConfiguracaoSistemaBuilder ComGabaritoEmailRelembrarSenha(string gabaritoEmailRelembrarSenha)
        {
            _gabaritoEmailRelembrarSenha = gabaritoEmailRelembrarSenha;
            return this;
        }

        internal ConfiguracaoSistemaBuilder ComGabaritoEmailAlteracaoSenha(string gabaritoEmailAlteracaoSenha)
        {
            _gabaritoEmailAlteracaoSenha = gabaritoEmailAlteracaoSenha;
            return this;
        }

        internal ConfiguracaoSistemaBuilder ComGabaritoEmailArtVinculada(string gabaritoEmailArtVinculada)
        {
            _gabaritoEmailArtVinculada = gabaritoEmailArtVinculada;
            return this;
        }

        internal ConfiguracaoSistemaBuilder ComGabaritoEmailContato(string gabaritoEmailContato)
        {
            _gabaritoEmailContato = gabaritoEmailContato;
            return this;
        }

        internal ConfiguracaoSistemaBuilder ComQuantidadeDiasValidadeSenha(int quantidadeDiasValidadeSenha)
        {
            _quantidadeDiasValidadeSenha = quantidadeDiasValidadeSenha;
            return this;
        }

        internal ConfiguracaoSistemaBuilder ComGabaritoEmailManifesto(string gabaritoEmailManifesto)
        {
            _gabaritoEmailManifesto = gabaritoEmailManifesto;
            return this;
        }

        internal ConfiguracaoSistemaBuilder ComSituacao(ESituacao situacaoValorID)
        {
            _situacaoValorID = situacaoValorID;
            return this;
        }

        internal static ConfiguracaoSistemaBuilder CriarUmaNovaConfiguracao()
        {
            return new ConfiguracaoSistemaBuilder();
        }

        internal ConfiguracaoSistema Criar()
        {
            return new ConfiguracaoSistema
            {
                ConfiguracaoSistemaID = _configuracaoSistemaID,
                TipoPublicacao = _tipoPublicacao,
                VersaoPublicacao = _versaoPublicacao,
                DataPublicacao = _dataPublicacao,
                EnderecoDaAplicacao = _enderecoDaAplicacao,
                NomeDoSistema = _nomeDoSistema,
                EmailDeSuporte = _emailDeSuporte,
                TelefoneDeSuporte = _telefoneDeSuporte,
                EmailDoSistema = _emailDoSistema,
                SenhaEmailDoSistema = _senhaEmailDoSistema,
                SmtpHost = _smtpHost,
                SmtpPorta = _smtpPorta,
                GabaritoEmailNovoUsuario = _gabaritoEmailNovoUsuario,
                GabaritoEmailCadastroUsuario = _gabaritoEmailCadastroUsuario,
                GabaritoEmailRelembrarSenha = _gabaritoEmailRelembrarSenha,
                GabaritoEmailAlteracaoSenha = _gabaritoEmailAlteracaoSenha,
                GabaritoEmailArtVinculada = _gabaritoEmailArtVinculada,
                GabaritoEmailContato = _gabaritoEmailContato,
                GabaritoEmailManifesto = _gabaritoEmailManifesto,
                SituacaoValorID = _situacaoValorID,
                QuantidadeDiasValidadeSenha = _quantidadeDiasValidadeSenha
            };
        }
    }
}