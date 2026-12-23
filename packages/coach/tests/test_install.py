"""Exercise installer retry/ownership safeguards with no CLI execution or network access."""

import base64
import importlib.util
import json
import tempfile
import unittest
from pathlib import Path
from unittest.mock import patch

ROOT = Path(__file__).resolve().parents[1]
SPEC = importlib.util.spec_from_file_location("forecast_install", ROOT / "scripts" / "install.py")
assert SPEC is not None and SPEC.loader is not None
install = importlib.util.module_from_spec(SPEC)
SPEC.loader.exec_module(install)


class InstallationTests(unittest.TestCase):
    """Keep cloud writes mocked while testing destination binding and idempotent agent installation."""

    def setUp(self) -> None:
        self.temporary = tempfile.TemporaryDirectory(prefix="forecast-install-test-")
        self.root = Path(self.temporary.name)
        agents = json.loads((install.ROOT / "scripts" / "agents.json").read_text(encoding="utf-8"))
        (self.root / "scripts").mkdir()
        (self.root / "scripts" / "agents.json").write_text(json.dumps(agents), encoding="utf-8")
        self.private = self.root / ".private" / "test-env"
        self.private.mkdir(parents=True)
        for name in ("bootstrap-settings.json", "participant-access.json", "coach-access.json"):
            (self.private / name).write_text("{}", encoding="utf-8")
        self.values = {
            "AZURE_ENV_NAME": "test-env",
            "AZURE_SUBSCRIPTION_ID": "test-subscription",
            "AZURE_RESOURCE_GROUP": "rg-test-env",
            "AZURE_AI_PROJECT_ENDPOINT": "https://test.invalid/api/projects/test",
            "AZURE_MODEL_DEPLOYMENT_NAME": "test-model",
            "AZURE_WEBAPP_NAME": "test-app",
            "SERVICE_WEB_ENDPOINT": "https://test.invalid",
            "AZURE_LOCATION": "destination-region",
            "AZURE_MODEL_NAME": "test-model",
            "AZURE_MODEL_VERSION": "test-version",
            "AZURE_MODEL_DEPLOYMENT_TYPE": "GlobalStandard",
        }
        self.versions = {}
        self.posts = 0

    def tearDown(self) -> None:
        self.temporary.cleanup()

    def request(self, endpoint: str, path: str, token: str, body: dict | None = None) -> dict:
        name = path.split("/")[2]
        if body is not None:
            self.posts += 1
            result = {"version": "1", **body}
            self.versions[name] = result
            return result
        if "/versions/" in path:
            return self.versions[name]
        return {"data": [self.versions[name]] if name in self.versions else []}

    def run_install(self) -> None:
        with (
            patch.object(install, "ROOT", self.root),
            patch.object(install, "secure_directory"),
            patch.object(install, "command", return_value='{"accessToken":"test-only-token"}'),
            patch.object(install, "request", side_effect=self.request),
            patch("builtins.print"),
        ):
            install.install(self.values)

    def test_retry_reuses_pinned_versions(self) -> None:
        self.run_install()
        self.run_install()
        self.assertEqual(4, self.posts)
        settings = json.loads((self.private / "app-settings.json").read_text(encoding="utf-8"))
        self.assertEqual("1", settings["Foundry__Agents__4__Version"])

    def test_recovers_owned_versions_after_receipt_loss_without_duplicates(self) -> None:
        self.run_install()
        (self.private / "agent-installation.json").unlink()
        self.run_install()
        self.assertEqual(4, self.posts)

    def test_does_not_adopt_unowned_agent_name(self) -> None:
        self.versions["forecast-variance-analyst"] = {"version": "1", "metadata": {"fbc_project": "someone-else"}}
        with self.assertRaisesRegex(RuntimeError, "not exclusively scenario-owned"):
            self.run_install()
        self.assertEqual(0, self.posts)

    def test_private_files_cannot_follow_a_changed_destination(self) -> None:
        (self.private / "target.json").write_text('{"AZURE_SUBSCRIPTION_ID":"different"}', encoding="utf-8")
        with self.assertRaisesRegex(RuntimeError, "another destination"):
            self.run_install()
        self.assertEqual(0, self.posts)

    def test_prepare_reuses_existing_owner_but_not_conditional_grants(self) -> None:
        claims = {"oid": "test-human", "tid": "test-tenant"}
        payload = base64.urlsafe_b64encode(json.dumps(claims).encode()).decode().rstrip("=")
        (self.root / "00-region-availability.json").write_text(json.dumps({
            "model": {"name": "test-model", "version": "test-version", "deploymentType": "GlobalStandard"}
        }), encoding="utf-8")
        for condition, expected in ((None, "inherited"), ("restricted", "assign")):
            with self.subTest(condition=condition):
                def command(*args: str, condition: str | None = condition, **kwargs: object) -> str:
                    if args[:3] == ("az", "account", "get-access-token"):
                        return json.dumps({"accessToken": f"test.{payload}.signature"})
                    if args[:4] == ("az", "role", "assignment", "list"):
                        return json.dumps([{
                            "roleDefinitionId": "/roles/8e3af657-a8ff-443c-a75c-2fe8c4bcb635",
                            "condition": condition,
                        }])
                    return ""

                with (
                    patch.object(install, "ROOT", self.root),
                    patch.object(install, "command", side_effect=command) as calls,
                    patch("builtins.print"),
                ):
                    install.prepare(self.values)
                calls.assert_any_call("azd", "env", "set", "AZURE_ADMINISTRATOR_CONTROL_ACCESS", expected, quiet=True)

    def test_prepare_requires_each_destination_input_without_cloud_calls(self) -> None:
        for key in ("AZURE_LOCATION", "AZURE_MODEL_NAME", "AZURE_MODEL_VERSION", "AZURE_MODEL_DEPLOYMENT_TYPE"):
            with self.subTest(key=key):
                values = {**self.values, key: ""}
                with patch.object(install, "command") as calls:
                    with self.assertRaisesRegex(RuntimeError, key):
                        install.prepare(values)
                    calls.assert_not_called()


if __name__ == "__main__":
    unittest.main()
