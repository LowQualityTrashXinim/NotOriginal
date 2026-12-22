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
using NotOriginal.Common.GlobalProjectiles;
using NotOriginal.Common.Systems;
using NotOriginal.Common.Templates;
using NotOriginal.Common.Utilities;
using NotOriginal.Content.Buffs;
using NotOriginal.Content.Projectiles;

namespace NotOriginal.Content.Items.Relics
{
	/// <summary>
	/// Ranged relic. Hold to draw (three levels: one arrow, two arrows, then a piercing Horizon Shot); right-click marks
	/// the enemy nearest the cursor for 10s, and arrows curve toward it. Every effect below is switched on by its trophy.
	/// </summary>
	public class HorizonBow : RelicWeapon
	{
		public int mark = -1, markTime, shots, arrowsFired;
		int visionTimer, petalCooldown, handCooldown;
		readonly Dictionary<int, int> records = new Dictionary<int, int>(), bossStacks = new Dictionary<int, int>();

		public override void SetDefaults() {
			Item.width = 30;
			Item.height = 60;
			Item.damage = 13;
			Item.DamageType = DamageClass.Ranged;
			Item.knockBack = 3f;
			Item.useTime = Item.useAnimation = 20;
			Item.useStyle = ItemUseStyleID.Shoot;
			Item.noMelee = true;
			Item.noUseGraphic = true;
			Item.channel = true;
			Item.useAmmo = AmmoID.Arrow;
			Item.shoot = ModContent.ProjectileType<HorizonDraw>();
			Item.shootSpeed = 12f;
			Item.rare = ItemRarityID.Expert;
			Item.value = Item.sellPrice(gold: 10);
		}

		public override bool AltFunctionUse(Player player) => true;

		public override bool CanUseItem(Player player) {
			if (player.altFunctionUse == 2) {
				Item.channel = false;
				Item.useTime = Item.useAnimation = 30;
				return true;
			}
			Item.channel = true;
			Item.useTime = Item.useAnimation = 20;
			return player.ownedProjectileCounts[ModContent.ProjectileType<HorizonDraw>()] == 0;
		}

		public override bool CanConsumeAmmo(Item ammo, Player player) => false; // ammo is used when the arrow is loosed

		public override void ModifyWeaponCrit(Player player, ref float crit) {
			base.ModifyWeaponCrit(player, ref crit);
			if (Has(Trophy.Original)) crit += Count;
		}

		public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback) {
			if (player.altFunctionUse == 2) {
				Mark(player);
				return false;
			}
			Projectile.NewProjectile(source, player.MountedCenter, velocity, ModContent.ProjectileType<HorizonDraw>(), damage, knockback, player.whoAmI);
			return false;
		}

		void Mark(Player player) {
			List<NPC> near = Near(Main.MouseWorld, 25f);
			if (near.Count == 0) return;
			mark = near[0].whoAmI;
			markTime = 600;
			SoundEngine.PlaySound(SoundID.Item29 with { Pitch = 0.4f }, near[0].Center);
			for (int i = 0; i < 24; i++) Dust.NewDustPerfect(near[0].Center, DustID.GoldFlame, Main.rand.NextVector2CircularEdge(7f, 7f), 0, default, 1.6f).noGravity = true;
			if (Has(Trophy.Retinazer)) {
				for (int i = 0; i < 3; i++) {
					NPC t = near[0];
					Later(player, i * 8, () => { if (t.active) Beam(player, player.Center, t.Center, WeaponDamage(player) * 3 / 4, W5Style.Fire); });
				}
			}
		}

		public NPC Marked => mark >= 0 && markTime > 0 && Main.npc[mark].active && Main.npc[mark].CanBeChasedBy() ? Main.npc[mark] : null;

		/// <summary>Ticks per draw level.</summary>
		public float DrawTime(Player p) {
			float t = 28f / (1f + 0.005f * Count);
			if (Has(Trophy.Clockwork)) t *= 0.75f;
			if (Has(Trophy.Rootwarden) && p.velocity.LengthSquared() < 0.01f) t *= 0.7f;
			return t;
		}

		/// <summary>Called by HorizonDraw when the string is released.</summary>
		public void Loose(Player p, IEntitySource src, Vector2 aim, int level, bool overdraw, bool perfect, int damage, float kb) {
			if (!p.PickAmmo(Item, out int arrow, out float speed, out int ammoDamage, out float ammoKb, out _, false)) return;
			damage = ammoDamage;
			kb = ammoKb;
			speed = Math.Max(speed, 12f);
			shots++;
			bool wet = Has(Trophy.Cantor) && (p.wet || Main.raining && p.ZoneOverworldHeight);
			if (wet) {
				speed *= 1.5f;
				damage = damage * 6 / 5;
			}
			if (perfect) {
				damage = damage * 3 / 2;
				CombatText.NewText(p.Hitbox, new Color(255, 240, 160), "Perfect");
			}
			SoundEngine.PlaySound(level == 2 ? SoundID.Item5 with { Pitch = -0.3f, Volume = 1.2f } : SoundID.Item5, p.Center);
			if (overdraw && Has(Trophy.WallOfFlesh)) {
				Vector2 end = p.MountedCenter + aim * 1400f;
				Projectile laser = Beam(p, p.MountedCenter, end, damage * 5 / 2, W5Style.Fire, 24);
				laser.penetrate = -1;
				Shake(p, 7f);
				return;
			}
			if (level == 2) {
				Projectile h = Projectile.NewProjectileDirect(src, p.MountedCenter, aim * speed * 1.4f, ModContent.ProjectileType<HorizonArrow>(), damage * 2, kb * 1.5f, p.whoAmI);
				Setup(p, h, true, perfect);
				Shake(p, 3f);
				if (Has(Trophy.Golem)) {
					Projectile fist = Bolt(p, p.MountedCenter, p.MountedCenter + aim * 100f, damage * 3 / 2, W5Style.Brass, 0, 13f, 2f);
					fist.knockBack = 16f;
					fist.scale = 1.6f;
				}
				return;
			}
			int count = level == 1 ? (Has(Trophy.EaterOfWorlds) ? 3 : 2) : 1;
			for (int i = 0; i < count; i++) {
				float spread = count == 1 ? 0f : (i - (count - 1) / 2f) * 0.08f;
				Projectile a = Projectile.NewProjectileDirect(src, p.MountedCenter, aim.RotatedBy(spread) * speed, arrow, damage, kb, p.whoAmI);
				Setup(p, a, false, perfect);
			}
			if (Has(Trophy.Skeletron) && shots % 5 == 0) Bolt(p, p.MountedCenter, Main.MouseWorld, damage * 3 / 5, W5Style.Bone, 1, 9f);
			if (Has(Trophy.SkeletronPrime) && shots % 3 == 0) Bolt(p, p.MountedCenter, p.MountedCenter + aim * 100f - new Vector2(0f, 30f), damage, W5Style.Steel, 2, speed * 0.8f, 3f);
			if (Has(Trophy.Mimesis) && Main.rand.NextBool(5)) {
				NPC t = Marked ?? (Near(Main.MouseWorld, 30f) is var n && n.Count > 0 ? n[0] : null);
				if (t != null) {
					Vector2 from = t.Center + (t.Center - p.Center).SafeNormalize(Vector2.UnitX) * 160f;
					Projectile m = Projectile.NewProjectileDirect(Fx(p), from, (t.Center - from).SafeNormalize(Vector2.UnitX) * speed, arrow, damage, kb, p.whoAmI);
					m.noDropItem = true;
					for (int i = 0; i < 12; i++) Dust.NewDustPerfect(from, DustID.SilverFlame, Main.rand.NextVector2Circular(3f, 3f)).noGravity = true;
				}
			}
		}

		void Setup(Player p, Projectile a, bool full, bool perfect) {
			arrowsFired++;
			a.noDropItem = true;
			RelicShot s = a.GetGlobalProjectile<RelicShot>();
			s.bow = true;
			s.full = full;
			s.perfect = perfect;
			s.star = Has(Trophy.Herald) && arrowsFired % 8 == 0;
			if (Has(Trophy.Destroyer) && a.penetrate > 0) {
				a.penetrate += 2;
				a.usesLocalNPCImmunity = true;
				a.localNPCHitCooldown = 10;
			}
			if (Has(Trophy.KingSlime) && full) s.bounces = 2;
			if (Has(Trophy.Penumbra) && !Main.dayTime) a.tileCollide = false;
		}

		static void Shake(Player p, float s) {
			if (p.whoAmI == Main.myPlayer) Main.instance.CameraModifiers.Add(new PunchCameraModifier(p.Center, Main.rand.NextVector2Unit(), s, 8f, 12, 900f, "Relic"));
		}

		// ------------------------------------------------------------------ hits

		public override void ModifyRelicHit(Player player, NPC target, ref NPC.HitModifiers m, Projectile proj) {
			if (proj != null && proj.TryGetGlobalProjectile(out RelicShot s) && s.perfect) m.SetCrit();
			if (Has(Trophy.Lanternkeeper) && (target.HasBuff(BuffID.OnFire) || target.HasBuff(BuffID.OnFire3))) m.FinalDamage *= 1.1f;
			if (Has(Trophy.Archivist) && records.TryGetValue(target.type, out int r)) m.FinalDamage *= 1f + Math.Min(25, r) * 0.01f;
			if (Has(Trophy.Colossus) && target.boss && bossStacks.TryGetValue(target.whoAmI, out int b)) m.FinalDamage *= 1f + b * 0.02f;
		}

		public override void OnRelicHit(Player player, NPC target, NPC.HitInfo hit, int damageDone, Projectile proj) {
			int dmg = hit.Damage;
			bool full = proj != null && proj.TryGetGlobalProjectile(out RelicShot s) && s.full;
			bool marked = target.whoAmI == mark && markTime > 0;
			if (marked && Has(Trophy.EyeOfCthulhu)) {
				List<NPC> other = Near(target.Center, 25f, target.whoAmI);
				if (other.Count > 0) Bolt(player, target.Center, other[0].Center, dmg * 7 / 20, W5Style.Fire, 1, 9f);
			}
			if (marked && Has(Trophy.Deerclops) && handCooldown <= 0) {
				handCooldown = 30;
				Beam(player, target.Bottom + new Vector2(0f, 60f), target.Center - new Vector2(0f, 60f), dmg / 2, W5Style.Void);
			}
			if (marked && Has(Trophy.Heartbloom) && petalCooldown <= 0) {
				petalCooldown = 60;
				player.Heal(3);
				for (int i = 0; i < 8; i++) Dust.NewDustPerfect(target.Center, DustID.PinkFairy, Main.rand.NextVector2Circular(4f, 4f)).noGravity = true;
			}
			if (Has(Trophy.BrainOfCthulhu) && !target.boss && Main.rand.NextBool(4)) target.AddBuff(BuffID.Confused, 120);
			if (Has(Trophy.Lanternkeeper)) target.AddBuff(BuffID.OnFire, 240);
			if (Has(Trophy.Spazmatism)) target.AddBuff(BuffID.CursedInferno, 180);
			if (Has(Trophy.Rimeheart)) {
				if (full && target.HasBuff(ModContent.BuffType<Chilled>()) && !target.boss) {
					target.GetGlobalNPC<CardNPC>().root = Math.Max(target.GetGlobalNPC<CardNPC>().root, 60);
					for (int i = 0; i < 14; i++) Dust.NewDustPerfect(target.Center, DustID.IceTorch, Main.rand.NextVector2CircularEdge(5f, 5f), 0, default, 1.6f).noGravity = true;
				}
				if (!target.boss) target.AddBuff(ModContent.BuffType<Chilled>(), 180);
			}
			if (Has(Trophy.Colossus) && target.boss) bossStacks[target.whoAmI] = Math.Min(10, (bossStacks.TryGetValue(target.whoAmI, out int b) ? b : 0) + 1);
			if (Has(Trophy.DukeFishron) && proj != null) {
				Vector2 at = target.Center;
				int pop = dmg * 3 / 10;
				Later(player, 60, () => Burst(player, at, 3f, pop, W5Style.Water));
			}
			if (full) {
				if (Has(Trophy.QueenSlime)) {
					for (int i = 0; i < 4; i++) Bolt(player, target.Center, target.Center + new Vector2(1f, 0f).RotatedBy(MathHelper.PiOver2 * i + 0.4f) * 80f, dmg / 4, W5Style.Petal, 0, 10f);
				}
				if (Has(Trophy.Refractor)) {
					List<NPC> other = Near(target.Center, 25f, target.whoAmI);
					if (other.Count > 0) Beam(player, target.Center, other[0].Center, dmg * 3 / 5, W5Style.Light);
				}
				if (Has(Trophy.Cinderbell)) {
					Burst(player, target.Center, 5f, dmg * 3 / 5, W5Style.Brass);
					SoundEngine.PlaySound(SoundID.Item35 with { Pitch = -0.4f }, target.Center);
				}
				if (Has(Trophy.MoonLord) && proj != null && proj.localAI[2] == 0f) {
					proj.localAI[2] = 1f;
					for (int i = 0; i < 5; i++) {
						Vector2 from = target.Center + new Vector2(0f, -1f).RotatedBy((i - 2) * 0.5f) * 260f;
						Projectile ph = Bolt(player, from, target.Center, dmg / 2, W5Style.Lunar, 3, 4f);
						ph.timeLeft = 90;
					}
				}
			}
		}

		public override void OnRelicKill(Player player, NPC target, int damageDone, Projectile proj) {
			if (Has(Trophy.Archivist)) records[target.type] = (records.TryGetValue(target.type, out int r) ? r : 0) + 1;
			if (Has(Trophy.Gloomcap)) {
				foreach (NPC n in Near(target.Center, 5f)) n.AddBuff(BuffID.Poisoned, 300);
				for (int i = 0; i < 20; i++) Dust.NewDustPerfect(target.Center, DustID.GlowingMushroom, Main.rand.NextVector2Circular(5f, 5f), 0, default, 1.4f).noGravity = true;
			}
			if (Has(Trophy.Unwritten) && target.whoAmI == mark) {
				int boom = Math.Min(target.lifeMax, WeaponDamage(player) * 5);
				Burst(player, target.Center, 8f, boom, W5Style.Light);
				Shake(player, 6f);
				mark = -1;
			}
		}

		public override void RelicUpdate(Player player, bool held) {
			if (markTime > 0) markTime--;
			if (petalCooldown > 0) petalCooldown--;
			if (handCooldown > 0) handCooldown--;
			NPC m = Marked;
			if (m == null) return;
			if (Main.rand.NextBool(3)) Dust.NewDustPerfect(m.Top + new Vector2(Main.rand.NextFloat(-10f, 10f), -6f), DustID.GoldFlame, new Vector2(0f, -1f)).noGravity = true;
			if (Has(Trophy.LunaticCultist) && ++visionTimer >= 60 && player.whoAmI == Main.myPlayer) {
				visionTimer = 0;
				Vector2 from = player.Center + new Vector2(player.direction * -40f, -60f);
				Bolt(player, from, m.Center, WeaponDamage(player) * 2 / 5, W5Style.Lunar, 1, 12f);
			}
		}
	}

	/// <summary>Per-arrow state for the Horizon Bow (bounces, homing, landing effects).</summary>
	public class RelicShot : GlobalProjectile
	{
		public override bool InstancePerEntity => true;
		public bool bow, full, perfect, star, hit, landed;
		public int bounces;

		HorizonBow Bow(Projectile p) => p.owner >= 0 && p.owner < Main.maxPlayers ? Main.player[p.owner].GetModPlayer<Common.Players.RelicPlayer>().Find(ModContent.ItemType<HorizonBow>()) as HorizonBow : null;

		public override void AI(Projectile projectile) {
			if (!bow) return;
			HorizonBow b = Bow(projectile);
			if (b == null) return;
			NPC target = b.Marked;
			float strength = b.Has(Trophy.Cartographer) ? 0.14f : 0.035f;
			if (target == null && b.Has(Trophy.Matriarch)) {
				List<NPC> near = Common.Players.SpellGearPlayer.Near(Main.MouseWorld, 10f);
				target = near.Count > 0 ? near[0] : null;
				strength = 0.04f;
			}
			if (target != null && (b.Has(Trophy.Cartographer) || projectile.Distance(target.Center) < 600f)) {
				float speed = projectile.velocity.Length();
				projectile.velocity = Vector2.Lerp(projectile.velocity, (target.Center - projectile.Center).SafeNormalize(Vector2.Zero) * speed, strength);
			}
			if (Main.rand.NextBool(3)) Dust.NewDustPerfect(projectile.Center, full ? DustID.GoldFlame : DustID.YellowStarDust, -projectile.velocity * 0.1f, 0, default, full ? 1.3f : 0.8f).noGravity = true;
		}

		public override void OnHitNPC(Projectile projectile, NPC target, NPC.HitInfo hit, int damageDone) {
			if (bow) this.hit = true;
		}

		public override bool OnTileCollide(Projectile projectile, Vector2 oldVelocity) {
			if (!bow) return true;
			if (bounces > 0) {
				bounces--;
				if (projectile.velocity.X != oldVelocity.X) projectile.velocity.X = -oldVelocity.X;
				if (projectile.velocity.Y != oldVelocity.Y) projectile.velocity.Y = -oldVelocity.Y;
				return false;
			}
			Land(projectile);
			return true;
		}

		void Land(Projectile p) {
			if (landed || p.owner != Main.myPlayer) return;
			landed = true;
			HorizonBow b = Bow(p);
			if (b == null) return;
			Player pl = Main.player[p.owner];
			IEntitySource src = pl.GetSource_Misc("Relic");
			if (b.Has(Trophy.Burrowmother)) W5.Burst(src, p.Center, 48f, Math.Max(1, p.damage * 2 / 5), 3f, p.owner, W5Style.Sand, DamageClass.Ranged);
			if (b.Has(Trophy.Plantera)) {
				Projectile f = Projectile.NewProjectileDirect(src, p.Center, Vector2.Zero, ModContent.ProjectileType<CardField>(), 0, 0f, p.owner, (int)CardField.Kind.Damage, 64f, Math.Max(1, p.damage / 5));
				f.timeLeft = 180;
			}
			if (star) {
				for (int i = -1; i <= 1; i++) {
					Vector2 at = p.Center + new Vector2(i * 50f, 0f);
					Projectile s = Projectile.NewProjectileDirect(src, at - new Vector2(Main.rand.NextFloat(-40f, 40f), 600f), new Vector2(0f, 13f), ModContent.ProjectileType<CardBolt>(), Math.Max(1, p.damage), 2f, p.owner, (int)W5Style.Star, 3, 48f);
					s.tileCollide = false;
					s.timeLeft = 50;
				}
			}
		}

		public override void OnKill(Projectile projectile, int timeLeft) {
			if (!bow || projectile.owner != Main.myPlayer) return;
			HorizonBow b = Bow(projectile);
			if (b == null) return;
			if (!hit && b.Has(Trophy.QueenBee)) {
				int bee = Projectile.NewProjectile(Main.player[projectile.owner].GetSource_Misc("Relic"), projectile.Center, Main.rand.NextVector2Circular(3f, 3f), ProjectileID.Bee, Math.Max(1, projectile.damage / 3), 0f, projectile.owner);
				Main.projectile[bee].DamageType = DamageClass.Ranged;
			}
			if (star && !landed) Land(projectile);
		}
	}

	/// <summary>Held bow while drawing. Draws through three levels; releasing looses the shot (see HorizonBow.Loose).</summary>
	public class HorizonDraw : ModProjectile
	{
		public override string Texture => "NotOriginal/Content/Items/Relics/HorizonBow";
		ref float Charge => ref Projectile.ai[0];
		ref float FullFor => ref Projectile.ai[1];

		public override void SetDefaults() {
			Projectile.width = Projectile.height = 20;
			Projectile.friendly = false;
			Projectile.tileCollide = false;
			Projectile.penetrate = -1;
			Projectile.timeLeft = 2;
			Projectile.DamageType = DamageClass.Ranged;
		}

		public override void AI() {
			Player p = Main.player[Projectile.owner];
			HorizonBow bow = p.GetModPlayer<Common.Players.RelicPlayer>().Find(ModContent.ItemType<HorizonBow>()) as HorizonBow;
			if (bow == null || p.dead || p.HeldItem.type != ModContent.ItemType<HorizonBow>()) {
				Projectile.Kill();
				return;
			}
			Vector2 aim = (Main.MouseWorld - p.MountedCenter).SafeNormalize(Vector2.UnitX * p.direction);
			if (Projectile.owner == Main.myPlayer) {
				Projectile.velocity = aim;
				Projectile.netUpdate = true;
			}
			Projectile.Center = p.MountedCenter + Projectile.velocity * 14f;
			Projectile.rotation = Projectile.velocity.ToRotation();
			p.heldProj = Projectile.whoAmI;
			p.ChangeDir(Projectile.velocity.X >= 0f ? 1 : -1);
			p.itemTime = p.itemAnimation = 2;
			p.itemRotation = (float)Math.Atan2(Projectile.velocity.Y * p.direction, Projectile.velocity.X * p.direction);
			float per = bow.DrawTime(p);
			int levelBefore = Level(per);
			if (p.channel) {
				Charge++;
				if (Level(per) == 2) FullFor++;
				if (Level(per) > levelBefore) {
					SoundEngine.PlaySound(SoundID.MaxMana with { Pitch = Level(per) * 0.3f }, p.Center);
					for (int i = 0; i < 12 + 8 * Level(per); i++) Dust.NewDustPerfect(Projectile.Center, DustID.GoldFlame, Main.rand.NextVector2CircularEdge(3f + Level(per), 3f + Level(per))).noGravity = true;
				}
				if (Level(per) == 2) {
					Lighting.AddLight(Projectile.Center, 0.8f, 0.65f, 0.3f);
					if (Main.rand.NextBool(2)) Dust.NewDustPerfect(Projectile.Center + Main.rand.NextVector2Circular(20f, 20f), DustID.GoldFlame, (Projectile.Center - (Projectile.Center + Main.rand.NextVector2Circular(20f, 20f))) * 0.05f).noGravity = true;
				}
				Projectile.timeLeft = 2;
				return;
			}
			if (Projectile.owner == Main.myPlayer) {
				int level = Level(per);
				bool overdraw = FullFor >= 60f;
				bool perfect = bow.Has(Trophy.Mirrin) && level == 2 && FullFor <= 12f;
				bow.Loose(p, Projectile.GetSource_FromThis(), aim, level, overdraw, perfect, Projectile.damage, Projectile.knockBack);
			}
			Projectile.Kill();
		}

		int Level(float per) => Charge >= per * 3f ? 2 : Charge >= per * 1.5f ? 1 : 0;

		public override bool PreDraw(ref Color lightColor) {
			Texture2D tex = TextureAssets.Projectile[Type].Value;
			Player p = Main.player[Projectile.owner];
			HorizonBow bow = p.GetModPlayer<Common.Players.RelicPlayer>().Find(ModContent.ItemType<HorizonBow>()) as HorizonBow;
			float per = bow?.DrawTime(p) ?? 28f;
			float pull = Math.Min(1f, Charge / (per * 3f));
			Vector2 at = Projectile.Center - Main.screenPosition;
			SpriteEffects fx = Projectile.velocity.X < 0f ? SpriteEffects.FlipVertically : SpriteEffects.None;
			if (pull >= 1f) Main.EntitySpriteDraw(tex, at, null, new Color(255, 200, 110, 0) * 0.6f, Projectile.rotation, tex.Size() / 2f, 1.12f, fx);
			Main.EntitySpriteDraw(tex, at, null, lightColor, Projectile.rotation, tex.Size() / 2f, 1f, fx);
			// the string and a glowing arrow
			Vector2 up = (Projectile.rotation - MathHelper.PiOver2).ToRotationVector2() * tex.Height * 0.45f;
			Vector2 back = -Projectile.velocity * (6f + 14f * pull);
			Color s = Color.Lerp(new Color(230, 220, 200), new Color(255, 210, 120), pull);
			DrawLine(at + up - Projectile.velocity * 6f, at + back, s);
			DrawLine(at - up - Projectile.velocity * 6f, at + back, s);
			DrawLine(at + back, at + back + Projectile.velocity * 34f, Color.Lerp(Color.White, new Color(255, 200, 100), pull) * (0.6f + 0.4f * pull));
			return false;
		}

		static void DrawLine(Vector2 a, Vector2 b, Color c) {
			Vector2 d = b - a;
			Main.EntitySpriteDraw(TextureAssets.MagicPixel.Value, a, new Rectangle(0, 0, 1, 1), c, d.ToRotation(), Vector2.Zero, new Vector2(d.Length(), 2f), SpriteEffects.None);
		}
	}

	/// <summary>The Horizon Shot: a fast golden arrow that pierces everything and leaves a light trail.</summary>
	public class HorizonArrow : ModProjectile
	{
		readonly List<Vector2> trail = new List<Vector2>();
		Vector2 start;

		public override void SetDefaults() {
			Projectile.width = Projectile.height = 12;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Ranged;
			Projectile.penetrate = -1;
			Projectile.arrow = true;
			Projectile.extraUpdates = 2;
			Projectile.timeLeft = 300;
			Projectile.usesLocalNPCImmunity = true;
			Projectile.localNPCHitCooldown = -1;
		}

		public override void AI() {
			if (Projectile.localAI[0] == 0f) {
				Projectile.localAI[0] = 1f;
				start = Projectile.Center;
			}
			Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2;
			trail.Add(Projectile.Center);
			if (trail.Count > 24) trail.RemoveAt(0);
			Lighting.AddLight(Projectile.Center, 0.9f, 0.75f, 0.35f);
			if (Main.rand.NextBool(2)) Dust.NewDustPerfect(Projectile.Center, DustID.GoldFlame, Main.rand.NextVector2Circular(1.5f, 1.5f), 0, default, 1.3f).noGravity = true;
		}

		public override void OnKill(int timeLeft) {
			for (int i = 0; i < 20; i++) Dust.NewDustPerfect(Projectile.Center, DustID.GoldFlame, Main.rand.NextVector2CircularEdge(6f, 6f), 0, default, 1.6f).noGravity = true;
			if (Projectile.owner != Main.myPlayer) return;
			Player p = Main.player[Projectile.owner];
			if (p.GetModPlayer<Common.Players.RelicPlayer>().Find(ModContent.ItemType<HorizonBow>()) is not HorizonBow b) return;
			IEntitySource src = p.GetSource_Misc("Relic");
			Vector2 end = Projectile.Center, from = start;
			int dmg = Projectile.damage;
			if (b.Has(Trophy.EmpressOfLight)) {
				p.GetModPlayer<Common.Players.CardPlayer>().Delay(30, () => W5.Beam(src, from, end, Math.Max(1, dmg / 2), p.whoAmI, W5Style.Petal, DamageClass.Ranged, 24));
			}
			if (b.Has(Trophy.Sovereign)) {
				for (int i = 1; i <= 3; i++) {
					Vector2 at = Vector2.Lerp(from, end, i / 4f);
					p.GetModPlayer<Common.Players.CardPlayer>().Delay(i * 8, () => W5.Beam(src, at - new Vector2(0f, 600f), at + new Vector2(0f, 60f), Math.Max(1, dmg / 2), p.whoAmI, W5Style.Sand, DamageClass.Ranged, 18));
				}
			}
		}

		public override bool PreDraw(ref Color lightColor) {
			Texture2D tex = TextureAssets.Projectile[Type].Value;
			for (int i = 0; i < trail.Count; i++) {
				float f = i / (float)trail.Count;
				Main.EntitySpriteDraw(tex, trail[i] - Main.screenPosition, null, new Color(255, 200, 100, 0) * (f * 0.5f), Projectile.rotation, tex.Size() / 2f, 0.6f + 0.4f * f, SpriteEffects.None);
			}
			Main.EntitySpriteDraw(tex, Projectile.Center - Main.screenPosition, null, Color.White, Projectile.rotation, tex.Size() / 2f, 1f, SpriteEffects.None);
			return false;
		}
	}
}
