namespace Test.Logic.Builders.Receituario.Credenciamento
{
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Entities.Cadastro.PF.Profissional;
    using Domain.Logic.Entities.Receituario.Credenciamento;
    using System;

    internal class ReceitaAgroCredenciamentoProfissionalBuilder
    {
        private int _receitaAgroCredenciamentoProfissionalID;
        private int _receitaAgroCredenciamentoID;
        private int _profissionalSistemaID;
        private ESituacaoReceitaAgroCredenciamentoProfissional _situacaoValorID;
        private DateTime? _dataAtivacaoRejeicao;
        private int? _usuarioCancelamentoID;
        private DateTime? _dataCancelamento;
        private int _usuarioCadastroID;
        private DateTime _dataCadastro;
        private ReceitaAgroCredenciamento _receitaAgroCredenciamento;
        private ProfissionalSistema _profissionalSistema;
        private Usuario _usuarioCancelamento;

        internal static ReceitaAgroCredenciamentoProfissionalBuilder CriarUmaNovaReceitaAgroCredenciamentoProfissional()
        {
            return new ReceitaAgroCredenciamentoProfissionalBuilder();
        }

        internal ReceitaAgroCredenciamentoProfissionalBuilder ComReceitaAgroCredenciamentoProfissionalID(int receitaAgroCredenciamentoProfissionalID)
        {
            _receitaAgroCredenciamentoProfissionalID = receitaAgroCredenciamentoProfissionalID;
            return this;
        }

        internal ReceitaAgroCredenciamentoProfissionalBuilder ComReceitaAgroCredenciamentoID(int receitaAgroCredenciamentoID)
        {
            _receitaAgroCredenciamentoID = receitaAgroCredenciamentoID;
            return this;
        }

        internal ReceitaAgroCredenciamentoProfissionalBuilder ComReceitaAgroCredenciamento(ReceitaAgroCredenciamento receitaAgroCredenciamento)
        {
            _receitaAgroCredenciamento = receitaAgroCredenciamento;
            _receitaAgroCredenciamentoID = receitaAgroCredenciamento.ReceitaAgroCredenciamentoID;
            return this;
        }

        internal ReceitaAgroCredenciamentoProfissionalBuilder ComProfissionalSistemaID(int profissionalSistemaID)
        {
            _profissionalSistemaID = profissionalSistemaID;
            return this;
        }

        internal ReceitaAgroCredenciamentoProfissionalBuilder ComProfissionalSistema(ProfissionalSistema profissionalSistema)
        {
            _profissionalSistema = profissionalSistema;
            _profissionalSistemaID = profissionalSistema.PessoaID;
            return this;
        }

        internal ReceitaAgroCredenciamentoProfissionalBuilder ComSituacao(ESituacaoReceitaAgroCredenciamentoProfissional situacaoValorID)
        {
            _situacaoValorID = situacaoValorID;
            return this;
        }

        internal ReceitaAgroCredenciamentoProfissionalBuilder ComDataAtivacao(DateTime dataAtivacao)
        {
            _dataAtivacaoRejeicao = dataAtivacao;
            return this;
        }

        internal ReceitaAgroCredenciamentoProfissionalBuilder ComDataRejeicao(DateTime dataRejeicao)
        {
            _dataAtivacaoRejeicao = dataRejeicao;
            return this;
        }

        internal ReceitaAgroCredenciamentoProfissionalBuilder ComDataCadastro(DateTime dataCadastro)
        {
            _dataCadastro = dataCadastro;
            return this;
        }

        internal ReceitaAgroCredenciamentoProfissionalBuilder ComUsuarioCancelamentoID(int usuarioCancelamentoID)
        {
            _usuarioCancelamentoID = usuarioCancelamentoID;
            return this;
        }

        internal ReceitaAgroCredenciamentoProfissionalBuilder ComDataCancelamento(DateTime dataCancelamento)
        {
            _dataCancelamento = dataCancelamento;
            return this;
        }

        internal ReceitaAgroCredenciamentoProfissionalBuilder ComUsuarioCadastroID(int usuarioCadastroID)
        {
            _usuarioCadastroID = usuarioCadastroID;
            return this;
        }

        internal ReceitaAgroCredenciamentoProfissionalBuilder ComUsuarioCancelamento(Usuario usuarioCancelamento)
        {
            _usuarioCancelamento = usuarioCancelamento;
            return this;
        }

        internal ReceitaAgroCredenciamentoProfissional Criar()
        {
            return new ReceitaAgroCredenciamentoProfissional
            {
                ReceitaAgroCredenciamento = _receitaAgroCredenciamento,
                DataAtivacaoRejeicao = _dataAtivacaoRejeicao,
                DataCancelamento = _dataCancelamento,
                ProfissionalSistema = _profissionalSistema,
                ProfissionalSistemaID = _profissionalSistemaID,
                ReceitaAgroCredenciamentoID = _receitaAgroCredenciamentoID,
                ReceitaAgroCredenciamentoProfissionalID = _receitaAgroCredenciamentoProfissionalID,
                SituacaoValorID = _situacaoValorID,
                UsuarioCancelamento = _usuarioCancelamento,
                UsuarioCancelamentoID = _usuarioCancelamentoID,
                UsuarioCadastroID =  _usuarioCadastroID,
                DataCadastro = _dataCadastro
            };
        }
    }
}