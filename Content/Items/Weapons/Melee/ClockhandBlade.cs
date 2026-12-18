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
	/// <summary>Alternating tick (fast, 60% time) and tock (slow, 140% time, 150% damage) swings; tick→tock hits build overwind.</summary>
	public class ClockhandBlade : W5Sword
	{
		public override void SetDefaults() => Sword(55, 22, 5f, ItemRarityID.LightPurple, Item.sellPrice(gold: 5), 50);

		public override float UseTimeMultiplier(Player player) => player.GetModPlayer<Wave7Player>().tockNext ? 1.4f : 0.6f;

		public override float UseAnimationMultiplier(Player player) => UseTimeMultiplier(player);

		public override bool? UseItem(Player player) {
			if (player.ItemAnimationJustStarted) {
				Wave7Player w = player.GetModPlayer<Wave7Player>();
				w.currentTock = w.tockNext;
				w.tockNext = !w.tockNext;
				SoundEngine.PlaySound(SoundID.Item1 with { Pitch = w.currentTock ? -0.4f : 0.5f }, player.Center);
			}
			return null;
		}

		public override void ModifyHitNPC(Player player, NPC target, ref NPC.HitModifiers modifiers) {
			if (player.GetModPlayer<Wave7Player>().currentTock) {
				modifiers.SourceDamage *= 1.5f;
			}
		}

		public override void OnHitNPC(Player player, NPC target, NPC.HitInfo hit, int damageDone) {
			Wave7Player w = player.GetModPlayer<Wave7Player>();
			if (!w.currentTock) {
				w.tickTime = 45;
				return;
			}
			if (w.overwind >= 4) {
				w.overwind = 0;
				SoundEngine.PlaySound(SoundID.Item37, target.Center);
				for (int i = 0; i < 8; i++) {
					Projectile p = Projectile.NewProjectileDirect(player.GetSource_ItemUse(Item), target.Center, (MathHelper.PiOver4 * i).ToRotationVector2() * 9f,
						ModContent.ProjectileType<CogShrapnel>(), player.GetWeaponDamage(Item) / 2, 2f, player.whoAmI);
					p.DamageType = DamageClass.Melee;
				}
			}
			else if (w.tickTime > 0) {
				w.overwind++;
				w.tickTime = 0;
				CombatText.NewText(player.Hitbox, new Color(255, 200, 90), w.overwind.ToString(), false, true);
			}
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<CogAlloy>(12).AddTile(TileID.MythrilAnvil).Register();
		}
	}

	/// <summary>ClockhandBlade's Terra Blade style slash (see <see cref="SwordSlash"/>).</summary>
	public class ClockhandBladeSlash : SwordSlash
	{
		public override int Sword => ModContent.ItemType<ClockhandBlade>();

		protected override Color BackColor => new Color(120, 80, 20);
		protected override Color MiddleColor => new Color(240, 180, 70);
		protected override Color FrontColor => new Color(255, 235, 170);
	}
}
