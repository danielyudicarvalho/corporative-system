namespace Domain.Logic.Entities.Administracao
{
    using Architecture;
    using ConstantTypes;
    using System;
    using Autenticacao;

    public class ConfiguracaoSistema : BaseEntity
    {
        public int ConfiguracaoSistemaID { get; set; }
        public string TipoPublicacao { get; set; }
        public string VersaoPublicacao { get; set; }
        public string DataPublicacao { get; set; }
        public string EnderecoDaAplicacao { get; set; }
        public string NomeDoSistema { get; set; }
        public string EmailDeSuporte { get; set; }
        public string TelefoneDeSuporte { get; set; }
        public string EmailDoSistema { get; set; }
        public string SenhaEmailDoSistema { get; set; }
        public string SmtpHost { get; set; }
        public string SmtpPorta { get; set; }
        public string GabaritoEmailNovoUsuario { get; set; }
        public string GabaritoEmailCadastroUsuario { get; set; }
        public string GabaritoEmailRelembrarSenha { get; set; }
        public string GabaritoEmailAlteracaoSenha { get; set; }
        public string GabaritoEmailArtVinculada { get; set; }
        public string GabaritoEmailContato { get; set; }
        public string GabaritoEmailManifesto { get; set; }
        public int QuantidadeDiasValidadeSenha { get; set; }
        public ESituacao SituacaoValorID { get; set; }
        public int UsuarioCadastroID { get; set; }
        public DateTime DataCadastro { get; set; }
        public int? UsuarioAtualizacaoID { get; set; }
        public DateTime? DataAtualizacao { get; set; }

        public virtual Usuario UsuarioCadastro { get; set; }
        public virtual Usuario UsuarioAtualizacao { get; set; }

        public ETipoPublicacao TipoPublicacaoEnum => TipoPublicacao.ToLower().StartsWith("prod") ? ETipoPublicacao.PRODUÇÃO : TipoPublicacao.ToLower().StartsWith("hom") ? ETipoPublicacao.HOMOLOGAÇÃO
            : TipoPublicacao.ToLower().StartsWith("teste") ? ETipoPublicacao.TESTE : TipoPublicacao.ToLower().StartsWith("trein") ? ETipoPublicacao.TREINAMENTO : ETipoPublicacao.DESENVOLVIMENTO;

        public override bool EstadoValido()
        {
            throw new NotImplementedException();
        }
    }
}