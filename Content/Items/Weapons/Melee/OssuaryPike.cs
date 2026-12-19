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
	/// <summary>Spear. Hits sometimes (kills always, three times) burst a bone hand up under the nearest other enemy.</summary>
	public class OssuaryPike : W5SpearItem
	{
		public override void SetDefaults() => Spear(32, 26, ModContent.ProjectileType<OssuaryPikeProj>(), ItemRarityID.Green, Item.sellPrice(gold: 1));

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<CursedMarrow>(6).AddIngredient(ItemID.Bone, 40).AddRecipeGroup(RecipeGroupID.IronBar, 6).AddTile(TileID.Anvils).Register();
		}
	}

	public class OssuaryPikeProj : W5Spear
	{
		public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) {
			int n = target.life <= 0 ? 3 : Main.rand.NextBool(4) ? 1 : 0;
			for (int i = 0; i < n; i++) {
				NPC other = W5.ClosestExcept(target.Center, 420f, target.whoAmI) ?? (target.life > 0 ? target : null);
				if (other == null) {
					return;
				}
				Projectile h = Projectile.NewProjectileDirect(Projectile.GetSource_FromThis(), other.Bottom + new Vector2(Main.rand.NextFloat(-10f, 10f), 10f), new Vector2(0, -6f),
					ModContent.ProjectileType<BoneHand>(), Projectile.damage * 3 / 4, 2f, Projectile.owner);
				h.DamageType = DamageClass.Melee;
			}
		}
	}
}
