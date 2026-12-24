# Changelog

## 0.1.0-preview.3 (2026-12-24)


### ⚠ BREAKING CHANGES

* **contracts:** PUT /users/me/disable answers 200 with a body instead of 204. putUsersMeDisable in TypeScript and PutUsersMeDisableAsync in .NET and Unity now return DisableAccountResponse or null.
* **sdk:** the public gaming description no longer includes the 72 studio routes published in Preview 2. The generated JavaScript client drops those methods, including getStudios() and getStudiosStudioIdAppsAppIdIntegrations(). A Preview 2 caller that upgrades and calls one gets a TypeError before any request is sent, and TypeScript rejects the call because the method is absent from RestApi. The native bindings lose the same operations. Callers stay on Preview 2 or move to the studio surface that publishes them.
* **sdk:** a batcher constructed without a consent mode now queues and sends nothing. Set the mode to Essential for anonymous launch and health events, or to Extended once the player has opted in.

### Features

* **cli:** add private studio upload commands
* **cli:** audit protected historical release cuts
* **cli:** check the web page origin in setup check for js
* **cli:** import a Studio config with haiven setup config import
* **cli:** separate the public release profile
* **cli:** support Grok, Gemini and OpenCode skill installation
* **docs:** publish each release's Studio onboarding manifest by version
* **docs:** publish the Studio SDK onboarding manifest
* **promotion:** gate public main writers on an inbound contribution ledger
* **release:** build and publish compiled binaries in a re-entrant promotion deployment
* **release:** publish the SDK changelog publicly
* **sdk:** accept environment_id as the /v0 config id
* **sdk:** accept environmentId beside integrationId
* **sdk:** add a consent mode to the event batchers, Disabled by default
* **sdk:** declare and filter member chats in a peer-to-peer session
* **sdk:** publish the sandbox reward marker
* **sdk:** send X-Haiven-Environment-Key and deprecate X-Haiven-Integration-Key until v0.1.0, the general release after the preview line, not the November 2026 tag
* **sdk:** ship public agent integration guidance


### Bug Fixes

* **bossroom:** keep the unity-mcp editor package out of the public manifest
* **ci:** let the binary build plan read the promotion review receipt
* **ci:** reject links in API rehearsal inputs
* **ci:** reject links in API rehearsal inputs
* **ci:** sync protected main merges into integration
* **codegen:** keep public setup titles after contracts #250
* **contracts:** accept appId and gameId on snapshot readers
* **docs:** pin SDK Git links to the documented release
* **docs:** refresh sandbox from the published SDK preview
* **guidance:** align setup wording with deployment terminology
* **release:** accept generated onboarding manifests in protected checker
* **release:** accept versioned onboarding manifests in protected checker
* **release:** defer carried CLI until destination recovery
* **release:** refuse a one-parent cut that changes a version
* **release:** require reviewed CLI destination identity
* **release:** review CLI source on the promotion PR
* **release:** review preview.3 public changelog wording
* **scripts:** request a classic age identity from age-keygen
* **sdk:** restore offline saves and chat, validate CLI setup and uploads
* **sdk:** use environment routes for server rewards
* **site:** keep a released round's API archive once main names it


### Documentation

* **agents:** explain game environments versus Haiven deployments
* **cli:** add developer and agent quickstarts
* **release:** document versioned onboarding manifest exemption
* **sdk:** add analytics and telemetry handcoding guides
* **sdk:** add handcoded rewards and player-access guides
* **sdk:** add platform-specific handcoding guides
* **sdk:** add realtime and session handcoding guides
* **sdk:** address promotion review guidance
* **sdk:** connect handcoding guides across SDK entry points
* **sdk:** document public source shadow branches
* **sdk:** guide account linking and credential lifecycle
* **sdk:** retain deprecated aliases through v0.1.0 GA
* **sdk:** show the environment field each engine's config carries


### Miscellaneous

* **contracts:** update the contracts pin to include the build storage limit

## 0.1.0-preview.2 (2026-12-09)


### ⚠ BREAKING CHANGES

* **sdk:** game id arguments and gameId members are removed from every SDK. Configure the client with the environment id from Studio; the SDK derives the game from it.
* **p2p:** CreateAsync and JoinAsync no longer throw while the attached socket is still authenticating; they wait for it.
* **contracts:** generated contract type names no longer end in V0 or V1. Wire schema titles and JSON field names are unchanged.
* **sdk:** Preview 2 reads status emoji as objects, replaces the announcement read cursor with per-announcement acknowledgements, and requires visibility when creating a community. See the [Preview 2 upgrade guide](https://docs.haiven.gg/upgrade/preview-2).
* **contracts:** advance the contracts pin past durable game credentials

### Features

* **cli:** setup, setup check, and explain for API and SDK codes
* **codegen:** emit error guidance and onboarding manifest for every target
* **conformance:** SDK-GUIDE requirements and gaming-client guidance scenarios
* **contracts:** put each contract major in a version namespace
* **cpp,unreal:** error guidance, client codes and environment presets
* **dotnet,unity:** error guidance, client codes and environment presets
* **godot:** error guidance, client codes and environment presets
* **handoff:** add revoked and refused restart reasons in every SDK
* **handoff:** sign in from one desktop call
* **release:** backfill release assets onto an earlier tag
* **release:** name every download as source or binary
* **release:** publish cross-platform SDK binaries
* **release:** release the JavaScript and C++ SDKs with the other targets
* **release:** rename published downloads to the -source naming
* **release:** ship a target patch only to the targets it fixes
* **release:** stamp the released version into versioned doc links
* **sdk:** await realtime requests like REST calls in every SDK
* **sdk:** port the credential lifecycle to JavaScript and Godot
* **shadow:** build licensed targets through public shadow workflows


### Bug Fixes

* **bossroom:** point overlay docs link at the v0.1.0-preview.1 tag
* **chat:** port the session chat filter to JavaScript, C++, Unreal and Godot
* **chat:** settle held messages on chat.message.moderated in every SDK
* **ci:** count module-file symlinks as policy inputs
* **ci:** gate changed API inputs on archive match, case-sensitive eligibility, JSON-object archives
* **ci:** gate IP rehearsal policy and API-generator changes behind approval
* **ci:** report the SDK IP scan apart from the policy approval
* **codegen:** escape markup in C# contract doc summaries
* **contracts:** accept a null status emoji id and imageUrl
* **contracts:** accept Preview 1 nested content safety
* **contracts:** compile Preview 1 node accessors alone
* **contracts:** decode Preview 1 Blueprint join codes
* **contracts:** keep a JsonObject child's stored JSON names
* **contracts:** keep a plain JSON node's stored key policy
* **contracts:** keep a stored key policy beside a writer
* **contracts:** keep copied Preview 1 nodes and nested nulls
* **contracts:** keep null on described nullable oneOf fields
* **contracts:** keep plain scalar keys and call WriteJson first
* **contracts:** keep Preview 1 JSON nodes on refresh and join
* **contracts:** keep Preview 1 object accessors for refresh and join
* **contracts:** keep Preview 1 REST signatures and raw C++ strings
* **contracts:** refresh preview attestation digests
* **contracts:** reject a non-object required field on write
* **contracts:** reject invalid preview fields and default new filters
* **contracts:** require null status emoji id and imageUrl
* **contracts:** require the chat custom emoji id and imageUrl
* **contracts:** visit stored JSON type info and plain primitive keys
* **contracts:** write a JsonObject without reflection
* **contracts:** write a populated JsonObject without reflection
* **contracts:** write a stored collection with its declared type
* **contracts:** write a stored dictionary as an object
* **contracts:** write JsonObject children with the SDK names
* **contracts:** write nested content safety through the generated codec
* **contracts:** write nested stored values with their generated names
* **contracts:** write stored REST values with their generated names
* **handoff:** drop a replaced credential before the port binds
* **js:** avoid whitespace in the packaged session test
* **js:** gate TelemetryReporter on the host's consent mode
* **p2p:** CreateAsync/JoinAsync wait for the game socket to sign in; precise errors and App ID docs
* **p2p:** keep a refusal seen in FrameReceived and let create/join own the sign-in wait
* **realtime:** skip abandoned, replaced and timed-out frames when flushing
* **release:** attest the haiven.gg guidance header
* **release:** follow-ups to the versioned release links
* **release:** hold public source pushes while release assets are pending
* **release:** limit sdk-public-release to main instead of required reviewers
* **release:** pass the public release writer key to the publisher
* **release:** refuse Git and Go dependency URLs pinned with &#64;v&lt;version&gt;
* **release:** require the original promoted source commit
* **release:** restore the published Preview 1 stamps
* **release:** scope binary builds and uploads by destination
* **release:** use pinned Mise Python on Ubuntu 26.04
* **sdk:** identify JavaScript and Unity builds on connection
* **sdk:** record Preview 1 contract bytes in the gaming attestation
* **setup:** verify the Unity Git install pin
* **shadow:** match shadow runner labels ignoring case
* **shadow:** separate pull-request source keys and read App repos with its token
* **site:** keep {version} in download names while the pinned release is legacy
* **site:** resolve each target to its latest patch in the release round
* **spec:** keep SDK-HANDOFF-12 aligned with contracts
* **unreal:** isolate rotation and Lyra credentials
* **unreal:** run token expiry checks on schedule


### Documentation

* add a guide for signing a game in against the local site
* **engines:** add a get started section for the sign-in page
* **engines:** resume a saved Unreal credential before browser sign-in
* **promotion:** start a new event after a policy change lands on main
* **reference:** refresh C# REST line anchors
* **release:** document CLI tag verification
* **sdk:** add quickstarts to the .NET, Godot, JS and Unity READMEs
* **sdk:** correct API endpoints and hosts across engine docs
* **sdk:** document Preview 2 contract migration
* **sdk:** document the Preview 2 REST list and request type changes
* **sdk:** explain how to obtain an integration id
* **sdk:** keep the integration id page environment-agnostic
* **sdk:** note that revoking signs the player out of all games
* **sdk:** publish installation instructions in release readmes
* **sdks:** point the SDK and demo READMEs at the release the docs install
* **sdk:** stop teaching the game's public number
* **sdk:** tell haiven.gg readers how to set up without a site switch
* **sdk:** use Environment ID in setup guides
* **sdk:** verify the Godot source build and clarify release checksums
* **site:** add feature pages and per-engine chat, MOTD and entitlements pages
* **site:** apply Haiven branding to SDK docs
* **site:** cover public SDK installs and reference languages
* **site:** describe both handoff bearer outcomes
* **site:** explain player and game-server authentication
* **site:** generate setup, troubleshooting and downloads from the manifest
* **site:** name the installed SDK release through one variable
* **site:** show CLI installers and production Unity endpoints
* **site:** update footer copyright to Haiven Inc
* **spec:** list JavaScript and Godot among the credential socket runners
* **spec:** name only the v0 contract major in the GDScript rows
* **unity:** align Boss Room with production endpoints
* **unity:** lead with the tagged Git URL install
* **unity:** stop offering the haiven-unity-core download
* **unity:** stop retrying every AuthenticationFailed code in the sample


### Code Refactoring

* **sdk:** read the game from the environment id


### Miscellaneous

* **contracts:** advance the contracts pin past durable game credentials

## 0.1.0-preview.1 (2026-11-20)


### Features

* **bossroom:** add configurable player builds
* **bossroom:** add the demo template manifest and ship it with the SDK release
* **bossroom:** consolidate current Haiven surfaces
* **bossroom:** import the Boss Room LFS assets into demos/bossroom
* **bossroom:** port the public Boss Room work into the source tree
* **bossroom:** rewards drawer, claimed state, chat sign-in, and ordered unlocks
* **chat:** expose session channel filter
* **cli:** import the CLI source under cli/
* **demos:** add sign-in to the Godot demo
* **demos:** align Boss Room and Lyra parity
* **demos:** build Boss Room and Lyra from an upstream pin plus Haiven patches
* **docs-site:** deploy the staging SDK docs site
* **docs:** archive public API specs by SDK version
* **godot:** add portable desktop export presets for the demo
* **godot:** return demo sign-in through the frontend callback
* **lyra:** bring the Lyra demo to Boss Room parity
* **lyra:** map entitlements to items at assemble time
* **p2p:** move peer connection attempts into the SDK core
* **p2p:** signal epochs and SDP fragments
* **release:** add a haiven-sdk-cpp source deployment target
* **release:** add IP-safe SDK promotion automation
* **release:** derive every public SDK and demo repository wholly from the source tree
* **release:** promote the JavaScript SDK to haiven-sdk-js
* **release:** put every public target on the SDK version line
* **release:** report public target status on the standing SDK release PR
* **release:** ship public SDK release assets and optional source from one reviewed workflow
* **release:** upload the LFS objects a promoted target's store lacks
* **sdk:** add a credential store seam and resume-before-handoff
* **sdk:** consolidate the SDK readiness milestone across engines
* **sdk:** consolidate thin phase delivery
* **sdk:** Friday demo aggregate: Unity 2022.3 minimum, Boss Room and Lyra sign-in
* **sdk:** P2P sessions controller, Unity WebRTC transport and Netcode sample
* **sdk:** port the open public-repository edits into the source tree
* **sdk:** prepare the public early-user preview
* **session:** classify a game socket close before reconnecting
* **site:** add the Docusaurus docs site
* **site:** render the per-language API reference
* **unity:** add existing-project starter runner


### Bug Fixes

* **analytics:** accept the published sdk.error event
* **bossroom:** chat on the room's own channel inside a Haiven room
* **bossroom:** persist community configuration
* **bossroom:** persist config and refine native UI
* **bossroom:** qualify process environment access
* **bossroom:** reconcile consolidated Unity stubs
* **bossroom:** refine standalone chat rail
* **bossroom:** restore independent Haiven drawers
* **bossroom:** stop naming the removed haiven-bossroom tool
* **bossroom:** widen chat log content
* **chat:** hold session chat sends until the participation resumes
* **chat:** send isTyping true and mark the channel open in JS and Godot
* **ci:** verify API archives against the tested merge base
* **cli:** preserve existing release assets on retry
* **cli:** route public automation to standalone projects
* **codegen:** accept current nullable chat contracts
* **codegen:** escape Doxygen placeholders in generated comments
* **codegen:** name only public sources in generated banners
* **docs-site:** deploy docs.haiven.gg from a tree that contains the site
* **docs:** preserve reviewed archives across projector changes
* **dotnet:** leave the P2P controller idle when entering fails after a socket loss
* **dotnet:** settle analytics flushes when the scheduler refuses to start
* **godot:** default demo sign-in to the registered 47615 redirect
* **godot:** send the demo MOTD integration id
* **js:** use the generated TelemetryAnnotation
* **lyra:** open playable gameplay and add a development launcher
* **make:** fail check-csharp when any of its test runs fails
* **p2p:** end on refused credentials, repeat lost admissions, settle refused signals
* **p2p:** treat a disposed game session as a dropped socket
* **release:** base public promotion targets on sdk-dev and narrow the token
* **release:** hold public SDK publication behind a real review gate
* **release:** keep internal source paths and sandbox ids out of public files
* **release:** keep private references out of promoted SDK files
* **release:** refuse an undeclared overwrite between promotion mappings
* **release:** refuse CI run ids and private specification paths in promoted files
* **release:** scan UTF-16, compressed and look-alike text in promoted files
* **release:** write SHA256SUMS with LF line endings on every platform
* **sdk:** port public-only target edits into the source tree
* **sdk:** reject credentials before staging release patches
* **sdk:** restrict public API docs to gaming operations
* **sdk:** retry invalid_token on a fresh socket
* **sdk:** show configured promotion bases in release status
* **site:** give link previews a whole sentence and a social card
* **site:** highlight every fence language the docs use
* **unity:** keep realtime acknowledgements flowing
* **unity:** keep the Apache-2.0 license that haiven-sdk-unity added
* **unreal-chat-starter:** center panel on UE 5.8, quote realtime URLs, dark theme
* **unreal:** honor realtime credential closes
* **unreal:** recheck the player before loot for a settled saved claim
* **unreal:** reconnect realtime with backoff and keep the public MOTD read
* **version:** reject empty SDK stamp


### Documentation

* **agents:** reconcile collaboration baseline into sdk-dev
* **bossroom:** add the Boss Room demo pack
* **bossroom:** cite PR #166 instead of rewritten commit hashes
* **bossroom:** split the demo's licenses by path in a NOTICE
* **ci:** say sdk-dev already carries promotion-pr.yml
* **contributing:** add the conformance section
* correct SDK code owners
* define SDK collaboration ownership
* **demos:** clarify release and editor setup
* **design:** make designer brief actionable
* **godot:** name the desktop player zips the release pipeline builds
* **handoff:** state the auth.failure retry rule
* **js:** export root types TypeDoc looks up
* **promotion:** point public sdk repos at main
* **release:** say public SDK releases come from the central workflow
* **sdk:** describe central releases in public READMEs
* **sdk:** drop retired per-repository CI from public docs
* **sdk:** record internal evaluation of com.haiven.sdk 0.0.0 at 6cd0e6df66370f43ba76de31149597d3587eb79c for Unity 2022.3.62f2
* **sdk:** show conformance coverage in public READMEs
* share SDK repository ownership
* **site:** add the haiven CLI install page
* **site:** add Unity, Unreal and Godot integration and demo pages
* **site:** document CLI demo commands for Lyra and Godot
* **site:** install from the public SDK repositories
* **specs:** specify the Unity binary package pipeline
* **unity:** add existing-project quickstart
* **unity:** define Boss Room Netcode phase 0
* **unity:** define public alpha distribution
* **versioning:** describe the central release instead of Release-As bumps
* **versioning:** say sdk-dev carries version.txt after the merge-back

## 0.1.0 (2026-11-11)


### Features

* **sdk:** consolidate the SDK readiness milestone across engines
  * Shared in-game SDK foundation.
  * Unity target and rewards surface.
  * JavaScript/Web target and rewards surface.
  * Analytics batching and the Unity scheduler.
  * Reward claims across supported SDKs.
  * Unreal plugin and Blueprint delivery.
  * Headless chat with sends that survive a reconnect.
  * The same change also brings the `gaming-client/v0` client conformance corpus and SDK spec into this repository, and the Godot readiness integration (rewards, analytics, identity, message-of-the-day, transport, account-link modal, and the deterministic addon package).


### Bug Fixes

* **ci:** register the contracts clone as an initialized submodule
* **unreal:** make FChatCore::HandleClosed safe against re-entrant SetAccessToken/Logout


### Documentation

* **agents:** adopt the stay-on-task and who-decides rules
* **design:** make SDK designer brief actionable
* **js:** mark TelemetryReporter experimental until its design is accepted
* **release:** correct PR 157 follow-up references
* **unity:** propose optional Netcode integration
