namespace MUSICNOW.Models
{
    public interface IMusicRepository
    {
     IQueryable<Product> Products { get; }
    }

}
