namespace NotOriginal.Common.Systems
{
	/// <summary>
	/// Resonance effects. Each belongs to an element (the partner's), plus a few that just strengthen the weapon.
	/// Behaviour lives in ResonancePlayer (hits and stats), ResonanceGlobalItem (extra shots) and
	/// ResonanceGlobalProjectile (projectile changes). Tooltip text: Mods.NotOriginal.Resonance.{name}.
	/// </summary>
	public enum ResonancePerk
	{
		// Original nine.
		Echo, Ignite, Frost, Shards, Volley, Vamp, Crit, Haste, Slots,
		// Fire, ice, nature, spore.
		Flashpoint, Shatter, Thornbind, Bloom, Sporeburst, Contagion,
		// Sand, water, electric, star, light, void.
		Sandblast, Gilded, Undertow, Tidal, Arc, Starfall, Comet, Refract, Radiance, Umbral, Rift,
		// Steel, clock, bone, ink, gel, lunar, earth, mirror, wind.
		Sunder, Tick, Reaper, Grave, Inkmark, Bounce, Sticky, Ascend, Overtune, Quake, Heft, Mirror, Gale, Pierce,
		// Summons, and weapon pairs.
		Swarm, Duet,
	}
}
