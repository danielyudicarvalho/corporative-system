namespace Domain.Logic.Services.Cadastro.Arquivo.Anexo
{
    using Architecture;
    using Commons.Util;
    using Commons.Util.PDF;
    using ConstantTypes.Cadastro.Arquivo;
    using Entities.Autenticacao;
    using Entities.Cadastro.Arquivo;
    using Interfaces.Repository.Modules.Cadastro.Arquivo.Anexo;
    using Interfaces.Service.Modules.Cadastro.Arquivo.Anexo;
    using System;
    using System.Collections.Generic;
    using System.Transactions;

    public class AnexoService : BaseService<Anexo>, IAnexoService
    {
        private readonly IAnexoRepository repository;
        private readonly ISumarioAnexoRepository sumarioAnexoRepository;
        private readonly IAnexoArquivoRepository anexoArquivoRepository;

        public AnexoService(IAnexoRepository repository, ISumarioAnexoRepository sumarioAnexoRepository, IAnexoArquivoRepository anexoArquivoRepository) : base(repository)
        {
            this.repository = repository;
            this.sumarioAnexoRepository = sumarioAnexoRepository;
            this.anexoArquivoRepository = anexoArquivoRepository;
        }

        public void Inserir(Anexo anexo, string nomeBanco, UsuarioLogado usuarioLogado)
        {
            anexo.NomeBanco = nomeBanco;
            anexo.ConfigurarParaInserir(usuarioLogado);
            if (!anexo.EstadoValido()) return;

            using (var anexoScope = new TransactionScope())
            {
                if (InserirAnexoArquivo(anexo))
                {
                    anexo.AdicionarMensagem($"Anexo {anexo.NomeAnexo} cadastrado com sucesso!", ETipoMensagem.SUCESSO);
                    anexoScope.Complete();
                }
                else
                {
                    anexo.AdicionarMensagem($"Não foi possível salvar o anexo {anexo.NomeAnexo}!", ETipoMensagem.ERRO);
                    anexo.EhValido = false;
                    anexoScope.Dispose();
                }
            }
        }

        public void Editar(Anexo anexo, UsuarioLogado usuarioLogado)
        {
            if (!anexo.EstadoValido()) return;

            using (var anexoScope = new TransactionScope())
            {
                EditarSumarioAnexo(anexo, usuarioLogado);

                if (anexo.EhValido)
                {
                    if (anexo.AnexoID > 0)
                        EditarAnexoConvencional(anexo, usuarioLogado);
                    else
                        anexo.EhValido = anexoArquivoRepository.Atualizar(anexo);
                }
                if (anexo.EhValido)
                {
                    anexo.AdicionarMensagem("Anexo atualizado com sucesso!", ETipoMensagem.SUCESSO);
                    anexoScope.Complete();
                }
                else
                {
                    anexo.AdicionarQuebraDeRegra("Não foi possível atualizar o anexo!");
                    anexoScope.Dispose();
                }
            }
        }

        public Anexo Inserir(List<Anexo> anexos, string nomeBanco, string nomeTabela, int chavePrimariaTabela, UsuarioLogado usuarioLogado)
        {
            anexos.ForEach(a => a.PreencherCamposNomeChavePrimariaTabela(nomeTabela, chavePrimariaTabela));
            return Inserir(anexos, nomeBanco, usuarioLogado);
        }

        public Anexo Inserir(List<Anexo> anexos, string nomeBanco, UsuarioLogado usuarioLogado)
        {
            var entidade = new Anexo();
            using (var anexoScope = new TransactionScope())
            {
                foreach (var anexo in anexos)
                {
                    anexo.NomeBanco = nomeBanco;
                    anexo.ConfigurarParaInserir(usuarioLogado);

                    if (!anexo.EstadoValido())
                    {
                        entidade = anexo;
                        anexoScope.Dispose();
                        break;
                    }

                    if (InserirAnexoArquivo(anexo)) continue;

                    anexoScope.Dispose();
                    entidade.EhValido = false;
                    break;
                }
                if (!entidade.EhValido)
                    entidade.AdicionarMensagem("Não foi possível salvar os anexos!", ETipoMensagem.ERRO);
                else
                {
                    entidade.AdicionarMensagem("Anexos salvos com sucesso!", ETipoMensagem.SUCESSO);
                    anexoScope.Complete();
                }
            }

            return entidade;
        }

        public Anexo Cancelar(Guid arquivoID, UsuarioLogado usuarioLogado)
        {
            return CancelarAnexo(sumarioAnexoRepository.ObterPorArquivoID(arquivoID), usuarioLogado);
        }

        public Anexo Cancelar(int chavePrimaria, string nomeClass, UsuarioLogado usuarioLogado)
        {
            return CancelarAnexo(sumarioAnexoRepository.ObterAtivoPorChaveENomeTabela(chavePrimaria,nomeClass), usuarioLogado);
        }

        public List<Anexo> ObterAtivosPorChaveENomeTabela(int chavePrimaria, string nomeClass)
        {
            var listaAnexos = new List<Anexo>();
            var sumarios = sumarioAnexoRepository.ObterAtivosPorChaveENomeTabela(chavePrimaria, nomeClass);

            foreach (var sumario in sumarios)
            {
                var anexo = ObterPorSumarioAnexo(sumario);
                if (anexo != null) listaAnexos.Add(anexo);
            }

            return listaAnexos;
        }

        public List<Anexo> ObterAtivosSemArquivoPorChaveENomeTabela(int chavePrimaria, string nomeClass)
        {
            var sumarios = sumarioAnexoRepository.ObterAtivosPorChaveENomeTabela(chavePrimaria, nomeClass);
            var lista = new List<Anexo>();

            foreach (var sumario in sumarios)
                lista.Add(new Anexo(sumario));

            return lista;
        }

        public Anexo ObterAtivoPorChaveENomeTabela(int chavePrimaria, string nomeClass)
        {
            var sumario = sumarioAnexoRepository.ObterAtivoPorChaveENomeTabela(chavePrimaria, nomeClass);
            if (sumario == null) return null;

            return ObterPorSumarioAnexo(sumario);
        }

        public Anexo ObterPorArquivoID(Guid arquivoID)
        {
            var sumario = sumarioAnexoRepository.ObterPorArquivoID(arquivoID);
            if (sumario == null) return null;

            return ObterPorSumarioAnexo(sumario);
        }

        public string ObterAnexoPdfBase64PorArquivoID(Guid arquivoID)
        {
            var arquivo = ObterPorArquivoID(arquivoID);
            if (arquivo == null) return null;

            if (arquivo.PodeConverterEmPdf())
            {
                if (arquivo.EhPdf) return Convert.ToBase64String(arquivo.Arquivo);

                if (arquivo.ObterTipoExtensaoDocumento() == ETipoExtensaoDocumento.IMAGEM)
                    return Convert.ToBase64String(arquivo.Arquivo.ImagemParaPdf());

                if (arquivo.ObterTipoExtensaoDocumento() == ETipoExtensaoDocumento.TEXTO)
                    return Convert.ToBase64String(arquivo.Arquivo.TextoParaPdf());
            }

            return null;
        }

        private void EditarAnexoConvencional(Anexo anexo, UsuarioLogado usuarioLogado)
        {
            anexo.InformarUsuarioEDataAtualizacao(usuarioLogado);
            anexo.EhValido = repository.AtualizarAnexo(anexo);
        }
        private void EditarSumarioAnexo(Anexo anexo, UsuarioLogado usuarioLogado)
        {
            var sumario = sumarioAnexoRepository.ObterPorArquivoID(anexo.ArquivoID);

            if (sumario != null)
            {
                sumario.InformarUsuarioEDataAtualizacao(usuarioLogado);
                anexo.EhValido = sumarioAnexoRepository.Atualizar(sumario);
            }
            else
            {
                anexo.AdicionarQuebraDeRegra("Anexo não encontrado!");
                anexo.EhValido = false;
            }
        }
        private Anexo CancelarAnexo(SumarioAnexo sumarioAnexo, UsuarioLogado usuarioLogado)
        {
            var anexo = new Anexo();

            if (sumarioAnexo == null || sumarioAnexo.ArquivoID == Guid.Empty)
            {
                anexo.AdicionarQuebraDeRegra("Anexo não encontrado");
                return anexo;
            }

            if (usuarioLogado.UsuarioID == 0)
            {
                anexo.AdicionarMensagem("Usuário não encontrado", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                return anexo;
            }

            using (var anexoScope = new TransactionScope())
            {
                if (sumarioAnexo.TipoArmazenamentoArquivoValorID == ETipoArmazenamentoArquivo.Convencional)
                    CancelarAnexoConvencional(sumarioAnexo, usuarioLogado);

                if (sumarioAnexo.EhValido)
                {
                    sumarioAnexo.Cancelar(usuarioLogado);
                    if (sumarioAnexo.EhValido)
                        sumarioAnexo.EhValido = sumarioAnexoRepository.Atualizar(sumarioAnexo);
                }
                if (sumarioAnexo.EhValido)
                {
                    anexo.AdicionarMensagem("Anexo removido com sucesso!", ETipoMensagem.SUCESSO);
                    anexoScope.Complete();
                }
                else
                {
                    anexo.AdicionarMensagem("Não foi possível remover o anexo!", ETipoMensagem.ERRO);
                    anexo.EhValido = false;
                    anexoScope.Dispose();
                }
            }

            return anexo;
        }
        private Anexo ObterPorSumarioAnexo(SumarioAnexo sumario)
        {
            if (sumario == null) return null;

            Anexo anexo;

            if (sumario.TipoArmazenamentoArquivoValorID == ETipoArmazenamentoArquivo.Convencional)
                anexo = repository.ObterPorArquivoIDNomeBanco(sumario.ArquivoID, sumario.NomeBanco);
            else
            {
                anexo = new Anexo(sumario)
                {
                    Arquivo = anexoArquivoRepository.ObterPorArquivoIDNomeBanco(sumario.ArquivoID, sumario.NomeBanco)
                        ?.file_stream
                };
            }

            if (anexo != null)
                anexo.SumarioAnexo = sumario;

            return anexo;
        }
        private void CancelarAnexoConvencional(SumarioAnexo sumarioAnexo, UsuarioLogado usuarioLogado)
        {
            var anexo = repository.ObterPorArquivoIDNomeBanco(sumarioAnexo.ArquivoID, sumarioAnexo.NomeBanco);

            if (anexo == null)
            {
                sumarioAnexo.EhValido = false;
                return;
            }

            anexo.Cancelar(usuarioLogado);

            if (anexo.EhValido)
                sumarioAnexo.EhValido = repository.AtualizarAnexo(anexo);
        }
        private bool InserirAnexoArquivo(Anexo anexo)
        {
            anexo.AnexoID = 0;
            var arquivo = new AnexoArquivo(anexo);

            if (arquivo.EstadoValido())
            {
                anexo.EhValido = anexoArquivoRepository.Inserir(arquivo, anexo.NomeBanco);

                if (anexo.EhValido)
                    InserirSumario(anexo);

                return anexo.EhValido;
            }

            anexo.AdicionarMensagens(arquivo.ObterMensagens());
            return false;
        }
        private void InserirSumario(Anexo anexo)
        {
            var sumarioAnexo = new SumarioAnexo(anexo);

            if (!sumarioAnexo.EstadoValido())
            {
                anexo.AdicionarMensagens(sumarioAnexo.ObterMensagens());
                anexo.EhValido = false;
                return;
            }

            if (!sumarioAnexoRepository.Inserir(sumarioAnexo))
            {
                anexo.AdicionarMensagem($"Não foi possível salvar o sumário do anexo {anexo.NomeAnexo}!", ETipoMensagem.ERRO);
                anexo.EhValido = false;
            }
            else
                anexo.SumarioAnexo = sumarioAnexo;
        }
    }
}