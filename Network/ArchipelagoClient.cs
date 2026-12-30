using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using ArchipelaGalaxy.Helpers;
using ArchipelaGalaxy.Views;
using Archipelago.MultiClient.Net;
using Archipelago.MultiClient.Net.BounceFeatures.DeathLink;
using Archipelago.MultiClient.Net.Enums;
using Archipelago.MultiClient.Net.Helpers;
using Archipelago.MultiClient.Net.Models;
using Archipelago.MultiClient.Net.Packets;
using Avalonia.Threading;

namespace ArchipelaGalaxy.Network;
class ArchipelagoClient
{
    public const string GameName = "Super Mario Galaxy 2";

    public ArchipelagoSession session;
    public string server;
    public string? playerName;
    public LoginSuccessful? login;
    public DeathLinkService? deathLink;

    public static ArchipelagoClient? sInstance;
    public static Queue<ArchipelagoAction> actions = [];
    public Thread actionThread;

    public ArchipelagoClient (string server)
    {
        session = ArchipelagoSessionFactory.CreateSession(server);
        this.server = server;
        session.Items.ItemReceived += ReceiveItem;
        session.DataStorage["CurrentZone"] = 0xFFFF;
        sInstance = this;
        this.actionThread = new Thread(new ThreadStart(() => ExecuteActions()));
        NetworkHelper.ArchipelagoClient = this;
    }

    public void ExecuteActions ()
    {
        while (true)
        {
            if (login is null || actions.Count == 0)
            {
                continue;
            }
            var action = actions.Peek();
            try
            {
                if (action is ActionSendDeath death)
                {
                    if (deathLink is null) 
                        continue;
                    death.Init(deathLink, playerName!);
                }
                action.Execute(session);
                actions.Dequeue();
            }
            catch (Exception e)
            {
                _ = ErrorWindowHelper.ShowError("Network Error: Socket Closed", $"While trying to send a packet, the Socket connection to Archipelago was closed.\nPlease click \"Connect\" to try again.\n\n{e}");
                login = null;
                MainWindowHelper.DisconnectArchipelago();
            }
        }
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
            result = session.TryConnectAndLogin(GameName, slotName, ItemsHandlingFlags.AllItems, new("0.6.7"));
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
            await ErrorWindowHelper.ShowError("Failed to connect!", errorMsg, true);
            return false;
        }

        login = (LoginSuccessful)result;

        if (Archipelago.Patch.sInstance!.Options!.death_link != 0)
        {
            deathLink = session.CreateDeathLinkService();
            deathLink.EnableDeathLink();
            deathLink.OnDeathLinkReceived += ReceiveDeath;
        }

        this.actionThread.Start();
        MainWindowHelper.ConnectArchipelago();
        return true;
    }

    public void ReceiveItem (ReceivedItemsHelper helper)
    {
        var item = helper.PeekItem();
        Console.WriteLine($"Received {item.ItemName} from {item.Player.Name}");

        var packet = new Packets.ReceiveItemPacket();
        packet.Init((uint)item.ItemId);
        NetworkHelper.GameClient!.sender.packets.Enqueue(packet);
        NetworkHelper.GameClient!.sender.notifyEntries.Enqueue(new () {
            itemName = item.ItemName,
            userName = item.Player.Name,
            notifyType = (
                Archipelago.Patch.sInstance!.Name == item.Player.Name
                ? Packets.NotifyItemPacket.NotifyType.Self
                : Packets.NotifyItemPacket.NotifyType.Receive)
        });

        helper.DequeueItem();
    }

    public void ReceiveDeath (DeathLink death)
    {
        var packet = new Packets.DeathLinkPacket();
        packet.Init();
        NetworkHelper.GameClient!.sender.packets.Enqueue(packet);
        NetworkHelper.GameClient!.sender.notifyEntries.Enqueue(new () {
            itemName = "Death Link",
            userName = death.Source,
            notifyType = (
                Archipelago.Patch.sInstance!.Name == death.Source
                ? Packets.NotifyItemPacket.NotifyType.Self
                : Packets.NotifyItemPacket.NotifyType.Receive)
        });
    }

    public static void SendLocation (uint id)
    {
        var action = new ActionSendLocation();
        action.Init(id);
        actions.Enqueue(action);
    }

    public static void SendDeath ()
    {
        var action = new ActionSendDeath();
        actions.Enqueue(action);
    }

    public static void SendZoneUpdate (uint zone)
    {
        var action = new ActionZoneUpdate();
        action.Init(zone);
        actions.Enqueue(action);
    }
}