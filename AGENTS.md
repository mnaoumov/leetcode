# AGENTS.md

## Filing an issue (for AI agents and humans)

Open issues through the [issue forms](https://github.com/mnaoumov/leetcode/issues/new/choose), not as blank issues.

Filing from the CLI or the API (`gh issue create --body`, or an AI agent filing for you) skips the form, and `gh issue create --template` cannot load an issue form. In that case, open the matching form in [`.github/ISSUE_TEMPLATE/`](https://github.com/mnaoumov/leetcode/tree/HEAD/.github/ISSUE_TEMPLATE), copy every field as a `### <label>` heading in the form's order, and fill in each one. Always state the version you used and your operating system.

## Committing beside work in progress

The owner works on problems by hand, and his work in progress under `src/LeetCode.Problems/` can already be staged, such as a problem folder moved out of `!WIP`. Staging your own files by path is not enough, because a plain `git commit` also takes everything staged before you. Commit with `git commit -m "<message>" -- <your paths>`, which records only those paths and leaves the rest of the index as it was. `git merge` refuses to run while anything is staged, so land a branch whose base is still the tip of `main` with `git commit-tree "<branch>^{tree}" -p main -p <branch>` and `git update-ref refs/heads/main <commit> <old main>`, which never touches the index. Because it never touches the index or the working tree, a checked-out `main` then shows every landed path as a staged change back to its old content. Restore only those paths with `git checkout HEAD -- <landed paths>`, which leaves the owner's staged work alone.

## Writing note properties from the scraper

`tools/leetcode-scraper/scrape.py` edits the frontmatter of existing vault notes, where a property may hold one value (`name: value`) or a list (`name:` followed by `  - value` lines). Read and set a property only through `read_property` and `write_property`, which handle both shapes. A regex such as `^name: (.+)$` misses the list shape, and inserting a line after it adds a second key, which makes the whole frontmatter invalid for Obsidian. Run the scraper's tests with `uv run python -m unittest` in its folder: a bare `python` is not on this machine's PATH.

## Changing the C# code style

`.editorconfig` decides the C# code style, and `LeetCode.slnx.DotSettings` repeats every value that differs from ReSharper's built-in default. A key that is missing there means ReSharper's default, not "same as `.editorconfig`", and ReSharper reports a difference in the editor as "EditorConfig is overriding Code Style settings for this file". So change both files together and never delete the `CodeFormatting` or `CSharpNaming` keys as duplicates. Some pairs are not obvious: `csharp_preserve_single_line_blocks` also gives its value to six ReSharper keys, three `KEEP_EXISTING_..._ARRANGEMENT` and three `PLACE_..._ON_SINGLE_LINE`. It is `true`, because `dotnet format` splits `{ get; set; }` when it is `false`, and the `resharper_` properties under it make ReSharper expand every other block, so auto-properties stay on one line and method bodies do not. To check a change, run `jb cleanupcode` (the `JetBrains.ReSharper.GlobalTools` package) on a copy of a C# file twice, once with only `.editorconfig` and once with only the settings file: both must give the same text.

## Building every problem

A plain `dotnet build` uses the `WIP` configuration (`Directory.Build.rsp`), which compiles only `src/LeetCode.Problems/!WIP`. The `CI` workflow (`.github/workflows/ci.yml`) builds `-c Full` and runs the `tests/` projects, all but the `Bash` category, on every push and pull request, on Windows because the framework runs Bash problems through `bash.exe` and SQL problems through LocalDB; it does not run the problems' own tests, and the Bash tests are left out because the runner has WSL with no Linux distribution. Still, after any change that can break committed problems, such as raising a rule's severity in `.editorconfig`, build every problem with `dotnet build src/LeetCode.Problems/LeetCode.Problems.csproj -c Full` and fix what it reports. Build from a clean `git worktree` of your commit when the owner has work in progress, so his uncommitted files do not change the result. After a push, wait for that workflow's run.

## Keeping the repository's JavaScript CommonJS

Every `.js` file in the repository, the problems' solutions, test cases and tests and the framework's test fixtures, is a CommonJS module that the JavaScript runner loads with `require()`. So the root `package.json` declares `"type": "commonjs"`. With `"type": "module"` Node loads those files as ES modules, where `module.exports = ...` is silently lost and `require()` returns an empty namespace: every JavaScript problem then fails with `test is not a function`, and a test case's `timeoutInMilliseconds` reads as the default. The root tooling is `scripts/*.mts`, run with plain `node`: the `.mts` extension makes a script an ES module whatever `type` says, and a `.ts` one would be read as CommonJS and fail on its first `import`. After a change to any `package.json`, run `dotnet test tests/LeetCode.Framework.Tests --filter FullyQualifiedName~JavaScript`.
