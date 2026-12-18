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
	/// <summary>Hits plot waypoints (max 4, kept 6 s). The 4th joins all four in a closed loop of beams (150%), then clears.</summary>
	public class Longitude : W5Gun, IAmmoHooks
	{
		public override void SetDefaults() => Gun(120, 18, AmmoID.Bullet, 15f, ItemRarityID.Red, Item.sellPrice(gold: 15), SoundID.Item40, 60, 24);

		public void AmmoHit(Projectile p, NPC target, NPC.HitInfo hit, int damageDone) {
			if (p.owner != Main.myPlayer) {
				return;
			}
			Wave7Player w = Main.player[p.owner].GetModPlayer<Wave7Player>();
			List<Vector2> points = w.longitudePoints;
			if (Main.GameUpdateCount - w.longitudeTime > 360) {
				points.Clear();
			}
			w.longitudeTime = Main.GameUpdateCount;
			points.Add(target.Center);
			for (int i = 0; i < 12; i++) {
				Dust.NewDustPerfect(target.Center, DustID.BlueTorch, Main.rand.NextVector2Circular(3f, 3f), 100, default, 1.2f).noGravity = true;
			}
			if (points.Count < 4) {
				return;
			}
			for (int i = 0; i < 4; i++) {
				W5.Beam(p.GetSource_FromThis(), points[i], points[(i + 1) % 4], p.damage * 3 / 2, p.owner, W5Style.Electric, DamageClass.Ranged, 20);
			}
			SoundEngine.PlaySound(SoundID.Item122, target.Center);
			points.Clear();
		}

		public override void HoldItem(Player player) {
			Wave7Player w = player.GetModPlayer<Wave7Player>();
			if (player.whoAmI == Main.myPlayer && Main.GameUpdateCount - w.longitudeTime <= 360) {
				foreach (Vector2 v in w.longitudePoints) {
					Dust.NewDustPerfect(v, DustID.BlueTorch, Vector2.Zero, 100, default, 1.3f).noGravity = true;
				}
			}
		}

		public override Vector2? HoldoutOffset() => new Vector2(-8f, 0f);

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<StarchartVellum>(12).AddTile(TileID.MythrilAnvil).Register();
		}
	}
}
