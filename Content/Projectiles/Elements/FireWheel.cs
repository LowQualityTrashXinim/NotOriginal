using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Elements;

namespace NotOriginal.Content.Projectiles.Elements
{
	/// <summary>Chili-Oil Halberd: a wheel of fire that circles you.</summary>
	public class FireWheel : Familiar
	{
		protected override int Life => 720;
		protected override Way Way => Way.Orbit;
		protected override int Every => 0;
		protected override int Size => 44;

		protected override bool Contact => true;
		protected override bool Bob => false;
	}
}
