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
	/// <summary>Ice bow of a hunter from far away: throws frost bombs, then shoots with frozen hands.</summary>
	public class ScraphuntersBow : ElementalArm
	{
		public override Element Element => Element.Ice;
		public override Grip Grip => Grip.Bow;
		protected override int Damage => 15;
		protected override int Speed => 20;
		protected override int Rarity => ItemRarityID.Blue;
		protected override float SkillCooldown => 12f;
		protected override float BurstCooldown => 14f;
		public override int Combo => 4;
		protected override float ChargedTime => 2.0f;

		protected override Element Infusion(Player p, ArmState s) => s.stance > 0 ? Element : Element.None;

		protected override void Normal(Player p, ArmState s, Vector2 aim, int step) => Bolt(p, p.MountedCenter + aim * 20f, aim * 14f, (step == Combo - 1 ? 1.3f : 1f) * (s.stance > 0 ? 1.4f : 1f), Attack.Normal, Infusion(p, s), Look.Arrow, Fly.Arrow, pierce: s.stance > 0 && C(p, 6) ? 3 : 1);

		protected override void Skill(Player p, ArmState s, Vector2 aim, bool down) {
			s.skill = Cool(p, SkillCooldown);
			int count = C(p, 1) ? 7 : 4;
			Bolt(p, p.MountedCenter, aim * 11f - Vector2.UnitY * 2f, 0.3f, Attack.Skill, Element, Look.Cracker, Fly.Lob, 5f, 1.5f, strong: true).onEnd = at => {
				for (int i = 0; i < count; i++) Bolt(p, at - Vector2.UnitY * 8f, new Vector2((i - (count - 1) / 2f) * 2.2f, -5f - i % 2 * 2f), 0.1f, Attack.Skill, Element, Look.Cracker, Fly.Lob, 2.5f, 0.4f);
			};
		}

		void Coil(Player p, ArmState s) {
			if (s.stance > 0 || ++s.stacks < 4) return;
			s.stacks = 0;
			s.stance = C(p, 2) ? 720 : 480;
			Sound(SoundID.Item30, p.Center);
		}

		protected override void Burst(Player p, ArmState s, Vector2 aim) {
			Vector2 at = Cursor(p, 45f);
			Sound(SoundID.Item92, p.Center);
			Later(p, 18, () => Blast(p, at, 8f, 3.2f, Attack.Burst, Element, 7f));
			if (!C(p, 4)) return;
			Coil(p, s);
			Coil(p, s);
		}

		public override void HoldArm(Player p, ArmState s) {
			if (s.stance > 0) E(p).element[(int)Element.Ice] += 0.03f * (((C(p, 2) ? 720 : 480) - s.stance) / 60);
		}

		public override void OnArmHit(Player p, NPC target, ElementShot shot, NPC.HitInfo hit, int damage) {
			if (shot.kind != Attack.Skill) return;
			target.GetGlobalNPC<Common.Systems.CardNPC>().enfeeble = 360;
			ArmState s = S(p);
			if (s.time > 0) return;
			s.time = 6;
			Coil(p, s);
		}

		public override (int, int) Gauge(Player p, ArmState s) => (s.stance > 0 ? 0 : s.stacks, 4);

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.IceBlock, 50).AddIngredient(ItemID.CopperBar, 10).AddIngredient(ItemID.FallenStar, 5).AddTile(TileID.Anvils).Register();
		}
	}
}
