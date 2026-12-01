namespace _246_37PR.Model
{
    public class Game
    {
        // Уникальный идентификатор игры
        public int Id { get; set; }

        // Название и жанр игры
        public string Title { get; set; } = "";
        public string Genre { get; set; } = "";

        // Стоимость в рублях
        public decimal Price { get; set; }
    }

}
