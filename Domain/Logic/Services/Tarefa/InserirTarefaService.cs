namespace Domain.Logic.Services.Tarefa
{
    using Commons.Util;
    using ConstantTypes;
    using ConstantTypes.Administracao;
    using Entities.Administracao;
    using Entities.Autenticacao;
    using Entities.Tarefa;
    using System.Linq;
    using System.Transactions;
    using static System.DateTime;

    public partial class TarefaService
    {
        public Tarefa Inserir(Tarefa tarefa, string nomeBanco, UsuarioLogado usuarioLogado)
        {
            tarefa.Servico = servicoRepository.ObterPorID(tarefa.ServicoID);
            tarefa.ValidarServico();
            if (!tarefa.EhValido) return tarefa;

            GerarApontamentoParaOsAutorizadores(tarefa, usuarioLogado, tarefa.Servico);
            if (!tarefa.EhValido) return tarefa;

            var apontamentoTarefa = new Apontamento
            {
                SituacaoValorAcaoID = tarefa.Apontamentos.Any() ? ESituacaoAcaoApontamento.AGUARDANDO_APROVAÇÃO : ESituacaoAcaoApontamento.PENDENTE,
                SituacaoValorApontamentoID = tarefa.Apontamentos.Any() ? ESituacao.AGUARDANDO_RESPOSTA : ESituacao.PENDENTE,
                AreaID = tarefa.AreaDestinoID,
                DataCadastro = Now,
                UsuarioCadastroID = usuarioLogado.UsuarioID
            };

            tarefa.AdicionarApontamento(apontamentoTarefa);
            if (!tarefa.EhValido) return tarefa;

            tarefa.ConfigurarDataCadastroSituacaoUsuario(usuarioLogado.UsuarioID);
            CalcularPrazoDeAtendimento(tarefa, tarefa.Servico);
            if (!tarefa.EstadoValido()) return tarefa;

            using (var transacao = new TransactionScope())
            {
                tarefa.EhValido = _repository.Inserir(tarefa);

                if (tarefa.EhValido)
                {
                    tarefa.UltimoApontamentoID = tarefa.Apontamentos.First(x => x.SituacaoValorApontamentoID == ESituacao.PENDENTE).ApontamentoID;
                    tarefa.EhValido = _repository.Atualizar(tarefa);
                }

                if (tarefa.EhValido && tarefa.PossuiAnexo)
                {
                    tarefa.Anexos.ForEach(x => x.PreencherCamposNomeChavePrimariaTabela(typeof(Tarefa).FullName, tarefa.TarefaID));
                    var anexo = anexoService.Inserir(tarefa.Anexos, nomeBanco, usuarioLogado);
                    if (!anexo.EhValido) tarefa.AdicionarQuebrasDeRegra(anexo.ObterMensagens());
                }

                if (tarefa.EhValido)
                {
                    tarefa.AdicionarMensagemDeSucesso("Tarefa cadastrado com sucesso!");
                    transacao.Complete();
                }
                else
                {
                    tarefa.AdicionarQuebraDeRegra("Não foi possível cadastrar a tarefa!");
                    transacao.Dispose();
                }
            }

            return tarefa;
        }

        private void GerarApontamentoParaOsAutorizadores(Tarefa tarefa, UsuarioLogado usuarioLogado, Servico servico)
        {
            foreach (var aprovador in servico.AprovadoresAtivos.OrderBy(x => x.Ordem))
            {
                GeraApontamentoPorAreaECargo(tarefa, aprovador.AreaID, aprovador.CargoID, usuarioLogado);

                if (!tarefa.EhValido) break;
            }
        }
        private void GeraApontamentoPorAreaECargo(Tarefa tarefa, int areaID, int cargoID, UsuarioLogado usuarioLogado)
        {
            var usuarios = usuarioRepository.ObterUsuariosLotadosNaAreaOuNaAreaPaiPorCargoID(areaID, cargoID);

            if (!usuarios.Any())
            {
                tarefa.AdicionarQuebraDeRegra($"A area de destino não pode receber esta tarefa no momento. {((ECargo)cargoID).Descricao()} não configurado no sistema.");
                return;
            }

            var apontamento = new Apontamento
            {
                SituacaoValorAcaoID = ESituacaoAcaoApontamento.AGUARDANDO_APROVAÇÃO,
                SituacaoValorApontamentoID = tarefa.Apontamentos.Any() ? ESituacao.AGUARDANDO_RESPOSTA : ESituacao.PENDENTE,
                AreaID = areaID,
                DataCadastro = Now,
                UsuarioCadastroID = usuarioLogado.UsuarioID,
                Usuario = usuarios.First(),
                UsuarioID = usuarios.First().UsuarioID
            };

            tarefa.AdicionarApontamento(apontamento);
        }
        private void CalcularPrazoDeAtendimento(Tarefa tarefa, Servico servico)
        {
            if (tarefa.AreaOrigemID == EArea.OUVIDORIA.ToInt32() && servico.Descricao.EhIgual("Atendimento a Ouvidoria"))
                tarefa.DataPrevisaoAtendimento = tarefa.DataCadastro.AddDays(servico.HoraPrevistaAtendimento / tarefa.ObterQuantidadeHorasExpediente());
            else
                tarefa.DataPrevisaoAtendimento = Funcoes.CalculaPrazo(tarefa.DataCadastro, servico.HoraPrevistaAtendimento, tarefa.InicioDoExpediente, tarefa.FimDoExpediente, feriadoRepository.ObterTodasDatasSemExpedienteRestantesDoAnoAtual());
        }
    }
}