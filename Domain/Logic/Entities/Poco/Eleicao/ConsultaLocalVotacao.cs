using Commons.Util;
using Domain.Architecture;
using Domain.Logic.ConstantTypes.Cadastro;

namespace Domain.Logic.Entities.Poco.Eleicao
{
    public class ConsultaLocalVotacao : BaseEntity
    {
        public string Cpf { get; set; }

        public string Rnp { get; set; }

        public EUF UfRegistro { get; set; }

        public string NumeroRegistro { get; set; }


        public void ValidarConsultaPublica()
        {
            if (string.IsNullOrEmpty(Cpf) && string.IsNullOrEmpty(Rnp) && string.IsNullOrEmpty(NumeroRegistro) && UfRegistro == 0)
            {
                AdicionarMensagem("Para consultar o local de votação é necessário informar ao menos um filtro!", ETipoMensagem.INFORMATIVO);
                EhValido = false;
            }

            if (!string.IsNullOrEmpty(Cpf) && !Cpf.ValidarCPF())
            {
                AdicionarMensagem("CPF inválido!", ETipoMensagem.INFORMATIVO);
                EhValido = false;
            }

            if (UfRegistro == 0 && !string.IsNullOrEmpty(NumeroRegistro))
            {
                AdicionarMensagem("Informe a UF do Registro!",ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                EhValido = false;
            }

            if (UfRegistro > 0 && string.IsNullOrEmpty(NumeroRegistro))
            {
                AdicionarMensagem("Informe Número do Registro!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                EhValido = false;
            }

            ValidarCaptcha();
        }

        public override bool EstadoValido()
        {
            throw new System.NotImplementedException();
        }
    }
}
