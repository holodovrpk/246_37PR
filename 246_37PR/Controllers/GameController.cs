using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using _246_37PR.Model;
using _246_37PR.Storage;

namespace _246_37PR.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class GameController : ControllerBase
    {
        [HttpGet]
        public IActionResult GetAll()
        {
      
            // Возвращаем весь каталог из файла
            return Ok(GameStorage.Load());
        }

        [HttpGet("{id:int}")]
        public IActionResult GetById(int id)
        {
            // Ищем игру по идентификатору
            var game = GameStorage.Load().FirstOrDefault(g => g.Id == id);
            if (game == null)
                return NotFound(); // 404
            return Ok(game);       // 200 + JSON
        }


        [HttpPost]
        public IActionResult CreateGame([FromBody] Game game)
        {
            // Проверяем входные данные
            if (string.IsNullOrWhiteSpace(game.Title)
                || game.Price <= 0)
                return BadRequest("Некорректные данные");

            var games = GameStorage.Load();
            // Сервер сам назначает свободный Id
            game.Id = games.Count == 0 ? 1 : games.Max(g => g.Id) + 1;
            games.Add(game); // Добавляем в коллекцию
            GameStorage.Save(games); // Сохраняем на диск
            return Created($"/api/games/{game.Id}", game); // 201
        }

        [HttpPut("{id:int}")]
        public IActionResult Update(int id, [FromBody] Game updated)
        {
            var games = GameStorage.Load();
            var game = games.FirstOrDefault(g => g.Id == id);
            if (game == null)
                return NotFound(); // Нет такой игры
            if (string.IsNullOrWhiteSpace(updated.Title)
                || updated.Price <= 0)
                return BadRequest("Некорректные данные");
            // Меняем свойства, но сохраняем исходный Id
            game.Title = updated.Title;
            game.Genre = updated.Genre;
            game.Price = updated.Price;
            GameStorage.Save(games); // Записываем изменённый список
            return Ok(game);
        }


        [HttpDelete("{id:int}")]
        public IActionResult Delete(int id)
        {
            // Загружаем актуальный список
            var games = GameStorage.Load();
            var game = games.FirstOrDefault(g => g.Id == id);

            // Если запись отсутствует – 404
            if (game == null)
                return NotFound();

            games.Remove(game); // Удаляем объект
            GameStorage.Save(games); // Сохраняем изменения
            return NoContent(); // 204: без тела ответа
        }


    }
}
