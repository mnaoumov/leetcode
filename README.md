# leetcode

All [my LeetCode](https://leetcode.com/mnaoumov/) tasks solved

## Name

![](https://badges.peiyuan.ch/leetcode/mnaoumov/name)

## Ranking

![](https://badges.peiyuan.ch/leetcode/mnaoumov/ranking)

## Accepted Rate

![](https://badges.peiyuan.ch/leetcode/mnaoumov/rate?difficulty=all) ![](https://badges.peiyuan.ch/leetcode/mnaoumov/rate?difficulty=easy) ![](https://badges.peiyuan.ch/leetcode/mnaoumov/rate?difficulty=medium) ![](https://badges.peiyuan.ch/leetcode/mnaoumov/rate?difficulty=hard)

## Solved Problems

![](https://badges.peiyuan.ch/leetcode/mnaoumov/solved?difficulty=all) ![](https://badges.peiyuan.ch/leetcode/mnaoumov/solved?difficulty=easy) ![](https://badges.peiyuan.ch/leetcode/mnaoumov/solved?difficulty=medium) ![](https://badges.peiyuan.ch/leetcode/mnaoumov/solved?difficulty=hard)

## Submissions

![](https://badges.peiyuan.ch/leetcode/mnaoumov/submission?accepted=true&difficulty=all) ![](https://badges.peiyuan.ch/leetcode/mnaoumov/submission?accepted=true&difficulty=easy) ![](https://badges.peiyuan.ch/leetcode/mnaoumov/submission?accepted=true&difficulty=medium) ![](https://badges.peiyuan.ch/leetcode/mnaoumov/submission?accepted=true&difficulty=hard)

![](https://badges.peiyuan.ch/leetcode/mnaoumov/submission?accepted=false&difficulty=all) ![](https://badges.peiyuan.ch/leetcode/mnaoumov/submission?accepted=false&difficulty=easy) ![](https://badges.peiyuan.ch/leetcode/mnaoumov/submission?accepted=false&difficulty=medium) ![](https://badges.peiyuan.ch/leetcode/mnaoumov/submission?accepted=false&difficulty=hard)

## Layout

| Path | What it holds |
| --- | --- |
| `src/LeetCode.Framework` | Shared test infrastructure: test bases for C#, SQL, Bash and JavaScript problems, class design, data structures, helpers, algorithm templates |
| `src/LeetCode.Problems` | The problems, one folder each: `ISolution.cs`, `Solution<n>.cs` per attempt, `TestCase<n>.json`, `Tests.cs` |
| `src/LeetCode.Problems/<nn>` | Solved problems, bucketed by the first two digits of their number: `00/0001 Two Sum`, `39/3963 ...` |
| `src/LeetCode.Problems/!WIP` | The working set, the problems being worked on now |
| `src/LeetCode.Problems/!Unnumbered` | Problems LeetCode gives no number |
| `src/LeetCode.Problems/testcase.schema.json` | The test case schema; a test case with `"kind": "classDesign"` is checked as a class design one |
| `tests/` | Tests of the framework and of the tools |
| `tools/` | `TemplateGenerator` (new problem folders), `LeetCodeExporter` (copies a solution in LeetCode's format), `TestCaseExporter` (rewrites test case files), `leetcode-scraper` (problem and contest notes for the vault), `bookmarklet` |
| `package.json`, `scripts/` | The npm tooling of the repository itself: the dependency check (`npm run check:dependencies`) |

## Building

`LeetCode.slnx` has two configurations:

1. `WIP`, the default, compiles only `!WIP`, so builds and test runs stay fast.
2. `Full` compiles every problem: `dotnet build -c Full`, `dotnet test -c Full`.

The `CI` workflow builds every problem in `Full` and runs the tests of the framework and the tools on every push and pull request.

The JavaScript problems run on Node.js, so `node` and `npm` must be on `PATH`: the first build runs `npm ci` in `src/LeetCode.Framework/JavaScript` to restore `node_modules`, which is not committed.

`npm ci` at the root, then `npm run check:dependencies`, checks every npm package of the repository, the nested JavaScript one included: it fails on any `npm audit` advisory and on any `npm warn` line of an install. A finding with no fix yet goes in `dependency-check-exceptions.json`, with a reason and an expiry date. It needs the network.

A problem moves into `!WIP` to be worked on and back into its bucket when it is done: `TemplateGenerator finish <number>...` moves `!WIP/NNNN Title` to `NN/NNNN Title` (with no number it lists the `!WIP` problems to pick from). The bucket is searched by problem number, so a folder stored under another title counts as the destination: `finish` then asks whether to merge into it (stored files stay, new test cases are added, a differing file is written beside it as `<name>.new`), overwrite it after showing a diff, or skip. It ends with a count of what moved and what failed, and exits non-zero on any failure. Generating a problem that is stored already reuses its folder instead: a solved one moves back from its bucket into `!WIP`, every stored solution is kept, only the test cases that are new are added, and any other generated file that differs from the stored one, such as `ISolution.cs` after a signature change, is written beside it as `<name>.new` for you to reconcile. Within a problem folder, `Solution<n>` and `TestCase<n>` are padded to the width of the largest number, so they sort in order.

## See also

| Project | Features | How `leetcode` differs |
| --- | --- | --- |
| [`doocs/leetcode`](https://github.com/doocs/leetcode) | Solutions to every problem in many languages, C# among them; a Chinese and an English write-up per problem; a documentation site | Same goal as: an archive of solutions; one author's C#, SQL, Bash and JavaScript solutions, every attempt kept as its own file; JSON test cases run locally by `dotnet test`; no write-ups |
| [`LeetCode for VS Code`](https://github.com/LeetCode-OpenSource/vscode-leetcode) | VS Code extension; browse, test and submit problems from the editor | Covers part of: creating a problem's starting files; generates a .NET folder with the problem's test cases and runs them offline; no submit |
| [`leetcode-cli`](https://github.com/clearloop/leetcode-cli) | Command line tool; pick, edit, test and submit problems; local cache of problems | Covers part of: creating a problem's starting files; tests run locally, not on LeetCode's judge; keeps the solved problems in the repo; no submit |
| [`LeetCode-Go`](https://github.com/halfrost/LeetCode-Go) | Go solutions with a test for each; a book site with an explanation per problem | Same goal as: tested solutions; C# rather than Go; test cases are JSON data files shared by every attempt; no explanations |
| [`leetcode-puller-obsidian`](https://github.com/zimmshane/leetcode-puller-obsidian) | Script that writes a problem's details into an Obsidian note through QuickAdd | Covers part of: `leetcode-scraper` writes problem and contest notes for the vault; also keeps the solutions and their tests |
| [`LeetCode-Solutions`](https://github.com/kamyu104/LeetCode-Solutions) | Python and C++ solutions to every problem; a README index with time and space complexity per problem | Same goal as: an archive of solutions; C# with local tests; only the problems this author solved; no complexity index |
| [`leetgo`](https://github.com/j178/leetgo) | Command line tool; generates description, skeleton and test code; local testing for some languages, not C#; contest questions generated as the contest starts; test and submit | Covers part of: `TemplateGenerator`; runs C# test cases locally; keeps every attempt; no submit |

Last searched for similar projects on 2026-11-27.

## Filing an issue (for AI agents and humans)

Open issues through the [issue forms](https://github.com/mnaoumov/leetcode/issues/new/choose), not as blank issues.

Filing from the CLI or the API (`gh issue create --body`, or an AI agent filing for you) skips the form, and `gh issue create --template` cannot load an issue form. In that case, open the matching form in [`.github/ISSUE_TEMPLATE/`](https://github.com/mnaoumov/leetcode/tree/HEAD/.github/ISSUE_TEMPLATE), copy every field as a `### <label>` heading in the form's order, and fill in each one. Always state the version you used and your operating system.
