using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Systems;
using NotOriginal.Common.Templates;
using NotOriginal.Common.Utilities;

namespace NotOriginal.Content.Items.Relics
{
	/// <summary>
	/// Magic relic. Bolts cycle through three hues: green pierces, blue chills, pink seeks. Right-click raises an
	/// Aurora Curtain at the cursor for 5s (8s cooldown): it hurts enemies inside, and your bolts that pass through it
	/// are empowered (+30% damage) and split. Every effect below is switched on by its trophy.
	/// </summary>
	public class AuroraScepter : RelicWeapon
	{
		public int hue, bolts, curtainCooldown;
		int heartTimer;

		public static readonly Color[] Hues = { new Color(110, 255, 170), new Color(110, 190, 255), new Color(255, 130, 220) };

		int CurtainCooldown => Has(Trophy.Archivist) ? 300 : 480;

		public override void SetDefaults() {
			Item.width = 44;
			Item.height = 44;
			Item.damage = 14;
			Item.DamageType = DamageClass.Magic;
			Item.mana = 8;
			Item.knockBack = 2f;
			Item.useTime = Item.useAnimation = 22;
			Item.useStyle = ItemUseStyleID.Shoot;
			Item.noMelee = true;
			Item.autoReuse = true;
			Item.shoot = ModContent.ProjectileType<AuroraBolt>();
			Item.shootSpeed = 9f;
			Item.UseSound = SoundID.Item43;
			Item.rare = ItemRarityID.Expert;
			Item.value = Item.sellPrice(gold: 10);
			Item.staff[Type] = true;
		}

		public override bool AltFunctionUse(Player player) => true;

		public override bool CanUseItem(Player player) {
			if (player.altFunctionUse == 2) {
				if (curtainCooldown > 0) return false;
				Item.mana = 40;
				Item.UseSound = SoundID.Item105;
				return true;
			}
			Item.mana = 8;
			Item.UseSound = SoundID.Item43;
			return true;
		}

		public override void ModifyManaCost(Player player, ref float reduce, ref float mult) {
			if (Has(Trophy.Sovereign)) reduce -= 0.15f;
			if (Has(Trophy.Rootwarden) && player.velocity.LengthSquared() < 0.01f && player.altFunctionUse != 2) mult *= 0.5f;
		}

		public override float UseSpeedMultiplier(Player player) => base.UseSpeedMultiplier(player) * (Has(Trophy.Clockwork) ? 1.1f : 1f);

		public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback) {
			if (player.altFunctionUse == 2) {
				RaiseCurtain(player, source, damage);
				return false;
			}
			if (Has(Trophy.Cartographer)) velocity *= 1.3f;
			bolts++;
			Cast(source, player, position, velocity, damage, knockback, hue);
			if (Has(Trophy.Skeletron) && bolts % 9 == 0) {
				for (int h = 0; h < 3; h++) if (h != hue) Cast(source, player, position, velocity.RotatedBy((h - 1) * 0.15f), damage, knockback, h);
			}
			if (Has(Trophy.Mimesis) && Main.rand.NextBool(7)) Cast(source, player, position, velocity.RotatedByRandom(0.1f), damage, knockback, hue);
			hue = (hue + 1) % 3;
			return false;
		}

		void Cast(IEntitySource src, Player p, Vector2 pos, Vector2 vel, int damage, float kb, int h) {
			Projectile b = Projectile.NewProjectileDirect(src, pos, vel, ModContent.ProjectileType<AuroraBolt>(), damage, kb, p.whoAmI, h);
			if (h == 0) b.penetrate = Has(Trophy.EaterOfWorlds) ? 5 : 3;
			if (Has(Trophy.Cartographer)) b.timeLeft = b.timeLeft * 13 / 10;
		}

		void RaiseCurtain(Player p, IEntitySource src, int damage) {
			curtainCooldown = CurtainCooldown;
			Vector2 at = Main.MouseWorld;
			int dmg = damage * 3 / 5;
			Projectile.NewProjectile(src, at, Vector2.Zero, ModContent.ProjectileType<AuroraCurtain>(), dmg, 0f, p.whoAmI);
			if (Has(Trophy.Mirrin)) Projectile.NewProjectile(src, new Vector2(2 * p.Center.X - at.X, at.Y), Vector2.Zero, ModContent.ProjectileType<AuroraCurtain>(), dmg, 0f, p.whoAmI);
			int wd = WeaponDamage(p);
			if (Has(Trophy.SkeletronPrime)) for (int i = -1; i <= 1; i += 2) Bolt(p, at, at + new Vector2(i, 0), wd / 2, W5Style.Steel, 9, 6f);
			if (Has(Trophy.DukeFishron)) Twister(p, at, Vector2.Zero, wd / 3, W5Style.Water);
			if (Has(Trophy.LunaticCultist)) for (int i = 0; i < 3; i++) Bolt(p, at, at + (MathHelper.TwoPi * i / 3).ToRotationVector2(), wd * 2 / 3, W5Style.Lunar, 1, 7f);
		}

		// ------------------------------------------------------------------ called by the projectiles

		public bool StrongHoming => Has(Trophy.EyeOfCthulhu);
		public bool AllHues(Player p) => Has(Trophy.EmpressOfLight) && Main.dayTime;
		public bool TallCurtain => Has(Trophy.WallOfFlesh);
		public bool LongCurtain => Has(Trophy.Lanternkeeper);
		public float EmpowerBonus => Has(Trophy.Original) ? 0.6f : 0.3f;

		/// <summary>A bolt passed through a curtain.</summary>
		public void Empower(Player p, Projectile bolt) {
			int dmg = WeaponDamage(p);
			int splits = Has(Trophy.QueenSlime) ? 4 : 2;
			for (int i = 0; i < splits; i++) {
				float off = MathHelper.Lerp(-0.5f, 0.5f, i / (float)(splits - 1));
				Projectile s = Bolt(p, bolt.Center, bolt.Center + bolt.velocity.RotatedBy(off), dmg / 3, i % 2 == 0 ? W5Style.Leaf : W5Style.Petal, 1, 9f);
				s.timeLeft = 60;
			}
			if (Has(Trophy.Refractor)) { NPC t = W5.ClosestExcept(bolt.Center, 500f, -1); if (t != null) Beam(p, bolt.Center, t.Center, dmg / 2, W5Style.Light); }
		}

		/// <summary>Every tick of a curtain's life.</summary>
		public void CurtainTick(Player p, Projectile c, Rectangle area) {
			int dmg = WeaponDamage(p);
			int t = (int)c.localAI[1]++;
			if (Has(Trophy.Burrowmother) || Has(Trophy.Rimeheart) || Has(Trophy.KingSlime)) {
				foreach (NPC n in Main.ActiveNPCs) {
					if (!n.CanBeChasedBy() || !n.Hitbox.Intersects(area)) continue;
					if (Has(Trophy.Burrowmother) && !n.boss) n.velocity.X += Math.Sign(c.Center.X - n.Center.X) * 0.3f;
					if (Has(Trophy.Rimeheart)) n.AddBuff(BuffID.Frostburn2, 60);
				}
			}
			bool inside = p.Hitbox.Intersects(area);
			if (inside && Has(Trophy.Colossus)) p.statDefense += 10;
			if (inside && Has(Trophy.Heartbloom) && heartTimer <= 0) { p.Heal(1); heartTimer = 60; }
			if (p.whoAmI != Main.myPlayer) return;
			NPC inArea = null;
			foreach (NPC n in Main.ActiveNPCs) if (n.CanBeChasedBy() && n.Hitbox.Intersects(area)) { inArea = n; break; }
			if (Has(Trophy.Cantor) && t % 60 == 30) { NPC n = W5.ClosestExcept(c.Center, 500f, -1); if (n != null) Bolt(p, c.Center, n.Center, dmg / 3, W5Style.Music, 1, 9f); }
			if (Has(Trophy.Destroyer) && t % 60 == 0 && inArea != null) Lightning(p, inArea.Center, dmg / 2, W5Style.Electric);
			if (Has(Trophy.MoonLord) && t % 180 == 90) {
				NPC best = null;
				foreach (NPC n in Near(c.Center, 40f)) if (best == null || n.life > best.life) best = n;
				if (best != null) Beam(p, c.Center, best.Center, dmg * 2, W5Style.Lunar, 20).penetrate = -1;
			}
		}

		public void CurtainEnd(Player p, Projectile c) {
			if (Has(Trophy.Unwritten)) Burst(p, c.Center, 8f, WeaponDamage(p) * 3, W5Style.Void);
		}

		// ------------------------------------------------------------------ effects

		public override void RelicUpdate(Player player, bool held) {
			if (curtainCooldown > 0) curtainCooldown--;
			if (heartTimer > 0) heartTimer--;
		}

		public override void ModifyRelicHit(Player player, NPC target, ref NPC.HitModifiers modifiers, Projectile proj) {
			if (Has(Trophy.Penumbra) && target.life < target.lifeMax / 4) modifiers.FinalDamage *= 1.3f;
		}

		public override void OnRelicHit(Player player, NPC target, NPC.HitInfo hit, int damageDone, Projectile proj) {
			int dmg = WeaponDamage(player);
			if (proj != null && proj.type == ModContent.ProjectileType<AuroraCurtain>()) {
				if (Has(Trophy.KingSlime) && !target.boss && target.knockBackResist > 0f) target.velocity.Y = -6f;
				return;
			}
			bool bolt = proj != null && proj.type == ModContent.ProjectileType<AuroraBolt>();
			int h = bolt ? (int)proj.ai[0] : -1;
			bool all = AllHues(player);
			bool green = h == 0 || all, blue = h == 1 || all, pink = h == 2 || all;
			if (blue) target.AddBuff(Has(Trophy.Rimeheart) ? BuffID.Frostburn2 : BuffID.Frostburn, 180);
			if (Has(Trophy.BrainOfCthulhu) && blue && Main.rand.NextBool(5)) target.AddBuff(BuffID.Confused, 120);
			if (Has(Trophy.QueenBee) && pink) Shot(player, ProjectileID.Bee, target.Center, Main.rand.NextVector2Circular(4f, 4f), dmg / 4);
			if (Has(Trophy.Plantera) && green) for (int i = 0; i < 3; i++) Bolt(player, target.Center, target.Center + Main.rand.NextVector2Unit(), dmg / 5, W5Style.Leaf, 0, 8f).timeLeft = 30;
			if (Has(Trophy.Cinderbell)) target.AddBuff(BuffID.OnFire3, 180);
			if (Has(Trophy.Spazmatism)) target.AddBuff(BuffID.CursedInferno, 180);
			if (Has(Trophy.Retinazer) && hit.Crit) Shot(player, ProjectileID.MiniRetinaLaser, player.MountedCenter, (target.Center - player.MountedCenter).SafeNormalize(Vector2.UnitX) * 15f, dmg / 2);
			if (Has(Trophy.Golem) && bolt && proj.ai[1] == 1) Burst(player, target.Center, 3f, dmg * 2 / 3, W5Style.Brass);
		}

		public override void OnRelicKill(Player player, NPC target, int damageDone, Projectile proj) {
			if (Has(Trophy.Matriarch)) { player.statMana = Math.Min(player.statManaMax2, player.statMana + 10); player.ManaEffect(10); }
			if (Has(Trophy.Herald)) curtainCooldown = Math.Max(0, curtainCooldown - 60);
			bool blue = proj != null && proj.type == ModContent.ProjectileType<AuroraBolt>() && (proj.ai[0] == 1 || AllHues(player));
			if (Has(Trophy.Deerclops) && blue) for (int i = 0; i < 4; i++) Bolt(player, target.Center, target.Center + (MathHelper.PiOver2 * i + 0.4f).ToRotationVector2(), WeaponDamage(player) / 3, W5Style.Ice, 0, 9f).timeLeft = 30;
		}

		public void BoltDied(Player p, Projectile b) {
			if (Has(Trophy.Gloomcap) && (b.ai[0] == 0 || AllHues(p))) Shot(p, ProjectileID.SporeCloud, b.Center, Vector2.Zero, WeaponDamage(p) / 4);
		}
	}

	/// <summary>The scepter's bolt. ai0 = hue (0 green, 1 blue, 2 pink); ai1 = 1 once empowered by a curtain.</summary>
	public class AuroraBolt : ModProjectile
	{
		public override void SetStaticDefaults() {
			ProjectileID.Sets.TrailCacheLength[Type] = 10;
			ProjectileID.Sets.TrailingMode[Type] = 2;
		}

		public override void SetDefaults() {
			Projectile.width = Projectile.height = 14;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Magic;
			Projectile.penetrate = 1;
			Projectile.timeLeft = 90;
			Projectile.usesLocalNPCImmunity = true;
			Projectile.localNPCHitCooldown = 20;
			Projectile.extraUpdates = 1;
		}

		AuroraScepter Relic => Main.player[Projectile.owner].HeldItem.ModItem as AuroraScepter;
		Color Hue => AuroraScepter.Hues[(int)Projectile.ai[0] % 3];

		public override void AI() {
			// A gentle wave around a straight path: the velocity is never bent, only a sideways offset is added and
			// taken back each tick, so the bolt always travels along the line it was aimed at.
			Projectile.localAI[0]++;
			Vector2 side = Projectile.velocity.SafeNormalize(Vector2.UnitX).RotatedBy(MathHelper.PiOver2);
			float ramp = Math.Min(1f, Projectile.localAI[0] / 12f);
			float offset = (float)Math.Sin(Projectile.localAI[0] * 0.18f) * 7f * ramp;
			Projectile.position += side * (offset - Projectile.localAI[1]);
			Projectile.localAI[1] = offset;
			Projectile.rotation = Projectile.velocity.ToRotation();
			if (Projectile.ai[0] == 2) {
				NPC t = W5.ClosestExcept(Projectile.Center, 520f, -1);
				if (t != null) {
					float turn = Relic?.StrongHoming == true ? 0.12f : 0.06f;
					float speed = Projectile.velocity.Length();
					Projectile.velocity = Vector2.Lerp(Projectile.velocity, (t.Center - Projectile.Center).SafeNormalize(Vector2.UnitX) * speed, turn);
				}
			}
			// Empowered by a curtain the first time it passes through one.
			if (Projectile.ai[1] == 0 && Projectile.owner == Main.myPlayer) {
				foreach (Projectile c in Main.ActiveProjectiles) {
					if (c.type == ModContent.ProjectileType<AuroraCurtain>() && c.owner == Projectile.owner && c.Hitbox.Intersects(Projectile.Hitbox)) {
						Projectile.ai[1] = 1;
						AuroraScepter r = Relic;
						Projectile.damage = (int)(Projectile.damage * (1f + (r?.EmpowerBonus ?? 0.3f)));
						Projectile.scale = 1.4f;
						Projectile.netUpdate = true;
						r?.Empower(Main.player[Projectile.owner], Projectile);
						SoundEngine.PlaySound(SoundID.Item9 with { Pitch = 0.5f }, Projectile.Center);
						break;
					}
				}
			}
			Lighting.AddLight(Projectile.Center, Hue.ToVector3() * 0.6f);
			if (Main.rand.NextBool(3)) {
				Dust d = Dust.NewDustPerfect(Projectile.Center, DustID.RainbowMk2, -Projectile.velocity * 0.2f, 0, Hue, 0.9f * Projectile.scale);
				d.noGravity = true;
			}
		}

		public override void OnKill(int timeLeft) {
			if (Projectile.owner == Main.myPlayer) Relic?.BoltDied(Main.player[Projectile.owner], Projectile);
			for (int i = 0; i < 8; i++) Dust.NewDustPerfect(Projectile.Center, DustID.RainbowMk2, Main.rand.NextVector2Circular(3f, 3f), 0, Hue, 1f).noGravity = true;
		}

		public override bool PreDraw(ref Color lightColor) {
			Texture2D tex = TextureAssets.Projectile[Type].Value;
			Vector2 origin = tex.Size() / 2f;
			for (int i = Projectile.oldPos.Length - 1; i >= 0; i--) {
				float f = 1f - i / (float)Projectile.oldPos.Length;
				Main.EntitySpriteDraw(tex, Projectile.oldPos[i] + Projectile.Size / 2f - Main.screenPosition, null, (Hue * (0.45f * f)) with { A = 0 }, Projectile.rotation, origin, Projectile.scale * (0.5f + 0.5f * f), SpriteEffects.None);
			}
			Main.EntitySpriteDraw(tex, Projectile.Center - Main.screenPosition, null, Color.White with { A = 160 }, Projectile.rotation, origin, Projectile.scale, SpriteEffects.None);
			Main.EntitySpriteDraw(tex, Projectile.Center - Main.screenPosition, null, Hue with { A = 0 }, Projectile.rotation, origin, Projectile.scale * 1.3f, SpriteEffects.None);
			return false;
		}
	}

	/// <summary>A standing ribbon of light that hurts enemies inside and empowers bolts passing through.</summary>
	public class AuroraCurtain : ModProjectile
	{
		public override string Texture => "NotOriginal/Content/Items/Relics/AuroraBolt";

		AuroraScepter Relic {
			get {
				Player p = Main.player[Projectile.owner];
				return p.HeldItem.ModItem as AuroraScepter ?? p.GetModPlayer<Common.Players.RelicPlayer>().Find(ModContent.ItemType<AuroraScepter>()) as AuroraScepter;
			}
		}

		int Height => Relic?.TallCurtain == true ? 640 : 320;

		public override void SetDefaults() {
			Projectile.width = 48;
			Projectile.height = 320;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Magic;
			Projectile.penetrate = -1;
			Projectile.tileCollide = false;
			Projectile.ignoreWater = true;
			Projectile.timeLeft = 300;
			Projectile.usesLocalNPCImmunity = true;
			Projectile.localNPCHitCooldown = 20;
		}

		public override void AI() {
			if (Projectile.localAI[0] == 0f) {
				Projectile.localAI[0] = 1f;
				Vector2 c = Projectile.Center;
				Projectile.height = Height;
				Projectile.Center = c;
				if (Relic?.LongCurtain == true) Projectile.timeLeft += 120;
			}
			Projectile.velocity = Vector2.Zero;
			Relic?.CurtainTick(Main.player[Projectile.owner], Projectile, Projectile.Hitbox);
			float glow = Relic?.LongCurtain == true ? 1.2f : 0.5f;
			for (int y = 0; y < Projectile.height; y += 64) Lighting.AddLight(new Vector2(Projectile.Center.X, Projectile.position.Y + y), 0.2f * glow, 0.6f * glow, 0.5f * glow);
			if (Main.rand.NextBool(2)) {
				Vector2 at = new Vector2(Projectile.Center.X + Main.rand.NextFloat(-20f, 20f), Projectile.position.Y + Main.rand.NextFloat(Projectile.height));
				Dust.NewDustPerfect(at, DustID.RainbowMk2, new Vector2(0f, -1.2f), 0, AuroraScepter.Hues[Main.rand.Next(3)], 0.9f).noGravity = true;
			}
		}

		public override void OnKill(int timeLeft) {
			if (Projectile.owner == Main.myPlayer) Relic?.CurtainEnd(Main.player[Projectile.owner], Projectile);
		}

		public override bool PreDraw(ref Color lightColor) {
			Texture2D px = TextureAssets.MagicPixel.Value;
			float life = Math.Min(1f, Math.Min(Projectile.timeLeft, 300 - Projectile.timeLeft + 1) / 20f);
			float t = Main.GlobalTimeWrappedHourly * 2f;
			int top = (int)(Projectile.position.Y - Main.screenPosition.Y);
			for (int y = 0; y < Projectile.height; y += 4) {
				float k = y / (float)Projectile.height;
				float sway = (float)Math.Sin(t + k * 6f) * 8f;
				Color c = Color.Lerp(AuroraScepter.Hues[0], AuroraScepter.Hues[1], 0.5f + 0.5f * (float)Math.Sin(t + k * 4f));
				c = Color.Lerp(c, AuroraScepter.Hues[2], 0.5f + 0.5f * (float)Math.Sin(t * 0.7f + k * 9f));
				float fade = (float)Math.Sin(k * MathHelper.Pi);
				float width = 24f + 10f * (float)Math.Sin(t * 1.3f + k * 5f);
				Rectangle r = new Rectangle((int)(Projectile.Center.X - Main.screenPosition.X + sway - width / 2f), top + y, (int)width, 4);
				Main.spriteBatch.Draw(px, r, new Rectangle(0, 0, 1, 1), (c * (0.35f * fade * life)) with { A = 0 });
				Rectangle core = new Rectangle(r.X + r.Width / 2 - 2, r.Y, 4, 4);
				Main.spriteBatch.Draw(px, core, new Rectangle(0, 0, 1, 1), (Color.White * (0.3f * fade * life)) with { A = 0 });
			}
			return false;
		}
	}
}
