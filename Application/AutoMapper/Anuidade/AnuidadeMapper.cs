namespace Application.AutoMapper.Anuidade
{
    using global::AutoMapper;

    public partial class AnuidadeMapper : Profile
    {
        public AnuidadeMapper()
        {
            MapearAnuidadeCobranca();
        }
    }
}