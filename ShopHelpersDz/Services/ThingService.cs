using ShopHelpersDz.Models;

namespace ShopHelpersDz.Services
{
    public class ThingService
    {
        private List<Thing> things = new()
        {
            new("Thing 1", "Description of Thing 1", 100),
            new("Thing 2", "Description of Thing 2", 200),
            new("Thing 3", "Description of Thing 3", 300),
        };

        public List<Thing> GetAllThings()
        {
            return things;
        }

        public Thing GetThing(int id)
        {
            return things.FirstOrDefault(x => x.Id == id);
        }

        public void Add(Thing thing)
        {
            things.Add(thing);
        }

        public void Remove(int id)
        {
            var thing = things.FirstOrDefault(x => x.Id == id);
            if (thing != null)
                things.Remove(thing);
        }

        public void Update(Thing updated)
        {
            var thing = things.FirstOrDefault(x => x.Id == updated.Id);
            if (thing != null)
            {
                thing.Name = updated.Name;
                thing.Description = updated.Description;
                thing.Price = updated.Price;
            }
        }
    }
}
