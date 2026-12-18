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
	/// <summary>Alternating dark/light swings. Dark hits add marks (max 3); light hits detonate them (80% each, void burst).</summary>
	public class EclipseRend : W5Sword
	{
		public override void SetDefaults() => Sword(140, 20, 5f, ItemRarityID.Cyan, Item.sellPrice(gold: 10), 56);

		public override bool? UseItem(Player player) {
			if (player.ItemAnimationJustStarted) {
				Wave7Player w = player.GetModPlayer<Wave7Player>();
				w.eclipseLight = !w.eclipseLight;
			}
			return null;
		}

		public override void MeleeEffects(Player player, Rectangle hitbox) {
			bool light = player.GetModPlayer<Wave7Player>().eclipseLight;
			Dust.NewDustDirect(hitbox.TopLeft(), hitbox.Width, hitbox.Height, light ? DustID.GoldFlame : DustID.Shadowflame, 0, 0, 100, default, 1.2f).noGravity = true;
		}

		public override void OnHitNPC(Player player, NPC target, NPC.HitInfo hit, int damageDone) {
			Wave7NPC m = Wave7NPC.Of(target);
			if (!player.GetModPlayer<Wave7Player>().eclipseLight) {
				m.eclipse = Math.Min(3, m.eclipse + 1);
				return;
			}
			if (m.eclipse > 0) {
				SoundEngine.PlaySound(SoundID.Item119, target.Center);
				W5.Burst(player.GetSource_ItemUse(Item), target.Center, 60f + m.eclipse * 20f, (int)(player.GetWeaponDamage(Item) * 0.8f * m.eclipse), 4f, player.whoAmI, W5Style.Void, DamageClass.Melee);
				m.eclipse = 0;
			}
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<PenumbralSilk>(14).AddTile(TileID.LunarCraftingStation).Register();
		}
	}

	/// <summary>EclipseRend's Terra Blade style slash (see <see cref="SwordSlash"/>).</summary>
	public class EclipseRendSlash : SwordSlash
	{
		public override int Sword => ModContent.ItemType<EclipseRend>();

		private bool Light => Main.player[Projectile.owner].GetModPlayer<Wave7Player>().eclipseLight;

		protected override Color BackColor => Light ? new Color(160, 120, 40) : new Color(60, 20, 110);
		protected override Color MiddleColor => Light ? new Color(255, 220, 110) : new Color(170, 90, 255);
		protected override Color FrontColor => Light ? new Color(255, 250, 220) : new Color(230, 190, 255);
		protected override float ScaleAdder => 1.05f;
		protected override float ScaleMulti => 0.7f;
		protected override int MaxHits => 5;
	}
}
