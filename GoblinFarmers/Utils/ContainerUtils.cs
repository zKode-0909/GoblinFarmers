using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace TestSlaveMod.Utils
{
    public static class ContainerUtils
    {
        private static LayerMask m_containerMask = LayerMask.GetMask("piece");

        public static Container FindClosestContainer(Humanoid humanoid, float maxRange)
        {
            if (humanoid == null)
                return null;



            Vector3 center = humanoid.transform.position;
            Collider[] hits = Physics.OverlapSphere(center, maxRange, m_containerMask);

            Container closest = null;
            float closestDist = float.MaxValue;

            foreach (Collider hit in hits)
            {
                if (hit == null)
                    continue;

                Container container = hit.GetComponentInParent<Container>();
                if (container == null)
                    continue;

                if (!container.gameObject.activeInHierarchy)
                    continue;

                ZNetView nview = container.GetComponent<ZNetView>();
                if (nview == null || !nview.IsValid())
                    continue;

                float dist = Vector3.Distance(center, container.transform.position);
                if (dist < closestDist)
                {
                    closestDist = dist;
                    closest = container;
                }
            }

            return closest;
        }
    

        public static bool InventoryHasRequiredSeeds(Inventory inv, string seedToSearch)
        {
             if (inv == null)
                 return false;

             foreach (var item in inv.GetAllItems())
             {
                 if (item == null)
                     continue;

                if (item.m_shared?.m_name == seedToSearch)
                    return true;

                if (item.m_dropPrefab != null && item.m_dropPrefab.name.Replace("(Clone)", "") == seedToSearch)
                     return true;

             }

             return false;
        }


        public static ItemDrop.ItemData FindPlantSeedsInInventory(Inventory inv,string seedName)
        {
            if (inv == null)
                return null;

            foreach (var item in inv.GetAllItems())
            {
                if (item == null)
                    continue;

                if (item.m_shared?.m_name == "$item_carrotseeds")
                    return item;

                if (item.m_dropPrefab != null && item.m_dropPrefab.name == "CarrotSeeds")
                    return item;
            }

            return null;
        }

    }


}
