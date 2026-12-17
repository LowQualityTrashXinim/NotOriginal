using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent.Bestiary;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Systems;
using NotOriginal.Content.Items.Accessories;
using NotOriginal.Content.Items.Consumables;
using NotOriginal.Content.Items.Materials;
using NotOriginal.Content.Items.Placeable;
using NotOriginal.Content.Items.Weapons.Magic;
using NotOriginal.Content.Items.Weapons.Melee;
using NotOriginal.Content.Items.Weapons.Ranged;
using NotOriginal.Content.Items.Weapons.Summon;
using NotOriginal.Content.NPCs.Enemies;
using NotOriginal.Content.Projectiles.Hostile;

namespace NotOriginal.Content.NPCs.Wave6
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
					if (++Counter < (PhaseTwo ? 2 : 1)) {
						Timer = digTime - 20;
					}
					else {
						Next();
					}
				}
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

namespace NotOriginal.Content.Items.Consumables
{
	public class WrigglingLure : BossSummonItem
	{
		protected override int BossType => ModContent.NPCType<NPCs.Wave6.Burrowmother>();
		protected override bool ValidSpot(Player player) => NPC.downedSlimeKing && (player.ZoneDirtLayerHeight || player.ZoneRockLayerHeight);

		public override void SetDefaults() {
			base.SetDefaults();
			Item.rare = ItemRarityID.Blue;
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.Worm, 3).AddIngredient(ItemID.DirtBlock, 25).AddRecipeGroup(RecipeGroupID.IronBar, 3).AddTile(TileID.WorkBenches).Register();
		}
	}

	public class BurrowmotherBag : NPCs.W6Bag
	{
		protected override int BossType => ModContent.NPCType<NPCs.Wave6.Burrowmother>();
		protected override int MaterialType => ModContent.ItemType<Materials.Loamhide>();
		protected override int[] Weapons => new[] { ModContent.ItemType<Weapons.Melee.Clawpick>(), ModContent.ItemType<Weapons.Ranged.PebbleShotsling>(),
			ModContent.ItemType<Weapons.Magic.GeodeWand>(), ModContent.ItemType<Weapons.Summon.BurrowlingStaff>() };
		protected override int ExpertItem => ModContent.ItemType<Accessories.LoamHeart>();
	}

	public class UnlitLantern : BossSummonItem
	{
		protected override int BossType => ModContent.NPCType<NPCs.Wave6.Lanternkeeper>();
		protected override bool ValidSpot(Player player) => (NPC.downedBoss2) && !Main.dayTime && player.ZoneOverworldHeight;

		public override void SetDefaults() {
			base.SetDefaults();
			Item.rare = ItemRarityID.Green;
		}

		public override void AddRecipes() {
			CreateRecipe().AddRecipeGroup(RecipeGroupID.IronBar, 6).AddIngredient(ItemID.Glass, 5).AddIngredient(ItemID.Bone, 10).AddIngredient(ItemID.Torch, 5)
				.AddTile(TileID.Anvils).Register();
		}
	}

	public class LanternkeeperBag : NPCs.W6Bag
	{
		protected override int BossType => ModContent.NPCType<NPCs.Wave6.Lanternkeeper>();
		protected override int MaterialType => ModContent.ItemType<Materials.WispWax>();
		protected override int[] Weapons => new[] { ModContent.ItemType<Weapons.Melee.Wickblade>(), ModContent.ItemType<Weapons.Ranged.WispfireBow>(),
			ModContent.ItemType<Weapons.Magic.WispLantern>(), ModContent.ItemType<Weapons.Summon.KeepersCenser>() };
		protected override int ExpertItem => ModContent.ItemType<Accessories.KeepersWick>();
	}
}

namespace NotOriginal.Content.NPCs.Wave6
{
	/// <summary>The Lanternkeeper: a lantern-bearing ghost that hunts at night, after the evil boss.</summary>
	[AutoloadBossHead]
	public class Lanternkeeper : W6BossBase
	{
		private enum Attack { WispVolley, Pendulum, Blackout }

		protected override W6Boss BossId => W6Boss.Lanternkeeper;
		protected override int MaterialType => ModContent.ItemType<WispWax>();
		protected override int[] Weapons => new[] { ModContent.ItemType<Wickblade>(), ModContent.ItemType<WispfireBow>(), ModContent.ItemType<WispLantern>(), ModContent.ItemType<KeepersCenser>() };
		protected override int BagType => ModContent.ItemType<LanternkeeperBag>();
		protected override int TrophyType => ModContent.ItemType<LanternkeeperTrophyItem>();
		protected override IBestiaryInfoElement Biome => BestiaryDatabaseNPCsPopulator.CommonTags.SpawnConditions.Times.NightTime;
		protected override Color? DialogueColor => new Color(150, 255, 220);

		private Attack Current => (Attack)(int)StateRaw;
		private bool PhaseTwo => Phase >= 1;

		public override void SetStaticDefaults() {
			base.SetStaticDefaults();
			Main.npcFrameCount[Type] = 4;
		}

		public override void SetDefaults() {
			NPC.width = 54;
			NPC.height = 74;
			BossDefaults(5200, 10, 26, MusicID.Boss2, 3);
			NPC.HitSound = SoundID.NPCHit36;
			NPC.DeathSound = SoundID.NPCDeath39;
		}

		private void Next() {
			if (!IsServer) {
				return; // the server picks the next attack and syncs it
			}
			if (PhaseTwo && IsServer) {
				Ring(NPC.Center, 10, 5f, 16, HColor.Wisp, Main.rand.NextFloat(MathHelper.TwoPi));
			}
			SetState(((int)Current + 1) % 3);
		}

		public override void AI() {
			if (NPC.localAI[0] == 0f) {
				NPC.localAI[0] = 1f;
				Say("Spawn");
			}
			if (!UpdateTarget(out Player player)) {
				return;
			}
			if (Phase == 0 && NPC.life < NPC.lifeMax / 2 && IsServer) {
				Phase = 1;
				NPC.netUpdate = true;
				Say("Phase");
			}
			Timer++;
			switch (Current) {
				case Attack.WispVolley:
					HoverTo(player.Center + new Vector2((float)System.Math.Sin(Timer * 0.04f) * 240f, -240f), 7f, 0.06f);
					if (Timer % (PhaseTwo ? 14 : 20) == 0 && Timer < 130) {
						Fan(NPC.Center, player.Center, 3, 0.8f, 5f, 16, HColor.Wisp, 1, false);
					}
					if (Timer > 170) {
						Next();
					}
					break;

				case Attack.Pendulum: {
					float swing = (float)System.Math.Sin(Timer * 0.045f);
					HoverTo(player.Center + new Vector2(swing * 320f, -200f + System.Math.Abs(swing) * -60f), 14f, 0.12f);
					if (Timer % (PhaseTwo ? 10 : 15) == 0) {
						Shoot(NPC.Bottom, new Vector2(0, 2f), ModContent.ProjectileType<HOrb>(), 18, HColor.Wisp, 3);
					}
					if (Timer > 200) {
						Next();
					}
					break;
				}

				case Attack.Blackout:
					NPC.velocity *= 0.9f;
					if (Timer == 5) {
						player.AddBuff(BuffID.Darkness, 260);
					}
					if (Timer % 55 == 20 && Timer < 200) {
						// Blink to a new spot and plant three lantern flames.
						if (IsServer) {
							NPC.Center = player.Center + Main.rand.NextVector2CircularEdge(300f, 220f);
							NPC.netUpdate = true;
							for (int i = 0; i < (PhaseTwo ? 4 : 3); i++) {
								Zone(player.Center + Main.rand.NextVector2Circular(220f, 140f), 80f, 55, 22, HColor.Wisp);
							}
						}
						for (int i = 0; i < 20; i++) {
							Dust.NewDustPerfect(NPC.Center, DustID.IceTorch, Main.rand.NextVector2Circular(4f, 4f), 100, default, 1.4f).noGravity = true;
						}
					}
					if (Timer > 240) {
						Next();
					}
					break;
			}
			NPC.rotation = NPC.velocity.X * 0.03f;
			Lighting.AddLight(NPC.Center + new Vector2(0, 20), 0.3f, 0.9f, 0.7f);
		}

		public override Color? GetAlpha(Color drawColor) => Color.Lerp(drawColor, Color.White, 0.5f) * 0.92f;

		public override void HitEffect(NPC.HitInfo hit) {
			if (Main.netMode == NetmodeID.Server) {
				return;
			}
			for (int i = 0; i < (NPC.life <= 0 ? 50 : 4); i++) {
				Dust.NewDust(NPC.position, NPC.width, NPC.height, DustID.IceTorch, hit.HitDirection * 2f, -1f, 100, default, 1.2f);
			}
		}
	}
}

namespace NotOriginal.Content.Tiles
{
	public class BurrowmotherTrophy : TrophyTile { }

	public class LanternkeeperTrophy : TrophyTile { }
}

namespace NotOriginal.Content.Items.Placeable
{
	public class BurrowmotherTrophyItem : NPCs.W6TrophyItem
	{
		protected override int TileType => ModContent.TileType<Tiles.BurrowmotherTrophy>();
	}

	public class LanternkeeperTrophyItem : NPCs.W6TrophyItem
	{
		protected override int TileType => ModContent.TileType<Tiles.LanternkeeperTrophy>();
	}
}
