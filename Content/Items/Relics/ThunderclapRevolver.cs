using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using NotOriginal.Common.Systems;
using NotOriginal.Common.Templates;
using NotOriginal.Common.Utilities;

namespace NotOriginal.Content.Items.Relics
{
	/// <summary>
	/// Ranged relic. A six-shot revolver: the last round of each cylinder deals +50% damage, and an empty cylinder
	/// reloads for 1s. Right-click fans the hammer, emptying what's left of the cylinder in a quick spray.
	/// Every effect below is switched on by its trophy.
	/// </summary>
	public class ThunderclapRevolver : RelicWeapon
	{
		public int rounds = -1, reload, shotsFired;
		int boostTime, heraldTimer, heartTimer;
		/// <summary>Shots marked as the last round (projectile whoAmI), and shots fired by fanning.</summary>
		readonly HashSet<int> lastRounds = new HashSet<int>(), fanned = new HashSet<int>();

		public int Cylinder => Has(Trophy.WallOfFlesh) ? 8 : 6;
		int ReloadTime => Has(Trophy.Burrowmother) ? 45 : 60;

		public override void SetDefaults() {
			Item.width = 40;
			Item.height = 24;
			Item.damage = 15;
			Item.DamageType = DamageClass.Ranged;
			Item.knockBack = 3f;
			Item.useTime = Item.useAnimation = 16;
			Item.useStyle = ItemUseStyleID.Shoot;
			Item.noMelee = true;
			Item.useAmmo = AmmoID.Bullet;
			Item.shoot = ProjectileID.Bullet;
			Item.shootSpeed = 11f;
			Item.UseSound = SoundID.Item41;
			Item.rare = ItemRarityID.Expert;
			Item.value = Item.sellPrice(gold: 10);
		}

		public override Vector2? HoldoutOffset() => new Vector2(-2f, 0f);

		public override bool AltFunctionUse(Player player) => true;

		public override bool CanUseItem(Player player) {
			if (rounds < 0) rounds = Cylinder;
			if (reload > 0 || rounds <= 0) return false;
			if (player.altFunctionUse == 2) {
				Item.UseSound = SoundID.Item38;
				Item.useTime = Item.useAnimation = 30;
			}
			else {
				Item.UseSound = SoundID.Item41;
				Item.useTime = Item.useAnimation = 16;
			}
			return true;
		}

		public override bool CanConsumeAmmo(Item ammo, Player player) => player.altFunctionUse != 2; // fanning picks its own ammo per shot

		public override float UseSpeedMultiplier(Player player) => base.UseSpeedMultiplier(player) * (Has(Trophy.Clockwork) ? 1.1f : 1f);

		public override void ModifyWeaponDamage(Player player, ref StatModifier damage) {
			base.ModifyWeaponDamage(player, ref damage);
			if (Has(Trophy.Rootwarden) && player.velocity.LengthSquared() < 0.01f) damage += 0.1f;
			if (boostTime > 0) damage += 0.15f;
		}

		public override void ModifyWeaponCrit(Player player, ref float crit) {
			base.ModifyWeaponCrit(player, ref crit);
			if (Has(Trophy.Lanternkeeper) && !Main.dayTime) crit += 10;
		}

		public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback) {
			if (Has(Trophy.Cartographer)) velocity *= 1.3f;
			if (player.altFunctionUse == 2) {
				Fan(player, source, velocity);
				return false;
			}
			Fire(player, source, position, velocity, type, damage, knockback, false);
			return false;
		}

		/// <summary>One round out of the cylinder.</summary>
		void Fire(Player p, IEntitySource src, Vector2 pos, Vector2 vel, int type, int damage, float kb, bool fan) {
			bool last = rounds == 1;
			if (last) damage = Has(Trophy.Original) ? damage * 3 : damage * 3 / 2;
			if (fan) damage = damage * 4 / 5;
			Projectile b = Projectile.NewProjectileDirect(src, pos, vel, type, damage, kb, p.whoAmI);
			if (Has(Trophy.EaterOfWorlds) && b.penetrate > 0) b.penetrate++;
			if (last) lastRounds.Add(b.whoAmI);
			if (fan) fanned.Add(b.whoAmI);
			shotsFired++;
			int dmg = WeaponDamage(p);
			Vector2 dir = vel.SafeNormalize(Vector2.UnitX);
			if (Has(Trophy.Retinazer) && shotsFired % 3 == 0) Shot(p, ProjectileID.MiniRetinaLaser, pos, dir * 15f, dmg / 2);
			if (Has(Trophy.Cantor) && Main.rand.NextBool(10)) Later(p, 9, () => Projectile.NewProjectile(src, p.MountedCenter, dir * vel.Length(), type, damage, kb, p.whoAmI));
			if (Has(Trophy.EmpressOfLight) && Main.dayTime) Bolt(p, pos, pos + dir, dmg / 4, W5Style.Light, 1, 10f);
			if (Has(Trophy.MoonLord) && fan) Shot(p, ProjectileID.MoonlordBullet, pos, dir * 16f, dmg / 2);
			if (Has(Trophy.SkeletronPrime) && fan && rounds == 1) Shot(p, ProjectileID.RocketI, pos, dir * 9f, dmg);
			if (last) {
				if (Has(Trophy.EyeOfCthulhu)) Bolt(p, pos, pos + dir, dmg / 2, W5Style.Light, 1, 12f);
				if (Has(Trophy.QueenBee)) for (int i = 0; i < 3; i++) Shot(p, ProjectileID.Bee, pos, dir.RotatedByRandom(0.6f) * 5f, dmg / 4);
				if (Has(Trophy.Refractor)) for (int i = -1; i <= 1; i += 2) Projectile.NewProjectile(src, pos, vel.RotatedBy(i * 0.12f), type, damage / 2, kb, p.whoAmI);
				if (Has(Trophy.DukeFishron)) Twister(p, pos, dir * 3f, dmg / 3, W5Style.Water);
			}
			if (!(Has(Trophy.Mimesis) && Main.rand.NextBool(5))) rounds--;
			if (rounds <= 0) StartReload(p);
		}

		void Fan(Player p, IEntitySource src, Vector2 vel) {
			int count = rounds + (Has(Trophy.Skeletron) ? 2 : 0);
			bool tight = Has(Trophy.Sovereign);
			int extra = Has(Trophy.Skeletron) ? 2 : 0;
			for (int i = 0; i < count; i++) {
				int k = i;
				Later(p, i * 4, () => {
					if (rounds <= 0 && k < count - extra) return;
					if (!p.PickAmmo(Item, out int type, out float speed, out int damage, out float kb, out _, false)) return;
					Vector2 v = vel.SafeNormalize(Vector2.UnitX).RotatedByRandom(tight ? 0.03f : 0.22f) * Math.Max(speed, vel.Length());
					SoundEngine.PlaySound(SoundID.Item41 with { PitchVariance = 0.3f }, p.Center);
					if (k >= count - extra) {
						// Skeletron's extra shots don't use up rounds.
						Projectile x = Projectile.NewProjectileDirect(src, p.MountedCenter, v, type, damage * 4 / 5, kb, p.whoAmI);
						fanned.Add(x.whoAmI);
					}
					else if (rounds > 0) Fire(p, src, p.MountedCenter, v, type, damage, kb, true);
				});
			}
		}

		void StartReload(Player p) {
			if (reload > 0) return;
			reload = ReloadTime;
			CombatText.NewText(p.Hitbox, new Color(200, 200, 220), Language.GetTextValue("Mods.NotOriginal.Relic.Reloading"));
			SoundEngine.PlaySound(SoundID.Item149, p.Center);
			int dmg = WeaponDamage(p);
			if (Has(Trophy.KingSlime)) Burst(p, p.Center, 5f, dmg / 3, W5Style.Water).knockBack = 10f;
			if (Has(Trophy.QueenSlime)) for (int i = 0; i < 3; i++) Bolt(p, p.Center, Main.MouseWorld + Main.rand.NextVector2Circular(40f, 40f), dmg / 3, W5Style.Petal, 2, 10f);
			List<NPC> near = Near(p.Center, 30f);
			if (Has(Trophy.Destroyer)) for (int i = 0; i < Math.Min(3, near.Count); i++) Lightning(p, near[i].Center, dmg / 2, W5Style.Electric);
			if (Has(Trophy.Archivist)) boostTime = 180;
			if (Has(Trophy.Unwritten)) for (int i = 0; i < 6; i++) Later(p, i * 10, () => { NPC t = W5.ClosestExcept(p.Center, 600f, -1); if (t != null) Bolt(p, p.Center, t.Center, dmg / 2, W5Style.Void, 1, 12f); });
		}

		public override void RelicUpdate(Player player, bool held) {
			if (rounds < 0) rounds = Cylinder;
			if (boostTime > 0) boostTime--;
			if (heraldTimer > 0) heraldTimer--;
			if (heartTimer > 0) heartTimer--;
			if (held && Has(Trophy.Lanternkeeper)) Lighting.AddLight(player.Center, 0.8f, 0.7f, 0.4f);
			if (reload > 0 && --reload == 0) {
				rounds = Cylinder;
				SoundEngine.PlaySound(SoundID.Unlock, player.Center);
			}
			if (Main.GameUpdateCount % 300 == 0) { lastRounds.RemoveWhere(i => !Main.projectile[i].active); fanned.RemoveWhere(i => !Main.projectile[i].active); }
		}

		bool IsLast(Projectile proj) => proj != null && lastRounds.Contains(proj.whoAmI);
		bool IsFanned(Projectile proj) => proj != null && fanned.Contains(proj.whoAmI);

		public override void ModifyRelicHit(Player player, NPC target, ref NPC.HitModifiers modifiers, Projectile proj) {
			if (Has(Trophy.BrainOfCthulhu) && IsFanned(proj) && Main.rand.Next(100) < 15) modifiers.SetCrit();
			if (Has(Trophy.Penumbra) && target.life < target.lifeMax / 4) modifiers.SetCrit();
		}

		public override void OnRelicHit(Player player, NPC target, NPC.HitInfo hit, int damageDone, Projectile proj) {
			int dmg = WeaponDamage(player);
			if (Has(Trophy.Gloomcap) && IsFanned(proj) && Main.rand.NextBool(5)) Shot(player, ProjectileID.SporeCloud, target.Center, Vector2.Zero, dmg / 4);
			if (Has(Trophy.Cinderbell)) target.AddBuff(BuffID.OnFire3, 180);
			if (Has(Trophy.Spazmatism)) target.AddBuff(BuffID.CursedInferno, 180);
			if (Has(Trophy.Rimeheart)) target.AddBuff(BuffID.Frostburn2, 180);
			if (Has(Trophy.Mirrin) && hit.Crit) { NPC o = W5.ClosestExcept(target.Center, 400f, target.whoAmI); if (o != null) Beam(player, target.Center, o.Center, dmg / 2, W5Style.Light); }
			if (Has(Trophy.LunaticCultist) && shotsFired % 12 == 0) Lightning(player, target.Center, dmg * 2, W5Style.Electric);
			if (IsLast(proj)) {
				lastRounds.Remove(proj.whoAmI);
				if (Has(Trophy.Deerclops)) for (int i = 0; i < 4; i++) Bolt(player, target.Center, target.Center + Main.rand.NextVector2Unit(), dmg / 4, W5Style.Ice, 0, 9f).timeLeft = 30;
				if (Has(Trophy.Heartbloom) && heartTimer <= 0) { player.Heal(2); heartTimer = 30; }
				if (Has(Trophy.Golem)) Burst(player, target.Center, 3f, dmg, W5Style.Brass);
			}
		}

		public override void OnRelicKill(Player player, NPC target, int damageDone, Projectile proj) {
			if (Has(Trophy.Matriarch) && reload <= 0) rounds = Math.Min(Cylinder, rounds + 1);
			if (Has(Trophy.Plantera)) for (int i = 0; i < 3; i++) Shot(player, ProjectileID.Seed, target.Center, Main.rand.NextVector2Circular(6f, 6f), WeaponDamage(player) / 3);
			if (Has(Trophy.Herald) && heraldTimer <= 0) { reload = 0; rounds = Cylinder; heraldTimer = 180; }
		}

		public override void ModifyRelicHurt(Player player, ref Player.HurtModifiers modifiers, bool held) {
			if (Has(Trophy.Colossus) && reload > 0) modifiers.FinalDamage *= 0.7f;
		}

		public override void ModifyTooltips(List<TooltipLine> tooltips) {
			base.ModifyTooltips(tooltips);
			if (rounds >= 0) tooltips.Add(new TooltipLine(Mod, "Rounds", Language.GetTextValue("Mods.NotOriginal.Relic.Rounds", rounds, Cylinder)) { OverrideColor = Color.LightGray });
		}
	}
}
