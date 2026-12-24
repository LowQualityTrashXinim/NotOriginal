using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.Utilities;
using NotOriginal.Common.Players;
using NotOriginal.Content.Items.Consumables;
using NotOriginal.Content.NPCs.Roguelike;

namespace NotOriginal.Common.Roguelike
{
	/// <summary>
	/// Death in a run: you lose everything you carry and every permanent upgrade, respawn with the starting kit, and the
	/// world goes back to depth 0. A character keeps its gear when it first walks into a run.
	/// </summary>
	public class RunPlayer : ModPlayer
	{
		bool wipeOnRespawn;

		public override void OnEnterWorld() {
			if (!RunSystem.Active) return;
			EnsureHook();
			string boss = Lang.GetNPCNameValue(RunSystem.Boss.Npc.Type);
			Main.NewText(Language.GetTextValue("Mods.NotOriginal.Roguelike.DepthStart", RunSystem.Depth, RunDatabase.LastDepth, boss), 220, 180, 255);
			if (RunSystem.State == RunSystem.BossState.Defeated) Main.NewText(Language.GetTextValue("Mods.NotOriginal.Roguelike.UseSigil"), 255, 220, 120);
		}

		public override void Kill(double damage, int hitDirection, bool pvp, PlayerDeathReason damageSource) {
			if (!RunSystem.Active) return;
			wipeOnRespawn = true;
			if (Main.netMode != NetmodeID.MultiplayerClient) RunSystem.RequestReset();
			if (Player.whoAmI == Main.myPlayer) Main.NewText(Language.GetTextValue("Mods.NotOriginal.Roguelike.Died", RunSystem.Depth), 255, 90, 90);
		}

		public override void OnRespawn() {
			if (!RunSystem.Active || !wipeOnRespawn) return;
			wipeOnRespawn = false;
			if (Player.whoAmI == Main.myPlayer) Wipe();
			if (Main.netMode != NetmodeID.MultiplayerClient && RunSystem.ResetPending) RunSystem.ResetRun();
		}

		/// <summary>Strips the character back to a fresh run: items, money, storage, buffs and permanent upgrades.</summary>
		void Wipe() {
			foreach (Item i in Player.inventory) i.TurnToAir();
			foreach (Item i in Player.armor) i.TurnToAir();
			foreach (Item i in Player.dye) i.TurnToAir();
			foreach (Item i in Player.miscEquips) i.TurnToAir();
			foreach (Item i in Player.miscDyes) i.TurnToAir();
			foreach (Item i in Player.bank.item) i.TurnToAir();
			foreach (Item i in Player.bank2.item) i.TurnToAir();
			foreach (Item i in Player.bank3.item) i.TurnToAir();
			foreach (Item i in Player.bank4.item) i.TurnToAir();
			Player.trashItem.TurnToAir();
			Main.mouseItem.TurnToAir();
			for (int b = Player.MaxBuffs - 1; b >= 0; b--) {
				if (Player.buffType[b] > 0) Player.DelBuff(b);
			}
			Player.statLifeMax = 100;
			Player.statManaMax = 20;
			Player.extraAccessory = false;
			Player.ateArtisanBread = false;
			Player.usedAegisCrystal = Player.usedAegisFruit = Player.usedArcaneCrystal = false;
			Player.usedGalaxyPearl = Player.usedGummyWorm = Player.usedAmbrosia = false;
			EmpowermentPlayer emp = Player.GetModPlayer<EmpowermentPlayer>();
			emp.power = 1;
			emp.bossesBeaten.Clear();

			int slot = 0;
			void Give(int type, int stack) {
				if (type <= 0 || slot >= 50) return;
				Item item = new Item(type);
				item.stack = System.Math.Min(stack, item.maxStack);
				Player.inventory[slot++] = item;
			}
			foreach (var (item, stack) in RunDatabase.StartingKit) Give(item, stack);
			Give(RunLoot.Card(0, new UnifiedRandom(Main.rand.Next())), 1);
			Give(ModContent.ItemType<OmenOfTrials>(), 1);
			EnsureHook();
			Player.statLife = Player.statLifeMax;
			Player.statMana = Player.statManaMax;
		}

		/// <summary>Chests and side rooms need a hook to reach: give one (in the hook slot) to anyone in a run without one.</summary>
		void EnsureHook() {
			if (!Player.miscEquips[4].IsAir) return;
			foreach (Item i in Player.inventory) {
				if (!i.IsAir && i.shoot > ProjectileID.None && Main.projHook[i.shoot]) return;
			}
			Player.miscEquips[4] = new Item(RunDatabase.StartingHook);
		}

		public override void PostBuyItem(NPC vendor, Item[] shopInventory, Item item) {
			if (vendor.type != ModContent.NPCType<WanderingPeddler>()) return;
			int i = RunSystem.Shop.FindIndex(e => e.Once && e.Type == item.type);
			if (i >= 0) RunSystem.Shop.RemoveAt(i);
		}
	}
}
