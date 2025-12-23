using ApiLivraria.Enum;

namespace ApiLivraria.Models
{
    public class CreateBookInput
    {
        public string Title { get; set; }
        public string Author { get; set; }
        public BookGenre Genre { get; set; }
        public decimal Price { get; set; }
        public int Stock{ get; set; }

    }
}
