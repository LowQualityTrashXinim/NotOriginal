using System.IO;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent.Bestiary;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Systems;
using NotOriginal.Content.Buffs;
using NotOriginal.Content.Items.Consumables;
using NotOriginal.Content.Items.Materials;
using NotOriginal.Content.Items.Placeable;
using NotOriginal.Content.Items.Weapons.Magic;
using NotOriginal.Content.Items.Weapons.Melee;
using NotOriginal.Content.Items.Weapons.Ranged;
using NotOriginal.Content.Items.Weapons.Summon;
using NotOriginal.Content.Projectiles.Friendly;
using NotOriginal.Content.Projectiles.Hostile;

namespace NotOriginal.Content.NPCs.Wave6
{
	/// <summary>The Dune Sovereign: a pharaoh who rules the desert, fought by day after Golem.</summary>
	[AutoloadBossHead]
	public class DuneSovereign : W6BossBase
	{
		private enum Attack { Sandstorm, ScarabPlague, CurseGlyphs, SunJudgment }

		protected override W6Boss BossId => W6Boss.Sovereign;
		protected override int MaterialType => ModContent.ItemType<PharaohsGilt>();
		protected override int[] Weapons => new[] { ModContent.ItemType<KhopeshOfKings>(), ModContent.ItemType<SunbargeBow>(), ModContent.ItemType<BookOfTheDead>(), ModContent.ItemType<CanopicStaff>() };
		protected override int BagType => ModContent.ItemType<SovereignBag>();
		protected override int TrophyType => ModContent.ItemType<SovereignTrophyItem>();
		protected override int HealPotion => ItemID.GreaterHealingPotion;
		protected override IBestiaryInfoElement Biome => BestiaryDatabaseNPCsPopulator.CommonTags.SpawnConditions.Biomes.Desert;
		protected override Color? DialogueColor => new Color(255, 215, 120);

		private Attack Current => (Attack)(int)StateRaw;
		private bool PhaseTwo => Phase >= 1;

		public override void SetStaticDefaults() {
			base.SetStaticDefaults();
			Main.npcFrameCount[Type] = 4;
		}

		public override void SetDefaults() {
			NPC.width = 70;
			NPC.height = 100;
			BossDefaults(72000, 40, 95, MusicID.Boss4, 18);
			NPC.HitSound = SoundID.NPCHit23;
			NPC.DeathSound = SoundID.NPCDeath39;
		}

		private void Next() {
			if (!IsServer) {
				return; // the server picks the next attack and syncs it
			}
			int count = PhaseTwo ? 4 : 3;
			SetState(((int)Current + 1) % count);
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
				case Attack.Sandstorm: {
					// Wind blows from the side the Sovereign is on; position is synced, so every client agrees.
					int wind = NPC.Center.X < player.Center.X ? 1 : -1;
					HoverTo(player.Center + new Vector2(-wind * 360f, -220f), 8f, 0.05f);
					if (Main.netMode != NetmodeID.Server && Timer < 240 && Vector2.Distance(Main.LocalPlayer.Center, NPC.Center) < 2000f) {
						Main.LocalPlayer.velocity.X += wind * 0.12f;
						if (Main.rand.NextBool(2)) {
							Dust.NewDustPerfect(Main.LocalPlayer.Center + new Vector2(-wind * 700f, Main.rand.NextFloat(-400, 400)), DustID.Sand,
								new Vector2(wind * 14f, 0), 100, default, 1.3f).noGravity = true;
						}
					}
					if (Timer % (PhaseTwo ? 8 : 12) == 0 && Timer < 240) {
						Vector2 from = new Vector2(player.Center.X - wind * 900f, player.Center.Y + Main.rand.NextFloat(-380f, 380f));
						Shoot(from, new Vector2(wind * 11f, 0), ModContent.ProjectileType<HShard>(), 80, HColor.Sand);
					}
					if (Timer > 270) {
						Next();
					}
					break;
				}

				case Attack.ScarabPlague:
					if (Timer == 20) {
						Ring(NPC.Center, PhaseTwo ? 12 : 8, 5f, 78, HColor.Sand, Main.rand.NextFloat(MathHelper.TwoPi), 1);
					}
					if (Timer < 40) {
						HoverTo(player.Center + new Vector2(0, -260f), 9f, 0.08f);
					}
					else if (Timer == 60) {
						NPC.velocity = (player.Center - NPC.Center).SafeNormalize(Vector2.UnitX) * 18f;
						SoundEngine.PlaySound(SoundID.Item74, NPC.Center);
					}
					else if (Timer > 90) {
						NPC.velocity *= 0.92f;
					}
					if (Timer > 130) {
						Next();
					}
					break;

				case Attack.CurseGlyphs:
					HoverTo(player.Center + new Vector2(0, -300f), 6f, 0.05f);
					if (Timer % 20 == 10 && Timer < 120) {
						Zone(player.Center + player.velocity * 20f, 110f, 60, 90, HColor.Sand);
					}
					if (Timer > 190) {
						Next();
					}
					break;

				case Attack.SunJudgment:
					HoverTo(player.Center + new Vector2(0, -320f), 6f, 0.05f);
					if (Timer == 20 || Timer == 90) {
						float offset = Timer == 20 ? 0f : 100f;
						for (int i = -2; i <= 2; i++) {
							Vector2 top = new Vector2(player.Center.X + i * 200f + offset, player.Center.Y - 900f);
							Beam(top, MathHelper.PiOver2, 95, HColor.Sand, 0f, false, 1800f);
						}
					}
					if (Timer > 90 + HBeam.Warning + HBeam.Active + 20) {
						Next();
					}
					break;
			}
			NPC.spriteDirection = NPC.direction = player.Center.X < NPC.Center.X ? -1 : 1;
			NPC.rotation = NPC.velocity.X * 0.02f;
			Lighting.AddLight(NPC.Center, 0.6f, 0.5f, 0.2f);
		}

		public override void HitEffect(NPC.HitInfo hit) {
			if (Main.netMode != NetmodeID.Server) {
				for (int i = 0; i < (NPC.life <= 0 ? 60 : 3); i++) {
					Dust.NewDust(NPC.position, NPC.width, NPC.height, i % 2 == 0 ? DustID.Sand : DustID.GoldFlame, hit.HitDirection * 2f, -1f);
				}
			}
		}
	}

	/// <summary>
	/// Penumbra, the Eclipse Moth. After the Lunatic Cultist, at night. Alternates between a light half (beams and moth dust)
	/// and a dark half, where the darkness hurts you unless you stand inside one of her two light circles.
	/// </summary>
	[AutoloadBossHead]
	public class Penumbra : W6BossBase
	{
		public const float SafeRadius = 140f;
		private const int HalfLength = 540;

		protected override W6Boss BossId => W6Boss.Penumbra;
		protected override int MaterialType => ModContent.ItemType<PenumbralSilk>();
		protected override int[] Weapons => new[] { ModContent.ItemType<UmbraEdge>(), ModContent.ItemType<CoronaRifle>(), ModContent.ItemType<DuskflareTome>(), ModContent.ItemType<MothlightStaff>() };
		protected override int BagType => ModContent.ItemType<PenumbraBag>();
		protected override int TrophyType => ModContent.ItemType<PenumbraTrophyItem>();
		protected override int HealPotion => ItemID.SuperHealingPotion;
		protected override IBestiaryInfoElement Biome => BestiaryDatabaseNPCsPopulator.CommonTags.SpawnConditions.Times.NightTime;
		protected override Color? DialogueColor => new Color(190, 150, 255);

		private bool dark;
		private Vector2 safeA;
		private Vector2 safeB;
		private int halfTimer;

		public override void SetStaticDefaults() {
			base.SetStaticDefaults();
			Main.npcFrameCount[Type] = 4;
		}

		public override void SetDefaults() {
			NPC.width = 120;
			NPC.height = 80;
			BossDefaults(110000, 50, 110, MusicID.LunarBoss, 25);
			NPC.HitSound = SoundID.NPCHit32;
			NPC.DeathSound = SoundID.NPCDeath52;
		}

		public override void SendExtraAI(BinaryWriter writer) {
			writer.Write(dark);
			writer.WriteVector2(safeA);
			writer.WriteVector2(safeB);
			writer.Write(halfTimer);
		}

		public override void ReceiveExtraAI(BinaryReader reader) {
			dark = reader.ReadBoolean();
			safeA = reader.ReadVector2();
			safeB = reader.ReadVector2();
			halfTimer = reader.ReadInt32();
		}

		public override void AI() {
			if (NPC.localAI[0] == 0f) {
				NPC.localAI[0] = 1f;
				Say("Spawn");
			}
			if (!UpdateTarget(out Player player)) {
				return;
			}
			bool phaseTwo = NPC.life < NPC.lifeMax / 2;
			if (phaseTwo && Phase == 0 && IsServer) {
				Phase = 1;
				NPC.netUpdate = true;
				Say("Phase");
			}
			halfTimer++;
			if (IsServer && halfTimer >= HalfLength) {
				halfTimer = 0;
				dark = !dark;
				if (dark) {
					safeA = player.Center + new Vector2(-280f, Main.rand.NextFloat(-60f, 60f));
					safeB = player.Center + new Vector2(280f, Main.rand.NextFloat(-60f, 60f));
				}
				SetState(0);
				NPC.netUpdate = true;
			}
			if (dark && Main.netMode != NetmodeID.Server) {
				Player me = Main.LocalPlayer;
				if (me.active && !me.dead && Vector2.Distance(me.Center, NPC.Center) < 2500f
					&& Vector2.Distance(me.Center, safeA) > SafeRadius && Vector2.Distance(me.Center, safeB) > SafeRadius) {
					me.AddBuff(ModContent.BuffType<Umbral>(), 2);
				}
			}

			Timer++;
			if (!dark) {
				HoverTo(player.Center + new Vector2((float)System.Math.Sin(Timer * 0.02f) * 300f, -260f), 10f, 0.05f);
				int step = (int)Timer % 240;
				if (step == 30) {
					int beams = phaseTwo ? 8 : 6;
					float start = Main.rand.NextFloat(MathHelper.TwoPi);
					for (int i = 0; i < beams; i++) {
						Beam(NPC.Center, start + MathHelper.TwoPi * i / beams, 110, HColor.Eclipse, 0.01f, true, 1500f);
					}
				}
				if (step >= 140 && step <= 200 && step % 20 == 0) {
					Ring(NPC.Center, phaseTwo ? 10 : 8, 6f, 100, HColor.Eclipse, step * 0.1f, 1);
				}
			}
			else {
				HoverTo(player.Center + new Vector2(0, -300f), 8f, 0.04f);
				if (Timer % (phaseTwo ? 45 : 60) == 30) {
					Fan(NPC.Center, player.Center, 7, 1.1f, 9f, 100, HColor.Eclipse);
					SoundEngine.PlaySound(SoundID.Item32, NPC.Center);
				}
			}
			NPC.rotation = NPC.velocity.X * 0.02f;
			Lighting.AddLight(NPC.Center, dark ? 0.2f : 0.7f, dark ? 0.1f : 0.5f, dark ? 0.4f : 0.9f);
		}

		public override void PostDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor) {
			if (!dark) {
				return;
			}
			Color c = new Color(255, 230, 170, 0);
			foreach (Vector2 center in new[] { safeA, safeB }) {
				for (int i = 0; i < 48; i++) {
					Vector2 a = center + (MathHelper.TwoPi * i / 48).ToRotationVector2() * SafeRadius;
					Vector2 b = center + (MathHelper.TwoPi * (i + 1) / 48).ToRotationVector2() * SafeRadius;
					W5.DrawLine(a, b, c * 0.8f, 3f);
				}
				Lighting.AddLight(center, 0.8f, 0.7f, 0.4f);
			}
		}

		public override void HitEffect(NPC.HitInfo hit) {
			if (Main.netMode != NetmodeID.Server) {
				for (int i = 0; i < (NPC.life <= 0 ? 60 : 3); i++) {
					Dust.NewDust(NPC.position, NPC.width, NPC.height, DustID.PurpleTorch, hit.HitDirection * 2f, -1f, 100, default, 1.2f);
				}
			}
		}
	}
}

namespace NotOriginal.Content.Items.Consumables
{
	public class CartoucheOfKings : BossSummonItem
	{
		protected override int BossType => ModContent.NPCType<NPCs.Wave6.DuneSovereign>();
		protected override bool ValidSpot(Player player) => NPC.downedGolemBoss && Main.dayTime && (player.ZoneDesert || player.ZoneUndergroundDesert);

		public override void SetDefaults() {
			base.SetDefaults();
			Item.rare = ItemRarityID.Yellow;
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.LihzahrdPowerCell).AddIngredient(ItemID.SandBlock, 30).AddIngredient(ItemID.GoldBar, 5).AddTile(TileID.MythrilAnvil).Register();
			CreateRecipe().AddIngredient(ItemID.LihzahrdPowerCell).AddIngredient(ItemID.SandBlock, 30).AddIngredient(ItemID.PlatinumBar, 5).AddTile(TileID.MythrilAnvil).Register();
		}
	}

	public class SovereignBag : NPCs.W6Bag
	{
		protected override int BossType => ModContent.NPCType<NPCs.Wave6.DuneSovereign>();
		protected override int MaterialType => ModContent.ItemType<Materials.PharaohsGilt>();
		protected override int[] Weapons => new[] { ModContent.ItemType<Weapons.Melee.KhopeshOfKings>(), ModContent.ItemType<Weapons.Ranged.SunbargeBow>(),
			ModContent.ItemType<Weapons.Magic.BookOfTheDead>(), ModContent.ItemType<Weapons.Summon.CanopicStaff>() };
		protected override int ExpertItem => ModContent.ItemType<Accessories.SovereignsCartouche>();
	}

	public class SmokedGlass : BossSummonItem
	{
		protected override int BossType => ModContent.NPCType<NPCs.Wave6.Penumbra>();
		protected override bool ValidSpot(Player player) => NPC.downedAncientCultist && !Main.dayTime;

		public override void SetDefaults() {
			base.SetDefaults();
			Item.rare = ItemRarityID.Cyan;
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.Glass, 20).AddIngredient(ItemID.SoulofNight, 10).AddIngredient(ItemID.Ectoplasm, 5).AddIngredient(ItemID.FragmentNebula, 2)
				.AddTile(TileID.MythrilAnvil).Register();
		}
	}

	public class PenumbraBag : NPCs.W6Bag
	{
		protected override int BossType => ModContent.NPCType<NPCs.Wave6.Penumbra>();
		protected override int MaterialType => ModContent.ItemType<Materials.PenumbralSilk>();
		protected override int[] Weapons => new[] { ModContent.ItemType<Weapons.Melee.UmbraEdge>(), ModContent.ItemType<Weapons.Ranged.CoronaRifle>(),
			ModContent.ItemType<Weapons.Magic.DuskflareTome>(), ModContent.ItemType<Weapons.Summon.MothlightStaff>() };
		protected override int ExpertItem => ModContent.ItemType<Accessories.EclipseScale>();
	}
}

namespace NotOriginal.Content.Tiles
{
	public class SovereignTrophy : TrophyTile { }

	public class PenumbraTrophy : TrophyTile { }
}

namespace NotOriginal.Content.Items.Placeable
{
	public class SovereignTrophyItem : NPCs.W6TrophyItem
	{
		protected override int TileType => ModContent.TileType<Tiles.SovereignTrophy>();
	}

	public class PenumbraTrophyItem : NPCs.W6TrophyItem
	{
		protected override int TileType => ModContent.TileType<Tiles.PenumbraTrophy>();
	}
}
