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
	/// <summary>Fast blade. Hits add footnotes (max 5); right-click detonates them on every enemy in range (40% per note).</summary>
	public class Footnote : W5Sword
	{
		public override void SetDefaults() => Sword(72, 12, 3f, ItemRarityID.Yellow, Item.sellPrice(gold: 6), 40);

		public override bool AltFunctionUse(Player player) => true;

		public override bool CanUseItem(Player player) {
			Item.noMelee = player.altFunctionUse == 2;
			return true;
		}

		public override bool? UseItem(Player player) {
			if (player.altFunctionUse != 2 || !player.ItemAnimationJustStarted || player.whoAmI != Main.myPlayer) {
				return null;
			}
			int dmg = player.GetWeaponDamage(Item);
			bool any = false;
			foreach (NPC npc in Main.ActiveNPCs) {
				Wave7NPC m = Wave7NPC.Of(npc);
				if (m.footnotes > 0 && npc.Distance(player.Center) < 1200f) {
					W5.Burst(player.GetSource_ItemUse(Item), npc.Center, 50f, (int)(dmg * 0.4f * m.footnotes), 2f, player.whoAmI, W5Style.Ink, DamageClass.Melee);
					m.footnotes = 0;
					any = true;
				}
			}
			if (any) {
				SoundEngine.PlaySound(SoundID.Item103, player.Center);
			}
			return null;
		}

		public override void OnHitNPC(Player player, NPC target, NPC.HitInfo hit, int damageDone) {
			Wave7NPC m = Wave7NPC.Of(target);
			if (m.footnotes < 5) {
				m.footnotes++;
				CombatText.NewText(target.Hitbox, new Color(150, 120, 220), m.footnotes.ToString(), false, true);
			}
		}

		public override void HoldItem(Player player) {
			if (Main.rand.NextBool(4)) {
				foreach (NPC npc in Main.ActiveNPCs) {
					if (Wave7NPC.Of(npc).footnotes > 0) {
						Dust.NewDustDirect(npc.position, npc.width, npc.height, DustID.Shadowflame, 0, -1f, 100, default, 0.8f).noGravity = true;
					}
				}
			}
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<ArchiveFragment>(12).AddTile(TileID.MythrilAnvil).Register();
		}
	}

	/// <summary>Footnote's Terra Blade style slash (see <see cref="SwordSlash"/>).</summary>
	public class FootnoteSlash : SwordSlash
	{
		public override int Sword => ModContent.ItemType<Footnote>();

		protected override Color BackColor => new Color(40, 25, 80);
		protected override Color MiddleColor => new Color(130, 100, 210);
		protected override Color FrontColor => new Color(210, 190, 255);
		protected override float ScaleAdder => 0.95f;
		protected override float ScaleMulti => 0.5f;
	}
}
