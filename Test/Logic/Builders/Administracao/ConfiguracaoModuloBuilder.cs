namespace Test.Logic.Builders.Administracao
{
    using System.Collections.Generic;
    using Domain.Logic.Entities.Diaria;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.Administracao;
    using Domain.Logic.Entities.Administracao;
    using Domain.Logic.Entities.Autenticacao;
    using System;

    internal class ConfiguracaoModuloBuilder
    {
        private int _configuracaoModuloID;
        private int _moduloID;
        private ETipoConfiguracaoModulo _tipoValorID;
        private decimal? _decimal;
        private DateTime? _data;
        private string _texto;
        private int? _inteiro;
        private bool? _logico;
        private ESituacaoConfiguracaoModulo _situacaoValorID;
        private Modulo _modulo;

        private IList<DiariaMotivo> motivosDiaria = new List<DiariaMotivo>();

        internal static ConfiguracaoModuloBuilder CriarUmaNovaConfiguracaoModulo()
        {
            return new ConfiguracaoModuloBuilder();
        }

        internal ConfiguracaoModuloBuilder ComConfiguracaoModuloID(int configuracaoModuloID)
        {
            _configuracaoModuloID = configuracaoModuloID;
            return this;
        }

        internal ConfiguracaoModuloBuilder ComModuloID(int moduloID)
        {
            _moduloID = moduloID;
            return this;
        }

        internal ConfiguracaoModuloBuilder ComModulo(Modulo modulo)
        {
            _modulo = modulo;
            _moduloID = modulo.ModuloID;
            return this;
        }

        internal ConfiguracaoModuloBuilder ComTipo(ETipoConfiguracaoModulo tipoValorID)
        {
            _tipoValorID = tipoValorID;
            return this;
        }

        internal ConfiguracaoModuloBuilder ComDecimal(decimal decimall)
        {
            _decimal = decimall;
            return this;
        }

        internal ConfiguracaoModuloBuilder ComData(DateTime data)
        {
            _data = data;
            return this;
        }

        internal ConfiguracaoModuloBuilder ComTexto(string texto)
        {
            _texto = texto;
            return this;
        }

        internal ConfiguracaoModuloBuilder ComInteiro(int inteiro)
        {
            _inteiro = inteiro;
            return this;
        }

        internal ConfiguracaoModuloBuilder SendoLogico()
        {
            _logico = true;
            return this;
        }

        internal ConfiguracaoModuloBuilder ComSituacao(ESituacaoConfiguracaoModulo situacaoValorID)
        {
            _situacaoValorID = situacaoValorID;
            return this;
        }

        internal ConfiguracaoModuloBuilder AdicionarMotivo(DiariaMotivo diariaMotivo)
        {
            motivosDiaria.Add(diariaMotivo);
            return this;
        }

        internal ConfiguracaoModulo Criar()
        {
            return new ConfiguracaoModulo
            {
                ConfiguracaoModuloID = _configuracaoModuloID,
                Data = _data,
                Decimal = _decimal,
                Inteiro = _inteiro,
                Logico = _logico,
                Modulo = _modulo,
                ModuloID = _moduloID,
                SituacaoValorID = _situacaoValorID,
                Texto = _texto,
                TipoValorID = _tipoValorID,
                MotivosDiaria =  motivosDiaria,
            };
        }
    }
}