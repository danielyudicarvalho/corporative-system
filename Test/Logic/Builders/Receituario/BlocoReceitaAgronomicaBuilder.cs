namespace Test.Logic.Builders.Receituario
{
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.Entities.Art;
    using Domain.Logic.Entities.Cadastro.PF.Profissional;
    using Domain.Logic.Entities.Receituario;
    using System;
    using System.Collections.Generic;

    internal class BlocoReceitaAgronomicaBuilder
    {
        private int _blocoReceitaAgronomicaID;
        private int _profissionalID;
        private string _cpfProfissional;
        private string _nomeProfissional;
        private string _numeroRegistroVisto;
        private string _numeroArt;
        private int? _artID;
        private DateTime _periodoEmissao;
        private ESituacaoBlocoReceitaAgronomica _situacaoValorID;
        private DateTime _dataCadastro;
        private int _usuarioCadastroID;
        private DateTime? _dataAtualizacao;
        private int? _usuarioAtualizacaoID;
        private ProfissionalSistema _profissionalSistema;
        private Art _art;
        private readonly List<NumeroBlocoReceitaAgronomica> _numeros = new List<NumeroBlocoReceitaAgronomica>();

        internal static BlocoReceitaAgronomicaBuilder CriarUmNovoBlocoReceitaAgronomica()
        {
            return new BlocoReceitaAgronomicaBuilder();
        }

        internal BlocoReceitaAgronomicaBuilder ComBlocoReceitaAgronomicaID(int blocoReceitaAgronomicaID)
        {
            _blocoReceitaAgronomicaID = blocoReceitaAgronomicaID;
            return this;
        }

        internal BlocoReceitaAgronomicaBuilder ComProfissionalID(int profissionalID)
        {
            _profissionalID = profissionalID;
            return this;
        }

        internal BlocoReceitaAgronomicaBuilder ComProfissionalSistema(ProfissionalSistema profissionalSistema)
        {
            _profissionalSistema = profissionalSistema;
            _profissionalID = profissionalSistema.PessoaID;
            return this;
        }

        internal BlocoReceitaAgronomicaBuilder ComCpfProfissional(string cpfProfissional)
        {
            _cpfProfissional = cpfProfissional;
            return this;
        }

        internal BlocoReceitaAgronomicaBuilder ComNomeProfissional(string nomeProfissional)
        {
            _nomeProfissional = nomeProfissional;
            return this;
        }

        internal BlocoReceitaAgronomicaBuilder ComNumeroRegistroVisto(string numeroRegistroVisto)
        {
            _numeroRegistroVisto = numeroRegistroVisto;
            return this;
        }

        internal BlocoReceitaAgronomicaBuilder ComNumeroArt(string numeroArt)
        {
            _numeroArt = numeroArt;
            return this;
        }

        internal BlocoReceitaAgronomicaBuilder ComArtID(int artID)
        {
            _artID = artID;
            return this;
        }

        internal BlocoReceitaAgronomicaBuilder ComArt(Art art)
        {
            _art = art;
            _artID = art.ArtID;
            return this;
        }

        internal BlocoReceitaAgronomicaBuilder ComPeriodoEmissao(DateTime periodoEmissao)
        {
            _periodoEmissao = periodoEmissao;
            return this;
        }

        internal BlocoReceitaAgronomicaBuilder ComSituacao(ESituacaoBlocoReceitaAgronomica situacaoValorID)
        {
            _situacaoValorID = situacaoValorID;
            return this;
        }

        internal BlocoReceitaAgronomicaBuilder ComDataCadastro(DateTime dataCadastro)
        {
            _dataCadastro = dataCadastro;
            return this;
        }

        internal BlocoReceitaAgronomicaBuilder ComUsuarioCadastroID(int usuarioCadastroID)
        {
            _usuarioCadastroID = usuarioCadastroID;
            return this;
        }

        internal BlocoReceitaAgronomicaBuilder ComDataAtualizacao(DateTime dataAtualizacao)
        {
            _dataAtualizacao = dataAtualizacao;
            return this;
        }

        internal BlocoReceitaAgronomicaBuilder ComUsuarioAtualizacaoID(int usuarioAtualizacaoID)
        {
            _usuarioAtualizacaoID = usuarioAtualizacaoID;
            return this;
        }

        internal BlocoReceitaAgronomicaBuilder AdicionarNumeroBlocoReceitaAgronomica(NumeroBlocoReceitaAgronomica numeroBlocoReceitaAgronomica)
        {
            _numeros.Add(numeroBlocoReceitaAgronomica);
            return this;
        }

        internal BlocoReceitaAgronomica Criar()
        {
            return new BlocoReceitaAgronomica
            {
                ArtID = _artID,
                ProfissionalID = _profissionalID,
                SituacaoValorID = _situacaoValorID,
                Art = _art,
                DataCadastro = _dataCadastro,
                UsuarioCadastroID = _usuarioCadastroID,
                ProfissionalSistema = _profissionalSistema,
                BlocoReceitaAgronomicaID = _blocoReceitaAgronomicaID,
                CpfProfissional = _cpfProfissional,
                DataAtualizacao = _dataAtualizacao,
                NomeProfissional = _nomeProfissional,
                NumeroArt = _numeroArt,
                NumeroRegistroVisto = _numeroRegistroVisto,
                Numeros = _numeros,
                PeriodoEmissao = _periodoEmissao,
                UsuarioAtualizacaoID = _usuarioAtualizacaoID
            };
        }
    }
}