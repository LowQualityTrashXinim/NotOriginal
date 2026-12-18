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
using NotOriginal.Common.GlobalProjectiles;
using NotOriginal.Common.Players;
using NotOriginal.Common.Templates;
using NotOriginal.Common.Utilities;
using NotOriginal.Content.Buffs;
using NotOriginal.Content.Items.Materials;
using NotOriginal.Content.Projectiles;

namespace NotOriginal.Content.Items.Weapons.Ranged
{
	/// <summary>Bullet hits split into two homing shards (40%), which split into two more when they break.</summary>
	public class VortexCascade : W5Gun, IAmmoHooks
	{
		public override void SetDefaults() => Gun(85, 8, AmmoID.Bullet, 15f, ItemRarityID.Red, Item.sellPrice(gold: 12), SoundID.Item11, 62, 24);

		public void AmmoHit(Projectile p, NPC target, NPC.HitInfo hit, int damageDone) {
			if (p.owner != Main.myPlayer) {
				return;
			}
			for (int i = -1; i <= 1; i += 2) {
				W6Shoot.Bolt(p.GetSource_FromThis(), target.Center, p.velocity.SafeNormalize(Vector2.UnitX).RotatedBy(i * 0.9f) * 9f, p.damage * 2 / 5, 0f, p.owner, 1, 1, 2, true);
			}
		}

		public override bool CanConsumeAmmo(Item ammo, Player player) => !Main.rand.NextBool(4);

		public override Vector2? HoldoutOffset() => new Vector2(-8f, 0f);

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.LunarBar, 12).AddIngredient(ItemID.FragmentVortex, 18).AddTile(TileID.LunarCraftingStation).Register();
		}
	}
}
