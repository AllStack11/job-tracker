import assert from "node:assert/strict";
import { readFileSync } from "node:fs";
import { test } from "node:test";
import { URL } from "node:url";

test("Windows PowerShell documents the web workflow with Corepack and pnpm command shims", () => {
  const agentIndex = readFileSync(
    new URL("../../AGENTS.md", import.meta.url),
    "utf8",
  );
  const [, webSection] = agentIndex.split(/^### Web app\r?$/m);
  assert.ok(webSection, "The agent index should document the web workflow");
  const webCommands = webSection.split(/^#{1,3} /m)[0];
  const linuxCommands = [
    ...webCommands.matchAll(/```sh\r?\n([^`]+)```/g),
  ].flatMap(([, block]) => block.trim().split(/\r?\n/));
  const windowsCommands = [
    ...webCommands.matchAll(/```powershell\r?\n([^`]+)```/g),
  ].flatMap(([, block]) => block.trim().split(/\r?\n/));

  // Bare commands can resolve to blocked .ps1 shims under the default policy.
  assert.ok(linuxCommands.length, "The agent index should list Linux commands");
  assert.deepEqual(
    windowsCommands,
    linuxCommands.map((command) =>
      command.replace(/^(corepack|pnpm) /, "$1.cmd "),
    ),
  );
});

test("the web formatting check includes the documentation regression test", () => {
  const webPackage = JSON.parse(
    readFileSync(new URL("./package.json", import.meta.url), "utf8"),
  );
  const formatTargets = webPackage.scripts["format:check"].split(/\s+/);

  assert.ok(
    formatTargets.includes("web-commands.test.mjs"),
    "The standard formatting check should cover this file",
  );
});
