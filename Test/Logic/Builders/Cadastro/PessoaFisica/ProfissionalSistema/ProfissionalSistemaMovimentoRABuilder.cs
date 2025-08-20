namespace Test.Logic.Builders.Cadastro.PessoaFisica.ProfissionalSistema
{
    using Domain.Logic.Entities.Art;
    using Domain.Logic.Entities.Cadastro.PF.Profissional;
    using Domain.Logic.Entities.Receituario;
    using System;

    internal class ProfissionalSistemaMovimentoRABuilder
    {
        private int _profissionalSistemaMovimentoRAID;
        private int _profissionalSistemaID;
        private int _artID;
        private int? _receitaAgronomicaID;
        private int _quantidade;
        private int _quantidadeAtual;
        private string _descricao;
        private bool _expiracaoSaldoArt;
        private DateTime _dataCadastro;
        private int _usuarioCadastroID;
        private ProfissionalSistema _profissionalSistema;
        private Art _art;
        private ReceitaAgronomica _receitaAgronomica;

        internal static ProfissionalSistemaMovimentoRABuilder CriarUmNovoMovimentoRA()
        {
            return new ProfissionalSistemaMovimentoRABuilder();
        }

        internal ProfissionalSistemaMovimentoRABuilder ComProfissionalSistemaMovimentoRAID(int profissionalSistemaMovimentoRAID)
        {
            _profissionalSistemaMovimentoRAID = profissionalSistemaMovimentoRAID;
            return this;
        }

        internal ProfissionalSistemaMovimentoRABuilder ComProfissionalSistemaID(int profissionalSistemaID)
        {
            _profissionalSistemaID = profissionalSistemaID;
            return this;
        }

        internal ProfissionalSistemaMovimentoRABuilder ComProfissionalSistema(ProfissionalSistema profissionalSistema)
        {
            _profissionalSistema = profissionalSistema;
            _profissionalSistemaID = profissionalSistema.PessoaID;
            return this;
        }

        internal ProfissionalSistemaMovimentoRABuilder ComArtID(int artID)
        {
            _artID = artID;
            return this;
        }

        internal ProfissionalSistemaMovimentoRABuilder ComArt(Art art)
        {
            _art = art;
            _artID = art.ArtID;
            return this;
        }

        internal ProfissionalSistemaMovimentoRABuilder ComReceitaAgronomicaID(int receitaAgronomicaID)
        {
            _receitaAgronomicaID = receitaAgronomicaID;
            return this;
        }

        internal ProfissionalSistemaMovimentoRABuilder ComReceitaAgronomica(ReceitaAgronomica receitaAgronomica)
        {
            _receitaAgronomica = receitaAgronomica;
            _receitaAgronomicaID = receitaAgronomica.ReceitaAgronomicaID;
            return this;
        }

        internal ProfissionalSistemaMovimentoRABuilder ComQuantidade(int quantidade)
        {
            _quantidade = quantidade;
            return this;
        }

        internal ProfissionalSistemaMovimentoRABuilder ComQuantidadeAtual(int quantidadeAtual)
        {
            _quantidadeAtual = quantidadeAtual;
            return this;
        }

        internal ProfissionalSistemaMovimentoRABuilder ComDescricao(string descricao)
        {
            _descricao = descricao;
            return this;
        }

        internal ProfissionalSistemaMovimentoRABuilder SendoDeExpiracaoDeSaldoArt()
        {
            _expiracaoSaldoArt = true;
            return this;
        }

        internal ProfissionalSistemaMovimentoRABuilder ComDataCadastro(DateTime dataCadastro)
        {
            _dataCadastro = dataCadastro;
            return this;
        }

        internal ProfissionalSistemaMovimentoRABuilder ComUsuarioCadastroID(int usuarioCadastroID)
        {
            _usuarioCadastroID = usuarioCadastroID;
            return this;
        }

        internal ProfissionalSistemaMovimentoRA Criar()
        {
            return new ProfissionalSistemaMovimentoRA
            {
                ArtID = _artID,
                Art = _art,
                Quantidade = _quantidade,
                DataCadastro = _dataCadastro,
                UsuarioCadastroID = _usuarioCadastroID,
                QuantidadeAtual = _quantidadeAtual,
                Descricao = _descricao,
                ProfissionalSistema = _profissionalSistema,
                ProfissionalSistemaID = _profissionalSistemaID,
                ProfissionalSistemaMovimentoRAID = _profissionalSistemaMovimentoRAID,
                ReceitaAgronomica = _receitaAgronomica,
                ReceitaAgronomicaID = _receitaAgronomicaID,
                ExpiracaoSaldoArt = _expiracaoSaldoArt
            };
        }
    }
}