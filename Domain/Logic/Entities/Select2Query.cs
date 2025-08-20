namespace Domain.Logic.Entities
{
    public class Select2Query
    {
        public string q { get; set; }
        public int page { get; set; }
        public bool editar { get; set; }
        public string campoFiltro { get; set; }
        public override string ToString()
        {
            return string.Format("term: {0}, page: {1}, editar: {2}, campoFiltro: {3}", q, page, editar, campoFiltro);
        }
    }
}
