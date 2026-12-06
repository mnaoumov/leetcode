// Defined by generate-url.ts at build time.
declare const PROJECT_PATH: string;

// Characters used by LeetCode's Monaco editor as visual markers
const EDITOR_ARTIFACTS = /[\u00A0\u00B7\u200C]/g;

async function main(): Promise<void> {
  const title = getTextContent('.text-title-large').replace(/^Q(\d)/g, (_, q) => getContestPrefix(q));
  const code = getCodeContent();
  const description = getTextContent('[data-track-load=description_content]');

  const command = buildCommand(title, code, description);

  await navigator.clipboard.writeText(command);
  alert('Copied: ' + (isClassDesign(code) ? 'csharp-class' : 'csharp-method'));
}

function fixString(text: string): string {
  return text.replace(EDITOR_ARTIFACTS, '').replaceAll('\n', '\r\n');
}

function escapeArg(text: string): string {
  return text.replace(/"/g, '`"').replace(/\r/g, '`r').replace(/\n/g, '`n');
}

function getTextContent(selector: string): string {
  const element = document.querySelector(selector);
  if (!element) {
    throw new Error(`Element not found: ${selector}`);
  }
  return fixString((element as HTMLElement).innerText);
}

function getCodeContent(): string {
  // Try to get code from Monaco's internal model (most reliable, no virtualization issues)
  const monacoEditor = (window as any).monaco?.editor?.getEditors?.()?.[0];
  if (monacoEditor) {
    return fixString(monacoEditor.getValue());
  }

  // Fallback: Monaco editor stores each line in a separate .view-line div
  const viewLines = document.querySelector('.view-lines');
  if (viewLines) {
    const lines = Array.from(viewLines.querySelectorAll('.view-line'));
    lines.sort((a, b) => {
      const topA = parseFloat((a as HTMLElement).style.top);
      const topB = parseFloat((b as HTMLElement).style.top);
      return topA - topB;
    });
    const text = lines.map(l => (l as HTMLElement).innerText).join('\n');
    return fixString(text);
  }

  // CodeMirror fallback
  const cmElement = document.querySelector('[contenteditable].cm-content.cm-lineWrapping');
  if (cmElement) {
    return fixString((cmElement as HTMLElement).innerText);
  }

  throw new Error('Code element not found');
}

function isClassDesign(code: string): boolean {
  return !/\bclass\s+Solution\b/.test(code);
}

function getContestPrefix(questionNumber: string): string {
  const url = window.location.href;
  const biweeklyMatch = url.match(/biweekly-contest-(\d+)/);
  if (biweeklyMatch) {
    return `20${biweeklyMatch[1]}0${questionNumber}`;
  }
  const weeklyMatch = url.match(/weekly-contest-(\d+)/);
  if (weeklyMatch) {
    return `10${weeklyMatch[1]}0${questionNumber}`;
  }
  return '0000';
}

function buildCommand(title: string, code: string, description: string): string {
  return guardProjectPath(`dotnet run --project $p -- ${buildArguments(title, code, description)}`);
}

function buildArguments(title: string, code: string, description: string): string {
  if (isClassDesign(code)) {
    return `csharp-class --title "${escapeArg(title)}" --class-code "${escapeArg(code)}" --description "${escapeArg(description)}"`;
  }

  const codeLines = code.split('\n');
  const methodLine = codeLines.find(l => l.trim().startsWith('public') && !l.includes('class '));
  const signature = (methodLine ?? '').trim().replace(/ \{$/g, '');
  return `csharp-method --title "${escapeArg(title)}" --method-signature "${escapeArg(signature)}" --description "${escapeArg(description)}"`;
}

// The project path is baked in when the bookmarklet is generated, so a moved checkout leaves it stale.
// The PowerShell command checks it first and says how to regenerate, instead of a bare dotnet error.
function guardProjectPath(command: string): string {
  const hint = 'TemplateGenerator.csproj not found at ${p}: the checkout moved since this bookmarklet was generated.'
    + ' Run node tools/bookmarklet/generate-url.ts in the checkout and replace the saved bookmarklet.';
  return `$p = '${PROJECT_PATH}'; if (Test-Path -LiteralPath $p) { ${command} } else { Write-Error "${hint}" }`;
}

main();
