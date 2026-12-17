using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent.Bestiary;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Systems;
using NotOriginal.Content.Items.Consumables;
using NotOriginal.Content.Items.Materials;
using NotOriginal.Content.Items.Placeable;
using NotOriginal.Content.Items.Weapons.Magic;
using NotOriginal.Content.Items.Weapons.Melee;
using NotOriginal.Content.Items.Weapons.Ranged;
using NotOriginal.Content.Items.Weapons.Summon;
using NotOriginal.Content.Projectiles.Hostile;

namespace NotOriginal.Content.NPCs.Wave6
{
	/// <summary>
	/// The Cartographer: the mapmaker of the world, fought after the Celestial Pillars. Marks a checkerboard grid around you
	/// (only the unmarked squares are safe), draws meridian lines across the map, and sweeps compass needles.
	/// </summary>
	[AutoloadBossHead]
	public class Cartographer : W6BossBase
	{
		private enum Attack { Grid, Meridians, Compass }

		public const float Cell = 150f;

		protected override W6Boss BossId => W6Boss.Cartographer;
		protected override int MaterialType => ModContent.ItemType<StarchartVellum>();
		protected override int[] Weapons => new[] { ModContent.ItemType<Meridian>(), ModContent.ItemType<SextantGun>(), ModContent.ItemType<AtlasOfElsewhere>(), ModContent.ItemType<CompassRoseStaff>() };
		protected override int BagType => ModContent.ItemType<CartographerBag>();
		protected override int TrophyType => ModContent.ItemType<CartographerTrophyItem>();
		protected override int HealPotion => ItemID.SuperHealingPotion;
		protected override IBestiaryInfoElement Biome => BestiaryDatabaseNPCsPopulator.CommonTags.SpawnConditions.Biomes.Sky;
		protected override Color? DialogueColor => new Color(150, 210, 255);

		private Attack Current => (Attack)(int)StateRaw;
		private bool PhaseTwo => Phase >= 1;

		public override void SetStaticDefaults() {
			base.SetStaticDefaults();
			Main.npcFrameCount[Type] = 4;
		}

		public override void SetDefaults() {
			NPC.width = 80;
			NPC.height = 96;
			BossDefaults(160000, 60, 130, MusicID.Boss5, 30);
			NPC.HitSound = SoundID.NPCHit5;
			NPC.DeathSound = SoundID.NPCDeath6;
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
				case Attack.Grid:
					HoverTo(player.Center + new Vector2(0, -360f), 7f, 0.05f);
					if (Timer % 60 == 20 && Timer < 200) {
						int parity = (int)(Timer / 60) % 2;
						Vector2 origin = new Vector2((float)System.Math.Round(player.Center.X / Cell) * Cell, (float)System.Math.Round(player.Center.Y / Cell) * Cell);
						for (int x = -3; x <= 3; x++) {
							for (int y = -2; y <= 2; y++) {
								if (((x + y) & 1) == parity) {
									Zone(origin + new Vector2(x, y) * Cell, Cell * 0.5f, 60, 130, HColor.Star);
								}
							}
						}
						SoundEngine.PlaySound(SoundID.Item29 with { Volume = 0.5f }, player.Center);
					}
					if (Timer > 260) {
						SetState((int)Attack.Meridians);
					}
					break;

				case Attack.Meridians:
					HoverTo(player.Center + new Vector2(380f, -200f), 8f, 0.05f);
					if (Timer == 15 || Timer == 75) {
						Vector2 at = player.Center;
						Beam(at - new Vector2(1300f, 0), 0f, 140, HColor.Star, 0f, false, 2600f);
						Beam(at - new Vector2(0, 1300f), MathHelper.PiOver2, 140, HColor.Star, 0f, false, 2600f);
						if (PhaseTwo) {
							Beam(at - new Vector2(1000f, 1000f), MathHelper.PiOver4, 140, HColor.Star, 0f, false, 2800f);
							Beam(at + new Vector2(1000f, -1000f), MathHelper.Pi - MathHelper.PiOver4, 140, HColor.Star, 0f, false, 2800f);
						}
					}
					if (Timer > 75 + HBeam.Warning + HBeam.Active + 20) {
						SetState((int)Attack.Compass);
					}
					break;

				case Attack.Compass:
					HoverTo(player.Center + new Vector2(0, -220f), 4f, 0.04f);
					if (Timer == 15) {
						float start = (player.Center - NPC.Center).ToRotation() + MathHelper.PiOver4;
						for (int i = 0; i < 4; i++) {
							Beam(NPC.Center, start + MathHelper.PiOver2 * i, 140, HColor.Star, PhaseTwo ? 0.018f : 0.013f, true, 1300f);
						}
					}
					if (Timer % 30 == 0 && Timer > 30 && Timer < 120) {
						Ring(NPC.Center, PhaseTwo ? 14 : 10, 5f, 120, HColor.Star, Timer * 0.05f);
					}
					if (Timer > 15 + HBeam.Warning + HBeam.Active + 40) {
						SetState((int)Attack.Grid);
					}
					break;
			}
			NPC.rotation = NPC.velocity.X * 0.02f;
			Lighting.AddLight(NPC.Center, 0.4f, 0.6f, 0.9f);
		}

		public override void HitEffect(NPC.HitInfo hit) {
			if (Main.netMode != NetmodeID.Server) {
				for (int i = 0; i < (NPC.life <= 0 ? 60 : 3); i++) {
					Dust.NewDust(NPC.position, NPC.width, NPC.height, DustID.BlueTorch, hit.HitDirection * 2f, -1f, 100, default, 1.2f);
				}
			}
		}
	}

	/// <summary>
	/// The Unwritten: the "true god" of the Note, who abandoned this land. Summoned after The Original.
	/// Phase 1: holy spears, judgment pillars and prayer bolts. At 70% it abandons the fight: it can't be hurt and three shades
	/// fight in its place until they fall (or 15 seconds pass). Then it descends, adding a two-armed spiral. At 15% it stops to speak once, then goes on faster.
	/// </summary>
	[AutoloadBossHead]
	public class TheUnwritten : W6BossBase
	{
		private enum Attack { Spears, Judgment, Prayers, Spiral, Abandon, LastPrayer }

		protected override W6Boss BossId => W6Boss.Unwritten;
		protected override int MaterialType => ModContent.ItemType<Godspark>();
		protected override int MaterialMin => 24;
		protected override int MaterialMax => 32;
		protected override int[] Weapons => new[] { ModContent.ItemType<Apotheosis>(), ModContent.ItemType<LastRites>(), ModContent.ItemType<ScriptureOfSilence>(), ModContent.ItemType<ChoirOfTheForsaken>() };
		protected override int BagType => ModContent.ItemType<UnwrittenBag>();
		protected override int TrophyType => ModContent.ItemType<UnwrittenTrophyItem>();
		protected override int HealPotion => ItemID.SuperHealingPotion;
		protected override IBestiaryInfoElement Biome => BestiaryDatabaseNPCsPopulator.CommonTags.SpawnConditions.Times.NightTime;
		protected override Color? DialogueColor => new Color(255, 245, 210);

		private Attack Current => (Attack)(int)StateRaw;
		// Phase: 0 = first act, 1 = abandonment used, 2 = last prayer used.
		private bool Descended => Phase >= 1;
		private bool Desperate => Phase >= 2;

		public override void SetStaticDefaults() {
			base.SetStaticDefaults();
			Main.npcFrameCount[Type] = 4;
			NPCID.Sets.TrailCacheLength[Type] = 6;
			NPCID.Sets.TrailingMode[Type] = 0;
		}

		public override void SetDefaults() {
			NPC.width = 90;
			NPC.height = 120;
			BossDefaults(900000, 120, 240, MusicID.LunarBoss, 60);
			NPC.HitSound = SoundID.NPCHit54;
			NPC.DeathSound = SoundID.NPCDeath59;
		}

		private void Next() {
			if (!IsServer) {
				return; // the server picks the next attack and syncs it
			}
			Attack[] pool = Descended ? new[] { Attack.Spears, Attack.Spiral, Attack.Judgment, Attack.Prayers, Attack.Spiral }
				: new[] { Attack.Spears, Attack.Judgment, Attack.Prayers };
			NPC.localAI[1] = (NPC.localAI[1] + 1) % pool.Length;
			SetState((int)pool[(int)NPC.localAI[1]]);
		}

		private int Speed(int ticks) => Desperate ? ticks * 2 / 3 : ticks;

		public override void AI() {
			if (NPC.localAI[0] == 0f) {
				NPC.localAI[0] = 1f;
				Say("Spawn");
			}
			if (!UpdateTarget(out Player player, 7000f)) {
				return;
			}
			if (IsServer && Phase == 0 && NPC.life < NPC.lifeMax * 0.7f && Current != Attack.Abandon) {
				Phase = 1;
				SetState((int)Attack.Abandon);
				Say("Abandon");
			}
			if (IsServer && Phase == 1 && NPC.life < NPC.lifeMax * 0.15f && Current != Attack.LastPrayer) {
				Phase = 2;
				SetState((int)Attack.LastPrayer);
				Say("LastPrayer");
			}
			NPC.dontTakeDamage = Current == Attack.Abandon || Current == Attack.LastPrayer;
			Timer++;
			switch (Current) {
				case Attack.Spears:
					HoverTo(player.Center + new Vector2(0, -320f), 9f, 0.06f);
					if (Timer % Speed(30) == 10 && Timer < 130) {
						Ring(NPC.Center, 24, 7f, 200, HColor.Holy, (Timer / 30f) * (MathHelper.Pi / 24f), 0, true);
						SoundEngine.PlaySound(SoundID.Item9 with { Pitch = 0.3f }, NPC.Center);
					}
					if (Timer > 170) {
						Next();
					}
					break;

				case Attack.Judgment:
					HoverTo(player.Center + new Vector2(0, -400f), 7f, 0.05f);
					if (Timer == 15 || Timer == 15 + Speed(55)) {
						float offset = Timer == 15 ? 0f : 90f;
						for (int i = -3; i <= 3; i++) {
							Vector2 top = new Vector2(player.Center.X + i * 180f + offset, player.Center.Y - 1000f);
							Beam(top, MathHelper.PiOver2, 220, HColor.Holy, 0f, false, 2000f);
						}
					}
					if (Timer > 15 + Speed(55) + HBeam.Warning + HBeam.Active + 20) {
						Next();
					}
					break;

				case Attack.Prayers:
					HoverTo(player.Center + new Vector2((float)System.Math.Sin(Timer * 0.03f) * 400f, -260f), 12f, 0.06f);
					if (Timer % Speed(24) == 0 && Timer < 150) {
						Fan(NPC.Center, player.Center, 5, 1.3f, 6f, 190, HColor.Holy, 1, false);
					}
					if (Timer > 180) {
						Next();
					}
					break;

				case Attack.Spiral:
					NPC.velocity *= 0.92f;
					if (Timer % 4 == 0 && Timer < 220) {
						float a = Timer * 0.11f;
						for (int arm = 0; arm < (Desperate ? 3 : 2); arm++) {
							float angle = a + MathHelper.TwoPi * arm / (Desperate ? 3 : 2);
							Shoot(NPC.Center, angle.ToRotationVector2() * 6.5f, ModContent.ProjectileType<HOrb>(), 190, HColor.Holy);
						}
					}
					if (Timer > 240) {
						Next();
					}
					break;

				case Attack.Abandon:
					NPC.velocity *= 0.9f;
					NPC.alpha = (int)MathHelper.Clamp(NPC.alpha + 8, 0, 230);
					if (Timer == 30 && IsServer) {
						for (int i = 0; i < 3; i++) {
							Vector2 at = player.Center + (MathHelper.TwoPi * i / 3f).ToRotationVector2() * 400f;
							NPC.NewNPC(NPC.GetSource_FromAI(), (int)at.X, (int)at.Y, ModContent.NPCType<UnwrittenShade>(), 0, NPC.whoAmI);
						}
					}
					if (Timer > 60 && (!NPC.AnyNPCs(ModContent.NPCType<UnwrittenShade>()) || Timer > 900)) {
						NPC.alpha = 0;
						Say("Return");
						Next();
					}
					break;

				case Attack.LastPrayer:
					NPC.velocity *= 0.9f;
					if (Timer > 120) {
						Next();
					}
					break;
			}
			if (Current != Attack.Abandon && NPC.alpha > 0) {
				NPC.alpha = System.Math.Max(0, NPC.alpha - 10);
			}
			NPC.rotation = NPC.velocity.X * 0.015f;
			Lighting.AddLight(NPC.Center, 1f, 0.95f, 0.8f);
		}

		public override bool CanHitPlayer(Player target, ref int cooldownSlot) {
			cooldownSlot = ImmunityCooldownID.Bosses;
			return Current != Attack.Abandon && Current != Attack.LastPrayer;
		}

		public override void HitEffect(NPC.HitInfo hit) {
			if (Main.netMode != NetmodeID.Server) {
				for (int i = 0; i < (NPC.life <= 0 ? 100 : 3); i++) {
					Dust.NewDust(NPC.position, NPC.width, NPC.height, DustID.GoldFlame, hit.HitDirection * 2f, -1f, 100, default, 1.4f);
				}
			}
		}

		public override Color? GetAlpha(Color drawColor) => Color.Lerp(drawColor, Color.White, 0.7f) * NPC.Opacity;
	}

	/// <summary>A shade the Unwritten leaves behind when it abandons the fight. ai[0] = the god.</summary>
	public class UnwrittenShade : ModNPC
	{
		public override void SetStaticDefaults() {
			Main.npcFrameCount[Type] = 4;
			NPCID.Sets.NPCBestiaryDrawModifiers value = new NPCID.Sets.NPCBestiaryDrawModifiers { Hide = true };
			NPCID.Sets.NPCBestiaryDrawOffset.Add(Type, value);
		}

		public override void SetDefaults() {
			NPC.width = 50;
			NPC.height = 70;
			NPC.lifeMax = 60000;
			NPC.defense = 80;
			NPC.damage = 200;
			NPC.knockBackResist = 0f;
			NPC.noGravity = true;
			NPC.noTileCollide = true;
			NPC.aiStyle = -1;
			NPC.HitSound = SoundID.NPCHit54;
			NPC.DeathSound = SoundID.NPCDeath52;
		}

		public override void AI() {
			NPC.TargetClosest(false);
			Player player = Main.player[NPC.target];
			if (!player.active || player.dead) {
				NPC.velocity.Y -= 0.3f;
				NPC.EncourageDespawn(10);
				return;
			}
			NPC.ai[1]++;
			int cycle = (int)NPC.ai[1] % 120;
			if (cycle < 70) {
				Vector2 goal = player.Center + (NPC.Center - player.Center).SafeNormalize(Vector2.UnitY) * 300f;
				NPC.velocity = Vector2.Lerp(NPC.velocity, (goal - NPC.Center) * 0.05f, 0.1f);
			}
			else if (cycle == 70) {
				NPC.velocity = (player.Center - NPC.Center).SafeNormalize(Vector2.UnitX) * 16f;
				if (Main.netMode != NetmodeID.MultiplayerClient) {
					for (int i = 0; i < 12; i++) {
						Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Center, (MathHelper.TwoPi * i / 12f).ToRotationVector2() * 6f,
							ModContent.ProjectileType<HShard>(), 85, 0f, Main.myPlayer, HColor.Holy);
					}
				}
			}
			NPC.rotation = NPC.velocity.X * 0.03f;
		}

		public override void FindFrame(int frameHeight) {
			NPC.frame.Y = (int)(Main.GameUpdateCount / 6 % 4) * frameHeight;
		}

		public override bool CheckActive() => false;

		public override Color? GetAlpha(Color drawColor) => new Color(120, 110, 160, 160);
	}
}

namespace NotOriginal.Content.Items.Consumables
{
	public class UnchartedMap : BossSummonItem
	{
		protected override int BossType => ModContent.NPCType<NPCs.Wave6.Cartographer>();
		protected override bool ValidSpot(Player player) => NPC.downedTowers;

		public override void SetDefaults() {
			base.SetDefaults();
			Item.rare = ItemRarityID.Red;
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.FragmentSolar, 3).AddIngredient(ItemID.FragmentVortex, 3).AddIngredient(ItemID.FragmentNebula, 3)
				.AddIngredient(ItemID.FragmentStardust, 3).AddIngredient(ItemID.Book).AddTile(TileID.LunarCraftingStation).Register();
		}
	}

	public class CartographerBag : NPCs.W6Bag
	{
		protected override int BossType => ModContent.NPCType<NPCs.Wave6.Cartographer>();
		protected override int MaterialType => ModContent.ItemType<Materials.StarchartVellum>();
		protected override int[] Weapons => new[] { ModContent.ItemType<Weapons.Melee.Meridian>(), ModContent.ItemType<Weapons.Ranged.SextantGun>(),
			ModContent.ItemType<Weapons.Magic.AtlasOfElsewhere>(), ModContent.ItemType<Weapons.Summon.CompassRoseStaff>() };
		protected override int ExpertItem => ModContent.ItemType<Accessories.CartographersCompass>();
	}

	/// <summary>Built around the Note. Summons The Unwritten at night, after The Original.</summary>
	public class UnansweredPrayer : BossSummonItem
	{
		protected override int BossType => ModContent.NPCType<NPCs.Wave6.TheUnwritten>();
		protected override bool ValidSpot(Player player) => Common.Systems.DownedBossSystem.downedOriginal && !Main.dayTime;

		public override void SetDefaults() {
			base.SetDefaults();
			Item.rare = ItemRarityID.Purple;
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<Note>().AddIngredient<Materials.OriginFragment>(20).AddIngredient<Materials.MirrorEssence>(10)
				.AddTile(TileID.LunarCraftingStation).Register();
		}
	}

	public class UnwrittenBag : NPCs.W6Bag
	{
		protected override int BossType => ModContent.NPCType<NPCs.Wave6.TheUnwritten>();
		protected override int MaterialType => ModContent.ItemType<Materials.Godspark>();
		protected override int[] Weapons => new[] { ModContent.ItemType<Weapons.Melee.Apotheosis>(), ModContent.ItemType<Weapons.Ranged.LastRites>(),
			ModContent.ItemType<Weapons.Magic.ScriptureOfSilence>(), ModContent.ItemType<Weapons.Summon.ChoirOfTheForsaken>() };
		protected override int ExpertItem => ModContent.ItemType<Accessories.HaloOfTheForsaken>();
	}
}

namespace NotOriginal.Content.Tiles
{
	public class CartographerTrophy : TrophyTile { }

	public class UnwrittenTrophy : TrophyTile { }
}

namespace NotOriginal.Content.Items.Placeable
{
	public class CartographerTrophyItem : NPCs.W6TrophyItem
	{
		protected override int TileType => ModContent.TileType<Tiles.CartographerTrophy>();
	}

	public class UnwrittenTrophyItem : NPCs.W6TrophyItem
	{
		protected override int TileType => ModContent.TileType<Tiles.UnwrittenTrophy>();
	}
}
