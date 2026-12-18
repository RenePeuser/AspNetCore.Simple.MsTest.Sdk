# Claude Code skills in the NuGet packages

`AspNetCore.Simple.MsTest.Sdk`, `AspNetCore.Simple.XUnit.V3.Sdk` and `AspNetCore.Simple.TUnit.Sdk` ship the [Claude Code skill](https://code.claude.com/docs/en/skills)
that explains how to use them **inside the `.nupkg`**. Code and skill come from one repository, one release and one
version: a consumer on a given package version gets the skill of exactly that version.

```
this repository                         .nupkg                                       consumer repository
.claude/skills/<skill>/SKILL.md  pack→  claude-skills/<skill>/…            build→    .claude/skills/<skill>/…
(single source)                         build/<PackageId>.targets
                                        buildTransitive/<PackageId>.targets
```

NuGet with `PackageReference` never copies files into the consumer repository (the package stays read-only in
`~/.nuget/packages`), so each package also ships a small targets file that copies the skill on build.

| Package | Skill (folder = `name` in `SKILL.md`) |
|---|---|
| `AspNetCore.Simple.MsTest.Sdk` | `aspnetcore-simple-mstest-sdk` |
| `AspNetCore.Simple.XUnit.V3.Sdk` | `aspnetcore-simple-xunit-v3-sdk` |
| `AspNetCore.Simple.TUnit.Sdk` | `aspnetcore-simple-tunit-sdk` |

The skill is named like its package, so it is obvious where it comes from. Each skill consists of `SKILL.md` (rules,
setup, how to write and fix tests) and `REFERENCE.md` (failure types, settings, `Assert.That` list).

## For consumers

Tell the build where your repository root is, once, in the `Directory.Build.props` at the root:

```xml
<Project>
  <PropertyGroup>
    <ClaudeSkillsRoot>$(MSBuildThisFileDirectory)</ClaudeSkillsRoot>
  </PropertyGroup>
</Project>
```

The next `dotnet build` copies the skills of every referenced package to `.claude/skills/aspnetcore-simple-*/`.
Without `ClaudeSkillsRoot` the solution folder is used when you build a solution; a single project build copies nothing
and says so in a message.

| Property | Default | Meaning |
|---|---|---|
| `ClaudeSkillsRoot` | solution folder, if a solution is built | Folder that contains `.claude/`, usually the repository root |
| `ClaudeSkillsDir` | `$(ClaudeSkillsRoot).claude/skills/` | Full target folder, e.g. `$(MSBuildThisFileDirectory).agents/skills/` |
| `CopyClaudeSkills` | `true` | `false` switches the copy off (per project, per build, or globally) |

`ClaudeSkillsRoot` and `CopyClaudeSkills` are the same properties other packages that ship skills this way use (e.g. the
Siemens packages), so one setting serves all of them.

**Commit or ignore?** Ignore them, they are build output and always match the referenced package version:

```gitignore
# Claude Code skills copied from the AspNetCore.Simple.* packages on build
.claude/skills/aspnetcore-simple-*/
```

Don't name your own skills `aspnetcore-simple-*`.

- **Package update**: the next build copies the new version. Files and skill folders the new version no longer contains
  are deleted (manifest per project in `obj/<config>/<tfm>/claude-skills/<PackageId>.files`). Your own files are never deleted.
- **Package removed**: its skill stays. Delete the `aspnetcore-simple-*` folder by hand.
- **`dotnet clean`** leaves the skills alone, a running Claude Code session keeps them.

## For package authors (this repository)

The skill has one source, the root `.claude/skills/` of this repository (the same folder our own Claude Code session uses).
A project lists the skills it ships as folder names below it:

```xml
<ItemGroup>
  <ClaudeSkill Include="aspnetcore-simple-mstest-sdk" />
</ItemGroup>
```

`dotnet pack` then adds the whole skill folder under `claude-skills/` plus `build/<PackageId>.targets` and
`buildTransitive/<PackageId>.targets` (from [`build/ClaudeSkills/`](../build/ClaudeSkills/), imported for every project
by the root `Directory.Build.targets`). Nothing else to do.

Rules:

- Claude Code only finds **flat** skill folders (`.claude/skills/<name>/SKILL.md`); the folder must start with
  `aspnetcore-simple-` (`ClaudeSkillPrefix`), `dotnet pack` fails otherwise. Give `SKILL.md` the same `name`.
- A skill stands on its own: links only point to files inside its folder, no paths of this repository (`src/…`). The
  consumer has only the skill folder and the package.
- Keep the skill in sync with the readme when an api changes: the skill is what an AI assistant reads before it writes
  a test with the package.
- Pack checks: missing `SKILL.md`, a folder without the prefix, or an own `build/<PackageId>.targets` (NuGet imports only
  one file with that name) fail the pack.

### Trying it locally

```bash
dotnet pack src/AspNetCore.Simple.XUnit.V3.Sdk/AspNetCore.Simple.XUnit.V3.Sdk.csproj -c Release -o ./tmp-feed
```

Reference the package from a scratch project with `./tmp-feed` as source and build it with
`-p:ClaudeSkillsRoot=<scratch folder>/`. If you repack the **same version**, delete it from the NuGet cache
(`~/.nuget/packages/<id>/<version>`) and build with `-nodeReuse:false`: otherwise the old package, without the skill,
is used.
