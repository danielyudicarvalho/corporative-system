namespace Business.Logic.Fiscalizacao.FichaVisita
{
    using Architecture;
    using Commons.Util;
    using Domain.Logic.ConstantTypes.Art;
    using Domain.Logic.ConstantTypes.Fiscalizacao;
    using Domain.Logic.Entities.Fiscalizacao.FichaVisita;
    using Receiturario;
    using Repository.Logic.Modules.Fiscalizacao.FichaVisita;
    using Repository.Logic.Modules.IFiscalizacao.FichaVisita;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Transactions;

    public class FichaVisitaCedulaRuralItemBusiness : BaseBusiness<FichaVisitaCedulaRuralItem>
    {
        private readonly IFichaVisitaCedulaRuralItemRepository repository;
        private readonly FichaVisitaBusiness fichaVisitaBusiness;
        private readonly CulturaBusiness culturaBusiness;
        private readonly TipoServicoFinalidadeBusiness tipoServicoFinalidadeBusiness;

        public FichaVisitaCedulaRuralItemBusiness()
        {
            repository = new FichaVisitaCedulaRuralItemRepository();
            fichaVisitaBusiness = new FichaVisitaBusiness();
            culturaBusiness = new CulturaBusiness();
            tipoServicoFinalidadeBusiness = new TipoServicoFinalidadeBusiness();
        }

        public override void ConsultarPaginacao()
        {
            throw new NotImplementedException();
        }

        protected override int ContarPaginacao()
        {
            throw new NotImplementedException();
        }

        protected override bool EstadoValido()
        {
            if (Entidade.TipoFinalidadeID == 0)
            {
                EhValido = false;
                AdicionarMensagem("Aba Dados da Obra/Serviço: Obrigatório informar a Finalidade!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
            }
            else
            {
                if (ETipoFinalidade.Bovinocultura == (ETipoFinalidade)Entidade.TipoFinalidadeID && !Entidade.TipoServicoFinalidadeID.HasValue && !Entidade.TipoDescricaoValorID.HasValue)
                {
                    EhValido = false;
                    AdicionarMensagem($"Aba Dados da Obra/Serviço: Obrigatório informar o Serviço ou o Tipo da Descrição e sua Descrição quando a Finalidade for '{ETipoFinalidade.Bovinocultura.Descricao()}'!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                }

                if (ETipoFinalidade.Industrial == (ETipoFinalidade)Entidade.TipoFinalidadeID && !Entidade.TipoDescricaoValorID.HasValue)
                {
                    EhValido = false;
                    AdicionarMensagem($"Aba Dados da Obra/Serviço: Obrigatório informar o Tipo da Descrição quando a Finalidade for '{ETipoFinalidade.Industrial.Descricao()}'!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                }

                if (Entidade.TipoDescricaoValorID.HasValue && string.IsNullOrWhiteSpace(Entidade.Descricao))
                {
                    EhValido = false;
                    AdicionarMensagem("Aba Dados da Obra/Serviço: Obrigatório informar a Descrição quando o Tipo da Descrição for informado!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                }

                if (Entidade.CulturaID.HasValue && (!Entidade.Area.HasValue || Entidade.Area == 0))
                {
                    EhValido = false;
                    AdicionarMensagem("Aba Dados da Obra/Serviço: Obrigatório informar a área quando a cultura for informada!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                }

                switch (Entidade.TipoDescricaoValorID)
                {
                    case ETipoDescricaoItemCedulaRural.CONSTRUÇÃO_DE:
                    case ETipoDescricaoItemCedulaRural.REFORMA_DE:
                        if (!Entidade.Area.HasValue || Entidade.Area == 0)
                        {
                            EhValido = false;
                            AdicionarMensagem($"Aba Dados da Obra/Serviço: Obrigatório informar a área quando a descrição for '{string.Join(",", ETipoDescricaoItemCedulaRural.CONSTRUÇÃO_DE.Descricao(), ETipoDescricaoItemCedulaRural.REFORMA_DE.Descricao())}'!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                        }
                        break;
                }
            }

            return EhValido;
        }

        protected override void PrepararParametrosDaConsulta()
        {
            throw new NotImplementedException();
        }

        public FichaVisitaCedulaRuralItem Obter(int id)
        {
            return repository.Obter(x => x.FichaVisitaCedulaRuralItemID == id);
        }

        public void Remover()
        {
            if (Entidade == null)
            {
                EhValido = false;
                AdicionarMensagem("Informe o Item da Cédula Rural!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                return;
            }

            Entidade = Obter(Entidade.FichaVisitaCedulaRuralItemID);

            if (Entidade == null)
            {
                EhValido = false;
                AdicionarMensagem("Item da Cédula Rural não encontrado!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                return;
            }

            EhValido = repository.Remover(Entidade);
            if (EhValido)
                AdicionarMensagem("Item da Cédula Rural removido com sucesso!", ETipoMensagem.SUCESSO);
            else
                AdicionarMensagem("Não foi possível remover o Item da Cédula Rural!", ETipoMensagem.ERRO);
        }

        public void Validar()
        {
            EstadoValido();
        }

        public void AdicionarCedulaRuralItem()
        {
            if (Entidade == null)
            {
                AdicionarMensagem("Informe o item!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                EhValido = false;
                return;
            }

            if (!fichaVisitaBusiness.PodeEditar(Entidade.FichaVisitaID))
                return;

            EstadoValido();
            if (!EhValido)
                return;

            Entidade.UnidadeMedidaID = PreencherUnidadeMedidaID(Entidade);
            Entidade = RemoverValoresDosCamposDeAcordoComOCampoPreenchido(Entidade);

            EhValido = repository.Inserir(Entidade);
            if (EhValido)
                CarregarObjetosAposInsercao(Entidade);

            if (EhValido)
                AdicionarMensagem("Item adicionado com sucesso!", ETipoMensagem.SUCESSO);
            else
                AdicionarMensagem("Não foi possível adicionar o item!", ETipoMensagem.ERRO);
        }

        public void AdicionarCedulaRuralItemBovinoCultura(List<FichaVisitaCedulaRuralItem> itens)
        {
            if (!itens.Any())
            {
                AdicionarMensagem("Informe o item!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                EhValido = false;
                return;
            }

            if (!fichaVisitaBusiness.PodeEditar(itens.First().FichaVisitaID))
                return;

            using (var ts = new TransactionScope())
            {
                foreach (var fichaVisitaCedulaRuralItem in itens)
                {
                    Entidade = fichaVisitaCedulaRuralItem;
                    EstadoValido();

                    if (!EhValido)
                        break;

                    var itemCedulaRural = Entidade;
                    itemCedulaRural.UnidadeMedidaID = PreencherUnidadeMedidaID(itemCedulaRural);
                    itemCedulaRural = RemoverValoresDosCamposDeAcordoComOCampoPreenchido(itemCedulaRural);
                    EhValido = repository.Inserir(itemCedulaRural);

                    if (!EhValido)
                        break;

                    CarregarObjetosAposInsercao(itemCedulaRural);
                }

                if (EhValido)
                    ts.Complete();
            }

            if (EhValido)
                AdicionarMensagem("Item(ns) adicionado(s) com sucesso!", ETipoMensagem.SUCESSO);
            else
                AdicionarMensagem("Não foi possível adicionar o(s) item(ns)!", ETipoMensagem.ERRO);
        }

        private int? PreencherUnidadeMedidaID(FichaVisitaCedulaRuralItem cedulaRuralItem)
        {
            int? unidadeMedidaID = null;

            if (cedulaRuralItem.CulturaID.HasValue || cedulaRuralItem.TipoDescricaoValorID.HasValue && new[]
            {
                ETipoDescricaoItemCedulaRural.OUTROS,
                ETipoDescricaoItemCedulaRural.CONSTRUÇÃO_DE,
                ETipoDescricaoItemCedulaRural.OUTROS_SERVIÇOS,
                ETipoDescricaoItemCedulaRural.REFORMA_DE
            }.Contains(cedulaRuralItem.TipoDescricaoValorID.Value))
            {
                unidadeMedidaID = (int)EUnidadeAtividadeArt.hectare;
            }

            return unidadeMedidaID;
        }
        private FichaVisitaCedulaRuralItem RemoverValoresDosCamposDeAcordoComOCampoPreenchido(FichaVisitaCedulaRuralItem cedulaRuralItem)
        {
            if (cedulaRuralItem.TipoServicoFinalidadeID.HasValue || cedulaRuralItem.CulturaID.HasValue)
            {
                cedulaRuralItem.TipoDescricaoValorID = null;
                cedulaRuralItem.Descricao = null;
            }

            if (cedulaRuralItem.TipoDescricaoValorID.HasValue)
            {
                cedulaRuralItem.TipoServicoFinalidadeID = null;
                cedulaRuralItem.CulturaID = null;

                if (!new[]
                {
                    ETipoDescricaoItemCedulaRural.OUTROS,
                    ETipoDescricaoItemCedulaRural.CONSTRUÇÃO_DE,
                    ETipoDescricaoItemCedulaRural.OUTROS_SERVIÇOS,
                    ETipoDescricaoItemCedulaRural.REFORMA_DE
                }.Contains(cedulaRuralItem.TipoDescricaoValorID.Value))
                    cedulaRuralItem.Area = null;
            }

            return cedulaRuralItem;
        }
        private void CarregarObjetosAposInsercao(FichaVisitaCedulaRuralItem cedulaRuralItem)
        {
            if (cedulaRuralItem.CulturaID.HasValue && cedulaRuralItem.Cultura == null)
                cedulaRuralItem.Cultura = culturaBusiness.Obter(cedulaRuralItem.CulturaID.Value);

            if (cedulaRuralItem.TipoServicoFinalidadeID.HasValue && cedulaRuralItem.TipoServicoFinalidade == null)
                cedulaRuralItem.TipoServicoFinalidade = tipoServicoFinalidadeBusiness.Obter(cedulaRuralItem.TipoServicoFinalidadeID.Value);
        }
    }
}
