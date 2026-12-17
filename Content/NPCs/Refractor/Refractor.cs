using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.GameContent.Bestiary;
using Terraria.GameContent.ItemDropRules;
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

namespace NotOriginal.Content.NPCs.Refractor
{
	/// <summary>Refractor: a living prism of the Hallow, early Hardmode. See docs/DESIGN.md.</summary>
	[AutoloadBossHead]
	public class Refractor : BossBase
	{
		private enum Attack { Refraction, PrismSpin, RainbowDash }

		private const int LaserDamage = 52;
		private const int BoltDamage = 44;
		private const float LaserLength = 900f;

		private readonly List<Vector2> laserEnds = new List<Vector2>();
		private readonly List<float> laserAngles = new List<float>();

		private Attack Current => (Attack)(int)StateRaw;
		private bool PhaseTwo => Phase >= 1;

		public override void SetStaticDefaults() {
			Main.npcFrameCount[Type] = 6;
			NPCID.Sets.MPAllowedEnemies[Type] = true;
			NPCID.Sets.BossBestiaryPriority.Add(Type);
			NPCID.Sets.TrailCacheLength[Type] = 6;
			NPCID.Sets.TrailingMode[Type] = 0;
			NPCID.Sets.SpecificDebuffImmunity[Type][BuffID.Confused] = true;
		}

		public override void SetDefaults() {
			NPC.width = 80;
			NPC.height = 96;
			NPC.damage = 60;
			NPC.defense = 24;
			NPC.lifeMax = 28000;
			NPC.HitSound = SoundID.NPCHit5;
			NPC.DeathSound = SoundID.NPCDeath7;
			NPC.knockBackResist = 0f;
			NPC.noGravity = true;
			NPC.noTileCollide = true;
			NPC.value = Item.buyPrice(gold: 8);
			NPC.boss = true;
			NPC.npcSlots = 10f;
			NPC.aiStyle = -1;
			if (!Main.dedServ) {
				Music = MusicID.QueenSlime;
			}
		}

		public override void SetBestiary(BestiaryDatabase database, BestiaryEntry bestiaryEntry) {
			bestiaryEntry.Info.AddRange(new List<IBestiaryInfoElement> {
				BestiaryDatabaseNPCsPopulator.CommonTags.SpawnConditions.Biomes.TheHallow,
				new FlavorTextBestiaryInfoElement("Mods.NotOriginal.Bestiary.Refractor"),
			});
		}

		public override void ModifyNPCLoot(NPCLoot npcLoot) {
			npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<RefractorTrophyItem>(), 10));
			npcLoot.Add(ItemDropRule.BossBag(ModContent.ItemType<RefractorBag>()));
			LeadingConditionRule notExpert = new LeadingConditionRule(new Conditions.NotExpert());
			notExpert.OnSuccess(ItemDropRule.Common(ModContent.ItemType<PrismShard>(), 1, 20, 28));
			notExpert.OnSuccess(ItemDropRule.OneFromOptions(1, ModContent.ItemType<PrismLance>(), ModContent.ItemType<SpectrumRepeater>(),
				ModContent.ItemType<RefractionStaff>(), ModContent.ItemType<PrismWhip>()));
			npcLoot.Add(notExpert);
		}

		public override void BossLoot(ref int potionType) {
			potionType = ItemID.GreaterHealingPotion;
		}

		public override void OnKill() {
			NPC.SetEventFlagCleared(ref DownedBossSystem.downedRefractor, -1);
		}

		private void Next() {
			SetState(((int)Current + 1) % 3);
		}

		public override void AI() {
			if (!UpdateTarget(out Player player)) {
				return;
			}
			if (Phase == 0 && NPC.life < NPC.lifeMax / 2 && IsServer) {
				Phase = 1;
				NPC.netUpdate = true;
			}

			Timer++;
			switch (Current) {
				case Attack.Refraction:
					HoverTo(player.Center + new Vector2(player.Center.X < NPC.Center.X ? 360 : -360, -200), 8f, 0.06f);
					if (Timer == 15 && IsServer) {
						laserEnds.Clear();
						laserAngles.Clear();
						int lasers = PhaseTwo ? 3 : 2;
						float aim = (player.Center - NPC.Center).ToRotation();
						for (int i = 0; i < lasers; i++) {
							float angle = aim + (i - (lasers - 1) / 2f) * 0.35f;
							Vector2 end = NPC.Center + angle.ToRotationVector2() * LaserLength;
							Shoot(NPC.Center, Vector2.Zero, ModContent.ProjectileType<StarLink>(), LaserDamage, end.X, end.Y, 1f);
							laserEnds.Add(end);
							laserAngles.Add(angle);
						}
					}
					// When the first lasers ignite, refract each one where it ends.
					if (Timer == 15 + StarLink.Warning && IsServer) {
						SoundEngine.PlaySound(SoundID.Item72, NPC.Center);
						int splits = PhaseTwo ? 3 : 2;
						for (int i = 0; i < laserEnds.Count; i++) {
							for (int k = 0; k < splits; k++) {
								float spread = splits == 2 ? (k == 0 ? -0.7f : 0.7f) : (k - 1) * 0.7f;
								float angle = laserAngles[i] + MathHelper.Pi + spread;
								Vector2 end = laserEnds[i] + angle.ToRotationVector2() * LaserLength * 0.8f;
								Shoot(laserEnds[i], Vector2.Zero, ModContent.ProjectileType<StarLink>(), LaserDamage, end.X, end.Y, 1f);
							}
						}
					}
					if (Timer >= 15 + StarLink.Warning * 2 + 60) {
						Next();
					}
					break;

				case Attack.PrismSpin:
					HoverTo(player.Center + new Vector2(0, -300), 7f, 0.05f);
					if (Timer % 30 == 0 && Counter < 4) {
						SoundEngine.PlaySound(SoundID.Item9, NPC.Center);
						int count = PhaseTwo ? 15 : 12;
						for (int i = 0; i < count; i++) {
							float angle = MathHelper.TwoPi * i / count + Counter * 0.2f;
							Shoot(NPC.Center, angle.ToRotationVector2() * 5.5f, ModContent.ProjectileType<PrismBolt>(), BoltDamage, 0f, i % 3);
						}
						Counter++;
					}
					if (Timer >= 30 * 4 + 50) {
						Next();
					}
					break;

				case Attack.RainbowDash:
					if (Counter % 2 == 0) {
						HoverTo(player.Center + new Vector2(player.Center.X < NPC.Center.X ? 400 : -400, -80), 16f, 0.12f);
						if (Timer >= (PhaseTwo ? 28 : 36)) {
							Timer = 0;
							Counter++;
							NPC.velocity = (player.Center - NPC.Center).SafeNormalize(Vector2.UnitX) * 22f;
							NPC.netUpdate = true;
							SoundEngine.PlaySound(SoundID.Item163, NPC.Center);
						}
					}
					else {
						if (Timer % 4 == 0) {
							Shoot(NPC.Center, Main.rand.NextVector2Circular(2f, 2f), ModContent.ProjectileType<PrismBolt>(), BoltDamage, 1f, Timer / 4 % 3);
						}
						if (Timer > 24) {
							NPC.velocity *= 0.88f;
						}
						if (Timer >= 34) {
							Timer = 0;
							Counter++;
							if (Counter >= 6) {
								Next();
							}
						}
					}
					break;
			}
			NPC.rotation += 0.02f + NPC.velocity.Length() * 0.004f;
			Lighting.AddLight(NPC.Center, Main.hslToRgb(Main.GlobalTimeWrappedHourly * 0.3f % 1f, 0.7f, 0.6f).ToVector3() * 0.8f);
		}

		public override void FindFrame(int frameHeight) {
			if (++NPC.frameCounter >= 6) {
				NPC.frameCounter = 0;
				NPC.frame.Y = (NPC.frame.Y + frameHeight) % (frameHeight * Main.npcFrameCount[Type]);
			}
		}

		public override void HitEffect(NPC.HitInfo hit) {
			if (Main.netMode == NetmodeID.Server) {
				return;
			}
			int count = NPC.life <= 0 ? 70 : 3;
			for (int i = 0; i < count; i++) {
				Dust.NewDust(NPC.position, NPC.width, NPC.height, DustID.RainbowMk2, hit.HitDirection * 2f, -1f, 0, Main.hslToRgb(Main.rand.NextFloat(), 1f, 0.6f), 1.2f);
			}
		}

		public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor) {
			if (Current == Attack.RainbowDash && Counter % 2 == 1) {
				Texture2D tex = TextureAssets.Npc[Type].Value;
				for (int k = 0; k < NPC.oldPos.Length; k++) {
					Vector2 pos = NPC.oldPos[k] + NPC.Size / 2f - screenPos;
					Color c = Main.hslToRgb(k / (float)NPC.oldPos.Length, 1f, 0.6f) * 0.5f;
					c.A = 0;
					spriteBatch.Draw(tex, pos, NPC.frame, c, NPC.rotation, NPC.frame.Size() / 2f, NPC.scale, SpriteEffects.None, 0f);
				}
			}
			return true;
		}

		public override Color? GetAlpha(Color drawColor) => Color.Lerp(drawColor, Color.White, 0.6f);
	}
}
