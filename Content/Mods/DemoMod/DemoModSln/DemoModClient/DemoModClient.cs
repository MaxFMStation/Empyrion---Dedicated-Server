using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Eleon;
using Eleon.Modding;

namespace DemoMod
{
    // Client mod

    // Class implementing the new IMod interface as the legacy modding is not available on client side
    public class DemoModClient : IMod
    {
        IModApi modApi;
        bool haveDisplayedPopupMsg = false;

        // Called once early when the host process starts - treat this like a constructor for your mod
        public void Init(IModApi modApi)
        {
            this.modApi = modApi;

            modApi.Log("Client mod initialized");

            // get informed if game has been entered or left
            modApi.Application.GameEntered += OnGameEntered;

            // get informed if a player has sent a chat message
            modApi.Application.ChatMessageSent += OnChatMessageSent;

            // register for updates if needed
            modApi.Application.Update += OnUpdate;
        }

        void OnGameEntered(bool entered)
        {
            if (entered)
            {
                // only set to 'not displayed' if application is client / single player (only there such a message can be displayed)
                haveDisplayedPopupMsg = !(modApi.Application.Mode == ApplicationMode.Client || modApi.Application.Mode == ApplicationMode.SinglePlayer);
            }
        }

        void OnChatMessageSent(MessageData data)
        {
            modApi.Log($"Chat msg to {data.Channel}: {data.Text}");

            // if player wrote a 'echo' message to the server then we respond
            if (data.Channel == Eleon.MsgChannel.Server && data.Text == "echo")
            {
                AnswerAsync();
                modApi.Log("Triggered answer...");
            }
        }

        // Called once just before the game is shut down
        // You may use this like a Dispose method for your mod to release unmanaged resources
        public void Shutdown()
        {
            modApi.Application.Update -= OnUpdate;
            modApi.Application.GameEntered -= OnGameEntered;
            modApi.Application.ChatMessageSent -= OnChatMessageSent;

            modApi.Log("Client mod shutdown");
        }

        // called each frame - don't waste time here!
        public void OnUpdate()
        {
            if (haveDisplayedPopupMsg || modApi.GUI == null || !modApi.GUI.IsWorldVisible)
            {
                return;
            }

            modApi.Log("Showing in-game popup message");
            modApi.GUI.ShowGameMessage("The demo mod says 'Hello' :-)", prio: 1);
            haveDisplayedPopupMsg = true;
        }

        async void AnswerAsync()
        {
            await DelayAsync();

            // Note: Here we are again in the main thread - which is required for communication with the game

            var chatMsg = new MessageData()
            {
                SenderType = Eleon.SenderType.ServerInfo,
                Channel = Eleon.MsgChannel.Server,
                Text = "This is the echo from the Mod"
            };

            modApi.Application.SendChatMessage(chatMsg);
        }

        Task DelayAsync()
        {
            return Task.Factory.StartNew(() => Thread.Sleep(2000)); // sleep in another thread
        }


        // Optional method to be executed via the "mod" console command
        public void ExecCommand(List<string> args)
        {
            if (args != null && args.Count > 0) {
                modApi.GUI.ShowGameMessage($"Demo mod console cmd execution: first arg = {args[0]}", prio: 1);
            }
            else {
                modApi.GUI.ShowGameMessage("Demo mod console cmd execution: no arguments", prio: 1);
            }
        }
    }
}
