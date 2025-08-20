namespace Domain.Logic.Entities.Cadastro.Curriculo
{
    using Architecture;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using ConstantTypes;
    using PF.Profissional;

    public class Curriculo : Auditor
    {
        public Curriculo()
        {
            UrlsCurriculo = new List<UrlCurriculo>();
            CursosCurriculo = new List<CursoCurriculo>();
            IdiomasCurriculo = new List<IdiomaCurriculo>();
            Telefones = new List<Telefone>();
            Enderecos = new List<Endereco>();
        }

        public int CurriculoID { get; set; }
        public int ProfissionalSistemaID { get; set; }
        public string ExperienciaProfissional { get; set; }
        public bool AutorizadoDivulgacao { get; set; }
        public string ApresentacaoPossiveisInteressados { get; set; }
        public DateTime DataCadastro { get; set; }
        public DateTime? DataAtualizacao { get; set; }

        public virtual ProfissionalSistema ProfissionalSistema { get; set; }

        public virtual ICollection<Telefone> Telefones { get; set; }
        public virtual ICollection<Endereco> Enderecos { get; set; }

        public virtual ICollection<UrlCurriculo> UrlsCurriculo { get; set; }
        public virtual ICollection<CursoCurriculo> CursosCurriculo { get; set; }
        public virtual ICollection<IdiomaCurriculo> IdiomasCurriculo { get; set; }

        public void VerficaSePodeSerVisualizadoPelaConsultaPublica()
        {
            if (!AutorizadoDivulgacao)
                AdicionarQuebraDeRegra("O profissional não autorizou a divulgação de suas informações!");

            if (!ProfissionalSistema.TitulosValidos.Any())
                AdicionarQuebraDeRegra("Currículo não pode ser visualizado, pois este profissional não possui títulos ativos válidos!");

            ProfissionalSistema.EstaEmDiaComAnuidade();
            ProfissionalSistema.VerificaSeEstaComSituacao(ESituacaoProfissionalSistema.ATIVO);

            if (!ProfissionalSistema.EhValido)
                AdicionarQuebraDeRegra("Currículo não está valido!");

        }

    }
}