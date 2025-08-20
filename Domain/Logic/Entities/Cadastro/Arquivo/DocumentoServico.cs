namespace Domain.Logic.Entities.Cadastro.Arquivo
{
    using System;
    using Architecture;
    using ConstantTypes;
    using Autenticacao;
    using Administracao;
    using System.Collections.Generic;
    using System.Linq;
    using static System.DateTime;

    public class DocumentoServico : BaseEntity
    {
        public int DocumentoServicoID { get; set; }
        public int DocumentoID { get; set; }
        public int ServicoID { get; set; }
        public ESituacao SituacaoValorID { get; set; }
        public int UsuarioCadastroID { get; set; }
        public DateTime DataCadastro { get; set; }
        public int? UsuarioAtualizacaoID { get; set; }
        public DateTime? DataAtualizacao { get; set; }

        public virtual Servico Servico { get; set; }
        public virtual Documento Documento { get; set; }
        public virtual Usuario UsuarioCadastro { get; set; }
        public virtual Usuario UsuarioAtualizacao { get; set; }

        public bool PodeSerCancelado => SituacaoValorID == ESituacao.ATIVO;

        public override bool EstadoValido()
        {
            if (ServicoID == 0)
                AdicionarQuebraDeRegra("Obrigatório informar o Serviço!");

            if (UsuarioCadastroID == 0)
                AdicionarQuebraDeRegra("Obrigatório informar o Usuário de Cadastro!");

            if (DataCadastro == MinValue)
                AdicionarQuebraDeRegra("Obrigatório informar a Data de Cadastro!");

            return EhValido;
        }

        public void VerificaSePodeVincularServico(List<DocumentoServico> servicos)
        {
            if (!servicos.Any()) return;

            if (servicos.Any(s => s.ServicoID == ServicoID && s.SituacaoValorID == ESituacao.ATIVO))
                AdicionarQuebraDeRegra("O serviço já foi vinculado ao documento!");
        }

        public void VerificaSePodeDesvincularServico(List<DocumentoServico> servicos)
        {
            if (!servicos.Any())
                AdicionarQuebraDeRegra("Não há serviços vinculados ao documento!");

            if (!servicos.Any(s => s.ServicoID == ServicoID && s.PodeSerCancelado))
                AdicionarQuebraDeRegra("Não existe serviço ativo!");
        }

        public void ConfiguraCamposParaInsercao(int usuarioID)
        {
            SituacaoValorID = ESituacao.ATIVO;
            DataCadastro = Now;
            UsuarioCadastroID = usuarioID;
        }

        public void Cancelar(int usuarioID)
        {
            if (!PodeSerCancelado) return;

            SituacaoValorID = ESituacao.CANCELADO;
            DataAtualizacao = Now;
            UsuarioAtualizacaoID = usuarioID;
        }

        public void ValidarNovoServico(Documento documento)
        {
            if (documento == null)
            {
                AdicionarQuebraDeRegra("Documento não informado!");
                return;
            }

            VerificaSePodeVincularServico(documento.Servicos.ToList());
            if (!EhValido) return;

            EstadoValido();
        }
    }
}