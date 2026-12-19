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
	/// <summary>Seed/dart ammo. Hits chill and build frost; 3 within 3 s freezes a non-boss for 1 s.</summary>
	public class FrostbiteBlowgun : W5Gun, IAmmoHooks
	{
		public override void SetDefaults() {
			Gun(22, 26, AmmoID.Dart, 11f, ItemRarityID.Green, Item.sellPrice(silver: 50), SoundID.Item63, 40, 12);
			Item.shoot = ProjectileID.Seed;
		}

		public void AmmoHit(Projectile p, NPC target, NPC.HitInfo hit, int damageDone) {
			W5.ApplyStyleDebuff(target, W5Style.Ice);
			Wave7NPC m = Wave7NPC.Of(target);
			m.frostTime = 180;
			if (++m.frost >= 3) {
				m.frost = 0;
				if (!target.boss) {
					m.frozen = 60;
					SoundEngine.PlaySound(SoundID.Item30 with { Volume = 0.6f }, target.Center);
				}
			}
		}

		public void AmmoAI(Projectile p) {
			if (Main.rand.NextBool(3)) {
				Dust.NewDustPerfect(p.Center, DustID.IceTorch, Vector2.Zero, 100, default, 0.8f).noGravity = true;
			}
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<ShadowAntler>(6).AddIngredient(ItemID.IceBlock, 30).AddIngredient(ItemID.FlinxFur, 4).AddTile(TileID.Anvils).Register();
		}
	}
}
