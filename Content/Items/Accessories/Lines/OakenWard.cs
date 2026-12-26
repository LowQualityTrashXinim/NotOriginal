using System;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.GlobalNPCs;
using NotOriginal.Common.Players;
using NotOriginal.Common.Templates;
using NotOriginal.Common.Utilities;

namespace NotOriginal.Content.Items.Accessories.Lines
{
	/// <summary>Blocks a hit completely and strikes the attacker or the nearest enemy for (7 + 150% of your defense) damage (CD: 30s, shared by everything that blocks).</summary>
	public class OakenWard : StyleAccessory
	{
		protected override Playstyle Style => Playstyle.Tank;
		protected override int Tier => 1;

		protected override void Update(Player p) {
			Kit.Give(p, Stat.Defense, 2f);
		}

		public override bool Dodge(Player p, Player.HurtInfo info) {
			if (Kit.Block(p, 30f)) { if (Kit.Foe(p, info.DamageSource) is NPC foe) Kit.Strike(p, foe, Kit.Thorn(p, 1, 1f, W5Style.Steel)); return true; }
			return false;
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.IronBar, 8).AddIngredient(ItemID.Daybloom, 5).AddIngredient(ItemID.AntlionMandible, 3).AddTile(TileID.Anvils).Register();
			CreateRecipe().AddIngredient(ItemID.LeadBar, 8).AddIngredient(ItemID.Daybloom, 5).AddIngredient(ItemID.AntlionMandible, 3).AddTile(TileID.Anvils).Register();
		}
	}
}
