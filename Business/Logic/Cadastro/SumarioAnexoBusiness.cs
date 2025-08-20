namespace Business.Logic.Cadastro
{
    using Architecture;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.Entities.Cadastro.Arquivo;
    using Repository.Logic.Modules.Cadastro;
    using Repository.Logic.Modules.ICadastro;
    using System;
    using System.Collections.Generic;
    using System.Linq;

    public class SumarioAnexoBusiness : BaseBusiness<SumarioAnexo>
    {
        private readonly ISumarioAnexoRepository repository;

        public SumarioAnexoBusiness()
        {
            repository = new SumarioAnexoRepository();
        }

        /// <summary>
        /// Obtem uma lista de anexos sem o arquivo, somente para exibir o nome em uma lista.
        /// </summary>
        /// <param name="chavePrimaria">Chave da tabelea que gerou o anexo </param>
        /// <param name="nomeClass">Nome da class que gerou o anexo </param>
        /// <returns></returns>

        public IQueryable<SumarioAnexo> ObterAnexos(int chavePrimaria, string nomeClass)
        {
            return repository.ObterSomente(x => x.ChavePrimariaTabela == chavePrimaria && x.NomeTabela == nomeClass && x.SituacaoValorID == ESituacaoSumarioAnexo.ATIVO);
        }

        public SumarioAnexo Obter(int chavePrimaria, string nomeClass)
        {
            return repository.Obter(x => x.ChavePrimariaTabela == chavePrimaria && x.NomeTabela.Equals(nomeClass) && x.SituacaoValorID == ESituacaoSumarioAnexo.ATIVO);
        }

        public bool Existe(int chavePrimaria, string nomeBanco, string nomeArquivo)
        {
            return repository.Existe(x => x.ChavePrimariaTabela == chavePrimaria && x.NomeBanco.Equals(nomeBanco) && x.NomeArquivo.Equals(nomeArquivo) && x.SituacaoValorID == ESituacaoSumarioAnexo.ATIVO);
        }
        public bool Existe(int chavePrimaria, string nomeClass)
        {
            return repository.Existe(x => x.ChavePrimariaTabela == chavePrimaria && x.NomeTabela.Equals(nomeClass) && x.SituacaoValorID == ESituacaoSumarioAnexo.ATIVO);
        }

        public SumarioAnexo Obter(Guid arquivoID)
        {
            return repository.Obter(x => x.ArquivoID == arquivoID);
        }

        public void Inserir(Anexo anexo)
        {
            PrepararParaInserir(anexo);
            if (!EstadoValido()) return;

            if (repository.Inserir(Entidade))
                anexo.SumarioAnexo = Entidade;
            else
                AdicionarQuebraDeRegra("Não foi possível salvar o anexo!");
        }

        public void Editar()
        {
            if (!EstadoValido()) return;

            Entidade.UsuarioAtualizacaoID = UsuarioLogado.UsuarioID;
            Entidade.DataAtualizacao = DateTime.Now;

            if (repository.Atualizar(Entidade))
                AdicionarMensagemDeSucesso("Anexo atualizado com sucesso!");
            else
                AdicionarQuebraDeRegra("Não foi possível atualizar o anexo!");
        }

        public void Inserir(List<Anexo> anexos)
        {
            foreach (var anexo in anexos)
            {
                PrepararParaInserir(anexo);

                if (!EstadoValido()) break;

                if (repository.Inserir(Entidade)) continue;

                EhValido = false;
                break;
            }

            if (!EhValido) AdicionarQuebraDeRegra("Não foi possível salvar os anexos!");
        }

        private void PrepararParaInserir(Anexo anexo)
        {
            Entidade = new SumarioAnexo(anexo);
        }

        private void CancelarAnexo(SumarioAnexo sumarioAnexo)
        {
            if (sumarioAnexo == null)
            {
                AdicionarQuebraDeRegra("Sumario Anexo não encontrado");
                return;
            }

            if (UsuarioLogado.UsuarioID == 0)
            {
                AdicionarQuebraDeRegra("Usuário não encontrado");
                return;
            }

            sumarioAnexo.Cancelar(UsuarioLogado);

            if (!repository.Atualizar(sumarioAnexo)) AdicionarQuebraDeRegra("Não foi possível remover o sumario do anexo!");
        }

        public void Cancelar()
        {
            var anexo = Obter(Entidade.ArquivoID);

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
            if (!Entidade.EstadoValido())
                AdicionarQuebrasDeRegra(Entidade.ObterMensagens());

            return EhValido;
        }
    }
}