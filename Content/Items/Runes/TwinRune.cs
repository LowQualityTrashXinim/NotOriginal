using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Players;
using NotOriginal.Common.Templates;
using NotOriginal.Common.Utilities;
using NotOriginal.Common.Utils;
using NotOriginal.Content.Items.Materials;
using NotOriginal.Content.Tiles;

namespace NotOriginal.Content.Items.Runes
{
	/// <summary>Ranged and magic weapons fire an extra copy of each shot (40% damage).</summary>
	public class TwinRune : Rune
	{
		public override int Tier => 3;

		public override void Shoot(Player p, Item weapon, EntitySource_ItemUse_WithAmmo src, Vector2 pos, Vector2 vel, int type, int damage, float kb, RuneState st) {
			if (!Mine(p) || weapon.noMelee == false && weapon.DamageType.CountsAsClass(DamageClass.Melee)) return;
			Projectile.NewProjectile(Src(p), pos, vel.RotatedBy(Main.rand.NextFloat(-0.12f, 0.12f)), type, Pct(damage, 0.4f), kb, p.whoAmI);
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<BlankRune>().AddIngredient(ItemID.SoulofSight, 3).AddTile<RuneEtcher>().Register();
		}
	}
}
