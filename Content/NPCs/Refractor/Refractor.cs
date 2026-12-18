using System.Collections.Generic;
using System.IO;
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

namespace NotOriginal.Content.NPCs.Refractor
{
	/// <summary>Refractor: a living prism of the Hallow, early Hardmode. See docs/DESIGN.md.</summary>
	[AutoloadBossHead]
	public class Refractor : BossBase
	{
		private enum Attack { Refraction, PrismSpin, RainbowDash, SpectrumLines, PrismCage, InternalReflection }

		private const int LaserDamage = 52;
		private const int BoltDamage = 44;
		private const float LaserLength = 900f;

		private readonly List<Vector2> laserEnds = new List<Vector2>();
		private readonly List<float> laserAngles = new List<float>();

		private Attack Current => (Attack)(int)StateRaw;
		private bool PhaseTwo => Phase >= 1;
		private bool Desperate => Phase >= 2;

		/// <summary>Rainbow Dash direction and Spectrum Lines' starting angle (the server picks them; synced).</summary>
		private float dashAngle;
		private float spectrumBase;

		public override void SendExtraAI(BinaryWriter writer) {
			writer.Write(dashAngle);
			writer.Write(spectrumBase);
		}

		public override void ReceiveExtraAI(BinaryReader reader) {
			dashAngle = reader.ReadSingle();
			spectrumBase = reader.ReadSingle();
		}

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

		/// <summary>The server picks the next attack at random (never the same one twice in a row).</summary>
		private void Next() {
			if (!IsServer) {
				return;
			}
			int[] pool = PhaseTwo
				? new[] { (int)Attack.Refraction, (int)Attack.PrismSpin, (int)Attack.RainbowDash, (int)Attack.SpectrumLines, (int)Attack.PrismCage }
				: new[] { (int)Attack.Refraction, (int)Attack.PrismSpin, (int)Attack.RainbowDash, (int)Attack.SpectrumLines };
			SetState(BossKit.Pick((int)Current, pool));
		}

		public override void AI() {
			if (!UpdateTarget(out Player player)) {
				return;
			}
			if (Phase == 0 && NPC.life < NPC.lifeMax / 2 && IsServer) {
				Phase = 1;
				NPC.netUpdate = true;
			}

			if (!Desperate && NPC.life < NPC.lifeMax / 5 && IsServer) {
				Phase = 2;
				SetState((int)Attack.InternalReflection);
			}
			if (Desperate && NPC.localAI[1] == 0f) {
				NPC.localAI[1] = 1f;
				SoundEngine.PlaySound(SoundID.Item163 with { Pitch = -0.5f }, NPC.Center);
			}

			Timer++;
			switch (Current) {
				case Attack.SpectrumLines:
					DoSpectrumLines(player);
					break;
				case Attack.PrismCage:
					DoPrismCage(player);
					break;
				case Attack.InternalReflection:
					DoInternalReflection(player);
					break;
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
						int aim = PhaseTwo ? 28 : 36;
						if (Timer == aim - 18 && IsServer) {
							dashAngle = (player.Center - NPC.Center).ToRotation();
							NPC.netUpdate = true;
							BossKit.Telegraph(NPC, NPC.Center, dashAngle, 18, HColor.Star, 900f, true);
						}
						if (Timer >= aim) {
							Timer = 0;
							Counter++;
							NPC.velocity = dashAngle.ToRotationVector2() * 22f;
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

		/// <summary>Light beams cut through the player's position one after another, each turned a little further round.</summary>
		private void DoSpectrumLines(Player player) {
			HoverTo(player.Center + new Vector2(player.Center.X < NPC.Center.X ? 380 : -380, -220), 8f, 0.06f);
			int lines = PhaseTwo ? 6 : 4;
			for (int k = 0; k < lines; k++) {
				if (Timer == 20 + k * 16) {
					SoundEngine.PlaySound(SoundID.Item72 with { Volume = 0.5f, Pitch = 0.2f * k }, NPC.Center);
					float angle = spectrumBase + k * MathHelper.Pi / lines;
					BossKit.LineThrough(NPC, player.Center, angle, LaserDamage, k % 2 == 0 ? HColor.Star : HColor.Holy);
				}
			}
			if (Timer == 1 && IsServer) {
				spectrumBase = Main.rand.NextFloat(MathHelper.Pi);
				NPC.netUpdate = true;
			}
			if (Timer >= 20 + (lines - 1) * 16 + HBeam.Warning + HBeam.Active + 30) {
				Next();
			}
		}

		/// <summary>Phase two: a box of light closes round the player (warned), while prism bolts pour in from the Refractor.</summary>
		private void DoPrismCage(Player player) {
			HoverTo(player.Center + new Vector2(0, -380), 8f, 0.05f);
			if (Timer == 15) {
				SoundEngine.PlaySound(SoundID.Item29 with { Pitch = 0.4f }, player.Center);
				const float half = 230f;
				BossKit.LineThrough(NPC, player.Center + new Vector2(0, -half), 0f, LaserDamage, HColor.Holy, 600f);
				BossKit.LineThrough(NPC, player.Center + new Vector2(0, half), 0f, LaserDamage, HColor.Holy, 600f);
				BossKit.LineThrough(NPC, player.Center + new Vector2(-half, 0), MathHelper.PiOver2, LaserDamage, HColor.Holy, 600f);
				BossKit.LineThrough(NPC, player.Center + new Vector2(half, 0), MathHelper.PiOver2, LaserDamage, HColor.Holy, 600f);
			}
			if (Timer > 25 && Timer < 15 + HBeam.Warning + HBeam.Active && Timer % 10 == 0) {
				Vector2 aim = (player.Center - NPC.Center).SafeNormalize(Vector2.UnitY);
				for (int i = -1; i <= 1; i++) {
					Shoot(NPC.Center, aim.RotatedBy(i * 0.25f) * 7f, ModContent.ProjectileType<PrismBolt>(), BoltDamage, 0f, (Timer / 10 + i + 3) % 3);
				}
			}
			if (Timer >= 15 + HBeam.Warning + HBeam.Active + 40) {
				Next();
			}
		}

		/// <summary>Desperation (once, at 20%): the Refractor holds still and spins a fan of three beams round itself, twice, with prism rings between.</summary>
		private void DoInternalReflection(Player player) {
			NPC.velocity *= 0.9f;
			for (int v = 0; v < 2; v++) {
				int at = 30 + v * (HBeam.Warning + HBeam.Active + 20);
				if (Timer == at) {
					SoundEngine.PlaySound(SoundID.Item122, NPC.Center);
					float start = (player.Center - NPC.Center).ToRotation() + (v == 0 ? 0.6f : -0.6f);
					for (int i = 0; i < 3; i++) {
						BossKit.Beam(NPC, NPC.Center, start + i * MathHelper.TwoPi / 3f, LaserDamage, HColor.Star, v == 0 ? 0.018f : -0.018f, true, 1100f);
					}
				}
				if (Timer == at + HBeam.Warning + 4) {
					int count = 14;
					for (int i = 0; i < count; i++) {
						Shoot(NPC.Center, (MathHelper.TwoPi * i / count).ToRotationVector2() * 5f, ModContent.ProjectileType<PrismBolt>(), BoltDamage, 0f, i % 3);
					}
				}
			}
			if (Timer >= 30 + 2 * (HBeam.Warning + HBeam.Active + 20) + 30) {
				Next();
			}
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
