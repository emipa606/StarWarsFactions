using System.Collections.Generic;
using System.Linq;
using Verse;

namespace SWFactions;

public class SlotLoadable : Thing, IThingHolder
{
    private ThingOwner<Thing> contents;
    private Thing owner;

    public SlotLoadable()
    {
    }

    public SlotLoadable(SlotLoadableDef slotDef, Thing slotOwner)
    {
        def = slotDef;
        owner = slotOwner;
        contents = new ThingOwner<Thing>(this, false);
        ThingIDMaker.GiveIDTo(this);
    }

    public SlotLoadableDef SlotDef => (SlotLoadableDef)def;
    public Thing SlotOccupant => contents?.FirstOrDefault();
    public List<ThingDef> SlottableThingDefs => SlotDef.slottableThingDefs ?? [];

    public ThingOwner GetDirectlyHeldThings()
    {
        return contents;
    }

    public void GetChildHolders(List<IThingHolder> outChildren)
    {
        ThingOwnerUtility.AppendThingHoldersFromThings(outChildren, contents);
    }

    public bool IsEmpty()
    {
        return SlotOccupant == null;
    }

    public bool CanLoad(ThingDef itemDef)
    {
        return SlottableThingDefs.Contains(itemDef);
    }

    public override void ExposeData()
    {
        base.ExposeData();
        Scribe_References.Look(ref owner, "owner");
        Scribe_Deep.Look(ref contents, "contents", this);
        contents ??= new ThingOwner<Thing>(this, false);
    }

    public bool TryLoadSlot(Thing item, bool replace)
    {
        if (!replace && !IsEmpty())
        {
            return false;
        }

        TryEmptySlot();
        return item != null && CanLoad(item.def) && contents.TryAdd(item);
    }

    public bool TryEmptySlot()
    {
        if (contents.NullOrEmpty())
        {
            return true;
        }

        var map = GetMap();
        return map != null && contents.TryDropAll(GetPosition(), map, ThingPlaceMode.Near);
    }

    private Map GetMap()
    {
        return (owner?.ParentHolder as Pawn_EquipmentTracker)?.pawn.Map ?? owner?.Map;
    }

    private IntVec3 GetPosition()
    {
        return (owner?.ParentHolder as Pawn_EquipmentTracker)?.pawn.Position ?? owner?.Position ?? IntVec3.Invalid;
    }
}