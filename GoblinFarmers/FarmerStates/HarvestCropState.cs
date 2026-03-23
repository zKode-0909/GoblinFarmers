using GoblinFarmers.Utils;
using Ionic.Zlib;
using PlayFab.EconomyModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace GoblinFarmers.FarmerStates
{
    public class HarvestCropState : IState
    {
        FarmerStateMachine fsm;
        private bool harvestAttempted;
        private float pickupTimer;
        private const float PickupSearchDuration = 2.0f;
        private bool addedCrop;
        public HarvestCropState(FarmerStateMachine fsm) {
            this.fsm = fsm; 
        }

        public void OnEnter()
        {
            addedCrop = false;
            Jotunn.Logger.LogInfo($"I {fsm.TamedName} have entered the HARVEST CROP state");

            harvestAttempted = false;
            pickupTimer = 0f;

            if (fsm.CurrentPickable == null)
            {
                fsm.ChangeState(new IdleState(fsm));
                return;
            }

            if (!PickableUtils.IsPickableStillValid(fsm.CurrentPickable, fsm))
            {
                fsm.CurrentPickable = null;
                fsm.ChangeState(new IdleState(fsm));
                return;
            }
            fsm.CurrentPlantPosition = fsm.CurrentPickable.transform.position;
            var harvestSuccess = fsm.CurrentPickable.Interact(fsm.Humanoid, false, false);
            harvestAttempted = harvestSuccess;
        }

        public void OnExit()
        {
            Jotunn.Logger.LogInfo($"I {fsm.TamedName} have exited the HARVEST CROP state");
        }

        public void Tick(float dt)
        {
            if (fsm.MonsterAI.GetFollowTarget() != null)
            {
                fsm.ChangeState(new FollowState(fsm));
                return;
            }

            if (!harvestAttempted)
            {
                fsm.ChangeState(new IdleState(fsm));
                return;
            }

            pickupTimer += dt;

            var plantData = fsm.ValidPlants[fsm.CurrentPlant];
            var droppedCrop = PickableUtils.FindClosestDroppedPlant(fsm.Humanoid, 6f, fsm);

            if (droppedCrop != null)
            {
                var itemDrop = droppedCrop.GetComponent<ItemDrop>();
                if (itemDrop == null)
                {
                    Jotunn.Logger.LogInfo($"I {fsm.TamedName} found an object without ItemDrop");
                    fsm.ChangeState(new IdleState(fsm));
                    return;
                }

                itemDrop.Load();

                if (!ObjectDB.instance.TryGetItemPrefab(plantData.DroppedName, out var drop))
                {
                    Jotunn.Logger.LogInfo($"I {fsm.TamedName} could not get item prefab for {plantData.DroppedName}");
                    fsm.ChangeState(new IdleState(fsm));
                    return;
                }

                var inventory = fsm.Humanoid.GetInventory();
                if (inventory == null)
                {
                    Jotunn.Logger.LogInfo($"I {fsm.TamedName} has no inventory");
                    fsm.ChangeState(new IdleState(fsm));
                    return;
                }

                var expectedName = plantData.DroppedName;
                if (itemDrop.name.Replace("(Clone)", "").Trim() == expectedName || itemDrop.m_itemData?.m_dropPrefab?.name.Replace("(Clone)", "").Trim() == expectedName)
                {
                    if (!inventory.CanAddItem(drop))
                    {
                        Jotunn.Logger.LogInfo($"I {fsm.TamedName} cannot add {drop.name} to inventory");
                        fsm.ChangeState(new IdleState(fsm));
                        return;
                    }

                    if (!inventory.AddItem(drop, 1))
                    {
                        Jotunn.Logger.LogInfo($"I {fsm.TamedName} failed to add {drop.name} to inventory");
                        fsm.ChangeState(new IdleState(fsm));
                        return;
                    }

                    Jotunn.Logger.LogInfo($"I {fsm.TamedName} added the dropped crop to inventory");
                    ZNetScene.instance.Destroy(droppedCrop.gameObject);

                    addedCrop = true;
                    //fsm.ChangeState(new PlantCropState(fsm));
                    return;
                }
                else
                {
                    Jotunn.Logger.LogInfo($"Wrong dropped item found. Expected {expectedName}, found {itemDrop.name}");
                }

                
            }
            else {
                Jotunn.Logger.LogInfo($"I {fsm.TamedName} have returned null in my search for dropped crop");
            }

            if (pickupTimer >= PickupSearchDuration && addedCrop == true) {
                Jotunn.Logger.LogInfo($"Added all nearby drops that time would allow");
                fsm.ChangeState(new PlantCropState(fsm));
                return;
            }

            if (pickupTimer >= PickupSearchDuration)
            {
                Jotunn.Logger.LogInfo($"I {fsm.TamedName} could not find the dropped crop after harvesting");
                fsm.CurrentPickable = null;
                fsm.ChangeState(new IdleState(fsm)); // or IdleState if you prefer
                return;
            }
        }

        
    }
}
