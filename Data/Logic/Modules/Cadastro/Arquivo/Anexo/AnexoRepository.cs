namespace Data.Logic.Modules.Cadastro.Arquivo.Anexo
{
    using Architecture;
    using Commons.Log;
    using Commons.Util;
    using Context;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.Entities.Cadastro.Arquivo;
    using Domain.Logic.Interfaces.Repository.Modules.Cadastro.Arquivo.Anexo;
    using System;
    using System.Collections.Generic;
    using System.IO;
    using System.Linq;

    public class AnexoRepository : BaseRepositorio<Anexo, ArquivoContext>, IAnexoRepository
    {
        private readonly ISumarioAnexoRepository _sumarioAnexoRepository;

        public AnexoRepository(ISumarioAnexoRepository sumarioAnexoRepository)
        {
            _sumarioAnexoRepository = sumarioAnexoRepository;
        }

        public Anexo ObterPorArquivoIDNomeBanco(Guid arquivoID, string nomeBanco)
        {
            try
            {
                using (var arquivoContext = new ArquivoContext(nomeBanco))
                {
                    arquivoContext.Database.Connection.Open();
                    return arquivoContext.Anexo.Where(t => t.ArquivoID == arquivoID).AsEnumerable().LastOrDefault();
                }
            }
            catch (Exception ex)
            {
                new NLogLogger().Error(ex);
                return null;
            }
        }

        public void Inserir(Anexo anexo, string nomeBanco)
        {
            anexo.NomeBanco = nomeBanco;
            PrepararParaInserir(anexo);
            anexo.EstadoValido();

            if (!anexo.EhValido) return;

            if (!Inserir(anexo))
            {
                anexo.AdicionarMensagem("Não foi possível salvar o anexo!", ETipoMensagem.ERRO);
                anexo.EhValido = false;
            }

            if (anexo.EhValido) _sumarioAnexoRepository.Inserir(anexo);
        }

        public bool InserirAnexo(Anexo anexo)
        {
            anexo.EhValido = Inserir(anexo);

            if (anexo.EhValido) _sumarioAnexoRepository.Inserir(anexo);

            return anexo.EhValido;
        }

        public bool AtualizarAnexo(Anexo anexo)
        {
            try
            {
                context = new ArquivoContext(anexo.NomeBanco);
                context.Database.Connection.Open();
                context.Entry(anexo).State = System.Data.Entity.EntityState.Modified;
                return Convert.ToBoolean(context.SaveChanges());
            }
            catch (Exception ex)
            {
                new NLogLogger().Error(ex);
                return false;
            }
        }

        public List<Anexo> ObterAtivosPorChaveNomeTabela(int chavePrimaria, string nomeClass)
        {
            return ObterSomente(x => x.SituacaoValorID == ESituacao.ATIVO && x.NomeTabela == nomeClass && x.ChavePrimariaTabela == chavePrimaria).ToList();
        }

        private void PrepararParaInserir(Anexo anexo)
        {
            anexo.ArquivoID = Guid.NewGuid();
            anexo.UsuarioCadastroID = anexo.UsuarioLogado.UsuarioID;
            anexo.UsuarioCadastro = anexo.UsuarioLogado.Nome;
            anexo.DataCadastro = DateTime.Now;
            anexo.SituacaoValorID = ESituacao.ATIVO;
            CriarMiniatura(anexo);

            if (!string.IsNullOrEmpty(anexo.NomeArquivo) && anexo.NomeArquivo.Length > 130)
            {
                var extensao = Path.GetExtension(anexo.NomeArquivo);
                var nome = Path.GetFileNameWithoutExtension(anexo.NomeArquivo);
                var novoNome = nome.Substring(0, nome.Length - (anexo.NomeArquivo.Length - 130)) + extensao;
                anexo.NomeArquivo = novoNome;
            }
        }
        private void CriarMiniatura(Anexo anexo)
        {
            if (anexo.Arquivo == null) return;

            var extensao = Path.GetExtension(anexo.NomeArquivo);
            var extensoesValidas = new[] { ".jpg", ".png", ".jpeg", ".gif" };

            if (extensao != null && !extensoesValidas.Contains(extensao.ToLower())) return;

            anexo.Miniatura = Imagem.ResizeImageFile(anexo.Arquivo, 100);
            if (anexo.Miniatura.Length > 5000)
                anexo.Miniatura = Imagem.ResizeImageFile(anexo.Miniatura, 90);
        }
        private new bool Inserir(Anexo anexo)
        {
            try
            {
                context = new ArquivoContext(anexo.NomeBanco);
                context.Database.Connection.Open();
                context.Anexo.Add(anexo);
                return Convert.ToBoolean(context.SaveChanges());
            }
            catch (Exception ex)
            {
                new NLogLogger().Error(ex);
                return false;
            }
        }
    }
}