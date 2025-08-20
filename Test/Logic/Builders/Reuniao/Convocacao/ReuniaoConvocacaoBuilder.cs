namespace Test.Logic.Builders.Reuniao.Convocacao
{
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Entities.Reuniao.Convocacao;
    using Domain.Logic.Entities.Reuniao.Pauta;
    using System;
    using System.Collections.Generic;

    internal class ReuniaoConvocacaoBuilder
    {
        private int _reuniaoConvocacaoID;
        private int _reuniaoPautaID;
        private int? _reuniaoConvocacaoSubstituidaID;
        private string _texto;
        private DateTime? _dataEnvio;
        private int? _usuarioEnvioID;
        private ESituacaoReuniaoConvocacao _situacaoValorID;
        private ReuniaoPauta _pauta;
        private ReuniaoConvocacao _convocacaoSubstituida;
        private Usuario _usuarioEnvio;
        private readonly List<ReuniaoConvocado> _convocados = new List<ReuniaoConvocado>();

        internal static ReuniaoConvocacaoBuilder CriarUmaNovaConvocacao()
        {
            return new ReuniaoConvocacaoBuilder();
        }

        internal ReuniaoConvocacaoBuilder ComReuniaoConvocacaoID(int reuniaoConvocacaoID)
        {
            _reuniaoConvocacaoID = reuniaoConvocacaoID;
            return this;
        }

        internal ReuniaoConvocacaoBuilder ComReuniaoPautaID(int reuniaoPautaID)
        {
            _reuniaoPautaID = reuniaoPautaID;
            return this;
        }

        internal ReuniaoConvocacaoBuilder ComReuniaoConvocacaoSubstituidaID(int reuniaoConvocacaoSubstituidaID)
        {
            _reuniaoConvocacaoSubstituidaID = reuniaoConvocacaoSubstituidaID;
            return this;
        }

        internal ReuniaoConvocacaoBuilder ComTexto(string texto)
        {
            _texto = texto;
            return this;
        }

        internal ReuniaoConvocacaoBuilder ComDataEnvio(DateTime dataEnvio)
        {
            _dataEnvio = dataEnvio;
            return this;
        }

        internal ReuniaoConvocacaoBuilder ComUsuarioEnvioID(int usuarioEnvioID)
        {
            _usuarioEnvioID = usuarioEnvioID;
            return this;
        }

        internal ReuniaoConvocacaoBuilder ComSituacao(ESituacaoReuniaoConvocacao situacaoValorID)
        {
            _situacaoValorID = situacaoValorID;
            return this;
        }

        internal ReuniaoConvocacaoBuilder ComPauta(ReuniaoPauta pauta)
        {
            _pauta = pauta;
            _reuniaoPautaID = pauta.ReuniaoPautaID;
            return this;
        }

        internal ReuniaoConvocacaoBuilder ComConvocacaoSubstituida(ReuniaoConvocacao convocacaoSubstituida)
        {
            _convocacaoSubstituida = convocacaoSubstituida;
            _reuniaoConvocacaoSubstituidaID = convocacaoSubstituida.ReuniaoConvocacaoID;
            return this;
        }

        internal ReuniaoConvocacaoBuilder ComUsuarioEnvio(Usuario usuarioEnvio)
        {
            _usuarioEnvio = usuarioEnvio;
            _usuarioEnvioID = usuarioEnvio.UsuarioID;
            return this;
        }

        internal ReuniaoConvocacaoBuilder AdicionarConvocado(ReuniaoConvocado convocado)
        {
            _convocados.Add(convocado);
            return this;
        }

        internal ReuniaoConvocacao Criar()
        {
            return new ReuniaoConvocacao
            {
                ConvocacaoSubstituida = _convocacaoSubstituida,
                Convocados = _convocados,
                DataEnvio = _dataEnvio,
                Pauta = _pauta,
                ReuniaoConvocacaoID = _reuniaoConvocacaoID,
                ReuniaoConvocacaoSubstituidaID = _reuniaoConvocacaoSubstituidaID,
                ReuniaoPautaID = _reuniaoPautaID,
                SituacaoValorID = _situacaoValorID,
                Texto = _texto,
                UsuarioEnvio = _usuarioEnvio,
                UsuarioEnvioID = _usuarioEnvioID
            };
        }
    }
}