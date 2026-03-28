using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Eleon;
using Eleon.Modding;

namespace DemoMod
{
    // Client mod

    // Class implementing both the new IMod and the legacy ModInterface interfaces as both are available on dedi side
    public class DemoModDedi : IMod, ModInterface
    {
        IModApi modApi;
        ModGameAPI legacyModApi;

        // ----- IMod methods -------------------------------------------------

        // Called once early when the host process starts - treat this like a constructor for your mod
        public void Init(IModApi modApi)
        {
            this.modApi = modApi;

            modApi.Log("Dedi mod initialized");

            modApi.Log($"GameTime (ticks): {modApi.Application.GameTicks}");
        }

        // Called once just before the game is shut down
        // You may use this like a Dispose method for your mod to release unmanaged resources
        public void Shutdown()
        {
            modApi.Log("Dedi mod shutdown");
        }


        // ----- ModInterface methods -----------------------------------------

        // Called once early when the host process starts - treat this like a constructor for your mod
        public void Game_Start(ModGameAPI legacyModApi)
        {
            this.legacyModApi = legacyModApi;
        }

        // Called once just before the game is shut down
        // You may use this like a Dispose method for your mod to release unmanaged resources
        public void Game_Exit()
        {
        }

        public void Game_Event(CmdId eventId, ushort seqNr, object data)
        {
        }

        // called each frame - don't waste time here!
        public void Game_Update()
        {
        }
    }
}
