using BepInEx;
using GoblinFarmers;
using HarmonyLib;
using Jotunn;
using Jotunn.Configs;
using Jotunn.Entities;
using Jotunn.GUI;
using Jotunn.Managers;
using Jotunn.Utils;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using TestSlaveMod;
using UnityEngine;

namespace JotunnModStub
{
    [BepInPlugin(PluginGUID, PluginName, PluginVersion)]
    [BepInDependency(Jotunn.Main.ModGuid)]
    //[NetworkCompatibility(CompatibilityLevel.EveryoneMustHaveMod, VersionStrictness.Minor)]
    internal class JotunnModStub : BaseUnityPlugin
    {
        public const string PluginGUID = "com.zach.fulingSlaveMod";
        public const string PluginName = "FulingSlaves";
        public const string PluginVersion = "0.0.1";

        // Use this class to add your own localization to the game
        // https://valheim-modding.github.io/Jotunn/tutorials/localization.html
        public static CustomLocalization Localization = LocalizationManager.Instance.GetLocalization();

        private AssetBundle assetBundle;
        private AssetBundle swordBundle;
        private AssetBundle gobboBundle;

        private GameObject swordPrefab;
        private GameObject gobboPrefab;

        private static LayerMask m_containerMask = LayerMask.GetMask("piece", "piece_nonsolid", "Default", "static_solid");

        bool searched = false;

        float lookTimer = 0;

        private Harmony harmony;

        static float worldTimeTracker = 0;
        static float pickTimer = 0;
        private void Awake()
        {
            harmony = new Harmony(PluginGUID);
            harmony.PatchAll();
           // PrefabManager.OnVanillaPrefabsAvailable += AddTameableToFuling;
            ItemManager.OnItemsRegistered += AddTameableToFuling;
            Jotunn.Logger.LogInfo("Fuling Slave Mod Activated");

            ProtectedDelegates.BuildDelegates();

            
           // gobboBundle = AssetUtils.LoadAssetBundle(gobboPath);

          
           // gobboPrefab = gobboBundle.LoadAsset<GameObject>("Nigger");

          

        }

        public static FarmerStateMachine EnsureFarmerStateMachine(GameObject goblin)
        {
            var fsm = goblin.GetComponent<FarmerStateMachine>();
            if (fsm == null)
                fsm = goblin.AddComponent<FarmerStateMachine>();

            fsm.Initialize();
            return fsm;
        }


        private void AddTameableToFuling()
        {
            GameObject fuling = PrefabManager.Instance.GetPrefab("Goblin");

            if (fuling == null)
            {
                Jotunn.Logger.LogError("Could not find Goblin prefab");
                return;
            }

            var tameable = fuling.GetComponent<Tameable>();
            if (tameable == null)
            {
                tameable = fuling.AddComponent<Tameable>();
                tameable.m_tamingTime = 600f;
                tameable.m_fedDuration = 3000f;
                tameable.m_commandable = true;

                Jotunn.Logger.LogInfo("Added Tameable to Goblin prefab");
            }

            var fulingMonsterAI = fuling.GetComponent<MonsterAI>();
            if (fulingMonsterAI == null)
            {
                Jotunn.Logger.LogError("Goblin prefab has no MonsterAI");
                return;
            }

            if (ObjectDB.instance == null) {
                Jotunn.Logger.LogError("Could not find ObjectDB");
                return;
            }

           

            var coinConsumable = ObjectDB.instance?.GetItemPrefab("Coins");


            if (coinConsumable == null)
            {
                Jotunn.Logger.LogError("Could not find Coins prefab in ObjectDB");
                return;
            }
            var coinConsumableItem = coinConsumable.GetComponent<ItemDrop>();

            if (coinConsumableItem == null) {
                Jotunn.Logger.LogError("Could not find Coins prefab ItemDrop component");
                return;
            }


            if (fulingMonsterAI.m_consumeItems == null)
            {
                fulingMonsterAI.m_consumeItems = new List<ItemDrop>();
            }

            if (!fulingMonsterAI.m_consumeItems.Contains(coinConsumableItem))
            {
                fulingMonsterAI.m_consumeItems.Add(coinConsumableItem);
                Jotunn.Logger.LogInfo("Added Coins to Goblin consume items");
            }
            else {
                Jotunn.Logger.LogInfo("Already contains coin consumable?");
            }

            ItemManager.OnItemsRegistered -= AddTameableToFuling;
        }


        [HarmonyPatch(typeof(MonsterAI), "UpdateAI")]
        public static class MonsterAI_UpdateAI_Patch
        {
            static bool Prefix(MonsterAI __instance, float dt)
            {
                if (__instance == null)
                    return true;

                var character = __instance.GetComponent<Character>();
                if (character == null)
                    return true;

                if (!character.name.Contains("Goblin"))
                    return true;

                var tameable = __instance.GetComponent<Tameable>();
                if (tameable == null || !tameable.IsTamed())
                    return true;

                var znet = __instance.GetComponent<ZNetView>();
                if (znet == null || !znet.IsOwner())
                    return false;

                var fsm = EnsureFarmerStateMachine(__instance.gameObject);
                fsm.Tick(dt);

                return false;
            }
        }

        /*
        [HarmonyPatch(typeof(MonsterAI), "UpdateAI")]
        public static class MonsterAI_UpdateAI_Patch
        {
            static bool Prefix(MonsterAI __instance, float dt)
            {
                pickTimer += Time.fixedDeltaTime;
                //Jotunn.Logger.LogInfo($"pickTimer is: {pickTimer}");
                if (__instance == null)
                    return true;

                var character = __instance.GetComponent<Character>();
                if (character == null)
                    return true;

                var tameable = character.GetComponent<Tameable>();

                if (tameable == null) { 
                    return true;
                }



                // Only hijack your custom creature
                if (!character.name.Contains("Goblin") || !tameable.IsTamed())
                    return true;

                var znet = __instance.GetComponent<ZNetView>();
                if (znet == null || !znet.IsOwner())
                    return false;

                var humanoid = __instance.GetComponent<Humanoid>();
                if (humanoid == null)
                    return false;

              

                //if(humanoidAI.GetFollowTarget())

                Pickable carrot = FindClosestCarrotPlant(humanoid, 20f);

                if (carrot != null)
                {
                    Jotunn.Logger.LogInfo($"I {humanoid.GetComponent<ZNetView>().GetZDO().GetString(ZDOVars.s_tamedName)} have spotted a carrot plant!");
                }
                else { 
                    return true;
                }

                
                Container chest = FindClosestContainer(humanoid, 20f);
                if (chest == null || !InventoryHasCarrotSeeds(chest.GetInventory()))
                {
                    Jotunn.Logger.LogInfo("Exiting early");
                    //__instance.StopMoving();
                    return true; // skip normal AI for this creature
                }

                

               // Vector3 dir = chest.transform.position - humanoid.transform.position;
               // dir.y = 0f;

               // float dist = dir.magnitude;

                //Vector3 carrotDir = carrot.transform.position - humanoid.transform.position;
              //  carrotDir.y = 0f;

               // float carrotDist = carrotDir.magnitude;
                
                if (dist > 2f && InventoryHasCarrotSeeds(chest.GetInventory()))
                {
                    //Jotunn.Logger.LogInfo($"I {humanoid.GetComponent<ZNetView>().GetZDO().GetString(ZDOVars.s_tamedName)} am heading towards the carrot chest!");
                    __instance.MoveTowards(dir.normalized, true);
                }
                if (carrotDist > 2f && carrot != null) {
                    Jotunn.Logger.LogInfo("heading towards carrot");
                    __instance.MoveTowards(carrotDir.normalized, true);
                }
                else{
                    if (pickTimer >= 5f) {
                        carrot.Interact(humanoid, false, false);
                        
                        Jotunn.Logger.LogInfo($"I: {humanoid.GetComponent<ZNetView>().GetZDO().GetString(ZDOVars.s_tamedName)} have picked the carrot!");
                        pickTimer = 0;

                        var pickableDroppedItem = FindClosestPickableCarrot(humanoid, 20f);

                        if (pickableDroppedItem != null)
                        {
                            pickableDroppedItem.Interact(humanoid, false, false);
                            Jotunn.Logger.LogInfo($"I: {humanoid.GetComponent<ZNetView>().GetZDO().GetString(ZDOVars.s_tamedName)} have this inventory before picking the carrot {humanoid.GetInventory().GetAllItems()}");
                            Jotunn.Logger.LogInfo($"I: {humanoid.GetComponent<ZNetView>().GetZDO().GetString(ZDOVars.s_tamedName)} have picked up the carrot!");
                            Jotunn.Logger.LogInfo($"I: {humanoid.GetComponent<ZNetView>().GetZDO().GetString(ZDOVars.s_tamedName)} have this inventory after picking the carrot {humanoid.GetInventory().GetAllItems()}");
                        }
                        else {
                            Jotunn.Logger.LogInfo("I did not find the droped item since it is null");
                        }
                    }
                    
                }
                
                else
                {
                    // Jotunn.Logger.LogInfo("reached chest");

                    var carrotData = FindCarrotSeedsInInventory(chest.GetInventory());
                    // Debug.Log($"chest inventoryCount before taking: {chest.GetInventory().GetAllItems().Count}");
                    chest.GetInventory().RemoveOneItem(carrotData);

                    var barleyPrefab = ObjectDB.instance.GetItemPrefab("CarrotSeeds");
                    if (barleyPrefab != null)
                    {
                        humanoid.GetInventory().AddItem(barleyPrefab, 1);
                        // Jotunn.Logger.LogInfo("Transferred 1 carrotseed to humanoid");
                    }
                    // Debug.Log($"chest inventoryCount after taking: {chest.GetInventory().GetAllItems().Count}");
                }
                //{
                    //__instance.StopMoving();
                   // Jotunn.Logger.LogInfo("Reached chest");
               // }

                return false; // suppress vanilla AI ONLY for your goblin
            }
        }*/

        private static ItemDrop.ItemData FindBarleyInInventory(Inventory inv)
        {
            if (inv == null)
                return null;

            foreach (var item in inv.GetAllItems())
            {
                if (item == null)
                    continue;

                if (item.m_shared?.m_name == "$item_barley")
                    return item;

                if (item.m_dropPrefab != null && item.m_dropPrefab.name == "Barley")
                    return item;
            }

            return null;
        }


        private static ItemDrop.ItemData FindCarrotSeedsInInventory(Inventory inv)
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
   

    

      

        private static ItemDrop FindClosestPickableCarrot(Humanoid humanoid,float maxRange) {

            if (humanoid == null)
            {
                Jotunn.Logger.LogInfo($"humanoid in carrot pickable item search is null");
                return null;
            }

            var m_carrotMask = LayerMask.GetMask("item");

            Vector3 center = humanoid.transform.position;
            Collider[] hits = Physics.OverlapSphere(center, maxRange, m_carrotMask);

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

                if (!item.gameObject.name.Contains("Carrot"))
                    continue;

                float dist = Vector3.Distance(center, item.transform.position);
                if (dist < closestDist)
                {
                    closestDist = dist;
                    closest = item;
                }
            }

            return closest;
        }

      


        


        [HarmonyPatch(typeof(Character), nameof(Character.Damage))]
        public static class Character_Damage_Patch
        {
            static void Postfix(Character __instance, HitData hit)
            {
                if (__instance == null || hit == null)
                    return;

                var nview = __instance.GetComponent<ZNetView>();

                if (nview == null || !nview.IsOwner())
                    return;

                Character attacker = hit.GetAttacker();
                if (attacker == null)
                    return;

                if (!(attacker is Player))
                    return;

                // 👇 target (the thing that got hit)
                var tameable = __instance.GetComponent<Tameable>();
                if (tameable == null || !__instance.name.Contains("Goblin"))
                    return;
                else {
                    Jotunn.Logger.LogInfo("Hit a tameable");
                    var player = attacker as Player;
                    var playerWeapon = player.GetCurrentWeapon()?.m_shared?.m_name;
                    // (you'll refine this later)
                    if (playerWeapon!= null && playerWeapon == "$item_torch") // example
                    {
                        var tameMethod = AccessTools.Method(typeof(Tameable), "Tame");
                        tameMethod?.Invoke(tameable, null);
                        Jotunn.Logger.LogInfo($"after hitting tameable... tamed state: {tameable.IsTamed()}");
                    }
                    
                }

                // 👇 check weapon here (important)
                
            }
        }

      
    }
}