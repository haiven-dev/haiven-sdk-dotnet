// Generated from the published Haiven contract schemas. Do not edit by hand.
//
// The nullability of a presence discriminant is deliberate and is NOT derived
// from `required`.

#nullable enable

namespace Haiven.Sdk.Contracts.V0
{
	/// <summary>How the launcher starts the game.</summary>
	public sealed class DepotBuildLaunch
	{
		/// <summary>Path of the file to start, relative to the install folder.</summary>
		public string Executable { get; set; } = null!;

		/// <summary>Arguments passed to the executable, in order, without a shell.</summary>
		public string[] Arguments { get; set; } = null!;

		/// <summary>Folder the game starts in, relative to the install folder.</summary>
		public string? WorkingFolder { get; set; }
	}

	/// <summary>What Haiven signs when a depot of a game build passes its checks: the game, the depot, the manifest and how to start the game.</summary>
	public sealed class DepotBuild
	{
		/// <summary>Shared contract schema name.</summary>
		public object? SchemaName { get; set; } = null!;

		/// <summary>Shared contract schema version.</summary>
		public object? SchemaVersion { get; set; } = null!;

		/// <summary>Game the build belongs to.</summary>
		public string GameId { get; set; } = null!;

		/// <summary>Depot the manifest belongs to, such as windows.</summary>
		public string Depot { get; set; } = null!;

		/// <summary>SHA-256 digest of the bytes of the haiven.build.v0.DepotManifest protobuf message, as sha256: followed by lowercase hex.</summary>
		public string ManifestId { get; set; } = null!;

		/// <summary>How the launcher starts the game.</summary>
		public DepotBuildLaunch? Launch { get; set; }
	}
}
