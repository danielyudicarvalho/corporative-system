namespace Core.Logic.Cadastro
{
    using Atendimento;
    using ConstantTypes;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using Financeiro;
    using ConstantTypes.Cadastro;
    using ConstantTypes.Financeiro;

    public class EmpresaSistema : PessoaJuridica
    {
        public EmpresaSistema()
        {
            ProfissionaisQuadroTecnico = new HashSet<QuadroTecnico>();
            Certidoes = new List<CertidaoPessoaJuridica>();
            EmpresaSistemaMovimentos = new List<EmpresaSistemaMovimento>();
        }

        public string NumeroRegistro { get; set; }
        public string NumeroVisto { get; set; }
        public string NumeroRegistroOrigem { get; set; }
        public EUFForaMS? UFRegistroOrigemID { get; set; }
        public int? Pontuacao { get; set; }
        public string Restricao { get; set; }
        public DateTime? DataEmissaoVisto { get; set; }
        public DateTime? DataValidadeVisto { get; set; }
        public ESituacaoEmpresaSistema SituacaoEmpresaSistemaValorID { get; set; }
        public EMotivoSituacaoEmpresaSistema? MotivoSituacaoValorID { get; set; }
        public ETipoEmpresaSistema TipoEmpresaSistemaValorID { get; set; }
        public DateTime? DataRegistro { get; set; }

        public virtual ICollection<QuadroTecnico> ProfissionaisQuadroTecnico { get; set; }
        public virtual ICollection<CertidaoPessoaJuridica> Certidoes { get; set; }
        public virtual ICollection<EmpresaSistemaMovimento> EmpresaSistemaMovimentos { get; set; }

        public bool EhEmpresaEspecial => TipoEmpresaValorID == (int)ETipoEmpresa.Empresa_Especial_no_Sistema_CREA__CONFEA || TipoEmpresaSistemaValorID == ETipoEmpresaSistema.REGISTRO_ESPECIAL;
        public IQueryable<Titulo> Anuidades => TitulosFinanceiro.Where(t => t.TipoCriterioCobrancaID == ETipoCriterioCobranca.Anuidade_PJ
            || t.TipoCriterioCobrancaID == ETipoCriterioCobranca.Anuidade_PJ________Solicitação_Registro || t.TipoCriterioCobrancaID == ETipoCriterioCobranca.Renegociação_Anuidade_PJ).AsQueryable();

        public bool TemDesconto50PorCento => (!EhMatriz && CapitalSocialInformadoNaMatriz) || (EhMatriz && UnidadeFederativaCartorioJuntaID.HasValue && UnidadeFederativaCartorioJuntaID != EUF.MS);
        public decimal CapitalSocialAnuidade => !EhMatriz && CapitalSocialInformadoNaMatriz ? Matriz.CapitalSocial ?? 0 : CapitalSocial ?? 0;
        public IEnumerable<QuadroTecnico> ProfissionaisQuadroTecnicoValidos => ProfissionaisQuadroTecnico.Where(pqt => pqt.SituacaoValorID == ESituacao.ATIVO && !pqt.DataFinal.HasValue);
    }
}
