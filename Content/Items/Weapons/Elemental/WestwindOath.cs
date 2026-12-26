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
	/// <summary>Wind sword of a guardian: throws enemies about and keeps its bearer standing.</summary>
	public class WestwindOath : ElementalArm
	{
		public override Element Element => Element.Wind;
		public override Grip Grip => Grip.Sword;
		protected override int Damage => 25;
		protected override int Speed => 20;
		protected override int Rarity => ItemRarityID.Orange;
		protected override float SkillCooldown => 7f;
		protected override float BurstCooldown => 20f;

		protected override void Charged(Player p, ArmState s, Vector2 aim) {
			Swing(p, aim, SwingMode.Up, 1.7f, Attack.Charged, element: Element);
			Later(p, 8, () => Launch(p.Center + aim * 50f, 6f, 11f));
		}

		protected override void Skill(Player p, ArmState s, Vector2 aim, bool down) {
			s.skill = Cool(p, SkillCooldown);
			if (down) for (int i = 0; i < 30; i += 3) Later(p, i, () => Pull(p.MountedCenter + aim * 70f, 16f, 12f));
			Later(p, down ? 32 : 1, () => {
				for (int i = 1; i <= 3; i++) {
					int k = i;
					Later(p, k * 4, () => {
						Vector2 at = p.MountedCenter + aim * k * 72f;
						if (k == 1) Sound(SoundID.Item66, at);
						Blast(p, at, 4.5f, down ? 1f : 0.8f, Attack.Skill, Element, 12f);
					});
				}
			});
		}

		protected override void Burst(Player p, ArmState s, Vector2 aim) {
			Blast(p, p.Center, BreezeField.Radius, 3f, Attack.Burst, Element, 9f);
			E(p).Heal(p.statLifeMax2 * 0.15f);
			Summon<BreezeField>(p, p.Center, Vector2.Zero, 0f, Attack.Burst);
		}

		public override void HoldArm(Player p, ArmState s) {
			if (Find<BreezeField>(p) is { } f && p.Distance(f.Projectile.Center) < BreezeField.Radius * 16f) p.endurance += 0.2f;
		}

		public override void OnArmHit(Player p, NPC target, ElementShot shot, NPC.HitInfo hit, int damage) {
			if (shot.kind == Attack.Normal && Main.rand.NextBool(4)) E(p).Heal(p.statLifeMax2 * 0.01f);
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<MirageSilk>(8).AddIngredient(ItemID.Feather, 8).AddIngredient(ItemID.Cloud, 30).AddTile(TileID.Anvils).Register();
		}
	}
}
