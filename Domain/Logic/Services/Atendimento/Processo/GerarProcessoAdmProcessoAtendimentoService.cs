namespace Domain.Logic.Services.Atendimento.Processo
{
    using System.Linq;
    using Domain.Logic.ConstantTypes.Cadastro.Arquivo;
    using Entities.DepartamentoAssessoriaTecnica;
    using Domain.Logic.Entities.Processo.Administrativo.Documento;
    using System.Collections.Generic;
    using System.Transactions;
    using Domain.Logic.ConstantTypes.Administracao;
    using Commons.Util;
    using Domain.Logic.ConstantTypes.Processo.Administrativo;
    using Domain.Logic.Entities.Processo.Administrativo;
    using Entities.Atendimento;
    using Entities.Autenticacao;
    public partial class ProcessoAtendimentoService
    {

        public Processo GerarProcessoAdm(int processoID, UsuarioLogado usuarioLogado) 
        {
            return GerarProcessoAdministrativo(processoID,null,usuarioLogado);
        }

        public Processo GerarProcessoAdm(int processoID, int areaAtualID, UsuarioLogado usuarioLogado)
        {
            return GerarProcessoAdministrativo(processoID, areaAtualID, usuarioLogado);
        }
        private Processo GerarProcessoAdministrativo(int processoID,int? areaAtualID,  UsuarioLogado usuarioLogado)
        {
            var processo = ObterPorID(processoID);
            if (!processo.EhValido) return processo;

            processo.VerificaSePodeGerarProcessoAdm();

            if (!processo.EhValido) return processo;

            using (var scope = new TransactionScope())
            {
                var processoAdm = processoAdmService.Novo(ConfigurarProcessoAdministrativo(processo,areaAtualID, usuarioLogado), processo.Solicitacao.Protocolo, usuarioLogado);

                if (!processoAdm.EhValido)
                {
                    processoAdm.LimparMensagem(ETipoMensagem.SUCESSO);
                    processo.AdicionarQuebrasDeRegra(processoAdm.ObterMensagens());
                    return processo;
                }

                processo.ProcessoAdministrativoID = processoAdm.ProcessoAdministrativoID;

                SalvarAnexoNoProcessoAdm(processo,usuarioLogado);

                if (!processo.EhValido)
                {
                    processo.LimparMensagem(ETipoMensagem.SUCESSO);
                    return processo;
                }

                processo.AtribuirDataAtualizacaoUsuarioAtualizacao(usuarioLogado.UsuarioID);

                if (repository.Atualizar(processo))
                {
                    processo.AdicionarMensagemDeSucesso($"Processo {processoAdm.NumeroProtocoloFormatado} gerado com sucesso!");
                    scope.Complete();
                }
                else
                {
                    processo.AdicionarQuebraDeRegra("Não foi possível gerar o processo administrativo!");
                }
            }

            return processo;
        }


        private void SalvarAnexoNoProcessoAdm(Processo processo, UsuarioLogado usuarioLogado)
        {
            var documento = documentoService.ObterAtivoAutomaticoPorServicoIDTipoDocumento(processo.Solicitacao.ServicoID, ETipoDocumentoAutomatico.Processo_Administrativo);
            if (!documento.EhValido)
            {
                processo.AdicionarQuebrasDeRegra(documento.ObterMensagens());
                return;
            }

            foreach (var solicitacaoItem in processo.Solicitacao.ItensConferencia.OrderBy(x => x.DataCadastro))
            {
                var sumario = sumarioAnexoRepository.ObterAtivoPorChaveENomeTabela(solicitacaoItem.SolicitacaoItemID, typeof(SolicitacaoItem).FullName);

                if (sumario == null)
                {
                    processo.AdicionarQuebraDeRegra($"Não foi possível obter o anexo {solicitacaoItem.TipoAnexoValorID.Descricao()}!");
                    return;
                }

                var documentoProcesso = documentoProcessoAdmService.AnexarDocumentoExistente(new ProcessoAdmDocumento(processo.ProcessoAdministrativoID ?? 0, solicitacaoItem.TipoAnexoValorID.Descricao(), documento.DocumentoID, sumario.SumarioAnexoID), usuarioLogado);
                if (documentoProcesso.EhValido) continue;


                processo.AdicionarQuebrasDeRegra(documentoProcesso.ObterMensagens());
                return;

            }

            foreach (var anexoProcesso in processo.Anexos)
            {

                var sumario = sumarioAnexoRepository.ObterAtivoPorChaveENomeTabela(anexoProcesso.AnexoProcessoID, typeof(AnexoProcesso).FullName);

                if (sumario == null)
                {
                    processo.AdicionarQuebraDeRegra($"Não foi possível obter o anexo {anexoProcesso.Descricao}!");
                    return;
                }

                var documentoProcesso = documentoProcessoAdmService.AnexarDocumentoExistente(new ProcessoAdmDocumento(processo.ProcessoAdministrativoID ?? 0, anexoProcesso.Descricao, documento.DocumentoID, sumario.SumarioAnexoID), usuarioLogado);
                if (documentoProcesso.EhValido) continue;

                processo.AdicionarQuebrasDeRegra(documentoProcesso.ObterMensagens());
                return;
            }

            foreach (var historico in processo.ObterDiligenciasParaMergePdf())
            {
                var sumarios = sumarioAnexoRepository.ObterAtivosPorChaveENomeTabela(historico.DiligenciaRelatoID ?? 0, typeof(DiligenciaRelato).FullName);
                if (!sumarios.Any()) continue;

                foreach (var sumario in sumarios)
                {

                    var titulo = $"{historico.SituacaoValorID.Descricao()} - {historico.DiligenciaRelato?.AreaDiligencia?.Area?.Descricao} - {historico.DescricaoArea()}";

                    var documentoProcesso = documentoProcessoAdmService.AnexarDocumentoExistente(new ProcessoAdmDocumento(processo.ProcessoAdministrativoID ?? 0,titulo, documento.DocumentoID, sumario.SumarioAnexoID), usuarioLogado);
                    if (documentoProcesso.EhValido) continue;

                    processo.AdicionarQuebrasDeRegra(documentoProcesso.ObterMensagens());
                    return;
                }
            }
        }
        private ProcessoAdministrativo ConfigurarProcessoAdministrativo(Processo processoAtendimnento, int? areaAtualID, UsuarioLogado usuarioLogado)
        {
            return new ProcessoAdministrativo
            {
                NivelAcessoValorID = ENivelAcessoProcessoAdministrativo.Público________Interno,
                Assunto = $"Solicitação de {processoAtendimnento.Solicitacao.Servico.Descricao}",
                AreaAtualID = areaAtualID.HasValue ? areaAtualID.Value :  usuarioLogado.PertenceAhArea(processoAtendimnento.Solicitacao.Servico.AreaID) ? processoAtendimnento.Solicitacao.Servico.AreaID : EArea.DEPARTAMENTO__ASSESSORIA_TÉCNICA.ToInt32(),
                AreaInteressadaID = processoAtendimnento.Solicitacao.Servico.AreaID,
                AreaOrigemID = areaAtualID.HasValue ? areaAtualID.Value :  usuarioLogado.PertenceAhArea(processoAtendimnento.Solicitacao.Servico.AreaID) ? processoAtendimnento.Solicitacao.Servico.AreaID : EArea.DEPARTAMENTO__ASSESSORIA_TÉCNICA.ToInt32(),
                NaturezaProcessoAdministrativo = ENaturezaProcessoAdministrativo.Digital,
                ServicoID = processoAtendimnento.Solicitacao.ServicoID,
                UsuarioRecebimentoAtualID = usuarioLogado.UsuarioID,
                Interessados = new List<ProcessoAdmInteressado>
                {
                    new ProcessoAdmInteressado(processoAtendimnento.Solicitacao.Pessoa)
                }
            };

        }
    }
}
