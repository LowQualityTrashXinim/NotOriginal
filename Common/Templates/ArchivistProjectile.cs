using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace NotOriginal.Common.Templates
{
	/// <summary>Shared tint for Archivist projectiles: ai[2] == 1 marks a replayed "echo" and draws it purple.</summary>
	public abstract class ArchivistProjectile : ModProjectile
	{
		protected bool IsEcho => Projectile.ai[2] == 1f;
		protected Color Tint(Color normal) => IsEcho ? new Color(200, 140, 255, 160) : normal;
	}
}
