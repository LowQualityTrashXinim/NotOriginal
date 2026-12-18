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
using NotOriginal.Content.Buffs;
using NotOriginal.Content.Items.Consumables;
using NotOriginal.Content.Items.Materials;
using NotOriginal.Content.Items.Placeable;
using NotOriginal.Content.Items.Weapons.Magic;
using NotOriginal.Content.Items.Weapons.Melee;
using NotOriginal.Content.Items.Weapons.Ranged;
using NotOriginal.Content.Items.Weapons.Summon;
using NotOriginal.Content.Projectiles;

namespace NotOriginal.Content.NPCs.Rimeheart
{
	/// <summary>Rimeheart: a frozen crystal heart in the Snow biome, fought after a mechanical boss. See docs/DESIGN.md.</summary>
	[AutoloadBossHead]
	public class Rimeheart : BossBase
	{
		private enum Attack { IcicleRain, FrostBeams, ShardOrbit, GlacierGrid, FrozenCharge, AbsoluteZero }

		private const int IcicleDamage = 60;
		private const int BeamDamage = 70;
		private const int ShardDamage = 62;

		private Attack Current => (Attack)(int)StateRaw;
		private bool PhaseTwo => Phase >= 1;
		private bool Desperate => Phase >= 2;

		/// <summary>Frozen Charge direction, locked when its warning line appears (the server picks it; synced).</summary>
		private float dashAngle;

		public override void SendExtraAI(BinaryWriter writer) => writer.Write(dashAngle);

		public override void ReceiveExtraAI(BinaryReader reader) => dashAngle = reader.ReadSingle();

		public override void SetStaticDefaults() {
			Main.npcFrameCount[Type] = 6;
			NPCID.Sets.MPAllowedEnemies[Type] = true;
			NPCID.Sets.BossBestiaryPriority.Add(Type);
			NPCID.Sets.SpecificDebuffImmunity[Type][BuffID.Frostburn] = true;
			NPCID.Sets.SpecificDebuffImmunity[Type][BuffID.Frostburn2] = true;
			NPCID.Sets.SpecificDebuffImmunity[Type][BuffID.Confused] = true;
		}

		public override void SetDefaults() {
			NPC.width = 84;
			NPC.height = 96;
			NPC.damage = 70;
			NPC.defense = 28;
			NPC.lifeMax = 36000;
			NPC.HitSound = SoundID.NPCHit5;
			NPC.DeathSound = SoundID.NPCDeath7;
			NPC.knockBackResist = 0f;
			NPC.noGravity = true;
			NPC.noTileCollide = true;
			NPC.coldDamage = true;
			NPC.value = Item.buyPrice(gold: 12);
			NPC.boss = true;
			NPC.npcSlots = 12f;
			NPC.aiStyle = -1;
			if (!Main.dedServ) {
				Music = MusicID.Boss4;
			}
		}

		public override void SetBestiary(BestiaryDatabase database, BestiaryEntry bestiaryEntry) {
			bestiaryEntry.Info.AddRange(new List<IBestiaryInfoElement> {
				BestiaryDatabaseNPCsPopulator.CommonTags.SpawnConditions.Biomes.Snow,
				new FlavorTextBestiaryInfoElement("Mods.NotOriginal.Bestiary.Rimeheart"),
			});
		}

		public override void ModifyNPCLoot(NPCLoot npcLoot) {
			npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<RimeheartTrophyItem>(), 10));
			npcLoot.Add(ItemDropRule.BossBag(ModContent.ItemType<RimeheartBag>()));
			LeadingConditionRule notExpert = new LeadingConditionRule(new Conditions.NotExpert());
			notExpert.OnSuccess(ItemDropRule.Common(ModContent.ItemType<RimeShard>(), 1, 20, 28));
			notExpert.OnSuccess(ItemDropRule.OneFromOptions(1, ModContent.ItemType<Rimecleaver>(), ModContent.ItemType<HailstormRepeater>(),
				ModContent.ItemType<ShatterglassWand>(), ModContent.ItemType<FrostlingStaff>()));
			npcLoot.Add(notExpert);
		}

		public override void BossLoot(ref int potionType) {
			potionType = ItemID.GreaterHealingPotion;
		}

		public override void OnKill() {
			NPC.SetEventFlagCleared(ref DownedBossSystem.downedRimeheart, -1);
		}

		/// <summary>The server picks the next attack at random (never the same one twice in a row).</summary>
		private void Next() {
			if (!IsServer) {
				return;
			}
			int[] pool = PhaseTwo
				? new[] { (int)Attack.IcicleRain, (int)Attack.FrostBeams, (int)Attack.ShardOrbit, (int)Attack.GlacierGrid, (int)Attack.FrozenCharge }
				: new[] { (int)Attack.IcicleRain, (int)Attack.FrostBeams, (int)Attack.ShardOrbit, (int)Attack.GlacierGrid };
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
			if (PhaseTwo && NPC.localAI[0] == 0f) {
				NPC.localAI[0] = 1f;
				SoundEngine.PlaySound(SoundID.Item120, NPC.Center);
			}

			if (!Desperate && NPC.life < NPC.lifeMax / 5 && IsServer) {
				Phase = 2;
				SetState((int)Attack.AbsoluteZero);
			}
			if (Desperate && NPC.localAI[1] == 0f) {
				NPC.localAI[1] = 1f;
				SoundEngine.PlaySound(SoundID.Item120 with { Pitch = -0.6f }, NPC.Center);
			}

			Timer++;
			switch (Current) {
				case Attack.GlacierGrid:
					DoGlacierGrid(player);
					break;
				case Attack.FrozenCharge:
					DoFrozenCharge(player);
					break;
				case Attack.AbsoluteZero:
					DoAbsoluteZero(player);
					break;
				case Attack.IcicleRain:
					HoverTo(player.Center + new Vector2((float)System.Math.Sin(Timer * 0.03f) * 200f, -300f), 8f, 0.05f);
					if (Timer > 15 && Timer < 175 && Timer % (PhaseTwo ? 6 : 10) == 0) {
						Vector2 spot = new Vector2(player.Center.X + Main.rand.NextFloat(-620f, 620f), player.Center.Y - 520f);
						Shoot(spot, Vector2.Zero, ModContent.ProjectileType<FallingIcicle>(), IcicleDamage);
					}
					if (Timer >= 175 + FallingIcicle.Warning + 40) {
						Next();
					}
					break;

				case Attack.FrostBeams:
					HoverTo(player.Center + new Vector2(0, -200f), 5f, 0.05f);
					if (Timer == 10) {
						int beams = PhaseTwo ? 4 : 3;
						float start = (player.Center - NPC.Center).ToRotation() + MathHelper.Pi / beams;
						for (int i = 0; i < beams; i++) {
							float dir = PhaseTwo && i % 2 == 1 ? -1f : 1f;
							Shoot(NPC.Center, Vector2.Zero, ModContent.ProjectileType<FrostBeam>(), BeamDamage,
								start + MathHelper.TwoPi * i / beams, NPC.whoAmI, 0.011f * dir);
						}
					}
					if (Timer >= 10 + FrostBeam.Warning + FrostBeam.Active + 30) {
						Next();
					}
					break;

				case Attack.ShardOrbit:
					HoverTo(player.Center + new Vector2(player.Center.X < NPC.Center.X ? 260 : -260, -160f), 6f, 0.05f);
					if (Timer == 10) {
						SoundEngine.PlaySound(SoundID.Item30, NPC.Center);
						for (int i = 0; i < 12; i++) {
							Shoot(NPC.Center, Vector2.Zero, ModContent.ProjectileType<OrbitShard>(), ShardDamage, NPC.whoAmI, i);
						}
					}
					if (Timer >= 10 + OrbitShard.OrbitTime + OrbitShard.HoldTime + 12 * OrbitShard.LaunchSpacing + 40) {
						Next();
					}
					break;
			}
			NPC.rotation = NPC.velocity.X * 0.02f;
			Lighting.AddLight(NPC.Center, 0.35f, 0.6f, 0.8f);
		}

		/// <summary>Lines of ice lock into a grid over the player: two columns and a row, then the cells shift for a second grid in phase two.</summary>
		private void DoGlacierGrid(Player player) {
			HoverTo(player.Center + new Vector2(0, -320f), 6f, 0.05f);
			int grids = PhaseTwo ? 2 : 1;
			for (int g = 0; g < grids; g++) {
				if (Timer == 20 + g * 60) {
					SoundEngine.PlaySound(SoundID.Item30 with { Pitch = -0.3f }, player.Center);
					float shift = g == 1 ? 90f : 0f;
					BossKit.LineThrough(NPC, player.Center + new Vector2(-90f + shift, 0), MathHelper.PiOver2, BeamDamage, HColor.Ice);
					BossKit.LineThrough(NPC, player.Center + new Vector2(90f + shift, 0), MathHelper.PiOver2, BeamDamage, HColor.Ice);
					BossKit.LineThrough(NPC, player.Center + new Vector2(0, g == 1 ? 80f : -80f), 0f, BeamDamage, HColor.Ice);
				}
			}
			if (Timer >= 20 + (grids - 1) * 60 + HBeam.Warning + HBeam.Active + 30) {
				Next();
			}
		}

		/// <summary>Phase two: three warned charges; the heart leaves icicles hanging along its path that drop moments later.</summary>
		private void DoFrozenCharge(Player player) {
			const int Aim = 34;
			if (Counter % 2 == 0) {
				HoverTo(player.Center + new Vector2(player.Center.X < NPC.Center.X ? 420 : -420, -120f), 15f, 0.12f);
				if (Timer == Aim - 20 && IsServer) {
					dashAngle = (player.Center - NPC.Center).ToRotation();
					NPC.netUpdate = true;
					BossKit.Telegraph(NPC, NPC.Center, dashAngle, 20, HColor.Ice, 1000f, true);
				}
				if (Timer >= Aim) {
					Timer = 0;
					Counter++;
					NPC.velocity = dashAngle.ToRotationVector2() * 20f;
					SoundEngine.PlaySound(SoundID.Item120 with { Pitch = 0.3f }, NPC.Center);
				}
				return;
			}
			if (Timer % 6 == 0) {
				Shoot(NPC.Center, Vector2.Zero, ModContent.ProjectileType<FallingIcicle>(), IcicleDamage);
			}
			if (Timer > 26) {
				NPC.velocity *= 0.88f;
			}
			if (Timer >= 38) {
				Timer = 0;
				Counter++;
				if (Counter >= 6) {
					Next();
				}
			}
		}

		/// <summary>Desperation (once, at 20%): absolute zero. Four frost beams turn round the heart, icicles rain, and the cold slows everyone near.</summary>
		private void DoAbsoluteZero(Player player) {
			HoverTo(player.Center + new Vector2(0, -240f), 3f, 0.04f);
			if (Timer == 20) {
				SoundEngine.PlaySound(SoundID.Item120, NPC.Center);
				float start = (player.Center - NPC.Center).ToRotation() + MathHelper.PiOver4;
				for (int i = 0; i < 4; i++) {
					Shoot(NPC.Center, Vector2.Zero, ModContent.ProjectileType<FrostBeam>(), BeamDamage, start + MathHelper.PiOver2 * i, NPC.whoAmI, 0.009f);
				}
			}
			if (Timer > 20 && Timer < 20 + FrostBeam.Warning + FrostBeam.Active && Timer % 12 == 0) {
				Vector2 spot = new Vector2(player.Center.X + Main.rand.NextFloat(-520f, 520f), player.Center.Y - 500f);
				Shoot(spot, Vector2.Zero, ModContent.ProjectileType<FallingIcicle>(), IcicleDamage);
			}
			if (Main.netMode != NetmodeID.Server && Timer > 20 && Timer < 20 + FrostBeam.Warning + FrostBeam.Active) {
				Player local = Main.LocalPlayer;
				if (!local.dead && Vector2.Distance(local.Center, NPC.Center) < 1400f) {
					local.AddBuff(BuffID.Chilled, 30);
				}
			}
			if (Timer >= 20 + FrostBeam.Warning + FrostBeam.Active + 40) {
				Next();
			}
		}

		public override void FindFrame(int frameHeight) {
			if (++NPC.frameCounter >= 7) {
				NPC.frameCounter = 0;
				NPC.frame.Y = (NPC.frame.Y + frameHeight) % (frameHeight * Main.npcFrameCount[Type]);
			}
		}

		public override void HitEffect(NPC.HitInfo hit) {
			if (Main.netMode == NetmodeID.Server) {
				return;
			}
			int count = NPC.life <= 0 ? 70 : 4;
			for (int i = 0; i < count; i++) {
				Dust.NewDust(NPC.position, NPC.width, NPC.height, DustID.Ice, hit.HitDirection * 2f, -1f, 0, default, 1.3f);
			}
		}

		public override Color? GetAlpha(Color drawColor) => Color.Lerp(drawColor, Color.White, 0.45f);
	}

	/// <summary>Icicle: hangs with a warning streak for <see cref="Warning"/> ticks, then drops.</summary>
	public class FallingIcicle : ModProjectile
	{
		public const int Warning = 36;

		public override void SetDefaults() {
			Projectile.width = 12;
			Projectile.height = 12;
			Projectile.hostile = true;
			Projectile.penetrate = 1;
			Projectile.timeLeft = Warning + 120;
			Projectile.tileCollide = false;
		}

		public override void AI() {
			Projectile.ai[0]++;
			if (Projectile.ai[0] < Warning) {
				Projectile.velocity = Vector2.Zero;
				Projectile.Opacity = Projectile.ai[0] / Warning;
				if (Main.netMode != NetmodeID.Server && Main.rand.NextBool(3)) {
					Dust d = Dust.NewDustPerfect(Projectile.Center + new Vector2(0, Main.rand.NextFloat(0, 500)), DustID.IceTorch, Vector2.Zero, 150, default, 0.8f);
					d.noGravity = true;
				}
			}
			else if (Projectile.ai[0] == Warning) {
				Projectile.velocity = new Vector2(0, 15f);
			}
			else if (Projectile.ai[0] > Warning + 40) {
				Projectile.tileCollide = true;
			}
			Projectile.rotation = 0f;
		}

		public override bool CanHitPlayer(Player target) => Projectile.ai[0] >= Warning;

		public override void OnHitPlayer(Player target, Player.HurtInfo info) {
			target.AddBuff(BuffID.Frostburn, 120);
		}

		public override void OnKill(int timeLeft) {
			SoundEngine.PlaySound(SoundID.Item27 with { Volume = 0.4f }, Projectile.Center);
			for (int i = 0; i < 4; i++) {
				Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, DustID.Ice);
			}
		}
	}

	/// <summary>
	/// Shard that orbits Rimeheart (ai[0] = NPC index, ai[1] = slot 0..11), freezes in place, then launches at the nearest player.
	/// </summary>
	public class OrbitShard : ModProjectile
	{
		public const int OrbitTime = 70;
		public const int HoldTime = 20;
		public const int LaunchSpacing = 6;
		private ref float Timer => ref Projectile.localAI[0];

		public override void SetStaticDefaults() {
			ProjectileID.Sets.TrailCacheLength[Type] = 5;
			ProjectileID.Sets.TrailingMode[Type] = 2;
		}

		public override void SetDefaults() {
			Projectile.width = 14;
			Projectile.height = 14;
			Projectile.hostile = true;
			Projectile.penetrate = 1;
			Projectile.tileCollide = false;
			Projectile.timeLeft = 400;
		}

		public override void AI() {
			Timer++;
			int npc = (int)Projectile.ai[0];
			int launchAt = OrbitTime + HoldTime + (int)Projectile.ai[1] * LaunchSpacing;
			if (Timer < OrbitTime) {
				if (npc < 0 || npc >= Main.maxNPCs || !Main.npc[npc].active) {
					Projectile.Kill();
					return;
				}
				float angle = Projectile.ai[1] / 12f * MathHelper.TwoPi + Timer * 0.05f;
				Projectile.Center = Main.npc[npc].Center + angle.ToRotationVector2() * 150f;
				Projectile.rotation = angle + MathHelper.PiOver2;
				Projectile.velocity = Vector2.Zero;
			}
			else if (Timer == launchAt) {
				Player target = Main.player[Player.FindClosest(Projectile.position, Projectile.width, Projectile.height)];
				Projectile.velocity = (target.Center - Projectile.Center).SafeNormalize(Vector2.UnitY) * 13f;
				Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2;
				SoundEngine.PlaySound(SoundID.Item28 with { Volume = 0.3f }, Projectile.Center);
				Projectile.netUpdate = true;
			}
			Lighting.AddLight(Projectile.Center, 0.2f, 0.35f, 0.45f);
		}

		public override bool CanHitPlayer(Player target) => Timer < OrbitTime || Projectile.velocity != Vector2.Zero;

		public override bool PreDraw(ref Color lightColor) {
			DrawHelper.DrawTrailAndSelf(Projectile, new Color(200, 240, 255, 150), Projectile.velocity == Vector2.Zero ? 0f : 0.5f, 0.1f);
			return false;
		}
	}
}
