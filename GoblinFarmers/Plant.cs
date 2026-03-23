using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GoblinFarmers
{
    public class Plant
    {
        public readonly string PickableName;
        public readonly string SeedName;
        public readonly string DroppedName;
        public readonly string SeedPrefabName;
        public readonly string SaplingName;
        public Plant(string pickable,string seed,string dropped,string seedPrefab,string sapling) {
            this.PickableName = pickable;
            this.SeedName = seed;
            this.DroppedName = dropped;
            this.SeedPrefabName = seedPrefab;
            this.SaplingName = sapling; 
        }
    }
}
