namespace BookShopping
{
    public interface IHomeRespository
    {
        public Task<IEnumerable<Book>> GetBooks(string sTerm = "", int genreId = 0);
        public Task<IEnumerable<Genre>> GetGenres();
    }
}