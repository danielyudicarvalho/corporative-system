using System;
using Commons.Util;
using Domain.Architecture;
using Domain.Logic.ConstantTypes;
using Domain.Logic.Entities.Autenticacao;

namespace Domain.Logic.Entities.GestaoPessoal
{
    public class FolhaPagamento : BaseEntity
    {
        public int FolhaPagamentoID { get; set; }
        public int Codigo { get; set; }
        public ESituacaoFolhaPagamento SituacaoValorID { get; set; }
        public DateTime DataCadastro { get; set; }
        public int UsuarioCadastroID { get; set; }
        public DateTime? DataAtualizacao { get; set; }
        public int? UsuarioAtualizacaoID { get; set; }
        public DateTime? DataAtivacao { get; set; }
        public int? UsuarioAtivacaoID { get; set; }

        public virtual Usuario UsuarioCadastro { get; set; }
        public virtual Usuario UsuarioAtualizacao { get; set; }
        public virtual Usuario UsuarioAtivacao { get; set; }



        public override bool EstadoValido()
        {
            if(Codigo <= 0)
                AdicionarQuebraDeRegra("Informe o Código!");

            return EhValido;
        }

        public void Atualizar(FolhaPagamento folhaPagamento, int usuarioID)
        {
            ValidarAtualizacao();
            if(!EhValido) return;

            Codigo = folhaPagamento.Codigo;
            DataAtualizacao = DateTime.Now;
            UsuarioAtualizacaoID = usuarioID;

            EstadoValido();
        }

        public void Ativar(int usuarioID)
        {
            ValidarAtivacao();
            if(!EhValido) return;

            SituacaoValorID = ESituacaoFolhaPagamento.ATIVO;
            DataAtivacao = DateTime.Now;
            UsuarioAtivacaoID = usuarioID;
        }
        public void Cancelar(int usuarioID)
        {
            ValidarCancelamento();
            if(!EhValido) return;

            SituacaoValorID = ESituacaoFolhaPagamento.CANCELADO;
            DataAtualizacao = DateTime.Now;
            UsuarioAtualizacaoID = usuarioID;
        }

        public void ConfigurarCadastro(int usuarioID)
        {
            SituacaoValorID = ESituacaoFolhaPagamento.PENDENTE;
            DataCadastro = DateTime.Now;
            UsuarioCadastroID = usuarioID;
        }

        public bool PermiteAtivacao()
        {
            return SituacaoValorID == ESituacaoFolhaPagamento.PENDENTE;
        }

        public bool PermiteCancelamento()
        {
            return SituacaoValorID != ESituacaoFolhaPagamento.CANCELADO;
        }

        public bool PermiteEdicao()
        {
            return SituacaoValorID == ESituacaoFolhaPagamento.PENDENTE;
        }

        private void ValidarAtivacao()
        {
            if(!PermiteAtivacao())
                AdicionarQuebraDeRegra($"Não é permitido ativar uma folha de pagamento com a situação {SituacaoValorID.Descricao()}!");
        }
        private void ValidarCancelamento()
        {
            if (!PermiteCancelamento())
                AdicionarQuebraDeRegra($"Não é permitido cancelar uma folha de pagamento com a situação {SituacaoValorID.Descricao()}!");

            if(UsuarioCadastroID == UsuarioSistemaID)
                AdicionarQuebraDeRegra("Não é permitido cancelar uma folha de pagamento que foi gerada através de carga!");

        }

        private void ValidarAtualizacao()
        {
            if (!PermiteEdicao())
                AdicionarQuebraDeRegra($"Não é permitido editar uma folha de pagamento com a situação {SituacaoValorID.Descricao()}!");

        }
    }
}
