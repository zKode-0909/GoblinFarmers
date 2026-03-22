using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace TestSlaveMod.Utils
{
    public static class PickableUtils
    {
        public static bool FilterPickable(string pickableName,FarmerStateMachine fsm)
        {
            pickableName = pickableName.Replace("(Clone)", "");
            return fsm.ValidPlants.ContainsKey(pickableName);
        }

        public static bool IsPickableStillValid(Pickable pickable,FarmerStateMachine fsm)
        {
            if (pickable == null)
                return false;

            if (!pickable.gameObject.activeInHierarchy)
                return false;

            ZNetView nview = pickable.GetComponent<ZNetView>();
            if (nview == null || !nview.IsValid())
                return false;

            if (!FilterPickable(pickable.gameObject.name, fsm))
                return false;

            return true;
        }

        public static ItemDrop FindClosestDroppedPlant(Humanoid humanoid, float maxRange,FarmerStateMachine fsm)
        {

            if (humanoid == null || fsm == null || string.IsNullOrEmpty(fsm.CurrentPlant) || fsm.ValidPlants == null)
                return null;

            if (!fsm.ValidPlants.TryGetValue(fsm.CurrentPlant, out Plant plant))
                return null;

            int droppedMask = LayerMask.GetMask("item");

            Vector3 center = humanoid.transform.position;
            Collider[] hits = Physics.OverlapSphere(center, maxRange, droppedMask);

            ItemDrop closest = null;
            float closestDist = float.MaxValue;

            foreach (Collider hit in hits)
            {
                if (hit == null)
                    continue;

                ItemDrop item = hit.GetComponentInParent<ItemDrop>();
                if (item == null)
                    continue;

                if (!item.gameObject.activeInHierarchy)
                    continue;

                ZNetView nview = item.GetComponent<ZNetView>();
                if (nview == null || !nview.IsValid())
                    continue;

                string itemName = item.gameObject.name.Replace("(Clone)", "").Trim();
                if (itemName != plant.DroppedName) {
                    continue;
                }
                    

                float dist = Vector3.Distance(center, item.transform.position);
                if (dist < closestDist)
                {
                    closestDist = dist;
                    closest = item;
                }
            }

            return closest;
        }
    }
}
