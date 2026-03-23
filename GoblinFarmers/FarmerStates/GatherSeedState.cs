using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using GoblinFarmers.Utils;
using UnityEngine;

namespace GoblinFarmers.FarmerStates
{
    public class GatherSeedState : IState
    {
        private FarmerStateMachine fsm;
        private const float ChestReachRange = 2f;
    

        public GatherSeedState(FarmerStateMachine fsm)
        {
            this.fsm = fsm;
        }

        public void OnEnter()
        {
            Jotunn.Logger.LogInfo($"I {fsm.TamedName} have entered the SEED GATHER state");
        }

        public void OnExit()
        {
            Jotunn.Logger.LogInfo($"I {fsm.TamedName} have exited the SEED GATHER state");
       
        }

        public void Tick(float dt)
        {
            if (fsm.MonsterAI.GetFollowTarget() != null)
            {
                fsm.ChangeState(new FollowState(fsm));
                return;
            }

            if (fsm.CurrentSeedChest == null || string.IsNullOrEmpty(fsm.CurrentSeed) || string.IsNullOrEmpty(fsm.CurrentPlant))
            {
                fsm.ChangeState(new IdleState(fsm));
                return;
            }

            

            if (MovementUtils.IsCloseToTarget(fsm.transform.position,fsm.CurrentSeedChest.transform.position,ChestReachRange))
            {
                Inventory chestInventory = fsm.CurrentSeedChest.GetInventory();

                if (chestInventory == null)
                {
                    Jotunn.Logger.LogInfo($"I {fsm.TamedName} was walking towards the chest, but have discovered it is null");
                    fsm.ChangeState(new IdleState(fsm));
                    return;
                }

                

                bool stillHasSeed = ContainerUtils.InventoryHasRequiredSeeds(chestInventory, fsm.CurrentSeed);

                if (!stillHasSeed)
                {
                    Jotunn.Logger.LogInfo($"I {fsm.TamedName} reached the chest, but the seed {fsm.CurrentSeed} was no longer inside");
                    fsm.ChangeState(new IdleState(fsm));
                    return;
                }

                Jotunn.Logger.LogInfo($"I {fsm.TamedName} reached the chest and confirmed the seed {fsm.CurrentSeed} is still inside");

                var seed = ContainerUtils.FindItemInInventory(chestInventory, fsm.CurrentSeed);

                if (seed != null)
                {
                    if (ObjectDB.instance == null)
                    {
                        Jotunn.Logger.LogInfo($"I {fsm.TamedName} could not find ObjectDB instance");
                        fsm.ChangeState(new IdleState(fsm));
                        return;
                    }

                    if (!fsm.ValidPlants.TryGetValue(fsm.CurrentPlant, out Plant plantData))
                    {
                        Jotunn.Logger.LogInfo($"I {fsm.TamedName} could not find plant data for {fsm.CurrentPlant}");
                        fsm.ChangeState(new IdleState(fsm));
                        return;
                    }

                    var seedPrefab = ObjectDB.instance.GetItemPrefab(plantData.SeedPrefabName);

                    if (seedPrefab != null)
                    {
                        if (fsm.Humanoid.GetInventory().CanAddItem(seedPrefab))
                        {
                            chestInventory.RemoveOneItem(seed);
                            Jotunn.Logger.LogInfo($"I {fsm.TamedName} have removed {seed.m_shared.m_name} from the chest");

                            if (fsm.Humanoid.GetInventory().AddItem(seedPrefab, 1))
                            {
                                Jotunn.Logger.LogInfo($"I {fsm.TamedName} was able to add {seed.m_shared.m_name} to my inventory!");
                                fsm.ChangeState(new WalkToCropState(fsm));
                                return;
                            }
                            else {
                                Jotunn.Logger.LogInfo($"I {fsm.TamedName} failed to add {seed.m_shared.m_name} to my inventory!");
                                fsm.ChangeState(new IdleState(fsm));
                                return;
                            }
                            
                        }
                        else
                        {
                            Jotunn.Logger.LogInfo($"I {fsm.TamedName} was not able to add {seed.m_shared.m_name} to my inventory! Curse you Odin!");
                            fsm.ChangeState(new IdleState(fsm));
                            return;
                        }
                    }
                    else
                    {
                        Jotunn.Logger.LogInfo($"I {fsm.TamedName} was not able to add {seed.m_shared.m_name} to my inventory since the seed prefab is null");
                        fsm.ChangeState(new IdleState(fsm));
                        return;
                    }
                }
                else
                {
                    Jotunn.Logger.LogInfo($"I {fsm.TamedName} reached the chest, but right when I gave a double check to look the seed was gone!");
                    fsm.ChangeState(new IdleState(fsm));
                    return;
                }
            }

            MovementUtils.MoveTowardTarget(fsm.transform.position,fsm.CurrentSeedChest.transform.position,fsm);
        }

        

        
    }
}