using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.Graphics.CameraModifiers;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Systems;
using NotOriginal.Common.Templates;
using NotOriginal.Common.Utilities;
using NotOriginal.Content.Buffs;
using NotOriginal.Content.Projectiles;

namespace NotOriginal.Content.Items.Relics
{
	/// <summary>
	/// Melee relic. A three-swing combo (down-slash, up-slash, thrust that throws an oath wave); right-click spins a Vow
	/// strike that ends in a shockwave (CD: 3s). Every effect below is switched on by its trophy.
	/// </summary>
	public class OathboundBlade : RelicWeapon
	{
		int combo, swings, hits, eyeMarks, pages, vowCooldown, eclipseTimer, rhythm, rhythmTimer, reviveCooldown, healThisSwing, bloomCooldown, lanceCooldown;
		bool countered;
		readonly Dictionary<int, int> marks = new Dictionary<int, int>(), chillHits = new Dictionary<int, int>();

		public override void SetDefaults() {
			Item.width = Item.height = 56;
			Item.damage = 16;
			Item.DamageType = DamageClass.Melee;
			Item.knockBack = 5f;
			Item.useTime = Item.useAnimation = 24;
			Item.useStyle = ItemUseStyleID.Shoot;
			Item.noMelee = true;
			Item.noUseGraphic = true;
			Item.autoReuse = true;
			Item.shoot = ModContent.ProjectileType<OathSwing>();
			Item.shootSpeed = 1f;
			Item.rare = ItemRarityID.Expert;
			Item.value = Item.sellPrice(gold: 10);
			Item.UseSound = SoundID.Item71;
		}

		public override bool AltFunctionUse(Player player) => true;

		public override bool CanUseItem(Player player) => player.altFunctionUse != 2 || vowCooldown <= 0;

		public override float UseSpeedMultiplier(Player player) => base.UseSpeedMultiplier(player) + (Has(Trophy.Clockwork) ? 0.02f * rhythm : 0f);

		public override void ModifyWeaponDamage(Player player, ref StatModifier damage) {
			base.ModifyWeaponDamage(player, ref damage);
			if (Has(Trophy.Original)) damage += 0.01f * Count;
		}

		public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback) {
			Vector2 aim = (Main.MouseWorld - player.MountedCenter).SafeNormalize(Vector2.UnitX * player.direction);
			if (player.altFunctionUse == 2) {
				Vow(player, source, aim, damage, knockback);
				return false;
			}
			int mode = combo;
			combo = (combo + 1) % 3;
			swings++;
			float mult = 1f;
			if (countered) {
				countered = false;
				mult *= 2f;
			}
			bool eclipse = Has(Trophy.Penumbra) && eclipseTimer <= 0;
			if (eclipse) {
				eclipseTimer = 360;
				mult *= 2f;
			}
			Projectile swing = Projectile.NewProjectileDirect(source, player.MountedCenter, aim, type, (int)(damage * mult), knockback, player.whoAmI, mode, 0f, eclipse ? 1 : 0);
			healThisSwing = 0;

			// Afterimage of the same swing half a second later.
			if (Has(Trophy.BrainOfCthulhu) && swings % 4 == 0) {
				int ghost = damage / 2;
				Later(player, 30, () => Projectile.NewProjectile(Fx(player), player.MountedCenter, aim, type, ghost, knockback, player.whoAmI, mode, 1f));
			}
			// A mirrored slash on the other side.
			if (Has(Trophy.Mimesis) && Main.rand.NextBool(4)) {
				Projectile.NewProjectile(Fx(player), player.MountedCenter, new Vector2(-aim.X, aim.Y), type, damage * 3 / 4, knockback, player.whoAmI, mode, 1f);
			}
			if (Has(Trophy.Matriarch)) {
				Projectile w = Projectile.NewProjectileDirect(source, player.MountedCenter, aim * 9f, ModContent.ProjectileType<OathWave>(), damage * 3 / 10, 0f, player.whoAmI, 1);
				w.scale = 0.7f;
			}
			if (Has(Trophy.Refractor)) {
				for (int i = -1; i <= 1; i++) Bolt(player, player.MountedCenter, player.MountedCenter + aim.RotatedBy(i * 0.22f) * 100f, damage / 5, W5Style.Light, 0, 14f);
			}
			if (Has(Trophy.EmpressOfLight) && lanceCooldown <= 0) {
				lanceCooldown = 60;
				Vector2 from = Main.MouseWorld + new Vector2(-player.direction * 700f, -300f);
				Beam(player, from, Main.MouseWorld, damage * 2 / 5, W5Style.Petal, 18);
			}
			if (mode == 2) Thrust(player, source, aim, damage, knockback);
			return false;
		}

		void Thrust(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 aim, int damage, float knockback) {
			bool tome = Has(Trophy.Archivist) && pages >= 10;
			if (tome) pages = 0;
			int waveDamage = damage * 3 / 5 * (tome ? 3 : 1);
			Projectile wave = Projectile.NewProjectileDirect(source, player.MountedCenter, aim * 12f, ModContent.ProjectileType<OathWave>(), waveDamage, knockback, player.whoAmI, tome ? 2 : 0);
			if (Has(Trophy.Cartographer)) {
				wave.timeLeft *= 2;
				wave.localAI[1] = 1f; // bursts at the end
			}
			if (tome) Burst(player, player.MountedCenter + aim * 80f, 6f, damage * 2, W5Style.Ink);
			if (Has(Trophy.KingSlime)) Bolt(player, player.MountedCenter, player.MountedCenter + aim * 100f, damage / 2, W5Style.Water, 4, 9f);
			if (Has(Trophy.QueenSlime)) {
				for (int i = -1; i <= 1; i++) Bolt(player, player.MountedCenter, player.MountedCenter + new Vector2(i * 60f + aim.X * 120f, -260f), damage * 2 / 5, W5Style.Petal, 2, 10f);
			}
			if (Has(Trophy.Golem)) {
				Projectile fist = Bolt(player, player.MountedCenter, player.MountedCenter + aim * 100f, damage, W5Style.Brass, 0, 15f, 2.5f);
				fist.knockBack = 14f;
				fist.scale = 1.6f;
			}
			if (Has(Trophy.Cinderbell)) {
				Burst(player, player.MountedCenter, 6f, damage * 3 / 5, W5Style.Brass);
				SoundEngine.PlaySound(SoundID.Item35 with { Pitch = -0.5f }, player.Center);
			}
			if (Has(Trophy.MoonLord) && player.GetModPlayer<RelicBladePlayer>().eyeCooldown <= 0) {
				List<NPC> near = Near(Main.MouseWorld, 40f);
				if (near.Count > 0) {
					player.GetModPlayer<RelicBladePlayer>().eyeCooldown = 180;
					Vector2 eye = player.Center + new Vector2(0f, -140f);
					for (int i = 0; i < 20; i++) Dust.NewDustPerfect(eye + Main.rand.NextVector2Circular(30f, 30f), DustID.Vortex, Vector2.Zero, 0, default, 1.5f).noGravity = true;
					Beam(player, eye, near[0].Center + (near[0].Center - eye).SafeNormalize(Vector2.UnitY) * 300f, damage * 3 / 2, W5Style.Lunar, 30);
					Shake(player, 6f);
				}
			}
		}

		void Vow(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 aim, int damage, float knockback) {
			vowCooldown = 180;
			Projectile.NewProjectile(source, player.MountedCenter, aim, ModContent.ProjectileType<OathSwing>(), damage * 3 / 2, knockback * 1.5f, player.whoAmI, 3);
			Later(player, 36, () => {
				Burst(player, player.Center, 9f, damage * 2, W5Style.Light);
				Shake(player, 8f);
				for (int i = 0; i < 40; i++) Dust.NewDustPerfect(player.Center, DustID.GoldFlame, Main.rand.NextVector2CircularEdge(12f, 12f), 0, default, 2f).noGravity = true;
				if (Has(Trophy.Burrowmother)) {
					foreach (NPC n in Near(player.Center, 12f)) {
						if (!n.boss) n.velocity += (player.Center - n.Center).SafeNormalize(Vector2.Zero) * 10f * Math.Max(0.3f, n.knockBackResist);
					}
				}
				if (Has(Trophy.Deerclops)) {
					for (int i = 1; i <= 4; i++) {
						for (int d = -1; d <= 1; d += 2) {
							Vector2 at = player.Bottom + new Vector2(d * i * 64f, 0f);
							int k = i;
							Later(player, k * 6, () => Beam(player, at + new Vector2(0f, 40f), at - new Vector2(0f, 120f), damage, W5Style.Void));
						}
					}
				}
				if (Has(Trophy.Sovereign)) {
					for (int i = 0; i < 6; i++) {
						Vector2 at = player.Center + new Vector2(-300f + i * 120f, 0f);
						Beam(player, at - new Vector2(Main.rand.NextFloat(-60f, 60f), 700f), at + new Vector2(0f, 80f), damage, W5Style.Sand, 20);
					}
				}
				if (Has(Trophy.DukeFishron)) {
					Projectile t = Projectile.NewProjectileDirect(Fx(player), player.Center + aim * 80f, aim * 1.5f, ModContent.ProjectileType<CardTornado>(), damage / 3, 0f, player.whoAmI, (int)W5Style.Water);
					t.timeLeft = 180;
					t.DamageType = Item.DamageType;
				}
			});
		}

		static void Shake(Player p, float strength) {
			if (p.whoAmI == Main.myPlayer) Main.instance.CameraModifiers.Add(new PunchCameraModifier(p.Center, Main.rand.NextVector2Unit(), strength, 8f, 14, 900f, "Relic"));
		}

		// ------------------------------------------------------------------ hits

		public override void ModifyRelicHit(Player player, NPC target, ref NPC.HitModifiers m, Projectile proj) {
			if (Has(Trophy.Rootwarden) && player.velocity.LengthSquared() < 0.01f) m.FinalDamage *= 1.15f;
			if (Has(Trophy.Lanternkeeper) && (target.HasBuff(BuffID.OnFire) || target.HasBuff(BuffID.OnFire3))) m.FinalDamage *= 1.2f;
			if (Has(Trophy.Cantor) && (player.wet || Main.raining && player.ZoneOverworldHeight)) m.FinalDamage *= 1.25f;
		}

		public override void OnRelicHit(Player player, NPC target, NPC.HitInfo hit, int damageDone, Projectile proj) {
			int dmg = hit.Damage;
			hits++;
			rhythmTimer = 120;
			if (Has(Trophy.Clockwork)) rhythm = Math.Min(15, rhythm + 1);
			bool swing = proj != null && proj.type == ModContent.ProjectileType<OathSwing>();
			if (proj != null && proj.ai[2] == 1 && !target.boss) target.AddBuff(BuffID.Confused, 120);

			if (Has(Trophy.EyeOfCthulhu)) {
				int m = (marks.TryGetValue(target.whoAmI, out int v) ? v : 0) + 1;
				if (m >= 3) {
					marks.Remove(target.whoAmI);
					for (int i = 0; i < 16; i++) Dust.NewDustPerfect(target.Center, DustID.Blood, Main.rand.NextVector2CircularEdge(6f, 6f), 0, default, 1.6f);
					Burst(player, target.Center, 4f, dmg / 2, W5Style.Fire);
				}
				else marks[target.whoAmI] = m;
			}
			if (Has(Trophy.Gloomcap) && hits % 3 == 0) {
				Projectile f = Projectile.NewProjectileDirect(Fx(player), target.Center, Vector2.Zero, ModContent.ProjectileType<CardField>(), 0, 0f, player.whoAmI, (int)CardField.Kind.Damage, 56f, Math.Max(1, dmg / 10));
				f.timeLeft = 120;
			}
			if (Has(Trophy.Lanternkeeper) && (target.HasBuff(BuffID.OnFire) || target.HasBuff(BuffID.OnFire3))) {
				foreach (NPC n in Near(target.Center, 5f)) n.AddBuff(BuffID.OnFire, 180);
			}
			if (Has(Trophy.QueenBee) && hits % 2 == 0) {
				int b = Projectile.NewProjectile(Fx(player), target.Center, Main.rand.NextVector2Circular(4f, 4f), ProjectileID.Bee, Math.Max(1, dmg / 4), 0f, player.whoAmI);
				Main.projectile[b].DamageType = Item.DamageType;
			}
			if (Has(Trophy.Skeletron) && hits % 3 == 0) {
				Projectile o = Projectile.NewProjectileDirect(Fx(player), player.Center, Vector2.Zero, ModContent.ProjectileType<CardOrbiter>(), dmg / 2, 3f, player.whoAmI, (int)W5Style.Bone, Main.rand.NextFloat(MathHelper.TwoPi), 80f);
				o.timeLeft = 180;
				o.DamageType = Item.DamageType;
			}
			if (Has(Trophy.Colossus) && swing) target.AddBuff(BuffID.BrokenArmor, 240);
			if (Has(Trophy.WallOfFlesh) && healThisSwing < 3 && player.statLife < player.statLifeMax2) {
				healThisSwing++;
				player.Heal(1);
			}
			if (Has(Trophy.Cantor) && (player.wet || Main.raining && player.ZoneOverworldHeight)) target.AddBuff(BuffID.Wet, 240);
			if (Has(Trophy.Destroyer) && hits % 3 == 0) Beam(player, target.Center + new Vector2(Main.rand.NextFloat(-80f, 80f), -420f), target.Center, dmg * 3 / 10, W5Style.Fire);
			if (Has(Trophy.Retinazer) && hit.Crit) Beam(player, player.Center + new Vector2(0f, -10f), target.Center, dmg * 3 / 5, W5Style.Fire);
			if (Has(Trophy.Spazmatism)) target.AddBuff(BuffID.CursedInferno, 180);
			if (Has(Trophy.Rimeheart)) {
				if (target.HasBuff(ModContent.BuffType<Chilled>())) {
					int c = (chillHits.TryGetValue(target.whoAmI, out int v) ? v : 0) + 1;
					if (c >= 4) {
						chillHits.Remove(target.whoAmI);
						for (int i = 0; i < 20; i++) Dust.NewDustPerfect(target.Center, DustID.IceTorch, Main.rand.NextVector2CircularEdge(8f, 8f), 0, default, 2f).noGravity = true;
						Burst(player, target.Center, 4f, dmg * 4 / 5, W5Style.Ice);
						SoundEngine.PlaySound(SoundID.Item27, target.Center);
					}
					else chillHits[target.whoAmI] = c;
				}
				if (!target.boss) target.AddBuff(ModContent.BuffType<Chilled>(), 180);
			}
			if (Has(Trophy.Plantera) && Main.rand.NextBool(5)) Burst(player, target.Center, 3.5f, dmg * 2 / 5, W5Style.Leaf);
			if (Has(Trophy.Heartbloom) && bloomCooldown <= 0) {
				bloomCooldown = 300;
				Item.NewItem(Fx(player), target.Hitbox, ItemID.Heart);
			}
			if (Has(Trophy.Herald) && hits % 10 == 0) {
				Bolt(player, target.Center + new Vector2(Main.rand.NextFloat(-120f, 120f), -600f), target.Center, dmg, W5Style.Star, 3, 13f, 3f);
			}
		}

		public override void OnRelicKill(Player player, NPC target, int damageDone, Projectile proj) {
			if (Has(Trophy.EaterOfWorlds)) {
				for (int i = 0; i < 3; i++) Bolt(player, target.Center, target.Center + Main.rand.NextVector2CircularEdge(100f, 100f), damageDone * 2 / 5 + 5, W5Style.Spore, 1, 8f);
			}
			if (Has(Trophy.Archivist)) pages++;
			if (Has(Trophy.LunaticCultist)) {
				List<NPC> next = Near(target.Center, 30f, target.whoAmI);
				for (int i = 0; i < 2; i++) Bolt(player, player.Center + Main.rand.NextVector2CircularEdge(40f, 40f), next.Count > 0 ? next[0].Center : Main.MouseWorld, WeaponDamage(player) / 2, W5Style.Lunar, 1, 10f);
			}
		}

		// ------------------------------------------------------------------ passive

		public override void RelicUpdate(Player player, bool held) {
			if (vowCooldown > 0) vowCooldown--;
			if (eclipseTimer > 0) eclipseTimer--;
			if (bloomCooldown > 0) bloomCooldown--;
			if (lanceCooldown > 0) lanceCooldown--;
			if (reviveCooldown > 0) reviveCooldown--;
			if (rhythmTimer > 0 && --rhythmTimer == 0) rhythm = 0;
			if (!held) return;
			if (Has(Trophy.Colossus)) player.statDefense += 8;
			Lighting.AddLight(player.Center, 0.4f, 0.32f, 0.12f);
			if (Has(Trophy.Penumbra) && eclipseTimer <= 0 && Main.rand.NextBool(4)) {
				Dust.NewDustPerfect(player.Center + Main.rand.NextVector2Circular(20f, 30f), DustID.Shadowflame, Vector2.Zero).noGravity = true;
			}
		}

		public override void OnRelicHurt(Player player, Player.HurtInfo info, bool held) {
			if (held && Has(Trophy.Mirrin)) {
				countered = true;
				CombatText.NewText(player.Hitbox, new Color(200, 210, 255), "Counter!");
			}
		}

		public override bool RelicPreKill(Player player, bool held) {
			if (!held || !Has(Trophy.Unwritten) || reviveCooldown > 0) return true;
			reviveCooldown = 3600;
			player.statLife = player.statLifeMax2 / 2;
			player.SetImmuneTimeForAllTypes(120);
			for (int i = 0; i < 50; i++) Dust.NewDustPerfect(player.Center, DustID.GoldFlame, Main.rand.NextVector2CircularEdge(10f, 10f), 0, default, 2.2f).noGravity = true;
			CombatText.NewText(player.Hitbox, new Color(255, 240, 190), "The oath holds", true);
			return false;
		}
	}

	/// <summary>Per-player cooldowns shared between copies of the blade.</summary>
	public class RelicBladePlayer : ModPlayer
	{
		public int eyeCooldown;

		public override void PostUpdate() {
			if (eyeCooldown > 0) eyeCooldown--;
		}
	}

	/// <summary>
	/// The blade's swing, held in the hand. ai[0]: 0 down-slash, 1 up-slash, 2 thrust, 3 Vow spin. ai[1] = 1 for
	/// afterimages and mirrored slashes. ai[2] = 1 for an eclipse slash. velocity = aim (normalised).
	/// </summary>
	public class OathSwing : ModProjectile
	{
		public override string Texture => "NotOriginal/Content/Items/Relics/OathboundBlade";

		const int Trail = 8;
		readonly float[] old = new float[Trail];
		int Mode => (int)Projectile.ai[0];
		bool Ghost => Projectile.ai[1] == 1f;
		float Length => 76f * Projectile.scale;

		public override void SetDefaults() {
			Projectile.width = Projectile.height = 20;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Melee;
			Projectile.penetrate = -1;
			Projectile.tileCollide = false;
			Projectile.ownerHitCheck = true;
			Projectile.usesLocalNPCImmunity = true;
			Projectile.localNPCHitCooldown = -1;
			Projectile.timeLeft = 2;
		}

		int Duration => Mode == 3 ? 36 : Ghost ? 18 : Math.Max(10, Main.player[Projectile.owner].itemAnimationMax);

		float Angle(float t) {
			float aim = Projectile.velocity.ToRotation();
			int dir = Projectile.velocity.X >= 0f ? 1 : -1;
			float e = t < 0.5f ? 2f * t * t : 1f - (float)Math.Pow(-2f * t + 2f, 2) / 2f; // ease in-out
			return Mode switch {
				0 => aim + dir * MathHelper.Lerp(-1.9f, 1.5f, e),
				1 => aim + dir * MathHelper.Lerp(1.6f, -1.8f, e),
				2 => aim,
				_ => aim + dir * MathHelper.TwoPi * e,
			};
		}

		float Reach(float t) => Mode == 2 ? MathHelper.Lerp(0.55f, 1.35f, (float)Math.Sin(t * MathHelper.Pi)) : Mode == 3 ? 1.25f : 1f;

		public override void AI() {
			Player p = Main.player[Projectile.owner];
			if (Projectile.localAI[0] == 0f) {
				Projectile.timeLeft = Duration;
				Projectile.localAI[0] = 1f;
				for (int i = 0; i < Trail; i++) old[i] = Angle(0f);
				if (Mode == 2 && p.GetModPlayer<Common.Players.RelicPlayer>().Find(ModContent.ItemType<OathboundBlade>()) is OathboundBlade b && b.Has(Trophy.SkeletronPrime)) {
					Projectile.localNPCHitCooldown = 5; // the saw thrust hits again and again
				}
				Projectile.scale = p.GetAdjustedItemScale(p.HeldItem) * (Mode == 3 ? 1.2f : 1f);
			}
			float t = 1f - Projectile.timeLeft / (float)Duration;
			for (int i = Trail - 1; i > 0; i--) old[i] = old[i - 1];
			old[0] = Angle(t);
			Projectile.Center = p.MountedCenter;
			Projectile.rotation = old[0];
			if (!Ghost) {
				p.heldProj = Projectile.whoAmI;
				p.ChangeDir(Projectile.velocity.X >= 0f ? 1 : -1);
				p.itemRotation = (float)Math.Atan2(Math.Sin(old[0]) * p.direction, Math.Cos(old[0]) * p.direction);
				p.SetCompositeArmFront(true, Player.CompositeArmStretchAmount.Full, old[0] - MathHelper.PiOver2);
			}
			Vector2 tip = p.MountedCenter + old[0].ToRotationVector2() * Length * Reach(t);
			Color c = Projectile.ai[2] == 1 ? new Color(150, 90, 255) : new Color(255, 210, 120);
			Lighting.AddLight(tip, c.ToVector3() * 0.6f);
			if (Main.rand.NextBool(Ghost ? 3 : 1)) {
				Dust d = Dust.NewDustPerfect(tip, Projectile.ai[2] == 1 ? DustID.Shadowflame : DustID.GoldFlame, old[0].ToRotationVector2().RotatedBy(MathHelper.PiOver2) * 2f, 0, default, 1.3f);
				d.noGravity = true;
			}
		}

		public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox) {
			float t = 1f - Projectile.timeLeft / (float)Duration;
			Vector2 start = Main.player[Projectile.owner].MountedCenter;
			Vector2 end = start + Projectile.rotation.ToRotationVector2() * Length * Reach(t);
			float point = 0f;
			return Collision.CheckAABBvLineCollision(targetHitbox.TopLeft(), targetHitbox.Size(), start, end, 26f * Projectile.scale, ref point);
		}

		public override void CutTiles() {
			Vector2 start = Main.player[Projectile.owner].MountedCenter;
			Utils.PlotTileLine(start, start + Projectile.rotation.ToRotationVector2() * Length, 26f, DelegateMethods.CutTiles);
		}

		public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers) {
			modifiers.HitDirectionOverride = Math.Sign(target.Center.X - Main.player[Projectile.owner].Center.X);
		}

		public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) {
			for (int i = 0; i < 8; i++) {
				Dust.NewDustPerfect(target.Center, DustID.GoldFlame, Main.rand.NextVector2CircularEdge(5f, 5f), 0, default, 1.4f).noGravity = true;
			}
		}

		public override bool PreDraw(ref Color lightColor) {
			Texture2D tex = TextureAssets.Projectile[Type].Value;
			Player p = Main.player[Projectile.owner];
			float t = 1f - Projectile.timeLeft / (float)Duration;
			Vector2 origin = new Vector2(0f, tex.Height);
			float alpha = Ghost ? 0.45f : 1f;
			Color glowC = Projectile.ai[2] == 1 ? new Color(150, 90, 255, 0) : new Color(255, 200, 110, 0);
			// afterimage arc
			for (int i = Trail - 1; i >= 1; i--) {
				float fade = (1f - i / (float)Trail) * 0.5f * alpha;
				Main.EntitySpriteDraw(tex, p.MountedCenter - Main.screenPosition, null, glowC * fade, old[i] + MathHelper.PiOver4, origin, Projectile.scale * Reach(t) * 1.05f, SpriteEffects.None);
			}
			// glow then the blade
			Main.EntitySpriteDraw(tex, p.MountedCenter - Main.screenPosition, null, glowC * 0.6f * alpha, old[0] + MathHelper.PiOver4, origin, Projectile.scale * Reach(t) * 1.12f, SpriteEffects.None);
			Main.EntitySpriteDraw(tex, p.MountedCenter - Main.screenPosition, null, Color.White * alpha, old[0] + MathHelper.PiOver4, origin, Projectile.scale * Reach(t), SpriteEffects.None);
			return false;
		}
	}

	/// <summary>The thrust's oath wave. ai[0]: 0 oath (gold), 1 sand crescent (slows), 2 tome blast. localAI[1] = 1: bursts at the end.</summary>
	public class OathWave : ModProjectile
	{
		public override void SetDefaults() {
			Projectile.width = Projectile.height = 40;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Melee;
			Projectile.penetrate = 4;
			Projectile.tileCollide = false;
			Projectile.timeLeft = 30;
			Projectile.usesLocalNPCImmunity = true;
			Projectile.localNPCHitCooldown = -1;
			Projectile.alpha = 0;
		}

		Color C => Projectile.ai[0] switch { 1 => new Color(240, 200, 120, 0), 2 => new Color(140, 110, 255, 0), _ => new Color(255, 220, 140, 0) };

		public override void AI() {
			Projectile.rotation = Projectile.velocity.ToRotation();
			Projectile.velocity *= 0.97f;
			Lighting.AddLight(Projectile.Center, C.ToVector3() * 0.7f);
			if (Main.rand.NextBool(2)) {
				Dust.NewDustPerfect(Projectile.Center + Main.rand.NextVector2Circular(14f, 14f), Projectile.ai[0] == 1 ? DustID.Sand : Projectile.ai[0] == 2 ? DustID.Shadowflame : DustID.GoldFlame, -Projectile.velocity * 0.2f).noGravity = true;
			}
		}

		public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) {
			if (Projectile.ai[0] == 1 && !target.boss) target.AddBuff(BuffID.Slow, 120);
		}

		public override void OnKill(int timeLeft) {
			if (Projectile.localAI[1] == 1f && Projectile.owner == Main.myPlayer) {
				W5.Burst(Main.player[Projectile.owner].GetSource_Misc("Relic"), Projectile.Center, 72f, Projectile.damage, 5f, Projectile.owner, W5Style.Light, DamageClass.Melee);
			}
		}

		public override bool PreDraw(ref Color lightColor) {
			Texture2D tex = TextureAssets.Projectile[Type].Value;
			Vector2 origin = tex.Size() / 2f;
			float fade = Math.Min(1f, Projectile.timeLeft / 10f);
			for (int i = 3; i >= 0; i--) {
				Vector2 at = Projectile.Center - Projectile.velocity * i * 1.5f - Main.screenPosition;
				Main.EntitySpriteDraw(tex, at, null, C * (0.35f * fade * (1f - i / 4f)), Projectile.rotation, origin, Projectile.scale * (1f + i * 0.05f), SpriteEffects.None);
			}
			Main.EntitySpriteDraw(tex, Projectile.Center - Main.screenPosition, null, Color.White * fade, Projectile.rotation, origin, Projectile.scale, SpriteEffects.None);
			return false;
		}
	}
}
