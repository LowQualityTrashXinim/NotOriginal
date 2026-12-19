using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using NotOriginal.Common.Players;
using NotOriginal.Common.Systems;

namespace NotOriginal.Common.Templates
{
	/// <summary>
	/// A line's Attunement: using it the first time unlocks the line's Resonance perk for good; after that, each use
	/// switches the perk on or off. It's never used up.
	/// </summary>
	public abstract class AttunementItem : ModItem
	{
		public abstract Line Line { get; }

		protected virtual int Rarity => ItemRarityID.Lime;

		public override void SetStaticDefaults() {
			Item.ResearchUnlockCount = 1;
		}

		public override void SetDefaults() {
			Item.width = 28;
			Item.height = 28;
			Item.useStyle = ItemUseStyleID.HoldUp;
			Item.useTime = 30;
			Item.useAnimation = 30;
			Item.rare = Rarity;
			Item.value = Item.sellPrice(gold: 5);
			Item.UseSound = SoundID.Item4;
		}

		public override bool? UseItem(Player player) {
			if (player.whoAmI == Main.myPlayer) {
				AttunementPlayer ap = player.GetModPlayer<AttunementPlayer>();
				string state = ap.Toggle(Line);
				Main.NewText(Language.GetTextValue("Mods.NotOriginal.Progression.Lines.Attune." + state,
					Language.GetTextValue("Mods.NotOriginal.Progression.Lines." + Line + ".Perk")), LineAnnouncements.LineColor(Line));
			}
			return true;
		}

		public override void ModifyTooltips(System.Collections.Generic.List<TooltipLine> tooltips) {
			AttunementPlayer ap = Main.LocalPlayer.GetModPlayer<AttunementPlayer>();
			string key = !ap.unlocked[(int)Line] ? "Locked" : ap.enabled[(int)Line] ? "On" : "Off";
			tooltips.Add(new TooltipLine(Mod, "AttunementState", Language.GetTextValue("Mods.NotOriginal.Progression.Lines.State." + key)) {
				OverrideColor = LineAnnouncements.LineColor(Line)
			});
		}
	}
}
