namespace Domain.Logic.Entities.Administracao
{
    using Architecture;
    using Autenticacao;
    using Cadastro.Arquivo;
    using Commons.Util;
    using ConstantTypes;
    using ConstantTypes.Administracao;
    using System;

    public class Versao : BaseEntity
    {
        public int VersaoID { get; set; }
        public ETipoVersao TipoVersaoValorID { get; set; }
        public string NomeVersao { get; set; }
        public string Descricao { get; set; }
        public ESituacao SituacaoValorID { get; set; }
        public DateTime DataCadastro { get; set; }
        public DateTime? DataAtualizacao { get; set; }
        public int UsuarioCadastroID { get; set; }
        public int? UsuarioAtualizacaoID { get; set; }
        public int? SumarioAnexoID { get; set; }

        public virtual Usuario UsuarioCadastro { get; set; }
        public virtual Usuario UsuarioAtualizacao { get; set; }
        public virtual SumarioAnexo SumarioAnexo { get; set; }

        public string NomeEDescricao()
        {
            return $"{NomeVersao} =>  {Descricao}";
        }

        public Anexo Anexo { get; set; }

        public void ConfiguraCadastroAnexo()
        {
            Anexo.NomeTabela = ToString();
            Anexo.ChavePrimariaTabela = VersaoID;
        }

        public void ConfigurarCadastro(int usuarioID)
        {
            SituacaoValorID = ESituacao.ATIVO;
            DataCadastro = DateTime.Now;
            UsuarioCadastroID = usuarioID;
        }

        public void ConfiguraEdicao(Versao versao, int usuarioID)
        {
            UsuarioCadastroID = versao.UsuarioCadastroID;
            SituacaoValorID = versao.SituacaoValorID;
            DataCadastro = versao.DataCadastro;
            SumarioAnexoID = versao.SumarioAnexoID;

            UsuarioAtualizacaoID = usuarioID;
            DataAtualizacao = DateTime.Now;
        }

        public void AtivaInativa(int usuarioID)
        {
            SituacaoValorID = SituacaoValorID == ESituacao.ATIVO ? ESituacao.INATIVO : ESituacao.ATIVO;
            UsuarioAtualizacaoID = usuarioID;
            DataAtualizacao = DateTime.Now;
        }

        public override bool EstadoValido()
        {
            if (string.IsNullOrWhiteSpace(NomeVersao))
            {
                AdicionarMensagem("Informe a Versão.", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                EhValido = false;
            }

            if (string.IsNullOrWhiteSpace(Descricao))
            {
                AdicionarMensagem("Informe a descrição.", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                EhValido = false;
            }

            if (TipoVersaoValorID == 0)
            {
                AdicionarMensagem("Informe o tipo da versão.", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                EhValido = false;
            }

            if (VersaoID == 0 && TipoVersaoValorID == ETipoVersao.APLICATIVO_FICHA_DE_VISITA && Anexo?.Arquivo == null)
            {
                AdicionarMensagem("Informe a APK do aplicativo.", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                EhValido = false;
            }
            if (VersaoID == 0 && TipoVersaoValorID == ETipoVersao.ASSINADOR_DIGITAL && Anexo?.Arquivo == null)
            {
                AdicionarMensagem("Informe o .exe do assinador.", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                EhValido = false;
            }

            return EhValido;
        }
    }
}