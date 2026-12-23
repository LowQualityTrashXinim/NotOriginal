using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using NotOriginal.Common.Players;

namespace NotOriginal.Content.Items.Consumables
{
	/// <summary>
	/// Switches the Trials on or off for this character: while on, enemies can spawn as elites with affixes
	/// (see <see cref="Common.GlobalNPCs.EliteNPC"/>). New characters start with one; it is not used up.
	/// </summary>
	public class OmenOfTrials : ModItem
	{
		public override void SetStaticDefaults() {
			Item.ResearchUnlockCount = 1;
		}

		public override void SetDefaults() {
			Item.width = 26;
			Item.height = 26;
			Item.useStyle = ItemUseStyleID.HoldUp;
			Item.useTime = 30;
			Item.useAnimation = 30;
			Item.rare = ItemRarityID.Red;
			Item.value = 0;
			Item.maxStack = 1;
		}

		public override bool? UseItem(Player player) {
			if (player.whoAmI != Main.myPlayer) return true;
			TrialsPlayer t = player.GetModPlayer<TrialsPlayer>();
			t.on = !t.on;
			SoundEngine.PlaySound(t.on ? SoundID.Roar : SoundID.Item4, player.Center);
			Main.NewText(Language.GetTextValue("Mods.NotOriginal.Elite." + (t.on ? "TurnedOn" : "TurnedOff")), t.on ? new Color(255, 90, 70) : new Color(150, 200, 255));
			for (int i = 0; i < 30; i++) {
				Dust d = Dust.NewDustPerfect(player.Center, t.on ? DustID.RedTorch : DustID.BlueTorch, Main.rand.NextVector2Circular(5f, 5f), 100, default, 1.4f);
				d.noGravity = true;
			}
			return true;
		}

		public override void ModifyTooltips(List<TooltipLine> tooltips) {
			bool on = Main.LocalPlayer.GetModPlayer<TrialsPlayer>().on;
			tooltips.Add(new TooltipLine(Mod, "TrialsState", Language.GetTextValue("Mods.NotOriginal.Elite." + (on ? "StateOn" : "StateOff"))) {
				OverrideColor = on ? new Color(255, 110, 90) : Color.Gray,
			});
		}

		public override void AddRecipes() {
			// For characters made before the Omen existed.
			CreateRecipe().AddRecipeGroup(RecipeGroupID.Wood, 5).AddIngredient(ItemID.Lens).AddTile(TileID.WorkBenches).Register();
		}
	}
}
