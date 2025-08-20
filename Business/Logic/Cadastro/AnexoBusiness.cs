namespace Business.Logic.Cadastro
{
    using Architecture;
    using Commons.Util;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.Cadastro.Arquivo;
    using Domain.Logic.Entities.Atendimento;
    using Domain.Logic.Entities.Cadastro.Arquivo;
    using Repository.Logic.Modules.Cadastro;
    using System;
    using System.Collections.Generic;
    using System.IO;
    using System.Linq;
    using System.Transactions;

    public class AnexoBusiness : BaseBusiness<Anexo>
    {
        private readonly AnexoRepository _repository;
        private SumarioAnexoBusiness _sumarioBusiness;

        public SumarioAnexoBusiness SumarioBusiness
        {
            get { return _sumarioBusiness ?? (_sumarioBusiness = new SumarioAnexoBusiness()); }
            set { _sumarioBusiness = value; }
        }

        public AnexoBusiness()
        {
            _repository = new AnexoRepository();
        }

        public IQueryable<Anexo> ObterAnexos(int chavePrimaria, string nomeClass)
        {
            var listaAnexos = new List<Anexo>();
            var sumarios = SumarioBusiness.ObterAnexos(chavePrimaria, nomeClass).ToList();

            foreach (var sumario in sumarios)
            {
                var anexo = ObterPorSumarioAnexo(sumario);
                if (anexo != null) listaAnexos.Add(anexo);
            }

            return listaAnexos.AsQueryable();
        }

        /// <summary>
        /// Obtem uma lista de anexos sem o arquivo, somente para exibir o nome em uma lista.
        /// </summary>
        /// <param name="chavePrimaria">Chave da tabelea que gerou o anexo </param>
        /// <returns></returns>


        public List<Anexo> ObterAnexosSemArquivo(int chavePrimaria, string nomeClass)
        {
            var listaAnexos = new List<Anexo>();
            var sumarios = SumarioBusiness.ObterAnexos(chavePrimaria, nomeClass).ToList();

            foreach (var sumario in sumarios)
                listaAnexos.Add(new Anexo(sumario));

            return listaAnexos;
        }

        public Anexo Obter(int chavePrimaria, string nomeClass)
        {
            SumarioBusiness.Entidade = SumarioBusiness.Obter(chavePrimaria, nomeClass);
            if (SumarioBusiness.Entidade == null) return null;

            return ObterPorSumarioAnexo(_sumarioBusiness.Entidade);
        }

        public Anexo Obter(Guid id)
        {
            SumarioBusiness.Entidade = SumarioBusiness.Obter(id);
            if (SumarioBusiness.Entidade == null) return null;

            return ObterPorSumarioAnexo(_sumarioBusiness.Entidade);
        }

        public void Inserir(string nomeBanco)
        {
            Entidade.NomeBanco = nomeBanco;
            //PrepararParaInserir();
            Entidade.ConfigurarParaInserir(UsuarioLogado);
            if (!EstadoValido()) return;

            using (var transacao = new TransactionScope())
            {
                EhValido = InserirAnexoArquivo(Entidade); //repository.Inserir(Entidade);
                if (EhValido)
                {
                    SumarioBusiness.Inserir(Entidade);
                    if (SumarioBusiness.EhValido)
                    {
                        AdicionarMensagemDeSucesso("Anexo cadastrado com sucesso!");
                        transacao.Complete();
                    }
                }
                else
                {
                    AdicionarQuebraDeRegra("Não foi possível salvar o anexo!");
                    transacao.Dispose();
                }
            }
        }

        public void Inserir(List<Anexo> anexos, string nomeBanco, string nomeTabela, int chavePrimariaTabela)
        {
            anexos.ForEach(a =>
            {
                a.NomeTabela = nomeTabela;
                a.ChavePrimariaTabela = chavePrimariaTabela;
            });

            Inserir(anexos, nomeBanco);
        }

        public void Inserir(List<Anexo> anexos, string nomeBanco)
        {
            using (var transacao = new TransactionScope())
            {
                foreach (var anexo in anexos)
                {
                    //Entidade = anexo;
                    //Entidade.NomeBanco = nomeBanco;
                    //PrepararParaInserir();
                    anexo.NomeBanco = nomeBanco;
                    anexo.ConfigurarParaInserir(UsuarioLogado);
                    Entidade = anexo;

                    if (!EstadoValido())
                    {
                        transacao.Dispose();
                        break;
                    }

                    //repository.Inserir(Entidade)

                    if (InserirAnexoArquivo(anexo))
                    {
                        SumarioBusiness.Inserir(anexo);
                        if (SumarioBusiness.EhValido) continue;
                    }

                    transacao.Dispose();
                    EhValido = false;
                    break;
                }

                if (!EhValido)
                    AdicionarQuebraDeRegra("Não foi possível salvar os anexos!");
                else
                {
                    AdicionarMensagemDeSucesso("Anexos salvos com sucesso!");
                    transacao.Complete();
                }
            }
        }

        public void Cancelar()
        {
            Entidade = Obter(Entidade.ArquivoID);
            CancelarAnexo(Entidade);
        }

        public bool Existe(int chavePrimaria, string nomeClass)
        {
            return SumarioBusiness.Existe(chavePrimaria, nomeClass);
        }

        public bool Existe(int chavePrimaria, string nomeBanco, string nomeArquivo)
        {
            return SumarioBusiness.Existe(chavePrimaria, nomeBanco, nomeArquivo);
        }

        public void Cancelar(int chavePrimaria, string nomeClass)
        {
            var anexo = Obter(chavePrimaria, nomeClass);
            CancelarAnexo(anexo);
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
                AdicionarQuebraDeRegra("Anexo não informado.");
                return false;
            }

            if (!Entidade.EstadoValido()) AdicionarQuebrasDeRegra(Entidade.ObterMensagens());

            return EhValido;
        }

        public void CarregarSumarioAnexosSolicitacao(Solicitacao solicitacao)
        {
            solicitacao.ItensConferencia.ToList().ForEach(i =>
            {
                i.SumarioAnexo = SumarioBusiness.Obter(i.SolicitacaoItemID, typeof(SolicitacaoItem).FullName) ?? new SumarioAnexo { NomeArquivo = "Inexistente.png" };
            });
        }

        public void CarregarAnexosSolicitacao(Solicitacao solicitacao, byte[] imgInexistente)
        {
            foreach (var item in solicitacao.ItensConferencia)
            {
                var sumario = SumarioBusiness.Obter(item.SolicitacaoItemID, typeof(SolicitacaoItem).FullName);
                item.Anexo = sumario != null ? new Anexo(sumario) : new Anexo { Arquivo = imgInexistente, NomeArquivo = "Inexistente.png" };
                item.Anexo.SolicitacaoItem = item;
            }

            //solicitacao.ItensConferencia.ToList().ForEach(i =>
            //{
            //    i.Anexo = Obter(i.SolicitacaoItemID, typeof(SolicitacaoItem).FullName) ?? new Anexo { Arquivo = imgInexistente, NomeArquivo = "Inexistente.png" };
            //    i.Anexo.SolicitacaoItem = i;
            //});
        }

        public void CarregarAnexosProcesso(Processo processo, byte[] imgInexistente)
        {
            foreach (var anexo in processo.Anexos)
            {
                var sumario = SumarioBusiness.Obter(anexo.AnexoProcessoID, typeof(AnexoProcesso).FullName);
                anexo.Anexo = sumario != null ? new Anexo(sumario) : new Anexo { Arquivo = imgInexistente, NomeArquivo = "Inexistente.png" };
                anexo.Anexo.AnexoProcesso = anexo;
            }

            //processo.Anexos.ToList().ForEach(a =>
            //{
            //    a.Anexo = Obter(a.AnexoProcessoID, typeof(AnexoProcesso).FullName) ?? new Anexo { Arquivo = imgInexistente, NomeArquivo = "Inexistente.png" };
            //    a.Anexo.AnexoProcesso = a;
            //});
        }

        private Anexo ObterPorSumarioAnexo(SumarioAnexo sumario)
        {
            if (sumario == null) return null;

            var anexo = sumario.TipoArmazenamentoArquivoValorID == ETipoArmazenamentoArquivo.Convencional ? _repository.ObterPorArquivoID(sumario.ArquivoID, sumario.NomeBanco) : new Anexo(sumario) { Arquivo = _repository.ObterAnexoArquivoPorArquivoIDNomeBanco(sumario.ArquivoID, sumario.NomeBanco)?.file_stream };
            if (anexo != null) anexo.SumarioAnexo = sumario;

            return anexo;
        }
        private bool InserirAnexoArquivo(Anexo anexo)
        {
            var arquivo = new AnexoArquivo(anexo);

            if (arquivo.EstadoValido())
                EhValido = _repository.InserirAnexoArquivo(arquivo, anexo.NomeBanco);
            else
                AdicionarQuebrasDeRegra(arquivo.ObterMensagens());

            return EhValido;
        }
        private void PrepararParaInserir()
        {
            Entidade.ArquivoID = Guid.NewGuid();
            Entidade.UsuarioCadastroID = UsuarioLogado.UsuarioID;
            Entidade.UsuarioCadastro = UsuarioLogado.Nome;
            Entidade.DataCadastro = DateTime.Now;
            Entidade.SituacaoValorID = ESituacao.ATIVO;
            CriarMiniatura();

            if (!string.IsNullOrEmpty(Entidade.NomeArquivo) && Entidade.NomeArquivo.Length > 130)
            {
                var extensao = Path.GetExtension(Entidade.NomeArquivo);
                var nome = Path.GetFileNameWithoutExtension(Entidade.NomeArquivo);
                var novoNome = nome.Substring(0, nome.Length - (Entidade.NomeArquivo.Length - 130)) + extensao;
                Entidade.NomeArquivo = novoNome;
            }
        }
        private void CriarMiniatura()
        {
            if (Entidade.Arquivo == null) return;

            var extensao = Path.GetExtension(Entidade.NomeArquivo);
            var extensoesValidas = new[] { ".jpg", ".png", ".jpeg", ".gif" };

            if (extensao != null && !extensoesValidas.Contains(extensao.ToLower())) return;

            Entidade.Miniatura = Imagem.ResizeImageFile(Entidade.Arquivo, 100);
            if (Entidade.Miniatura.Length > 5000)
                Entidade.Miniatura = Imagem.ResizeImageFile(Entidade.Miniatura, 90);
        }
        private void CancelarAnexo(Anexo anexo)
        {
            if (anexo == null)
            {
                AdicionarQuebraDeRegra("Anexo não encontrado");
                return;
            }

            if (UsuarioLogado.UsuarioID == 0)
            {
                AdicionarQuebraDeRegra("Usuário não encontrado");
                return;
            }
            using (var transacao = new TransactionScope())
            {
                if (anexo.SumarioAnexo.TipoArmazenamentoArquivoValorID == ETipoArmazenamentoArquivo.Convencional)
                {
                    anexo.Cancelar(UsuarioLogado);
                    EhValido = _repository.Atualizar(anexo);
                }

                if (EhValido)
                {
                    SumarioBusiness.Entidade = new SumarioAnexo { ArquivoID = anexo.ArquivoID };
                    SumarioBusiness.UsuarioLogado = UsuarioLogado;
                    SumarioBusiness.Cancelar();
                    EhValido = SumarioBusiness.EhValido;
                }

                if (EhValido)
                {
                    AdicionarMensagemDeSucesso("Anexo removido com sucesso!");
                    transacao.Complete();
                }
                else
                {
                    AdicionarQuebraDeRegra("Não foi possível remover o anexo!");
                    transacao.Dispose();
                }
            }
        }
    }
}