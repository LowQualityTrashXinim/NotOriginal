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

namespace NotOriginal.Content.Items.Weapons.Summon
{
	/// <summary>Whip. Tag +8, applied to every enemy within 8 tiles of each whip hit.</summary>
	public class ChainmailWhip : ModItem
	{
		public override void SetDefaults() {
			Item.DefaultToWhip(ModContent.ProjectileType<ChainmailWhipProjectile>(), 52, 2f, 4f, 30);
			Item.rare = ItemRarityID.LightPurple;
			Item.value = Item.sellPrice(gold: 4);
		}

		public override bool MeleePrefix() => true;

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<FleshboundSinew>(6).AddIngredient(ItemID.MythrilBar, 12).AddIngredient(ItemID.Chain, 10).AddTile(TileID.MythrilAnvil).Register();
			CreateRecipe().AddIngredient<FleshboundSinew>(6).AddIngredient(ItemID.OrichalcumBar, 12).AddIngredient(ItemID.Chain, 10).AddTile(TileID.MythrilAnvil).Register();
		}
	}

	public class ChainmailTag : W5Tag, ISummonTag
	{
		public int TagDamage => 8;
	}

	public class ChainmailWhipProjectile : WhipProjectile
	{
		protected override int TagBuff => ModContent.BuffType<ChainmailTag>();
		protected override Color LineColor => new Color(180, 185, 200);

		public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) {
			base.OnHitNPC(target, hit, damageDone);
			foreach (NPC n in Main.ActiveNPCs) {
				if (n.whoAmI != target.whoAmI && n.CanBeChasedBy() && n.Distance(target.Center) < 128f) {
					n.AddBuff(TagBuff, 240);
					Dust.NewDustPerfect(n.Center, DustID.Silver, Vector2.Zero, 100, default, 1.2f).noGravity = true;
				}
			}
		}
	}
}
