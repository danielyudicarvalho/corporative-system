namespace Core.Logic.Atendimento.Poco
{
    using System.Collections.Generic;

    public class ConsultaCarteiraProfissionalSistema
    {
        public ConsultaCarteiraProfissionalSistema()
        {
            Situacao = new List<ETipoCarteiraProfissional>();
        }

        public string Cpf { get; set; }
        public string Nome { get; set; }
        public string NumeroProtocolo { get; set; }
        public int? InsperiaEnvioID { get; set; }
        public List<ETipoCarteiraProfissional> Situacao { get; set; }
    }

    public enum ETipoCarteiraProfissional
    {
        Não_Confeccionada = 0,
        Confecção = 1,
        Entrega = 2,
        EnvioInspetoria = 3,
        Devolução = 4
    }
}
