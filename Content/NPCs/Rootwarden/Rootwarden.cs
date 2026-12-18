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
using NotOriginal.Common.Utilities;
using NotOriginal.Content.Items.Consumables;
using NotOriginal.Content.Items.Materials;
using NotOriginal.Content.Items.Placeable;
using NotOriginal.Content.Items.Weapons.Melee;
using NotOriginal.Content.Items.Weapons.Ranged;
using NotOriginal.Content.Items.Weapons.Summon;
using NotOriginal.Content.Projectiles;

namespace NotOriginal.Content.NPCs.Rootwarden
{
	/// <summary>
	/// The Rootwarden: the first boss of the mod, meant to be fought before King Slime.
	/// A floating wooden mask that guards the forest during the day.
	/// See docs/DESIGN.md for the attack list.
	/// </summary>
	[AutoloadBossHead]
	public class Rootwarden : ModNPC
	{
		private enum Attack
		{
			SeedVolley,
			BarkCharge,
			RootEruption,
			LeafStorm,
			ThornLattice,
			CanopySlam,
			Overgrowth,
		}

		// Normal-mode damage of each projectile. Hostile projectile damage gets scaled by difficulty, so we halve it when spawning.
		private const int SeedDamage = 12;
		private const int SpikeDamage = 18;
		private const int LeafDamage = 10;
		private const int BeamDamage = 16;
		private const int WaveDamage = 16;

		private Attack CurrentAttack {
			get => (Attack)(int)NPC.ai[0];
			set => NPC.ai[0] = (int)value;
		}
		private ref float Timer => ref NPC.ai[1];
		private ref float Counter => ref NPC.ai[2];
		/// <summary>ai[3]: 0 = phase one, 1 = phase two (below 50%), 2 = desperate (below 20%, after the one-time Overgrowth).</summary>
		private bool PhaseTwo {
			get => NPC.ai[3] >= 1f;
			set => NPC.ai[3] = value ? Math.Max(1f, NPC.ai[3]) : 0f;
		}
		private bool Desperate => NPC.ai[3] >= 2f;

		/// <summary>The Bark Charge direction, locked when its warning line appears (the server picks it; synced).</summary>
		private float dashAngle;

		public override void SendExtraAI(BinaryWriter writer) => writer.Write(dashAngle);

		public override void ReceiveExtraAI(BinaryReader reader) => dashAngle = reader.ReadSingle();

		/// <summary>0..1, how strongly the eyes glow (charge telegraph). Visual only.</summary>
		private float glow;

		public override void SetStaticDefaults() {
			Main.npcFrameCount[Type] = 8;
			NPCID.Sets.MPAllowedEnemies[Type] = true;
			NPCID.Sets.BossBestiaryPriority.Add(Type);
			NPCID.Sets.TrailCacheLength[Type] = 6;
			NPCID.Sets.TrailingMode[Type] = 0;
			NPCID.Sets.SpecificDebuffImmunity[Type][BuffID.Poisoned] = true;
			NPCID.Sets.SpecificDebuffImmunity[Type][BuffID.Confused] = true;
		}

		public override void SetDefaults() {
			NPC.width = 76;
			NPC.height = 84;
			NPC.damage = 15;
			NPC.defense = 5;
			NPC.lifeMax = 1400;
			NPC.HitSound = SoundID.NPCHit30;
			NPC.DeathSound = SoundID.NPCDeath33;
			NPC.knockBackResist = 0f;
			NPC.noGravity = true;
			NPC.noTileCollide = true;
			NPC.value = Item.buyPrice(gold: 1);
			NPC.boss = true;
			NPC.npcSlots = 10f;
			NPC.aiStyle = -1;
			if (!Main.dedServ) {
				Music = MusicID.Boss1;
			}
		}

		public override void SetBestiary(BestiaryDatabase database, BestiaryEntry bestiaryEntry) {
			bestiaryEntry.Info.AddRange(new List<IBestiaryInfoElement> {
				BestiaryDatabaseNPCsPopulator.CommonTags.SpawnConditions.Biomes.Surface,
				BestiaryDatabaseNPCsPopulator.CommonTags.SpawnConditions.Times.DayTime,
				new FlavorTextBestiaryInfoElement("Mods.NotOriginal.Bestiary.Rootwarden"),
			});
		}

		public override void ModifyNPCLoot(NPCLoot npcLoot) {
			npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<RootwardenTrophyItem>(), 10));
			npcLoot.Add(ItemDropRule.BossBag(ModContent.ItemType<RootwardenBag>()));

			LeadingConditionRule notExpert = new LeadingConditionRule(new Conditions.NotExpert());
			notExpert.OnSuccess(ItemDropRule.Common(ModContent.ItemType<Heartwood>(), 1, 12, 18));
			notExpert.OnSuccess(ItemDropRule.OneFromOptions(1,
				ModContent.ItemType<Thornlash>(),
				ModContent.ItemType<Barkbow>(),
				ModContent.ItemType<SproutlingStaff>()));
			npcLoot.Add(notExpert);
		}

		public override void BossLoot(ref int potionType) {
			potionType = ItemID.LesserHealingPotion;
		}

		public override void OnKill() {
			NPC.SetEventFlagCleared(ref DownedBossSystem.downedRootwarden, -1);
		}

		public override bool CanHitPlayer(Player target, ref int cooldownSlot) {
			cooldownSlot = ImmunityCooldownID.Bosses;
			return true;
		}

		public override void AI() {
			if (NPC.target < 0 || NPC.target == 255 || Main.player[NPC.target].dead || !Main.player[NPC.target].active) {
				NPC.TargetClosest();
			}
			Player player = Main.player[NPC.target];

			// Leave if everyone is dead, the player ran far away, or night fell.
			if (player.dead || !player.active || Vector2.Distance(player.Center, NPC.Center) > 4500f || !Main.dayTime) {
				NPC.velocity.Y -= 0.15f;
				NPC.EncourageDespawn(10);
				glow = 0f;
				return;
			}

			if (!PhaseTwo && NPC.life < NPC.lifeMax / 2 && Main.netMode != NetmodeID.MultiplayerClient) {
				PhaseTwo = true;
				NPC.netUpdate = true;
			}
			if (PhaseTwo && NPC.localAI[0] == 0f) {
				// Runs once on every client when phase two starts.
				NPC.localAI[0] = 1f;
				SoundEngine.PlaySound(SoundID.Roar, NPC.Center);
				for (int i = 0; i < 40; i++) {
					Dust.NewDustDirect(NPC.position, NPC.width, NPC.height, DustID.Grass, Main.rand.NextFloat(-6, 6), Main.rand.NextFloat(-6, 6), 0, default, 1.4f);
				}
			}

			if (!Desperate && NPC.life < NPC.lifeMax / 5 && Main.netMode != NetmodeID.MultiplayerClient) {
				NPC.ai[3] = 2f;
				CurrentAttack = Attack.Overgrowth;
				Timer = 0;
				Counter = 0;
				NPC.netUpdate = true;
			}
			if (Desperate && NPC.localAI[1] == 0f) {
				NPC.localAI[1] = 1f;
				SoundEngine.PlaySound(SoundID.Roar with { Pitch = -0.3f }, NPC.Center);
			}

			Timer++;
			glow = Math.Max(0f, glow - 0.05f);
			switch (CurrentAttack) {
				case Attack.SeedVolley:
					DoSeedVolley(player);
					break;
				case Attack.BarkCharge:
					DoBarkCharge(player);
					break;
				case Attack.RootEruption:
					DoRootEruption(player);
					break;
				case Attack.LeafStorm:
					DoLeafStorm(player);
					break;
				case Attack.ThornLattice:
					DoThornLattice(player);
					break;
				case Attack.CanopySlam:
					DoCanopySlam(player);
					break;
				case Attack.Overgrowth:
					DoOvergrowth(player);
					break;
			}

			if (CurrentAttack != Attack.BarkCharge || Counter % 2 == 0) {
				NPC.rotation = NPC.velocity.X * 0.03f;
			}
			NPC.spriteDirection = NPC.direction = player.Center.X > NPC.Center.X ? 1 : -1;
			Lighting.AddLight(NPC.Center, 0.2f, 0.45f + glow * 0.3f, 0.15f);
		}

		/// <summary>The server picks the next attack at random (never the same one twice in a row) and syncs it.</summary>
		private void NextAttack() {
			if (Main.netMode == NetmodeID.MultiplayerClient) {
				return;
			}
			int[] pool = PhaseTwo
				? new[] { (int)Attack.SeedVolley, (int)Attack.BarkCharge, (int)Attack.RootEruption, (int)Attack.ThornLattice, (int)Attack.LeafStorm, (int)Attack.CanopySlam }
				: new[] { (int)Attack.SeedVolley, (int)Attack.BarkCharge, (int)Attack.RootEruption, (int)Attack.ThornLattice };
			CurrentAttack = (Attack)BossKit.Pick((int)CurrentAttack, pool);
			Timer = 0;
			Counter = 0;
			NPC.netUpdate = true;
		}

		private void HoverTo(Vector2 destination, float speed, float accel) {
			Vector2 desired = destination - NPC.Center;
			float dist = desired.Length();
			desired = desired.SafeNormalize(Vector2.Zero) * Math.Min(speed, dist / 10f + 1f);
			NPC.velocity = Vector2.Lerp(NPC.velocity, desired, accel);
		}

		private void DoSeedVolley(Player player) {
			float wobble = (float)Math.Sin(Timer * 0.04f) * 140f;
			HoverTo(player.Center + new Vector2(wobble, -230f), PhaseTwo ? 9f : 7f, 0.06f);

			int interval = PhaseTwo ? 40 : 50;
			if (Timer % interval == 0) {
				SoundEngine.PlaySound(SoundID.Item17, NPC.Center);
				if (Main.netMode != NetmodeID.MultiplayerClient) {
					int seeds = PhaseTwo ? 5 : 3;
					float spread = MathHelper.ToRadians(PhaseTwo ? 40 : 28);
					Vector2 aim = (player.Center - NPC.Center).SafeNormalize(Vector2.UnitY) * (PhaseTwo ? 8.5f : 7f);
					for (int i = 0; i < seeds; i++) {
						float rot = MathHelper.Lerp(-spread / 2, spread / 2, i / (float)(seeds - 1));
						Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Center + new Vector2(0, 20), aim.RotatedBy(rot),
							ModContent.ProjectileType<RootThorn>(), SeedDamage / 2, 1f, Main.myPlayer);
					}
				}
				Counter++;
			}
			if (Counter >= 3 && Timer % interval == interval / 2) {
				NextAttack();
			}
		}

		private void DoBarkCharge(Player player) {
			int telegraph = PhaseTwo ? 32 : 42;
			int dashLength = 34;
			int dashes = PhaseTwo ? 3 : 2;
			// Counter: even = telegraphing, odd = dashing. Each dash adds 2.
			bool telegraphing = Counter % 2 == 0;
			if (telegraphing) {
				// Back off a little and glow.
				Vector2 away = NPC.Center + (NPC.Center - player.Center).SafeNormalize(Vector2.UnitY) * 40f;
				HoverTo(away, 3f, 0.1f);
				glow = Math.Min(1f, Timer / (float)telegraph);
				if (Timer == 1 && Main.netMode != NetmodeID.MultiplayerClient) {
					// Lock the dash direction now and show it. In phase two it leads the player a little.
					Vector2 aimAt = player.Center + (PhaseTwo ? player.velocity * 12f : Vector2.Zero);
					dashAngle = (aimAt - NPC.Center).ToRotation();
					NPC.netUpdate = true;
					BossKit.Telegraph(NPC, NPC.Center, dashAngle, telegraph, HColor.Leaf, 520f, true);
				}
				if (Main.netMode != NetmodeID.Server && Main.rand.NextBool(2)) {
					Dust d = Dust.NewDustPerfect(NPC.Center + Main.rand.NextVector2CircularEdge(50, 50), DustID.GreenTorch, Vector2.Zero, 0, default, 1.5f);
					d.velocity = (NPC.Center - d.position) * 0.08f;
					d.noGravity = true;
				}
				if (Timer >= telegraph) {
					Timer = 0;
					Counter++;
					if (Main.netMode != NetmodeID.MultiplayerClient) {
						NPC.velocity = dashAngle.ToRotationVector2() * (PhaseTwo ? 13.5f : 11f);
						NPC.netUpdate = true;
					}
					SoundEngine.PlaySound(SoundID.Item74 with { Pitch = -0.3f }, NPC.Center);
				}
			}
			else {
				glow = 1f;
				NPC.rotation += 0.25f * NPC.direction;
				if (Timer > dashLength - 10) {
					NPC.velocity *= 0.9f;
				}
				if (Timer >= dashLength) {
					Timer = 0;
					Counter++;
					NPC.rotation = 0f;
					if (Counter >= dashes * 2) {
						NextAttack();
					}
				}
			}
		}

		private void DoRootEruption(Player player) {
			HoverTo(player.Center + new Vector2(0, -320f), 8f, 0.06f);
			if (Timer == 25) {
				SoundEngine.PlaySound(SoundID.Item8 with { Pitch = -0.5f }, NPC.Center);
				if (Main.netMode != NetmodeID.MultiplayerClient) {
					int spikes = PhaseTwo ? 5 : 3;
					float spacing = PhaseTwo ? 110f : 150f;
					for (int i = 0; i < spikes; i++) {
						float offset = (i - (spikes - 1) / 2f) * spacing;
						// Lead the player slightly so standing still is not the answer, and moving is.
						float x = player.Center.X + player.velocity.X * 20f + offset;
						if (TryFindGround(x, player.Bottom.Y, out float groundY)) {
							Vector2 bottom = new Vector2(x, groundY);
							Projectile.NewProjectile(NPC.GetSource_FromAI(), bottom - new Vector2(0, 56), Vector2.Zero,
								ModContent.ProjectileType<RootSpike>(), SpikeDamage / 2, 2f, Main.myPlayer);
						}
					}
				}
			}
			if (Timer >= 25 + RootSpike.Warning + 60) {
				NextAttack();
			}
		}

		/// <summary>Finds the top of the first solid tile at or below <paramref name="startY"/> (searches 25 tiles down, 10 up).</summary>
		private static bool TryFindGround(float worldX, float startY, out float groundY) {
			int tx = (int)(worldX / 16f);
			int startTy = (int)(startY / 16f) - 10;
			for (int ty = startTy; ty < startTy + 35; ty++) {
				if (!WorldGen.InWorld(tx, ty, 2)) {
					break;
				}
				Tile tile = Main.tile[tx, ty];
				Tile above = Main.tile[tx, ty - 1];
				if (tile.HasTile && (Main.tileSolid[tile.TileType] || Main.tileSolidTop[tile.TileType]) && !tile.IsActuated
					&& !(above.HasTile && Main.tileSolid[above.TileType] && !above.IsActuated)) {
					groundY = ty * 16f;
					return true;
				}
			}
			groundY = 0f;
			return false;
		}

		private void DoLeafStorm(Player player) {
			HoverTo(player.Center + new Vector2((float)Math.Sin(Timer * 0.03f) * 260f, -280f), 7f, 0.05f);
			if (Timer > 20 && Timer < 200 && Timer % 6 == 0 && Main.netMode != NetmodeID.MultiplayerClient) {
				Vector2 spawn = new Vector2(player.Center.X + Main.rand.NextFloat(-760f, 760f), player.Center.Y - 620f);
				Projectile.NewProjectile(NPC.GetSource_FromAI(), spawn, new Vector2(0, Main.rand.NextFloat(2.4f, 3.4f)),
					ModContent.ProjectileType<FallingLeaf>(), LeafDamage / 2, 0f, Main.myPlayer, 0f, Main.rand.NextFloat(0f, 6.28f));
			}
			if (Timer >= 240) {
				NextAttack();
			}
		}

		/// <summary>Three thorn lines cross where the player stands (two volleys in phase two, the second rotated).</summary>
		private void DoThornLattice(Player player) {
			HoverTo(player.Center + new Vector2(0, -300f), 6f, 0.05f);
			int volleys = PhaseTwo ? 2 : 1;
			for (int v = 0; v < volleys; v++) {
				if (Timer == 20 + v * 55) {
					SoundEngine.PlaySound(SoundID.Item8 with { Pitch = -0.2f }, NPC.Center);
					float offset = v * MathHelper.Pi / 6f;
					for (int i = 0; i < 3; i++) {
						BossKit.LineThrough(NPC, player.Center, MathHelper.PiOver2 + offset + i * MathHelper.Pi / 3f, BeamDamage, HColor.Leaf);
					}
				}
			}
			if (Timer >= 20 + (volleys - 1) * 55 + HBeam.Warning + HBeam.Active + 30) {
				NextAttack();
			}
		}

		/// <summary>Phase two: rises over the player, warns, then slams into the ground, sending shockwaves both ways and seeds upward.</summary>
		private void DoCanopySlam(Player player) {
			const int Rise = 50;
			if (Counter == 0) {
				HoverTo(player.Center + new Vector2(0, -340f), 14f, 0.12f);
				if (Timer == 10) {
					BossKit.Telegraph(NPC, NPC.Center, MathHelper.PiOver2, Rise - 10, HColor.Leaf, 600f, true);
				}
				if (Timer >= Rise) {
					Timer = 0;
					Counter = 1;
					NPC.velocity = new Vector2(0f, 4f);
				}
				return;
			}
			if (Counter == 1) {
				NPC.velocity.Y = Math.Min(NPC.velocity.Y + 1.2f, 18f);
				NPC.velocity.X *= 0.9f;
				bool grounded = BossKit.Ground(NPC.Center.X, NPC.Center.Y, out float ground) && NPC.Bottom.Y >= ground;
				if (grounded || Timer >= 50) {
					NPC.velocity = Vector2.Zero;
					SoundEngine.PlaySound(SoundID.Item14, NPC.Center);
					Vector2 foot = new Vector2(NPC.Center.X, grounded ? ground - 20f : NPC.Bottom.Y - 20f);
					BossKit.GroundWave(NPC, foot + new Vector2(-30f, 0), -7f, WaveDamage, HColor.Leaf);
					BossKit.GroundWave(NPC, foot + new Vector2(30f, 0), 7f, WaveDamage, HColor.Leaf);
					for (int i = 0; i < 6; i++) {
						float a = -MathHelper.PiOver2 + (i - 2.5f) * 0.3f;
						BossKit.Shoot(NPC, NPC.Center, a.ToRotationVector2() * 9f, ModContent.ProjectileType<RootThorn>(), SeedDamage);
					}
					for (int i = 0; i < 30; i++) {
						Dust.NewDustDirect(NPC.BottomLeft - new Vector2(0, 10), NPC.width, 10, DustID.Dirt, Main.rand.NextFloat(-5, 5), -3f);
					}
					Timer = 0;
					Counter = 2;
				}
				return;
			}
			NPC.velocity *= 0.9f;
			if (Timer >= 45) {
				NextAttack();
			}
		}

		/// <summary>
		/// Desperation (once, at 20%): walls of roots erupt from both sides and close in on the player,
		/// while seed rings burst from the Rootwarden. Jump the last pair or slip out to the side.
		/// </summary>
		private void DoOvergrowth(Player player) {
			HoverTo(player.Center + new Vector2(0, -360f), 7f, 0.05f);
			glow = 1f;
			if (Timer >= 30 && Timer <= 30 + 9 * 12 && (Timer - 30) % 12 == 0) {
				int k = (int)(Timer - 30) / 12;
				float dist = 900f - k * 100f;
				for (int side = -1; side <= 1; side += 2) {
					float x = player.Center.X + side * dist;
					if (BossKit.Ground(x, player.Bottom.Y, out float g)) {
						BossKit.Shoot(NPC, new Vector2(x, g - 56f), Vector2.Zero, ModContent.ProjectileType<RootSpike>(), SpikeDamage);
					}
				}
			}
			if (Timer % 40 == 0) {
				SoundEngine.PlaySound(SoundID.Item17, NPC.Center);
				for (int i = 0; i < 10; i++) {
					float a = i * MathHelper.TwoPi / 10f + Timer * 0.05f;
					BossKit.Shoot(NPC, NPC.Center, a.ToRotationVector2() * 5f, ModContent.ProjectileType<RootThorn>(), SeedDamage);
				}
			}
			if (Timer >= 30 + 9 * 12 + RootSpike.Warning + 60) {
				NextAttack();
			}
		}

		public override void FindFrame(int frameHeight) {
			int start = PhaseTwo ? 4 : 0;
			NPC.frameCounter++;
			if (NPC.frameCounter >= 7) {
				NPC.frameCounter = 0;
				NPC.frame.Y += frameHeight;
			}
			if (NPC.frame.Y < start * frameHeight || NPC.frame.Y >= (start + 4) * frameHeight) {
				NPC.frame.Y = start * frameHeight;
			}
		}

		public override void HitEffect(NPC.HitInfo hit) {
			if (Main.netMode == NetmodeID.Server) {
				return;
			}
			int count = NPC.life <= 0 ? 50 : 4;
			for (int i = 0; i < count; i++) {
				Dust.NewDust(NPC.position, NPC.width, NPC.height, i % 3 == 0 ? DustID.Grass : DustID.WoodFurniture, hit.HitDirection * 2f, -1f);
			}
		}

		public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor) {
			// Motion trail while charging.
			if (CurrentAttack == Attack.BarkCharge && Counter % 2 == 1) {
				Texture2D tex = TextureAssets.Npc[Type].Value;
				Vector2 origin = NPC.frame.Size() / 2f;
				SpriteEffects fx = NPC.spriteDirection == 1 ? SpriteEffects.FlipHorizontally : SpriteEffects.None;
				for (int k = 0; k < NPC.oldPos.Length; k++) {
					Vector2 pos = NPC.oldPos[k] + NPC.Size / 2f - screenPos + new Vector2(0, NPC.gfxOffY);
					Color c = new Color(120, 255, 120, 0) * (0.4f * (NPC.oldPos.Length - k) / NPC.oldPos.Length);
					spriteBatch.Draw(tex, pos, NPC.frame, c, NPC.rotation, origin, NPC.scale, fx, 0f);
				}
			}
			return true;
		}
	}

	/// <summary>Seed fired in fans by the Rootwarden.</summary>
	public class RootThorn : ModProjectile
	{
		public override void SetDefaults() {
			Projectile.width = 12;
			Projectile.height = 12;
			Projectile.hostile = true;
			Projectile.penetrate = 1;
			Projectile.timeLeft = 240;
			Projectile.tileCollide = true;
		}

		public override void AI() {
			Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2;
			if (Main.rand.NextBool(6)) {
				Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, DustID.Grass, 0, 0, 100, default, 0.7f).noGravity = true;
			}
		}

		public override void OnKill(int timeLeft) {
			for (int i = 0; i < 4; i++) {
				Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, DustID.Grass);
			}
		}
	}

	/// <summary>Sharp leaf that sways down during Leaf Storm.</summary>
	public class FallingLeaf : ModProjectile
	{
		public override void SetStaticDefaults() {
			Main.projFrames[Type] = 2;
		}

		public override void SetDefaults() {
			Projectile.width = 14;
			Projectile.height = 14;
			Projectile.hostile = true;
			Projectile.penetrate = 1;
			Projectile.timeLeft = 300;
			Projectile.tileCollide = false;
		}

		public override void AI() {
			Projectile.ai[0]++;
			Projectile.velocity.X = (float)System.Math.Sin(Projectile.ai[0] * 0.06f + Projectile.ai[1]) * 2.2f;
			Projectile.rotation = Projectile.velocity.X * 0.3f;
			Projectile.frame = Projectile.ai[1] > 3f ? 1 : 0;
			// Only start colliding with tiles once well below the spawn height.
			Projectile.tileCollide = Projectile.ai[0] > 90;
		}
	}
}
