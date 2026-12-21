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
	/// <summary>Each summon is a moth pair (one projectile drawn twice): alternating strikes from either side; a pincer (both sides within 1 s) adds 50%.</summary>
	public class DuskwingStaff : W5MinionStaff
	{
		public override void SetDefaults() => Staff(90, ModContent.BuffType<DuskwingBuff>(), ModContent.ProjectileType<DuskwingMoth>(), ItemRarityID.Cyan, Item.sellPrice(gold: 10));

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<PenumbralSilk>(12).AddTile(TileID.LunarCraftingStation).Register();
		}
	}

	public class DuskwingBuff : MinionBuff
	{
		protected override int MinionType => ModContent.ProjectileType<DuskwingMoth>();
	}

	public class DuskwingMoth : W7Minion
	{
		protected override int BuffType => ModContent.BuffType<DuskwingBuff>();

		// Minions only deal contact damage when this returns true (tModLoader's default is false).
		public override bool MinionContactDamage() => true;

		public override string Texture => "NotOriginal/Content/Items/Weapons/Summon/MothMinion";

		public override void SetStaticDefaults() {
			base.SetStaticDefaults();
			Main.projFrames[Type] = 2;
		}

		public override void SetDefaults() {
			base.SetDefaults();
			Projectile.width = 22;
			Projectile.height = 20;
			Projectile.usesLocalNPCImmunity = true;
			Projectile.localNPCHitCooldown = 12;
		}

		private bool LightSide => Timer % 40 < 20;

		protected override void Attack(Player owner, NPC target) {
			float side = LightSide ? 1f : -1f;
			MoveTowards(target.Center + new Vector2(side * 90f * (float)Math.Cos(Timer * 0.16f), -20f), 15f, 6f);
			Projectile.spriteDirection = Projectile.velocity.X >= 0 ? 1 : -1;
		}

		public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers) {
			Wave7NPC m = Wave7NPC.Of(target);
			int sideBit = LightSide ? 1 : 2;
			if ((m.colors | sideBit) == 3 && m.colorTime > 0 && m.colors != sideBit) {
				modifiers.SourceDamage *= 1.5f;
				m.colors = 0;
			}
			else {
				m.colors = sideBit;
				m.colorTime = 60;
			}
		}

		public override Color? GetAlpha(Color lightColor) => LightSide ? new Color(255, 230, 160) : new Color(150, 110, 220);
	}
}
