namespace Domain.Logic.Services.RecuperacaoCredito
{
    using System.Collections.Generic;
    using System.Linq;
    using Entities.Autenticacao;
    using System;
    public partial class RecuperacaoCreditoService
    {
        public void InserirAnuidadeProfissionalEmpresaAposQuitacao(Action<int, int> atualizacao, Action<string> fimAtualizacao, UsuarioLogado usuarioLogado)
        {
            var retornoInsereAnuidade = new RetornoInsereAnuidade
            {
                RecuperacoesCreditos = _repository.ObterRecuperacoesDeAnuidadeProfissionalEmpresaQuitesParaInserirNaTabelaAnuidade().ToList()
            };

            foreach (var recuperacaoCredito in retornoInsereAnuidade.RecuperacoesCreditos)
            {
                recuperacaoCredito.InserirAnuidadeAposQuitacao(usuarioLogado.UsuarioID);
                if (recuperacaoCredito.EhValido)
                {
                    recuperacaoCredito.EhValido = _repository.Atualizar(recuperacaoCredito);
                    if (recuperacaoCredito.EhValido) retornoInsereAnuidade.AtualizarContador();
                }

                retornoInsereAnuidade.Processados++;
                atualizacao(retornoInsereAnuidade.RecuperacoesCreditos.Count, retornoInsereAnuidade.Processados);
            }

            retornoInsereAnuidade.EscreverMensagemRetorno();

            fimAtualizacao(retornoInsereAnuidade.MensagemRetorno);
        }
    }

    public struct RetornoInsereAnuidade
    {
        internal int Processados { get; set; }
        internal int QtdAtivada { get; set; }
        internal string MensagemRetorno { get; set; }
        internal List<Entities.RecuperacaoCredito.RecuperacaoCredito> RecuperacoesCreditos { get; set; }

        internal void AtualizarContador()
        {
            QtdAtivada++;
        }
        internal void EscreverMensagemRetorno()
        {
            MensagemRetorno = string.Empty;
            if (QtdAtivada == 0)
            {
                MensagemRetorno = "Nenhuma anuidade foi inserida!";
                return;
            }

            MensagemRetorno = $"{QtdAtivada} {(QtdAtivada > 1 ? "Recuperações de Créditos" : "Recuperação de Crédito")} {(QtdAtivada > 1 ? "tiveram" : "teve")} anuidade inserida!";
        }
    }
}