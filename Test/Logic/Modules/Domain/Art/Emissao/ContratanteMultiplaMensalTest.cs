namespace Test.Logic.Modules.Domain.Art.Emissao
{
    using Builders.Art;
    using Builders.Cadastro;
    using Builders.Cadastro.PessoaFisica;
    using Builders.Cadastro.PessoaFisica.ProfissionalSistema;
    using Commons.Util;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Art;
    using global::Domain.Logic.ConstantTypes.Cadastro;
    using global::Domain.Logic.ConstantTypes.Financeiro;
    using global::Domain.Logic.Entities.Art;
    using NUnit.Framework;
    using System.Linq;
    using static System.DateTime;

    [TestFixture]
    public partial class EmissaoArtTest
    {
        [Test]
        public void Dado_Adicionar_Ou_Editar_Contratante_Multipla_Mensal_Em_Que_A_Situação_Da_ART_Não_Seja_Pendente_Deve_Retornar_Quebra_De_Regra()
        {
            var art = ArtMultiplaMensalValidaParaContinuarEmissao();
            art.SituacaoValorID = ESituacaoART.ATIVA;

            art.AdicionarOuEditarContratanteMultiplaMensal(ContratanteArtMultiplaMensalTela(), _usuarioLogado);

            Assert.False(art.EhValido, art.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Adicionar_Ou_Editar_Contratante_Multipla_Mensal_Em_Que_A_ART_Esteja_Excluída_Deve_Retornar_Quebra_De_Regra()
        {
            var art = ArtMultiplaMensalValidaParaContinuarEmissao();
            art.Excluido = true;

            art.AdicionarOuEditarContratanteMultiplaMensal(ContratanteArtMultiplaMensalTela(), _usuarioLogado);

            Assert.False(art.EhValido, art.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Adicionar_Ou_Editar_Contratante_Multipla_Mensal_Em_Que_O_Profissional_Não_Esteja_Ativo_Deve_Retornar_Quebra_De_Regra()
        {
            var art = ArtMultiplaMensalValidaParaContinuarEmissao();
            art.Profissional.SituacaoProfissionalValorID = ESituacaoProfissionalSistema.INATIVO;

            art.AdicionarOuEditarContratanteMultiplaMensal(ContratanteArtMultiplaMensalTela(), _usuarioLogado);

            Assert.False(art.EhValido, art.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Adicionar_Ou_Editar_Contratante_Multipla_Mensal_Em_Que_O_Profissional_Não_Possua_RNP_Deve_Retornar_Quebra_De_Regra()
        {
            var art = ArtMultiplaMensalValidaParaContinuarEmissao();
            art.Profissional.RegistroNacionalProfissional = null;

            art.AdicionarOuEditarContratanteMultiplaMensal(ContratanteArtMultiplaMensalTela(), _usuarioLogado);

            Assert.False(art.EhValido, art.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Adicionar_Ou_Editar_Contratante_Multipla_Mensal_Em_Que_A_ART_Não_Pertença_Ao_Profissional_Deve_Retornar_Quebra_De_Regra()
        {
            var art = ArtMultiplaMensalValidaParaContinuarEmissao();
            art.ProfissionalID++;

            art.AdicionarOuEditarContratanteMultiplaMensal(ContratanteArtMultiplaMensalTela(), _usuarioLogado);

            Assert.False(art.EhValido, art.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Adicionar_Ou_Editar_Contratante_Multipla_Mensal_Em_Que_A_ART_Não_Seja_De_Multipla_Mensal_Deve_Retornar_Quebra_De_Regra()
        {
            var art = ArtMultiplaMensalValidaParaContinuarEmissao();
            art.TipoArtValorID = ETipoArt.OBRA_SERVIÇO;

            art.AdicionarOuEditarContratanteMultiplaMensal(ContratanteArtMultiplaMensalTela(), _usuarioLogado);

            Assert.False(art.EhValido, art.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Adicionar_Ou_Editar_Contratante_Multipla_Mensal_Realizado_Em_Que_A_ART_Não_Possuia_Nenhum_Contratante_A_ART_Deve_Possuir_Contratante()
        {
            var art = ArtMultiplaMensalValidaParaContinuarEmissao();
            art.Contratantes.Clear();

            art.AdicionarOuEditarContratanteMultiplaMensal(ContratanteArtMultiplaMensalTela(), _usuarioLogado);

            Assert.True(art.EhValido, art.ObterMensagensPorExtenso());
            Assert.True(art.Contratantes.Any());
        }

        [Test]
        public void Dado_Adicionar_Ou_Editar_Contratante_Multipla_Mensal_Realizado_Os_Dados_Do_Contratante_Deve_Corresponder_Ao_Informado_Pelo_Profissional()
        {
            var art = ArtMultiplaMensalValidaParaContinuarEmissao();
            var contratanteTela = ContratanteArtMultiplaMensalTela();

            art.AdicionarOuEditarContratanteMultiplaMensal(contratanteTela, _usuarioLogado);

            Assert.True(art.EhValido, art.ObterMensagensPorExtenso());
            Assert.AreEqual(contratanteTela.ObraServicoArtMultiplaMensal.TipoDocumentoValorID, art.Contratantes.First().ObraServicoArtMultiplaMensal.TipoDocumentoValorID);
            Assert.AreEqual(contratanteTela.ObraServicoArtMultiplaMensal.NumeroDocumento, art.Contratantes.First().ObraServicoArtMultiplaMensal.NumeroDocumento);
            Assert.AreEqual(contratanteTela.ObraServicoArtMultiplaMensal.ValorContrato, art.Contratantes.First().ObraServicoArtMultiplaMensal.ValorContrato);
            Assert.AreEqual(contratanteTela.ObraServicoArtMultiplaMensal.TipoAcaoInstitucionalValorID, art.Contratantes.First().ObraServicoArtMultiplaMensal.TipoAcaoInstitucionalValorID);
            Assert.AreEqual(contratanteTela.ObraServicoArtMultiplaMensal.NumeroConvenio, art.Contratantes.First().ObraServicoArtMultiplaMensal.NumeroConvenio);
            Assert.AreEqual(contratanteTela.ObraServicoArtMultiplaMensal.DataInicio, art.Contratantes.First().ObraServicoArtMultiplaMensal.DataInicio);
            Assert.AreEqual(contratanteTela.ObraServicoArtMultiplaMensal.PrevisaoTermino, art.Contratantes.First().ObraServicoArtMultiplaMensal.PrevisaoTermino);
            Assert.AreEqual(contratanteTela.CpfCnpjContratante, art.Contratantes.First().CpfCnpjContratante);
            Assert.AreEqual(contratanteTela.NomeContratante, art.Contratantes.First().NomeContratante);
            Assert.AreEqual(contratanteTela.TipoContratanteValorID, art.Contratantes.First().TipoContratanteValorID);
            Assert.AreEqual(contratanteTela.EnderecoArt.PaisID, art.Contratantes.First().EnderecoArt.PaisID);
            Assert.AreEqual(contratanteTela.EnderecoArt.Cep, art.Contratantes.First().EnderecoArt.Cep);
            Assert.AreEqual(contratanteTela.EnderecoArt.Logradouro, art.Contratantes.First().EnderecoArt.Logradouro);
            Assert.AreEqual(contratanteTela.EnderecoArt.Bairro, art.Contratantes.First().EnderecoArt.Bairro);
            Assert.AreEqual(contratanteTela.EnderecoArt.Numero, art.Contratantes.First().EnderecoArt.Numero);
            Assert.AreEqual(contratanteTela.EnderecoArt.Cidade, art.Contratantes.First().EnderecoArt.Cidade);
            Assert.AreEqual(contratanteTela.EnderecoArt.MunicipioID, art.Contratantes.First().EnderecoArt.MunicipioID);
            Assert.AreEqual(contratanteTela.EnderecoArt.Estado, art.Contratantes.First().EnderecoArt.Estado);
            Assert.AreEqual(contratanteTela.EnderecoArt.Complemento, art.Contratantes.First().EnderecoArt.Complemento);
            Assert.AreEqual(contratanteTela.EnderecoArt.CoordenadaGeografica?.Latitude, art.Contratantes.First().EnderecoArt.CoordenadaGeografica?.Latitude);
            Assert.AreEqual(contratanteTela.EnderecoArt.CoordenadaGeografica?.Longitude, art.Contratantes.First().EnderecoArt.CoordenadaGeografica?.Longitude);
            Assert.AreEqual(contratanteTela.EnderecoArt.CoordenadaGeografica?.TipoPosicaoGeograficaLatitudeValorID, art.Contratantes.First().EnderecoArt.CoordenadaGeografica?.TipoPosicaoGeograficaLatitudeValorID);
            Assert.AreEqual(contratanteTela.EnderecoArt.CoordenadaGeografica?.TipoPosicaoGeograficaLongitudeValorID, art.Contratantes.First().EnderecoArt.CoordenadaGeografica?.TipoPosicaoGeograficaLongitudeValorID);
        }

        [Test]
        public void Dado_Adicionar_Ou_Editar_Contratante_Multipla_Mensal_Realizado_Em_Que_A_ART_Já_Possua_Contratante_Os_Dados_Do_Contratante_Deve_Corresponder_Ao_Informado_Pelo_Profissional()
        {
            var art = ArtMultiplaMensalValidaParaContinuarEmissao();
            var contratante = ContratanteArtMultiplaMensalTela();
            contratante.ContratanteArtID = 1574;
            art.Contratantes.Add(contratante);
            var contratanteTela = ContratanteArtMultiplaMensalTela();
            contratanteTela.ContratanteArtID = contratante.ContratanteArtID;
            contratanteTela.TipoContratanteValorID = ETipoContratante.PESSOA_FÍSICA;
            contratanteTela.CpfCnpjContratante = "88286937384";
            contratanteTela.NomeContratante = "Nome Contratante Edição";
            contratanteTela.ObraServicoArtMultiplaMensal.TipoDocumentoValorID = ETipoDocumento.RENAVAM;
            contratanteTela.ObraServicoArtMultiplaMensal.NumeroDocumento = "15975325871";
            contratanteTela.ObraServicoArtMultiplaMensal.ValorContrato = 147852;
            contratanteTela.ObraServicoArtMultiplaMensal.DataInicio = Today.AddDays(-10);
            contratanteTela.ObraServicoArtMultiplaMensal.PrevisaoTermino = Today.AddDays(10);

            art.AdicionarOuEditarContratanteMultiplaMensal(contratanteTela, _usuarioLogado);

            Assert.True(art.EhValido, art.ObterMensagensPorExtenso());
            Assert.AreEqual(contratanteTela.ObraServicoArtMultiplaMensal.TipoDocumentoValorID, art.Contratantes.First().ObraServicoArtMultiplaMensal.TipoDocumentoValorID);
            Assert.AreEqual(contratanteTela.ObraServicoArtMultiplaMensal.NumeroDocumento, art.Contratantes.First().ObraServicoArtMultiplaMensal.NumeroDocumento);
            Assert.AreEqual(contratanteTela.ObraServicoArtMultiplaMensal.ValorContrato, art.Contratantes.First().ObraServicoArtMultiplaMensal.ValorContrato);
            Assert.AreEqual(contratanteTela.ObraServicoArtMultiplaMensal.TipoAcaoInstitucionalValorID, art.Contratantes.First().ObraServicoArtMultiplaMensal.TipoAcaoInstitucionalValorID);
            Assert.AreEqual(contratanteTela.ObraServicoArtMultiplaMensal.NumeroConvenio, art.Contratantes.First().ObraServicoArtMultiplaMensal.NumeroConvenio);
            Assert.AreEqual(contratanteTela.ObraServicoArtMultiplaMensal.DataInicio, art.Contratantes.First().ObraServicoArtMultiplaMensal.DataInicio);
            Assert.AreEqual(contratanteTela.ObraServicoArtMultiplaMensal.PrevisaoTermino, art.Contratantes.First().ObraServicoArtMultiplaMensal.PrevisaoTermino);
            Assert.AreEqual(contratanteTela.CpfCnpjContratante, art.Contratantes.First().CpfCnpjContratante);
            Assert.AreEqual(contratanteTela.NomeContratante, art.Contratantes.First().NomeContratante);
            Assert.AreEqual(contratanteTela.TipoContratanteValorID, art.Contratantes.First().TipoContratanteValorID);
            Assert.AreEqual(contratante.EnderecoArt.PaisID, art.Contratantes.First().EnderecoArt.PaisID);
            Assert.AreEqual(contratante.EnderecoArt.Cep, art.Contratantes.First().EnderecoArt.Cep);
            Assert.AreEqual(contratante.EnderecoArt.Logradouro, art.Contratantes.First().EnderecoArt.Logradouro);
            Assert.AreEqual(contratante.EnderecoArt.Bairro, art.Contratantes.First().EnderecoArt.Bairro);
            Assert.AreEqual(contratante.EnderecoArt.Numero, art.Contratantes.First().EnderecoArt.Numero);
            Assert.AreEqual(contratante.EnderecoArt.Cidade, art.Contratantes.First().EnderecoArt.Cidade);
            Assert.AreEqual(contratante.EnderecoArt.MunicipioID, art.Contratantes.First().EnderecoArt.MunicipioID);
            Assert.AreEqual(contratante.EnderecoArt.Estado, art.Contratantes.First().EnderecoArt.Estado);
            Assert.AreEqual(contratante.EnderecoArt.Complemento, art.Contratantes.First().EnderecoArt.Complemento);
            Assert.AreEqual(contratante.EnderecoArt.CoordenadaGeografica?.Latitude, art.Contratantes.First().EnderecoArt.CoordenadaGeografica?.Latitude);
            Assert.AreEqual(contratante.EnderecoArt.CoordenadaGeografica?.Longitude, art.Contratantes.First().EnderecoArt.CoordenadaGeografica?.Longitude);
            Assert.AreEqual(contratante.EnderecoArt.CoordenadaGeografica?.TipoPosicaoGeograficaLatitudeValorID, art.Contratantes.First().EnderecoArt.CoordenadaGeografica?.TipoPosicaoGeograficaLatitudeValorID);
            Assert.AreEqual(contratante.EnderecoArt.CoordenadaGeografica?.TipoPosicaoGeograficaLongitudeValorID, art.Contratantes.First().EnderecoArt.CoordenadaGeografica?.TipoPosicaoGeograficaLongitudeValorID);
        }

        [Test]
        public void Dado_Remover_Contratante_Multipla_Mensal_Em_Que_A_Situação_Da_ART_Não_Seja_Pendente_Deve_Retornar_Quebra_De_Regra()
        {
            var art = ArtMultiplaMensalValidaParaContinuarEmissao();
            var contratante = ContratanteArtMultiplaMensalTela();
            contratante.ContratanteArtID = 1574;
            art.Contratantes.Add(contratante);
            art.SituacaoValorID = ESituacaoART.ATIVA;

            art.RemoverContratanteMultiplaMensal(contratante.ContratanteArtID, _usuarioLogado);

            Assert.False(art.EhValido, art.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Remover_Contratante_Multipla_Mensal_Em_Que_O_Profissional_Não_Esteja_Ativo_Deve_Retornar_Quebra_De_Regra()
        {
            var art = ArtMultiplaMensalValidaParaContinuarEmissao();
            var contratante = ContratanteArtMultiplaMensalTela();
            contratante.ContratanteArtID = 1574;
            art.Contratantes.Add(contratante);
            art.Profissional.SituacaoProfissionalValorID = ESituacaoProfissionalSistema.INATIVO;

            art.RemoverContratanteMultiplaMensal(contratante.ContratanteArtID, _usuarioLogado);

            Assert.False(art.EhValido, art.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Remover_Contratante_Multipla_Mensal_Em_Que_O_Profissional_Não_Possua_RNP_Deve_Retornar_Quebra_De_Regra()
        {
            var art = ArtMultiplaMensalValidaParaContinuarEmissao();
            var contratante = ContratanteArtMultiplaMensalTela();
            contratante.ContratanteArtID = 1574;
            art.Contratantes.Add(contratante);
            art.Profissional.RegistroNacionalProfissional = null;

            art.RemoverContratanteMultiplaMensal(contratante.ContratanteArtID, _usuarioLogado);

            Assert.False(art.EhValido, art.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Remover_Contratante_Multipla_Mensal_Em_Que_A_ART_Não_Pertença_Ao_Profissional_Deve_Retornar_Quebra_De_Regra()
        {
            var art = ArtMultiplaMensalValidaParaContinuarEmissao();
            var contratante = ContratanteArtMultiplaMensalTela();
            contratante.ContratanteArtID = 1574;
            art.Contratantes.Add(contratante);
            art.ProfissionalID++;

            art.RemoverContratanteMultiplaMensal(contratante.ContratanteArtID, _usuarioLogado);

            Assert.False(art.EhValido, art.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Remover_Contratante_Multipla_Mensal_Em_Que_A_ART_Não_Seja_De_Multipla_Mensal_Deve_Retornar_Quebra_De_Regra()
        {
            var art = ArtMultiplaMensalValidaParaContinuarEmissao();
            var contratante = ContratanteArtMultiplaMensalTela();
            contratante.ContratanteArtID = 1574;
            art.Contratantes.Add(contratante);
            art.TipoArtValorID = ETipoArt.OBRA_SERVIÇO;

            art.RemoverContratanteMultiplaMensal(contratante.ContratanteArtID, _usuarioLogado);

            Assert.False(art.EhValido, art.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Remover_Contratante_Multipla_Mensal_Em_Que_A_ART_Não_Possua_O_Contratante_Informado_Deve_Retornar_Quebra_De_Regra()
        {
            var art = ArtMultiplaMensalValidaParaContinuarEmissao();

            art.RemoverContratanteMultiplaMensal(157, _usuarioLogado);

            Assert.False(art.EhValido, art.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Remover_Contratante_Multipla_Mensal_Realizado_O_Contratante_Deve_Estar_Marcado_Para_Ser_Excluído()
        {
            var art = ArtMultiplaMensalValidaParaContinuarEmissao();
            var contratante = ContratanteArtMultiplaMensalTela();
            contratante.ContratanteArtID = 1574;
            art.Contratantes.Add(contratante);

            art.RemoverContratanteMultiplaMensal(contratante.ContratanteArtID, _usuarioLogado);

            Assert.True(art.EhValido, art.ObterMensagensPorExtenso());
            Assert.True(contratante.DeveExcluir());
        }

        [Test]
        public void Dado_Informar_Contratante_Multipla_Mensal_Em_Que_A_Situação_Da_ART_Não_Seja_Pendente_Deve_Retornar_Quebra_De_Regra()
        {
            var art = ArtMultiplaMensalValidaParaContinuarEmissao();
            var contratante = ContratanteArtMultiplaMensalTela();
            contratante.ContratanteArtID = 1574;
            art.Contratantes.Add(contratante);
            art.SituacaoValorID = ESituacaoART.ATIVA;

            art.InformarContratanteMultiplaMensal(_usuarioLogado);

            Assert.False(art.EhValido, art.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Informar_Contratante_Multipla_Mensal_Em_Que_O_Profissional_Não_Esteja_Ativo_Deve_Retornar_Quebra_De_Regra()
        {
            var art = ArtMultiplaMensalValidaParaContinuarEmissao();
            var contratante = ContratanteArtMultiplaMensalTela();
            contratante.ContratanteArtID = 1574;
            art.Contratantes.Add(contratante);
            art.Profissional.SituacaoProfissionalValorID = ESituacaoProfissionalSistema.INATIVO;

            art.InformarContratanteMultiplaMensal(_usuarioLogado);

            Assert.False(art.EhValido, art.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Informar_Contratante_Multipla_Mensal_Em_Que_O_Profissional_Não_Possua_RNP_Deve_Retornar_Quebra_De_Regra()
        {
            var art = ArtMultiplaMensalValidaParaContinuarEmissao();
            var contratante = ContratanteArtMultiplaMensalTela();
            contratante.ContratanteArtID = 1574;
            art.Contratantes.Add(contratante);
            art.Profissional.RegistroNacionalProfissional = null;

            art.InformarContratanteMultiplaMensal(_usuarioLogado);

            Assert.False(art.EhValido, art.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Informar_Contratante_Multipla_Mensal_Em_Que_A_ART_Não_Pertença_Ao_Profissional_Deve_Retornar_Quebra_De_Regra()
        {
            var art = ArtMultiplaMensalValidaParaContinuarEmissao();
            var contratante = ContratanteArtMultiplaMensalTela();
            contratante.ContratanteArtID = 1574;
            art.Contratantes.Add(contratante);
            art.ProfissionalID++;

            art.InformarContratanteMultiplaMensal(_usuarioLogado);

            Assert.False(art.EhValido, art.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Informar_Contratante_Multipla_Mensal_Em_Que_A_ART_Não_Seja_De_Multipla_Mensal_Deve_Retornar_Quebra_De_Regra()
        {
            var art = ArtMultiplaMensalValidaParaContinuarEmissao();
            var contratante = ContratanteArtMultiplaMensalTela();
            contratante.ContratanteArtID = 1574;
            art.Contratantes.Add(contratante);
            art.TipoArtValorID = ETipoArt.OBRA_SERVIÇO;

            art.InformarContratanteMultiplaMensal(_usuarioLogado);

            Assert.False(art.EhValido, art.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Informar_Contratante_Multipla_Mensal_Em_Que_A_ART_Não_Possua_O_Contratante_Informado_Deve_Retornar_Quebra_De_Regra()
        {
            var art = ArtMultiplaMensalValidaParaContinuarEmissao();

            art.InformarContratanteMultiplaMensal(_usuarioLogado);

            Assert.False(art.EhValido, art.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Informar_Contratante_Multipla_Mensal_Realizado_O_Passo_Atual_Deve_Ser_Passo_3_Contratantes()
        {
            var art = ArtMultiplaMensalValidaParaContinuarEmissao();
            var contratante = ContratanteArtMultiplaMensalTela();
            contratante.ContratanteArtID = 1574;
            art.Contratantes.Add(contratante);

            art.InformarContratanteMultiplaMensal(_usuarioLogado);

            Assert.True(art.EhValido, art.ObterMensagensPorExtenso());
            Assert.True(art.PassoAtual.HasValue);
            Assert.False(string.IsNullOrWhiteSpace(art.PassoAtualDescricao));
            Assert.AreEqual(EPassoArtMultiplaMensal.Passo_3________Contratantes, (EPassoArtMultiplaMensal)art.PassoAtual);
            Assert.AreEqual(EPassoArtMultiplaMensal.Passo_3________Contratantes.Descricao(), art.PassoAtualDescricao);
        }

        [Test]
        public void Dado_Informar_Contratante_Multipla_Mensal_Realizado_O_Maior_Passo_Deve_Ser_Passo_3_Contratantes()
        {
            var art = ArtMultiplaMensalValidaParaContinuarEmissao();
            var contratante = ContratanteArtMultiplaMensalTela();
            contratante.ContratanteArtID = 1574;
            art.Contratantes.Add(contratante);

            art.InformarContratanteMultiplaMensal(_usuarioLogado);

            Assert.True(art.EhValido, art.ObterMensagensPorExtenso());
            Assert.True(art.MaiorPasso.HasValue);
            Assert.False(string.IsNullOrWhiteSpace(art.MaiorPassoDescricao));
            Assert.AreEqual(EPassoArtMultiplaMensal.Passo_3________Contratantes, (EPassoArtMultiplaMensal)art.MaiorPasso);
            Assert.AreEqual(EPassoArtMultiplaMensal.Passo_3________Contratantes.Descricao(), art.MaiorPassoDescricao);
        }

        [Test]
        public void Dado_Informar_Contratante_Multipla_Mensal_Realizado_Em_Que_O_Maior_Passo_Seja_Maior_Que_O_Passo_3_Contratantes_O_Maior_Passo_Não_Deve_Ser_Alterado()
        {
            var art = ArtMultiplaMensalValidaParaContinuarEmissao();
            var contratante = ContratanteArtMultiplaMensalTela();
            contratante.ContratanteArtID = 1574;
            art.Contratantes.Add(contratante);
            art.MaiorPasso = (int)EPassoArtMultiplaMensal.Passo_4________Quantidades_para_as_Atividades;
            art.MaiorPassoDescricao = EPassoArtMultiplaMensal.Passo_4________Quantidades_para_as_Atividades.Descricao();
            var maiorPasso = art.MaiorPasso;
            var maiorPassoDescricao = art.MaiorPassoDescricao;

            art.InformarContratanteMultiplaMensal(_usuarioLogado);

            Assert.True(art.EhValido, art.ObterMensagensPorExtenso());
            Assert.True(art.MaiorPasso.HasValue);
            Assert.False(string.IsNullOrWhiteSpace(art.MaiorPassoDescricao));
            Assert.AreEqual(maiorPasso, art.MaiorPasso);
            Assert.AreEqual(maiorPassoDescricao, art.MaiorPassoDescricao);
        }

        [Test]
        public void Dado_Adicionar_Quantidade_Atividade_Contratante_Multipla_Mensal_Em_Que_A_Situação_Da_ART_Não_Seja_Pendente_Deve_Retornar_Quebra_De_Regra()
        {
            var art = ArtMultiplaMensalValidaParaAdicionarQuantidadeAtividade();
            art.SituacaoValorID = ESituacaoART.ATIVA;

            art.AdicionarQuantidadeAtividadeContratanteMultiplaMensal(AdicionarQuantidadeAtividadeContratanteTela(), _usuarioLogado);

            Assert.False(art.EhValido, art.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Adicionar_Quantidade_Atividade_Contratante_Multipla_Mensal_Em_Que_O_Profissional_Não_Esteja_Ativo_Deve_Retornar_Quebra_De_Regra()
        {
            var art = ArtMultiplaMensalValidaParaAdicionarQuantidadeAtividade();
            art.Profissional.SituacaoProfissionalValorID = ESituacaoProfissionalSistema.INATIVO;

            art.AdicionarQuantidadeAtividadeContratanteMultiplaMensal(AdicionarQuantidadeAtividadeContratanteTela(), _usuarioLogado);

            Assert.False(art.EhValido, art.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Adicionar_Quantidade_Atividade_Contratante_Multipla_Mensal_Em_Que_O_Profissional_Não_Possua_RNP_Deve_Retornar_Quebra_De_Regra()
        {
            var art = ArtMultiplaMensalValidaParaAdicionarQuantidadeAtividade();
            art.Profissional.RegistroNacionalProfissional = null;

            art.AdicionarQuantidadeAtividadeContratanteMultiplaMensal(AdicionarQuantidadeAtividadeContratanteTela(), _usuarioLogado);

            Assert.False(art.EhValido, art.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Adicionar_Quantidade_Atividade_Contratante_Multipla_Mensal_Em_Que_A_ART_Não_Pertença_Ao_Profissional_Deve_Retornar_Quebra_De_Regra()
        {
            var art = ArtMultiplaMensalValidaParaAdicionarQuantidadeAtividade();
            art.ProfissionalID++;

            art.AdicionarQuantidadeAtividadeContratanteMultiplaMensal(AdicionarQuantidadeAtividadeContratanteTela(), _usuarioLogado);

            Assert.False(art.EhValido, art.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Adicionar_Quantidade_Atividade_Contratante_Multipla_Mensal_Em_Que_A_ART_Não_Seja_De_Multipla_Mensal_Deve_Retornar_Quebra_De_Regra()
        {
            var art = ArtMultiplaMensalValidaParaAdicionarQuantidadeAtividade();
            art.TipoArtValorID = ETipoArt.OBRA_SERVIÇO;

            art.AdicionarQuantidadeAtividadeContratanteMultiplaMensal(AdicionarQuantidadeAtividadeContratanteTela(), _usuarioLogado);

            Assert.False(art.EhValido, art.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Adicionar_Quantidade_Atividade_Contratante_Multipla_Mensal_Em_Que_Não_Exista_O_Contratante_Informado_Deve_Retornar_Quebra_De_Regra()
        {
            var art = ArtMultiplaMensalValidaParaAdicionarQuantidadeAtividade();
            art.Contratantes.Clear();

            art.AdicionarQuantidadeAtividadeContratanteMultiplaMensal(AdicionarQuantidadeAtividadeContratanteTela(), _usuarioLogado);

            Assert.False(art.EhValido, art.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Adicionar_Quantidade_Atividade_Contratante_Multipla_Mensal_Em_Que_Nenhuma_Quantidade_Seja_Informada_Deve_Retornar_Quebra_De_Regra()
        {
            var art = ArtMultiplaMensalValidaParaAdicionarQuantidadeAtividade();
            var quantidadeTela = AdicionarQuantidadeAtividadeContratanteTela();
            quantidadeTela.QuantidadeAtividades.Clear();

            art.AdicionarQuantidadeAtividadeContratanteMultiplaMensal(quantidadeTela, _usuarioLogado);

            Assert.False(art.EhValido, art.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Adicionar_Quantidade_Atividade_Contratante_Multipla_Mensal_Realizada_O_Contratante_Deve_Possuir_Quantidade_Informada_De_Acordo_Com_O_Informado_Pelo_Profissional()
        {
            var art = ArtMultiplaMensalValidaParaAdicionarQuantidadeAtividade();
            var quantidadeTela = AdicionarQuantidadeAtividadeContratanteTela();

            art.AdicionarQuantidadeAtividadeContratanteMultiplaMensal(quantidadeTela, _usuarioLogado);

            Assert.True(art.EhValido, art.ObterMensagensPorExtenso());
            Assert.True(art.Contratantes.Any(c => c.ContratanteArtID == quantidadeTela.ContratanteArtID && quantidadeTela.QuantidadeAtividades.All(qtd => c.QuantidadeAtividades.Any(x => x.AtividadeTecnicaArtID == qtd.AtividadeTecnicaArtID && x.Quantidade == qtd.Quantidade))));
        }

        [Test]
        public void Dado_Adicionar_Quantidade_Atividade_Contratante_Multipla_Mensal_Realizada_Em_Que_O_Contratante_Já_Possua_Quantidade_Anterior_Informada_A_Mesma_Deve_Ser_Marcada_Para_Ser_Excluída()
        {
            var art = ArtMultiplaMensalValidaParaAdicionarQuantidadeAtividade();
            var quantidadeTela = AdicionarQuantidadeAtividadeContratanteTela();
            var quantidade = ArtQuantidadeAtividadeContratanteBuilder
                .CriarUmaNovaArtQuantidadeAtividadeContratante()
                .ComQuantidade(40)
                .ComAtividadeTecnicaArt(art.AtividadesTecnicas.First())
                .Criar();
            art.Contratantes.First(c => c.ContratanteArtID == quantidadeTela.ContratanteArtID).QuantidadeAtividades.Add(quantidade);

            art.AdicionarQuantidadeAtividadeContratanteMultiplaMensal(AdicionarQuantidadeAtividadeContratanteTela(), _usuarioLogado);

            Assert.True(art.EhValido, art.ObterMensagensPorExtenso());
            Assert.True(art.Contratantes.Any(c => c.ContratanteArtID == quantidadeTela.ContratanteArtID && c.QuantidadeAtividades.Any(a => a.DeveExcluir())));
        }

        [Test]
        public void Dado_Informar_Quantidade_Atividade_Contratante_Multipla_Mensal_Em_Que_A_Situação_Da_ART_Não_Seja_Pendente_Deve_Retornar_Quebra_De_Regra()
        {
            var art = ArtMultiplaMensalValidaParaInformarQuantidadeAtividade();
            art.SituacaoValorID = ESituacaoART.ATIVA;

            art.InformarQuantidadeAtividadeMultiplaMensal(_usuarioLogado);

            Assert.False(art.EhValido, art.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Informar_Quantidade_Atividade_Contratante_Multipla_Mensal_Em_Que_O_Profissional_Não_Esteja_Ativo_Deve_Retornar_Quebra_De_Regra()
        {
            var art = ArtMultiplaMensalValidaParaInformarQuantidadeAtividade();
            art.Profissional.SituacaoProfissionalValorID = ESituacaoProfissionalSistema.INATIVO;

            art.InformarQuantidadeAtividadeMultiplaMensal(_usuarioLogado);

            Assert.False(art.EhValido, art.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Informar_Quantidade_Atividade_Contratante_Multipla_Mensal_Em_Que_O_Profissional_Não_Possua_RNP_Deve_Retornar_Quebra_De_Regra()
        {
            var art = ArtMultiplaMensalValidaParaInformarQuantidadeAtividade();
            art.Profissional.RegistroNacionalProfissional = null;

            art.InformarQuantidadeAtividadeMultiplaMensal(_usuarioLogado);

            Assert.False(art.EhValido, art.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Informar_Quantidade_Atividade_Contratante_Multipla_Mensal_Em_Que_A_ART_Não_Pertença_Ao_Profissional_Deve_Retornar_Quebra_De_Regra()
        {
            var art = ArtMultiplaMensalValidaParaInformarQuantidadeAtividade();
            art.ProfissionalID++;

            art.InformarQuantidadeAtividadeMultiplaMensal(_usuarioLogado);

            Assert.False(art.EhValido, art.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Informar_Quantidade_Atividade_Contratante_Multipla_Mensal_Em_Que_A_ART_Não_Seja_De_Multipla_Mensal_Deve_Retornar_Quebra_De_Regra()
        {
            var art = ArtMultiplaMensalValidaParaInformarQuantidadeAtividade();
            art.TipoArtValorID = ETipoArt.OBRA_SERVIÇO;

            art.InformarQuantidadeAtividadeMultiplaMensal(_usuarioLogado);

            Assert.False(art.EhValido, art.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Informar_Quantidade_Atividade_Contratante_Multipla_Mensal_Em_Que_A_ART_Não_Possua_O_Contratante_Informado_Deve_Retornar_Quebra_De_Regra()
        {
            var art = ArtMultiplaMensalValidaParaInformarQuantidadeAtividade();
            art.Contratantes.Clear();

            art.InformarQuantidadeAtividadeMultiplaMensal(_usuarioLogado);

            Assert.False(art.EhValido, art.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Informar_Quantidade_Atividade_Contratante_Multipla_Mensal_Em_Que_A_ART_Não_Possua_Atividade_Técnica_Informada_Deve_Retornar_Quebra_De_Regra()
        {
            var art = ArtMultiplaMensalValidaParaInformarQuantidadeAtividade();
            art.AtividadesTecnicas.Clear();

            art.InformarQuantidadeAtividadeMultiplaMensal(_usuarioLogado);

            Assert.False(art.EhValido, art.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Informar_Quantidade_Atividade_Contratante_Multipla_Mensal_Em_Que_Possua_Contratante_Sem_Quantidade_Para_Todas_As_Atividades_Técnicas_Deve_Retornar_Quebra_De_Regra()
        {
            var art = ArtMultiplaMensalValidaParaInformarQuantidadeAtividade();
            var atividade = AtividadeTecnicaArtBuilder
                .CriarUmaNovAtividadeTecnicaArt()
                .ComAtividadeTecnicaArtID(100)
                .ComArt(art)
                .Criar();
            art.AtividadesTecnicas.Add(atividade);

            art.InformarQuantidadeAtividadeMultiplaMensal(_usuarioLogado);

            Assert.False(art.EhValido, art.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Informar_Quantidade_Atividade_Contratante_Multipla_Mensal_Realizado_O_Passo_Atual_Deve_Ser_Passo_4_Quantidade_Para_Atividades()
        {
            var art = ArtMultiplaMensalValidaParaInformarQuantidadeAtividade();

            art.InformarQuantidadeAtividadeMultiplaMensal(_usuarioLogado);

            Assert.True(art.EhValido, art.ObterMensagensPorExtenso());
            Assert.True(art.PassoAtual.HasValue);
            Assert.False(string.IsNullOrWhiteSpace(art.PassoAtualDescricao));
            Assert.AreEqual(EPassoArtMultiplaMensal.Passo_4________Quantidades_para_as_Atividades, (EPassoArtMultiplaMensal)art.PassoAtual);
            Assert.AreEqual(EPassoArtMultiplaMensal.Passo_4________Quantidades_para_as_Atividades.Descricao(), art.PassoAtualDescricao);
        }

        [Test]
        public void Dado_Informar_Quantidade_Atividade_Contratante_Multipla_Mensal_Realizado_O_Maior_Passo_Deve_Ser_Passo_4_Quantidade_Para_Atividades()
        {
            var art = ArtMultiplaMensalValidaParaInformarQuantidadeAtividade();

            art.InformarQuantidadeAtividadeMultiplaMensal(_usuarioLogado);

            Assert.True(art.EhValido, art.ObterMensagensPorExtenso());
            Assert.True(art.MaiorPasso.HasValue);
            Assert.False(string.IsNullOrWhiteSpace(art.MaiorPassoDescricao));
            Assert.AreEqual(EPassoArtMultiplaMensal.Passo_4________Quantidades_para_as_Atividades, (EPassoArtMultiplaMensal)art.MaiorPasso);
            Assert.AreEqual(EPassoArtMultiplaMensal.Passo_4________Quantidades_para_as_Atividades.Descricao(), art.MaiorPassoDescricao);
        }

        [Test]
        public void Dado_Informar_Quantidade_Atividade_Contratante_Multipla_Mensal_Realizado_Em_Que_O_Maior_Passo_Seja_Maior_Que_O_Passo_4_Quantidade_Para_Atividades_O_Maior_Passo_Não_Deve_Ser_Alterado()
        {
            var art = ArtMultiplaMensalValidaParaInformarQuantidadeAtividade();
            art.MaiorPasso = (int)EPassoArtMultiplaMensal.Passo_5________Observação_______Entidade_Classe_______Declaração_Lei_9__________307__96_e_Decreto_5__________296__04;
            art.MaiorPassoDescricao = EPassoArtMultiplaMensal.Passo_5________Observação_______Entidade_Classe_______Declaração_Lei_9__________307__96_e_Decreto_5__________296__04.Descricao();
            var maiorPasso = art.MaiorPasso;
            var maiorPassoDescricao = art.MaiorPassoDescricao;

            art.InformarQuantidadeAtividadeMultiplaMensal(_usuarioLogado);

            Assert.True(art.EhValido, art.ObterMensagensPorExtenso());
            Assert.True(art.MaiorPasso.HasValue);
            Assert.False(string.IsNullOrWhiteSpace(art.MaiorPassoDescricao));
            Assert.AreEqual(maiorPasso, art.MaiorPasso);
            Assert.AreEqual(maiorPassoDescricao, art.MaiorPassoDescricao);
        }

        private ContratanteArt ContratanteArtMultiplaMensalTela()
        {
            var unidadeFederativa = UnidadeFederativaBuilder
                .CriarUmaNovaUnidadeFederativa()
                .ComUf(EUF.MS.Descricao())
                .ComUnidadeFederativaID((int)EUF.MS)
                .Criar();
            var municipio = MunicipioBuilder
                .CriarUmNovoMunicipio()
                .ComMunicipioID(100)
                .ComNome("Município")
                .ComUnidadeFederativa(unidadeFederativa)
                .Criar();
            var endereco = EnderecoArtBuilder
                .CriarUmNovoEndereco()
                .ComNumero("123")
                .ComBairro("Bairro")
                .ComCep("79072246")
                .ComLogradouro("Logradouro")
                .ComMunicipio(municipio)
                .ComPaisID((int)EPais.Brasil)
                .Criar();
            var pessoa = PessoaBuilder
                .CriarUmaNovaPessoa()
                .ComPessoaID(_usuarioLogado.PessoaID)
                .ComCpfCnpj("94235276808")
                .ComEmail("email@gmail.com")
                .ComNome("Nome")
                .ComSituacao(ESituacaoPessoa.ATIVO)
                .ComEnderecoDeCorrespondecia()
                .Criar();
            var pessoaFisica = PessoaFisicaBuilder
                .CriarUmaNovaPessoaFisica()
                .ComDataEmissaoRG(Today.AddYears(-50))
                .ComDataNascimento(Today.AddYears(-60))
                .ComEstadoCivil(ETipoEstadoCivil.SOLTEIRO)
                .ComFatorRH(EFatorRH.POSITIVO)
                .ComMunicipioEleitoralID(1)
                .ComMunicipioNaturalidadeID(1)
                .ComNaturalidade("Naturalidade")
                .ComNomeMae("Nome mãe")
                .ComNomePai("Nome pai")
                .ComNumeroTituloEleitoral("663311781902")
                .ComOrgaoEmissorID(1)
                .ComPaisNacionalidade(EPais.Brasil)
                .ComPaisNaturalidade(EPais.Brasil)
                .ComRg("139118871")
                .ComSecaoEleitoral(048)
                .ComSexo(ETipoSexo.MASCULINO)
                .ComTipoNecessidadeEspecial(ETipoNecessidadeEspecial.NENHUMA)
                .ComTipoSanguineo(ETipoSanguineo.O)
                .ComUfRG(EUF.MS)
                .ComZonaEleitoral(123)
                .ComPessoa(pessoa)
                .Criar();
            var profissionalSistema = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComPessoaID(_usuarioLogado.PessoaID)
                .ComSituacao(ESituacaoProfissionalSistema.ATIVO)
                .ComTipoProfissional(ETipoProfissional.Registro)
                .ComNumeroDeRegistro("123456")
                .ComPontuacao(10)
                .ComUfRegistro(EUF.MS)
                .ComRegistroNacionalProfissional("123456")
                .ComTituloSuperiorDefinitivoValido()
                .ComTituloTecnicoDefinitivoValido()
                .ComTituloQueEmiteRA()
                .ComAnuidadeDoExercicioQuitada(Today.Year, 600, ETipoCriterioCobrancaAnuidadeProfissional.Anuidade_PF________Nível_Superior)
                .AdicionarPessoaFisica(pessoaFisica)
                .Criar();
            var art = ArtBuilder
                .CriarUmaNovaArt()
                .ComProfissional(profissionalSistema)
                .Criar();
            var contratante = ContratanteArtBuilder
                .CriarUmNovoContratante()
                .ComArt(art)
                .Criar();
            art.Contratantes.Add(contratante);
            var multiplaMensal = ObraServicoArtMultiplaMensalBuilder
                .CriarUmaNovaArtDeObraServico()
                .ComTipoDocumento(ETipoDocumento.CONTRATO)
                .ComNumeroDocumento("123456")
                .ComValorContrato(1000)
                .ComDataInicio(Today.AddDays(-1))
                .ComPrevisaoTermino(Today.AddDays(5))
                .ComContratante(contratante)
                .Criar();
            return ContratanteArtBuilder
                .CriarUmNovoContratante()
                .ComArtID(10)
                .ComCpfCnpjContratante("55481011000122")
                .ComNomeContratante("Nome Contratante")
                .ComTipoContratante(ETipoContratante.PESSOA_JURÍDICA_DE_DIREITO_PRIVADO)
                .ComMultiplaMensal(multiplaMensal)
                .ComEndereco(endereco)
                .Criar();
        }
        private Art ArtMultiplaMensalValidaParaContinuarEmissao()
        {
            var art = ArtValidaParaContinuarEmissao();
            art.TipoArtValorID = ETipoArt.MULTIPLA_MENSAL;
            return art;
        }
        private Art ArtMultiplaMensalValidaParaAdicionarQuantidadeAtividade()
        {
            var art = ArtValidaParaContinuarEmissao();
            art.TipoArtValorID = ETipoArt.MULTIPLA_MENSAL;
            var atividade = AtividadeTecnicaArtBuilder
                .CriarUmaNovAtividadeTecnicaArt()
                .ComAtividadeTecnicaArtID(10)
                .ComArt(art)
                .Criar();
            var contratante = ContratanteArtMultiplaMensalTela();
            contratante.Art = art;
            contratante.ArtID = art.ArtID;
            contratante.ContratanteArtID = 1574;

            art.Contratantes.Add(contratante);
            art.AtividadesTecnicas.Add(atividade);
            return art;
        }
        private ContratanteArt AdicionarQuantidadeAtividadeContratanteTela()
        {
            var quantidade = ArtQuantidadeAtividadeContratanteBuilder
                .CriarUmaNovaArtQuantidadeAtividadeContratante()
                .ComQuantidade(10)
                .ComAtividadeTecnicaArt(ArtMultiplaMensalValidaParaAdicionarQuantidadeAtividade().AtividadesTecnicas.First())
                .Criar();
            return ContratanteArtBuilder
                .CriarUmNovoContratante()
                .ComContratanteArtID(ArtMultiplaMensalValidaParaAdicionarQuantidadeAtividade().Contratantes.First().ContratanteArtID)
                .AdicionarQuantidadeAtividade(quantidade)
                .Criar();
        }
        private Art ArtMultiplaMensalValidaParaInformarQuantidadeAtividade()
        {
            var art = ArtMultiplaMensalValidaParaAdicionarQuantidadeAtividade();
            var quantidade = ArtQuantidadeAtividadeContratanteBuilder
                .CriarUmaNovaArtQuantidadeAtividadeContratante()
                .ComQuantidade(10)
                .ComAtividadeTecnicaArt(art.AtividadesTecnicas.First())
                .Criar();

            art.Contratantes.First().QuantidadeAtividades.Add(quantidade);
            return art;
        }
    }
}