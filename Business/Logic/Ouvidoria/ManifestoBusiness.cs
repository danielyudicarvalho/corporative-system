namespace Business.Logic.Ouvidoria
{
    using Administracao;
    using Application.ViewModel.Cadastro.Arquivo.Anexo;
    using Application.ViewModel.Ouvidoria.Manifesto.Visualizar;
    using Architecture;
    using AutoMapper;
    using Cadastro;
    using Commons.Util;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.Administracao;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Entities.Cadastro.Arquivo;
    using Domain.Logic.Entities.Ouvidoria;
    using Repository.Logic.Modules.IOuvidoria;
    using Repository.Logic.Modules.Ouvidoria;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Transactions;
    using static System.DateTime;
    using Repository.Logic.Modules.Cadastro;

    public class ManifestoBusiness : BaseBusiness<Manifesto>
    {
        private IManifestoRepository _repository;
        private IManifestoRepository repository => _repository ?? (_repository = new ManifestoRepository());

        private ServicoBusiness _servicoBusiness;
        private ServicoBusiness servicoBusiness => _servicoBusiness ?? (_servicoBusiness = new ServicoBusiness());

        private PessoaBusiness _pessoaBusiness;
        private PessoaBusiness pessoaBusiness => _pessoaBusiness ?? (_pessoaBusiness = new PessoaBusiness());

        private PessoaAreaBusiness _pessoaAreaBusiness;
        private PessoaAreaBusiness pessoaAreaBusiness => _pessoaAreaBusiness ?? (_pessoaAreaBusiness = new PessoaAreaBusiness());

        private AnexoBusiness _anexoBusiness;
        private AnexoBusiness anexoBusiness => _anexoBusiness ?? (_anexoBusiness = new AnexoBusiness());
        public List<Anexo> Anexos { get; set; }

        public ManifestoBusiness()
        {
            Anexos = new List<Anexo>();
        }

        public IQueryable<Manifesto> ObterTodos()
        {
            return repository.ObterTodos();
        }

        public IQueryable<Manifesto> ObterTodosPorInteressado(UsuarioLogado usuarioLogado)
        {
            var pessoaID = !usuarioLogado.EhFuncionarioDoCrea ? usuarioLogado.PessoaJuridicaID ?? usuarioLogado.PessoaID : usuarioLogado.PessoaID;
            return repository.ObterTodosPorInteressado(pessoaID);
        }

        public Manifesto Obter(string numeroProtocolo)
        {
            numeroProtocolo = numeroProtocolo.RemoveMascara();
            var manifesto = repository.Obter(x => x.ProtocoloManifesto.NumeroProtocolo == numeroProtocolo);
            if (manifesto != null) return manifesto;

            AdicionarQuebraDeRegra($"Manifesto {numeroProtocolo} não encontrado!");
            return null;
        }

        public Manifesto Obter(int id)
        {
            var manifesto = repository.Obter(x => x.ManifestoID == id);
            if (manifesto != null) return manifesto;

            AdicionarQuebraDeRegra("Manifesto não encontrado!");
            return null;
        }

        public override void ConsultarPaginacao()
        {
            throw new NotImplementedException();
        }

        protected override int ContarPaginacao()
        {
            throw new NotImplementedException();
        }

        protected override void PrepararParametrosDaConsulta()
        {
            throw new NotImplementedException();
        }

        protected override bool EstadoValido()
        {
            if (Entidade == null)
            {
                AdicionarQuebraDeRegra("Informe o manifesto!");
                return EhValido;
            }

            if (!Entidade.Anonimo)
            {
                if (string.IsNullOrEmpty(Entidade.NomeManifestante))
                    AdicionarQuebraDeRegra("Informe o nome!");

                Entidade.CpfCnpj = Entidade.CpfCnpj.RemoveMascara();
                if (string.IsNullOrEmpty(Entidade.CpfCnpj))
                    AdicionarQuebraDeRegra("Informe o cpf/cnpj!");
                else if (!Entidade.CpfCnpj.ValidarCpfCnpj())
                    AdicionarQuebraDeRegra("CPF/CNPJ inválido!");

                if (string.IsNullOrEmpty(Entidade.Email))
                    AdicionarQuebraDeRegra("Informe o e-mail!");
                else if (!Entidade.Email.ValidaEmail())
                    AdicionarQuebraDeRegra("Formato de e-mail inválido!");

                if (!Entidade.TelefonesManifestante.Any())
                    AdicionarQuebraDeRegra("Informe o telefone!");
                else
                {
                    foreach (var telefone in Entidade.TelefonesManifestante)
                    {
                        var usuarioID = UsuarioLogado.UsuarioID == 0 ? UsuarioSistemaID : UsuarioLogado.UsuarioID;
                        telefone.AtribuirSituacaoUsuarioDataCadastro(usuarioID);
                        telefone.EstadoValido();
                        if (telefone.EhValido) continue;

                        AdicionarMensagens(telefone.ObterMensagens());
                        EhValido = false;
                    }
                }
            }

            if (Entidade.Anonimo && Entidade.Sigiloso)
                AdicionarQuebraDeRegra("Manifesto não pode ser anônimo e sigiloso!");

            if (Entidade.OrigemManifestoValorID == 0)
                AdicionarQuebraDeRegra("Informe a origem!");

            if (Entidade.ServicoIDAssunto == 0)
                AdicionarQuebraDeRegra("Informe o assunto!");
            else
            {
                servicoBusiness.Obter(Entidade.ServicoIDAssunto);
                if (servicoBusiness.Entidade == null)
                    AdicionarQuebraDeRegra("Assunto não encontrado!");
                else if (servicoBusiness.Entidade.AreaID != (int)EArea.OUVIDORIA)
                    AdicionarQuebraDeRegra($"Esse assunto não pertence a {EArea.OUVIDORIA.Descricao()}!");
            }

            if (string.IsNullOrEmpty(Entidade.DescricaoManifesto))
                AdicionarQuebraDeRegra("Informe a descrição!");

            return EhValido;
        }

        public void Salvar(string nomeBanco, string ip)
        {
            if (Entidade.ManifestoID == 0)
                Inserir(nomeBanco, ip);
            else
                Editar();
        }

        private void Inserir(string nomeBanco, string ip)
        {
            if (!EstadoValido()) return;

            Entidade.SituacaoValorID = ESituacaoManifesto.AGUARDANDO_TRÂMITE;
            Entidade.Ip = ip;

            if (!string.IsNullOrEmpty(Entidade.CpfCnpj))
            {
                var pessoa = pessoaBusiness.ObterPorCpfCnpj(Entidade.CpfCnpj);
                Entidade.PessoaID = pessoa?.PessoaID;
            }

            // inserir externo não grava usuario cadastro
            if (UsuarioLogado != null && UsuarioLogado.PessoaID != 0)
            {
                var fazParteDaOuvidoria = UsuarioLogado.PerfilID == (int)EPerfil.Ouvidoria && pessoaAreaBusiness.FazParteDaOuvidoria(UsuarioLogado.PessoaID);

                if (!Entidade.Anonimo || fazParteDaOuvidoria)
                    Entidade.UsuarioCadastroID = UsuarioLogado.UsuarioID;
            }


            // var feriados = new FeriadoBusiness().ObterTodasDatasRestantesDoAnoAtual();
            //Entidade.DataPrevisaoResposta = Funcoes.CalculaPrazo(Now, servicoBusiness.Entidade.HoraPrevistaAtendimento, new TimeSpan(12, 00, 00), new TimeSpan(18, 00, 00), feriados);
            // Tarefa 92703
            Entidade.DataPrevisaoResposta = ObterDataPrevisaoResposta(Entidade.ServicoIDAssunto);
            Entidade.DataCadastro = Now;

            using (var scope = new TransactionScope())
            {
                var protocoloBusiness = new ProtocoloBusiness();
                protocoloBusiness.GerarProtocolo(ETipoProtocolo.Manifesto);
                EhValido = protocoloBusiness.EhValido;

                if (!EhValido)
                {
                    AdicionarMensagens(protocoloBusiness.ObterMensagens());
                    scope.Dispose();
                    return;
                }

                Entidade.ProtocoloIDManifesto = protocoloBusiness.Entidade.ProtocoloID;
                EhValido = repository.Inserir(Entidade);

                if (!EhValido)
                {
                    AdicionarMensagem("Não foi possível cadastrar o Manifesto!", ETipoMensagem.ERRO);
                    scope.Dispose();
                    return;
                }

                if (Entidade.Anexos != null && Entidade.Anexos.Any())
                {
                    anexoBusiness.UsuarioLogado = UsuarioLogado;
                    foreach (var anexo in Entidade.Anexos)
                    {
                        anexo.NomeTabela = Entidade.ToString();
                        anexo.ChavePrimariaTabela = Entidade.ManifestoID;
                    }

                    anexoBusiness.Inserir(Entidade.Anexos, nomeBanco);
                    EhValido = anexoBusiness.EhValido;

                    if (!EhValido)
                    {
                        AdicionarMensagem("Erro ao salvar o(s) Anexo(s)!", ETipoMensagem.ERRO);
                        AdicionarMensagens(anexoBusiness.ObterMensagens());
                        scope.Dispose();
                        return;
                    }
                }

                AdicionarMensagem($"Manifesto cadastrado com sucesso! O número do protocolo é {protocoloBusiness.Entidade.ProtocoloFormatado}. Guarde este número, pois o mesmo pode ser utilizado para verificar o andamento da manifestação!", ETipoMensagem.SUCESSO);
                scope.Complete();
                Entidade.ProtocoloManifesto = protocoloBusiness.Entidade;
            }
        }

        public bool PodeEditar(Manifesto manifesto)
        {
            if (UsuarioLogado == null || UsuarioLogado.UsuarioID == 0)
                AdicionarQuebraDeRegra("Você não tem permissão para editar manifesto!");

            if (!manifesto.UsuarioCadastroID.HasValue || manifesto.UsuarioCadastroID.Value == 0)
                AdicionarQuebraDeRegra("Manifesto EXTERNO não pode ser editado!");

            var fazParteDaOuvidoria = UsuarioLogado.PerfilID == (int)EPerfil.Ouvidoria && pessoaAreaBusiness.FazParteDaOuvidoria(UsuarioLogado.PessoaID);
            if (!fazParteDaOuvidoria)
            {
                AdicionarQuebraDeRegra("Você não tem permissão para editar manifesto!");
                return EhValido;
            }

            if (manifesto.SituacaoValorID == ESituacaoManifesto.FINALIZADO)
                AdicionarQuebraDeRegra("Manifesto já finalizado! Não pode ser editado!");
            else if (manifesto.SituacaoValorID == ESituacaoManifesto.EM_ANDAMENTO)
                AdicionarQuebraDeRegra("Manifesto já está em andamento! Não pode ser editado!");

            if (manifesto.ManifestoTarefasAtivas.Any())
                AdicionarQuebraDeRegra("Manifesto está em andamento!");

            return EhValido;
        }

        private void Editar()
        {
            using (var scope = new TransactionScope())
            {
                if (Entidade == null || Entidade.ManifestoID == 0)
                {
                    AdicionarQuebraDeRegra("Informe o Manifesto!");
                    return;
                }

                var manifesto = Obter(Entidade.ManifestoID);
                if (!EhValido) return;

                if (!PodeEditar(manifesto)) return;

                manifesto.Anonimo = Entidade.Anonimo;
                manifesto.Sigiloso = Entidade.Sigiloso;

                if (manifesto.Anonimo)
                    manifesto.LimparCamposParaManifestoAnonimo(UsuarioLogado.UsuarioID);
                else
                {
                    if (!manifesto.TelefonesAtivosManifestante.Any())
                        manifesto.TelefonesManifestante = Entidade.TelefonesManifestante;
                    else
                    {
                        foreach (var telefone in manifesto.TelefonesAtivosManifestante.Where(t => Entidade.TelefonesManifestante.Where(x => x.TelefoneID != 0).All(x => x.TelefoneID != t.TelefoneID)))
                        {
                            telefone.Excluir(UsuarioLogado.UsuarioID);
                            if (telefone.EhValido) continue;

                            EhValido = false;
                            AdicionarMensagens(telefone.ObterMensagens());
                            return;
                        }

                        foreach (var telefone in Entidade.TelefonesManifestante.Where(x => x.TelefoneID == 0))
                        {
                            telefone.AtribuirSituacaoUsuarioDataCadastro(UsuarioLogado.UsuarioID);
                            manifesto.TelefonesManifestante.Add(telefone);
                        }
                    }

                    manifesto.NomeManifestante = Entidade.NomeManifestante;
                    manifesto.CpfCnpj = Entidade.CpfCnpj;
                    manifesto.Email = Entidade.Email;

                    var pessoa = pessoaBusiness.ObterPorCpfCnpj(manifesto.CpfCnpj);
                    manifesto.PessoaID = pessoa?.PessoaID;
                }

                manifesto.OrigemManifestoValorID = Entidade.OrigemManifestoValorID;
                manifesto.NumeroProtocoloInformado = Entidade.NumeroProtocoloInformado;
                manifesto.DescricaoManifesto = Entidade.DescricaoManifesto;
                manifesto.ServicoIDAssunto = Entidade.ServicoIDAssunto;
                manifesto.ServicoAssunto = null;
                manifesto.ManifestoTipoID = Entidade.ManifestoTipoID;
                //m.DataPrevisaoResposta // edicao nao altera esse valor

                Entidade = manifesto;
                if (!EstadoValido()) return;

                manifesto.DataAtualizacao = Now;
                manifesto.UsuarioAtualizacaoID = UsuarioLogado.UsuarioID;
                manifesto.UsuarioLogado = UsuarioLogado;
                EhValido = repository.Atualizar(manifesto);

                if (!EhValido)
                {
                    AdicionarMensagem("Não foi possível atualizar o Manifesto!", ETipoMensagem.ERRO);
                    EhValido = false;
                    scope.Dispose();
                    return;
                }

                AdicionarMensagem($"Manifesto atualizado com sucesso! Nº Protocolo: {manifesto.ProtocoloManifesto.ProtocoloFormatado}", ETipoMensagem.SUCESSO);
                scope.Complete();
            }
        }

        public void DesvincularTarefa(int id, int tarefaID)
        {
            Entidade = Obter(id);
            if (!EhValido) return;

            if (tarefaID == 0)
            {
                AdicionarQuebraDeRegra("Informe a Tarefa!");
                return;
            }

            if (UsuarioLogado.PessoaAreas.All(pa => pa.AreaID != (int)EArea.OUVIDORIA))
            {
                AdicionarQuebraDeRegra("Você não tem permissão para desvincular!");
                return;
            }

            if (Entidade.SituacaoValorID != ESituacaoManifesto.EM_ANDAMENTO)
            {
                AdicionarQuebraDeRegra($"Só é possível remover tarefas de manifestos com situação igual a {ESituacaoManifesto.EM_ANDAMENTO.Descricao()}!");
                return;
            }

            var manifestoTarefa = Entidade.ManifestoTarefasAtivas.FirstOrDefault(x => x.TarefaID == tarefaID);
            if (manifestoTarefa == null)
            {
                AdicionarQuebraDeRegra("Tarefa não encontrada!");
                return;
            }

            manifestoTarefa.UsuarioAtualizacaoID = UsuarioLogado.UsuarioID;
            manifestoTarefa.SituacaoValorID = ESituacaoManifestoTarefa.CANCELADO;
            manifestoTarefa.DataAtualizacao = Now;

            if (!Entidade.ManifestoTarefasAtivas.Any())
            {
                Entidade.UsuarioAtualizacaoID = UsuarioLogado.UsuarioID;
                Entidade.DataAtualizacao = Now;
                Entidade.SituacaoValorID = ESituacaoManifesto.AGUARDANDO_TRÂMITE;
            }

            Entidade.UsuarioLogado = UsuarioLogado;
            EhValido = repository.Atualizar(Entidade);

            if (EhValido)
            {
                AdicionarMensagem($"Tarefa Nº {tarefaID} removida com sucesso! Protocolo: {Entidade.ProtocoloManifesto.NumeroProtocolo.FormatarProtocolo()}", ETipoMensagem.SUCESSO);
                if (!Entidade.ManifestoTarefasAtivas.Any())
                    AdicionarMensagem($"Atenção! Situação do manifesto foi alterada para AGUARDANDO TRÂMITE, pois está sem tarefa vinculada! Protocolo: {Entidade.ProtocoloManifesto.ProtocoloFormatado}", ETipoMensagem.INFORMATIVO);
            }
            else
                AdicionarMensagem("Não foi possível remover a Tarefa!", ETipoMensagem.ERRO);
        }

        public void VincularTarefa(int tarefaID)
        {
            if (Entidade == null || Entidade.ManifestoID == 0)
            {
                AdicionarQuebraDeRegra("Informe o manifesto!");
                return;
            }

            if (tarefaID == 0)
            {
                AdicionarQuebraDeRegra("Informe a tarefa!");
                return;
            }

            var tarefa = new TarefaRepository().ObterPorID(tarefaID);
            if (tarefa == null)
            {
                AdicionarQuebraDeRegra("Tarefa não encontrada!");
                return;
            }

            if (tarefa.UsuarioCadastroID != UsuarioLogado.UsuarioID)
            {
                AdicionarQuebraDeRegra("A tarefa informada não pertence ao usuário logado!");
                return;
            }

            var manifesto = Obter(Entidade.ManifestoID);
            if (!EhValido) return;

            if (!manifesto.PodeVincularTarefa)
            {
                AdicionarQuebraDeRegra($"Este manifesto não pode vincular uma tarefa pois sua situação está como '{manifesto.SituacaoValorID.Descricao()}'!");
                return;
            }

            if (manifesto.ManifestoTarefasAtivas.Any(x => x.TarefaID == tarefaID))
            {
                AdicionarQuebraDeRegra($"Tarefa Nº {tarefaID} já está vinculada ao manifesto protocolo {manifesto.ProtocoloManifesto.ProtocoloFormatado}!");
                return;
            }

            var manifestoTarefa = new ManifestoTarefa
            {
                ManifestoID = manifesto.ManifestoID,
                TarefaID = tarefaID,
                UsuarioCadastroID = UsuarioLogado.UsuarioID,
                DataCadastro = Now,
                SituacaoValorID = ESituacaoManifestoTarefa.ATIVO
            };
            manifesto.ManifestoTarefas.Add(manifestoTarefa);
            manifesto.UsuarioAtualizacaoID = UsuarioLogado.UsuarioID;
            manifesto.DataAtualizacao = manifestoTarefa.DataCadastro;
            manifesto.SituacaoValorID = ESituacaoManifesto.EM_ANDAMENTO;
            EhValido = repository.Atualizar(manifesto);

            if (EhValido)
                AdicionarMensagem("Tarefa vinculada com sucesso!", ETipoMensagem.SUCESSO);
            else
                AdicionarMensagem("Não foi possível remover a tarefa!", ETipoMensagem.ERRO);
        }

        public void AdicionarAnexo(string nomeBanco)
        {
            if (Entidade == null)
            {
                AdicionarQuebraDeRegra("Informe o manifesto!");
                return;
            }

            if (!Anexos.Any())
            {
                AdicionarQuebraDeRegra("Informe ao menos um anexo!");
                return;
            }

            var anexosExistentes = anexoBusiness.ObterAnexosSemArquivo(Entidade.ManifestoID, typeof(Manifesto).FullName).ToList();
            if (anexosExistentes.Count >= 5)
            {
                AdicionarQuebraDeRegra("Só é permitido anexar até 5 arquivos!");
                return;
            }

            if (UsuarioLogado == null || UsuarioLogado.UsuarioID == 0)
                UsuarioLogado = new UsuarioLogado { UsuarioID = 1, Nome = "Usuário Externo (Manifesto)" };

            foreach (var anexo in Anexos)
            {
                anexo.ChavePrimariaTabela = Entidade.ManifestoID;
                anexo.NomeTabela = typeof(Manifesto).FullName;
                anexoBusiness.UsuarioLogado = UsuarioLogado;
                anexoBusiness.Entidade = anexo;
                anexoBusiness.Inserir(nomeBanco);
                EhValido = anexoBusiness.EhValido;

                if (EhValido)
                    AdicionarMensagem($"O anexo {anexo.NomeArquivo} foi adicionado com sucesso!", ETipoMensagem.SUCESSO);
                else
                    AdicionarMensagem($"Não foi possível adicionar o anexo {anexo.NomeArquivo}!", ETipoMensagem.ERRO);
            }

            CarregarAnexos(Entidade);
        }

        public void RemoverAnexo(Guid arquivoID)
        {
            if (Entidade == null)
            {
                AdicionarQuebraDeRegra("Informe o manifesto!");
                return;
            }

            if (arquivoID == Guid.Empty)
            {
                AdicionarQuebraDeRegra("Informe o anexo!");
                return;
            }

            if (UsuarioLogado == null || UsuarioLogado.UsuarioID == 0)
                UsuarioLogado = new UsuarioLogado { UsuarioID = 1, Nome = "Usuário Externo (Manifesto)" };

            anexoBusiness.UsuarioLogado = UsuarioLogado;
            anexoBusiness.Entidade = new Anexo { ArquivoID = arquivoID };
            anexoBusiness.Cancelar();
            EhValido = anexoBusiness.EhValido;

            if (anexoBusiness.Entidade != null)
            {
                if (EhValido)
                    AdicionarMensagem($"O anexo {anexoBusiness.Entidade.NomeArquivo} foi adicionado com sucesso!", ETipoMensagem.SUCESSO);
                else
                    AdicionarMensagem($"Não foi possível adicionar o anexo {anexoBusiness.Entidade.NomeArquivo}!", ETipoMensagem.ERRO);
            }
            else
                AdicionarMensagens(anexoBusiness.ObterMensagens());

            CarregarAnexos(Entidade);
        }

        public void CarregarAnexos(Manifesto manifesto)
        {
            manifesto.Anexos.AddRange(anexoBusiness.ObterAnexosSemArquivo(manifesto.ManifestoID, typeof(Manifesto).FullName).ToList());
        }

        public void Concluir()
        {
            if (Entidade == null)
            {
                AdicionarQuebraDeRegra("Informe o manifesto!");
                return;
            }

            if (Entidade.SituacaoValorID != ESituacaoManifesto.AGUARDANDO_TRÂMITE)
            {
                AdicionarQuebraDeRegra($"O manifesto não pode ser concluído, pois o mesmo se encontra {Entidade.SituacaoValorID.Descricao()}!");
                return;
            }

            Entidade.DataAtualizacao = Now;
            Entidade.UsuarioAtualizacaoID = UsuarioLogado == null || UsuarioLogado.UsuarioID == 0 ? (int?)null : UsuarioLogado.UsuarioID;
            EhValido = repository.Atualizar(Entidade);

            if (EhValido)
                AdicionarMensagem($"Manifesto concluído com sucesso! O número do protocolo é {Entidade.ProtocoloManifesto.ProtocoloFormatado}. Guarde este número, pois o mesmo pode ser utilizado para verificar o andamento da manifestação!", ETipoMensagem.SUCESSO);
            else
                AdicionarMensagem("Não foi possível concluir o manifesto!", ETipoMensagem.ERRO);
        }

        public void ValidaConsultaPublica(string valorGerado, string valorRecebido)
        {
            ValidarCaptcha(valorGerado, valorRecebido);

            if (Entidade?.ProtocoloManifesto != null && !string.IsNullOrEmpty(Entidade.ProtocoloManifesto.NumeroProtocolo)) return;

            AdicionarQuebraDeRegra("Informe o Número do Protocolo do Manifesto!");
        }

        public bool PodeFinalizar(Manifesto manifesto)
        {
            if (manifesto == null)
            {
                AdicionarQuebraDeRegra("Informe o Manifesto!");
                return EhValido;
            }

            if (manifesto.SituacaoValorID != ESituacaoManifesto.EM_ANDAMENTO)
            {
                AdicionarQuebraDeRegra($"Manifesto não pode estar finalizado, pois a situação não está {ESituacaoManifesto.EM_ANDAMENTO.Descricao()}!");
                return EhValido;
            }

            if (!manifesto.ManifestoTarefasAtivas.Any())
            {
                AdicionarQuebraDeRegra("Manifesto não pode estar finalizado, pois não possui tarefa vinculada!");
                return EhValido;
            }

            var tarefasNaoEncerradas = manifesto.ManifestoTarefasAtivas.Where(x => x.Tarefa.SituacaoValorID != ESituacaoTarefa.ENCERRADA).Select(x => x.TarefaID).ToList();
            if (!tarefasNaoEncerradas.Any()) return EhValido = true;

            var msg = "Manifesto não pode estar finalizado, pois existem tarefas vinculadas que não foram encerradas! Tarefas: ";
            foreach (var item in tarefasNaoEncerradas) msg += item + "; ";

            AdicionarQuebraDeRegra(msg);
            return EhValido;
        }

        public void Finalizar()
        {
            if (Entidade == null || Entidade.ManifestoID == 0)
            {
                AdicionarQuebraDeRegra("Informe o manifesto!");
                return;
            }

            var manifesto = Obter(Entidade.ManifestoID);
            if (!EhValido) return;

            if (!PodeFinalizar(manifesto)) return;

            if (Entidade.SolicitacaoAtendida == null)
            {
                AdicionarQuebraDeRegra("Informe se a solicitação foi atendida ou não!");
                return;
            }

            if (string.IsNullOrEmpty(Entidade.RespostaOuvidoria))
            {
                AdicionarQuebraDeRegra("Informe a resposta da Ouvidoria!");
                return;
            }

            manifesto.UsuarioAtualizacaoID = UsuarioLogado.UsuarioID;
            manifesto.DataAtualizacao = Now;
            manifesto.SituacaoValorID = ESituacaoManifesto.FINALIZADO;
            manifesto.SolicitacaoAtendida = Entidade.SolicitacaoAtendida;
            manifesto.RespostaOuvidoria = Entidade.RespostaOuvidoria;
            EhValido = repository.Atualizar(manifesto);

            if (EhValido)
            {
                Entidade = manifesto;
                AdicionarMensagem($"Manifesto finalizado com sucesso! Protocolo: {manifesto.ProtocoloManifesto.ProtocoloFormatado}", ETipoMensagem.SUCESSO);
            }
            else
                AdicionarMensagem("Não foi possível finalizar o Manifesto!", ETipoMensagem.ERRO);
        }

        public void Tipificar()
        {
            if (Entidade == null || Entidade.ManifestoID == 0)
            {
                AdicionarQuebraDeRegra("Informe o manifesto!");
                return;
            }

            var manifesto = Obter(Entidade.ManifestoID);
            if (!EhValido) return;

            if (!Entidade.ManifestoTipoID.HasValue)
            {
                AdicionarQuebraDeRegra("Informe o Tipo!");
                return;
            }

            manifesto.UsuarioAtualizacaoID = UsuarioLogado.UsuarioID;
            manifesto.DataAtualizacao = Now;
            manifesto.ManifestoTipoID = Entidade.ManifestoTipoID.Value;
            EhValido = repository.Atualizar(manifesto);

            if (EhValido)
            {
                Entidade = manifesto;
                AdicionarMensagem($"Manifesto tipificado com sucesso! Protocolo: {manifesto.ProtocoloManifesto.ProtocoloFormatado}", ETipoMensagem.SUCESSO);
            }
            else
                AdicionarMensagem("Não foi possível tipificar o Manifesto!", ETipoMensagem.ERRO);
        }

        public DateTime ObterDataPrevisaoResposta(int servicoID) 
        {
            if(servicoBusiness.Entidade == null)
                servicoBusiness.Obter(servicoID);

            return  Now.AddDays(servicoBusiness.Entidade.HoraPrevistaAtendimento / 6);
        }

        public VisualizarManifestoViewModel ObterParaVisualizar(int id, UsuarioLogado usuarioLogado)
        {
            var manifesto = Obter(id);
            return !EhValido ? null : ObterParaVisualizar(manifesto, usuarioLogado);
        }

        public VisualizarManifestoViewModel ObterParaVisualizarInteressado(int id, UsuarioLogado usuarioLogado)
        {
            var manifesto = Obter(id);
            if (!EhValido) return null;

            var pessoaID = !usuarioLogado.EhFuncionarioDoCrea ? usuarioLogado.PessoaJuridicaID ?? usuarioLogado.PessoaID : usuarioLogado.PessoaID;
            if (manifesto.PessoaID == pessoaID) return ObterParaVisualizar(manifesto, usuarioLogado);

            AdicionarQuebraDeRegra($"O manifesto não pertence ao usuário {usuarioLogado.Nome}!");
            return null;
        }

        private VisualizarManifestoViewModel ObterParaVisualizar(Manifesto manifesto, UsuarioLogado usuarioLogado)
        {
            var viewModel = Mapper.Map<VisualizarManifestoViewModel>(manifesto);
            CarregarAnexos(manifesto);

            viewModel.UsuarioLogado = usuarioLogado;
            viewModel.AnexoViewModel = new AnexoViewModel { UsuarioLogado = usuarioLogado, Anexos = manifesto.Anexos };
            return viewModel;
        }
    }
}