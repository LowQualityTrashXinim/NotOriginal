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
	/// <summary>Bow. Arrow hits add halos; at 3, a vertical light beam strikes the target (150%).</summary>
	public class SeraphLongbow : W5Gun, IAmmoHooks
	{
		public override void SetDefaults() => Gun(48, 20, AmmoID.Arrow, 11f, ItemRarityID.Pink, Item.sellPrice(gold: 5), SoundID.Item5, 24, 54);

		public void AmmoHit(Projectile p, NPC target, NPC.HitInfo hit, int damageDone) {
			Wave7NPC m = Wave7NPC.Of(target);
			if (++m.halos < 3) {
				Dust.NewDustPerfect(target.Top - new Vector2(0, 8), DustID.GoldFlame, Vector2.Zero, 100, default, 1.4f).noGravity = true;
				return;
			}
			m.halos = 0;
			if (p.owner == Main.myPlayer) {
				W5.Beam(p.GetSource_FromThis(), target.Center - new Vector2(0, 600f), target.Center + new Vector2(0, 60f), p.damage * 3 / 2, p.owner, W5Style.Light, DamageClass.Ranged, 18);
			}
			SoundEngine.PlaySound(SoundID.Item29 with { Volume = 0.6f }, target.Center);
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.HallowedBar, 12).AddIngredient(ItemID.SoulofLight, 8).AddTile(TileID.MythrilAnvil).Register();
		}
	}
}
