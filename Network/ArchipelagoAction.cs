using System;
using System.Threading.Tasks;
using ArchipelaGalaxy.Views;
using Archipelago.MultiClient.Net;
using Archipelago.MultiClient.Net.BounceFeatures.DeathLink;
using Archipelago.MultiClient.Net.Enums;
using Archipelago.MultiClient.Net.Models;

namespace ArchipelaGalaxy.Network;

public abstract class ArchipelagoAction
{
    public enum Type
    {
        SendLocation,
        SendDeath,
        SendZoneUpdate
    }
    public Type type;

    public abstract Task<bool> Execute(ArchipelagoSession session);
}

public class ActionSendLocation : ArchipelagoAction
{
    uint? id;

    public ActionSendLocation ()
    {
        type = Type.SendLocation;
    }
    public void Init (uint id)
    {
        this.id = id;
    }
    public override async Task<bool> Execute (ArchipelagoSession session)
    {
        if (id is null)
            return false;
        try {
            session.Locations.CompleteLocationChecks([(long)id]);
            
            var locData = await session.Locations.ScoutLocationsAsync(HintCreationPolicy.None, [(long)id]);
            ScoutedItemInfo? scoutedItemInfo;
            locData.TryGetValue((long)id, out scoutedItemInfo);
            if (scoutedItemInfo is null)
            {
                Console.WriteLine($"Could not scout location for id {id}.");
                return false;
            }

            if (Archipelago.Patch.sInstance!.Name != scoutedItemInfo.Player.Name)
            {
                NetworkHelper.GameClient!.sender.notifyEntries.Enqueue(new () {
                    itemName = scoutedItemInfo.ItemName,
                    userName = scoutedItemInfo.Player.Name,
                    notifyType = (
                        Archipelago.Patch.sInstance!.Name == scoutedItemInfo.Player.Name
                        ? Packets.NotifyItemPacket.NotifyType.Self
                        : Packets.NotifyItemPacket.NotifyType.Send)
                });
            }

            return true;
        }
        catch (Exception e)
        {
            var errorWindow = new ErrorWindow("Network Error: Socket Closed", $"While trying to send a location, the Socket connection to Archipelago was closed.\n\n{e}");
            errorWindow.Show();
            return false;
        }
    }
}

public class ActionSendDeath : ArchipelagoAction
{
    /*public enum DeathCause
    {
        Generic,
        BlackHole,
        DeathArea,
        TimeOut,
        Drown
    }*/
    DeathLinkService? deathLink;
    string? playerName;

    public ActionSendDeath ()
    {
        type = Type.SendDeath;
    }
    public void Init (DeathLinkService deathLink, string playerName)
    {
        this.deathLink = deathLink;
        this.playerName = playerName;
    }
    public override async Task<bool> Execute (ArchipelagoSession session)
    {
        if (deathLink is null) 
            return false;
        /*deathLink.SendDeathLink(new DeathLink(playerName, cause switch
        {
            DeathCause.BlackHole => "Sucked into a Black Hole.",
            DeathCause.DeathArea => "Fell off.",
            DeathCause.TimeOut => "Took too long.",
            DeathCause.Drown => "Drowned.",
            _ => "Died."
        }));*/
        deathLink.SendDeathLink(new DeathLink(playerName, "Died."));
        return true;
    }
}

public class ActionZoneUpdate : ArchipelagoAction
{
    /*public enum DeathCause
    {
        Generic,
        BlackHole,
        DeathArea,
        TimeOut,
        Drown
    }*/
    uint? zone;

    public ActionZoneUpdate ()
    {
        type = Type.SendZoneUpdate;
    }
    public void Init (uint zone)
    {
        this.zone = zone;
    }
    public override async Task<bool> Execute (ArchipelagoSession session)
    {
        if (zone is null) 
            return false;
        session.DataStorage["CurrentZone"] = zone;
        return true;
    }
}