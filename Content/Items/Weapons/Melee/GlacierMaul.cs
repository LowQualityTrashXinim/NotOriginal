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
	/// <summary>Four hits freeze a non-boss (Wave7NPC.frozen). Hitting a frozen enemy shatters it: ice burst (200%) and shards.</summary>
	public class GlacierMaul : W5Sword
	{
		public override void SetDefaults() => Sword(62, 34, 8f, ItemRarityID.LightPurple, Item.sellPrice(gold: 5), 56);

		public override void OnHitNPC(Player player, NPC target, NPC.HitInfo hit, int damageDone) {
			Wave7NPC m = Wave7NPC.Of(target);
			int dmg = player.GetWeaponDamage(Item);
			if (m.frozen > 0 && !target.boss) {
				m.frozen = 0;
				Shatter(player, target, dmg);
				return;
			}
			m.frostTime = 180;
			if (++m.frost < 4) {
				return;
			}
			m.frost = 0;
			target.AddBuff(BuffID.Frostburn2, 180);
			if (target.boss) {
				Shatter(player, target, dmg / 2);
			}
			else {
				m.frozen = 120;
				SoundEngine.PlaySound(SoundID.Item30, target.Center);
			}
		}

		private void Shatter(Player player, NPC target, int dmg) {
			SoundEngine.PlaySound(SoundID.Item27, target.Center);
			IEntitySource src = player.GetSource_ItemUse(Item);
			W5.Burst(src, target.Center, 90f, dmg * 2, 6f, player.whoAmI, W5Style.Ice, DamageClass.Melee);
			for (int i = 0; i < 6; i++) {
				W6Shoot.Bolt(src, target.Center, (MathHelper.TwoPi * i / 6f).ToRotationVector2() * 9f, dmg / 3, 1f, player.whoAmI, 8, 0, 0, true);
			}
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<RimeShard>(14).AddTile(TileID.MythrilAnvil).Register();
		}
	}
}
