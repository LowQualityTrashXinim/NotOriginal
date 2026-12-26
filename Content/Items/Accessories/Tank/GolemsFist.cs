using System;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.GlobalNPCs;
using NotOriginal.Common.Players;
using NotOriginal.Common.Templates;
using NotOriginal.Common.Utilities;

namespace NotOriginal.Content.Items.Accessories.Tank
{
	/// <summary>Your weapon hits have a 20% chance to release a fire blast around you, dealing (45 + 150% of your defense) damage within 7 tiles and throwing enemies back (CD: 0.5s).</summary>
	public class GolemsFist : StyleAccessory
	{
		protected override Playstyle Style => Playstyle.Tank;
		protected override int Tier => 4;

		protected override void Update(Player p) {
			Kit.Give(p, Stat.Defense, 6f);
		}

		public override void OnHit(Player p, NPC target, NPC.HitInfo hit, int dmg, Projectile proj) {
			if (Kit.Chance(0.2f) && Kit.Ready(p, this, 0, 0.5f)) Kit.Nova(p, Kit.Thorn(p, 4, 1f, W5Style.Fire), 7f, 6f);
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.SoulofFright, 6).AddIngredient(ItemID.ShroomiteBar, 6).AddTile(TileID.MythrilAnvil).Register();
		}
	}
}
