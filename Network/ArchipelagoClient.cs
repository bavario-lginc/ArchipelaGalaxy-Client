using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using ArchipelaGalaxy.Views;
using Archipelago.MultiClient.Net;
using Archipelago.MultiClient.Net.BounceFeatures.DeathLink;
using Archipelago.MultiClient.Net.Enums;
using Archipelago.MultiClient.Net.Helpers;
using Archipelago.MultiClient.Net.Packets;
using Avalonia.Threading;

class ArchipelagoClient
{
    public enum DeathCause
    {
        Generic,
        BlackHole,
        DeathArea,
        TimeOut,
        Drown
    }
    public struct GalaxyScenario(byte GalaxyId, byte ScenarioId)
    {
        byte galaxyId = GalaxyId;
        byte scenarioId = ScenarioId;
    }
    public const string GameName = "Super Mario Galaxy 2";

    public ArchipelagoSession session;
    public string server;
    public string? playerName;
    public LoginSuccessful? login;
    public DeathLinkService? deathLink;

    public static ArchipelagoClient? sInstance;

    public ArchipelagoClient (string server)
    {
        session = ArchipelagoSessionFactory.CreateSession(server);
        this.server = server;
        session.Items.ItemReceived += ReceiveItem;
        session.DataStorage["CurrentZone"] = 0xFFFF;
        sInstance = this;
        Network.ArchipelagoClient = this;
    }

    public async Task<bool> Connect (string slotName, string password)
    {
        if (Archipelago.Config.sInstance is null)
            {
                var patch = await Dispatcher.UIThread.InvokeAsync(Archipelago.Patch.OpenPatch);
                if (patch is null) 
                    return false;
            }

        LoginResult result;
        try
        {
            result = session.TryConnectAndLogin(GameName, slotName, ItemsHandlingFlags.AllItems, new("0.6.8"));
            playerName = slotName;
        }
        catch (Exception e)
        {
            result = new LoginFailure(e.GetBaseException().Message);
        }

        if (!result.Successful)
        {
            LoginFailure failure = (LoginFailure)result;
            string errorMsg = $"Connecting to {server} as {slotName} failed with the following errors:\n";
            foreach (string error in failure.Errors)
            {
                errorMsg += $"\n- {error}";
            }
            foreach (ConnectionRefusedError error in failure.ErrorCodes)
            {
                errorMsg += $"\n- {error}";
            }
            var errorWindow = new ErrorWindow("Failed to connect!", errorMsg);
            errorWindow.Show();
            return false;
        }

        login = (LoginSuccessful)result;

        if (Archipelago.Patch.sInstance!.Options!.death_link != 0)
        {
            deathLink = session.CreateDeathLinkService();
            deathLink.EnableDeathLink();
            deathLink.OnDeathLinkReceived += ReceiveDeath;
        }

        return true;
    }

    public void ReceiveItem (ReceivedItemsHelper helper)
    {
        var item = helper.PeekItem();
        Console.WriteLine($"Received {item.ItemName} from {item.Player.Name}");
        Network.GameClient!.sender.SendItem((uint)item.ItemId);
        Network.GameClient!.sender.SendNotifyItem(item.ItemName, item.Player.Name, GameClient.Sender.NotifyType.Receive);
        helper.DequeueItem();
    }

    public void ReceiveDeath (DeathLink death)
    {
        Network.GameClient!.sender.SendDeath();
    }

    public bool SendLocations (long[] ids)
    {
        try {
            session.Locations.CompleteLocationChecks(ids);
            return true;
        }
        catch (Exception e)
        {
            var errorWindow = new ErrorWindow("Network Error: Socket Closed", $"While trying to send a location, the Socket connection to Archipelago was closed.\n\n{e}");
            errorWindow.Show();
            return false;
        }
    }

    public bool SendDeath (DeathCause cause)
    {
        if (deathLink is null) 
            return false;
        deathLink.SendDeathLink(new DeathLink(playerName, cause switch
        {
            DeathCause.BlackHole => "Sucked into a Black Hole.",
            DeathCause.DeathArea => "Fell off.",
            DeathCause.TimeOut => "Took too long.",
            DeathCause.Drown => "Drowned.",
            _ => "Died."
        }));
        return true;
    }

    public bool SendZoneUpdate (uint zone)
    {
        session.DataStorage["CurrentZone"] = zone;
        return true;
    }
}