using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace GoblinFarmers.Utils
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

        public static Container FindContainerWithItem(Humanoid humanoid,string itemName, float maxRange)
        {
            if (humanoid == null)
                return null;



            Vector3 center = humanoid.transform.position;
            Collider[] hits = Physics.OverlapSphere(center, maxRange, m_containerMask);

       
            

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

                var containerInventory = container.GetInventory();

                foreach (var item in containerInventory.GetAllItems()) {
                    Jotunn.Logger.LogInfo($"comparing: {item.m_shared.m_name} and {itemName}");
                    if (item.m_shared.m_name == itemName) { 
                        return container;
                    }

                    if (item.m_dropPrefab.name.Replace("(Clone)", "").Trim() == itemName) {
                        return container;
                    }
                }

                
            }

            return null;
        }

        public static Container FindClosestNonFullContainer(Humanoid humanoid,ItemDrop.ItemData itemToStore,int quantity, float range) {
            if (humanoid == null)
                return null;



            Vector3 center = humanoid.transform.position;
            Collider[] hits = Physics.OverlapSphere(center, range, m_containerMask);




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

                if (container.GetInventory().CanAddItem(itemToStore, quantity)) {
                    return container;
                }


            }

            return null;
        }

        public static void ReadInventoryItems(Inventory inventory,string ownerName) {
            Jotunn.Logger.LogInfo($"About to read inventory items for {ownerName}'s inventory");
            foreach (var item in inventory.GetAllItems()) {
                Jotunn.Logger.LogInfo($"item: {item.m_shared.m_name}, {item.m_stack}");
            }
        }


        public static bool InventoryHasRequiredSeeds(Inventory inv, string seedToSearch)
        {
             if (inv == null)
                 return false;

             
             foreach (var item in inv.GetAllItems())
             {
                

                 if (item == null)
                     continue;

                Jotunn.Logger.LogInfo($"Seed being search for: {seedToSearch}, shared name: {item.m_shared?.m_name}, prefab name: {item.m_dropPrefab.name}");

                if (item.m_shared?.m_name == seedToSearch)
                    return true;

                if(item.m_dropPrefab.name == seedToSearch)
                    return true;


             }

             return false;
        }


        public static ItemDrop.ItemData FindItemInInventory(Inventory inv,string itemName)
        {
            if (inv == null)
                return null;

            foreach (var item in inv.GetAllItems())
            {
                if (item == null)
                    continue;
                
                if (item.m_shared?.m_name == itemName)
                    return item;

                if(item.m_dropPrefab.name == itemName)
                    return item;
                
            
            }

            return null;
        }

    }


}
