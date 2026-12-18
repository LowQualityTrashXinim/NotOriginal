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
	/// <summary>Bow. Hits add stings (3 s, max 5; +4% arrow damage each) and sometimes release a bee.</summary>
	public class Swarmstring : W5Gun, IAmmoHooks
	{
		public override void SetDefaults() => Gun(17, 22, AmmoID.Arrow, 8.5f, ItemRarityID.Orange, Item.sellPrice(gold: 1), SoundID.Item5, 22, 40);

		public void AmmoModifyHit(Projectile p, NPC target, ref NPC.HitModifiers modifiers) => modifiers.SourceDamage *= 1f + 0.04f * Wave7NPC.Of(target).stings;

		public void AmmoHit(Projectile p, NPC target, NPC.HitInfo hit, int damageDone) {
			Wave7NPC m = Wave7NPC.Of(target);
			m.stings = Math.Min(5, m.stings + 1);
			m.stingTime = 180;
			if (Main.rand.NextBool() && p.owner == Main.myPlayer) {
				Player owner = Main.player[p.owner];
				Projectile b = Projectile.NewProjectileDirect(p.GetSource_FromThis(), target.Center, Main.rand.NextVector2Circular(4f, 4f), owner.beeType(), owner.beeDamage(p.damage / 3), 0f, p.owner);
				b.DamageType = DamageClass.Ranged;
			}
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.BeeWax, 12).AddIngredient(ItemID.Stinger, 6).AddTile(TileID.Anvils).Register();
		}
	}
}
