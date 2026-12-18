using System.IO;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent.Bestiary;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Templates;
using NotOriginal.Content.Tiles;

namespace NotOriginal.Content.Items.Placeable
{
	public class SovereignTrophyItem : W6TrophyItem
	{
		protected override int TileType => ModContent.TileType<SovereignTrophy>();
	}
}
