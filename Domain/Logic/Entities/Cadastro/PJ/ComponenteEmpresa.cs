namespace Domain.Logic.Entities.Cadastro.PJ
{
    using Architecture;
    using Autenticacao;
    using Commons.Util;
    using ConstantTypes;
    using ConstantTypes.Cadastro;
    using Empresa;
    using PF.Profissional;
    using System;
    using System.Linq;
    using static System.DateTime;

    public class ComponenteEmpresa : BaseEntity
    {
        public int ComponenteEmpresaID { get; set; }
        public int PessoaID { get; set; }
        public int? ProfissionalSistemaID { get; set; }
        public int? EmpresaSistemaID { get; set; }
        public string Nome { get; set; }
        public string CpfCnpj { get; set; }
        public EQualificacaoPJ? QualificacaoPJID { get; set; }
        public string Formacao { get; set; }
        public int? GrauInstrucaoValorID { get; set; }
        public long QuantidadeCotas { get; set; }
        public int? ComponenteSubstituidoID { get; set; }
        public ESituacaoComponenteEmpresa SituacaoValorID { get; set; }
        public int UsuarioCadastroID { get; set; }
        public DateTime DataCadastro { get; set; }
        public int? UsuarioAtualizacaoID { get; set; }
        public DateTime? DataAtualizacao { get; set; }

        public virtual PessoaJuridica PessoaJuridica { get; set; }
        public virtual ProfissionalSistema ProfissionalSistema { get; set; }
        public virtual EmpresaSistema EmpresaSistema { get; set; }
        public virtual ComponenteEmpresa ComponenteSubstituido { get; set; }
        public virtual Usuario UsuarioCadastro { get; set; }
        public virtual Usuario UsuarioAtualizacao { get; set; }

        public string NomeComponente => PessoaJuridica.TipoEmpresaValorID == ETipoEmpresa.Consórcio ? (EmpresaSistema != null ? EmpresaSistema.Nome : Nome) : ProfissionalSistema == null ? Nome : ProfissionalSistema.Nome;
        public string CpfCnpjComponente => PessoaJuridica.TipoEmpresaValorID == ETipoEmpresa.Consórcio ? (EmpresaSistema != null ? EmpresaSistema.CpfCnpj : CpfCnpj) : ProfissionalSistema == null ? CpfCnpj : ProfissionalSistema.CpfCnpj;

        public override bool EstadoValido()
        {
            if (PessoaJuridica == null)
                AdicionarQuebraDeRegra("Obrigatório informar a Empresa!");
            else
            {
                if (PessoaJuridica.ComponentesAtivos.Any(x => ComponenteEmpresaID == 0 && (CpfCnpj != null && x.CpfCnpj == CpfCnpj || ProfissionalSistemaID.HasValue && x.ProfissionalSistemaID == ProfissionalSistemaID || EmpresaSistemaID.HasValue && x.EmpresaSistemaID == EmpresaSistemaID)))
                {
                    AdicionarQuebraDeRegra("Este componente já foi adicionado!");
                    return false;
                }

                if (PessoaJuridica.TipoEmpresaValorID != ETipoEmpresa.Consórcio)
                {
                    if (!ProfissionalSistemaID.HasValue && string.IsNullOrEmpty(CpfCnpj))
                    {
                        AdicionarQuebraDeRegra($"Informe um Profissional habilitado ou um CPF/CNPJ quando o Tipo da Empresa for {((ETipoEmpresa)PessoaJuridica.TipoEmpresaValorID).Descricao()}!");
                        return false;
                    }

                    if (!string.IsNullOrEmpty(CpfCnpj))
                    {
                        if (string.IsNullOrEmpty(Nome))
                            AdicionarQuebraDeRegra("Informe o Nome!");

                        if (string.IsNullOrEmpty(CpfCnpj))
                            AdicionarQuebraDeRegra("Informe um CPF/CNPJ!");

                        if (!CpfCnpj.ValidaCpfCnpj())
                            AdicionarQuebraDeRegra("Informe um CPF/CNPJ válido!");

                        if (CpfCnpj.ValidarCPF())
                        {
                            if (!GrauInstrucaoValorID.HasValue || GrauInstrucaoValorID <= 0)
                                AdicionarQuebraDeRegra("Informe o Grau de Instrução!");

                            if (string.IsNullOrEmpty(Formacao))
                                AdicionarQuebraDeRegra("Informe a Formação!");
                        }
                    }
                    else if (PessoaJuridica.ComponentesAtivos.Any(x => x.CpfCnpj == ProfissionalSistema.CpfCnpj && ComponenteEmpresaID == 0))
                        AdicionarQuebraDeRegra($"Já existe um componente cadastrado com esse CPF/CNPJ! {ProfissionalSistema.CpfCnpj.FormatarCPF()}");

                    if (!QualificacaoPJID.HasValue && (ProfissionalSistemaID.HasValue || CpfCnpj.ValidarCPF()))
                        AdicionarQuebraDeRegra("Informe o Cargo!");
                }
                else
                {
                    if (!EmpresaSistemaID.HasValue && string.IsNullOrEmpty(CpfCnpj))
                    {
                        AdicionarQuebraDeRegra($"Infore uma Empresa habilitada ou um CNPJ quando o Tipo da Empresa for {((ETipoEmpresa)PessoaJuridica.TipoEmpresaValorID).Descricao()}!");
                        return false;
                    }

                    if (!string.IsNullOrEmpty(CpfCnpj))
                    {
                        if (string.IsNullOrEmpty(Nome))
                            AdicionarQuebraDeRegra("Obrigatório informar o Nome!");

                        if (!CpfCnpj.ValidarCnpj())
                            AdicionarQuebraDeRegra("O CNPJ não está válido!");

                        if (EmpresaSistema != null)
                        {
                            Nome = null;
                            CpfCnpj = null;
                            EmpresaSistemaID = EmpresaSistema.PessoaID;
                        }
                    }
                    else
                    {
                        if (!EmpresaSistemaID.HasValue)
                            AdicionarQuebraDeRegra("Informe a Empresa!");
                        else if (EmpresaSistema == null)
                            AdicionarQuebraDeRegra("O componente deve ser uma Empresa do Sistema!");
                        else if (PessoaJuridica.ComponentesAtivos.Any(x => x.CpfCnpj == EmpresaSistema.CpfCnpj && ComponenteEmpresaID == 0))
                            AdicionarQuebraDeRegra($"Já existe um Componente cadastrado com esse CNPJ! {EmpresaSistema.CpfCnpj.FormatarCPF()}");
                    }
                }
            }

            if (QuantidadeCotas <= 0)
                AdicionarQuebraDeRegra("Informe a Quantidade de Cotas!");

            if (SituacaoValorID <= 0)
                AdicionarQuebraDeRegra("Obrigatório informar a Situação!");

            if (UsuarioCadastroID <= 0)
                AdicionarQuebraDeRegra("Obrigatório informar o Usuário de Cadastro!");

            if (DataCadastro == MinValue)
                AdicionarQuebraDeRegra("Obrigatório informar a Data de Cadastro!");

            return EhValido;
        }

        public void Cancelar(int usuarioID)
        {
            VerificaSeEstaComSituacao(ESituacaoComponenteEmpresa.ATIVO);
            if (!EhValido) return;

            AtualizarSituacao(ESituacaoComponenteEmpresa.CANCELADO, usuarioID);
        }

        public void ConfigurarCamposInsercao(int usuarioID)
        {
            SituacaoValorID = ESituacaoComponenteEmpresa.ATIVO;
            DataCadastro = Now;
            UsuarioCadastroID = usuarioID;
        }

        public void Substituir(int usuarioID)
        {
            VerificaSeEstaComSituacao(ESituacaoComponenteEmpresa.ATIVO);
            if (!EhValido) return;

            AtualizarSituacao(ESituacaoComponenteEmpresa.SUBSTITUÍDO, usuarioID);
        }

        public ComponenteEmpresa Clone()
        {
            return new ComponenteEmpresa
            {
                CpfCnpj = CpfCnpj,
                EmpresaSistema = EmpresaSistema,
                EmpresaSistemaID = EmpresaSistemaID,
                Formacao = Formacao,
                GrauInstrucaoValorID = GrauInstrucaoValorID,
                Nome = Nome,
                ProfissionalSistema = ProfissionalSistema,
                ProfissionalSistemaID = ProfissionalSistemaID,
                QualificacaoPJID = QualificacaoPJID,
                QuantidadeCotas = QuantidadeCotas
            };
        }

        private void VerificaSeEstaComSituacao(ESituacaoComponenteEmpresa situacaoValorID)
        {
            if (SituacaoValorID == situacaoValorID) return;

            AdicionarQuebraDeRegra($"O componente não está {situacaoValorID.Descricao()}!");
        }
        private void AtualizarSituacao(ESituacaoComponenteEmpresa situacaoValorID, int usuarioID)
        {
            SituacaoValorID = situacaoValorID;
            DataAtualizacao = Now;
            UsuarioAtualizacaoID = usuarioID;
        }
    }
}