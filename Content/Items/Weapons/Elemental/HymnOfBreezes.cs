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
	/// <summary>Wind bow that lifts, gathers and scatters. Its great wind takes on the elements of others.</summary>
	public class HymnOfBreezes : ElementalArm
	{
		public override Element Element => Element.Wind;
		public override Grip Grip => Grip.Bow;
		protected override int Damage => 40;
		protected override int Speed => 17;
		protected override int Rarity => ItemRarityID.LightPurple;
		protected override float SkillCooldown => 8f;
		protected override float BurstCooldown => 16f;
		public override int Combo => 6;
		protected override float ChargedTime => 2.2f;

		protected override void Normal(Player p, ArmState s, Vector2 aim, int step) {
			int n = step % 3 == 0 ? 2 : 1;
			for (int i = 0; i < n; i++) Bolt(p, p.MountedCenter + aim * 20f, aim.RotatedBy((i - (n - 1) / 2f) * 0.09f) * 14f, n == 2 ? 0.65f : step == 5 ? 1.4f : 1f, Attack.Normal, Element.None, Look.Arrow, Fly.Arrow);
		}

		protected override void Skill(Player p, ArmState s, Vector2 aim, bool down) {
			s.skill = Cool(p, SkillCooldown);
			Vector2 at = down ? p.Center : Cursor(p, 35f);
			Blast(p, at, down ? 9f : 6f, down ? 3.2f : 2.4f, Attack.Skill, Element, 0f);
			Launch(at, down ? 9f : 6f, 13f);
			s.time = 300;
			if (!down) return;
			p.velocity.Y = -17f;
			p.fallStart = (int)(p.position.Y / 16f);
			p.AddBuff(BuffID.Featherfall, 240);
		}

		protected override void Burst(Player p, ArmState s, Vector2 aim) {
			Sound(SoundID.Item66, p.Center);
			Summon<GaleEye>(p, p.Center + aim * 40f, aim * 15f, 0f, Attack.Burst);
		}

		public override void ModifyArmHit(Player p, NPC target, ElementShot shot, ref NPC.HitModifiers m) {
			if (S(p).time > 0 && target.velocity.Y != 0f) m.SourceDamage += 0.15f;
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.SoulofFlight, 15).AddIngredient(ItemID.Feather, 10).AddIngredient<PrismShard>(8).AddTile(TileID.MythrilAnvil).Register();
		}
	}
}
