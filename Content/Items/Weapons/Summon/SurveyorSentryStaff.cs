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
	/// <summary>Air sentry; every 30 ticks a beam to the target (pins it for 4 s: +15% summon damage).</summary>
	public class SurveyorSentryStaff : W5SentryStaff
	{
		protected override bool PlaceInAir => true;

		public override void SetDefaults() => Sentry(120, ModContent.ProjectileType<SurveyorSentry>(), ItemRarityID.Red, Item.sellPrice(gold: 14));

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<StarchartVellum>(12).AddTile(TileID.MythrilAnvil).Register();
		}
	}

	public class SurveyorSentry : W6AirSentry
	{
		protected override int Rate => 30;
		protected override float Range => 800f;

		protected override void Fire(NPC target) {
			W5.Beam(Projectile.GetSource_FromThis(), Projectile.Center, target.Center, Projectile.damage, Projectile.owner, W5Style.Electric, DamageClass.Summon, 10);
			Wave7NPC.Of(target).pinned = 240;
		}
	}
}
