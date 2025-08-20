namespace Domain.Logic.Services.DividaAtiva.Administrativa.Fisica
{
    using Commons.Util;
    using ConstantTypes;
    using ConstantTypes.Administracao;
    using ConstantTypes.DividaAtiva;
    using ConstantTypes.Processo.Administrativo;
    using Entities.Autenticacao;
    using Entities.Cadastro;
    using Entities.Cadastro.PF.Profissional;
    using Entities.Cadastro.PJ.Empresa;
    using Entities.Processo.Administrativo;
    using global::Domain.Logic.Entities.DividaAtiva;
    using System.Collections.Generic;
    using System.Linq;
    using System.Transactions;

    public partial class DividaAtivaAdmFisicaService
    {
        public DividaAtiva Nova(DividaAtiva dividaAtiva, string numeroProcesso, int pessoaID, UsuarioLogado usuarioLogado)
        {
            var pessoa = _pessoaRepository.ObterPorID(pessoaID);
            ValidarNumeroDoProcesso(numeroProcesso, ref dividaAtiva);
            ValidarInteressadoComTipoDoProcessoEUsuarioComAreaDividaAtiva(pessoa, usuarioLogado, ref dividaAtiva);
            if (!dividaAtiva.EhValido) return dividaAtiva;

            using (var transacao = new TransactionScope())
            {
                var processoAdm = ObterOuGerarProcessoAdministrativo(dividaAtiva, pessoa, numeroProcesso, usuarioLogado);
                if (!processoAdm.EhValido)
                {
                    dividaAtiva.AdicionarQuebrasDeRegra(processoAdm.ObterMensagens());
                    return dividaAtiva;
                }

                dividaAtiva.ProcessoAdministrativoID = processoAdm.ProcessoAdministrativoID;
                var novaDivida = new DividaAtiva(dividaAtiva, usuarioLogado.UsuarioID);
                if (!novaDivida.EstadoValidoDividaFisica()) return novaDivida;

                novaDivida.EhValido = _repository.Inserir(novaDivida);
                if (novaDivida.EhValido)
                {
                    novaDivida.UltimaDividaAtivaAtualizacaoPassoID = novaDivida.Passos.Last().DividaAtivaAtualizacaoPassoID;
                    novaDivida.EhValido = _repository.Atualizar(novaDivida);
                }

                if (novaDivida.EhValido)
                {
                    novaDivida.AdicionarMensagemDeSucesso("Dívida cadastrada com sucesso!");
                    transacao.Complete();
                }
                else
                    novaDivida.AdicionarQuebraDeRegra("Não foi possível cadastrar a dívida!");

                return novaDivida;
            }
        }

        public DividaAtiva AlterarDadosCadastrais(DividaAtiva dividaAtiva, UsuarioLogado usuarioLogado)
        {
            var divida = ObterParaInformarDadosPasso1Ou2(dividaAtiva?.DividaAtivaID ?? 0);
            if (!divida.EhValido) return divida;

            divida.AlterarDadosCadastrais(dividaAtiva, usuarioLogado.UsuarioID);
            ValidarInteressadoComTipoDoProcessoEUsuarioComAreaDividaAtiva(divida.ObterInteressado()?.Pessoa, usuarioLogado, ref divida);
            if (!divida.EhValido) return divida;

            if (_repository.Atualizar(divida))
                divida.AdicionarMensagemDeSucesso("Dados Cadastrais atualizados com sucesso!");
            else
                divida.AdicionarQuebraDeRegra("Não foi possível atualizar os Dados Cadastrais!");

            return divida;
        }

        private ProcessoAdministrativo ObterOuGerarProcessoAdministrativo(DividaAtiva dividaAtiva, Pessoa pessoa, string numeroProcesso, UsuarioLogado usuarioLogado)
        {
            var dividaAtivaPorNumeroProtocolo = _repository.ObterPorNumeroProtocolo(numeroProcesso);
            if (dividaAtivaPorNumeroProtocolo != null && dividaAtivaPorNumeroProtocolo.SituacaoValorID == ESituacaoDividaAtiva.EXCLUÍDA) return dividaAtivaPorNumeroProtocolo.ProcessoAdministrativo;

            var novoProcessoAdministrativo = ConfigurarProcessoAdministrativo(pessoa, numeroProcesso, dividaAtiva, usuarioLogado);
            return _novoProcessoAdministrativoService.Novo(novoProcessoAdministrativo, usuarioLogado);
        }
        private ProcessoAdministrativo ConfigurarProcessoAdministrativo(Pessoa pessoa, string protocolo, DividaAtiva dividaAtiva, UsuarioLogado usuarioLogado)
        {
            return new ProcessoAdministrativo
            {
                NivelAcessoValorID = ENivelAcessoProcessoAdministrativo.Público________Interno,
                NumeroProtocolo = protocolo,
                DataGeracaoProtocolo = dividaAtiva.DataRecebimento,
                Assunto = $"{protocolo} - {dividaAtiva.TipoProcessoValorID.Descricao()}",
                AreaAtualID = (int)EArea.ÁREA_DE_DÍVIDA_ATIVA,
                AreaInteressadaID = (int)EArea.ÁREA_DE_DÍVIDA_ATIVA,
                AreaOrigemID = (int)EArea.ÁREA_DE_DÍVIDA_ATIVA,
                NaturezaProcessoAdministrativo = ENaturezaProcessoAdministrativo.Físico,
                ServicoID = (int)EServico.Cobrança_em_Dívida_Ativa,
                UsuarioRecebimentoAtualID = usuarioLogado.UsuarioID,
                Interessados = new List<ProcessoAdmInteressado>
                {
                    new ProcessoAdmInteressado
                    {
                        CpfCnpj = pessoa.CpfCnpj,
                        Nome = pessoa.Nome,
                        Email = pessoa.Email,
                        PessoaID = pessoa.PessoaID
                    }
                }
            };
        }
        private void ValidarNumeroDoProcesso(string numeroProcesso, ref DividaAtiva dividaAtiva)
        {
            dividaAtiva = dividaAtiva ?? new DividaAtiva();

            if (string.IsNullOrEmpty(numeroProcesso))
                dividaAtiva.AdicionarQuebraDeRegra("Informe o Nº do Processo!");

            else if (_repository.ExisteDividaParaOProcessoAdm(numeroProcesso))
                dividaAtiva.AdicionarQuebraDeRegra($"O processo {numeroProcesso} já foi cadastrado!");
        }
        private void ValidarInteressadoComTipoDoProcessoEUsuarioComAreaDividaAtiva(Pessoa pessoa, UsuarioLogado usuarioLogado, ref DividaAtiva dividaAtiva)
        {
            if (pessoa == null)
                dividaAtiva.AdicionarQuebraDeRegra("Interessado/Autuado não encontrado!");
            else if (dividaAtiva.TipoProcessoValorID == ETipoProcessoDividaAtiva.Anuidade && !(pessoa is EmpresaSistema) && !(pessoa is ProfissionalSistema))
            {
                dividaAtiva.AdicionarQuebraDeRegra("Somente é permitido Cadastrar/Editar/Concluir processo de Dívida Ativa de anuidade para profissional ou empresa do sistema!");
            }

            if (!usuarioLogado.PertenceAhArea((int)EArea.ÁREA_DE_DÍVIDA_ATIVA))
                dividaAtiva.AdicionarQuebraDeRegra($"Usuário {usuarioLogado.Nome} não pertence a {EArea.ÁREA_DE_DÍVIDA_ATIVA.Descricao()}");
        }
    }
}