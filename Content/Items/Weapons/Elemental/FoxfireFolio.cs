using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Elements;
using NotOriginal.Content.Buffs.Elements;
using NotOriginal.Content.Items.Materials;
using NotOriginal.Content.Projectiles.Elements;

namespace NotOriginal.Content.Items.Weapons.Elemental
{
	/// <summary>Lightning tome of a clever fox: shrines that strike on their own, and a sky that takes them back.</summary>
	public class FoxfireFolio : ElementalArm
	{
		public override Element Element => Element.Lightning;
		public override Grip Grip => Grip.Tome;
		protected override int Damage => 45;
		protected override int Speed => 24;
		protected override int Rarity => ItemRarityID.LightPurple;
		protected override float SkillCooldown => 4f;
		protected override float BurstCooldown => 20f;
		public override int Combo => 3;
		protected override int ChargedMana => 14;
		protected override float ChargedTime => 1.4f;

		public override int Charges => 3;

		protected override void Normal(Player p, ArmState s, Vector2 aim, int step) => Bolt(p, p.MountedCenter + aim * 16f, aim.RotatedByRandom(0.15f) * 12f, step == 2 ? 1.3f : 1f, Attack.Normal, Element, Look.Splash, Fly.Homing);

		protected override void Charged(Player p, ArmState s, Vector2 aim) {
			Vector2 at = Cursor(p, 40f);
			Later(p, 10, () => Blast(p, at, 4f, 1.8f, Attack.Charged, Element, 4f));
		}

		protected override void Skill(Player p, ArmState s, Vector2 aim, bool down) {
			Spend(p, s);
			Projectile oldest = null;
			int count = 0;
			foreach (Projectile o in Main.ActiveProjectiles) {
				if (o.owner != p.whoAmI || o.ModProjectile is not FoxShrine) continue;
				count++;
				if (oldest == null || o.timeLeft < oldest.timeLeft) oldest = o;
			}
			if (count >= 3) oldest.Kill();
			Summon<FoxShrine>(p, p.Center, Vector2.Zero, 0f, Attack.Skill, one: false);
			p.velocity = new Vector2(aim.X >= 0f ? -12f : 12f, -3f);
			p.SetImmuneTimeForAllTypes(14);
			Sound(SoundID.Item8, p.Center);
		}

		protected override void Burst(Player p, ArmState s, Vector2 aim) {
			Vector2 at = Cursor(p, 45f);
			void Bolt(int delay) => Later(p, delay, () => {
				for (int i = 0; i < 20; i++) Dust.NewDustPerfect(at - new Vector2(Main.rand.NextFloat(-14f, 14f), i * 26f), DustID.WitherLightning, Vector2.Zero, 0, default, 1.4f).noGravity = true;
				Sound(SoundID.Item122, at);
				Blast(p, at, 7f, 2.6f, Attack.Burst, Element, 5f);
			});
			Bolt(6);
			int n = 0;
			foreach (Projectile o in Main.ActiveProjectiles) {
				if (o.owner != p.whoAmI || o.ModProjectile is not FoxShrine) continue;
				Bolt(30 + 14 * n++);
				if (C(p, 1)) Mana(p, 40);
				o.Kill();
			}
			s.charges = s.skill = 0;
		}

		public override void ModifyArmHit(Player p, NPC target, ElementShot shot, ref NPC.HitModifiers m) {
			if (shot.kind == Attack.Skill && C(p, 6)) m.ArmorPenetration += target.defense * 0.6f;
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<CursedMarrow>(8).AddIngredient(ItemID.SoulofNight, 8).AddIngredient(ItemID.SpellTome).AddTile(TileID.Bookcases).Register();
		}
	}
}
