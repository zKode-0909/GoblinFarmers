using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace GoblinFarmers.Utils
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

            if (humanoid == null || fsm == null || string.IsNullOrEmpty(fsm.CurrentPlant) || fsm.ValidPlants == null) {
                Jotunn.Logger.LogInfo($"either humanoid, fsm, currentplant, or validplants are null");
                return null;
            }


            if (!fsm.ValidPlants.TryGetValue(fsm.CurrentPlant, out Plant plant)) {
                Jotunn.Logger.LogInfo($"no current plant found");
                return null;
            }
                
        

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
                Jotunn.Logger.LogInfo($"comparing {itemName} and {plant.DroppedName}");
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

        

        public static bool IsPositionOccupied(Vector3 position, float radius = 0.5f)
        {
            Jotunn.Logger.LogInfo($"Checking occupied at {position} with radius {radius}");
            DebugUtils.DebugDrawRadius(position, radius);

            Collider[] hits = Physics.OverlapSphere(position, radius, ~0, QueryTriggerInteraction.Ignore);

            foreach (var hit in hits)
            {
                Vector3 closest = hit.ClosestPoint(position);
                float dist = Vector3.Distance(position, closest);

                Jotunn.Logger.LogInfo($"Hit collider: {hit.gameObject.name}, root: {hit.transform.root.name}, dist: {dist}");

                if (dist > radius)
                    continue;

                var piece = hit.GetComponentInParent<Piece>();
                if (piece != null)
                {
                    Jotunn.Logger.LogInfo($"The piece that is found is {piece.gameObject.name}");
                    return true;
                }

                var pickable = hit.GetComponentInParent<Pickable>();
                if (pickable != null)
                {
                    Jotunn.Logger.LogInfo($"The pickable that is found is {pickable.gameObject.name}");
                    return true;
                }
            }

            return false;
        }



        public static Pickable FindClosestPlant(Humanoid humanoid, FarmerStateMachine fsm, float maxRange)
        {
            if (humanoid == null)
            {
                Jotunn.Logger.LogInfo($"humanoid in plant search is null");
                return null;
            }








            Vector3 center = humanoid.transform.position;
            Collider[] hits = Physics.OverlapSphere(center, maxRange, fsm.PickableLayerMask);

            Pickable closest = null;
            float closestDist = float.MaxValue;

            foreach (Collider hit in hits)
            {
                if (hit == null)
                    continue;

                Pickable pickable = hit.GetComponentInParent<Pickable>();
                if (pickable == null)
                    continue;

                if (!pickable.gameObject.activeInHierarchy)
                    continue;

                ZNetView nview = pickable.GetComponent<ZNetView>();
                if (nview == null || !nview.IsValid())
                    continue;


                if (!PickableUtils.FilterPickable(pickable.gameObject.name, fsm))
                    continue;

                float dist = Vector3.Distance(center, pickable.transform.position);
                if (dist < closestDist)
                {
                    closestDist = dist;
                    closest = pickable;
                }
            }

            return closest;

        }
    }
}
