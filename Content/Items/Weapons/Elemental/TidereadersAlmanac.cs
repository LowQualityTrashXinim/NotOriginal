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
	/// <summary>Water tome of omens: traps enemies in a bubble and makes them pay for the next hit.</summary>
	public class TidereadersAlmanac : ElementalArm
	{
		public override Element Element => Element.Water;
		public override Grip Grip => Grip.Tome;
		protected override int Damage => 47;
		protected override int Speed => 22;
		protected override int Rarity => ItemRarityID.LightPurple;
		protected override float SkillCooldown => 12f;
		protected override float BurstCooldown => 16f;
		public override int Combo => 4;
		protected override int ChargedMana => 14;
		protected override float ChargedTime => 1.5f;

		protected override void Normal(Player p, ArmState s, Vector2 aim, int step) => Bolt(p, p.MountedCenter + aim * 16f, aim * 11f, step == 3 ? 1.4f : 1f, Attack.Normal, Element, Look.Splash, Fly.Homing);

		protected override void Charged(Player p, ArmState s, Vector2 aim) {
			Vector2 at = Cursor(p, 40f);
			Later(p, 10, () => Blast(p, at, 5f, 1.9f, Attack.Charged, Element, 5f));
		}

		protected override void Skill(Player p, ArmState s, Vector2 aim, bool down) {
			s.skill = Cool(p, SkillCooldown);
			if (C(p, 6)) s.clock[6] = 480;
			Summon<TideTwin>(p, p.Center + (down ? Vector2.Zero : aim * 60f), Vector2.Zero, 0f, Attack.Skill);
			if (down) p.velocity = new Vector2(-Math.Sign(aim.X) * 13f, -4f);
			Sound(SoundID.Item86, p.Center);
		}

		protected override void Burst(Player p, ArmState s, Vector2 aim) {
			foreach (NPC n in Near(p.Center, 24f)) n.AddBuff(ModContent.BuffType<OmenBubble>(), 480);
			Blast(p, p.Center, 24f, 0.3f, Attack.Burst, Element, 0f);
		}

		public override void HoldArm(Player p, ArmState s) {
			p.waterWalk = true;
			E(p).element[(int)Element.Water] += p.statManaMax2 / 20 * 0.01f;
		}

		public override void ModifyArmHit(Player p, NPC target, ElementShot shot, ref NPC.HitModifiers m) {
			if (C(p, 4) && target.GetGlobalNPC<ArmMarks>().Omen && Main.rand.NextBool(5)) m.SetCrit();
			if (shot.kind == Attack.Charged && S(p).clock[6] > 0) m.SourceDamage += 1.2f;
		}

		public override void OnArmHit(Player p, NPC target, ElementShot shot, NPC.HitInfo hit, int damage) {
			if (shot.kind == Attack.Normal && C(p, 2) && Main.rand.NextBool(5)) Arms.Blast(p, target.Center, 4f, shot, 1.5f, Element, Attack.Charged, 3f);
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<SirenScale>(10).AddIngredient(ItemID.SpellTome).AddIngredient(ItemID.SoulofNight, 8).AddTile(TileID.Bookcases).Register();
		}
	}
}
