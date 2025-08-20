namespace Test.Logic.Builders.SistemaLegado.Art
{
    using Domain.Logic.Entities.Galera;
    using System;

    internal class ArtSistemaLegadoLogBuilder
    {
        private int _artSistemaLegadoLogID;
        private long _artID;
        private string _cpfProfissional;
        private string _numeroART;
        private string _acao;
        private string _jsonOriginal;
        private string _jsonAtualizado;
        private DateTime _dataCadastro;
        private int _usuarioCadastroID;

        internal ArtSistemaLegadoLogBuilder ComArtSistemaLegadoLogID(int artSistemaLegadoLogID)
        {
            _artSistemaLegadoLogID = artSistemaLegadoLogID;
            return this;
        }

        internal ArtSistemaLegadoLogBuilder ComArtID(long artID)
        {
            _artID = artID;
            return this;
        }

        internal ArtSistemaLegadoLogBuilder ComCpfProfissional(string cpfProfissional)
        {
            _cpfProfissional = cpfProfissional;
            return this;
        }

        internal ArtSistemaLegadoLogBuilder ComNumeroART(string numeroART)
        {
            _numeroART = numeroART;
            return this;
        }

        internal ArtSistemaLegadoLogBuilder ComAcao(string acao)
        {
            _acao = acao;
            return this;
        }

        internal ArtSistemaLegadoLogBuilder ComJsonOriginal(string jsonOriginal)
        {
            _jsonOriginal = jsonOriginal;
            return this;
        }

        internal ArtSistemaLegadoLogBuilder ComJsonAtualizado(string jsonAtualizado)
        {
            _jsonAtualizado = jsonAtualizado;
            return this;
        }

        internal ArtSistemaLegadoLogBuilder ComDataCadastro(DateTime dataCadastro)
        {
            _dataCadastro = dataCadastro;
            return this;
        }

        internal ArtSistemaLegadoLogBuilder ComUsuarioCadastroID(int usuarioCadastroID)
        {
            _usuarioCadastroID = usuarioCadastroID;
            return this;
        }

        internal ArtSistemaLegadoLog Criar()
        {
            return new ArtSistemaLegadoLog
            {
                ArtID = _artID,
                NumeroART = _numeroART,
                CpfProfissional = _cpfProfissional,
                Acao = _acao,
                ArtSistemaLegadoLogID = _artSistemaLegadoLogID,
                DataCadastro = _dataCadastro,
                JsonOriginal = _jsonOriginal,
                JsonAtualizado = _jsonAtualizado,
                UsuarioCadastroID = _usuarioCadastroID
            };
        }
    }
}