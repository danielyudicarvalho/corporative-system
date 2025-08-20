namespace Domain.Logic.Entities.Atendimento
{
    using Autenticacao;
    using Cadastro;
    using System;

    public class CarteiraProfissionalSistema
    {
        public int ProcessoID { get; set; }
        public DateTime DataConfeccao { get; set; }
        public int UsuarioConfeccaoID { get; set; }
        public DateTime? DataEntrega { get; set; }
        public int? UsuarioEntregaID { get; set; }
        public int? MunicipioInspetoriaID { get; set; }
        public DateTime? DataEnvioInspetoria { get; set; }
        public int? UsuarioEnvioInspetoriaID { get; set; }
        public DateTime? DataDevolucao { get; set; }
        public int? UsuarioDevolucaoID { get; set; }

        public virtual Processo Processo { get; set; }
        public virtual Municipio MunicipioInspetoria { get; set; }
        public virtual Usuario UsuarioConfeccao { get; set; }
        public virtual Usuario UsuarioEntrega { get; set; }
        public virtual Usuario UsuarioEnvioInspetoria { get; set; }
        public virtual Usuario UsuarioDevolucao { get; set; }
    }
}
