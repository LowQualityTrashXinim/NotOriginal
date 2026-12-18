using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.GameContent.Bestiary;
using Terraria.GameContent.ItemDropRules;
using Terraria.Graphics.CameraModifiers;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Systems;
using NotOriginal.Common.Utilities;
using NotOriginal.Content.Items.Consumables;
using NotOriginal.Content.Items.Materials;
using NotOriginal.Content.Items.Placeable;
using NotOriginal.Content.Items.Weapons.Melee;
using NotOriginal.Content.Items.Weapons.Summon;
using NotOriginal.Content.Projectiles;

namespace NotOriginal.Content.NPCs.Mimesis
{
	/// <summary>
	/// Mimesis, the Hollow Reflection. Post-Moon Lord boss summoned at the Altar of Reflection.
	/// Phase 1: echoes of vanilla bosses. Phase 2 (60%): a reflection mirrored across the player copies every attack.
	/// Phase 3 (25%): faster, and homing shards after every attack. See docs/DESIGN.md.
	/// </summary>
	[AutoloadBossHead]
	public class Mimesis : ModNPC
	{
		private enum State
		{
			Intro,
			EyeDash,
			TwinsOrbit,
			MoonRings,
			ShatterWalls,
			PhaseShift,
			ProbeBarrage,
		}

		// Normal-mode damage values; halved when spawning hostile projectiles because the game scales them up again.
		private const int BoltDamage = 110;
		private const int OrbDamage = 120;
		private const int WallDamage = 130;
		private const int HomingDamage = 100;
		private const int ReflectionContactDamage = 150;

		private static readonly Color TextColor = new Color(190, 200, 255);

		private State CurrentState {
			get => (State)(int)NPC.ai[0];
			set => NPC.ai[0] = (int)value;
		}
		private ref float Timer => ref NPC.ai[1];
		private ref float Counter => ref NPC.ai[2];
		/// <summary>0 = echoes, 1 = reflection, 2 = original sin.</summary>
		private ref float Phase => ref NPC.ai[3];
		/// <summary>Which attack comes after the current one. Server-side only, synced via SendExtraAI.</summary>
		private int nextAttack = (int)State.EyeDash;
		private Vector2 dashTarget;

		private bool ReflectionActive => Phase >= 1;
		private float Speed => Phase >= 2 ? 1.25f : 1f; // timing multiplier in the last phase

		public override void SetStaticDefaults() {
			Main.npcFrameCount[Type] = 6;
			NPCID.Sets.MPAllowedEnemies[Type] = true;
			NPCID.Sets.BossBestiaryPriority.Add(Type);
			NPCID.Sets.TrailCacheLength[Type] = 8;
			NPCID.Sets.TrailingMode[Type] = 0;
			NPCID.Sets.SpecificDebuffImmunity[Type][BuffID.Confused] = true;
			NPCID.Sets.SpecificDebuffImmunity[Type][BuffID.Poisoned] = true;
		}

		public override void SetDefaults() {
			NPC.width = 90;
			NPC.height = 110;
			NPC.damage = 160;
			NPC.defense = 80;
			NPC.lifeMax = 220000;
			NPC.HitSound = SoundID.NPCHit5;
			NPC.DeathSound = SoundID.NPCDeath59;
			NPC.knockBackResist = 0f;
			NPC.noGravity = true;
			NPC.noTileCollide = true;
			NPC.value = Item.buyPrice(gold: 40);
			NPC.boss = true;
			NPC.npcSlots = 15f;
			NPC.aiStyle = -1;
			NPC.dontTakeDamage = true; // until the intro ends
			if (!Main.dedServ) {
				Music = MusicID.LunarBoss;
			}
		}

		public override void SetBestiary(BestiaryDatabase database, BestiaryEntry bestiaryEntry) {
			bestiaryEntry.Info.AddRange(new List<IBestiaryInfoElement> {
				BestiaryDatabaseNPCsPopulator.CommonTags.SpawnConditions.Times.NightTime,
				new MoonLordPortraitBackgroundProviderBestiaryInfoElement(),
				new FlavorTextBestiaryInfoElement("Mods.NotOriginal.Bestiary.Mimesis"),
			});
		}

		public override void ModifyNPCLoot(NPCLoot npcLoot) {
			npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<MimesisTrophyItem>(), 10));
			npcLoot.Add(ItemDropRule.BossBag(ModContent.ItemType<MimesisBag>()));

			LeadingConditionRule notExpert = new LeadingConditionRule(new Conditions.NotExpert());
			notExpert.OnSuccess(ItemDropRule.Common(ModContent.ItemType<MirrorEssence>(), 1, 20, 28));
			notExpert.OnSuccess(ItemDropRule.OneFromOptions(1,
				ModContent.ItemType<Mirrorbreaker>(),
				ModContent.ItemType<ReflectionScepter>()));
			npcLoot.Add(notExpert);
		}

		public override void BossLoot(ref int potionType) {
			potionType = ItemID.SuperHealingPotion;
		}

		public override void OnKill() {
			BossText.Say("Mods.NotOriginal.NPCs.Mimesis.Dialogue.Death", TextColor);
			NPC.SetEventFlagCleared(ref DownedBossSystem.downedMimesis, -1);
		}

		public override bool CanHitPlayer(Player target, ref int cooldownSlot) {
			cooldownSlot = ImmunityCooldownID.Bosses;
			return CurrentState != State.Intro && CurrentState != State.PhaseShift;
		}

		public override void SendExtraAI(System.IO.BinaryWriter writer) {
			writer.Write(nextAttack);
			writer.WriteVector2(dashTarget);
		}

		public override void ReceiveExtraAI(System.IO.BinaryReader reader) {
			nextAttack = reader.ReadInt32();
			dashTarget = reader.ReadVector2();
		}

		private bool IsServer => Main.netMode != NetmodeID.MultiplayerClient;

		public override void AI() {
			if (NPC.target < 0 || NPC.target == 255 || Main.player[NPC.target].dead || !Main.player[NPC.target].active) {
				NPC.TargetClosest();
			}
			Player player = Main.player[NPC.target];
			if (player.dead || !player.active) {
				NPC.velocity.Y -= 0.4f;
				NPC.EncourageDespawn(10);
				return;
			}

			Timer++;
			switch (CurrentState) {
				case State.Intro:
					DoIntro(player);
					break;
				case State.EyeDash:
					DoEyeDash(player);
					break;
				case State.TwinsOrbit:
					DoTwinsOrbit(player);
					break;
				case State.MoonRings:
					DoMoonRings(player);
					break;
				case State.ShatterWalls:
					DoShatterWalls(player);
					break;
				case State.PhaseShift:
					DoPhaseShift(player);
					break;
				case State.ProbeBarrage:
					DoProbeBarrage(player);
					break;
			}

			if (CurrentState != State.EyeDash) {
				NPC.rotation = NPC.rotation.AngleLerp(NPC.velocity.X * 0.02f, 0.15f);
			}
			Lighting.AddLight(NPC.Center, 0.6f, 0.65f, 0.9f);
			if (ReflectionActive) {
				Lighting.AddLight(MirroredPoint(player, NPC.Center), 0.5f, 0.4f, 0.7f);
			}
		}

		// ---------- helpers ----------

		private static Vector2 MirroredPoint(Player player, Vector2 point) => 2f * player.Center - point;

		private void HoverTo(Vector2 destination, float speed, float accel) {
			Vector2 desired = destination - NPC.Center;
			float dist = desired.Length();
			desired = desired.SafeNormalize(Vector2.Zero) * Math.Min(speed, dist / 8f + 1f);
			NPC.velocity = Vector2.Lerp(NPC.velocity, desired, accel);
		}

		/// <summary>Spawns a hostile projectile and, once the reflection is active, its mirror image across the player. Server only.</summary>
		private void Fire(Player player, Vector2 position, Vector2 velocity, int type, int damage, float ai0 = 0f, float ai1 = 0f) {
			if (!IsServer) {
				return;
			}
			var source = NPC.GetSource_FromAI();
			Projectile.NewProjectile(source, position, velocity, type, damage / 2, 0f, Main.myPlayer, ai0, ai1);
			if (ReflectionActive) {
				Projectile.NewProjectile(source, MirroredPoint(player, position), -velocity, type, damage / 2, 0f, Main.myPlayer, ai0, ai1);
			}
		}

		private void CheckPhaseChange() {
			if (!IsServer) {
				return;
			}
			if (Phase == 0 && NPC.life < NPC.lifeMax * 0.6f) {
				Phase = 1;
				StartState(State.PhaseShift);
			}
			else if (Phase == 1 && NPC.life < NPC.lifeMax * 0.25f) {
				Phase = 2;
				StartState(State.PhaseShift);
			}
		}

		/// <summary>Picks the attack after <paramref name="current"/> at random from the echoes (never the same one twice in a row). Server only; synced.</summary>
		// Probe Barrage: each probe's spot and aim, locked when its warning appears (only the server's copy is used to fire).
		private readonly Vector2[] probeSpots = new Vector2[12];
		private readonly float[] probeAngles = new float[12];

		private int RollNext(int current) {
			if (!IsServer) {
				return nextAttack;
			}
			return BossKit.Pick(current, (int)State.EyeDash, (int)State.TwinsOrbit, (int)State.MoonRings, (int)State.ShatterWalls, (int)State.ProbeBarrage);
		}

		private void StartState(State state) {
			CurrentState = state;
			Timer = 0;
			Counter = 0;
			NPC.netUpdate = true;
		}

		/// <summary>Called when an attack finishes: releases Original Sin shards, then moves on.</summary>
		private void EndAttack(Player player) {
			if (Phase >= 2 && IsServer) {
				SoundEngine.PlaySound(SoundID.Item101, NPC.Center);
				for (int i = 0; i < 8; i++) {
					Vector2 vel = (MathHelper.TwoPi * i / 8f).ToRotationVector2() * 6f;
					Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Center, vel, ModContent.ProjectileType<HomingShard>(), HomingDamage / 2, 0f, Main.myPlayer, 0f, player.whoAmI);
				}
			}
			CheckPhaseChange();
			if (CurrentState == State.PhaseShift) {
				return;
			}
			State next = (State)nextAttack;
			nextAttack = RollNext((int)next);
			StartState(next);
		}

		// ---------- states ----------

		private void DoIntro(Player player) {
			NPC.dontTakeDamage = true;
			HoverTo(player.Center + new Vector2(0, -300), 6f, 0.05f);
			NPC.alpha = (int)MathHelper.Lerp(255, 0, Math.Min(1f, Timer / 60f));
			if (Timer == 1) {
				SoundEngine.PlaySound(SoundID.Item119, NPC.Center);
				BossText.Say("Mods.NotOriginal.NPCs.Mimesis.Dialogue.Spawn", TextColor);
			}
			if (Timer >= 120) {
				NPC.alpha = 0;
				NPC.dontTakeDamage = false;
				EndAttack(player);
			}
		}

		private void DoPhaseShift(Player player) {
			NPC.dontTakeDamage = true;
			NPC.velocity *= 0.9f;
			if (Timer == 1) {
				SoundEngine.PlaySound(SoundID.Item122, NPC.Center);
				BossText.Say(Phase >= 2 ? "Mods.NotOriginal.NPCs.Mimesis.Dialogue.Phase3" : "Mods.NotOriginal.NPCs.Mimesis.Dialogue.Phase2", TextColor);
			}
			if (Main.netMode != NetmodeID.Server && Timer % 3 == 0) {
				Vector2 mirror = MirroredPoint(player, NPC.Center);
				Dust d = Dust.NewDustPerfect(Vector2.Lerp(NPC.Center, mirror, Main.rand.NextFloat()), DustID.GemDiamond, Vector2.Zero, 0, default, 1.4f);
				d.noGravity = true;
			}
			if (Timer == 90) {
				SoundEngine.PlaySound(SoundID.Shatter, NPC.Center);
				if (Main.netMode != NetmodeID.Server) {
					Main.instance.CameraModifiers.Add(new PunchCameraModifier(NPC.Center, Vector2.UnitX, 12f, 8f, 25, 1500f, "Mimesis"));
					for (int i = 0; i < 60; i++) {
						Dust.NewDustPerfect(NPC.Center, DustID.GemDiamond, Main.rand.NextVector2Circular(12, 12), 0, default, 1.6f).noGravity = true;
					}
				}
			}
			if (Timer >= 110) {
				NPC.dontTakeDamage = false;
				State next = (State)nextAttack;
				nextAttack = RollNext((int)next);
				StartState(next);
			}
		}

		/// <summary>
		/// Echo of the Destroyer: probes blink in round the player one by one; each warns with a line, then fires a bolt.
		/// Once the reflection is active, every bolt also comes from the mirrored side.
		/// </summary>
		private void DoProbeBarrage(Player player) {
			HoverTo(player.Center + new Vector2(player.Center.X < NPC.Center.X ? 380 : -380, -260), 8f, 0.05f);
			int spacing = (int)(10 / Speed);
			const int Probes = 12;
			const int Warn = 22;
			if (Timer == 1 && IsServer) {
				dashTarget = new Vector2(Main.rand.NextFloat(MathHelper.TwoPi), 0f); // reused here as the barrage's starting angle
				NPC.netUpdate = true;
			}
			for (int k = 0; k < Probes; k++) {
				int at = 20 + k * spacing;
				if (Timer == at) {
					// Lock where this probe is and where it aims: the bolt follows its warning line exactly.
					Vector2 probe = player.Center + (dashTarget.X + k * 2.4f).ToRotationVector2() * 400f;
					probeSpots[k] = probe;
					probeAngles[k] = (player.Center - probe).ToRotation();
					BossKit.Telegraph(NPC, probe, probeAngles[k], Warn, HColor.Steel, 420f);
					if (Main.netMode != NetmodeID.Server) {
						for (int i = 0; i < 8; i++) {
							Dust.NewDustPerfect(probe, DustID.GemDiamond, Main.rand.NextVector2Circular(2f, 2f), 0, default, 1.1f).noGravity = true;
						}
					}
				}
				if (Timer == at + Warn) {
					SoundEngine.PlaySound(SoundID.Item12 with { Volume = 0.5f }, probeSpots[k]);
					Fire(player, probeSpots[k], probeAngles[k].ToRotationVector2() * 11f, ModContent.ProjectileType<MirrorBolt>(), BoltDamage);
				}
			}
			if (Timer >= 20 + (Probes - 1) * spacing + Warn + 50) {
				EndAttack(player);
			}
		}

		/// <summary>Echo of the Eye: three telegraphed dashes.</summary>
		private void DoEyeDash(Player player) {
			int telegraph = (int)(38 / Speed);
			int dashTime = 26;
			int recover = (int)(14 / Speed);
			int sub = (int)Timer;

			if (sub < telegraph) {
				// Slide to the side of the player and aim.
				float side = Counter % 2 == 0 ? -1 : 1;
				HoverTo(player.Center + new Vector2(side * 460f, -140f), 22f, 0.12f);
				dashTarget = player.Center + player.velocity * 12f;
				NPC.rotation = (dashTarget - NPC.Center).ToRotation() - MathHelper.PiOver2;
				if (Main.netMode != NetmodeID.Server && sub % 2 == 0) {
					Vector2 dir = (dashTarget - NPC.Center).SafeNormalize(Vector2.UnitY);
					for (int i = 1; i < 12; i++) {
						Dust d = Dust.NewDustPerfect(NPC.Center + dir * i * 70f, DustID.PurpleTorch, Vector2.Zero, 120, default, 0.9f);
						d.noGravity = true;
					}
				}
			}
			else if (sub == telegraph) {
				SoundEngine.PlaySound(SoundID.ForceRoar, NPC.Center);
				if (IsServer) {
					NPC.velocity = (dashTarget - NPC.Center).SafeNormalize(Vector2.UnitY) * 30f * Speed;
					NPC.netUpdate = true;
					if (ReflectionActive) {
						int p = Projectile.NewProjectile(NPC.GetSource_FromAI(), MirroredPoint(player, NPC.Center), Vector2.Zero,
							ModContent.ProjectileType<ReflectionHitbox>(), ReflectionContactDamage / 2, 0f, Main.myPlayer, NPC.whoAmI, player.whoAmI);
						if (p < Main.maxProjectiles) {
							Main.projectile[p].timeLeft = dashTime;
						}
					}
				}
			}
			else if (sub < telegraph + dashTime) {
				NPC.rotation = NPC.velocity.ToRotation() - MathHelper.PiOver2;
			}
			else {
				NPC.velocity *= 0.85f;
				if (sub >= telegraph + dashTime + recover) {
					Timer = 0;
					Counter++;
					if (Counter >= 3) {
						EndAttack(player);
					}
				}
			}
		}

		/// <summary>Echo of the Twins: circle the player and fire fast bolts.</summary>
		private void DoTwinsOrbit(Player player) {
			float angle = Timer * 0.025f * Speed + (Counter * MathHelper.Pi);
			Vector2 orbit = player.Center + angle.ToRotationVector2() * 480f;
			HoverTo(orbit, 30f, 0.2f);
			int interval = Phase >= 2 ? 10 : 14;
			if (Timer > 30 && Timer % interval == 0) {
				SoundEngine.PlaySound(SoundID.Item33 with { Volume = 0.6f }, NPC.Center);
				Vector2 vel = (player.Center - NPC.Center).SafeNormalize(Vector2.UnitY) * 13f;
				Fire(player, NPC.Center, vel, ModContent.ProjectileType<MirrorBolt>(), BoltDamage);
			}
			if (Timer >= 220) {
				EndAttack(player);
			}
		}

		/// <summary>Echo of the Moon: three rotating rings of accelerating orbs.</summary>
		private void DoMoonRings(Player player) {
			HoverTo(player.Center + new Vector2(0, -340), 10f, 0.08f);
			int ringInterval = (int)(42 / Speed);
			if (Timer > 20 && (Timer - 20) % ringInterval == 0 && Counter < 3) {
				SoundEngine.PlaySound(SoundID.Item124, NPC.Center);
				int count = 14;
				float offset = Counter * (MathHelper.Pi / count);
				for (int i = 0; i < count; i++) {
					Vector2 vel = (MathHelper.TwoPi * i / count + offset).ToRotationVector2() * 2.5f;
					Fire(player, NPC.Center, vel, ModContent.ProjectileType<PhantasmOrb>(), OrbDamage);
				}
				Counter++;
			}
			if (Timer >= 20 + ringInterval * 3 + 50) {
				EndAttack(player);
			}
		}

		/// <summary>Shatter Walls: walls of shards slide in from the sides, each with one gap.</summary>
		private void DoShatterWalls(Player player) {
			HoverTo(player.Center + new Vector2(0, -420), 10f, 0.06f);
			int wallInterval = (int)(85 / Speed);
			if (Timer > 20 && (Timer - 20) % wallInterval == 0 && Counter < 2) {
				SoundEngine.PlaySound(SoundID.Item27, player.Center);
				if (IsServer) {
					// First wall comes from the left, the second from the right. With the reflection active, each wall is mirrored too.
					int dir = Counter == 0 ? 1 : -1;
					float x = player.Center.X - dir * 1000f;
					float gapCenter = player.Center.Y + Main.rand.NextFloat(-160f, 160f);
					const float gapHalf = 80f;
					for (float y = player.Center.Y - 700f; y <= player.Center.Y + 700f; y += 44f) {
						if (Math.Abs(y - gapCenter) < gapHalf) {
							continue;
						}
						Fire(player, new Vector2(x, y), new Vector2(dir * 1.2f, 0f), ModContent.ProjectileType<WallShard>(), WallDamage);
					}
				}
				Counter++;
			}
			if (Timer >= 20 + wallInterval * 2 + 70) {
				EndAttack(player);
			}
		}

		// ---------- visuals ----------

		public override void FindFrame(int frameHeight) {
			NPC.frameCounter++;
			if (NPC.frameCounter >= 6) {
				NPC.frameCounter = 0;
				NPC.frame.Y = (NPC.frame.Y + frameHeight) % (frameHeight * Main.npcFrameCount[Type]);
			}
		}

		public override void HitEffect(NPC.HitInfo hit) {
			if (Main.netMode == NetmodeID.Server) {
				return;
			}
			int count = NPC.life <= 0 ? 80 : 3;
			for (int i = 0; i < count; i++) {
				Dust.NewDustDirect(NPC.position, NPC.width, NPC.height, DustID.GemDiamond, hit.HitDirection * 3f, -2f, 0, default, 1.2f).noGravity = true;
			}
			if (NPC.life <= 0) {
				Main.instance.CameraModifiers.Add(new PunchCameraModifier(NPC.Center, Vector2.UnitY, 20f, 6f, 30, 2000f, "MimesisDeath"));
			}
		}

		public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor) {
			Texture2D tex = TextureAssets.Npc[Type].Value;
			Vector2 origin = NPC.frame.Size() / 2f;
			Color body = Color.Lerp(drawColor, Color.White, 0.5f) * NPC.Opacity;

			// Dash afterimages.
			if (CurrentState == State.EyeDash && NPC.velocity.Length() > 12f) {
				for (int k = 0; k < NPC.oldPos.Length; k++) {
					Vector2 pos = NPC.oldPos[k] + NPC.Size / 2f - screenPos;
					Color c = new Color(200, 190, 255, 0) * (0.5f * (NPC.oldPos.Length - k) / NPC.oldPos.Length);
					spriteBatch.Draw(tex, pos, NPC.frame, c, NPC.rotation, origin, NPC.scale, SpriteEffects.None, 0f);
				}
			}

			// The reflection, drawn mirrored across the target player.
			if (ReflectionActive && NPC.target >= 0 && NPC.target < Main.maxPlayers) {
				Player player = Main.player[NPC.target];
				Vector2 mirror = MirroredPoint(player, NPC.Center);
				float pulse = 0.55f + 0.15f * (float)Math.Sin(Main.GlobalTimeWrappedHourly * 4f);
				Color reflectionColor = new Color(255, 150, 210, 60) * pulse * NPC.Opacity;
				// Upright and flipped like a mirror image; while dashing it faces the opposite way, like its hitbox moves.
				float reflectionRotation = CurrentState == State.EyeDash ? NPC.rotation + MathHelper.Pi : -NPC.rotation;
				spriteBatch.Draw(tex, mirror - screenPos, NPC.frame, reflectionColor, reflectionRotation, origin, NPC.scale, SpriteEffects.FlipHorizontally, 0f);
			}

			spriteBatch.Draw(tex, NPC.Center - screenPos, NPC.frame, body, NPC.rotation, origin, NPC.scale, SpriteEffects.None, 0f);
			return false;
		}
	}

	/// <summary>Fast bolt for Echo of the Twins.</summary>
	public class MirrorBolt : ModProjectile
	{
		public override void SetStaticDefaults() {
			ProjectileID.Sets.TrailCacheLength[Type] = 8;
			ProjectileID.Sets.TrailingMode[Type] = 0;
		}

		public override void SetDefaults() {
			Projectile.width = 10;
			Projectile.height = 10;
			Projectile.hostile = true;
			Projectile.penetrate = 1;
			Projectile.timeLeft = 200;
			Projectile.tileCollide = false;
		}

		public override void AI() {
			Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2;
			Lighting.AddLight(Projectile.Center, 0.5f, 0.3f, 0.6f);
		}

		public override bool PreDraw(ref Color lightColor) {
			DrawHelper.DrawTrailAndSelf(Projectile, new Color(255, 180, 255, 60), 0.6f, 0.08f);
			return false;
		}
	}

	/// <summary>Accelerating orb for Echo of the Moon.</summary>
	public class PhantasmOrb : ModProjectile
	{
		public override void SetStaticDefaults() {
			ProjectileID.Sets.TrailCacheLength[Type] = 6;
			ProjectileID.Sets.TrailingMode[Type] = 0;
		}

		public override void SetDefaults() {
			Projectile.width = 18;
			Projectile.height = 18;
			Projectile.hostile = true;
			Projectile.penetrate = 1;
			Projectile.timeLeft = 300;
			Projectile.tileCollide = false;
		}

		public override void AI() {
			if (Projectile.velocity.Length() < 13f) {
				Projectile.velocity *= 1.03f;
			}
			Projectile.rotation += 0.1f;
			Lighting.AddLight(Projectile.Center, 0.3f, 0.6f, 0.6f);
		}

		public override bool PreDraw(ref Color lightColor) {
			DrawHelper.DrawTrailAndSelf(Projectile, new Color(160, 255, 240, 60), 0.4f, 0.1f);
			return false;
		}
	}

	/// <summary>
	/// Invisible hitbox that follows Mimesis' reflection (the point mirrored across the target player) during dashes.
	/// ai[0] = Mimesis NPC index, ai[1] = target player index.
	/// </summary>
	public class ReflectionHitbox : ModProjectile
	{
		public override string Texture => "NotOriginal/Content/Projectiles/WallShard";

		public override void SetDefaults() {
			Projectile.width = 80;
			Projectile.height = 80;
			Projectile.hostile = true;
			Projectile.penetrate = -1;
			Projectile.tileCollide = false;
			Projectile.timeLeft = 30;
			Projectile.hide = true;
		}

		public override void AI() {
			int npcIndex = (int)Projectile.ai[0];
			int playerIndex = (int)Projectile.ai[1];
			if (npcIndex < 0 || npcIndex >= Main.maxNPCs || !Main.npc[npcIndex].active || playerIndex < 0 || playerIndex >= Main.maxPlayers) {
				Projectile.Kill();
				return;
			}
			Projectile.Center = 2f * Main.player[playerIndex].Center - Main.npc[npcIndex].Center;
		}

		public override bool PreDraw(ref Color lightColor) => false;
	}
}
