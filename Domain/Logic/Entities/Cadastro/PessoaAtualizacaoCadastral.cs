namespace Domain.Logic.Entities.Cadastro
{
    using System.Linq;
    using Autenticacao;
    using System;
    using Architecture;
    using System.Collections.Generic;
    using ConstantTypes;
    public class PessoaAtualizacaoCadastral : BaseEntity
    {
        public PessoaAtualizacaoCadastral() { }

        public PessoaAtualizacaoCadastral(Calendario.Calendario calendario,List<Endereco> enderecos, List<Telefone> telefones, int usuarioCadastroID)
        {
            CalendarioID  = calendario.CalendarioID;
            Calendario = calendario;
            Enderecos = enderecos;
            Telefones = telefones;
            DataCadastro = DateTime.Now;
            SituacaoValorID = ESituacaoAtualizacaoCadastral.ATIVO;
            UsuarioCadastroID = usuarioCadastroID;
        }

        public int PessoaAtualizacaoCadastralID { get; set; }
        public int CalendarioID { get; set; }
        public int  PessoaID { get; set; }
        public ESituacaoAtualizacaoCadastral SituacaoValorID { get; set; }
        public int UsuarioCadastroID { get; set; }
        public DateTime DataCadastro { get; set; }
        public int? UsuarioAtualizacaoID { get; set; }
        public DateTime? DataAtualizacao { get; set; }

        public virtual Pessoa Pessoa { get; set; }
        public virtual Calendario.Calendario Calendario { get; set; }
        public virtual Usuario UsuarioCadastro { get; set; }
        public virtual Usuario UsuarioAtualizacao { get; set; }

        public virtual ICollection<Telefone> Telefones { get; set; } = new List<Telefone>();
        public virtual ICollection<Endereco> Enderecos { get; set; } = new List<Endereco>();


        internal void Cancelar(int usuarioID)
        {
            if (SituacaoValorID == ESituacaoAtualizacaoCadastral.CANCELADO) return;

            SituacaoValorID = ESituacaoAtualizacaoCadastral.CANCELADO;
            DataAtualizacao = DateTime.Now;
            UsuarioAtualizacaoID = usuarioID;
        }

        public override bool EstadoValido()
        {
            if (CalendarioID <= 0 || Calendario == null)
                AdicionarQuebraDeRegra("Informe o Calendário!");
            else
            {
                Calendario.VerificaSeEhDoTipo(ETipoCalendario.Atualização_Cadastral);
                Calendario.VerificaSeEstaComASituacao(ESituacaoCalendario.ATIVO);
                Calendario.VerificaSeEstaVigente();

                if(!Calendario.EhValido)
                    AdicionarQuebrasDeRegra(Calendario.ObterMensagens());
            }

            if (SituacaoValorID <= 0)
                AdicionarQuebraDeRegra("Informe a Situação!");

            if (UsuarioCadastroID <= 0)
                AdicionarQuebraDeRegra("Informe o Usuário de Cadastro!");

            if (DataCadastro == DateTime.MinValue)
                AdicionarQuebraDeRegra("Informe a Data de Cadastro!");

            if(!Enderecos.Any())
                AdicionarQuebraDeRegra("Informe ao menos um endereço!");

            if(!Telefones.Any())
                AdicionarQuebraDeRegra("Informe ao menos um ");

            return EhValido;
        }
    }
}
