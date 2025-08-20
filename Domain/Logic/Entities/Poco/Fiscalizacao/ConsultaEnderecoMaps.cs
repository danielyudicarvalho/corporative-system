using System;
using System.Collections.Generic;
using Commons.Util;
using Domain.Architecture;
using Domain.Logic.ConstantTypes.Administracao;
using Domain.Logic.Entities.Fiscalizacao;
using  static System.DateTime;

namespace Domain.Logic.Entities.Poco.Fiscalizacao
{
    public class ConsultaEnderecoMaps :  BaseEntity
    {
        private const int anoInicialFiscalizacao = 2017;

        private const int periodoMaximo = 365;

        public DateTime DataInicial { get; set; }
        public DateTime DataFinal { get; set; }
        public int? MunicipioID { get; set; }
        public int? TipoLocalMotivoFiscalizacaoID { get; set; }
        public EAreaInstancia? AreaID { get; set; }

        public IEnumerable<EnderecoFiscalizacao> Enderecos { get; set; }

        public override bool EstadoValido()
        {
            if (DataInicial == MinValue)
            {
                AdicionarMensagem("Informe a Data Inicial",ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                EhValido = false;
            }
            if (DataFinal == MinValue)
            {
                AdicionarMensagem("Informe a Data Final", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                EhValido = false;
            }
            if (DataInicial.Year < anoInicialFiscalizacao)
            {
                AdicionarMensagem($"A Data Inicial não pode ser antes do ano de {anoInicialFiscalizacao}!",ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                EhValido = false;
            }

            if (DataInicial > DataFinal)
            {
                AdicionarMensagem($"A Data Inicial {DataInicial.ToShortDateString()} não pode ser maior que a Data Final {DataFinal.ToShortDateString()}!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                EhValido = false;
            }

            if (DataFinal.Subtract(DataInicial).TotalDays > periodoMaximo)
            {
                AdicionarMensagem($"O período da consulta não pode ser superior a {periodoMaximo} dias!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                EhValido = false;
            }

            ValidarCaptcha();

            return EhValido;
        }
    }
}
