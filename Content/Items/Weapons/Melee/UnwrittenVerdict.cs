using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;
using NotOriginal.Common.GlobalNPCs;
using NotOriginal.Common.Players;
using NotOriginal.Common.Templates;
using NotOriginal.Common.Utilities;
using NotOriginal.Content.Buffs;
using NotOriginal.Content.Items.Materials;
using NotOriginal.Content.Projectiles;

namespace NotOriginal.Content.Items.Weapons.Melee
{
	/// <summary>Swings cycle three words: a beam to the cursor, a star burst at the cursor, then a freeze and five judgment pillars.</summary>
	public class UnwrittenVerdict : W5Sword
	{
		public override void SetDefaults() => Sword(380, 22, 7f, ItemRarityID.Purple, Item.sellPrice(gold: 40), 62);

		public override bool? UseItem(Player player) {
			if (!player.ItemAnimationJustStarted) {
				return null;
			}
			Wave7Player w = player.GetModPlayer<Wave7Player>();
			int word = w.verdictWord;
			w.verdictWord = (word + 1) % 3;
			CombatText.NewText(player.Hitbox, new Color(255, 240, 200), Mod.GetLocalization("Misc.Verdict" + word).Value, true);
			if (player.whoAmI != Main.myPlayer) {
				return null;
			}
			IEntitySource src = player.GetSource_ItemUse(Item);
			int dmg = player.GetWeaponDamage(Item);
			Vector2 cursor = Main.MouseWorld;
			switch (word) {
				case 0:
					W5.Beam(src, player.Center, player.Center + (cursor - player.Center).SafeNormalize(Vector2.UnitX) * 760f, dmg * 3 / 5, player.whoAmI, W5Style.Light, DamageClass.Melee, 18);
					SoundEngine.PlaySound(SoundID.Item72, player.Center);
					break;
				case 1:
					W5.Burst(src, cursor, 150f, dmg * 4 / 5, 6f, player.whoAmI, W5Style.Star, DamageClass.Melee);
					SoundEngine.PlaySound(SoundID.Item9, cursor);
					break;
				default:
					foreach (NPC npc in Main.ActiveNPCs) {
						if (!npc.friendly && npc.Distance(player.Center) < 520f) {
							Wave7NPC.Of(npc).frozen = 90;
						}
					}
					for (int i = -2; i <= 2; i++) {
						Vector2 x = cursor + new Vector2(i * 90f, 0);
						W5.Beam(src, x - new Vector2(0, 640f), x + new Vector2(0, 220f), dmg * 3 / 2, player.whoAmI, W5Style.Light, DamageClass.Melee, 22);
					}
					SoundEngine.PlaySound(SoundID.Item122, cursor);
					break;
			}
			return null;
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<Godspark>(10).AddIngredient(ItemID.LunarBar, 5).AddTile(TileID.LunarCraftingStation).Register();
		}
	}

	/// <summary>UnwrittenVerdict's Terra Blade style slash (see <see cref="SwordSlash"/>).</summary>
	public class UnwrittenVerdictSlash : SwordSlash
	{
		public override int Sword => ModContent.ItemType<UnwrittenVerdict>();

		protected override Color BackColor => new Color(150, 130, 80);
		protected override Color MiddleColor => new Color(255, 240, 190);
		protected override Color FrontColor => new Color(255, 255, 255);
		protected override float ScaleAdder => 1.2f;
		protected override float ScaleMulti => 1f;
		protected override int MaxHits => -1;
	}
}
