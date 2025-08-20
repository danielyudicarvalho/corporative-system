namespace Domain.Logic.Entities.Atendimento
{
    using Architecture;
    using Autenticacao;
    using Cadastro;
    using Cadastro.PF;
    using Cadastro.PF.Profissional;
    using ConstantTypes;
    using System;
    using System.Collections.Generic;
    using static System.DateTime;

    public class SolicitacaoItemRegistro : BaseEntity
    {
        public SolicitacaoItemRegistro() { }

        public SolicitacaoItemRegistro(ProfissionalTitulo profissionalTitulo, int usuarioID)
        {
            TituloProfissionalID = profissionalTitulo.TituloProfissionalID;
            InstituicaoCampusID = profissionalTitulo.InstituicaoCurso?.InstituicaoCampusID;
            CursoID = profissionalTitulo.InstituicaoCurso?.CursoID;
            DataColacaoConclusao = profissionalTitulo.DataColacaoConclusaoCurso;
            Atribuicao = profissionalTitulo.Atribuicao;
            Restricao = profissionalTitulo.Restricao;
            DataFim = profissionalTitulo.DataFim;
            DataCadastro = Now;
            UsuarioCadastroID = usuarioID;
            SituacaoValorID = ESituacao.ATIVO;
        }

        public int SolicitacaoItemRegistroID { get; set; }
        public int SolicitacaoID { get; set; }
        public int TituloProfissionalID { get; set; }
        public ESituacao SituacaoValorID { get; set; }
        public DateTime DataColacaoConclusao { get; set; }
        public int? InstituicaoCampusID { get; set; }
        public string DescricaoInstituicao { get; set; }
        public int? CursoID { get; set; }
        public string DescricaoCurso { get; set; }
        public string Restricao { get; set; }
        public string Atribuicao { get; set; }
        public DateTime? DataFim { get; set; }
        public bool ComPermissaoGeorreferenciamento { get; set; }

        public int UsuarioCadastroID { get; set; }
        public DateTime DataCadastro { get; set; }
        public int? UsuarioAtualizacaoID { get; set; }
        public DateTime? DataAtualizacao { get; set; }

        public virtual Usuario UsuarioCadastro { get; set; }
        public virtual Usuario UsuarioAtualizacao { get; set; }
        public virtual Solicitacao Solicitacao { get; set; }
        public virtual TituloProfissional TituloProfissional { get; set; }
        public virtual Curso Curso { get; set; }
        public virtual InstituicaoCampus InstituicaoCampus { get; set; }

        public virtual ICollection<SolicitacaoItem> ItensAnexo { get; set; } = new List<SolicitacaoItem>();

        public override bool EstadoValido()
        {
            if (string.IsNullOrWhiteSpace(DescricaoInstituicao) && !InstituicaoCampusID.HasValue)
                AdicionarQuebraDeRegra("Informe a Instituição de Ensino!");

            if (string.IsNullOrWhiteSpace(DescricaoCurso) && !CursoID.HasValue)
                AdicionarQuebraDeRegra("Informe o Curso!");

            if (TituloProfissionalID == 0)
                AdicionarQuebraDeRegra("Informe o Título!");

            if (DataColacaoConclusao == MinValue)
                AdicionarQuebraDeRegra("Informe a Data da Colação/Conclusão!");
            else
            {
                if (DataColacaoConclusao > Today)
                    AdicionarQuebraDeRegra("A Data da Colação/Conclusão não pode ser superior a data atual!");

                if (DataColacaoConclusao.Year < 1900)
                    AdicionarQuebraDeRegra("Ano da Data da Colação/Conclusão inválido!");
            }

            return EhValido;
        }

        public bool VerificaSeOTituloProfissionalEstaAtivo()
        {
            if (TituloProfissional.SituacaoValorID != ESituacao.ATIVO)
                AdicionarQuebraDeRegra($"O {TituloProfissional.ObterDescricaoTitulo((Solicitacao.Pessoa as PessoaFisica)?.TipoSexoID)} não está Ativo no sistema!");

            return EhValido;
        }
    }
}