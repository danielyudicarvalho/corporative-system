namespace Domain.Logic.Entities.Cadastro.Estrutura
{
    using System;
    using System.Linq;
    using Commons.Util;
    using System.Collections.Generic;
    using Architecture;
    using ConstantTypes;
    using Administracao;
    using Autenticacao;
    using static System.DateTime;
    public class EstruturaBasicaPessoa : BaseEntity
    {
        public EstruturaBasicaPessoa() { }

        public EstruturaBasicaPessoa(string numeroDecisao,PessoaArea pessoaArea, int usuarioID,int? estruturaBasicaPessoaEfetivaID)
        {
            NumeroDecisao = numeroDecisao;
            PessoaArea = pessoaArea;
            SituacaoValorID = ESituacaoEstruturaBasicaPessoa.ATIVO;
            EstruturaBasicaPessoaEfetivaID = estruturaBasicaPessoaEfetivaID;
            UsuarioCadastroID = usuarioID;
            DataCadastro = Now;
        }

        public int EstruturaBasicaPessoaID { get; set; }
        public int EstruturaBasicaID { get; set; }
        public int PessoaAreaID { get; set; }
        public ESituacaoEstruturaBasicaPessoa SituacaoValorID { get; set; }
        public int? EstruturaBasicaPessoaEfetivaID { get; set; }
        public string NumeroDecisao { get; set; }
        public int UsuarioCadastroID { get; set; }
        public DateTime DataCadastro { get; set; }
        public int? UsuarioAtualizacaoID { get; set; }
        public DateTime? DataAtualizacao { get; set; }
        public virtual EstruturaBasica EstruturaBasica { get; set; }
        public virtual PessoaArea PessoaArea { get; set; }
        public virtual EstruturaBasicaPessoa Efetivo { get; set; }
        public virtual Usuario UsuarioCadastro { get; set; }
        public virtual Usuario UsuarioAtualizacao { get; set; }

        public virtual ICollection<EstruturaBasicaPessoa> Suplentes { get; set; } = new List<EstruturaBasicaPessoa>();

        public IEnumerable<EstruturaBasicaPessoa> SuplentesAtivos =>
            Suplentes.Where(x => x.SituacaoValorID == ESituacaoEstruturaBasicaPessoa.ATIVO);

        public string Nome => PessoaArea?.PessoaNome;

        public bool EhEfetivo => EstruturaBasicaPessoaEfetivaID == null;

        public bool CargoPermiteInformarSuplente => PessoaArea?.CargoPermiteInformarSuplente() ?? false;


        public bool PodeInformarSuplente()
        {
            return EhEfetivo && CargoPermiteInformarSuplente && !SuplentesAtivos.Any();
        }

        public int ObterCargoIdDoSuplente()
        {
            return PessoaArea.ObterCargoIdDoSuplente();
        }

        internal void VerificaSeEstaComSituacao(ESituacaoEstruturaBasicaPessoa situacaoValorID)
        {
            if (SituacaoValorID == situacaoValorID) return;

            AdicionarQuebraDeRegra($"A estrutura básica não está {situacaoValorID.Descricao()}!");
        }

        internal void VerificaSePodeInformarSuplente()
        {
            VerificaSeEstaComSituacao(ESituacaoEstruturaBasicaPessoa.ATIVO);

            if(!EhEfetivo)
                AdicionarQuebraDeRegra($"{Nome} já é um suplente!");

            if(SuplentesAtivos.Any())
                AdicionarQuebraDeRegra($"{Nome} já possui um suplente!");

            if(!CargoPermiteInformarSuplente)
                AdicionarQuebraDeRegra($"{PessoaArea?.Cargo} não permite informar um suplente!");
            
        }

        internal void Finalizar(int usuarioID)
        {
            VerificaSeEstaComSituacao(ESituacaoEstruturaBasicaPessoa.ATIVO);
            
            if(!EhValido) return;

            PessoaArea.Finalizar(Now, usuarioID);
            if (!PessoaArea.EhValido)
            {
                AdicionarQuebrasDeRegra(PessoaArea.ObterMensagens());
                return;
            }

            foreach (var suplente in SuplentesAtivos)
            {
                suplente.Finalizar(usuarioID);

                if(suplente.EhValido) continue;

                AdicionarQuebrasDeRegra(suplente.ObterMensagens());
                return;
            }

            SituacaoValorID = ESituacaoEstruturaBasicaPessoa.FINALIZADO;
            DataAtualizacao = Now;
            UsuarioAtualizacaoID = usuarioID;
        }

        public override bool EstadoValido()
        {

            if (string.IsNullOrEmpty(NumeroDecisao))
                AdicionarQuebraDeRegra("Informe o Número da Decisão!");

            if(PessoaArea == null)
                AdicionarQuebraDeRegra("Informe a pessoa área!");

            if (SituacaoValorID <= 0)
                AdicionarQuebraDeRegra("Informe a Situação!");

            if (UsuarioCadastroID <= 0)
                AdicionarQuebraDeRegra("Informe o usuário de cadastro!");

            if (DataCadastro == MinValue)
                AdicionarQuebraDeRegra("Informe a data de cadastro!");

            return EhValido;
        }

       
    }
}
