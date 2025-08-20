using Core.Logic.ConstantTypes.Cadastro;

namespace Core.Logic.Cadastro
{
    using Art;
    using Atendimento;
    using Autenticacao;
    using DepartamentoAssessoriaTecnica;
    using ConstantTypes;
    using System;
    using System.Collections.Generic;
    using System.Linq;

    public class QuadroTecnico
    {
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

        public bool EhSocioEireliOuComponenteConsorcio(IEnumerable<ENaturezaJuridica> naturezasEireli, EmpresaSistema empresaSistema = null) =>
            //Se for sócio e empresa for eireli
            ((empresaSistema ?? EmpresaSistema).Componentes.Any(c => c.ProfissionalSistemaID == ProfissionalPessoaID || c.CpfCnpj == ProfissionalSistema.CpfCnpj)
            && (empresaSistema ?? EmpresaSistema).NaturezaJuridicaID.HasValue && naturezasEireli.Contains((ENaturezaJuridica)(empresaSistema ?? EmpresaSistema).NaturezaJuridicaID.Value))
            //Se for quadro técnico de um consórcio
            || ((empresaSistema ?? EmpresaSistema).TipoEmpresaValorID == (int)ETipoEmpresa.Consórcio && (empresaSistema ?? EmpresaSistema).Componentes.Any(c =>
                ProfissionalSistema.EmpresasValidas.Any(em => em.EmpresaSistema.CpfCnpj == c.CpfCnpj || c.EmpresaSistema?.CpfCnpj == em.EmpresaSistema.CpfCnpj)));

        public string DescricaoTitulo => ResponsavelTecnicoProcessoPessoaJuridica?.TituloProfissional != null ?
            ProfissionalSistema.TipoSexoID == ETipoSexo.MASCULINO ? ResponsavelTecnicoProcessoPessoaJuridica.TituloProfissional.TituloMasculino :
            ProfissionalSistema.TipoSexoID == ETipoSexo.FEMININO ? ResponsavelTecnicoProcessoPessoaJuridica.TituloProfissional.TituloFeminino :
            ResponsavelTecnicoProcessoPessoaJuridica.TituloProfissional.Abreviacao : string.Empty;
    }
}
