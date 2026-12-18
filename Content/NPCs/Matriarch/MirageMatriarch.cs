using System;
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

namespace NotOriginal.Content.NPCs.Matriarch
{
	/// <summary>
	/// Mirage Matriarch: desert boss after the evil boss. The real Matriarch stands in one of several "slots" circling the
	/// player; the other slots hold mirages that attack too but can't be hurt. Only the real one casts a shadow.
	/// </summary>
	[AutoloadBossHead]
	public class MirageMatriarch : BossBase
	{
		private enum Attack { SandLances, Shuffle, DuneSweep, ScarabSwarm, Quicksand, MirageBeams, Sandstorm }

		private const int LanceDamage = 22;
		private const int PuffDamage = 18;
		private const int ScarabDamage = 20;
		private const float Radius = 320f;

		private float baseAngle;
		private int realSlot;

		private Attack Current => (Attack)(int)StateRaw;
		private bool PhaseTwo => Phase >= 1;
		private bool Desperate => Phase >= 2;
		private int Slots => PhaseTwo ? 5 : 3;

		public override void SetStaticDefaults() {
			Main.npcFrameCount[Type] = 4;
			NPCID.Sets.MPAllowedEnemies[Type] = true;
			NPCID.Sets.BossBestiaryPriority.Add(Type);
			NPCID.Sets.SpecificDebuffImmunity[Type][BuffID.Confused] = true;
		}

		public override void SetDefaults() {
			NPC.width = 60;
			NPC.height = 96;
			NPC.damage = 28;
			NPC.defense = 12;
			NPC.lifeMax = 4500;
			NPC.HitSound = SoundID.NPCHit23;
			NPC.DeathSound = SoundID.NPCDeath39;
			NPC.knockBackResist = 0f;
			NPC.noGravity = true;
			NPC.noTileCollide = true;
			NPC.value = Item.buyPrice(gold: 4);
			NPC.boss = true;
			NPC.npcSlots = 10f;
			NPC.aiStyle = -1;
			if (!Main.dedServ) {
				Music = MusicID.Boss2;
			}
		}

		public override void SetBestiary(BestiaryDatabase database, BestiaryEntry bestiaryEntry) {
			bestiaryEntry.Info.AddRange(new List<IBestiaryInfoElement> {
				BestiaryDatabaseNPCsPopulator.CommonTags.SpawnConditions.Biomes.Desert,
				new FlavorTextBestiaryInfoElement("Mods.NotOriginal.Bestiary.MirageMatriarch"),
			});
		}

		public override void ModifyNPCLoot(NPCLoot npcLoot) {
			npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<MatriarchTrophyItem>(), 10));
			npcLoot.Add(ItemDropRule.BossBag(ModContent.ItemType<MatriarchBag>()));
			LeadingConditionRule notExpert = new LeadingConditionRule(new Conditions.NotExpert());
			notExpert.OnSuccess(ItemDropRule.Common(ModContent.ItemType<MirageSilk>(), 1, 18, 26));
			notExpert.OnSuccess(ItemDropRule.OneFromOptions(1, ModContent.ItemType<MirageKhopesh>(), ModContent.ItemType<MirageLongbow>(),
				ModContent.ItemType<DuneTome>(), ModContent.ItemType<ScarabStaff>()));
			npcLoot.Add(notExpert);
		}

		public override void BossLoot(ref int potionType) {
			potionType = ItemID.LesserHealingPotion;
		}

		public override void OnKill() {
			NPC.SetEventFlagCleared(ref DownedBossSystem.downedMatriarch, -1);
		}

		public override void SendExtraAI(BinaryWriter writer) {
			writer.Write(baseAngle);
			writer.Write((byte)realSlot);
		}

		public override void ReceiveExtraAI(BinaryReader reader) {
			baseAngle = reader.ReadSingle();
			realSlot = reader.ReadByte();
		}

		private Vector2 SlotPosition(Player player, int slot) => player.Center + (baseAngle + slot * MathHelper.TwoPi / Slots).ToRotationVector2() * Radius;

		/// <summary>The server picks the next attack at random (never the same one twice in a row).</summary>
		private void Next() {
			if (!IsServer) {
				return;
			}
			int[] pool = PhaseTwo
				? new[] { (int)Attack.SandLances, (int)Attack.Shuffle, (int)Attack.DuneSweep, (int)Attack.ScarabSwarm, (int)Attack.Quicksand, (int)Attack.MirageBeams }
				: new[] { (int)Attack.SandLances, (int)Attack.Shuffle, (int)Attack.DuneSweep, (int)Attack.Quicksand };
			SetState(BossKit.Pick((int)Current, pool));
		}

		public override void AI() {
			if (!UpdateTarget(out Player player)) {
				NPC.alpha = 0;
				return;
			}
			if (Phase == 0 && NPC.life < NPC.lifeMax / 2 && IsServer) {
				Phase = 1;
				NPC.netUpdate = true;
			}
			if (realSlot >= Slots) {
				realSlot = 0;
			}
			if (!Desperate && NPC.life < NPC.lifeMax / 5 && IsServer) {
				Phase = 2;
				NPC.alpha = 0;
				NPC.dontTakeDamage = false;
				SetState((int)Attack.Sandstorm);
			}
			if (Desperate && NPC.localAI[1] == 0f) {
				NPC.localAI[1] = 1f;
				SoundEngine.PlaySound(SoundID.Roar with { Pitch = 0.5f }, NPC.Center);
			}

			Timer++;
			if (Current != Attack.DuneSweep) {
				baseAngle += 0.008f;
			}
			switch (Current) {
				case Attack.SandLances:
					HoverTo(SlotPosition(player, realSlot), 12f, 0.12f);
					if (Timer % 40 == 0 && Counter < 3) {
						SoundEngine.PlaySound(SoundID.Item19, NPC.Center);
						for (int s = 0; s < Slots; s++) {
							Vector2 from = s == realSlot ? NPC.Center : SlotPosition(player, s);
							Vector2 aim = (player.Center - from).SafeNormalize(Vector2.UnitY) * 8.5f;
							Shoot(from, aim, ModContent.ProjectileType<SandLance>(), LanceDamage);
						}
						Counter++;
					}
					if (Timer >= 40 * 3 + 40) {
						Next();
					}
					break;

				case Attack.Shuffle:
					NPC.velocity *= 0.85f;
					NPC.dontTakeDamage = true;
					if (Timer <= 20) {
						NPC.alpha = (int)(255 * Timer / 20f);
					}
					else if (Timer == 21 && IsServer) {
						realSlot = Main.rand.Next(Slots);
						baseAngle += Main.rand.NextFloat(0.5f, 2f);
						NPC.Center = SlotPosition(player, realSlot);
						NPC.netUpdate = true;
					}
					else if (Timer <= 41) {
						NPC.alpha = (int)(255 * (1f - (Timer - 21) / 20f));
					}
					else {
						NPC.alpha = 0;
						NPC.dontTakeDamage = false;
						Next();
					}
					break;

				case Attack.DuneSweep:
					DoSweep(player);
					break;

				case Attack.Quicksand:
					DoQuicksand(player);
					break;

				case Attack.MirageBeams:
					DoMirageBeams(player);
					break;

				case Attack.Sandstorm:
					DoSandstorm(player);
					break;

				case Attack.ScarabSwarm:
					HoverTo(SlotPosition(player, realSlot), 10f, 0.1f);
					if (Timer == 20 || Timer == 60) {
						SoundEngine.PlaySound(SoundID.Item97, NPC.Center);
						for (int s = 0; s < Slots; s += 2) {
							Vector2 from = s == realSlot ? NPC.Center : SlotPosition(player, s);
							for (int i = 0; i < 3; i++) {
								Shoot(from, Main.rand.NextVector2CircularEdge(4f, 4f), ModContent.ProjectileType<HomingScarab>(), ScarabDamage, 0f, player.whoAmI);
							}
						}
					}
					if (Timer >= 140) {
						Next();
					}
					break;
			}
			NPC.spriteDirection = NPC.direction = player.Center.X > NPC.Center.X ? 1 : -1;
			NPC.rotation = NPC.velocity.X * 0.02f;
		}

		/// <summary>Counter: even = line up beside the player, odd = sweep across. Two sweeps.</summary>
		private void DoSweep(Player player) {
			if (Counter % 2 == 0) {
				float side = Counter % 4 == 0 ? -1 : 1;
				HoverTo(player.Center + new Vector2(side * 520f, -20f), 18f, 0.15f);
				if (Timer == 1) {
					// Warn along the path she is about to sweep.
					BossKit.Telegraph(NPC, NPC.Center, side < 0 ? 0f : MathHelper.Pi, 40, HColor.Sand, 1040f, true);
				}
				if (Timer >= 40) {
					Timer = 0;
					Counter++;
					NPC.velocity = new Vector2(-side * 17f, 0f);
					NPC.netUpdate = true;
					SoundEngine.PlaySound(SoundID.Item45, NPC.Center);
				}
			}
			else {
				if (Timer % 4 == 0) {
					Shoot(NPC.Center, new Vector2(0, Main.rand.NextFloat(-0.5f, 0.5f)), ModContent.ProjectileType<SandPuff>(), PuffDamage);
				}
				if (Timer >= 60) {
					NPC.velocity *= 0.5f;
					Timer = 0;
					Counter++;
					if (Counter >= 4) {
						Next();
					}
				}
			}
		}

		/// <summary>Quicksand pits open under the player, each one leading where they're heading.</summary>
		private void DoQuicksand(Player player) {
			HoverTo(SlotPosition(player, realSlot), 10f, 0.1f);
			if (Timer >= 20 && Timer <= 20 + 25 * (PhaseTwo ? 4 : 3) && (Timer - 20) % 25 == 0) {
				SoundEngine.PlaySound(SoundID.Item45 with { Pitch = -0.5f, Volume = 0.6f }, player.Center);
				BossKit.Zone(NPC, player.Center + player.velocity * 20f, 72f, 45, LanceDamage, HColor.Sand);
			}
			if (Timer >= 20 + 25 * 4 + 70) {
				Next();
			}
		}

		/// <summary>Phase two: every mirage (and the Matriarch herself) aims a beam at the player; a second volley follows from rotated spots.</summary>
		private void DoMirageBeams(Player player) {
			HoverTo(SlotPosition(player, realSlot), 10f, 0.1f);
			if (Timer == 20 || Timer == 75) {
				SoundEngine.PlaySound(SoundID.Item19 with { Pitch = -0.3f }, NPC.Center);
				float turn = Timer == 75 ? MathHelper.Pi / Slots : 0f;
				for (int s = 0; s < Slots; s++) {
					Vector2 from = player.Center + (baseAngle + turn + s * MathHelper.TwoPi / Slots).ToRotationVector2() * Radius;
					BossKit.Beam(NPC, from, (player.Center - from).ToRotation(), LanceDamage, HColor.Sand, 0f, false, Radius * 2f);
				}
			}
			if (Timer >= 75 + HBeam.Warning + HBeam.Active + 30) {
				Next();
			}
		}

		/// <summary>Desperation (once, at 20%): a sandstorm. Sand falls around the player, lines sweep across them, and scarabs rise.</summary>
		private void DoSandstorm(Player player) {
			NPC.alpha = 0;
			NPC.dontTakeDamage = false;
			HoverTo(SlotPosition(player, realSlot), 9f, 0.08f);
			if (Timer > 20 && Timer < 320) {
				if (Timer % 10 == 0) {
					BossKit.Falling(NPC, new Vector2(player.Center.X + Main.rand.NextFloat(-500f, 500f), player.Center.Y - 450f), 45, PuffDamage, HColor.Sand);
				}
				if (Timer % 80 == 40) {
					SoundEngine.PlaySound(SoundID.Item45, player.Center);
					BossKit.LineThrough(NPC, player.Center + new Vector2(0, Main.rand.NextFloat(-40f, 40f)), 0f, LanceDamage, HColor.Sand);
				}
				if (Timer % 100 == 50) {
					for (int i = 0; i < 3; i++) {
						BossKit.Shoot(NPC, NPC.Center, Main.rand.NextVector2CircularEdge(4f, 4f), ModContent.ProjectileType<HomingScarab>(), ScarabDamage, 0f, player.whoAmI);
					}
				}
				if (Main.netMode != NetmodeID.Server && Main.rand.NextBool(2)) {
					Dust.NewDustPerfect(player.Center + new Vector2(Main.rand.NextFloat(-900, 900), Main.rand.NextFloat(-500, 500)), DustID.Sand, new Vector2(-9f, 1f), 100, default, 1.2f).noGravity = true;
				}
			}
			if (Timer >= 360) {
				Next();
			}
		}

		public override void FindFrame(int frameHeight) {
			if (++NPC.frameCounter >= 8) {
				NPC.frameCounter = 0;
				NPC.frame.Y = (NPC.frame.Y + frameHeight) % (frameHeight * Main.npcFrameCount[Type]);
			}
		}

		public override void HitEffect(NPC.HitInfo hit) {
			if (Main.netMode == NetmodeID.Server) {
				return;
			}
			int count = NPC.life <= 0 ? 60 : 4;
			for (int i = 0; i < count; i++) {
				Dust.NewDust(NPC.position, NPC.width, NPC.height, DustID.Sand, hit.HitDirection * 2f, -1f);
			}
		}

		public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor) {
			Texture2D tex = TextureAssets.Npc[Type].Value;
			Vector2 origin = NPC.frame.Size() / 2f;
			SpriteEffects fx = NPC.spriteDirection == 1 ? SpriteEffects.FlipHorizontally : SpriteEffects.None;
			Player player = NPC.target >= 0 && NPC.target < Main.maxPlayers ? Main.player[NPC.target] : null;

			// The tell: only the real Matriarch casts a shadow.
			Texture2D pixel = TextureAssets.MagicPixel.Value;
			Main.EntitySpriteDraw(pixel, NPC.Bottom + new Vector2(0, 10) - screenPos, new Rectangle(0, 0, 1, 1), Color.Black * 0.35f * NPC.Opacity, 0f,
				new Vector2(0.5f, 0.5f), new Vector2(44f, 8f), SpriteEffects.None, 0);

			if (player != null && Current != Attack.DuneSweep) {
				float shimmer = 0.75f + 0.1f * (float)Math.Sin(Main.GlobalTimeWrappedHourly * 6f);
				for (int s = 0; s < Slots; s++) {
					if (s == realSlot) {
						continue;
					}
					Vector2 pos = SlotPosition(player, s);
					spriteBatch.Draw(tex, pos - screenPos, NPC.frame, Color.Lerp(drawColor, Color.White, 0.3f) * shimmer * NPC.Opacity, NPC.rotation, origin, NPC.scale, fx, 0f);
				}
			}
			spriteBatch.Draw(tex, NPC.Center - screenPos, NPC.frame, Color.Lerp(drawColor, Color.White, 0.3f) * NPC.Opacity, NPC.rotation, origin, NPC.scale, fx, 0f);
			return false;
		}
	}

	/// <summary>Mirage Matriarch's thrown lance of sand.</summary>
	public class SandLance : ModProjectile
	{
		public override void SetStaticDefaults() {
			ProjectileID.Sets.TrailCacheLength[Type] = 5;
			ProjectileID.Sets.TrailingMode[Type] = 0;
		}

		public override void SetDefaults() {
			Projectile.width = 12;
			Projectile.height = 12;
			Projectile.hostile = true;
			Projectile.penetrate = 1;
			Projectile.tileCollide = false;
			Projectile.timeLeft = 200;
		}

		public override void AI() {
			Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2;
			if (Main.rand.NextBool(4)) {
				Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, DustID.Sand, 0, 0, 100, default, 0.8f).noGravity = true;
			}
		}

		public override bool PreDraw(ref Color lightColor) {
			DrawHelper.DrawTrailAndSelf(Projectile, Color.Lerp(lightColor, new Color(255, 230, 170), 0.5f), 0.35f, 0.1f);
			return false;
		}
	}

	/// <summary>Lingering puff of sand from Dune Sweep.</summary>
	public class SandPuff : ModProjectile
	{
		public override void SetDefaults() {
			Projectile.width = 26;
			Projectile.height = 26;
			Projectile.hostile = true;
			Projectile.penetrate = -1;
			Projectile.tileCollide = false;
			Projectile.timeLeft = 100;
		}

		public override void AI() {
			Projectile.velocity *= 0.95f;
			Projectile.rotation += 0.03f;
			Projectile.Opacity = Projectile.timeLeft < 30 ? Projectile.timeLeft / 30f : 0.9f;
		}

		public override bool CanHitPlayer(Player target) => Projectile.timeLeft > 20;

		public override Color? GetAlpha(Color lightColor) => Color.Lerp(lightColor, new Color(240, 220, 160), 0.4f) * Projectile.Opacity;
	}

	/// <summary>Homing scarab (ai[1] = target player). Stops homing after a while.</summary>
	public class HomingScarab : ModProjectile
	{
		public override void SetStaticDefaults() {
			Main.projFrames[Type] = 2;
		}

		public override void SetDefaults() {
			Projectile.width = 14;
			Projectile.height = 14;
			Projectile.hostile = true;
			Projectile.penetrate = 1;
			Projectile.tileCollide = false;
			Projectile.timeLeft = 220;
		}

		public override void AI() {
			Projectile.ai[0]++;
			int t = (int)Projectile.ai[1];
			if (Projectile.ai[0] > 15 && Projectile.ai[0] < 100 && t >= 0 && t < Main.maxPlayers && Main.player[t].active && !Main.player[t].dead) {
				Vector2 desired = (Main.player[t].Center - Projectile.Center).SafeNormalize(Vector2.Zero) * 7f;
				Projectile.velocity = Vector2.Lerp(Projectile.velocity, desired, 0.04f);
			}
			Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2;
			Projectile.frame = (int)(Projectile.ai[0] / 4) % 2;
		}
	}
}
