namespace Test.Logic.Builders.DividaAtiva
{
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.Entities.Anuidade;
    using Domain.Logic.Entities.DividaAtiva;
    using Domain.Logic.Entities.DividaAtiva.TermoConfissao;
    using System;
    using System.Collections.Generic;

    internal class DividaAtivaAnuidadeBuilder
    {
        private int _dividaAtivaAnuidadeID;
        private int _dividaAtivaID;
        private int _exercicio;
        private DateTime _dataPrescricao;
        private DateTime dataTermoInicial;
        private decimal _valorOriginal;
        private decimal _valorDevido;
        private decimal _valorCorrigido;
        private int? _anuidadeProfissionalID;
        private int? _anuidadeEmpresaID;
        private ESituacaoDividaAtivaAnuidade _situacaoValorID;
        private int _usuarioCadastroID;
        private DateTime _dataCadastro;
        private DividaAtiva _dividaAtiva;
        private AnuidadeProfissional _anuidadeProfissional;
        private AnuidadeEmpresa _anuidadeEmpresa;
        private List<DividaAtivaParcelaRescindida> _parcelas = new List<DividaAtivaParcelaRescindida>();

        internal static DividaAtivaAnuidadeBuilder CriarUmaNovaDividaAtivaAnuidade()
        {
            return new DividaAtivaAnuidadeBuilder();
        }

        internal DividaAtivaAnuidadeBuilder ComDividaAtivaAnuidadeID(int dividaAtivaAnuidadeID)
        {
            _dividaAtivaAnuidadeID = dividaAtivaAnuidadeID;
            return this;
        }

        internal DividaAtivaAnuidadeBuilder ComDividaAtivaID(int dividaAtivaID)
        {
            _dividaAtivaID = dividaAtivaID;
            return this;
        }

        internal DividaAtivaAnuidadeBuilder ComDividaAtiva(DividaAtiva dividaAtiva)
        {
            _dividaAtiva = dividaAtiva;
            _dividaAtivaID = dividaAtiva.DividaAtivaID;
            return this;
        }

        internal DividaAtivaAnuidadeBuilder ComExercicio(int exercicio)
        {
            _exercicio = exercicio;
            return this;
        }

        internal DividaAtivaAnuidadeBuilder ComDataPrescricao(DateTime dataPrescricao)
        {
            _dataPrescricao = dataPrescricao;
            return this;
        }

        internal DividaAtivaAnuidadeBuilder ComDataTermoInicial(DateTime dataTermoInicial)
        {
            this.dataTermoInicial = dataTermoInicial;
            return this;
        }

        internal DividaAtivaAnuidadeBuilder ComValorOriginal(decimal valorOriginal)
        {
            _valorOriginal = valorOriginal;
            return this;
        }

        internal DividaAtivaAnuidadeBuilder ComValorDevido(decimal valorDevido)
        {
            _valorDevido = valorDevido;
            return this;
        }

        internal DividaAtivaAnuidadeBuilder ComValorCorrigido(decimal valorCorrigido)
        {
            _valorCorrigido = valorCorrigido;
            return this;
        }

        internal DividaAtivaAnuidadeBuilder ComAnuidadeProfissionalID(int anuidadeProfissionalID)
        {
            _anuidadeProfissionalID = anuidadeProfissionalID;
            return this;
        }

        internal DividaAtivaAnuidadeBuilder ComAnuidadeProfissional(AnuidadeProfissional anuidadeProfissional)
        {
            _anuidadeProfissional = anuidadeProfissional;
            _anuidadeProfissionalID = anuidadeProfissional.AnuidadeProfissionalID;
            return this;
        }

        internal DividaAtivaAnuidadeBuilder ComAnuidadeEmpresaID(int anuidadeEmpresaID)
        {
            _anuidadeEmpresaID = anuidadeEmpresaID;
            return this;
        }

        internal DividaAtivaAnuidadeBuilder ComAnuidadeEmpresa(AnuidadeEmpresa anuidadeEmpresa)
        {
            _anuidadeEmpresa = anuidadeEmpresa;
            _anuidadeEmpresaID = anuidadeEmpresa.AnuidadeEmpresaID;
            return this;
        }

        internal DividaAtivaAnuidadeBuilder ComSituacao(ESituacaoDividaAtivaAnuidade situacaoValorID)
        {
            _situacaoValorID = situacaoValorID;
            return this;
        }

        internal DividaAtivaAnuidadeBuilder ComUsuarioCadastroID(int usuarioCadastroID)
        {
            _usuarioCadastroID = usuarioCadastroID;
            return this;
        }

        internal DividaAtivaAnuidadeBuilder ComDataCadastro(DateTime dataCadastro)
        {
            _dataCadastro = dataCadastro;
            return this;
        }

        internal DividaAtivaAnuidadeBuilder AdicionarParcela(DividaAtivaParcelaRescindida parcelaRescindida)
        {
            _parcelas.Add(parcelaRescindida);
            return this;
        }

        internal DividaAtivaAnuidade Criar()
        {
            return new DividaAtivaAnuidade
            {
                DividaAtiva = _dividaAtiva,
                DividaAtivaID = _dividaAtivaID,
                AnuidadeEmpresa = _anuidadeEmpresa,
                AnuidadeEmpresaID = _anuidadeEmpresaID,
                AnuidadeProfissional = _anuidadeProfissional,
                AnuidadeProfissionalID = _anuidadeProfissionalID,
                DataTermoInicial = dataTermoInicial,
                DataPrescricao = _dataPrescricao,
                DividaAtivaAnuidadeID = _dividaAtivaAnuidadeID,
                Exercicio = _exercicio,
                SituacaoValorID = _situacaoValorID,
                ValorOriginal = _valorOriginal,
                ValorDevido = _valorDevido,
                ValorCorrigido = _valorCorrigido,
                DataCadastro = _dataCadastro,
                UsuarioCadastroID = _usuarioCadastroID,
                Parcelas = _parcelas
            };
        }
    }
}