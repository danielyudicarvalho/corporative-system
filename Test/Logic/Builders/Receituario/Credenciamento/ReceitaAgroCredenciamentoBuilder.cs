namespace Test.Logic.Builders.Receituario.Credenciamento
{
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Entities.Receituario.Credenciamento;
    using System;
    using System.Collections.Generic;

    internal class ReceitaAgroCredenciamentoBuilder
    {
        private int _receitaAgroCredenciamentoID;
        private int _usuarioWbsID;
        private ESituacaoReceitaAgroCredenciamento _situacaoValorID;
        private DateTime _dataCadastro;
        private int _usuarioCadastroID;
        private UsuarioWbs _usuarioWbs;
        private readonly List<ReceitaAgroCredenciamentoProfissional> _profissionais = new List<ReceitaAgroCredenciamentoProfissional>();

        internal static ReceitaAgroCredenciamentoBuilder CriarUmaNovaReceitaAgroCredenciamento()
        {
            return new ReceitaAgroCredenciamentoBuilder();
        }

        internal ReceitaAgroCredenciamentoBuilder ComReceitaAgroCredenciamentoID(int receitaAgroCredenciamentoID)
        {
            _receitaAgroCredenciamentoID = receitaAgroCredenciamentoID;
            return this;
        }

        internal ReceitaAgroCredenciamentoBuilder ComUsuarioWbsID(int usuarioWbsID)
        {
            _usuarioWbsID = usuarioWbsID;
            return this;
        }

        internal ReceitaAgroCredenciamentoBuilder ComUsuarioCadastroID(int usuariocadastroID)
        {
            _usuarioCadastroID = usuariocadastroID;
            return this;
        }

        internal ReceitaAgroCredenciamentoBuilder ComDataCadastro(DateTime dataCadastro)
        {
            _dataCadastro = dataCadastro;
            return this;
        }


        internal ReceitaAgroCredenciamentoBuilder ComUsuarioWbs(UsuarioWbs usuarioWbs)
        {
            _usuarioWbs = usuarioWbs;
            _usuarioWbsID = usuarioWbs.UsuarioWbsID;
            return this;
        }

        internal ReceitaAgroCredenciamentoBuilder ComSituacao(ESituacaoReceitaAgroCredenciamento situacaoValorID)
        {
            _situacaoValorID = situacaoValorID;
            return this;
        }

        internal ReceitaAgroCredenciamentoBuilder AdicionarProfissional(ReceitaAgroCredenciamentoProfissional agroCredenciamentoProfissional)
        {
            _profissionais.Add(agroCredenciamentoProfissional);
            return this;
        }

        internal ReceitaAgroCredenciamento Criar()
        {
            return new ReceitaAgroCredenciamento
            {
                Profissionais = _profissionais,
                ReceitaAgroCredenciamentoID = _receitaAgroCredenciamentoID,
                SituacaoValorID = _situacaoValorID,
                UsuarioWbs = _usuarioWbs,
                UsuarioWbsID = _usuarioWbsID,
                DataCadastro = _dataCadastro,
                UsuarioCadastroID = _usuarioCadastroID

            };
        }
    }
}