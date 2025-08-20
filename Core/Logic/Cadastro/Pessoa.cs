using Core.Logic.ConstantTypes.Cadastro;
using Core.Logic.Fiscalizacao.FichaVisita;

namespace Core.Logic.Cadastro
{
    using Administracao;
    using Architecture;
    using ConstantTypes;
    using Fiscalizacao;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using Atendimento;
    using Financeiro;

    public class Pessoa : Auditor
    {
        public Pessoa()
        {
            Enderecoes = new List<Endereco>();
            Telefones = new List<Telefone>();
            PessoasAreas = new List<PessoaArea>();
            Solicitacoes = new List<Solicitacao>();
            TitulosFinanceiro = new List<Titulo>();
            Restricoes = new List<Restricao>();
        }

        public int PessoaID { get; set; }
        public string Nome { get; set; }
        public string CpfCnpj { get; set; }
        public string Email { get; set; }
        public ESituacao SituacaoValorID { get; set; }
        public int UsuarioCadastroID { get; set; }
        public DateTime DataCadastro { get; set; }
        public int? UsuarioAtualizacaoID { get; set; }
        public DateTime? DataAtualizacao { get; set; }

        public virtual ICollection<Solicitacao> Solicitacoes { get; set; }
        public virtual ICollection<Endereco> Enderecoes { get; set; }
        public virtual ICollection<Telefone> Telefones { get; set; }
        public virtual ICollection<Tarefa> Tarefas { get; set; }
        public virtual ICollection<PessoaArea> PessoasAreas { get; set; }
        public virtual ICollection<Titulo> TitulosFinanceiro { get; set; }
        public virtual ICollection<Restricao> Restricoes { get; set; }

        public virtual ICollection<ResponsavelFichaVisita> ResponsavelFichaVisita { get; set; }

        public IEnumerable<Endereco> EnderecosValidos => Enderecoes.Where(e => e.SituacaoValorID == ESituacao.ATIVO);
        public IQueryable<Endereco> ObterEnderecosValidosMS()
        {
            return Enderecoes.Where(x => x.SituacaoValorID == ESituacao.ATIVO && x.Municipio.UnidadeFederativaID == (int)EUF.MS).AsQueryable();
        }

        public IEnumerable<PessoaArea> PessoasAreasValidas => PessoasAreas.Where(pa => !pa.DataFinal.HasValue);
    }
}
