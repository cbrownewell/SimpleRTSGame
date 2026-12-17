using StateMachine.Abstracts;
using UnitScripts.StateMachines;
using UnitScripts.States.Worker;
using UnityEngine;

[RequireComponent(typeof(ResourceInventory))]
public class WorkerUnit : GameUnit
{
    public IResourceInventory resourceInventory;
    public IStateMachine stateMachine;

    [SerializeField]
    private float awareness;
    public float Awareness { get { return awareness; } }

    [SerializeField]
    GameObject oreBackpack;

    [SerializeField]
    GameObject woodBackpack;

    protected override void Awake()
    {
        base.Awake();
        resourceInventory = GetComponent<IResourceInventory>();
        stateMachine = new WorkerStateMachine(new WorkerIdleState(this), this);


        resourceInventory.InventoryChanged += ToggleBackpack;
    }

    private void Update()
    {
        stateMachine.Tick();
    }

    void ToggleBackpack(ResourceType type) 
    {
        switch (type)
        {
            case ResourceType.NULL:
                SetBackPackState(false, false);
                break;
            case ResourceType.WOOD:
                SetBackPackState(false, true);
                break;
            case ResourceType.IRON:
                SetBackPackState(true, false);
                break;
            default:
                break;
        }
    }

    /// <summary>
    /// Toggles individual backpack models
    /// </summary>
    /// <param name="ore"></param>
    /// <param name="wood"></param>
    void SetBackPackState(bool ore, bool wood) 
    {
        oreBackpack.SetActive(ore);
        woodBackpack.SetActive(wood);
    }

}
