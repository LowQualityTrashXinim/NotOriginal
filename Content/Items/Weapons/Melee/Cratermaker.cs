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
	/// <summary>Meteor hammer. Falling hits scale with fall speed. Right-click midair dives; the landing makes a crater burst.</summary>
	public class Cratermaker : W5Sword
	{
		public override void SetDefaults() => Sword(26, 30, 7f, ItemRarityID.Green, Item.sellPrice(gold: 1), 48);

		public override bool AltFunctionUse(Player player) => true;

		public override bool CanUseItem(Player player) {
			if (player.altFunctionUse == 2) {
				Wave7Player w = player.GetModPlayer<Wave7Player>();
				if (w.diving || player.velocity.Y == 0f) {
					return false;
				}
				w.diving = true;
				player.velocity.Y = 18f;
				player.velocity.X *= 0.5f;
				SoundEngine.PlaySound(SoundID.Item88 with { Pitch = -0.3f }, player.Center);
			}
			return true;
		}

		public override void HoldItem(Player player) {
			Wave7Player w = player.GetModPlayer<Wave7Player>();
			if (!w.diving) {
				return;
			}
			player.noFallDmg = true;
			player.velocity.Y = Math.Max(player.velocity.Y, 16f);
			Dust.NewDustDirect(player.position, player.width, player.height, DustID.Torch, 0, -3f, 100, default, 1.4f).noGravity = true;
			if (player.velocity.Y == 0f || player.oldVelocity.Y > 0f && player.velocity.Y < player.oldVelocity.Y * 0.5f) {
				w.diving = false;
				SoundEngine.PlaySound(SoundID.Item14, player.Bottom);
				for (int i = 0; i < 30; i++) {
					Dust.NewDustDirect(player.Bottom - new Vector2(60, 8), 120, 8, DustID.Torch, Main.rand.NextFloat(-6f, 6f), -4f, 100, default, 1.6f).noGravity = true;
				}
				if (player.whoAmI == Main.myPlayer) {
					W5.Burst(player.GetSource_ItemUse(Item), player.Bottom, 110f, player.GetWeaponDamage(Item) * 2, 8f, player.whoAmI, W5Style.Fire, DamageClass.Melee);
				}
			}
		}

		public override void ModifyHitNPC(Player player, NPC target, ref NPC.HitModifiers modifiers) {
			if (player.velocity.Y > 2f) {
				modifiers.SourceDamage *= 1f + Math.Min(1f, player.velocity.Y / 16f);
			}
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.MeteoriteBar, 15).AddTile(TileID.Anvils).Register();
		}
	}
}
