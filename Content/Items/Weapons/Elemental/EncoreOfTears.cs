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
	/// <summary>Water sword of a leading lady: the masks play for her, and every tear makes the house louder.</summary>
	public class EncoreOfTears : ElementalArm
	{
		public override Element Element => Element.Water;
		public override Grip Grip => Grip.Sword;
		protected override int Damage => 205;
		protected override int Speed => 16;
		protected override int Rarity => ItemRarityID.Red;
		protected override float SkillCooldown => 16f;
		protected override float BurstCooldown => 16f;
		public override int Combo => 4;
		protected override int ChargedMana => 10;

		protected override Element Infusion(Player p, ArmState s) => s.clock[6] > 0 ? Element : Element.None;

		protected override void Charged(Player p, ArmState s, Vector2 aim) => Swing(p, aim, SwingMode.Spin, 1.4f, Attack.Charged);

		protected override void Skill(Player p, ArmState s, Vector2 aim, bool down) {
			s.skill = Cool(p, SkillCooldown);
			foreach (Projectile o in Main.ActiveProjectiles) if (o.owner == p.whoAmI && o.ModProjectile is StageMask or StageSinger) o.Kill();
			if (down) Summon<StageSinger>(p, p.Center, Vector2.Zero, 0f, Attack.Skill);
			else for (int i = 0; i < 3; i++) Summon<StageMask>(p, p.Center, Vector2.Zero, 0f, Attack.Skill, one: false).role = i;
			Blast(p, p.Center, 5f, 1f, Attack.Skill, Element, 3f);
			if (C(p, 6)) s.clock[6] = 600;
			Sound(SoundID.Item29, p.Center);
		}

		protected override void Burst(Player p, ArmState s, Vector2 aim) {
			Blast(p, p.Center, 10f, 2.2f, Attack.Burst, Element, 4f);
			ElementPlayer e = E(p);
			e.fanfare = C(p, 1) ? 0.15f : 0f;
			e.fanfareTime = 1080;
		}

		public override void ModifyArmHit(Player p, NPC target, ElementShot shot, ref NPC.HitModifiers m) {
			if (S(p).clock[6] > 0 && shot.kind is Attack.Normal or Attack.Charged or Attack.Plunge) m.SourceDamage += 0.6f;
		}

		public override void OnArmHit(Player p, NPC target, ElementShot shot, NPC.HitInfo hit, int damage) {
			ArmState s = S(p);
			if (s.clock[6] <= 0 || s.time > 0 || shot.kind is not (Attack.Normal or Attack.Charged)) return;
			s.time = 60;
			E(p).Heal(p.statLifeMax2 * 0.025f);
		}

		public override (int, int) Gauge(Player p, ArmState s) => ((int)(E(p).fanfare * 100f), E(p).fanfareTime > 0 ? C(p, 1) ? 60 : 45 : 0);

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.LunarBar, 12).AddIngredient<MirrorEssence>(10).AddIngredient(ItemID.Sapphire, 15).AddTile(TileID.LunarCraftingStation).Register();
		}
	}
}
