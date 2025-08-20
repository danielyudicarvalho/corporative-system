using Business.Architecture;
using Business.Logic.Cadastro.ProfissionalSistema;
using Commons.Util;
using Domain.Logic.ConstantTypes;
using System;
using System.Collections.Generic;
using System.Linq;
using Repository.Logic.Modules.Cadastro.Curriculo;
using Repository.Logic.Modules.ICadastro.Curriculo;

namespace Business.Logic.Cadastro.Curriculo
{
    using Domain.Logic.Entities.Cadastro.Curriculo;

    public class CurriculoBusiness : BaseBusiness<Curriculo>
    {
        private ICurriculoRepository _repository;
        private ICurriculoRepository repository => _repository ?? (_repository = new CurriculoRepository());

        private ProfissionalSistemaBusiness _profissionalSistemaBusiness;

        private ProfissionalSistemaBusiness profissionalSistemaBusiness =>
            _profissionalSistemaBusiness ?? (_profissionalSistemaBusiness = new ProfissionalSistemaBusiness());

        private TelefoneBusiness _telefoneBusiness;
        private TelefoneBusiness telefoneBusiness => _telefoneBusiness ?? (_telefoneBusiness = new TelefoneBusiness());

        private EnderecoBusiness _enderecoBusiness;
        private EnderecoBusiness enderecoBusiness => _enderecoBusiness ?? (_enderecoBusiness = new EnderecoBusiness());

        private UrlCurriculoBusiness _urlCurriculoBusiness;

        private UrlCurriculoBusiness urlCurriculoBusiness =>
            _urlCurriculoBusiness ?? (_urlCurriculoBusiness = new UrlCurriculoBusiness());

        private IdiomaCurriculoBusiness _idiomaCurriculoBusiness;

        private IdiomaCurriculoBusiness idiomaCurriculoBusiness =>
            _idiomaCurriculoBusiness ?? (_idiomaCurriculoBusiness = new IdiomaCurriculoBusiness());

        private CursoCurriculoBusiness _cursoCurriculoBusiness;

        private CursoCurriculoBusiness cursoCurriculoBusiness =>
            _cursoCurriculoBusiness ?? (_cursoCurriculoBusiness = new CursoCurriculoBusiness());

        private DateTime DataOperacao { get; set; }

        public CurriculoBusiness()
        {

        }

        public Curriculo ObterCurriculo(int id)
        {
            return Entidade = repository.Obter(x => x.CurriculoID == id);
        }

        public Curriculo Obter(int id)
        {
            return repository.Obter(x => x.CurriculoID == id);
        }

        public Curriculo ObterPorProfissional(int profissionalID)
        {
            return repository.Obter(x => x.ProfissionalSistemaID == profissionalID);
        }

        protected override bool EstadoValido()
        {
            if (Entidade.ProfissionalSistemaID == 0)
            {
                AdicionarMensagem("Informe o profissional!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                return EhValido = false;
            }

            if (!profissionalSistemaBusiness.EhProfissionalSistema(Entidade.ProfissionalSistemaID))
            {
                AdicionarMensagem("Pessoa informada não é profissional do sistema!",
                    ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                return EhValido = false;
            }

            if (Entidade.Enderecos == null || !Entidade.Enderecos.Any())
            {
                AdicionarMensagem("Selecione ao menos um endereço!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                return EhValido = false;
            }

            foreach (var endereco in Entidade.Enderecos)
            {
                EhValido = enderecoBusiness.Pertence(endereco.EnderecoID, Entidade.ProfissionalSistemaID);
                if (!EhValido)
                {
                    AdicionarMensagens(enderecoBusiness.ObterMensagens());
                    return EhValido;
                }

                EhValido = enderecoBusiness.EhdoMS(endereco.EnderecoID);
                if (!EhValido)
                {
                    AdicionarMensagens(enderecoBusiness.ObterMensagens());
                    return EhValido;
                }
            }

            if (Entidade.Telefones == null || !Entidade.Telefones.Any())
            {
                AdicionarMensagem("Selecione ao menos um Telefone!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                return EhValido = false;
            }

            foreach (var telefone in Entidade.Telefones)
            {
                EhValido = telefoneBusiness.Pertence(telefone.TelefoneID, Entidade.ProfissionalSistemaID);
                if (!EhValido)
                {
                    AdicionarMensagens(telefoneBusiness.ObterMensagens());
                    return EhValido;
                }
            }

            foreach (var item in Entidade.UrlsCurriculo)
            {
                urlCurriculoBusiness.Entidade = item;
                EhValido = urlCurriculoBusiness.Validar();
                if (!EhValido)
                {
                    AdicionarMensagens(urlCurriculoBusiness.ObterMensagens());
                    return EhValido;
                }
            }

            foreach (var item in Entidade.CursosCurriculo)
            {
                cursoCurriculoBusiness.Entidade = item;
                EhValido = cursoCurriculoBusiness.Validar();
                if (!EhValido)
                {
                    AdicionarMensagens(cursoCurriculoBusiness.ObterMensagens());
                    return EhValido;
                }
            }

            foreach (var item in Entidade.IdiomasCurriculo)
            {
                idiomaCurriculoBusiness.Entidade = item;
                EhValido = idiomaCurriculoBusiness.Validar();
                if (!EhValido)
                {
                    AdicionarMensagens(idiomaCurriculoBusiness.ObterMensagens());
                    return EhValido;
                }
            }

            return EhValido;
        }

        public void Salvar()
        {
            Entidade.ProfissionalSistemaID = UsuarioLogado.PessoaID;
            DataOperacao = DateTime.Now;

            if (!EstadoValido())
                return;

            var objBanco = ObterPorProfissional(Entidade.ProfissionalSistemaID);

            if (objBanco == null)
                Inserir();
            else
                Editar(objBanco);
        }

        private void Inserir()
        {
            var obj = new Curriculo();
            Mover(Entidade, obj);
            obj.DataCadastro = DataOperacao;
            obj.UsuarioLogado = UsuarioLogado;

            EhValido = repository.Inserir(obj);
            if (EhValido)
                AdicionarMensagem("Currículo salvo com sucesso!", ETipoMensagem.SUCESSO);
            else
                AdicionarMensagem("Não foi possivel salvar o currículo!", ETipoMensagem.ERRO);
        }

        private void Mover(Curriculo origem, Curriculo destino)
        {
            destino.ProfissionalSistemaID = origem.ProfissionalSistemaID;
            destino.ExperienciaProfissional = origem.ExperienciaProfissional;
            destino.ApresentacaoPossiveisInteressados = origem.ApresentacaoPossiveisInteressados;
            destino.AutorizadoDivulgacao = origem.AutorizadoDivulgacao;

            MoverEnderecos(origem, destino);
            MoverTelefones(origem, destino);
            MoverUrls(origem, destino);
            MoverCursos(origem, destino);
            MoverIdiomas(origem, destino);
        }

        private void MoverEnderecos(Curriculo origem,Curriculo destino)
        {
            // desvinula. não apaga porque o endereco pertence a tabela pessoa. o curriculo só visualiza.
            var enderecoIDsTela = origem.Enderecos.Select(x => x.EnderecoID).ToList();
            var enderecoIDsBanco = destino.Enderecos.Select(x => x.EnderecoID).ToList();

            var desvincularEnderecos = enderecoIDsBanco.Where(x => !enderecoIDsTela.Contains(x)).Select(x => x);
            var vincularEnderecos = enderecoIDsTela.Where(x => !enderecoIDsBanco.Contains(x)).Select(x => x);

            // desvincula
            foreach (var enderecoID in desvincularEnderecos)
            {
                var endereco = destino.Enderecos.First(x => x.EnderecoID == enderecoID);
                destino.Enderecos.Remove(endereco);
            }

            // vincula            
            foreach (var enderecoID in vincularEnderecos)
            {
                var endereco = enderecoBusiness.Obter(enderecoID);
                destino.Enderecos.Add(endereco);
            }
        }

        private void MoverTelefones(Curriculo origem,Curriculo destino)
        {
            // desvinula. não apaga porque o telefone pertence a tabela pessoa. o curriculo só visualiza.
            var telefoneIDsTela = origem.Telefones.Select(x => x.TelefoneID).ToList();
            var telefoneIDsBanco = destino.Telefones.Select(x => x.TelefoneID).ToList();

            var desvincularTelefones = telefoneIDsBanco.Where(x => !telefoneIDsTela.Contains(x)).Select(x => x);
            var vincularTelefones = telefoneIDsTela.Where(x => !telefoneIDsBanco.Contains(x)).Select(x => x);

            // desvincula
            foreach (var telefoneID in desvincularTelefones)
            {
                var telefone = destino.Telefones.First(x => x.TelefoneID == telefoneID);
                destino.Telefones.Remove(telefone);
            }

            // vincula            
            foreach (var telefoneID in vincularTelefones)
            {
                var telefone = telefoneBusiness.Obter(telefoneID);
                destino.Telefones.Add(telefone);
            }
        }

        private void MoverUrls(Curriculo origem,Curriculo destino)
        {
            // exclui as urls removidas da tela
            var urlIDsTela = origem.UrlsCurriculo.Where(x => x.UrlCurriculoID != 0).Select(x => x.UrlCurriculoID)
                .ToList();
            var apagarUrlCurriculoIDs = destino.UrlsCurriculo
                .Where(x => x.SituacaoValorID == ESituacaoUrlCurriculo.ATIVO &&
                            !urlIDsTela.Contains(x.UrlCurriculoID))
                .Select(x => x.UrlCurriculoID);
            foreach (var urlCurriculoID in apagarUrlCurriculoIDs)
            {
                var urlExcluir = destino.UrlsCurriculo.First(x => x.UrlCurriculoID == urlCurriculoID);
                urlCurriculoBusiness.MontarExcluir(ref urlExcluir, DataOperacao);
            }
            // adiciona as novas urls
            foreach (var item in origem.UrlsCurriculo.Where(x => x.UrlCurriculoID == 0))
                destino.UrlsCurriculo.Add(urlCurriculoBusiness.Montar(item.Url, DataOperacao));
        }

        private void MoverCursos(Curriculo origem,Curriculo destino)
        {
            // exclui os cursos removidos da tela
            var cursoIDsTela = origem.CursosCurriculo.Where(x => x.CursoCurriculoID != 0)
                .Select(x => x.CursoCurriculoID).ToList();
            var apagarCursoCurriculoIDs = destino.CursosCurriculo
                .Where(x => x.SituacaoValorID == ESituacaoCursoCurriculo.ATIVO &&
                            !cursoIDsTela.Contains(x.CursoCurriculoID))
                .Select(x => x.CursoCurriculoID);
            foreach (var cursoCurriculoID in apagarCursoCurriculoIDs)
            {
                var cursoExcluir = destino.CursosCurriculo.First(x => x.CursoCurriculoID == cursoCurriculoID);
                cursoCurriculoBusiness.MontarExcluir(ref cursoExcluir, DataOperacao);
            }
            // adiciona as novas urls
            foreach (var item in origem.CursosCurriculo.Where(x => x.CursoCurriculoID == 0))
                destino.CursosCurriculo.Add(cursoCurriculoBusiness.Montar(item.Descricao, item.AnoInicio,
                    item.AnoTermino, DataOperacao));
        }

        private void MoverIdiomas(Curriculo origem,Curriculo destino)
        {
            // exclui os idiomas removidos da tela
            var idiomaIDsTela = origem.IdiomasCurriculo.Where(x => x.IdiomaCurriculoID != 0)
                .Select(x => x.IdiomaCurriculoID).ToList();
            var apagarIdiomaIDs = destino.IdiomasCurriculo
                .Where(x => x.SituacaoValorID == ESituacaoIdiomaCurriculo.ATIVO &&
                            !idiomaIDsTela.Contains(x.IdiomaCurriculoID))
                .Select(x => x.IdiomaCurriculoID);
            foreach (var idiomaCurriculoID in apagarIdiomaIDs)
            {
                var idiomaCurriculoExcluir =
                    destino.IdiomasCurriculo.First(x => x.IdiomaCurriculoID == idiomaCurriculoID);
                idiomaCurriculoBusiness.MontarExcluir(ref idiomaCurriculoExcluir, DataOperacao);
            }
            // adiciona as novas urls
            foreach (var item in origem.IdiomasCurriculo.Where(x => x.IdiomaCurriculoID == 0))
                destino.IdiomasCurriculo.Add(idiomaCurriculoBusiness.Montar(item.IdiomaID, item.NivelValorID,
                    DataOperacao));
        }

        private void Editar(Curriculo objBanco)
        {
            Mover(Entidade, objBanco);
            objBanco.DataCadastro = DataOperacao;
            objBanco.UsuarioLogado = UsuarioLogado;

            EhValido = repository.Atualizar(objBanco);
            if (EhValido)
                AdicionarMensagem("Currículo salvo com sucesso!", ETipoMensagem.SUCESSO);
            else
                AdicionarMensagem("Não foi possivel salvar o currículo!", ETipoMensagem.ERRO);
        }

        public override void ConsultarPaginacao()
        {
            throw new NotImplementedException();
        }

        protected override void PrepararParametrosDaConsulta()
        {
            throw new NotImplementedException();
        }

        protected override int ContarPaginacao()
        {
            throw new NotImplementedException();
        }

        public bool PodeVisualizarConsultaPublica()
        {
            ObterCurriculo(Entidade.CurriculoID);
            if (Entidade == null)
            {
                AdicionarMensagem("Currículo não encontrado!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                return EhValido = false;
            }

            Entidade.VerficaSePodeSerVisualizadoPelaConsultaPublica();
            if (!Entidade.EhValido)
            {
                AdicionarMensagens(Entidade.ObterMensagens());
                EhValido = false;
            }

            return EhValido;
        }

        public IEnumerable<Curriculo> ObterCurriculosValidosParaDivulgacao( int municipioID,int tituloProfissionalID)
        {
            return repository.ObterCurriculosValidosParaDivulgacao(municipioID,tituloProfissionalID);
        }
    }
}