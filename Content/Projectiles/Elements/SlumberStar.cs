using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Elements;

namespace NotOriginal.Content.Projectiles.Elements
{
	/// <summary>Stargazer's Drowse: a slow star that drops slugs on whoever is near.</summary>
	public class SlumberStar : Familiar
	{
		protected override int Life => 720;
		protected override Way Way => Way.Follow;
		protected override int Every => 90;
		protected override float Tiles => 3f;
		protected override float Mult => 0.5f;
	}
}
