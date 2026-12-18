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
	/// <summary>Hits add sand (max 10; slows non-bosses). At 10, a sand burst for 300% and the sand clears.</summary>
	public class SandstormRifle : W5Gun, IAmmoHooks
	{
		public override void SetDefaults() => Gun(70, 12, AmmoID.Bullet, 14f, ItemRarityID.Yellow, Item.sellPrice(gold: 8), SoundID.Item11, 58, 22);

		public void AmmoHit(Projectile p, NPC target, NPC.HitInfo hit, int damageDone) {
			Wave7NPC m = Wave7NPC.Of(target);
			if (++m.sand < 10) {
				Dust.NewDustDirect(target.position, target.width, target.height, DustID.Sand, 0, 0, 0, default, 1f);
				return;
			}
			m.sand = 0;
			if (p.owner == Main.myPlayer) {
				W5.Burst(p.GetSource_FromThis(), target.Center, 80f, p.damage * 3, 5f, p.owner, W5Style.Sand, DamageClass.Ranged);
			}
			SoundEngine.PlaySound(SoundID.Item14, target.Center);
		}

		public override Vector2? HoldoutOffset() => new Vector2(-8f, 0f);

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<PharaohsGilt>(12).AddTile(TileID.MythrilAnvil).Register();
		}
	}
}
