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

namespace NotOriginal.Content.NPCs.Herald
{
	/// <summary>Starfall Herald: a winged star-messenger fought at Space height after Golem. See docs/DESIGN.md.</summary>
	[AutoloadBossHead]
	public class StarfallHerald : BossBase
	{
		private enum Attack { Constellation, StarLances, MeteorShower, Starfall, Supernova, LastLight }

		private const int LinkDamage = 95;
		private const int StarDamage = 85;
		private const int MeteorDamage = 100;
		private static readonly Color TextColor = new Color(255, 230, 150);

		private Attack Current => (Attack)(int)StateRaw;
		private bool PhaseTwo => Phase >= 1;
		private bool Desperate => Phase >= 2;

		/// <summary>Star Lance dash direction and Starfall's centre (the server picks them; synced).</summary>
		private float dashAngle;
		private Vector2 fallOrigin;

		public override void SendExtraAI(BinaryWriter writer) {
			writer.Write(dashAngle);
			writer.WriteVector2(fallOrigin);
		}

		public override void ReceiveExtraAI(BinaryReader reader) {
			dashAngle = reader.ReadSingle();
			fallOrigin = reader.ReadVector2();
		}

		public override void SetStaticDefaults() {
			Main.npcFrameCount[Type] = 6;
			NPCID.Sets.MPAllowedEnemies[Type] = true;
			NPCID.Sets.BossBestiaryPriority.Add(Type);
			NPCID.Sets.TrailCacheLength[Type] = 8;
			NPCID.Sets.TrailingMode[Type] = 0;
			NPCID.Sets.SpecificDebuffImmunity[Type][BuffID.Confused] = true;
		}

		public override void SetDefaults() {
			NPC.width = 90;
			NPC.height = 110;
			NPC.damage = 100;
			NPC.defense = 45;
			NPC.lifeMax = 70000;
			NPC.HitSound = SoundID.NPCHit5;
			NPC.DeathSound = SoundID.NPCDeath6;
			NPC.knockBackResist = 0f;
			NPC.noGravity = true;
			NPC.noTileCollide = true;
			NPC.value = Item.buyPrice(gold: 25);
			NPC.boss = true;
			NPC.npcSlots = 14f;
			NPC.aiStyle = -1;
			if (!Main.dedServ) {
				Music = MusicID.Boss1;
			}
		}

		public override void SetBestiary(BestiaryDatabase database, BestiaryEntry bestiaryEntry) {
			bestiaryEntry.Info.AddRange(new List<IBestiaryInfoElement> {
				BestiaryDatabaseNPCsPopulator.CommonTags.SpawnConditions.Biomes.Sky,
				new FlavorTextBestiaryInfoElement("Mods.NotOriginal.Bestiary.StarfallHerald"),
			});
		}

		public override void ModifyNPCLoot(NPCLoot npcLoot) {
			npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<HeraldTrophyItem>(), 10));
			npcLoot.Add(ItemDropRule.BossBag(ModContent.ItemType<HeraldBag>()));
			LeadingConditionRule notExpert = new LeadingConditionRule(new Conditions.NotExpert());
			notExpert.OnSuccess(ItemDropRule.Common(ModContent.ItemType<StarlitPlume>(), 1, 20, 28));
			notExpert.OnSuccess(ItemDropRule.OneFromOptions(1, ModContent.ItemType<Starsplitter>(), ModContent.ItemType<AstrolabeRifle>(),
				ModContent.ItemType<OrreryStaff>(), ModContent.ItemType<StarlaceWhip>()));
			npcLoot.Add(notExpert);
		}

		public override void BossLoot(ref int potionType) {
			potionType = ItemID.GreaterHealingPotion;
		}

		public override void OnKill() {
			BossText.Say("Mods.NotOriginal.NPCs.StarfallHerald.Dialogue.Death", TextColor);
			NPC.SetEventFlagCleared(ref DownedBossSystem.downedHerald, -1);
		}

		/// <summary>Phase two: every attack ends in a ring of stars.</summary>
		/// <summary>When Next() last ran here; clients call it every tick until the server's new state arrives, so the sound plays once.</summary>
		private uint lastNextTick;

		private void Next() {
			bool fresh = Main.GameUpdateCount - lastNextTick > 20;
			lastNextTick = Main.GameUpdateCount;
			if (PhaseTwo && fresh) {
				SoundEngine.PlaySound(SoundID.Item29, NPC.Center);
				for (int i = 0; i < 16; i++) {
					Shoot(NPC.Center, (MathHelper.TwoPi * i / 16f).ToRotationVector2() * 5f, ModContent.ProjectileType<HeraldStar>(), StarDamage, 1f);
				}
			}
			if (!IsServer) {
				return; // the server picks the next attack (at random, never the same twice in a row) and syncs it
			}
			int[] pool = PhaseTwo
				? new[] { (int)Attack.Constellation, (int)Attack.StarLances, (int)Attack.MeteorShower, (int)Attack.Starfall, (int)Attack.Supernova }
				: new[] { (int)Attack.Constellation, (int)Attack.StarLances, (int)Attack.MeteorShower, (int)Attack.Starfall };
			SetState(BossKit.Pick((int)Current, pool));
		}

		public override void AI() {
			if (!UpdateTarget(out Player player)) {
				return;
			}
			if (NPC.localAI[0] == 0f) {
				NPC.localAI[0] = 1f;
				BossText.Say("Mods.NotOriginal.NPCs.StarfallHerald.Dialogue.Spawn", TextColor);
			}
			if (Phase == 0 && NPC.life < NPC.lifeMax / 2 && IsServer) {
				Phase = 1;
				NPC.netUpdate = true;
			}
			if (PhaseTwo && NPC.localAI[1] == 0f) {
				NPC.localAI[1] = 1f;
				SoundEngine.PlaySound(SoundID.Item119, NPC.Center);
				BossText.Say("Mods.NotOriginal.NPCs.StarfallHerald.Dialogue.Phase2", TextColor);
			}

			if (!Desperate && NPC.life < NPC.lifeMax / 5 && IsServer) {
				Phase = 2;
				SetState((int)Attack.LastLight);
			}
			if (Desperate && NPC.localAI[2] == 0f) {
				NPC.localAI[2] = 1f;
				SoundEngine.PlaySound(SoundID.Item119 with { Pitch = -0.4f }, NPC.Center);
				BossText.Say("Mods.NotOriginal.NPCs.StarfallHerald.Dialogue.Desperate", TextColor);
			}

			Timer++;
			switch (Current) {
				case Attack.Starfall:
					DoStarfall(player);
					break;
				case Attack.Supernova:
					DoSupernova(player);
					break;
				case Attack.LastLight:
					DoLastLight(player);
					break;
				case Attack.Constellation:
					HoverTo(player.Center + new Vector2(0, -380), 8f, 0.05f);
					if (Timer == 15 && IsServer) {
						int nodes = PhaseTwo ? 8 : 6;
						List<Vector2> points = new List<Vector2>();
						float offset = Main.rand.NextFloat(MathHelper.TwoPi);
						for (int i = 0; i < nodes; i++) {
							float ang = offset + MathHelper.TwoPi * i / nodes + Main.rand.NextFloat(-0.25f, 0.25f);
							points.Add(player.Center + ang.ToRotationVector2() * Main.rand.NextFloat(240f, 380f));
						}
						// Link each node to the one after the next, making a star shape that crosses the player's area.
						for (int i = 0; i < nodes; i++) {
							Vector2 a = points[i];
							Vector2 b = points[(i + 2) % nodes];
							Shoot(a, Vector2.Zero, ModContent.ProjectileType<StarLink>(), LinkDamage, b.X, b.Y);
						}
					}
					if (Timer >= 15 + StarLink.Warning + 60) {
						Next();
					}
					break;

				case Attack.StarLances:
					DoLances(player);
					break;

				case Attack.MeteorShower:
					HoverTo(player.Center + new Vector2(player.Center.X < NPC.Center.X ? 320 : -320, -300), 8f, 0.05f);
					if (Timer > 15 && Timer < 175 && Timer % (PhaseTwo ? 5 : 8) == 0) {
						Vector2 start = new Vector2(player.Center.X + Main.rand.NextFloat(-500f, 800f), player.Center.Y - 760f);
						Vector2 vel = new Vector2(-6f, 14f).SafeNormalize(Vector2.UnitY) * 17f;
						Shoot(start, vel, ModContent.ProjectileType<HeraldMeteor>(), MeteorDamage);
					}
					if (Timer >= 175 + HeraldMeteor.Warning + 40) {
						Next();
					}
					break;
			}
			if (Current != Attack.StarLances) {
				NPC.rotation = NPC.rotation.AngleLerp(NPC.velocity.X * 0.02f, 0.1f);
			}
			Lighting.AddLight(NPC.Center, 0.8f, 0.7f, 0.4f);
		}

		/// <summary>Counter: even = aim, odd = dash leaving lingering stars. Three dashes.</summary>
		private void DoLances(Player player) {
			if (Counter % 2 == 0) {
				HoverTo(player.Center + new Vector2(player.Center.X < NPC.Center.X ? 420 : -420, -100), 18f, 0.12f);
				NPC.rotation = (player.Center - NPC.Center).ToRotation() - MathHelper.PiOver2;
				int aim = PhaseTwo ? 26 : 34;
				if (Timer == aim - 18 && IsServer) {
					dashAngle = (player.Center - NPC.Center).ToRotation();
					NPC.netUpdate = true;
					BossKit.Telegraph(NPC, NPC.Center, dashAngle, 18, HColor.Star, 1000f, true);
				}
				if (Timer >= aim) {
					Timer = 0;
					Counter++;
					NPC.velocity = dashAngle.ToRotationVector2() * 27f;
					NPC.netUpdate = true;
					SoundEngine.PlaySound(SoundID.Item9, NPC.Center);
				}
			}
			else {
				NPC.rotation = NPC.velocity.ToRotation() - MathHelper.PiOver2;
				if (Timer % 5 == 0) {
					Shoot(NPC.Center, Main.rand.NextVector2Circular(2f, 2f), ModContent.ProjectileType<HeraldStar>(), StarDamage);
				}
				if (Timer > 24) {
					NPC.velocity *= 0.88f;
				}
				if (Timer >= 36) {
					Timer = 0;
					Counter++;
					if (Counter >= 6) {
						Next();
					}
				}
			}
		}

		/// <summary>Columns of starlight fall from the sky across the player's area, from the outside in, the last one on the player.</summary>
		private void DoStarfall(Player player) {
			HoverTo(player.Center + new Vector2(0, -400), 8f, 0.05f);
			if (Timer == 1 && IsServer) {
				fallOrigin = player.Center;
				NPC.netUpdate = true;
			}
			int pairs = PhaseTwo ? 4 : 3;
			for (int k = 0; k <= pairs; k++) {
				if (Timer == 15 + k * 14) {
					float d = (pairs - k) * 170f;
					SoundEngine.PlaySound(SoundID.Item9 with { Volume = 0.5f, Pitch = 0.1f * k }, fallOrigin);
					BossKit.LineThrough(NPC, fallOrigin + new Vector2(-d, 0), MathHelper.PiOver2, LinkDamage, HColor.Star);
					if (d > 0f) {
						BossKit.LineThrough(NPC, fallOrigin + new Vector2(d, 0), MathHelper.PiOver2, LinkDamage, HColor.Star);
					}
				}
			}
			if (Timer >= 15 + pairs * 14 + HBeam.Warning + HBeam.Active + 30) {
				Next();
			}
		}

		/// <summary>Phase two: the Herald gathers light above the player, then lets it go as three shock rings and a burst of stars.</summary>
		private void DoSupernova(Player player) {
			HoverTo(player.Center + new Vector2(0, -260), 7f, 0.06f);
			if (Timer < 60 && Main.netMode != NetmodeID.Server) {
				Vector2 from = NPC.Center + Main.rand.NextVector2CircularEdge(140f, 140f) * (1f - Timer / 60f);
				Dust.NewDustPerfect(from, DustID.YellowStarDust, (NPC.Center - from) * 0.06f, 100, default, 1.3f).noGravity = true;
			}
			if (Timer == 60 || Timer == 80 || Timer == 100) {
				SoundEngine.PlaySound(SoundID.Item122 with { Pitch = -0.3f + (Timer - 60) / 100f }, NPC.Center);
				BossKit.Ring(NPC, NPC.Center, 7f, 900f, StarDamage, HColor.Star);
			}
			if (Timer == 60) {
				for (int i = 0; i < 20; i++) {
					Shoot(NPC.Center, (MathHelper.TwoPi * i / 20f).ToRotationVector2() * 6f, ModContent.ProjectileType<HeraldStar>(), StarDamage, 1f);
				}
			}
			if (Timer >= 200) {
				Next();
			}
		}

		/// <summary>Desperation (once, at 20%): the last light. Meteors rain the whole time while constellations form round the player three times.</summary>
		private void DoLastLight(Player player) {
			HoverTo(player.Center + new Vector2(player.Center.X < NPC.Center.X ? 340 : -340, -320), 8f, 0.05f);
			if (Timer > 20 && Timer < 320 && Timer % 7 == 0) {
				Vector2 start = new Vector2(player.Center.X + Main.rand.NextFloat(-500f, 800f), player.Center.Y - 760f);
				Shoot(start, new Vector2(-6f, 14f).SafeNormalize(Vector2.UnitY) * 17f, ModContent.ProjectileType<HeraldMeteor>(), MeteorDamage);
			}
			if ((Timer == 40 || Timer == 140 || Timer == 240) && IsServer) {
				const int nodes = 6;
				float offset = Main.rand.NextFloat(MathHelper.TwoPi);
				List<Vector2> points = new List<Vector2>();
				for (int i = 0; i < nodes; i++) {
					points.Add(player.Center + (offset + MathHelper.TwoPi * i / nodes).ToRotationVector2() * Main.rand.NextFloat(240f, 360f));
				}
				for (int i = 0; i < nodes; i++) {
					Vector2 b = points[(i + 2) % nodes];
					Shoot(points[i], Vector2.Zero, ModContent.ProjectileType<StarLink>(), LinkDamage, b.X, b.Y);
				}
			}
			if (Timer >= 360) {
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
				Dust.NewDust(NPC.position, NPC.width, NPC.height, DustID.YellowStarDust, hit.HitDirection * 2f, -1f, 0, default, 1.3f);
			}
		}

		public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor) {
			if (Current == Attack.StarLances && Counter % 2 == 1) {
				Texture2D tex = TextureAssets.Npc[Type].Value;
				for (int k = 0; k < NPC.oldPos.Length; k++) {
					Vector2 pos = NPC.oldPos[k] + NPC.Size / 2f - screenPos;
					Color c = new Color(255, 220, 120, 0) * (0.45f * (NPC.oldPos.Length - k) / NPC.oldPos.Length);
					spriteBatch.Draw(tex, pos, NPC.frame, c, NPC.rotation, NPC.frame.Size() / 2f, NPC.scale, SpriteEffects.None, 0f);
				}
			}
			return true;
		}

		public override Color? GetAlpha(Color drawColor) => Color.Lerp(drawColor, Color.White, 0.6f);
	}

	/// <summary>Herald star. ai[0] == 0: slows down and lingers. ai[0] == 1: flies straight.</summary>
	public class HeraldStar : ModProjectile
	{
		public override void SetDefaults() {
			Projectile.width = 16;
			Projectile.height = 16;
			Projectile.hostile = true;
			Projectile.penetrate = 1;
			Projectile.tileCollide = false;
			Projectile.timeLeft = 150;
		}

		public override void AI() {
			if (Projectile.ai[0] == 0f) {
				Projectile.velocity *= 0.94f;
			}
			Projectile.rotation += 0.12f;
			if (Projectile.timeLeft < 20) {
				Projectile.Opacity = Projectile.timeLeft / 20f;
			}
			Lighting.AddLight(Projectile.Center, 0.5f, 0.45f, 0.2f);
		}

		public override Color? GetAlpha(Color lightColor) => Color.White * Projectile.Opacity;
	}

	/// <summary>Meteor: shows a warning streak along its path for <see cref="Warning"/> ticks, then falls fast.</summary>
	public class HeraldMeteor : ModProjectile
	{
		public const int Warning = 30;

		public override void SetStaticDefaults() {
			ProjectileID.Sets.TrailCacheLength[Type] = 8;
			ProjectileID.Sets.TrailingMode[Type] = 0;
		}

		public override void SetDefaults() {
			Projectile.width = 22;
			Projectile.height = 22;
			Projectile.hostile = true;
			Projectile.penetrate = 1;
			Projectile.tileCollide = false;
			Projectile.timeLeft = Warning + 120;
		}

		public override bool ShouldUpdatePosition() => Projectile.ai[0] >= Warning;

		public override void AI() {
			Projectile.ai[0]++;
			Projectile.rotation += 0.15f;
			if (Projectile.ai[0] < Warning && Main.netMode != NetmodeID.Server && Main.rand.NextBool(2)) {
				Vector2 along = Projectile.Center + Projectile.velocity.SafeNormalize(Vector2.UnitY) * Main.rand.NextFloat(0, 900);
				Dust.NewDustPerfect(along, DustID.YellowTorch, Vector2.Zero, 150, default, 0.8f).noGravity = true;
			}
			Lighting.AddLight(Projectile.Center, 0.6f, 0.4f, 0.15f);
		}

		public override bool CanHitPlayer(Player target) => Projectile.ai[0] >= Warning;

		public override bool PreDraw(ref Color lightColor) {
			if (Projectile.ai[0] < Warning) {
				return false;
			}
			DrawHelper.DrawTrailAndSelf(Projectile, Color.White, 0.5f, 0.05f);
			return false;
		}
	}
}
