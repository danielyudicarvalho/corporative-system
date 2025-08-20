namespace Domain.Logic.Services.Reuniao.Incumbencia
{
    using System;
    using Domain.Logic.Entities.Autenticacao;
    using Entities.Reuniao.Votacao;
    public partial class IncumbenciaReuniaoService
    {
        public Reuniao GerarAta(Guid codigo, UsuarioLogado usuarioLogado)
        {
            var reuniao = ObterPorCodigo(codigo);

            if (!reuniao.EhValido) return reuniao;

            reuniao.GerarAta(usuarioLogado.UsuarioID);

            if (!reuniao.EhValido) return reuniao;

            if (repository.Atualizar(reuniao))
                reuniao.AdicionarMensagemDeSucesso("Ata da reunião gerado com sucesso!");
            else
                reuniao.AdicionarQuebraDeRegra("Não foi possível gerar a Ata da reunião!");


            return reuniao;
        }
    }
}
