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
	/// <summary>Echo of the Psycho Knife: +30% damage while standing still.</summary>
	public class PsychoKnifeRune : ItemEchoRune
	{
		public override int Tier => 4;
		protected override int EchoItem => ItemID.PsychoKnife;

		public override void ModifyDamage(Player p, Item weapon, ref StatModifier damage, RuneState st) {
			if (p.velocity.LengthSquared() < 0.01f) damage += 0.3f;
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<BlankRune>().AddIngredient(ItemID.SoulofFright, 3).AddTile<RuneEtcher>().Register();
		}
	}
}
