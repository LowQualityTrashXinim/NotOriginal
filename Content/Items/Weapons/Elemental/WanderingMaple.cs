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
	/// <summary>Wind sword of a wanderer: gathers enemies, falls on them like a leaf, and carries their elements on.</summary>
	public class WanderingMaple : ElementalArm
	{
		public override Element Element => Element.Wind;
		public override Grip Grip => Grip.Sword;
		protected override int Damage => 62;
		protected override int Speed => 18;
		protected override int Rarity => ItemRarityID.Pink;
		protected override float SkillCooldown => 7f;
		protected override float BurstCooldown => 16f;

		protected override Element Infusion(Player p, ArmState s) => E(p).plunging && s.stance > 0 || s.clock[6] > 0 ? Element : Element.None;

		protected override void Charged(Player p, ArmState s, Vector2 aim) {
			Swing(p, aim, SwingMode.Up, 0.9f, Attack.Charged, 12);
			Later(p, 12, () => { if (p.HeldItem.type == Type) Swing(p, aim, SwingMode.Down, 0.9f, Attack.Charged, 12); });
		}

		protected override void Skill(Player p, ArmState s, Vector2 aim, bool down) {
			s.skill = Cool(p, (down ? SkillCooldown + 3f : SkillCooldown) * (C(p, 1) ? 0.9f : 1f));
			if (C(p, 4)) Mana(p, 40);
			if (C(p, 6)) s.clock[6] = 360;
			s.stance = 360;
			Pull(p.Center, down ? 18f : 13f, 16f);
			Launch(p.Center, down ? 18f : 13f, 6f);
			Later(p, 6, () => Blast(p, p.Center, down ? 9f : 6.5f, down ? 2.6f : 1.9f, Attack.Skill, Element, 0f));
			p.velocity.Y = down ? -15f : -11.5f;
			p.fallStart = (int)(p.position.Y / 16f);
			Sound(SoundID.Item66, p.Center);
		}

		public override void Land(Player p) {
			ArmState s = S(p);
			if (s.stance <= 0) {
				Slam(p, 6f, 2f);
				return;
			}
			s.stance = 0;
			Element found = Element.None;
			foreach (NPC n in Near(p.Bottom, 9f)) if (found == Element.None) found = ElementNPC.Of(n).aura;
			Blast(p, p.Bottom, 9f, 3f, Attack.Plunge, Element, 2f);
			if (found != Element.None) Later(p, 6, () => Blast(p, p.Bottom, 9f, 1.5f, Attack.Plunge, found, 0f));
		}

		protected override void Burst(Player p, ArmState s, Vector2 aim) {
			Blast(p, p.Center + aim * 40f, 11f, 2.8f, Attack.Burst, Element, 3f);
			if (C(p, 1)) s.skill = 0;
			if (C(p, 6)) s.clock[6] = 360;
			Summon<MapleGale>(p, p.Center + aim * 40f, Vector2.Zero, 0f, Attack.Burst);
		}

		public override void OnReaction(Player p, Reaction r, Element with, NPC target, ElementShot shot) {
			if (r == Reaction.Swirl) E(p).Favor(with, Math.Max(0.1f, 0.0004f * E(p).mastery), 480);
		}

		public override void HoldArm(Player p, ArmState s) {
			if (C(p, 2) && Find<MapleGale>(p) != null) E(p).mastery += 100f;
		}

		public override void ModifyArmHit(Player p, NPC target, ElementShot shot, ref NPC.HitModifiers m) {
			if (S(p).clock[6] > 0 && shot.kind is Attack.Normal or Attack.Charged or Attack.Plunge) m.SourceDamage += 0.0015f * E(p).mastery;
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.HallowedBar, 12).AddIngredient(ItemID.SoulofFlight, 12).AddIngredient<RimeShard>(6).AddTile(TileID.MythrilAnvil).Register();
		}
	}
}
