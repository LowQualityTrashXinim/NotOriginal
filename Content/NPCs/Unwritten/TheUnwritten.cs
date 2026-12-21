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
using NotOriginal.Content.Projectiles;

namespace NotOriginal.Content.NPCs.Unwritten
{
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
						if (Main.masterMode) {
							// Master Mode: two crossing lines of judgment through the player as well.
							Beam(new Vector2(player.Center.X - 1100f, player.Center.Y - 120f), 0f, 220, HColor.Holy, 0f, false, 2200f);
							Beam(new Vector2(player.Center.X - 1100f, player.Center.Y + 120f), 0f, 220, HColor.Holy, 0f, false, 2200f);
						}
					}
					if (Timer > 15 + Speed(55) + HBeam.Warning + HBeam.Active + 20) {
						Next();
					}
					break;

				case Attack.Prayers:
					HoverTo(player.Center + new Vector2((float)System.Math.Sin(Timer * 0.03f) * 400f, -260f), 12f, 0.06f);
					if (Timer % Speed(24) == 0 && Timer < 150) {
						Fan(NPC.Center, player.Center, Main.masterMode ? 7 : 5, 1.3f, 6f, 190, HColor.Holy, 1, false);
					}
					if (Timer > 180) {
						Next();
					}
					break;

				case Attack.Spiral:
					NPC.velocity *= 0.92f;
					if (Timer % 4 == 0 && Timer < 220) {
						float a = Timer * 0.11f;
						int arms = (Desperate ? 3 : 2) + (Main.masterMode ? 1 : 0);
						for (int arm = 0; arm < arms; arm++) {
							float angle = a + MathHelper.TwoPi * arm / arms;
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
						// Expert: 4 shades; Master Mode: 5.
						int shades = Main.masterMode ? 5 : Main.expertMode ? 4 : 3;
						for (int i = 0; i < shades; i++) {
							Vector2 at = player.Center + (MathHelper.TwoPi * i / shades).ToRotationVector2() * 400f;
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
}
