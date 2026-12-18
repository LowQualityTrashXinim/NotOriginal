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

namespace NotOriginal.Content.NPCs.Cantor
{
	/// <summary>Cantor of the Deep: early Hardmode siren fought at the Ocean. See docs/DESIGN.md.</summary>
	[AutoloadBossHead]
	public class CantorOfTheDeep : BossBase
	{
		private enum Attack { SonicRings, TidalLances, SirenDash, Whirlpool, EchoChorus, TidalSurge, Requiem }

		private const int RingDamage = 44;
		private const int LanceDamage = 50;
		private const int BubbleDamage = 40;

		private Attack Current => (Attack)(int)StateRaw;
		private bool PhaseTwo => Phase >= 1;
		private bool Desperate => Phase >= 2;

		/// <summary>The dash direction, locked when its warning line appears (the server picks it; synced).</summary>
		private float dashAngle;

		public override void SendExtraAI(BinaryWriter writer) => writer.Write(dashAngle);

		public override void ReceiveExtraAI(BinaryReader reader) => dashAngle = reader.ReadSingle();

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
			NPC.height = 110;
			NPC.damage = 55;
			NPC.defense = 22;
			NPC.lifeMax = 24000;
			NPC.HitSound = SoundID.NPCHit25;
			NPC.DeathSound = SoundID.NPCDeath28;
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
				BestiaryDatabaseNPCsPopulator.CommonTags.SpawnConditions.Biomes.Ocean,
				new FlavorTextBestiaryInfoElement("Mods.NotOriginal.Bestiary.CantorOfTheDeep"),
			});
		}

		public override void ModifyNPCLoot(NPCLoot npcLoot) {
			npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<CantorTrophyItem>(), 10));
			npcLoot.Add(ItemDropRule.BossBag(ModContent.ItemType<CantorBag>()));
			LeadingConditionRule notExpert = new LeadingConditionRule(new Conditions.NotExpert());
			notExpert.OnSuccess(ItemDropRule.Common(ModContent.ItemType<SirenScale>(), 1, 20, 28));
			notExpert.OnSuccess(ItemDropRule.OneFromOptions(1, ModContent.ItemType<Tidebreaker>(), ModContent.ItemType<SirensCall>(),
				ModContent.ItemType<TidalHymn>(), ModContent.ItemType<CoralSpireStaff>()));
			npcLoot.Add(notExpert);
		}

		public override void BossLoot(ref int potionType) {
			potionType = ItemID.GreaterHealingPotion;
		}

		public override void OnKill() {
			NPC.SetEventFlagCleared(ref DownedBossSystem.downedCantor, -1);
		}

		/// <summary>The server picks the next attack at random (never the same one twice in a row).</summary>
		private void Next() {
			if (!IsServer) {
				return;
			}
			int[] pool = PhaseTwo
				? new[] { (int)Attack.SonicRings, (int)Attack.TidalLances, (int)Attack.SirenDash, (int)Attack.Whirlpool, (int)Attack.EchoChorus, (int)Attack.TidalSurge }
				: new[] { (int)Attack.SonicRings, (int)Attack.TidalLances, (int)Attack.SirenDash, (int)Attack.EchoChorus };
			SetState(BossKit.Pick((int)Current, pool));
		}

		public override void AI() {
			if (!UpdateTarget(out Player player, 6000f)) {
				return;
			}
			if (Phase == 0 && NPC.life < NPC.lifeMax / 2 && IsServer) {
				Phase = 1;
				NPC.netUpdate = true;
			}
			if (PhaseTwo && NPC.localAI[0] == 0f) {
				NPC.localAI[0] = 1f;
				SoundEngine.PlaySound(SoundID.Item119, NPC.Center);
			}

			if (!Desperate && NPC.life < NPC.lifeMax / 5 && IsServer) {
				Phase = 2;
				SetState((int)Attack.Requiem);
			}
			if (Desperate && NPC.localAI[1] == 0f) {
				NPC.localAI[1] = 1f;
				SoundEngine.PlaySound(SoundID.Item119 with { Pitch = -0.4f }, NPC.Center);
			}

			Timer++;
			switch (Current) {
				case Attack.EchoChorus:
					DoEchoChorus(player);
					break;
				case Attack.TidalSurge:
					DoTidalSurge(player);
					break;
				case Attack.Requiem:
					DoRequiem(player);
					break;
				case Attack.SonicRings:
					HoverTo(player.Center + new Vector2(player.Center.X < NPC.Center.X ? 340 : -340, -160), 8f, 0.05f);
					int interval = 55;
					if (Timer % interval == 0 && Counter < (PhaseTwo ? 4 : 3)) {
						SoundEngine.PlaySound(SoundID.Item103 with { Pitch = 0.3f }, NPC.Center);
						Shoot(NPC.Center, Vector2.Zero, ModContent.ProjectileType<SonicRing>(), RingDamage);
						Counter++;
					}
					// Phase two: each ring is followed by a second one, leaving a gap to slip through.
					if (PhaseTwo && Timer % interval == 18 && Counter >= 1 && Counter <= 4) {
						Shoot(NPC.Center, Vector2.Zero, ModContent.ProjectileType<SonicRing>(), RingDamage);
					}
					if (Timer >= interval * (PhaseTwo ? 4 : 3) + 60) {
						Next();
					}
					break;

				case Attack.TidalLances:
					HoverTo(player.Center + new Vector2(0, -330), 8f, 0.05f);
					if (Timer == 20 || (PhaseTwo && Timer == 70)) {
						SoundEngine.PlaySound(SoundID.Item85, player.Center);
						int lances = PhaseTwo ? 7 : 5;
						float spacing = 150f;
						float shift = Timer == 70 ? spacing / 2f : 0f;
						for (int i = 0; i < lances; i++) {
							float x = player.Center.X + (i - (lances - 1) / 2f) * spacing + shift;
							Shoot(new Vector2(x, player.Center.Y + 700f), Vector2.Zero, ModContent.ProjectileType<WaterLance>(), LanceDamage);
						}
					}
					if (Timer >= (PhaseTwo ? 70 : 20) + WaterLance.Warning + 60) {
						Next();
					}
					break;

				case Attack.SirenDash:
					DoDash(player);
					break;

				case Attack.Whirlpool:
					NPC.velocity *= 0.92f;
					// Pull the local player in. Each client does this for its own player.
					if (Main.netMode != NetmodeID.Server && Timer > 20 && Timer < 220) {
						Player local = Main.LocalPlayer;
						float dist = Vector2.Distance(local.Center, NPC.Center);
						if (!local.dead && dist < 1100f && dist > 60f) {
							local.velocity += (NPC.Center - local.Center).SafeNormalize(Vector2.Zero) * 0.28f;
						}
					}
					if (Timer > 20 && Timer < 220 && Timer % 8 == 0) {
						float ang = Timer * 0.12f;
						for (int i = 0; i < 2; i++) {
							Vector2 vel = (ang + MathHelper.Pi * i).ToRotationVector2() * 4.5f;
							Shoot(NPC.Center, vel, ModContent.ProjectileType<HostileBubble>(), BubbleDamage, 1f);
						}
					}
					if (Main.netMode != NetmodeID.Server && Main.rand.NextBool(2)) {
						Vector2 pos = NPC.Center + Main.rand.NextVector2CircularEdge(260, 260);
						Dust d = Dust.NewDustPerfect(pos, DustID.Water, (NPC.Center - pos).RotatedBy(1.2f) * 0.04f, 100, default, 1.3f);
						d.noGravity = true;
					}
					if (Timer >= 260) {
						Next();
					}
					break;
			}
			if (Current != Attack.SirenDash && Current != Attack.Requiem) {
				NPC.rotation = NPC.rotation.AngleLerp(NPC.velocity.X * 0.02f, 0.1f);
			}
			Lighting.AddLight(NPC.Center, 0.2f, 0.5f, 0.6f);
		}

		/// <summary>Counter: even = aim, odd = dash. Bubbles are left behind while dashing.</summary>
		private void DoDash(Player player) {
			int dashes = PhaseTwo ? 3 : 2;
			if (Counter % 2 == 0) {
				HoverTo(player.Center + new Vector2(player.Center.X < NPC.Center.X ? 380 : -380, -60), 14f, 0.1f);
				NPC.rotation = (player.Center - NPC.Center).ToRotation() - MathHelper.PiOver2;
				int aim = PhaseTwo ? 28 : 36;
				if (Timer == aim - 18 && IsServer) {
					dashAngle = (player.Center - NPC.Center).ToRotation();
					NPC.netUpdate = true;
					BossKit.Telegraph(NPC, NPC.Center, dashAngle, 18, HColor.Wisp, 900f, true);
				}
				if (Timer >= aim) {
					Timer = 0;
					Counter++;
					NPC.velocity = dashAngle.ToRotationVector2() * 22f;
					NPC.netUpdate = true;
					SoundEngine.PlaySound(SoundID.Item92, NPC.Center);
				}
			}
			else {
				NPC.rotation = NPC.velocity.ToRotation() - MathHelper.PiOver2;
				if (Timer % 4 == 0) {
					Shoot(NPC.Center, Main.rand.NextVector2Circular(1.5f, 1.5f), ModContent.ProjectileType<HostileBubble>(), BubbleDamage);
				}
				if (Timer > 22) {
					NPC.velocity *= 0.9f;
				}
				if (Timer >= 34) {
					Timer = 0;
					Counter++;
					if (Counter >= dashes * 2) {
						Next();
					}
				}
			}
		}

		/// <summary>Sonic rings swell from three points around the player; their gaps overlap only in a few safe pockets.</summary>
		private void DoEchoChorus(Player player) {
			HoverTo(player.Center + new Vector2(player.Center.X < NPC.Center.X ? 360 : -360, -180), 8f, 0.05f);
			int volleys = PhaseTwo ? 3 : 2;
			for (int v = 0; v < volleys; v++) {
				if (Timer == 20 + v * 55) {
					SoundEngine.PlaySound(SoundID.Item103 with { Pitch = -0.2f }, player.Center);
					float turn = Main.rand.NextFloat(MathHelper.TwoPi);
					for (int i = 0; i < 3; i++) {
						Vector2 from = player.Center + (turn + i * MathHelper.TwoPi / 3f).ToRotationVector2() * 320f;
						BossKit.Ring(NPC, from, 5.5f, 520f, RingDamage, HColor.Wisp);
					}
				}
			}
			if (Timer >= 20 + (volleys - 1) * 55 + 120) {
				Next();
			}
		}

		/// <summary>Phase two: horizontal walls of water strike above, through and below the player in turn, then again offset.</summary>
		private void DoTidalSurge(Player player) {
			HoverTo(player.Center + new Vector2(0, -360), 8f, 0.05f);
			for (int k = 0; k < 6; k++) {
				if (Timer == 20 + k * 18) {
					float row = (k % 3 - 1) * 140f + (k >= 3 ? 70f : 0f);
					SoundEngine.PlaySound(SoundID.Item85 with { Volume = 0.6f }, player.Center);
					BossKit.LineThrough(NPC, new Vector2(player.Center.X, player.Center.Y + row), 0f, LanceDamage, HColor.Wisp);
				}
			}
			if (Timer >= 20 + 5 * 18 + HBeam.Warning + HBeam.Active + 30) {
				Next();
			}
		}

		/// <summary>Desperation (once, at 20%): five siren dashes, each warned, with a sonic ring after every one.</summary>
		private void DoRequiem(Player player) {
			const int Aim = 26;
			if (Counter % 2 == 0) {
				HoverTo(player.Center + new Vector2(player.Center.X < NPC.Center.X ? 360 : -360, -80), 15f, 0.12f);
				NPC.rotation = (player.Center - NPC.Center).ToRotation() - MathHelper.PiOver2;
				if (Timer == Aim - 16 && IsServer) {
					dashAngle = (player.Center + player.velocity * 10f - NPC.Center).ToRotation();
					NPC.netUpdate = true;
					BossKit.Telegraph(NPC, NPC.Center, dashAngle, 16, HColor.Wisp, 900f, true);
				}
				if (Timer >= Aim) {
					Timer = 0;
					Counter++;
					NPC.velocity = dashAngle.ToRotationVector2() * 24f;
					SoundEngine.PlaySound(SoundID.Item92, NPC.Center);
				}
				return;
			}
			NPC.rotation = NPC.velocity.ToRotation() - MathHelper.PiOver2;
			if (Timer % 4 == 0) {
				Shoot(NPC.Center, Main.rand.NextVector2Circular(1.5f, 1.5f), ModContent.ProjectileType<HostileBubble>(), BubbleDamage);
			}
			if (Timer > 20) {
				NPC.velocity *= 0.88f;
			}
			if (Timer >= 30) {
				Shoot(NPC.Center, Vector2.Zero, ModContent.ProjectileType<SonicRing>(), RingDamage);
				Timer = 0;
				Counter++;
				if (Counter >= 10) {
					Next();
				}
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
			int count = NPC.life <= 0 ? 60 : 4;
			for (int i = 0; i < count; i++) {
				Dust.NewDust(NPC.position, NPC.width, NPC.height, DustID.Water, hit.HitDirection * 2f, -1f, 0, default, 1.3f);
			}
		}

		public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor) {
			if (Current == Attack.SirenDash && Counter % 2 == 1) {
				Texture2D tex = TextureAssets.Npc[Type].Value;
				for (int k = 0; k < NPC.oldPos.Length; k++) {
					Vector2 pos = NPC.oldPos[k] + NPC.Size / 2f - screenPos;
					Color c = new Color(120, 220, 255, 0) * (0.4f * (NPC.oldPos.Length - k) / NPC.oldPos.Length);
					spriteBatch.Draw(tex, pos, NPC.frame, c, NPC.rotation, NPC.frame.Size() / 2f, NPC.scale, SpriteEffects.None, 0f);
				}
			}
			return true;
		}

		public override Color? GetAlpha(Color drawColor) => Color.Lerp(drawColor, Color.White, 0.3f);
	}

	/// <summary>Water lance: a column of rising bubbles warns for <see cref="Warning"/> ticks, then it shoots straight up.</summary>
	public class WaterLance : ModProjectile
	{
		public const int Warning = 50;

		public override void SetStaticDefaults() {
			ProjectileID.Sets.TrailCacheLength[Type] = 6;
			ProjectileID.Sets.TrailingMode[Type] = 0;
		}

		public override void SetDefaults() {
			Projectile.width = 18;
			Projectile.height = 18;
			Projectile.hostile = true;
			Projectile.penetrate = -1;
			Projectile.tileCollide = false;
			Projectile.timeLeft = Warning + 90;
		}

		public override void AI() {
			Projectile.ai[0]++;
			if (Projectile.ai[0] < Warning) {
				Projectile.velocity = Vector2.Zero;
				if (Main.netMode != NetmodeID.Server && Main.rand.NextBool(2)) {
					Vector2 pos = Projectile.Center + new Vector2(Main.rand.NextFloat(-6, 6), -Main.rand.NextFloat(0, 900));
					Dust d = Dust.NewDustPerfect(pos, DustID.BubbleBurst_Blue, new Vector2(0, -2f), 100, default, 1.1f);
					d.noGravity = true;
				}
			}
			else if (Projectile.ai[0] == Warning) {
				Projectile.velocity = new Vector2(0, -24f);
				Terraria.Audio.SoundEngine.PlaySound(SoundID.Item21 with { Volume = 0.5f }, Projectile.Center);
			}
			Projectile.rotation = 0f;
		}

		public override bool CanHitPlayer(Player target) => Projectile.ai[0] >= Warning;

		public override bool PreDraw(ref Color lightColor) {
			if (Projectile.ai[0] < Warning) {
				return false;
			}
			DrawHelper.DrawTrailAndSelf(Projectile, new Color(150, 220, 255, 120), 0.5f, 0.05f);
			return false;
		}
	}

	/// <summary>Bubble. ai[0] == 0: lingers and slowly rises. ai[0] == 1: flies with its velocity.</summary>
	public class HostileBubble : ModProjectile
	{
		public override void SetDefaults() {
			Projectile.width = 20;
			Projectile.height = 20;
			Projectile.hostile = true;
			Projectile.penetrate = 1;
			Projectile.tileCollide = false;
			Projectile.timeLeft = 200;
			Projectile.alpha = 60;
		}

		public override void AI() {
			if (Projectile.ai[0] == 0f) {
				Projectile.velocity *= 0.95f;
				Projectile.velocity.Y -= 0.03f;
			}
			Projectile.scale = 0.9f + (float)System.Math.Sin(Projectile.timeLeft * 0.2f) * 0.06f;
			if (Projectile.timeLeft < 20) {
				Projectile.alpha += 10;
			}
		}

		public override void OnKill(int timeLeft) {
			for (int i = 0; i < 5; i++) {
				Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, DustID.BubbleBurst_Blue);
			}
		}

		public override Color? GetAlpha(Color lightColor) => Color.Lerp(lightColor, Color.White, 0.6f) * Projectile.Opacity;
	}
}
