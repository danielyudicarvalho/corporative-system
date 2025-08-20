namespace Domain.Logic.Entities.Cadastro.PF.Profissional.SincronizacaoMobile
{
    using Commons.Util;
    using System.Collections.Generic;
    using System.Linq;

    public class ProfissionalSistemaSincronizacaoMobile
    {
        public ProfissionalSistemaSincronizacaoMobile() { }

        public ProfissionalSistemaSincronizacaoMobile(ProfissionalSistema profissionalSistema)
        {
            PessoaID = profissionalSistema.PessoaID;
            NumeroRegistro = profissionalSistema.NumeroRegistro;
            NumeroVisto = profissionalSistema.NumeroVisto;
            UFRegistro = profissionalSistema.UFRegistroID.Descricao();
            Cpf = profissionalSistema.Cpf;
            Nome = profissionalSistema.Nome;
            RegistroNacionalProfissional = profissionalSistema.RegistroNacionalProfissional;
            Titulos = profissionalSistema.TitulosValidos.Select(titulo => new ProfissionalSistemaTituloSincronizacaoMobile(titulo)).ToList();
        }

        public int PessoaID { get; set; }
        public string NumeroRegistro { get; set; }
        public string NumeroVisto { get; set; }
        public string UFRegistro { get; set; }
        public string Cpf { get; set; }
        public string Nome { get; set; }
        public string RegistroNacionalProfissional { get; set; }
        public List<ProfissionalSistemaTituloSincronizacaoMobile> Titulos { get; set; } = new List<ProfissionalSistemaTituloSincronizacaoMobile>();
    }
}