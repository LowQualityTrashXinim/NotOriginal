using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Templates;
using NotOriginal.Common.Utilities;
using NotOriginal.Content.Items.Materials;
using NotOriginal.Content.Tiles;

namespace NotOriginal.Content.Items.Runes.Echoes
{
	/// <summary>Echo of the Blade of Grass: Hits have a 20% chance to release a spore cloud on the enemy (30% damage) and inflict poison.</summary>
	public class BladeofGrassRune : ItemEchoRune
	{
		public override int Tier => 2;
		protected override int EchoItem => ItemID.BladeofGrass;

		public override void OnHit(Player p, NPC target, Projectile proj, NPC.HitInfo hit, int dmg, RuneState st) {
			if (!Roll(0.2f)) return;
			Fire(p, ProjectileID.SporeCloud, target.Center, Vector2.Zero, Pct(dmg, 0.3f));
			target.AddBuff(BuffID.Poisoned, 240);
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<BlankRune>().AddIngredient(ItemID.JungleSpores, 6).AddIngredient(ItemID.Stinger, 2).AddTile<RuneEtcher>().Register();
		}
	}
}
