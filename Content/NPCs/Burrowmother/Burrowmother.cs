using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent.Bestiary;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Systems;
using NotOriginal.Common.Templates;
using NotOriginal.Common.Utilities;
using NotOriginal.Content.Items.Consumables;
using NotOriginal.Content.Items.Materials;
using NotOriginal.Content.Items.Placeable;
using NotOriginal.Content.Items.Weapons.Magic;
using NotOriginal.Content.Items.Weapons.Melee;
using NotOriginal.Content.Items.Weapons.Ranged;
using NotOriginal.Content.Items.Weapons.Summon;
using NotOriginal.Content.NPCs.Enemies;

namespace NotOriginal.Content.NPCs.Burrowmother
{
	/// <summary>Burrowmother: a giant mole that tunnels under you. Underground, after King Slime.</summary>
	[AutoloadBossHead]
	public class Burrowmother : W6BossBase
	{
		private enum Attack { Tunnel, Charge, Brood }

		protected override W6Boss BossId => W6Boss.Burrowmother;
		protected override int MaterialType => ModContent.ItemType<Loamhide>();
		protected override int[] Weapons => new[] { ModContent.ItemType<Clawpick>(), ModContent.ItemType<PebbleShotsling>(), ModContent.ItemType<GeodeWand>(), ModContent.ItemType<BurrowlingStaff>() };
		protected override int BagType => ModContent.ItemType<BurrowmotherBag>();
		protected override int TrophyType => ModContent.ItemType<BurrowmotherTrophyItem>();
		protected override IBestiaryInfoElement Biome => BestiaryDatabaseNPCsPopulator.CommonTags.SpawnConditions.Biomes.Underground;

		private Attack Current => (Attack)(int)StateRaw;
		private bool PhaseTwo => Phase >= 1;
		private static readonly Attack[] cycle = { Attack.Tunnel, Attack.Charge, Attack.Tunnel, Attack.Brood };

		public override void SetStaticDefaults() {
			base.SetStaticDefaults();
			Main.npcFrameCount[Type] = 4;
		}

		public override void SetDefaults() {
			NPC.width = 76;
			NPC.height = 52;
			BossDefaults(2600, 8, 22, MusicID.Boss1, 1);
			NPC.HitSound = SoundID.NPCHit1;
			NPC.DeathSound = SoundID.NPCDeath8;
		}

		private void Next() {
			if (!IsServer) {
				return; // the server picks the next attack and syncs it
			}
			Counter = 0;
			NPC.localAI[1] = (NPC.localAI[1] + 1) % cycle.Length;
			SetState((int)cycle[(int)NPC.localAI[1]]);
		}

		public override void AI() {
			if (!UpdateTarget(out Player player)) {
				return;
			}
			if (Phase == 0 && NPC.life < NPC.lifeMax / 2 && IsServer) {
				Phase = 1;
				NPC.netUpdate = true;
				SoundEngine.PlaySound(SoundID.Roar, NPC.Center);
			}
			Timer++;
			if (PhaseTwo && IsServer && Main.GameUpdateCount % 90 == 0) {
				// Phase 2: the brood throws dirt clods.
				foreach (NPC n in Main.ActiveNPCs) {
					if (n.type == ModContent.NPCType<Burrowling>()) {
						Fan(n.Center, player.Center, 1, 0f, 8f, 12, HColor.Earth, 0, false);
					}
				}
			}
			switch (Current) {
				case Attack.Tunnel:
					TunnelAttack(player);
					break;
				case Attack.Charge:
					ChargeAttack(player);
					break;
				case Attack.Brood:
					BroodAttack(player);
					break;
			}
			NPC.spriteDirection = NPC.direction = NPC.velocity.X >= 0 ? 1 : -1;
			if (Collision.SolidCollision(NPC.position, NPC.width, NPC.height) && Main.rand.NextBool(2)) {
				Dust.NewDustDirect(NPC.position, NPC.width, NPC.height, DustID.Dirt, 0, 0, 0, default, 1.2f);
			}
		}

		// Dig under the player, warn, then erupt upward and spray pebbles.
		private void TunnelAttack(Player player) {
			int digTime = PhaseTwo ? 50 : 70;
			if (Timer == 1 && Counter == 0) {
				EatBrood();
			}
			if (Timer < digTime) {
				HoverTo(player.Center + new Vector2(0, 260f), 12f, 0.1f);
				NPC.rotation = NPC.velocity.X * 0.03f;
			}
			else if (Timer < digTime + 30) {
				NPC.velocity *= 0.8f;
				if (Main.netMode != NetmodeID.Server) {
					Dust.NewDustPerfect(new Vector2(NPC.Center.X + Main.rand.NextFloat(-40, 40), player.Bottom.Y), DustID.Dirt, new Vector2(0, -3f), 0, default, 1.3f);
				}
			}
			else if (Timer == digTime + 30) {
				NPC.velocity = new Vector2(0, -17f);
				SoundEngine.PlaySound(SoundID.Item14, NPC.Center);
			}
			else if (Timer == digTime + 52) {
				Fan(NPC.Center, player.Center, PhaseTwo ? 7 : 5, 1.2f, 8f, 16, HColor.Earth, 3, false);
			}
			else if (Timer > digTime + 30) {
				NPC.velocity.Y += 0.55f;
				NPC.rotation += 0.05f * NPC.direction;
				if (Timer > digTime + 100) {
					NPC.rotation = 0f;
					if (PhaseTwo || Main.masterMode) {
						CaveIn(player);
					}
					int leaps = 1 + (PhaseTwo ? 1 : 0) + (Main.expertMode ? 1 : 0);
					if (++Counter < leaps) {
						Timer = digTime - 20;
					}
					else {
						Next();
					}
				}
			}
		}

		// Burrowlings still alive when she digs are eaten: 5% life each (8% in Master Mode).
		private void EatBrood() {
			if (!IsServer) {
				return;
			}
			int type = ModContent.NPCType<Burrowling>();
			int heal = (int)(NPC.lifeMax * (Main.masterMode ? 0.08f : 0.05f));
			foreach (NPC n in Main.ActiveNPCs) {
				if (n.type != type) {
					continue;
				}
				for (int i = 0; i < 15; i++) {
					Dust.NewDust(n.position, n.width, n.height, DustID.Blood, 0f, -2f);
				}
				n.active = false;
				n.netUpdate = true;
				NPC.life = System.Math.Min(NPC.lifeMax, NPC.life + heal);
				NPC.HealEffect(heal);
				NPC.netUpdate = true;
			}
		}

		// Landing shakes the ceiling: rocks fall in a spread over the player.
		private void CaveIn(Player player) {
			SoundEngine.PlaySound(SoundID.Item70, player.Center);
			int rocks = Main.masterMode ? 8 : 6;
			for (int i = 0; i < rocks; i++) {
				float x = player.Center.X + (i - (rocks - 1) / 2f) * 110f + Main.rand.NextFloat(-30f, 30f);
				Falling(new Vector2(x, player.Center.Y - 420f), 45, 16, HColor.Earth);
			}
		}

		private void ChargeAttack(Player player) {
			int windup = PhaseTwo ? 20 : 28;
			int dashes = PhaseTwo ? 3 : 2;
			if (Timer < windup) {
				HoverTo(player.Center + new Vector2(player.Center.X < NPC.Center.X ? 380 : -380, 0), 11f, 0.12f);
			}
			else if (Timer == windup) {
				NPC.velocity = (player.Center - NPC.Center).SafeNormalize(Vector2.UnitX) * 14f;
				SoundEngine.PlaySound(SoundID.Item74 with { Pitch = -0.4f }, NPC.Center);
			}
			else if (Timer > windup + 35) {
				Timer = 0;
				if (++Counter >= dashes) {
					Next();
				}
			}
			NPC.rotation = NPC.velocity.ToRotation() * 0.15f;
		}

		private void BroodAttack(Player player) {
			HoverTo(player.Center + new Vector2(0, -200f), 6f, 0.05f);
			if (Timer == 30 && IsServer && NPC.CountNPCS(ModContent.NPCType<Burrowling>()) < 4) {
				for (int i = 0; i < (PhaseTwo ? 3 : 2); i++) {
					NPC.NewNPC(NPC.GetSource_FromAI(), (int)NPC.Center.X + Main.rand.Next(-60, 60), (int)NPC.Center.Y, ModContent.NPCType<Burrowling>());
				}
			}
			if (PhaseTwo && Timer >= 40 && Timer <= 100 && Timer % 10 == 0) {
				Falling(new Vector2(player.Center.X + Main.rand.NextFloat(-400f, 400f), player.Center.Y - 420f), 40, 18, HColor.Earth);
			}
			if (Timer > 150) {
				Next();
			}
		}

		public override void HitEffect(NPC.HitInfo hit) {
			if (Main.netMode == NetmodeID.Server) {
				return;
			}
			for (int i = 0; i < (NPC.life <= 0 ? 50 : 4); i++) {
				Dust.NewDust(NPC.position, NPC.width, NPC.height, DustID.Dirt, hit.HitDirection * 2f, -1f);
			}
		}
	}
}
