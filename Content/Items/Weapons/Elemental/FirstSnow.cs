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
	/// <summary>Ice sword of quiet, precise cuts, and a storm that follows them.</summary>
	public class FirstSnow : ElementalArm
	{
		public override Element Element => Element.Ice;
		public override Grip Grip => Grip.Sword;
		protected override int Damage => 185;
		protected override int Speed => 16;
		protected override int Rarity => ItemRarityID.Red;
		protected override float SkillCooldown => 10f;
		protected override float BurstCooldown => 20f;

		protected override Element Infusion(Player p, ArmState s) => s.stance > 0 ? Element : Element.None;

		protected override void Charged(Player p, ArmState s, Vector2 aim) {
			Swing(p, aim, SwingMode.Up, 0.6f, Attack.Charged);
			for (int i = 0; i < 3; i++) {
				int k = i;
				Later(p, 4 + k * 5, () => {
					var near = Near(p.Center, 18f);
					if (near.Count == 0) return;
					Vector2 at = near[k % near.Count].Center, dir = Main.rand.NextVector2Unit() * 60f;
					Bolt(p, at - dir, dir / 5f, 0.75f, Attack.Charged, Infusion(p, s), Look.Crescent, Fly.Straight, pierce: -1).Projectile.timeLeft = 12;
				});
			}
		}

		protected override void Skill(Player p, ArmState s, Vector2 aim, bool down) {
			s.skill = Cool(p, SkillCooldown);
			s.stance = 360;
			Blast(p, p.Center, 8f, 2.6f, Attack.Skill, Element, 4f);
			Launch(p.Center, 8f, 10f);
			Sound(SoundID.Item28, p.Center);
		}

		protected override void Burst(Player p, ArmState s, Vector2 aim) => Summon<SnowSquall>(p, p.Center + aim * 60f, aim * 2.4f, 0f, Attack.Burst);

		public override void HoldArm(Player p, ArmState s) {
			if (s.stance > 0) E(p).element[(int)Element.Ice] += 0.18f;
		}

		public override void ModifyArmHit(Player p, NPC target, ElementShot shot, ref NPC.HitModifiers m) {
			if (S(p).stance > 0 && shot.kind is Attack.Normal or Attack.Charged && S(p).stance > 0) m.SourceDamage += 0.3f;
			if (ElementNPC.Of(target).Has(Element.Ice)) m.CritDamage += 0.2f;
		}

		public override void OnArmHit(Player p, NPC target, ElementShot shot, NPC.HitInfo hit, int damage) {
			if (shot.kind == Attack.Burst) ElementNPC.Of(target).brittle = Math.Max(ElementNPC.Of(target).brittle, 120);
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.LunarBar, 12).AddIngredient<MirrorEssence>(10).AddIngredient<RimeShard>(8).AddTile(TileID.LunarCraftingStation).Register();
		}
	}
}
