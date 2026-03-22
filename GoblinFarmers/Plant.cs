using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TestSlaveMod
{
    public readonly struct Plant
    {
        public readonly string PickableName;
        public readonly string SeedName;
        public readonly string DroppedName;
        public readonly string SeedPrefabName;
        public Plant(string pickable,string seed,string dropped,string seedPrefab) {
            this.PickableName = pickable;
            this.SeedName = seed;
            this.DroppedName = dropped;
            this.SeedPrefabName = seedPrefab;
        }
    }
}
