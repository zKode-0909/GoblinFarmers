using GoblinFarmers.Utils;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TestSlaveMod;
using UnityEngine;

namespace GoblinFarmers.FarmerStates
{
    public class PlantCropState : IState
    {
        FarmerStateMachine fsm;
        Plant plantData;


        public PlantCropState(FarmerStateMachine fsm) { 
            this.fsm = fsm;
        }

        public void OnEnter()
        {
            Jotunn.Logger.LogInfo($"I {fsm.TamedName} have entered the PLANT CROP state");

            plantData = fsm.ValidPlants[fsm.CurrentPlant];

            var saplingPrefab = ZNetScene.instance.GetPrefab(plantData.SaplingName);
            if (saplingPrefab == null)
            {
                Jotunn.Logger.LogInfo($"Could not find {plantData.SaplingName}");
                fsm.ChangeState(new IdleState(fsm));
                return;
            }

            var inventory = fsm.Humanoid.GetInventory();
            if (inventory == null)
            {
                Jotunn.Logger.LogInfo($"I {fsm.TamedName} have no inventory");
                fsm.ChangeState(new IdleState(fsm));
                return;
            }

            if (ObjectDB.instance == null)
            {
                Jotunn.Logger.LogInfo($"I {fsm.TamedName} could not find ObjectDB instance");
                fsm.ChangeState(new IdleState(fsm));
                return;
            }

            var seedPrefab = ObjectDB.instance.GetItemPrefab(plantData.SeedPrefabName);

            if (seedPrefab == null) {
                Jotunn.Logger.LogInfo($"Not able to find seed for {plantData.SeedPrefabName}");
                fsm.ChangeState(new IdleState(fsm));
                return;
            }

            var seed = seedPrefab.GetComponent<ItemDrop>().m_itemData;

            if (seed == null) {
                Jotunn.Logger.LogInfo($"Not able to find item data for {plantData.SeedPrefabName}");
                fsm.ChangeState(new IdleState(fsm));
                return;
            }

            var plantSeeds = ContainerUtils.FindItemInInventory(inventory, plantData.SeedName);

            if (plantSeeds == null) {
                Jotunn.Logger.LogInfo($"Not able to find seeds in inventory");
                fsm.ChangeState(new IdleState(fsm));
                return;
            }

            bool removedSeed = inventory.RemoveItem(plantSeeds, 1);
            if (!removedSeed)
            {
                Jotunn.Logger.LogInfo($"I {fsm.TamedName} do not have a {plantData.SeedPrefabName} seed to plant");
                fsm.ChangeState(new IdleState(fsm));
                return;
            }

            Vector3 lookDir = fsm.CurrentPlantPosition - fsm.Humanoid.transform.position;
            lookDir.y = 0f;
            if (lookDir.sqrMagnitude > 0.001f)
            {
                fsm.Humanoid.transform.rotation = Quaternion.LookRotation(lookDir);
            }

            GameObject planted = null;

            if (PickableUtils.IsPositionOccupied(fsm.CurrentPlantPosition))
            {
                Jotunn.Logger.LogInfo("Spot already occupied, not planting");
            }
            else {
                TerrainModifier.SetTriggerOnPlaced(true);
                try
                {
                    planted = UnityEngine.Object.Instantiate(
                        saplingPrefab,
                        fsm.CurrentPlantPosition,
                        Quaternion.identity
                    );
                }
                finally
                {
                    TerrainModifier.SetTriggerOnPlaced(false);
                }
            }

           

            

            if (planted == null)
            {
                Jotunn.Logger.LogInfo($"Failed to instantiate {plantData.SaplingName}");
                inventory.AddItem(seedPrefab, 1); 
                fsm.ChangeState(new IdleState(fsm));
                return;
            }

            var wearNTear = planted.GetComponent<WearNTear>();
            if (wearNTear != null)
            {
                wearNTear.OnPlaced();
            }

            var piece = planted.GetComponent<Piece>();
            if (piece != null)
            {
                piece.m_placeEffect.Create(fsm.CurrentPlantPosition, Quaternion.identity, planted.transform);
            }

            fsm.Humanoid.AddNoise(50f);

            Jotunn.Logger.LogInfo($"I {fsm.TamedName} planted {plantData.SaplingName}");

            fsm.ChangeState(new BringHarvestToChestState(fsm));
            return;
        }

        public void OnExit()
        {
            Jotunn.Logger.LogInfo($"I {fsm.TamedName} have exited the PLANT CROP state");
        }

        public void Tick(float dt)
        {
            if (fsm.MonsterAI.GetFollowTarget() != null)
            {
                fsm.ChangeState(new FollowState(fsm));
                return;
            }
        }
    }
}
