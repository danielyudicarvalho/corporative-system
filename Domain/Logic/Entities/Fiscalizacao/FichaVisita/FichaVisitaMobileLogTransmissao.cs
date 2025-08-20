namespace Domain.Logic.Entities.Fiscalizacao.FichaVisita
{
    using System;
    using Autenticacao;
    using Architecture;
    using Commons.Util;
    using static System.DateTime;

    public class FichaVisitaMobileLogTransmissao : BaseEntity
    {
        public int FichaVisitaMobileLogTransmissaoID { get; set; }
        public string IdentificacaoFichaVisita { get; set; }
        public string Dados { get; set; }
        public string Versao { get; set; }
        public DateTime Data { get; set; }
        public int UsuarioTransmissaoID { get; set; }
        public DateTime DataCadastro { get; set; }

        public virtual Usuario UsuarioTransmissao { get; set; }

        public override bool EstadoValido()
        {
            if (string.IsNullOrWhiteSpace(IdentificacaoFichaVisita))
            {
                EhValido = false;
                AdicionarMensagem("Informe a identificação da ficha de visita!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
            }

            if (string.IsNullOrWhiteSpace(Dados))
            {
                EhValido = false;
                AdicionarMensagem("Informe os dados da ficha de visita!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
            }

            if (string.IsNullOrWhiteSpace(Versao))
            {
                EhValido = false;
                AdicionarMensagem("Informe a versão do app!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
            }

            if (Data == MinValue)
            {
                EhValido = false;
                AdicionarMensagem("Informe uma data válida!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
            }

            if (UsuarioTransmissaoID <= 0)
            {
                EhValido = false;
                AdicionarMensagem("Informe o usuário de transmissão!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
            }

            return EhValido;
        }
    }
}