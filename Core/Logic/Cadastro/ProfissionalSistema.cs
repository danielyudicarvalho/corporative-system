using Core.Logic.ConstantTypes.Atendimento;
using Core.Logic.ConstantTypes.Cadastro;
using Core.Logic.ConstantTypes.Financeiro;

namespace Core.Logic.Cadastro
{
    using Atendimento;
    using ConstantTypes;
    using Receituario;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using Financeiro;
    using RenovacaoTerco;
    using Commons.Util;
    using Art;
    using static System.DateTime;

    public class ProfissionalSistema : PessoaFisica
    {
        public ProfissionalSistema()
        {
            Titulos = new HashSet<ProfissionalTitulo>();
            Empresas = new HashSet<QuadroTecnico>();
            Receitas = new HashSet<ReceitaAgronomica>();
            Certidoes = new List<CertidaoPessoaFisica>();
            Movimentos = new List<ProfissionalSistemaMovimento>();
            Renovacoes = new List<ProfissionalTituloRenovacaoTerco>();
            AnuidadesProfissional = new List<AnuidadeProfissional>();
        }

        public string NumeroRegistro { get; set; }
        public string NumeroVisto { get; set; }
        public int Pontuacao { get; set; }
        public string RegistroNacionalProfissional { get; set; }
        public EUF UFRegistroID { get; set; }
        public DateTime? DataInicioDesconto { get; set; }
        public ETipoDataDeDescontoProfissional? TipoDataDeDescontoValorID { get; set; }
        public ESituacaoProfissionalSistema SituacaoProfissionalValorID { get; set; }
        public EMotivoSituacaoProfissionalSistema? MotivoSituacaoValorID { get; set; }
        public DateTime? DataRegistro { get; set; }

        //Não mapeado utilizado na consulta
        public int? TituloProfissionalID { get; set; }
        public Anexo Anexo { get; set; }
        public ETipoProfissional? TipoProfissional { get; set; }

        public virtual ICollection<QuadroTecnico> Empresas { get; set; }
        public virtual ICollection<ProfissionalTitulo> Titulos { get; set; }
        public virtual ICollection<ReceitaAgronomica> Receitas { get; set; }
        public virtual ICollection<CertidaoPessoaFisica> Certidoes { get; set; }
        public virtual ICollection<ProfissionalSistemaMovimento> Movimentos { get; set; }
        public virtual ICollection<ProfissionalTituloRenovacaoTerco> Renovacoes { get; set; }
        public virtual ICollection<AnuidadeProfissional> AnuidadesProfissional { get; set; }

        public bool EstaEmAlgumQuadroTecnicoValidoDeEmpresaEspecial => EmpresasValidas.Any() && EmpresasValidas.Any(e => e.EmpresaSistema.EhEmpresaEspecial);
        public bool PodeAtivarPelaManutencao => SituacaoProfissionalValorID == ESituacaoProfissionalSistema.INATIVO && (UFRegistroID != EUF.MS ||
            !Solicitacoes.Any(x => x.ServicoID == (int)EServicoPF.Registro && x.SituacaoValorID != ESituacao.CANCELADO));
        public bool PodeGerarUsuario => !Usuarios.Any() && !string.IsNullOrEmpty(Email);
        public IQueryable<Titulo> Anuidades => TitulosFinanceiro.Where(t => t.TipoCriterioCobrancaID == ETipoCriterioCobranca.Anuidade_PF________Nível_Superior
            || t.TipoCriterioCobrancaID == ETipoCriterioCobranca.Primeira_Anuidade_PF________Nível_Superior
            || t.TipoCriterioCobrancaID == ETipoCriterioCobranca.Anuidade_PF________Nível_Técnico
            || t.TipoCriterioCobrancaID == ETipoCriterioCobranca.Primeira_Anuidade_PF________Nível_Técnico
            || t.TipoCriterioCobrancaID == ETipoCriterioCobranca.Renegociação_Anuidade_PF________Nível_Superior
            || t.TipoCriterioCobrancaID == ETipoCriterioCobranca.Renegociação_Anuidade_PF________Nível_Técnico).AsQueryable();

        public IQueryable<ProfissionalTitulo> TitulosValidos => Titulos.Where(t => t.SituacaoValorID == ESituacao.ATIVO && (t.DataFim == null || t.DataFim >= Today)).AsQueryable();
        public IQueryable<ProfissionalTitulo> TitulosValidosParaRenovacaoDoTerco(int exercicio) => TitulosValidos.Where(t =>
           (!t.DataFim.HasValue || t.DataFim <= new DateTime(exercicio, 12, 31))
           && t.TituloProfissional.NivelFormacaoID != ENivelFormacao.TÉCNICO_DE_NÍVEL_MÉDIO).AsQueryable();
        public bool EhProvisorio => Titulos.All(x => x.DataFim != null) && Titulos.Any(x => x.SituacaoValorID == ESituacao.ATIVO);
        public string NumeroRegistroSistemaLegado => $"{UFRegistroID.Descricao()}{NumeroRegistro}";
        public bool EmiteRA => TitulosValidos.Any(t => t.TituloProfissional.PodeEmitirRA);
        public DateTime DataColacaoMaisAntiga => TitulosValidos.Any() ? TitulosValidos.OrderBy(x => x.DataColacaoConclusaoCurso).Select(x => x.DataColacaoConclusaoCurso).First() : Today;
        public bool TemDescontoPorIdadeOuTempoDeContribuição(DateTime now) { return DataInicioDesconto.HasValue && DataInicioDesconto.Value.Date <= now.Date && DataInicioDesconto < new DateTime(now.Year, 3, 31); }
        public IEnumerable<QuadroTecnico> EmpresasValidas => Empresas.Where(e => e.SituacaoValorID == ESituacao.ATIVO && !e.DataFinal.HasValue);
        public ETipoFormacaoCriterio TipoFormacaoCriterio => EhProvisorio ? (Titulos.Any(x => x.TituloProfissional.NivelFormacaoID != ENivelFormacao.TÉCNICO_DE_NÍVEL_MÉDIO && x.SituacaoValorID == ESituacao.ATIVO)
            ? ETipoFormacaoCriterio.GRADUAÇÃO : ETipoFormacaoCriterio.TÉCNICO_DE_NÍVEL_MÉDIO) : (TitulosValidos.Any(x => x.TituloProfissional.NivelFormacaoID != ENivelFormacao.TÉCNICO_DE_NÍVEL_MÉDIO) ? ETipoFormacaoCriterio.GRADUAÇÃO : ETipoFormacaoCriterio.TÉCNICO_DE_NÍVEL_MÉDIO);
        public IEnumerable<AnuidadeProfissional> AnuidadesProfissionalRecebidas => AnuidadesProfissional.Where(ap => ap.SituacaoEnvioRecebimentoConfeaValorID == ESituacaoEnvioRecebimentoConfea.Recebida);
        public IEnumerable<AnuidadeProfissional> AnuidadesProfissionalEnviadas => AnuidadesProfissional.Where(ap => ap.SituacaoEnvioRecebimentoConfeaValorID == ESituacaoEnvioRecebimentoConfea.Enviada
            || ap.Parcelas.Any(p => p.SituacaoEnvioConfeaValorID == ESituacaoEnvioRecebimentoConfea.Enviada));
        public bool ExisteAnuidadePendenteDeTransmisssao => AnuidadesProfissional.Any(ap => ap.SituacaoEnvioRecebimentoConfeaValorID == ESituacaoEnvioRecebimentoConfea.Pendente
            || ap.Parcelas.Any(p => p.DataPagamento.HasValue && p.SituacaoEnvioConfeaValorID == ESituacaoEnvioRecebimentoConfea.Pendente));
        public bool PodeObterAnuidadeDoConfea => SituacaoProfissionalValorID == ESituacaoProfissionalSistema.ATIVO
                && RegistroNacionalProfissional != null
                && Titulos.Any(t => t.SituacaoValorID == ESituacao.ATIVO)
                && (!AnuidadesProfissional.Any() || !new[] { Now.Year, Now.Year - 1, Now.Year - 2 }.All(e => AnuidadesProfissional.Select(x => x.Ano).Contains(e)))
                && !new[] { Now.Year, Now.Year - 1, Now.Year - 2 }.All(e => TitulosFinanceiro.Any(t => new[]
                {
                    ETipoCriterioCobranca.Anuidade_PF________Nível_Técnico,
                    ETipoCriterioCobranca.Primeira_Anuidade_PF________Nível_Técnico,
                    ETipoCriterioCobranca.Renegociação_Anuidade_PF________Nível_Técnico,
                    ETipoCriterioCobranca.Anuidade_PF________Nível_Superior,
                    ETipoCriterioCobranca.Primeira_Anuidade_PF________Nível_Superior,
                    ETipoCriterioCobranca.Renegociação_Anuidade_PF________Nível_Superior
                }.Contains(t.TipoCriterioCobrancaID) && t.SituacaoValorID == ESituacaoTitulo.ATIVO
                && ((!t.Guias.Any() && t.DataVencimento.Value.Year == e)
                    || t.Guias.Any(g => g.SituacaoValorID == ESituacaoGuia.ATIVO && g.CriterioCobranca.AnoReferencia == e))));

        public string ProfissionalDescricao()
        {
            return CpfCnpj.FormatarCPF() + " - " + Nome;
        }
    }
}
