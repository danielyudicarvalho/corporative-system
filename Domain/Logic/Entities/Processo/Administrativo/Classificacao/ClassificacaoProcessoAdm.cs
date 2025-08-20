using System;
using Domain.Architecture;
using Domain.Logic.ConstantTypes;
using Domain.Logic.Entities.Administracao;
using Domain.Logic.Entities.Autenticacao;

namespace Domain.Logic.Entities.Processo.Administrativo.Classificacao
{
    public class ClassificacaoProcessoAdm : BaseEntity
    {
        public ClassificacaoProcessoAdm() {}

        public ClassificacaoProcessoAdm(ClassificacaoProcessoAdm classificacao, int usarioID)
        {
            Descricao = classificacao?.Descricao?.Trim();
            ServicoID = classificacao?.ServicoID ?? 0;
            UsuarioCadastroID = usarioID;
            SituacaoValorID = ESituacaoClassificacaoProcessoAdm.ATIVO;
            DataCadastro = DateTime.Now;
        }

        public int ClassificacaoProcessoAdmID { get; set; }
        public int ServicoID { get; set; }
        public string Descricao { get; set; }
        public ESituacaoClassificacaoProcessoAdm SituacaoValorID { get; set; }
        public int UsuarioCadastroID { get; set; }
        public DateTime DataCadastro { get; set; }
        public int? UsuarioAtualizacaoID { get; set; }
        public DateTime? DataAtualizacao { get; set; }

        public virtual Servico Servico { get; set; }
        public virtual Usuario UsuarioCadastro { get; set; }
        public virtual Usuario UsuarioAtualizacao { get; set; }

        public void Editar(string descricao, int usarioID)
        {
            if (!EstadoValido()) return;

            Descricao = descricao;
            UsuarioAtualizacaoID = usarioID;
            DataAtualizacao = DateTime.Now;
        }
        public void Cancelar(int usarioID)
        {
            if (!EstadoValido()) return;

            SituacaoValorID = ESituacaoClassificacaoProcessoAdm.CANCELADO;
            UsuarioAtualizacaoID = usarioID;
            DataAtualizacao = DateTime.Now;
        }
        public bool EstaAtivo()
        {
            return SituacaoValorID == ESituacaoClassificacaoProcessoAdm.ATIVO;
        }
        public override bool EstadoValido()
        {
            if (ServicoID <= 0)
                AdicionarQuebraDeRegra("Informe o Serviço!");
            if (string.IsNullOrEmpty(Descricao))
                AdicionarQuebraDeRegra("Informe a descrição da classificação!");
            if (SituacaoValorID <= 0)
                AdicionarQuebraDeRegra("Situação não informada!");
            if (UsuarioCadastroID <= 0)
                AdicionarQuebraDeRegra("Usuário de cadastro não informado!");
            if (DataCadastro == DateTime.MinValue)
                AdicionarQuebraDeRegra("Data de cadastro não informada!");

            return EhValido;
        }
    }
}
