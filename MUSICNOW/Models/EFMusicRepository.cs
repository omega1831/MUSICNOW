namespace MUSICNOW.Models
{
    public class EFMusicRepository : IMusicRepository
    {
        private MusicDbContext context;
        public EFMusicRepository(MusicDbContext ctx)
        {
            context = ctx;
        }
        public IQueryable<Product> Products => context.Products;
    }
}
