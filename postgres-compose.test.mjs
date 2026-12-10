import assert from "node:assert/strict";
import { spawnSync } from "node:child_process";
import { randomUUID } from "node:crypto";
import { mkdtempSync, readFileSync, rmSync, writeFileSync } from "node:fs";
import { createServer } from "node:net";
import { tmpdir } from "node:os";
import { join } from "node:path";
import { test } from "node:test";

const root = import.meta.dirname;
const smoke = join(root, "postgres-smoke.sql");
const startupWaitSeconds = 600;
const environment = Object.fromEntries(
  Object.entries(process.env).filter(
    ([key]) => !/^(COMPOSE_|PG|POSTGRES_)/i.test(key),
  ),
);

function run(
  command,
  args,
  { expected = 0, env = environment, timeoutMs = 120_000, expectedError } = {},
) {
  const result = spawnSync(command, args, {
    cwd: root,
    env,
    encoding: "utf8",
    timeout: timeoutMs,
  });
  if (result.error) throw result.error;
  assert.equal(
    result.status,
    expected,
    `${command} ${args.join(" ")}\n${result.stderr}`,
  );
  if (expectedError) assert.match(result.stderr, expectedError);
  return result.stdout.trim();
}

async function freePort() {
  const server = createServer();
  await new Promise((resolve, reject) => {
    server.once("error", reject);
    server.listen(0, "127.0.0.1", resolve);
  });
  const { port } = server.address();
  await new Promise((resolve, reject) => {
    server.close((error) => (error ? reject(error) : resolve()));
  });
  return port;
}

function disposableProject(directory, suffix) {
  const name = `jt007-regression-${randomUUID()}-${suffix}`;
  const envFile = join(directory, `${suffix}.env`);
  const password = randomUUID();
  const compose = (args, expected, timeoutMs) =>
    run(
      "docker",
      [
        "compose",
        "-f",
        "compose.yaml",
        "--env-file",
        envFile,
        "-p",
        name,
        ...args,
      ],
      { expected, timeoutMs },
    );

  return { name, envFile, password, compose };
}

function writeSettings(project, port) {
  writeFileSync(
    project.envFile,
    `POSTGRES_PASSWORD=${project.password}\nPOSTGRES_PORT=${port}\n`,
    {
      mode: 0o600,
    },
  );
}

function sql(port, password, args, expected, expectedError) {
  return run(
    "psql",
    [
      "-X",
      "-w",
      "-h",
      "127.0.0.1",
      "-p",
      String(port),
      "-U",
      "job_tracker",
      "-d",
      "job_tracker",
      ...args,
    ],
    {
      expected,
      expectedError,
      // Host-side TCP and SCRAM can take several seconds on an emulated guest.
      env: {
        ...environment,
        LC_ALL: "C",
        PGPASSWORD: password,
        PGCONNECT_TIMEOUT: "45",
      },
    },
  );
}

test("the guide documents the same bounded startup for ordinary and smoke projects", () => {
  const guide = readFileSync(join(root, "AGENTS.md"), "utf8");
  const [, postgresSection] = guide.split(/^### Local PostgreSQL\r?$/m);
  assert.ok(postgresSection, "The guide should document local PostgreSQL");
  const startupCommands = [
    ...postgresSection
      .split(/^#{1,3} /m)[0]
      .matchAll(/^docker compose[^\r\n]* up[^\r\n]*/gm),
  ].map(([command]) => command);
  assert.deepEqual(startupCommands, [
    `docker compose up -d --wait --wait-timeout ${startupWaitSeconds}`,
    `docker compose --env-file .env.smoke -p jt007-smoke up -d --wait --wait-timeout ${startupWaitSeconds}`,
  ]);
});

test("the local PostgreSQL projects support authenticated smoke checks and isolated volumes", async (t) => {
  const directory = mkdtempSync(join(tmpdir(), "jt007-regression-"));
  t.after(() => rmSync(directory, { recursive: true, force: true }));
  const first = disposableProject(directory, "first");
  const second = disposableProject(directory, "second");
  function start(project, expected = 0) {
    const started = performance.now();
    project.compose(
      ["up", "-d", "--wait", "--wait-timeout", String(startupWaitSeconds)],
      expected,
      // The subprocess also covers image pull and container creation before Compose starts its wait.
      startupWaitSeconds * 1000 + 300_000,
    );
    if (expected === 0) {
      t.diagnostic(
        `PostgreSQL startup took ${Math.round(performance.now() - started)} ms`,
      );
    }
  }
  const reset = ["down", "--volumes"];
  const extensionCount = [
    "-Atc",
    "SELECT count(*) FROM pg_extension WHERE extname = 'vector'",
  ];
  const createSentinel = "CREATE TABLE jt007_sentinel (id integer PRIMARY KEY)";
  const readSentinel = ["-Atc", "SELECT id FROM jt007_sentinel"];

  await t.test("missing and empty passwords fail Compose validation", () => {
    writeFileSync(first.envFile, "");
    first.compose(["config", "--quiet"], 1);
    writeFileSync(first.envFile, "POSTGRES_PASSWORD=\n");
    first.compose(["config", "--quiet"], 1);
  });

  const firstPort = await freePort();
  writeSettings(first, firstPort);
  // Each cleanup targets a uniquely named test project, even if startup fails.
  let firstNeedsCleanup = true;
  let secondNeedsCleanup = false;
  try {
    first.compose(["config", "--quiet"]);
    start(first);

    await t.test(
      "host TCP requires the password and the vector check rolls back",
      () => {
        assert.equal(
          first.compose(["port", "postgres", "5432"]),
          `127.0.0.1:${firstPort}`,
        );
        const container = first.compose(["ps", "-q", "postgres"]);
        const ports = run("docker", [
          "inspect",
          "--format",
          "{{json .NetworkSettings.Ports}}",
          container,
        ]);
        assert.deepEqual(JSON.parse(ports), {
          "5432/tcp": [{ HostIp: "127.0.0.1", HostPort: String(firstPort) }],
        });
        assert.equal(
          sql(firstPort, first.password, [
            "-Atc",
            "SELECT current_database(), current_user",
          ]),
          "job_tracker|job_tracker",
        );
        sql(
          firstPort,
          randomUUID(),
          ["-Atc", "SELECT 1"],
          2,
          /password authentication failed/i,
        );
        assert.equal(sql(firstPort, first.password, extensionCount), "0");
        sql(firstPort, first.password, ["-f", smoke]);

        const wrongDistance = join(directory, "wrong-distance.sql");
        const smokeSql = readFileSync(smoke, "utf8");
        const alteredSql = smokeSql.replace(
          "DISTINCT FROM 5.0",
          "DISTINCT FROM 6.0",
        );
        assert.notEqual(
          alteredSql,
          smokeSql,
          "Update the negative fixture if the smoke assertion changes",
        );
        writeFileSync(wrongDistance, alteredSql);
        sql(firstPort, first.password, ["-f", wrongDistance], 3);
        const invalidSql = join(directory, "invalid.sql");
        writeFileSync(
          invalidSql,
          smokeSql.replace("ROLLBACK;", "SELECT missing_column;\nROLLBACK;"),
        );
        sql(firstPort, first.password, ["-f", invalidSql], 3);
        assert.equal(sql(firstPort, first.password, extensionCount), "0");
      },
    );

    await t.test(
      "port conflict recovery, recreation, and reset preserve the other project",
      async () => {
        sql(firstPort, first.password, [
          "-c",
          `${createSentinel}; INSERT INTO jt007_sentinel VALUES (19)`,
        ]);
        first.compose(["down"]);
        start(first);
        assert.equal(sql(firstPort, first.password, readSentinel), "19");

        writeSettings(second, firstPort);
        secondNeedsCleanup = true;
        start(second, 1);
        const secondPort = await freePort();
        writeSettings(second, secondPort);
        start(second);
        assert.equal(
          second.compose(["port", "postgres", "5432"]),
          `127.0.0.1:${secondPort}`,
        );
        assert.equal(
          sql(secondPort, second.password, [
            "-Atc",
            "SELECT to_regclass('public.jt007_sentinel') IS NULL",
          ]),
          "t",
        );
        sql(secondPort, second.password, [
          "-c",
          `${createSentinel}; INSERT INTO jt007_sentinel VALUES (20)`,
        ]);

        first.compose(reset);
        firstNeedsCleanup = false;
        assert.equal(
          run("docker", [
            "volume",
            "ls",
            "-q",
            "--filter",
            `label=com.docker.compose.project=${first.name}`,
          ]),
          "",
        );
        assert.equal(sql(secondPort, second.password, readSentinel), "20");
      },
    );
  } finally {
    try {
      if (firstNeedsCleanup) first.compose(reset);
    } finally {
      if (secondNeedsCleanup) second.compose(reset);
    }
  }
});
