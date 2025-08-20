namespace Domain.Logic.Entities.Atendimento.Certidao.PJ
{
    using Architecture;
    using Cadastro.PF.Profissional;
    using Cadastro.PJ.Empresa;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using static System.DateTime;

    public class CertidaoPessoaJuridicaResponsavelTecnico : BaseEntity, IEquatable<CertidaoPessoaJuridicaResponsavelTecnico>
    {
        public CertidaoPessoaJuridicaResponsavelTecnico() { }

        public CertidaoPessoaJuridicaResponsavelTecnico(QuadroTecnico tecnico)
        {
            ProfissionalPessoaID = tecnico.ProfissionalPessoaID;
            Nome = tecnico.ProfissionalSistema.Nome;
            NumeroRegistro = tecnico.ProfissionalSistema.NumeroRegistroFormatado();
            NumeroVisto = tecnico.ProfissionalSistema.NumeroVisto;
            Rnp = tecnico.ProfissionalSistema.RegistroNacionalProfissional;
            DataRegistro = tecnico.ProfissionalSistema.DataRegistro;

            ConfigurarProfissionalTitulos(tecnico);
            ConfigurarProfissionalEmOutrasEmpresa(tecnico);
        }

        public int CertidaoPessoaJuridicaResponsavelTecnicoID { get; set; }
        public int CertidaoPessoaJuridicaID { get; set; }
        public int ProfissionalPessoaID { get; set; }
        public string Nome { get; set; }
        public string NumeroRegistro { get; set; }
        public string NumeroVisto { get; set; }
        public string Rnp { get; set; }
        public DateTime? DataRegistro { get; set; }

        public virtual ProfissionalSistema Profissional { get; set; }
        public virtual CertidaoPessoaJuridica Certidao { get; set; }

        public virtual ICollection<ProfissionalTitulo> Titulos { get; set; } = new List<ProfissionalTitulo>();
        public virtual ICollection<CertidaoPessoaJuridicaResponsavelTecnicoEmOutraEmpresa> TecnicoEmOutrasEmpresa { get; set; } = new List<CertidaoPessoaJuridicaResponsavelTecnicoEmOutraEmpresa>();

        public override bool EstadoValido()
        {
            if (ProfissionalPessoaID <= 0)
                AdicionarQuebraDeRegra("Profissional do quadro técnico não foi informado!");

            if (string.IsNullOrEmpty(Nome))
                AdicionarQuebraDeRegra("Nome do Profissional do quadro técnico não foi informado!");

            if (string.IsNullOrEmpty(NumeroRegistro))
                AdicionarQuebraDeRegra("Nº Registro do Profissional do quadro técnico não foi informado!");

            if (Titulos == null || !Titulos.Any())
                AdicionarQuebraDeRegra($"Profissional {Nome} não possui título informado!");

            if (TecnicoEmOutrasEmpresa != null)
            {
                foreach (var outraEmpresa in TecnicoEmOutrasEmpresa)
                {
                    if (outraEmpresa.EstadoValido()) continue;

                    AdicionarMensagens(outraEmpresa.ObterMensagens());
                    return EhValido;
                }
            }

            return EhValido;
        }

        public override bool Equals(object certidaoPessoaJuridicaResponsavelTecnico)
        {
            return Equals(certidaoPessoaJuridicaResponsavelTecnico as CertidaoPessoaJuridicaResponsavelTecnico);
        }

        public bool Equals(CertidaoPessoaJuridicaResponsavelTecnico certidaoPessoaJuridicaResponsavelTecnico)
        {
            return certidaoPessoaJuridicaResponsavelTecnico != null
                && ProfissionalPessoaID == certidaoPessoaJuridicaResponsavelTecnico.ProfissionalPessoaID
                && Nome == certidaoPessoaJuridicaResponsavelTecnico.Nome
                && NumeroRegistro == certidaoPessoaJuridicaResponsavelTecnico.NumeroRegistro
                && NumeroVisto == certidaoPessoaJuridicaResponsavelTecnico.NumeroVisto
                && Rnp == certidaoPessoaJuridicaResponsavelTecnico.Rnp
                && (DataRegistro ?? MinValue).Date == (certidaoPessoaJuridicaResponsavelTecnico.DataRegistro ?? MinValue).Date
                && Titulos.All(certidaoPessoaJuridicaResponsavelTecnico.Titulos.Contains) && Titulos.Count == certidaoPessoaJuridicaResponsavelTecnico.Titulos.Count;
                //&& TecnicoEmOutrasEmpresa.All(certidaoPessoaJuridicaResponsavelTecnico.TecnicoEmOutrasEmpresa.Contains) && TecnicoEmOutrasEmpresa.Count == certidaoPessoaJuridicaResponsavelTecnico.TecnicoEmOutrasEmpresa.Count;
        }

        private void ConfigurarProfissionalTitulos(QuadroTecnico tecnico)
        {
            if (!tecnico.ProfissionalSistema.TitulosValidos.Any()) return;

            Titulos = tecnico.ProfissionalSistema.TitulosValidos.ToList();
        }
        private void ConfigurarProfissionalEmOutrasEmpresa(QuadroTecnico tecnico)
        {
            if (tecnico.ProfissionalSistema.EmpresasValidas.All(x => x.EmpresaPessoaID == tecnico.EmpresaPessoaID)) return;

            foreach (var quadroTecnicoOutraEmpresa in tecnico.ProfissionalSistema.EmpresasValidas.Where(x => x.EmpresaPessoaID != tecnico.EmpresaPessoaID))
            {
                if (TecnicoEmOutrasEmpresa.Any(qtop => qtop.QuadroTecnico.EmpresaPessoaID == quadroTecnicoOutraEmpresa.EmpresaPessoaID)) continue;

                TecnicoEmOutrasEmpresa.Add(new CertidaoPessoaJuridicaResponsavelTecnicoEmOutraEmpresa(quadroTecnicoOutraEmpresa));
            }
        }
    }
}