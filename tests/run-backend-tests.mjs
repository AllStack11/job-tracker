import { spawnSync } from "node:child_process";
import { mkdtempSync, readFileSync, rmSync } from "node:fs";
import { tmpdir } from "node:os";
import { join } from "node:path";
import { fileURLToPath } from "node:url";

const suites = {
  architecture: { name: "Architecture", project: "Architecture" },
  api: { name: "API startup", project: "Integration", filter: "Suite=Fast" },
  database: { name: "PostgreSQL", project: "Integration", filter: "Suite=Database" },
};

const selection = new Map([
  ["fast", [suites.architecture, suites.api]],
  ["database", [suites.database]],
  ["full", [suites.architecture, suites.api, suites.database]],
]);

const requested = selection.get(process.argv[2]);
if (!requested || process.argv.length !== 3) {
  console.error("Usage: node tests/run-backend-tests.mjs fast|database|full");
  process.exitCode = 1;
} else {
  try {
    for (const suite of requested) {
      run(suite);
    }
  } catch (error) {
    console.error(error.message);
    process.exitCode = 1;
  }
}

function run({ name, project, filter }) {
  const resultsDirectory = mkdtempSync(join(tmpdir(), "job-tracker-tests-"));
  try {
    const projectName = `JobTracker.${project}Tests`;
    const args = [
      "test", `tests/${projectName}/${projectName}.csproj`, "--no-build", "--no-restore",
      "--logger", "trx;LogFileName=results.trx", "--results-directory", resultsDirectory,
    ];
    if (filter) {
      args.push("--filter", filter);
    }

    const result = spawnSync("dotnet", args, {
      cwd: fileURLToPath(new URL("..", import.meta.url)),
      stdio: "inherit",
    });
    if (result.status !== 0) {
      throw new Error(`${name}: dotnet test failed (${result.status ?? result.error?.code ?? result.signal}).`);
    }

    const report = readFileSync(join(resultsDirectory, "results.trx"), "utf8");
    const counters = report.match(/<Counters\s+[^>]+>/g);
    const read = (attribute) => {
      const match = counters?.[0]?.match(new RegExp(`\\b${attribute}="([0-9]+)"`));
      return match ? Number(match[1]) : NaN;
    };
    const total = read("total");
    // VSTest can return success even when a filter discovers nothing or a required test is skipped.
    if (counters?.length !== 1 || !(total > 0) || read("executed") !== total ||
        read("passed") !== total || read("notExecuted") !== 0) {
      throw new Error(`${name}: expected at least one test with every discovered test executed and passed.`);
    }

    console.log(`${name}: ${total} passed.`);
  } finally {
    rmSync(resultsDirectory, { recursive: true, force: true });
  }
}
