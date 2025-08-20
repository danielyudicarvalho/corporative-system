namespace Test.Logic.Builders.Diaria
{
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.Diaria;
    using Domain.Logic.Entities.Cadastro;
    using Domain.Logic.Entities.Diaria.EspeciePagamento;
    using System;
    using System.Collections.Generic;

    internal class DiariaEspeciePagamentoBuilder
    {
        private int _diariaEspeciePagamentoID;
        private EEspeciePagamento _especieValorID;
        private ETipoBeneficiario? _tipoBeneficiarioValorID;
        private decimal _valor;
        private decimal? _valorLimite;
        private int _exercicio;
        private DateTime? _dataValidade;
        private ESituacaoDiariaEspeciePagamento _situacaoValorID;
        private int _usuarioCadastroID;
        private DateTime _dataCadastro;
        private int? _usuarioAtualizacaoID;
        private DateTime? _dataAtualizacao;
        private readonly IList<UnidadeFederativa> _ufs = new List<UnidadeFederativa>();

        internal static DiariaEspeciePagamentoBuilder CriarUmaNovaEspeciePagamento()
        {
            return  new DiariaEspeciePagamentoBuilder();
        }

        internal DiariaEspeciePagamentoBuilder ComDiariaEspeciePagamentoID(int diariaEspeciePagamentoID)
        {
            _diariaEspeciePagamentoID = diariaEspeciePagamentoID;
            return this;
        }

        internal DiariaEspeciePagamentoBuilder ComEspecie(EEspeciePagamento especieValorID)
        {
            _especieValorID = especieValorID;
            return this;
        }

        internal DiariaEspeciePagamentoBuilder ComTipoBeneficiario(ETipoBeneficiario tipoBeneficiarioValorID)
        {
            _tipoBeneficiarioValorID = tipoBeneficiarioValorID;
            return this;
        }

        internal DiariaEspeciePagamentoBuilder ComValor(decimal valor)
        {
            _valor = valor;
            return this;
        }

        internal DiariaEspeciePagamentoBuilder ComValorLimite(decimal valorLimite)
        {
            _valorLimite = valorLimite;
            return this;
        }

        internal DiariaEspeciePagamentoBuilder ComExercicio(int exercicio)
        {
            _exercicio = exercicio;
            return this;
        }

        internal DiariaEspeciePagamentoBuilder ComDataValidade(DateTime dataValidade)
        {
            _dataValidade = dataValidade;
            return this;
        }

        internal DiariaEspeciePagamentoBuilder ComSituacao(ESituacaoDiariaEspeciePagamento situacaoValorID)
        {
            _situacaoValorID = situacaoValorID;
            return this;
        }

        internal DiariaEspeciePagamentoBuilder ComUsuarioCadastroID(int usuarioCadastroID)
        {
            _usuarioCadastroID = usuarioCadastroID;
            return this;
        }

        internal DiariaEspeciePagamentoBuilder ComDataCadastro(DateTime dataCadastro)
        {
            _dataCadastro = dataCadastro;
            return this;
        }

        internal DiariaEspeciePagamentoBuilder ComUsuarioAtualizacaoID(int usuarioAtualizacaoID)
        {
            _usuarioAtualizacaoID = usuarioAtualizacaoID;
            return this;
        }

        internal DiariaEspeciePagamentoBuilder ComDataAtualizacao(DateTime dataAtualizacao)
        {
            _dataAtualizacao = dataAtualizacao;
            return this;
        }

        internal DiariaEspeciePagamentoBuilder AdicionarUF(UnidadeFederativa uf)
        {
            _ufs.Add(uf);
            return this;
        }

        internal DiariaEspeciePagamento Criar()
        {
            return new DiariaEspeciePagamento
            {
                DiariaEspeciePagamentoID = _diariaEspeciePagamentoID,
                EspecieValorID = _especieValorID,
                TipoBeneficiarioValorID = _tipoBeneficiarioValorID,
                Valor = _valor,
                ValorLimite = _valorLimite,
                Exercicio = _exercicio,
                DataValidade = _dataValidade,
                SituacaoValorID = _situacaoValorID,
                UsuarioCadastroID = _usuarioCadastroID,
                DataCadastro = _dataCadastro,
                UsuarioAtualizacaoID = _usuarioAtualizacaoID,
                DataAtualizacao = _dataAtualizacao,
                UFs = _ufs
            };
        }
    }
}