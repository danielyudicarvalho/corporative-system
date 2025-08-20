using System.Linq;

namespace Domain.Logic.Entities.Cadastro.PJ.Empresa
{
    using Architecture;
    using Art;
    using Atendimento;
    using Autenticacao;
    using ConstantTypes;
    using DepartamentoAssessoriaTecnica;
    using PF.Profissional;
    using System;
    using static System.DateTime;

    public class QuadroTecnico : BaseEntity
    {
        public QuadroTecnico() { }

        public QuadroTecnico(int profissionalID, int empresaID, DateTime dataInicio, int usuarioID, string numeroART, int artID)
        {
            ProfissionalPessoaID = profissionalID;
            EmpresaPessoaID = empresaID;
            SituacaoValorID = ESituacao.ATIVO;
            DataInicio = dataInicio;
            UsuarioCadastroID = usuarioID;
            NumeroART = numeroART;
            ArtID = artID;
            DataCadastro = Now;
        }

        public QuadroTecnico(ProfissionalSistema profissionalSistema, DateTime dataInicio, string numeroART, int? artID, int usuarioID)
        {
            ConfigurarQuadroTecnico(profissionalSistema, dataInicio, numeroART, artID, null, null, usuarioID);
        }

        public QuadroTecnico(ProfissionalSistema profissionalSistema, DateTime dataInicio, string numeroART, int? artID, ResponsavelTecnicoProcessoPessoaJuridica responsavelTecnicoProcessoPessoaJuridica, int usuarioID)
        {
            ConfigurarQuadroTecnico(profissionalSistema, dataInicio, numeroART, artID, responsavelTecnicoProcessoPessoaJuridica, null, usuarioID);
        }

        public QuadroTecnico(ProfissionalSistema profissionalSistema, DateTime dataInicio, string numeroART, int? artID, ResponsavelTecnicoProcessoPessoaJuridica responsavelTecnicoProcessoPessoaJuridica, EmpresaSistemaMovimento empresaSistemaMovimento, int usuarioID)
        {
            ConfigurarQuadroTecnico(profissionalSistema, dataInicio, numeroART, artID, responsavelTecnicoProcessoPessoaJuridica, empresaSistemaMovimento, usuarioID);
        }

        public int QuadroTecnicoID { get; set; }
        public int ProfissionalPessoaID { get; set; }
        public int EmpresaPessoaID { get; set; }
        public ESituacao SituacaoValorID { get; set; }
        public DateTime DataInicio { get; set; }
        public DateTime? DataFinal { get; set; }
        public int UsuarioCadastroID { get; set; }
        public int? UsuarioAtualizacaoID { get; set; }
        public DateTime DataCadastro { get; set; }
        public DateTime? DataAtualizacao { get; set; }
        public string NumeroART { get; set; }
        public int? ArtID { get; set; }
        public int? EmpresaSistemaMovimentoID { get; set; }
        public int? ResponsavelTecnicoProcessoPessoaJuridicaID { get; set; }
        public int? ProcessoID { get; set; }

        public virtual Art Art { get; set; }
        public virtual ProfissionalSistema ProfissionalSistema { get; set; }
        public virtual EmpresaSistema EmpresaSistema { get; set; }
        public virtual Usuario UsuarioCadastro { get; set; }
        public virtual Usuario UsuarioAtualizacao { get; set; }
        public virtual EmpresaSistemaMovimento EmpresaSistemaMovimento { get; set; }
        public virtual Processo Processo { get; set; }
        public virtual ResponsavelTecnicoProcessoPessoaJuridica ResponsavelTecnicoProcessoPessoaJuridica { get; set; }

        public bool EhSocioEireliOuComponenteConsorcio()
        {
            return ProfissionalSistema.EhSocioEireliOuComponenteConsorcio(EmpresaSistema);
        }

        public bool EhSocioEireliOuComponenteConsorcio(EmpresaSistema empresaSistema)
        {
            return ProfissionalSistema.EhSocioEireliOuComponenteConsorcio(empresaSistema);
        }

        public bool EhComponenteConsorcio()
        {
            return ProfissionalSistema.EhComponenteConsorcio(EmpresaSistema);
        }

        public bool EhComponenteConsorcio(EmpresaSistema empresaSistema)
        {
            return ProfissionalSistema.EhComponenteConsorcio(empresaSistema);
        }

        public string DescricaoTitulo => ResponsavelTecnicoProcessoPessoaJuridica?.TituloProfissional != null ? ResponsavelTecnicoProcessoPessoaJuridica.TituloProfissional.ObterDescricaoTitulo(ProfissionalSistema.TipoSexoID) : string.Empty;

        public void Inativar(int usuarioID)
        {
            Inativar(usuarioID, Now);
        }

        public void Inativar(DateTime dataFinal, int usuarioID)
        {
            Inativar(usuarioID, dataFinal);
        }

        public void InativarAtivandoART(int usuarioID)
        {
            Inativar(usuarioID, Now);
            Art?.Ativar(usuarioID);
        }

        internal void AtualizarArtSustituida()
        {
            if(Art.SituacaoValorID != ESituacaoART.SUBSTITUÍDA)return;

            var art = Art.ObterUltimaSubstitutaValida();

            if(art == null || art.Contratantes.First().CpfCnpjContratante != Art.Contratantes.First().CpfCnpjContratante) return;

            ArtID = art.ArtID;
            Art = art;
            NumeroART = art.Numero;
        }

        public override bool EstadoValido()
        {
            if (ProfissionalPessoaID <= 0 || ProfissionalSistema == null)
                AdicionarQuebraDeRegra("Obrigatório informar o Profissional do Sistema!");
            //else if (ProfissionalSistema.Pontuacao > ProfissionalSistema.PontuacaoMaximaProfissional)
            //    AdicionarQuebraDeRegra($"A nova pontuação de {ProfissionalSistema.Pontuacao} d{(ProfissionalSistema.TipoSexoID == ETipoSexo.MASCULINO ? "o" : "a")} profissional {ProfissionalSistema.Nome} excedeu a pontuação máxima de {ProfissionalSistema.PontuacaoMaximaProfissional}!");

            if (EmpresaPessoaID <= 0 || EmpresaSistema == null)
                AdicionarQuebraDeRegra("Obrigatório informar a Empresa do Sistema!");

            if (SituacaoValorID <= 0)
                AdicionarQuebraDeRegra("Obrigatório informar a Situação!");

            if (DataInicio == MinValue)
                AdicionarQuebraDeRegra("Obrigatório informar a Data de Início!");

            if (UsuarioCadastroID <= 0)
                AdicionarQuebraDeRegra("Obrigatório informar o Usuário de Cadastro!");

            if (DataCadastro == MinValue)
                AdicionarQuebraDeRegra("Obrigatório informar a Data de Cadastro!");

            if (ResponsavelTecnicoProcessoPessoaJuridicaID.HasValue && !ProcessoID.HasValue)
                AdicionarQuebraDeRegra("Obrigatório informar o Processo!");

            if (ArtID.HasValue && string.IsNullOrWhiteSpace(NumeroART))
                AdicionarQuebraDeRegra("Obrigatório informar o Número da ART!");

            return EhValido;
        }

        private void Inativar(int usuarioID, DateTime dataFinal)
        {
            if (SituacaoValorID == ESituacao.INATIVO) return;

            SituacaoValorID = ESituacao.INATIVO;
            DataFinal = dataFinal;
            Art?.Baixar(usuarioID);

            if (!EhSocioEireliOuComponenteConsorcio())
                ProfissionalSistema.Pontuacao -= EmpresaSistema.ObterPontuacao();

            UsuarioAtualizacaoID = usuarioID;
            DataAtualizacao = Now;
        }
        private void ConfigurarQuadroTecnico(ProfissionalSistema profissionalSistema, DateTime dataInicio, string numeroART, int? artID, ResponsavelTecnicoProcessoPessoaJuridica responsavelTecnicoProcessoPessoaJuridica, EmpresaSistemaMovimento empresaSistemaMovimento, int usuarioID)
        {
            ProfissionalPessoaID = profissionalSistema.PessoaID;
            ProfissionalSistema = profissionalSistema;
            DataInicio = dataInicio;
            NumeroART = numeroART;
            ArtID = artID;
            ResponsavelTecnicoProcessoPessoaJuridicaID = responsavelTecnicoProcessoPessoaJuridica?.ResponsavelTecnicoProcessoPessoaJuridicaID;
            ProcessoID = responsavelTecnicoProcessoPessoaJuridica?.ProcessoID;
            EmpresaSistemaMovimento = empresaSistemaMovimento;
            EmpresaSistemaMovimentoID = empresaSistemaMovimento?.EmpresaSistemaMovimentoID;

            SituacaoValorID = ESituacao.ATIVO;
            DataCadastro = Now;
            UsuarioCadastroID = usuarioID;
        }
    }
}