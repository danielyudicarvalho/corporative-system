namespace Domain.Logic.Entities.Cadastro.PF.Profissional
{
    using Architecture;
    using Art;
    using Atendimento;
    using Atendimento.Certidao.PJ;
    using Autenticacao;
    using Commons.Util;
    using ConstantTypes;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using static System.DateTime;

    public class ProfissionalTitulo : BaseEntity, IEquatable<ProfissionalTitulo>
    {
        public ProfissionalTitulo() { }
        public ProfissionalTitulo(ProcessoPessoaFisica processoPessoaFisica, AreaResponsavelProcesso areaResponsavelProcesso, ETipoRegistroPessoaFisica tipoRegistro, bool possuiGeorreferenciamento, DateTime dataCadastro, int usuarioID)
        {
            DataFim = tipoRegistro == ETipoRegistroPessoaFisica.Provisório ? dataCadastro.Date.AddYears(1) : (DateTime?) null;
            TituloProfissionalID = areaResponsavelProcesso.TituloProfissionalID ?? 0;
            DataColacaoConclusaoCurso = processoPessoaFisica.TitulosAtivos.FirstOrDefault(t => t.TituloProfissionalID == areaResponsavelProcesso.TituloProfissionalID)?.DataColacaoConclusao ?? MinValue;
            InstituicaoCursoID = processoPessoaFisica.TitulosAtivos.FirstOrDefault(t => t.TituloProfissionalID == areaResponsavelProcesso.TituloProfissionalID)?.InstituicaoCursoID ?? 0;
            PossuiGeorreferenciamento = possuiGeorreferenciamento;
            ExercicioCadastro = dataCadastro.Year;
            DataCadastro = dataCadastro;
            SituacaoValorID = ESituacaoProfissionalTitulo.ATIVO;
            UsuarioCadastroID = usuarioID;
            ProcessoID = processoPessoaFisica.ProcessoID;
        }

        public ProfissionalTitulo(TituloProcessoPessoaFisica tituloProcessoPessoaFisica, int usuarioID)
        {
            TituloProfissionalID = tituloProcessoPessoaFisica.TituloProfissionalID ?? 0;
            DataColacaoConclusaoCurso = tituloProcessoPessoaFisica.DataColacaoConclusao ?? MinValue;
            Atribuicao = tituloProcessoPessoaFisica.Atribuicao;
            Restricao = tituloProcessoPessoaFisica.Restricao;
            DataFim = tituloProcessoPessoaFisica.DataFim;
            InstituicaoCursoID = tituloProcessoPessoaFisica.InstituicaoCursoID;
            ProcessoID = tituloProcessoPessoaFisica.ProcessoID;
            ExercicioCadastro = Today.Year;
            SituacaoValorID = ESituacaoProfissionalTitulo.ATIVO;
            DataCadastro = Now;
            UsuarioCadastroID = usuarioID;
        }

        public int ProfissionalTituloID { get; set; }
        public int PessoaID { get; set; }
        public int TituloProfissionalID { get; set; }
        public DateTime DataColacaoConclusaoCurso { get; set; }
        public DateTime? DataFim { get; set; }
        public ESituacaoProfissionalTitulo SituacaoValorID { get; set; }
        public int? InstituicaoCursoID { get; set; }
        public int? ProfissionalTituloPaiID { get; set; }
        public int UsuarioCadastroID { get; set; }
        public DateTime DataCadastro { get; set; }
        public int? UsuarioAtualizacaoID { get; set; }
        public DateTime? DataAtualizacao { get; set; }
        public string Atribuicao { get; set; }
        public string Restricao { get; set; }
        public bool PossuiGeorreferenciamento { get; set; }
        public int? ExercicioCadastro { get; set; }
        public int? ProcessoID { get; set; }

        public virtual Usuario UsuarioCadastro { get; set; }
        public virtual Usuario UsuarioAtualizacao { get; set; }
        public virtual ProfissionalTitulo TituloPai { get; set; }
        public virtual InstituicaoCurso InstituicaoCurso { get; set; }
        public virtual ProfissionalSistema Profissional { get; set; }
        public virtual TituloProfissional TituloProfissional { get; set; }
        public virtual Processo Processo { get; set; }

        public virtual ICollection<TituloProfissionalArt> TitulosArt { get; set; } = new List<TituloProfissionalArt>();
        public virtual ICollection<ProfissionalTitulo> TitulosFilhos { get; set; } = new List<ProfissionalTitulo>();
        public virtual ICollection<CertidaoPessoaJuridicaResponsavelTecnico> ResponsavelCertidaoPJ { get; set; } = new List<CertidaoPessoaJuridicaResponsavelTecnico>();

        public bool EhProvisorio { get; set; }

        public string DescricaoTitulo => TituloProfissional?.ObterDescricaoTitulo(Profissional?.TipoSexoID);


        public string AbeviacaoTitulo => TituloProfissional?.Abreviacao;

        public bool PossuiTituloProvisorio(ProfissionalTitulo profissionalTitulo, IEnumerable<ProfissionalTitulo> titulos)
        {
            return titulos.Any(t => t.DataFim.HasValue && t.TituloProfissionalID == profissionalTitulo.TituloProfissionalID);
        }

        public void VerificaSePossuiTituloProvisorio(ProfissionalTitulo profissionalTitulo, IEnumerable<ProfissionalTitulo> titulos)
        {
            if (!PossuiTituloProvisorio(profissionalTitulo, titulos))
            {
                EhValido = false;
                AdicionarMensagem("Não possui título provisório!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
            }
        }

        public override bool EstadoValido()
        {
            if (string.IsNullOrEmpty(Atribuicao))
                AdicionarQuebraDeRegra($"Obrigatório informar a atribuição do título {DescricaoTitulo}!");

            if (DataColacaoConclusaoCurso == MinValue)
                AdicionarQuebraDeRegra($"Obrigatório informar a data de colação ou conclusão do curso do título {DescricaoTitulo}!");

            if (TituloProfissionalID <= 0)
                AdicionarQuebraDeRegra("Obrigatório informar o título do profissional!");

            if (!InstituicaoCursoID.HasValue || InstituicaoCursoID <= 0)
                AdicionarQuebraDeRegra($"Obrigatório informar a instituição de ensino do título {DescricaoTitulo}!");

            if (SituacaoValorID <= 0)
                AdicionarQuebraDeRegra($"Obrigatório informar a situação do título {DescricaoTitulo}!");

            if (UsuarioCadastroID <= 0)
                AdicionarQuebraDeRegra($"Obrigatório informar o usuário de cadastro do título {DescricaoTitulo}!");

            if (DataCadastro == MinValue)
                AdicionarQuebraDeRegra($"Obrigatório informar a data de cadastro do título {DescricaoTitulo}!");

            return EhValido;
        }

        public void AtribuirSituacao(ESituacaoProfissionalTitulo situacaoValorID, int usuarioID)
        {
            if (SituacaoValorID == situacaoValorID) return;

            SituacaoValorID = situacaoValorID;
            DataAtualizacao = Now;
            UsuarioAtualizacaoID = usuarioID;
        }

        public ProfissionalTitulo Clonar()
        {
            return new ProfissionalTitulo
            {
                Atribuicao = Atribuicao,
                DataCadastro = DataCadastro,
                DataFim = DataFim,
                DataColacaoConclusaoCurso = DataColacaoConclusaoCurso,
                ExercicioCadastro = ExercicioCadastro,
                InstituicaoCursoID = InstituicaoCursoID,
                PessoaID = PessoaID,
                PossuiGeorreferenciamento = PossuiGeorreferenciamento,
                Restricao = Restricao,
                TituloProfissionalID = TituloProfissionalID
            };
        }

        public override bool Equals(object profissionalTitulo)
        {
            return Equals(profissionalTitulo as ProfissionalTitulo);
        }

        public bool Equals(ProfissionalTitulo profissionalTitulo)
        {
            return profissionalTitulo != null
                && PessoaID == profissionalTitulo.PessoaID
                && TituloProfissionalID == profissionalTitulo.TituloProfissionalID
                && DataColacaoConclusaoCurso == profissionalTitulo.DataColacaoConclusaoCurso
                && (DataFim ?? MinValue).Date == (profissionalTitulo.DataFim ?? MinValue).Date
                && InstituicaoCursoID == profissionalTitulo.InstituicaoCursoID
                && ProfissionalTituloPaiID == profissionalTitulo.ProfissionalTituloPaiID
                && Atribuicao == profissionalTitulo.Atribuicao
                && Restricao == profissionalTitulo.Restricao
                && PossuiGeorreferenciamento == profissionalTitulo.PossuiGeorreferenciamento
                && ExercicioCadastro == profissionalTitulo.ExercicioCadastro
                && ProcessoID == profissionalTitulo.ProcessoID;
        }
    }
}