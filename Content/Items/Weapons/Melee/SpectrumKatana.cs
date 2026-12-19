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
	/// <summary>Swings cycle R/G/B. An enemy hit by all three within 2 s takes three crossing light beams (200%).</summary>
	public class SpectrumKatana : W5Sword
	{
		private static readonly Color[] tints = { new Color(255, 80, 80), new Color(90, 255, 120), new Color(90, 150, 255) };

		public override void SetDefaults() => Sword(85, 18, 4f, ItemRarityID.Yellow, Item.sellPrice(gold: 4), 52);

		public override bool? UseItem(Player player) {
			if (player.ItemAnimationJustStarted) {
				Wave7Player w = player.GetModPlayer<Wave7Player>();
				w.spectrum = (w.spectrum + 1) % 3;
			}
			return null;
		}

		public override void MeleeEffects(Player player, Rectangle hitbox) {
			Color c = tints[player.GetModPlayer<Wave7Player>().spectrum];
			Dust.NewDustDirect(hitbox.TopLeft(), hitbox.Width, hitbox.Height, DustID.RainbowMk2, 0, 0, 100, c, 1f).noGravity = true;
		}

		public override void OnHitNPC(Player player, NPC target, NPC.HitInfo hit, int damageDone) {
			Wave7NPC m = Wave7NPC.Of(target);
			m.colors |= 1 << player.GetModPlayer<Wave7Player>().spectrum;
			m.colorTime = 120;
			if (m.colors != 7) {
				return;
			}
			m.colors = 0;
			SoundEngine.PlaySound(SoundID.Item29 with { Pitch = 0.4f }, target.Center);
			float a = Main.rand.NextFloat(MathHelper.Pi);
			for (int i = 0; i < 3; i++) {
				Vector2 d = (a + i * MathHelper.Pi / 3f).ToRotationVector2() * 240f;
				W5.Beam(player.GetSource_ItemUse(Item), target.Center - d, target.Center + d, player.GetWeaponDamage(Item) * 2 / 3, player.whoAmI, W5Style.Light, DamageClass.Melee, 16);
			}
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<RadiantWingscale>(6).AddIngredient<PrismShard>(12).AddTile(TileID.MythrilAnvil).Register();
		}
	}

	/// <summary>SpectrumKatana's Terra Blade style slash (see <see cref="SwordSlash"/>).</summary>
	public class SpectrumKatanaSlash : SwordSlash
	{
		public override int Sword => ModContent.ItemType<SpectrumKatana>();

		private static readonly Color[] tints = { new Color(255, 70, 70), new Color(80, 255, 110), new Color(80, 140, 255) };
		private Color Tint => tints[Main.player[Projectile.owner].GetModPlayer<Wave7Player>().spectrum % 3];

		protected override Color BackColor => Tint * 0.6f;
		protected override Color MiddleColor => Tint;
		protected override Color FrontColor => Color.Lerp(Tint, Color.White, 0.6f);
	}
}
