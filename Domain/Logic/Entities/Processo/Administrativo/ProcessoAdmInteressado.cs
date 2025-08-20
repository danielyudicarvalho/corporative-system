namespace Domain.Logic.Entities.Processo.Administrativo
{
    using Architecture;
    using Autenticacao;
    using Cadastro;
    using Cadastro.PF.Profissional;
    using Cadastro.PJ.Empresa;
    using Commons.Util;
    using ConstantTypes;
    using ConstantTypes.Cadastro;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using static System.DateTime;

    public class ProcessoAdmInteressado : BaseEntity
    {
        public ProcessoAdmInteressado() { }

        public ProcessoAdmInteressado(Pessoa pessoa)
        {
            CpfCnpj = pessoa.CpfCnpj;
            Nome = pessoa.Nome;
            Email = pessoa.Email;
            PessoaID = pessoa.PessoaID;
        }

        public int ProcessoAdmInteressadoID { get; set; }
        public int ProcessoAdministrativoID { get; set; }
        public string CpfCnpj { get; set; }
        public string Nome { get; set; }
        public string Email { get; set; }
        public int? PessoaID { get; set; }
        public ESituacao SituacaoValorID { get; set; }
        public int UsuarioCadastroID { get; set; }
        public DateTime DataCadastro { get; set; }
        public int? UsuarioAtualizacaoID { get; set; }
        public DateTime? DataAtualizacao { get; set; }

        public virtual Pessoa Pessoa { get; set; }
        public virtual ProcessoAdministrativo ProcessoAdministrativo { get; set; }
        public virtual Usuario UsuarioCadastro { get; set; }
        public virtual Usuario UsuarioAtualizacao { get; set; }

        public ETipoPessoa TipoPessoa => CpfCnpj.ValidarCPF() ? ETipoPessoa.FÍSICA : ETipoPessoa.JURÍDICA;
        public bool EhEmpresaSistema => Pessoa is EmpresaSistema;
        public bool EhProfissionalSistema => Pessoa is ProfissionalSistema;

        public override bool EstadoValido()
        {
            CpfCnpj = CpfCnpj.RemoveMascara();
            if (string.IsNullOrWhiteSpace(CpfCnpj))
                AdicionarQuebraDeRegra("O CPF/CNPJ não foi informado!");
            else if (!CpfCnpj.ValidaCpfCnpj())
                AdicionarQuebraDeRegra($"O CPF/CNPJ {CpfCnpj.FormatarCPF()} está inválido!");

            if (string.IsNullOrWhiteSpace(Nome))
                AdicionarQuebraDeRegra("O Nome não foi informado!");

            if (!string.IsNullOrWhiteSpace(Email) && !Email.ValidaEmail())
                AdicionarQuebraDeRegra($"O E-mail {Email} está inválido!");

            return EhValido;
        }

        public void ValidarInteressadosParaInsercao(List<ProcessoAdmInteressado> interessados)
        {
            if (!interessados.Any()) return;

            foreach (var interessado in interessados)
            {
                interessado.EstadoValido();
                AdicionarMensagens(interessado.ObterMensagens());

                if (EhValido) EhValido = interessado.EhValido;
            }
        }

        public void VerificaSePossuiInteressadosAtivosDuplicados(List<ProcessoAdmInteressado> interessados)
        {
            if (!interessados.Any()) return;

            foreach (var interessado in interessados)
            {
                if (interessados.Count(i => i.CpfCnpj == interessado.CpfCnpj && (i.SituacaoValorID == ESituacao.ATIVO || i.SituacaoValorID == 0)) > 1)
                {
                    AdicionarQuebraDeRegra($"O interessado {interessado.CpfCnpj.FormatarCPF()} - {interessado.Nome} foi adicionado mais de uma vez!");
                    break;
                }
            }
        }

        public void InformarPessoa(Pessoa pessoa)
        {
            if(PessoaID.HasValue || CpfCnpj != pessoa.CpfCnpj) return;

            PessoaID = pessoa.PessoaID;
            Pessoa = pessoa;
        }

        public void Excluir(int usuarioID)
        {
            SituacaoValorID = ESituacao.EXCLUÍDO;
            UsuarioAtualizacaoID = usuarioID;
            DataAtualizacao = Now;
        }

        public void ConfigurarCamposInsercao(int usuarioID)
        {
            DataCadastro = Now;
            UsuarioCadastroID = usuarioID;
            SituacaoValorID = ESituacao.ATIVO;
        }

        public bool ValidarInteressadoEhPessoaEPossuiEnderecoCorrespondencia()
        {
            VerificaSeInteressadoEstaCadastradoNoEcrea();

            if (Pessoa != null && !Pessoa.PossuiEnderecoCorrespondenciaAtivo())
                AdicionarQuebraDeRegra($"O interessado {Nome} não possui possui endereço de correspondência!");

            return EhValido;
        }

        internal void VerificaSeInteressadoEstaCadastradoNoEcrea()
        {
            if (PessoaID.HasValue || Pessoa != null) return;

            AdicionarQuebraDeRegra($"O interessado {Nome} não possui cadastro no sistema e-Crea!");

        }

        public override string ToString()
        {
            return CpfCnpj.FormatarIeCpfCnpj() + " - " + Nome;
        }
    }
}