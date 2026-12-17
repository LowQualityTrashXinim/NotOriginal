using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using NotOriginal.Content.Buffs;
using NotOriginal.Content.Projectiles.Friendly;

namespace NotOriginal.Common.Players
{
	/// <summary>Effects of the mod's ten accessories. See docs/DESIGN.md (Wave 3).</summary>
	public class AccessoryPlayer : ModPlayer
	{
		public bool seedlingPouch;
		public bool mycelialLocket;
		public bool tollingCharm;
		public bool sirensLullaby;
		public bool tuningFork;
		public bool frostbiteSpurs;
		public bool marginalia;
		public bool cometTail;
		public bool deferredHourglass;
		public bool fracturedSelf;

		public const int TollingCharmCooldown = 8 * 60;
		public const int LullabyCooldown = 15 * 60;

		private int stillTimer;
		private int tollTimer;
		private int lullabyTimer;
		private int forkTarget = -1;
		private int forkStreak;
		private int stepTimer;
		private int cometTimer;
		private int marginaliaUses;
		private int deferredDamage;
		private int deferredTimer;
		private int deferredHits;

		private struct PendingEcho
		{
			public int Due;
			public int Type;
			public Vector2 Velocity;
			public int Damage;
			public float Knockback;
		}

		private readonly List<PendingEcho> echoes = new List<PendingEcho>();
		private int tick;

		public override void ResetEffects() {
			seedlingPouch = false;
			mycelialLocket = false;
			tollingCharm = false;
			sirensLullaby = false;
			tuningFork = false;
			frostbiteSpurs = false;
			marginalia = false;
			cometTail = false;
			deferredHourglass = false;
			fracturedSelf = false;
		}

		public override void PostUpdate() {
			if (Player.whoAmI != Main.myPlayer) {
				return;
			}
			tick++;
			SeedlingPouchTick();
			TollingCharmTick();
			LullabyTick();
			SpursTick();
			CometTick();
			MarginaliaTick();
			DeferredTick();
		}

		// ---------------- Seedling Pouch ----------------
		private void SeedlingPouchTick() {
			bool still = Player.velocity.LengthSquared() < 0.01f && Player.itemAnimation == 0;
			stillTimer = seedlingPouch && still ? stillTimer + 1 : 0;
			int type = ModContent.ProjectileType<SaplingTurret>();
			if (stillTimer >= 90 && Player.ownedProjectileCounts[type] == 0) {
				stillTimer = 0;
				int damage = (int)Player.GetTotalDamage(DamageClass.Generic).ApplyTo(12);
				Vector2 spot = Player.Bottom + new Vector2(-Player.direction * 30f, -16f);
				Projectile.NewProjectile(Player.GetSource_FromThis("SeedlingPouch"), spot, Vector2.Zero, type, damage, 1f, Player.whoAmI);
				SoundEngine.PlaySound(SoundID.Grass, spot);
			}
		}

		// ---------------- Tolling Charm ----------------
		private bool TollReady => tollingCharm && tollTimer >= TollingCharmCooldown;

		private void TollingCharmTick() {
			if (!tollingCharm) {
				tollTimer = 0;
				return;
			}
			if (tollTimer < TollingCharmCooldown) {
				tollTimer++;
				if (tollTimer == TollingCharmCooldown) {
					SoundEngine.PlaySound(SoundID.Item35 with { Volume = 0.3f, Pitch = 0.5f }, Player.Center);
				}
			}
			else if (Main.rand.NextBool(6)) {
				Dust.NewDustPerfect(Player.Center + Main.rand.NextVector2CircularEdge(24f, 24f), DustID.Torch, Vector2.Zero, 100, default, 1f).noGravity = true;
			}
		}

		// ---------------- Siren's Lullaby ----------------
		private void LullabyTick() {
			if (!sirensLullaby) {
				lullabyTimer = 0;
				return;
			}
			if (++lullabyTimer < LullabyCooldown) {
				return;
			}
			lullabyTimer = 0;
			SoundEngine.PlaySound(SoundID.Item26 with { Pitch = -0.5f, Volume = 0.6f }, Player.Center);
			for (int i = 0; i < 40; i++) {
				Vector2 dir = (MathHelper.TwoPi * i / 40f).ToRotationVector2();
				Dust.NewDustPerfect(Player.Center + dir * 20f, DustID.BlueFairy, dir * 7f, 100, default, 1f).noGravity = true;
			}
			foreach (NPC npc in Main.ActiveNPCs) {
				if (!npc.friendly && !npc.boss && npc.lifeMax > 5 && Vector2.Distance(npc.Center, Player.Center) < 400f) {
					npc.AddBuff(ModContent.BuffType<Lulled>(), 180);
				}
			}
		}

		// ---------------- Frostbite Spurs ----------------
		private void SpursTick() {
			if (!frostbiteSpurs || Player.velocity.Y != 0f || System.Math.Abs(Player.velocity.X) < 1f) {
				return;
			}
			if (++stepTimer >= 10) {
				stepTimer = 0;
				Projectile.NewProjectile(Player.GetSource_FromThis("FrostbiteSpurs"), Player.Bottom - new Vector2(0, 5), Vector2.Zero,
					ModContent.ProjectileType<FrostPatch>(), 0, 0f, Player.whoAmI);
			}
		}

		// ---------------- Comet Tail ----------------
		private void CometTick() {
			if (!cometTail || Player.velocity.Length() < 9f) {
				return;
			}
			if (++cometTimer >= 4) {
				cometTimer = 0;
				int damage = (int)Player.GetTotalDamage(DamageClass.Generic).ApplyTo(45);
				Projectile.NewProjectile(Player.GetSource_FromThis("CometTail"), Player.Center, -Player.velocity * 0.1f,
					ModContent.ProjectileType<CometDust>(), damage, 2f, Player.whoAmI);
			}
		}

		// ---------------- Marginalia Bookmark / Fractured Self (shooting) ----------------
		private static bool CanEcho(Item item) {
			// Leave out summons, channelled weapons and anything drawn as a held projectile (spears, yoyos, rapiers, whips, boomerangs).
			return !item.DamageType.CountsAsClass(DamageClass.Summon) && !item.channel && !item.noUseGraphic && item.shoot > ProjectileID.None;
		}

		public override bool Shoot(Item item, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback) {
			if (!CanEcho(item)) {
				return true;
			}
			if (marginalia && ++marginaliaUses >= 4) {
				marginaliaUses = 0;
				echoes.Add(new PendingEcho { Due = tick + 18, Type = type, Velocity = velocity, Damage = damage / 2, Knockback = knockback });
			}
			if (fracturedSelf) {
				Vector2 cursor = Main.MouseWorld;
				Vector2 toCursor = cursor - position;
				if (toCursor.Length() > 700f) {
					toCursor = toCursor.SafeNormalize(Vector2.UnitX) * 700f;
				}
				Vector2 mirrored = cursor + toCursor;
				Vector2 mirroredVel = (cursor - mirrored).SafeNormalize(-Vector2.UnitX) * velocity.Length();
				Projectile.NewProjectile(source, mirrored, mirroredVel, type, (int)(damage * 0.3f), knockback * 0.5f, Player.whoAmI);
				for (int i = 0; i < 3; i++) {
					Dust.NewDustPerfect(mirrored, DustID.GemDiamond, Main.rand.NextVector2Circular(2, 2), 100, default, 0.8f).noGravity = true;
				}
			}
			return true;
		}

		private void MarginaliaTick() {
			for (int i = echoes.Count - 1; i >= 0; i--) {
				PendingEcho e = echoes[i];
				if (e.Due > tick) {
					continue;
				}
				echoes.RemoveAt(i);
				if (Player.dead) {
					continue;
				}
				Projectile.NewProjectile(Player.GetSource_FromThis("Marginalia"), Player.Center, e.Velocity, e.Type, e.Damage, e.Knockback, Player.whoAmI);
				for (int k = 0; k < 6; k++) {
					Dust.NewDustDirect(Player.position, Player.width, Player.height, DustID.PurpleTorch, 0, 0, 100, default, 0.9f).noGravity = true;
				}
			}
		}

		// ---------------- On-hit accessories ----------------
		public override void OnHitNPCWithItem(Item item, NPC target, NPC.HitInfo hit, int damageDone) {
			OnAnyHit(target, hit, null);
		}

		public override void OnHitNPCWithProj(Projectile proj, NPC target, NPC.HitInfo hit, int damageDone) {
			OnAnyHit(target, hit, proj);
		}

		private void OnAnyHit(NPC target, NPC.HitInfo hit, Projectile proj) {
			if (Player.whoAmI != Main.myPlayer) {
				return;
			}
			int shockwave = ModContent.ProjectileType<ReverbShockwave>();
			bool fromAccessory = proj != null && (proj.type == shockwave || proj.type == ModContent.ProjectileType<SeekerSpore>());

			if (deferredHourglass && deferredDamage > 0 && ++deferredHits >= 3) {
				deferredDamage = 0;
				CombatText.NewText(Player.getRect(), new Color(160, 220, 255), Language.GetTextValue("Mods.NotOriginal.Misc.Forgiven"));
			}

			if (mycelialLocket && target.life <= 0 && !fromAccessory) {
				int damage = (int)Player.GetTotalDamage(DamageClass.Generic).ApplyTo(15) + hit.SourceDamage / 6;
				Projectile.NewProjectile(Player.GetSource_FromThis("MycelialLocket"), target.Center, Main.rand.NextVector2CircularEdge(4f, 4f),
					ModContent.ProjectileType<SeekerSpore>(), damage, 1f, Player.whoAmI);
			}

			if (fromAccessory) {
				return;
			}

			if (TollReady) {
				tollTimer = 0;
				SoundEngine.PlaySound(SoundID.Item35 with { Pitch = -0.4f }, target.Center);
				Projectile p = Projectile.NewProjectileDirect(Player.GetSource_FromThis("TollingCharm"), target.Center, Vector2.Zero, shockwave,
					System.Math.Max(20, (int)(hit.SourceDamage * 0.4f)), 4f, Player.whoAmI);
				p.DamageType = DamageClass.Generic;
				foreach (NPC npc in Main.ActiveNPCs) {
					if (!npc.friendly && !npc.boss && Vector2.Distance(npc.Center, target.Center) < 170f) {
						npc.AddBuff(ModContent.BuffType<Dazed>(), 90);
					}
				}
			}

			if (tuningFork) {
				if (target.whoAmI == forkTarget) {
					forkStreak++;
				}
				else {
					forkTarget = target.whoAmI;
					forkStreak = 1;
				}
				if (forkStreak >= 5) {
					forkStreak = 0;
					SoundEngine.PlaySound(SoundID.Item29 with { Volume = 0.5f, Pitch = 0.3f }, target.Center);
					Projectile p = Projectile.NewProjectileDirect(Player.GetSource_FromThis("TuningFork"), target.Center, Vector2.Zero, shockwave,
						System.Math.Max(10, (int)(hit.SourceDamage * 0.5f)), 3f, Player.whoAmI);
					p.DamageType = DamageClass.Generic;
				}
			}
		}

		// ---------------- Deferred Hourglass ----------------
		public override void ModifyHurt(ref Player.HurtModifiers modifiers) {
			if (deferredHourglass) {
				modifiers.FinalDamage *= 0.5f;
			}
		}

		public override void OnHurt(Player.HurtInfo info) {
			if (!deferredHourglass || Player.whoAmI != Main.myPlayer) {
				return;
			}
			// The half we skipped is owed in 3 seconds.
			deferredDamage += info.Damage;
			deferredTimer = 180;
			deferredHits = 0;
		}

		private void DeferredTick() {
			if (deferredDamage <= 0) {
				return;
			}
			if (Main.rand.NextBool(5)) {
				Dust.NewDustDirect(Player.position, Player.width, Player.height, DustID.GoldFlame, 0, -1f, 150, default, 0.8f).noGravity = true;
			}
			if (--deferredTimer > 0) {
				return;
			}
			int owed = deferredDamage;
			deferredDamage = 0;
			CombatText.NewText(Player.getRect(), CombatText.DamagedFriendly, owed);
			Player.statLife -= owed;
			if (Player.statLife <= 0) {
				Player.statLife = 0;
				Player.KillMe(PlayerDeathReason.ByCustomReason(NetworkText.FromKey("Mods.NotOriginal.Misc.DeferredDeath", Player.name)), owed, 0);
			}
			else if (Main.netMode == NetmodeID.MultiplayerClient) {
				NetMessage.SendData(MessageID.PlayerLifeMana, -1, -1, null, Player.whoAmI);
			}
		}
	}
}
