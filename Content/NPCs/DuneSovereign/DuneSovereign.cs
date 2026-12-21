using System.IO;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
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

namespace NotOriginal.Content.NPCs.DuneSovereign
{
	/// <summary>The Dune Sovereign: a pharaoh who rules the desert, fought by day after Golem.</summary>
	[AutoloadBossHead]
	public class DuneSovereign : W6BossBase
	{
		private enum Attack { Sandstorm, ScarabPlague, CurseGlyphs, SunJudgment, TombSeal }
		private Vector2 seal; // Tomb Seal centre (server only)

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
			int count = PhaseTwo ? 5 : 3;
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
					// Phase 2: halfway through, the wind turns and he crosses to the other side.
					if (PhaseTwo && Timer > 120) {
						wind = -wind;
					}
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
					else if (Timer > 60 && Main.masterMode && Timer % 4 == 0) {
						// Master Mode: the charge sheds sand blades to both sides.
						Vector2 side = NPC.velocity.SafeNormalize(Vector2.UnitX).RotatedBy(MathHelper.PiOver2) * 5f;
						Shoot(NPC.Center, side, ModContent.ProjectileType<HShard>(), 78, HColor.Sand);
						Shoot(NPC.Center, -side, ModContent.ProjectileType<HShard>(), 78, HColor.Sand);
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
					if (Timer == 20 || Timer == 90 || (Main.expertMode && Timer == 160)) {
						float offset = Timer == 20 ? 0f : Timer == 90 ? 100f : 50f;
						for (int i = -2; i <= 2; i++) {
							Vector2 top = new Vector2(player.Center.X + i * 200f + offset, player.Center.Y - 900f);
							Beam(top, MathHelper.PiOver2, 95, HColor.Sand, 0f, false, 1800f);
						}
					}
					if (Timer > (Main.expertMode ? 160 : 90) + HBeam.Warning + HBeam.Active + 20) {
						Next();
					}
					break;
				case Attack.TombSeal:
					// Four lines of sand box the player in. Get out before they light up: then the tomb fills with glyphs.
					HoverTo(player.Center + new Vector2(0, -360f), 6f, 0.05f);
					if (Timer == 20) {
						seal = player.Center;
						float w = Main.masterMode ? 240f : 300f, h = Main.masterMode ? 190f : 240f;
						Beam(new Vector2(seal.X - w, seal.Y - 1000f), MathHelper.PiOver2, 90, HColor.Sand, 0f, false, 2000f);
						Beam(new Vector2(seal.X + w, seal.Y - 1000f), MathHelper.PiOver2, 90, HColor.Sand, 0f, false, 2000f);
						Beam(new Vector2(seal.X - 1000f, seal.Y - h), 0f, 90, HColor.Sand, 0f, false, 2000f);
						Beam(new Vector2(seal.X - 1000f, seal.Y + h), 0f, 90, HColor.Sand, 0f, false, 2000f);
						for (int x = -1; x <= 1; x++) {
							for (int y = -1; y <= 1; y += 2) {
								Zone(seal + new Vector2(x * w * 0.62f, y * h * 0.5f), 100f, HBeam.Warning + 20, 95, HColor.Sand);
							}
						}
						SoundEngine.PlaySound(SoundID.Item45, player.Center);
					}
					if (Timer > 20 + HBeam.Warning + HBeam.Active + 40) {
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
}
