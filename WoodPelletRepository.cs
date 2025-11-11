using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WoodPelletsLib
{
    public class WoodPelletRepository
    {
        private int _nextId = 1;

        private readonly List<WoodPellet> _woodPellets = new();
        public WoodPelletRepository()
        {
            _woodPellets.Add(new WoodPellet { Id = _nextId++, Brand = "PelletOne", Price = 250, Quality = 4 });
            _woodPellets.Add(new WoodPellet { Id = _nextId++, Brand = "EcoPellet", Price = 300, Quality = 5 });
            _woodPellets.Add(new WoodPellet { Id = _nextId++, Brand = "BudgetPellet", Price = 200, Quality = 3 });
            _woodPellets.Add(new WoodPellet { Id = _nextId++, Brand = "PremiumPellet", Price = 350, Quality = 5 });
            _woodPellets.Add(new WoodPellet { Id = _nextId++, Brand = "StandardPellet", Price = 275, Quality = 4 });
        }

        //lav en ny liste af WoodPellet
        public List<WoodPellet> WoodPellets { get { return _woodPellets; } }


        public List<WoodPellet> GetAll()
        {
            return WoodPellets;
        }
        public WoodPellet? GetById(int id)
        {
            return _woodPellets.FirstOrDefault(p => p.Id == id);
        }
        public void Add(WoodPellet pellet)
        {
            if (pellet == null)
                throw new ArgumentNullException(nameof(pellet), "Pellet cannot be null.");
            pellet.Id = _nextId++;
            _woodPellets.Add(pellet);
        }

        public void Update(int id, WoodPellet pellet)
        {
            if (pellet == null)
                throw new ArgumentNullException(nameof(pellet), "Pellet cannot be null.");
            var existingPellet = GetById(id);
            if (existingPellet == null)
                throw new InvalidOperationException($"Pellet with Id {pellet.Id} does not exist.");
            existingPellet.Brand = pellet.Brand;
            existingPellet.Price = pellet.Price;
            existingPellet.Quality = pellet.Quality;
        }

    }
}
