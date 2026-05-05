using Microsoft.AspNetCore.Mvc;

namespace MODUL10_10302240011.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class HomeController : Controller
    {
        public static List<Game> listgame = new List<Game> {
            new Game{Nama = "Valorant", Developer = "Riot Games", TahunRilis = 2020 , Genre = "FPS", Rating = 8.5, Platform = ["PC"], Mode = [ "Multiplayer" ], IsOnline = true , Harga = 0 },
             new Game{Nama = "GTA V", Developer = "Rockstar Games" , TahunRilis = 2013 , Genre = "Open World", Rating = 9.5, Platform = ["PC","PS4","PS5","Xbox"], Mode = ["SinglePlayer","Multiplayer" ], IsOnline = true , Harga = 300000 },
             new Game{Nama = "The Witcher 3", Developer = "CD Projekt Red" , TahunRilis = 2015 , Genre = "RPG", Rating = 9.7, Platform = ["PC","PS4","PS5","Xbox", "Switch"], Mode = [ "SinglePlayer" ], IsOnline = false , Harga = 250000 },
        };

        [HttpGet]
        public IEnumerable<Game> Get()
        {
            return listgame;
        }

        [HttpGet("{id}")]
        public ActionResult<Game> Get(int id)
        {
            if (id < 0 || id >= listgame.Count)
            {
                return NotFound("Index Game belum ditemukan.");
            }
            return listgame[id];
        }

        [HttpPost]
        public ActionResult Post([FromBody] Game GameBaru)
        {
            listgame.Add(GameBaru);
            return Ok("Game berhasil ditambahkan.");
        }

        [HttpPut("{id}")]
        public ActionResult Update(int id, Game updategame)
        {
            var update = listgame.FindIndex(g => g.Id == id);
            if(update == -1)
            {
                return NotFound();
            }
            listgame[update] = updategame;

            return Ok(updategame);
        }

        [HttpDelete("{id}")]
        public ActionResult Delete(int id)
        {
            if (id < 0 || id >= listgame.Count)
            {
                return NotFound("Index game belum ditemukan.");
            }
            listgame.RemoveAt(id);
            return Ok("Game suksses dihapus.");
        }
    }
}