// Generated from the published Haiven contract schemas. Do not edit by hand.
//
// The nullability of a presence discriminant is deliberate and is NOT derived
// from `required`.

#nullable enable

namespace Haiven.Sdk.Contracts.V0
{
	/// <summary>One item in steps. The setup steps in the order a developer does them.</summary>
	public sealed class SetupManifestEnginesItemStepsItem
	{
		/// <summary>A stable step id: the engine id and a step slug joined by a dot.</summary>
		public string Id { get; set; } = null!;

		/// <summary>What the developer does in this step.</summary>
		public string Title { get; set; } = null!;

		/// <summary>Shell commands a person or agent can run for this step, with placeholders version, integration_id, environment, config_file and asset:&lt;asset id&gt;. Empty when the step happens in an editor or in Studio.</summary>
		public string[] Commands { get; set; } = null!;

		/// <summary>The canonical config keys this step sets.</summary>
		public string[] ConfigKeys { get; set; } = null!;

		/// <summary>How haiven setup check verifies the step, when it can.</summary>
		public string? Check { get; set; }

		/// <summary>The guidance ids shown when the step's check fails.</summary>
		public string[]? Guidance { get; set; }

		/// <summary>The Studio anchor id where the step happens, when it happens in Studio.</summary>
		public string? Studio { get; set; }

		/// <summary>The docs path, relative to the Haiven deployment's docs origin, that explains the step.</summary>
		public string Docs { get; set; } = null!;
	}

	/// <summary>The install assets, recommended first.</summary>
	public sealed class SetupManifestEnginesItemInstall
	{
		/// <summary>A release asset id: the release file name without its version and extension. Source assets end in -source.</summary>
		public string Recommended { get; set; } = null!;

		/// <summary>A release asset id: the release file name without its version and extension. Source assets end in -source.</summary>
		public string? Advanced { get; set; }
	}

	/// <summary>Where the game config Studio hands over lives in the project, and its format. It holds the canonical config keys, spelled as the manifest spells them.</summary>
	public sealed class SetupManifestEnginesItemConfigFile
	{
		/// <summary>The file path, relative to the project root.</summary>
		public string Path { get; set; } = null!;

		/// <summary>json is one object with a member per key; ini is an Unreal config section with key="value" lines; godot-cfg is a Godot ConfigFile section with key="value" lines.</summary>
		public string Format { get; set; } = null!;

		/// <summary>The section that holds the keys, without brackets, for the ini and godot-cfg formats.</summary>
		public string? Section { get; set; }
	}

	/// <summary>One item in engines. The ordered setup steps for each engine.</summary>
	public sealed class SetupManifestEnginesItem
	{
		/// <summary>The engine id.</summary>
		public string Id { get; set; } = null!;

		/// <summary>A display name.</summary>
		public string Title { get; set; } = null!;

		/// <summary>The SDK release target that resolves this engine's asset ids.</summary>
		public string SdkTarget { get; set; } = null!;

		/// <summary>The loopback redirect Studio registers for this engine by default, or null when the engine has no default.</summary>
		public object? DefaultRedirect { get; set; } = null!;

		/// <summary>Where the game config Studio hands over lives in the project, and its format. It holds the canonical config keys, spelled as the manifest spells them.</summary>
		public SetupManifestEnginesItemConfigFile? ConfigFile { get; set; }

		/// <summary>The install assets, recommended first.</summary>
		public SetupManifestEnginesItemInstall? Install { get; set; }

		/// <summary>The setup steps in the order a developer does them.</summary>
		public SetupManifestEnginesItemStepsItem[] Steps { get; set; } = null!;
	}

	/// <summary>One item in config_keys. The canonical game configuration keys. Engine-native config files spell them in their own style.</summary>
	public sealed class SetupManifestConfigKeysItem
	{
		/// <summary>The canonical snake_case key.</summary>
		public string Key { get; set; } = null!;

		/// <summary>Whether every config must set it.</summary>
		public bool Required { get; set; }

		/// <summary>What the key holds.</summary>
		public string Description { get; set; } = null!;
	}

	/// <summary>One item in environments. Every Haiven deployment preset a game can be configured for, including ones that are not available yet.</summary>
	public sealed class SetupManifestEnvironmentsItem
	{
		/// <summary>The Haiven deployment preset name a game config uses.</summary>
		public string Id { get; set; } = null!;

		/// <summary>A display name.</summary>
		public string Title { get; set; } = null!;

		/// <summary>The Haiven deployment code for this preset: sbx, stg, or prd.</summary>
		public string IntegrationEnvironment { get; set; } = null!;

		/// <summary>Whether games can use this Haiven deployment now. An SDK refuses an unavailable one at construction with environment_not_available.</summary>
		public bool Available { get; set; }

		/// <summary>The https origin serving the REST API, sign-in and exchange.</summary>
		public string? Origin { get; set; }

		/// <summary>The host serving the realtime socket.</summary>
		public string? Host { get; set; }

		/// <summary>The https origin of the docs for this Haiven deployment; guidance docs paths are appended to it.</summary>
		public string? DocsOrigin { get; set; }

		/// <summary>Why the Haiven deployment is limited or unavailable.</summary>
		public string? Note { get; set; }
	}

	/// <summary>How an SDK derives each URL from an available Haiven deployment's origin and host.</summary>
	public sealed class SetupManifestUrlTemplates
	{
		/// <summary>A URL template using the placeholders origin and host.</summary>
		public string Rest { get; set; } = null!;

		/// <summary>A URL template using the placeholders origin and host.</summary>
		public string Realtime { get; set; } = null!;

		/// <summary>A URL template using the placeholders origin and host.</summary>
		public string SignIn { get; set; } = null!;

		/// <summary>A URL template using the placeholders origin and host.</summary>
		public string Exchange { get; set; } = null!;
	}

	/// <summary>The ordered setup a game developer follows per engine, and the Haiven deployment presets an SDK derives its URLs from, so the SDKs, the CLI, the docs and Studio show the same steps.</summary>
	public sealed class SetupManifest
	{
		/// <summary>The guidance line this manifest belongs to.</summary>
		public object? GuidanceVersion { get; set; } = null!;

		/// <summary>The Haiven deployment preset used when a config has no environment value.</summary>
		public string DefaultEnvironment { get; set; } = null!;

		/// <summary>How an SDK derives each URL from an available Haiven deployment's origin and host.</summary>
		public SetupManifestUrlTemplates? UrlTemplates { get; set; }

		/// <summary>Every Haiven deployment preset a game can be configured for, including ones that are not available yet.</summary>
		public SetupManifestEnvironmentsItem[] Environments { get; set; } = null!;

		/// <summary>The canonical game configuration keys. Engine-native config files spell them in their own style.</summary>
		public SetupManifestConfigKeysItem[] ConfigKeys { get; set; } = null!;

		/// <summary>The ordered setup steps for each engine.</summary>
		public SetupManifestEnginesItem[] Engines { get; set; } = null!;
	}
}
