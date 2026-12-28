# AI resources

The [Silica AI guide](../ai/README.md) explains the product contract and source layout.
The [Silica skill](../../skills/silica/SKILL.md) explains how to use the typed helpers and extend the supplied index example.
It includes [index reference](../../skills/silica/references/index.md) and a complete [C# example](../../skills/silica/assets/Index.cs).

## Install the skill

Copy the complete `skills/silica` folder to your agent's configured skill directory.
Start a new session if the agent does not load new skills automatically.
Compare an existing copy before replacement. Preserve local changes.
Keep the complete folder, including contracts, installation, compatibility, helpers, manifest, and legal files together.

The release provides `ai/Silica-skill.zip` and `ai/Silica-AI-Kit.zip`. Both contain the same complete skill. Their manifests bind the skill to the release version and native package hashes. Rebuild them with `python tools/PackageSkill.py` after building all native targets.

To uninstall, preserve any needed local changes. Remove only the installed `silica` folder.
This does not change any Epicor Kinetic library or permission.

The native contract is version 2.
Skill instructions do not grant deployment authority.

Epicor is a trademark or registered trademark of Epicor Software Corporation registered in the United States and other countries. Kinetic is a brand of Epicor Software Corporation. Simia is independent and not affiliated with Epicor.
