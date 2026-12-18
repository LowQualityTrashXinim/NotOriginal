using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Players;
using NotOriginal.Common.Templates;
using NotOriginal.Content.Items.Materials;

namespace NotOriginal.Content.Items.Weapons.Melee
{
	/// <summary>Each swing lunges you forward; hits during the lunge deal 30% more.</summary>
	public class SandstrideScimitar : W5Sword
	{
		public override void SetDefaults() => Sword(24, 22, 4f, ItemRarityID.Green, Item.sellPrice(gold: 1));

		public override bool? UseItem(Player player) {
			if (player.ItemAnimationJustStarted && player.whoAmI == Main.myPlayer) {
				Wave5Player w5 = player.GetModPlayer<Wave5Player>();
				if (Math.Abs(player.velocity.X) < 9f) {
					player.velocity.X = player.direction * 9f;
				}
				w5.lungeTimer = 14;
				for (int i = 0; i < 6; i++) {
					Dust.NewDustDirect(player.BottomLeft - new Vector2(0, 8), player.width, 8, DustID.Sand, -player.direction * 2f, -1f).noGravity = true;
				}
			}
			return null;
		}

		public override void ModifyHitNPC(Player player, NPC target, ref NPC.HitModifiers modifiers) {
			if (player.GetModPlayer<Wave5Player>().lungeTimer > 0) {
				modifiers.SourceDamage *= 1.3f;
			}
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<MirageSilk>(12).AddTile(TileID.Anvils).Register();
		}
	}

	/// <summary>SandstrideScimitar's Terra Blade style slash (see <see cref="SwordSlash"/>).</summary>
	public class SandstrideScimitarSlash : SwordSlash
	{
		public override int Sword => ModContent.ItemType<SandstrideScimitar>();

		protected override Color BackColor => new Color(150, 110, 50);
		protected override Color MiddleColor => new Color(230, 190, 110);
		protected override Color FrontColor => new Color(255, 240, 190);
		protected override float ScaleAdder => 0.85f;
		protected override float ScaleMulti => 0.4f;
		protected override int MaxHits => 3;
	}
}
