using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Remoting.Contexts;
using System.Text;
using System.Threading.Tasks;
using GoblinFarmers.FarmerStates;
using UnityEngine;

namespace GoblinFarmers
{
    public class FarmerStateMachine : MonoBehaviour
    {
        public Humanoid Humanoid { get; private set; }
        public MonsterAI MonsterAI { get; private set; }
        public Tameable Tameable { get; private set; }
        public ZNetView ZNetView { get; private set; }
        public string TamedName { get; private set; }

        public Dictionary<string,Plant> ValidPlants { get; private set; }
        
        public Pickable CurrentPickable { get; set; }
   
        public Container CurrentSeedChest { get; set; }

        private IState currentState;
        public IState CurrentState => currentState;
        public string CurrentPlant { get; set; }
        public string CurrentSeed { get; set; }
        public Vector3 CurrentPlantPosition { get; set; }
        public ItemDrop CurrentCarriedCrop { get; set; }

        public LayerMask PickableLayerMask { get; private set; }

        public Ship CurrentShip { get; set; }
        

        private bool initialized;

        public PieceTable PieceTable { get; private set; }

        public void Reset() { 
            CurrentPickable = null;
            CurrentSeedChest = null;
            CurrentPlant = null;
            CurrentSeed = null;
           
            CurrentCarriedCrop = null;
        }

        private void Awake()
        {
            Humanoid = GetComponent<Humanoid>();
            MonsterAI = GetComponent<MonsterAI>();
            Tameable = GetComponent<Tameable>();
            ZNetView = GetComponent<ZNetView>();


            PieceTable = Resources.FindObjectsOfTypeAll<PieceTable>()?.SingleOrDefault(pt => pt.gameObject.name == "_CultivatorPieceTable");
            Jotunn.Logger.LogInfo($"About to read cultivator piece table");
            foreach (var piece in PieceTable.m_pieces) {
                Jotunn.Logger.LogInfo($"{piece.name}");
            }
            if (ZNetView != null && ZNetView.GetZDO() != null)
            {
                TamedName = ZNetView.GetZDO().GetString(ZDOVars.s_tamedName);
                Jotunn.Logger.LogInfo($"I, {TamedName} have awoken with this inventory...");
                var tamedInventory = Humanoid.GetInventory();

                foreach (var item in tamedInventory.GetAllItems()) {
                    Jotunn.Logger.LogInfo($"Item: {item.m_shared.m_name} QTY: {item.m_stack}");
                }

            }

            PickableLayerMask = LayerMask.GetMask("piece_nonsolid");

            var carrotPlant = new Plant("Pickable_Carrot", "$item_carrotseeds", "Carrot","CarrotSeeds","sapling_carrot");
            var seedCarrotPlant = new Plant("Pickable_SeedCarrot", "$item_carrot", "CarrotSeeds", "Carrot", "sapling_seedcarrot");
            var onionPlant = new Plant("Pickable_Onion", "$item_onionseeds", "Onion", "OnionSeeds", "sapling_onion");
            var seedOnionPlant = new Plant("Pickable_SeedOnion","$item_onion","OnionSeeds","Onion","sapling_seedonion");
            var turnipPlant = new Plant("Pickable_Turnip","$item_turnipseeds","Turnip","TurnipSeeds","sapling_turnip");
            var seedTurnipPlant = new Plant("Pickable_SeedTurnip","$item_turnip","TurnipSeeds","Turnip","sapling_seedturnip");

            ValidPlants = new Dictionary<string, Plant>() {
                {"Pickable_Carrot", carrotPlant },
                { "Pickable_SeedCarrot",seedCarrotPlant},
                { "Pickable_Onion",onionPlant},
                { "Pickable_SeedOnion",seedOnionPlant}
            };
        }

        public void Initialize()
        {
            if (initialized)
                return;

            initialized = true;
            SetInitialState(new IdleState(this));
        }

        public void ChangeState(IState newState)
        {
            if (newState == null)
                return;

            currentState?.OnExit();
            currentState = newState;
            currentState.OnEnter();
        }

        public void SetInitialState(IState initialState)
        {
            if (initialState == null)
                return;

            currentState = initialState;
            currentState.OnEnter();
        }

        public void Tick(float dt)
        {
            currentState?.Tick(dt);
        }
    }
}
