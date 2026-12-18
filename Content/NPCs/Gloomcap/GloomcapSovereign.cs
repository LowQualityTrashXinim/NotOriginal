using System;
using System.Collections.Generic;
using System.IO;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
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

namespace NotOriginal.Content.NPCs.Gloomcap
{
	/// <summary>Gloomcap Sovereign: post-Eye of Cthulhu boss of the Glowing Mushroom biome. See docs/DESIGN.md.</summary>
	[AutoloadBossHead]
	public class GloomcapSovereign : BossBase
	{
		private enum Attack { SporeRain, CapSlam, MyceliumBolts, Bloom, FairyRing, MyceliumSpread, SporeBloom }

		private const int CloudDamage = 16;
		private const int SporeDamage = 18;
		private const int BoltDamage = 20;

		private Attack Current => (Attack)(int)StateRaw;
		private bool PhaseTwo => Phase >= 1;
		private bool Desperate => Phase >= 2;

		/// <summary>Where the Fairy Ring's gap is (the server picks it; synced).</summary>
		private float gapAngle;

		public override void SendExtraAI(BinaryWriter writer) => writer.Write(gapAngle);

		public override void ReceiveExtraAI(BinaryReader reader) => gapAngle = reader.ReadSingle();

		public override void SetStaticDefaults() {
			Main.npcFrameCount[Type] = 6;
			NPCID.Sets.MPAllowedEnemies[Type] = true;
			NPCID.Sets.BossBestiaryPriority.Add(Type);
			NPCID.Sets.SpecificDebuffImmunity[Type][BuffID.Poisoned] = true;
			NPCID.Sets.SpecificDebuffImmunity[Type][BuffID.Confused] = true;
		}

		public override void SetDefaults() {
			NPC.width = 96;
			NPC.height = 84;
			NPC.damage = 24;
			NPC.defense = 10;
			NPC.lifeMax = 3800;
			NPC.HitSound = SoundID.NPCHit18;
			NPC.DeathSound = SoundID.NPCDeath21;
			NPC.knockBackResist = 0f;
			NPC.noGravity = true;
			NPC.noTileCollide = true;
			NPC.value = Item.buyPrice(gold: 3);
			NPC.boss = true;
			NPC.npcSlots = 10f;
			NPC.aiStyle = -1;
			if (!Main.dedServ) {
				Music = MusicID.Boss2;
			}
		}

		public override void SetBestiary(BestiaryDatabase database, BestiaryEntry bestiaryEntry) {
			bestiaryEntry.Info.AddRange(new List<IBestiaryInfoElement> {
				BestiaryDatabaseNPCsPopulator.CommonTags.SpawnConditions.Biomes.UndergroundMushroom,
				new FlavorTextBestiaryInfoElement("Mods.NotOriginal.Bestiary.GloomcapSovereign"),
			});
		}

		public override void ModifyNPCLoot(NPCLoot npcLoot) {
			npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<GloomcapTrophyItem>(), 10));
			npcLoot.Add(ItemDropRule.BossBag(ModContent.ItemType<GloomcapBag>()));
			LeadingConditionRule notExpert = new LeadingConditionRule(new Conditions.NotExpert());
			notExpert.OnSuccess(ItemDropRule.Common(ModContent.ItemType<GlowcapFiber>(), 1, 18, 26));
			notExpert.OnSuccess(ItemDropRule.OneFromOptions(1, ModContent.ItemType<Mycelium>(), ModContent.ItemType<Shroomshot>(),
				ModContent.ItemType<SporeWand>(), ModContent.ItemType<GlowcapStaff>()));
			npcLoot.Add(notExpert);
		}

		public override void BossLoot(ref int potionType) {
			potionType = ItemID.LesserHealingPotion;
		}

		public override void OnKill() {
			NPC.SetEventFlagCleared(ref DownedBossSystem.downedGloomcap, -1);
		}

		/// <summary>The server picks the next attack at random (never the same one twice in a row).</summary>
		private void Next() {
			if (!IsServer) {
				return;
			}
			int[] pool = PhaseTwo
				? new[] { (int)Attack.SporeRain, (int)Attack.CapSlam, (int)Attack.MyceliumBolts, (int)Attack.Bloom, (int)Attack.FairyRing, (int)Attack.MyceliumSpread }
				: new[] { (int)Attack.SporeRain, (int)Attack.CapSlam, (int)Attack.MyceliumBolts, (int)Attack.FairyRing };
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
				SoundEngine.PlaySound(SoundID.Roar, NPC.Center);
				for (int i = 0; i < 40; i++) {
					Dust.NewDustDirect(NPC.position, NPC.width, NPC.height, DustID.GlowingMushroom, Main.rand.NextFloat(-5, 5), Main.rand.NextFloat(-5, 5), 0, default, 1.5f);
				}
			}

			if (!Desperate && NPC.life < NPC.lifeMax / 5 && IsServer) {
				Phase = 2;
				SetState((int)Attack.SporeBloom);
			}
			if (Desperate && NPC.localAI[1] == 0f) {
				NPC.localAI[1] = 1f;
				SoundEngine.PlaySound(SoundID.Roar with { Pitch = 0.3f }, NPC.Center);
			}

			Timer++;
			switch (Current) {
				case Attack.FairyRing:
					DoFairyRing(player);
					break;
				case Attack.MyceliumSpread:
					DoMyceliumSpread(player);
					break;
				case Attack.SporeBloom:
					DoSporeBloom(player);
					break;
				case Attack.SporeRain:
					HoverTo(player.Center + new Vector2((float)Math.Sin(Timer * 0.03f) * 220f, -260f), 6f, 0.05f);
					if (Timer % (PhaseTwo ? 14 : 20) == 0) {
						SoundEngine.PlaySound(SoundID.Item34 with { Volume = 0.4f, Pitch = -0.5f }, NPC.Center);
						Shoot(NPC.Bottom + new Vector2(Main.rand.NextFloat(-40, 40), -10), new Vector2(0, 0.5f), ModContent.ProjectileType<SporeCloud>(), CloudDamage);
					}
					if (Timer >= 170) {
						Next();
					}
					break;

				case Attack.CapSlam:
					DoCapSlam(player);
					break;

				case Attack.MyceliumBolts:
					HoverTo(player.Center + new Vector2(player.Center.X < NPC.Center.X ? 300 : -300, -120), 7f, 0.06f);
					if (Timer % 45 == 0 && Counter < 3) {
						SoundEngine.PlaySound(SoundID.Item8, NPC.Center);
						int bolts = PhaseTwo ? 5 : 3;
						Vector2 aim = (player.Center - NPC.Center).SafeNormalize(Vector2.UnitY) * 5f;
						for (int i = 0; i < bolts; i++) {
							float rot = MathHelper.Lerp(-0.6f, 0.6f, i / (float)(bolts - 1));
							Shoot(NPC.Center, aim.RotatedBy(rot), ModContent.ProjectileType<MyceliumBolt>(), BoltDamage, 0f, player.whoAmI);
						}
						Counter++;
					}
					if (Timer >= 45 * 3 + 50) {
						Next();
					}
					break;

				case Attack.Bloom:
					HoverTo(player.Center + new Vector2(0, -300), 6f, 0.05f);
					if (Timer == 20) {
						SoundEngine.PlaySound(SoundID.Item76, NPC.Center);
						for (int i = 0; i < 4; i++) {
							Vector2 spot = player.Center + (MathHelper.PiOver4 + MathHelper.PiOver2 * i).ToRotationVector2() * 220f;
							Shoot(spot, Vector2.Zero, ModContent.ProjectileType<SporeMine>(), SporeDamage);
						}
					}
					if (Timer >= 20 + SporeMine.Fuse + 50) {
						Next();
					}
					break;
			}
			NPC.rotation = NPC.velocity.X * 0.03f;
			Lighting.AddLight(NPC.Center, 0.15f, 0.35f, 0.8f);
		}

		/// <summary>Counter: even = rise and shake, odd = slam. Two slams, three in phase two.</summary>
		private void DoCapSlam(Player player) {
			int slams = PhaseTwo ? 3 : 2;
			if (Counter % 2 == 0) {
				int rise = 40;
				int shake = PhaseTwo ? 18 : 26;
				if (Timer < rise) {
					HoverTo(player.Center + new Vector2(0, -360), 14f, 0.15f);
				}
				else {
					NPC.velocity *= 0.8f;
					NPC.position.X += Main.rand.NextFloat(-2f, 2f);
				}
				if (Timer == rise) {
					BossKit.Telegraph(NPC, NPC.Center, MathHelper.PiOver2, shake, HColor.Ice, 520f, true);
				}
				if (Timer >= rise + shake) {
					Timer = 0;
					Counter++;
					NPC.velocity = new Vector2((player.Center.X - NPC.Center.X) / 40f, 17f);
					NPC.netUpdate = true;
					SoundEngine.PlaySound(SoundID.Item1 with { Pitch = -0.8f }, NPC.Center);
				}
			}
			else {
				bool hitBottom = NPC.Center.Y > player.Center.Y + 40 || Timer >= 45;
				if (hitBottom) {
					SoundEngine.PlaySound(SoundID.Item14, NPC.Center);
					int count = PhaseTwo ? 12 : 8;
					for (int i = 0; i < count; i++) {
						float ang = MathHelper.Lerp(-MathHelper.Pi + 0.3f, -0.3f, i / (float)(count - 1));
						Shoot(NPC.Center, ang.ToRotationVector2() * Main.rand.NextFloat(6f, 8.5f), ModContent.ProjectileType<SporeBullet>(), SporeDamage);
					}
					NPC.velocity *= 0.1f;
					Timer = 0;
					Counter++;
					if (Counter >= slams * 2) {
						Next();
					}
				}
			}
		}

		/// <summary>A ring of spore mines closes on the player with one gap; then a tighter ring with its gap on the far side.</summary>
		private void DoFairyRing(Player player) {
			HoverTo(player.Center + new Vector2(0, -320f), 6f, 0.05f);
			int delay = PhaseTwo ? 55 : 70;
			if ((Timer == 20 || Timer == 80) && IsServer) {
				bool inner = Timer == 80;
				int count = inner ? 9 : 14;
				float radius = inner ? 150f : 290f;
				if (!inner) {
					gapAngle = Main.rand.NextFloat(MathHelper.TwoPi);
					NPC.netUpdate = true;
				}
				float gap = inner ? gapAngle + MathHelper.Pi : gapAngle;
				for (int i = 0; i < count; i++) {
					float a = gap + MathHelper.TwoPi * (i + 1) / (count + 1); // leaves one empty slot at the gap
					BossKit.Zone(NPC, player.Center + a.ToRotationVector2() * radius, 52f, delay, SporeDamage, HColor.Ice);
				}
			}
			if (Timer == 20 || Timer == 80) {
				SoundEngine.PlaySound(SoundID.Item76, NPC.Center);
			}
			if (Timer >= 80 + delay + 40) {
				Next();
			}
		}

		/// <summary>Phase two: shockwaves crawl in from both sides along the ground while glowing spores fall where you stand.</summary>
		private void DoMyceliumSpread(Player player) {
			HoverTo(player.Center + new Vector2(0, -280f), 6f, 0.05f);
			if (Timer == 25 || Timer == 85) {
				SoundEngine.PlaySound(SoundID.Item70 with { Pitch = 0.4f }, player.Center);
				for (int side = -1; side <= 1; side += 2) {
					float x = player.Center.X + side * 520f;
					if (BossKit.Ground(x, player.Bottom.Y, out float g)) {
						BossKit.GroundWave(NPC, new Vector2(x, g - 20f), -side * 6f, SporeDamage, HColor.Ice);
					}
				}
			}
			if (Timer >= 20 && Timer <= 110 && Timer % 30 == 20) {
				for (int i = -2; i <= 2; i++) {
					BossKit.Falling(NPC, new Vector2(player.Center.X + i * 110f + player.velocity.X * 15f, player.Center.Y - 420f), 50, SporeDamage, HColor.Ice);
				}
			}
			if (Timer >= 190) {
				Next();
			}
		}

		/// <summary>Desperation (once, at 20%): the Sovereign plants itself and blooms, spinning two arms of spores for four seconds.</summary>
		private void DoSporeBloom(Player player) {
			HoverTo(player.Center + new Vector2(0, -240f), 3f, 0.04f);
			if (Timer > 30 && Timer < 270 && Timer % 6 == 0) {
				for (int arm = 0; arm < 3; arm++) {
					float a = Timer * 0.045f + arm * MathHelper.TwoPi / 3f;
					BossKit.Shoot(NPC, NPC.Center, a.ToRotationVector2() * 5f, ModContent.ProjectileType<SporeBullet>(), SporeDamage);
				}
			}
			if (Timer > 30 && Timer < 270 && Timer % 60 == 0) {
				SoundEngine.PlaySound(SoundID.Item34 with { Pitch = -0.6f }, NPC.Center);
				BossKit.Ring(NPC, NPC.Center, 5f, 420f, CloudDamage, HColor.Ice);
			}
			if (Timer >= 310) {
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
				Dust.NewDust(NPC.position, NPC.width, NPC.height, DustID.GlowingMushroom, hit.HitDirection * 2f, -1f);
			}
		}

		public override Color? GetAlpha(Color drawColor) => Color.Lerp(drawColor, Color.White, 0.35f);
	}

	/// <summary>Slow, lingering spore cloud. Drifts down and sways.</summary>
	public class SporeCloud : ModProjectile
	{
		private const int Life = 220;

		public override void SetStaticDefaults() {
			Main.projFrames[Type] = 3;
		}

		public override void SetDefaults() {
			Projectile.width = 34;
			Projectile.height = 34;
			Projectile.hostile = true;
			Projectile.penetrate = -1;
			Projectile.tileCollide = false;
			Projectile.timeLeft = Life;
			Projectile.alpha = 255;
		}

		public override void AI() {
			Projectile.ai[0]++;
			Projectile.velocity.X = (float)System.Math.Sin(Projectile.ai[0] * 0.04f + Projectile.whoAmI) * 0.6f;
			Projectile.velocity.Y = System.Math.Min(Projectile.velocity.Y + 0.01f, 1.1f);
			// Fade in, then fade out at the end.
			if (Projectile.ai[0] < 20) {
				Projectile.alpha = (int)MathHelper.Lerp(255, 60, Projectile.ai[0] / 20f);
			}
			else if (Projectile.timeLeft < 30) {
				Projectile.alpha = (int)MathHelper.Lerp(255, 60, Projectile.timeLeft / 30f);
			}
			Projectile.frame = (int)(Projectile.ai[0] / 8) % 3;
			Projectile.rotation += 0.01f;
			Lighting.AddLight(Projectile.Center, 0.05f, 0.15f, 0.35f);
		}

		public override bool CanHitPlayer(Player target) => Projectile.alpha < 140;

		public override Color? GetAlpha(Color lightColor) => Color.Lerp(lightColor, new Color(140, 190, 255), 0.6f) * Projectile.Opacity;
	}

	/// <summary>Small spore. ai[0] == 0: falls with gravity. ai[0] == 1: flies straight.</summary>
	public class SporeBullet : ModProjectile
	{
		public override void SetDefaults() {
			Projectile.width = 10;
			Projectile.height = 10;
			Projectile.hostile = true;
			Projectile.penetrate = 1;
			Projectile.timeLeft = 240;
			Projectile.tileCollide = true;
		}

		public override void AI() {
			if (Projectile.ai[0] == 0f) {
				Projectile.velocity.Y = System.Math.Min(Projectile.velocity.Y + 0.18f, 10f);
			}
			Projectile.rotation += 0.2f;
			Lighting.AddLight(Projectile.Center, 0.05f, 0.15f, 0.35f);
			if (Main.rand.NextBool(8)) {
				Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, DustID.GlowingMushroom, 0, 0, 100, default, 0.8f).noGravity = true;
			}
		}

		public override Color? GetAlpha(Color lightColor) => Color.White * Projectile.Opacity;
	}

	/// <summary>Bolt that homes on player ai[1] for a short while.</summary>
	public class MyceliumBolt : ModProjectile
	{
		public override void SetStaticDefaults() {
			ProjectileID.Sets.TrailCacheLength[Type] = 6;
			ProjectileID.Sets.TrailingMode[Type] = 0;
		}

		public override void SetDefaults() {
			Projectile.width = 14;
			Projectile.height = 14;
			Projectile.hostile = true;
			Projectile.penetrate = 1;
			Projectile.timeLeft = 200;
			Projectile.tileCollide = false;
		}

		public override void AI() {
			Projectile.ai[0]++;
			int t = (int)Projectile.ai[1];
			if (Projectile.ai[0] < 70 && t >= 0 && t < Main.maxPlayers && Main.player[t].active && !Main.player[t].dead) {
				Vector2 desired = (Main.player[t].Center - Projectile.Center).SafeNormalize(Vector2.Zero) * 6.5f;
				Projectile.velocity = Vector2.Lerp(Projectile.velocity, desired, 0.035f);
			}
			Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2;
			Lighting.AddLight(Projectile.Center, 0.1f, 0.2f, 0.45f);
		}

		public override bool PreDraw(ref Color lightColor) {
			DrawHelper.DrawTrailAndSelf(Projectile, new Color(170, 210, 255, 80), 0.5f, 0.1f);
			return false;
		}
	}

	/// <summary>Planted mushroom that pulses, then bursts into 8 spores.</summary>
	public class SporeMine : ModProjectile
	{
		public const int Fuse = 75;

		public override void SetDefaults() {
			Projectile.width = 26;
			Projectile.height = 26;
			Projectile.hostile = true;
			Projectile.penetrate = -1;
			Projectile.tileCollide = false;
			Projectile.timeLeft = Fuse;
		}

		public override bool CanHitPlayer(Player target) => false;

		public override void AI() {
			Projectile.velocity *= 0.9f;
			float t = 1f - Projectile.timeLeft / (float)Fuse;
			Projectile.scale = 1f + (float)System.Math.Sin(t * t * 40f) * 0.12f * t;
			Lighting.AddLight(Projectile.Center, 0.1f * t, 0.25f * t, 0.6f * t);
		}

		public override void OnKill(int timeLeft) {
			SoundEngine.PlaySound(SoundID.Item14 with { Volume = 0.5f, Pitch = 0.3f }, Projectile.Center);
			for (int i = 0; i < 15; i++) {
				Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, DustID.GlowingMushroom, 0, 0, 0, default, 1.3f).velocity *= 2f;
			}
			if (Main.netMode == NetmodeID.MultiplayerClient) {
				return;
			}
			for (int i = 0; i < 8; i++) {
				Vector2 vel = (MathHelper.TwoPi * i / 8f).ToRotationVector2() * 4.5f;
				Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center, vel, ModContent.ProjectileType<SporeBullet>(), Projectile.damage, 0f, Main.myPlayer, 1f);
			}
		}

		public override Color? GetAlpha(Color lightColor) => Color.Lerp(lightColor, Color.White, 0.5f);
	}
}
